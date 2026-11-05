"""Does an LLM add value on top of the retriever? Shortlist-rerank evaluation.

Protocol (the realistic deployment one): the fused retriever proposes K candidate
codes; the LLM must pick one of them.  We compare

    retriever top-1        (what M2/fusion would return without the LLM)
    LLM over shortlist K   (rerank the same candidates)
    oracle@K               (ceiling: gold inside the shortlist)

in a paired setting on the same test cases.  A separate zero-shot run (no
candidates) measures how well the LLM codes without retrieval.

Environment: OPENAI_BASE_URL (default http://localhost:20128/v1) and
OPENAI_API_KEY.  No key is stored in this file.

    python experiments/llm_rerank.py --n 200 --k 20 --model gemini/gemini-3.1-flash-lite
    python experiments/llm_rerank.py --n 100 --zeroshot --model gemini/gemini-3.8-flash
"""
from __future__ import annotations

import argparse
import json
import os
import re
import threading
import time
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np

import run_eval as R

URL = os.environ.get("OPENAI_BASE_URL", "http://localhost:20128/v1")
KEY = os.environ.get("OPENAI_API_KEY", "")
CATALOG = json.loads((R.AI / "data" / "icd10_catalog.json").read_text("utf-8"))["entries"]
CHAPTERS = {(e.get("chapter_index"), e.get("chapter_code")): e.get("chapter_name_vi", "")
            for e in CATALOG}

_short: dict[str, str] = {}
for _e in CATALOG:
    _c = R.clean_code(_e.get("type_code") or "")
    if len(_c) != 3:
        continue
    _name = (_e.get("type_name_vi") or _e.get("disease_name_vi")
             or _e.get("main_group_name_vi") or _e.get("chapter_name_vi") or "")
    if _c not in _short or len(_name) < len(_short[_c]):
        _short[_c] = _name

SYSTEM = ("Bạn là chuyên gia mã hoá bệnh án theo ICD-10 (phiên bản Việt Nam, "
          "QĐ 4469/QĐ-BYT). Chỉ trả về đúng một mã gồm một chữ cái và hai chữ số.")

RERANK = """Ca bệnh:
\"\"\"{narrative}\"\"\"

Danh sách mã ứng viên:
{candidates}

Chọn mã trong danh sách trên khớp nhất với ca bệnh. Chỉ trả lời mã (ví dụ A90)."""

ZERO = """Ca bệnh:
\"\"\"{narrative}\"\"\"

Cho biết mã ICD-10 (phiên bản Việt Nam, 3 ký tự) phù hợp nhất với ca bệnh này.
Chỉ trả lời mã (ví dụ A90)."""

CODE_RE = re.compile(r"\b([A-Z]\d{2})\b")


def call(messages: list[dict], model: str, retries: int = 2) -> tuple[str, float, str]:
    import urllib.error
    import urllib.request

    body = json.dumps({"model": model, "messages": messages, "temperature": 0,
                       "max_tokens": 64}).encode()
    for attempt in range(retries + 1):
        t0 = time.time()
        try:
            req = urllib.request.Request(
                URL.rstrip("/") + "/chat/completions", data=body,
                headers={"Content-Type": "application/json",
                         "Authorization": f"Bearer {KEY}"})
            with urllib.request.urlopen(req, timeout=180) as r:
                payload_text = r.read().decode("utf-8", "replace")
            # the gateway streams SSE even when stream=false was requested
            if payload_text.lstrip().startswith("data:"):
                parts = []
                for line in payload_text.splitlines():
                    line = line.strip()
                    if not line.startswith("data:"):
                        continue
                    payload = line[5:].strip()
                    if payload in ("", "[DONE]"):
                        continue
                    try:
                        chunk = json.loads(payload)
                    except json.JSONDecodeError:
                        continue
                    for choice in chunk.get("choices", []):
                        parts.append((choice.get("delta") or {}).get("content") or "")
                text = "".join(parts)
            else:
                msg = json.loads(payload_text)["choices"][0]["message"]
                text = (msg.get("content") or msg.get("reasoning_content") or "")
            if not text.strip():
                raise ValueError(f"empty completion: {payload_text[:200]!r}")
            return text, time.time() - t0, ""
        except Exception as exc:  # noqa: BLE001
            err = f"{type(exc).__name__}: {exc}"
            if attempt < retries:
                time.sleep(2 + 2 * attempt)
                continue
            return "", time.time() - t0, err
    return "", 0.0, "unreachable"


def parse(text: str, allowed: list[str] | None) -> tuple[str, bool]:
    found = CODE_RE.findall(text.upper())
    if not found:
        return "", False
    if allowed:
        for c in found:
            if c in allowed:
                return c, True
        return found[0], False
    return found[0], True


def run(args) -> None:
    Z = np.load(R.BASE / "cache" / "fusion_test.npz", allow_pickle=True)
    S, gold, codes = Z["S"], Z["gold"], [str(c) for c in Z["codes"]]
    pos = {c: i for i, c in enumerate(codes)}
    cases = [json.loads(l) for l in
             (R.BASE / "data" / "eval_cases_test.jsonl").read_text("utf-8").splitlines() if l.strip()]

    rng = np.random.default_rng(args.seed)
    idx = np.sort(rng.choice(len(cases), size=min(args.n, len(cases)), replace=False))
    gold_codes = [codes[g] for g in gold[idx]]

    work = []
    for i in idx:
        i = int(i)
        top = np.argsort(-S[i])[: args.k] if not args.zeroshot else []
        short = [codes[j] for j in top]
        work.append({"i": i, "short": short})

    done = [0]
    lock = threading.Lock()
    rows: list[dict] = []

    def one(item: dict) -> dict:
        case = cases[item["i"]]
        if args.zeroshot:
            prompt = ZERO.format(narrative=case["question"][:2000])
            allowed = None
        else:
            cands = "\n".join(f"{c} — {_short.get(c, '')}" for c in item["short"])
            prompt = RERANK.format(narrative=case["question"][:2000], candidates=cands)
            allowed = item["short"]
        text, dt, err = call([{"role": "system", "content": SYSTEM},
                              {"role": "user", "content": prompt}], args.model)
        pred, inside = parse(text, allowed)
        with lock:
            done[0] += 1
            if done[0] % 10 == 0:
                print(f"  {done[0]}/{len(work)}", flush=True)
        row = {"idx": item["i"], "gold": codes[gold[item["i"]]], "pred": pred,
               "in_shortlist": bool(inside), "raw": text[:120], "latency_s": round(dt, 2),
               "short": item["short"]}
        if err:
            row["error"] = err
        return row

    t0 = time.time()
    with ThreadPoolExecutor(max_workers=args.workers) as ex:
        for r in ex.map(one, work):
            rows.append(r)

    golds = [r["gold"] for r in rows]
    preds = [r["pred"] for r in rows]
    hit = np.array([p == g for p, g in zip(preds, golds)], dtype=float)
    ok = np.array([bool(r["pred"]) for r in rows], dtype=float)

    out = {
        "model": args.model, "n": len(rows), "k": None if args.zeroshot else args.k,
        "seed": args.seed, "protocol": "zero-shot" if args.zeroshot else "shortlist-rerank",
        "hit1": round(float(hit.mean() * 100), 2),
        "parse_rate": round(float(ok.mean() * 100), 2),
        "in_shortlist_rate": round(float(np.mean([r["in_shortlist"] for r in rows]) * 100), 2),
        "mean_latency_s": round(float(np.mean([r["latency_s"] for r in rows])), 2),
        "wall_minutes": round((time.time() - t0) / 60, 1),
        "errors": sum(1 for r in rows if r.get("error")),
    }
    if not args.zeroshot:
        # paired baselines on exactly these cases
        rb = np.array([codes[int(np.argmax(S[r["idx"]]))] == r["gold"] for r in rows], dtype=float)
        oracle = np.array([r["gold"] in r["short"] for r in rows], dtype=float)
        out["retriever_hit1"] = round(float(rb.mean() * 100), 2)
        out["oracle_at_k"] = round(float(oracle.mean() * 100), 2)
        # McNemar: LLM vs retriever top-1
        b = int(((hit == 1) & (rb == 0)).sum())
        c = int(((hit == 0) & (rb == 1)).sum())
        out["mcnemar"] = {"llm_only": b, "retriever_only": c,
                          "p": round(float(__import__("scipy.stats", fromlist=["binomtest"])
                                          .binomtest(min(b, c), b + c, 0.5).pvalue), 4) if b + c else 1.0}

    tag = "zeroshot" if args.zeroshot else f"k{args.k}"
    slug = args.model.replace("/", "_")
    (R.RESULTS / f"llm_{slug}_{tag}.json").write_text(json.dumps(out, indent=2, ensure_ascii=False),
                                                      "utf-8")
    with (R.RESULTS / "llm_rerank_cases.jsonl").open("a", encoding="utf-8") as fh:
        for r in rows:
            fh.write(json.dumps({**r, "model": args.model, "protocol": out["protocol"]},
                                ensure_ascii=False) + "\n")
    print(json.dumps(out, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--model", default="gemini/gemini-3.1-flash-lite")
    ap.add_argument("--n", type=int, default=200)
    ap.add_argument("--k", type=int, default=20)
    ap.add_argument("--seed", type=int, default=7)
    ap.add_argument("--workers", type=int, default=8)
    ap.add_argument("--zeroshot", action="store_true")
    run(ap.parse_args())

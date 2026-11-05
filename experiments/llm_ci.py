"""Wilson confidence intervals for the LLM reranking runs, from the stored log.

The API was not called again: every number here is recomputed from the per-case
records that `llm_rerank.py` appended to `results/llm_rerank_cases.jsonl`, and
the recomputed Hit@1 is checked against the value stored in the corresponding
`results/llm_<model>_<tag>.json`.  A run of `n` cases with `k` hits gets a
Wilson score interval, so that a table row carries its own uncertainty.

    python experiments/llm_ci.py

Writes experiments/results/llm_ci.json
"""

from __future__ import annotations

import json
from collections import defaultdict

import run_eval as R

CASES = R.RESULTS / "llm_rerank_cases.jsonl"


def main() -> None:
    groups: dict[tuple, list[dict]] = defaultdict(list)
    for line in CASES.read_text("utf-8").splitlines():
        if not line.strip():
            continue
        r = json.loads(line)
        k = len(r.get("short") or []) if r["protocol"] == "shortlist-rerank" else None
        groups[(r["model"], r["protocol"], k)].append(r)

    out = {"source": "results/llm_rerank_cases.jsonl (no new API calls)",
           "interval": "Wilson score, 95%", "runs": {}}
    for (model, protocol, k), rows in sorted(groups.items(), key=lambda kv: str(kv[0])):
        n = len(rows)
        hits = sum(int(r["pred"] == r["gold"]) for r in rows)
        in_list = sum(int(bool(r.get("in_shortlist"))) for r in rows)
        lat = sorted(float(r["latency_s"]) for r in rows)
        key = f"{model}|{protocol}|k={k}"
        retr = [r["short"][0] for r in rows if r.get("short")]
        retr_hits = sum(int(p == r["gold"]) for p, r in zip(retr, [x for x in rows if x.get("short")]))
        out["runs"][key] = {
            "model": model,
            "protocol": protocol,
            "k": k,
            "n": n,
            "hit1": round(hits / n * 100, 2),
            "hit1_ci95": [round(v, 1) for v in R.wilson_ci(hits, n)],
            "in_list_pct": round(in_list / n * 100, 1),
            "latency_s_mean": round(sum(lat) / n, 2),
            "latency_s_p50": round(lat[n // 2], 2),
        }
        if retr:
            out["runs"][key]["retriever_hit1"] = round(retr_hits / len(retr) * 100, 2)
            out["runs"][key]["retriever_hit1_ci95"] = [round(v, 1) for v in R.wilson_ci(retr_hits, len(retr))]
        # cross-check against the json written by the original run
        tag = "zeroshot" if protocol == "zero-shot" else f"k{k}"
        for cand in (f"llm_{model.split('/')[-1]}_{tag}.json", f"llm_{model}_{tag}.json"):
            f = R.RESULTS / cand
            if f.exists():
                stored = json.loads(f.read_text("utf-8"))
                out["runs"][key]["stored_hit1"] = stored["hit1"]
                out["runs"][key]["matches_stored"] = abs(stored["hit1"] - hits / n * 100) < 0.01
                break

    (R.RESULTS / "llm_ci.json").write_text(json.dumps(out, indent=2, ensure_ascii=False), "utf-8")
    print(json.dumps(out, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()

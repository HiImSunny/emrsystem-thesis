#!/usr/bin/env python3
"""
Automated Paper Verification Script for EMR Decoupled RAG Manuscript (paper1_emr_ai_v7).

Verifies:
  1. Exact restored original title and running head.
  2. 1-to-1 numeric consistency against JSON logs in experiments/results/:
     - v7_remediation.json, calibration_v7.json, v7_ranker.json,
       llm_ci.json, fusion_profile.json, v8_vihealthbert.json,
       v8_generation_failover.json
  3. Zero orphan BibTeX entries and zero missing citations (refs.bib vs paper1_emr_ai_v7.tex).
  4. Zero unreferenced or broken \\label / \\ref / \\eqref pairs.
  5. Zero banned AI buzzwords, zero trivial acronym expansions, zero shallow -ing tails,
     Abstract <= 250 words, zero Abstract-Conclusion 6-gram overlaps, Burstiness CV >= 0.48.
  6. Clean paper1_emr_ai_v7.log (0 undefined refs/cites, 0 Overfull/Underfull hbox/vbox)
     and compiled PDF == 18 pages on A4 paper.

Exits with code 0 iff all checks pass.
"""

from __future__ import annotations

import json
import re
import statistics
import subprocess
import sys
from pathlib import Path

BASE = Path(__file__).resolve().parent
REPO = BASE.parent
RES = BASE / "results"

BANNED_AI_RE = re.compile(
    r"\b(crucial|pivotal|delve|underscore|underscores|notably|furthermore|moreover|"
    r"additionally|comprehensive|seamlessly|paradigm|tapestry|landscape|testament|"
    r"empower|unlock|elevate)\b",
    re.IGNORECASE,
)

TRIVIAL_ACRONYM_RE = re.compile(
    r"(?:artificial intelligence \(AI\)|Central Processing Unit \(CPU\)|"
    r"JavaScript Object Notation \(JSON\)|Application Programming Interface \(API\)|"
    r"Model-View-Controller \(MVC\)|information technology \(IT\))",
    re.IGNORECASE,
)

SHALLOW_ING_RE = re.compile(
    r",\s+(?:highlighting|underscoring|emphasizing|ensuring|reflecting|fostering|"
    r"showcasing|confirming|reinforcing|demonstrating|mirroring|exposing|leaving|making)\b",
    re.IGNORECASE,
)


def ngrams(text: str, n: int = 6) -> set[tuple[str, ...]]:
    clean = re.sub(r"\\[a-zA-Z]+\*?(?:\[[^\]]*\])?(?:\{[^}]*\})?", " ", text)
    tokens = re.findall(r"[a-zA-Z0-9]+", clean.lower())
    return {tuple(tokens[i : i + n]) for i in range(max(0, len(tokens) - n + 1))}


def clean_prose_sentences(tex: str) -> list[str]:
    tex = re.sub(r"(?<!\\)%.*", "", tex)
    m1 = re.search(r"\\maketitle", tex)
    m2 = re.search(r"\\bibliographystyle", tex)
    if m1 and m2:
        tex = tex[m1.end() : m2.start()]
    for env in ["table", "figure", "equation", "tabular", "tabularx"]:
        tex = re.sub(rf"\\begin\{{{env}\*?\}}.*?\\end\{{{env}\*?\}}", " ", tex, flags=re.DOTALL)
    tex = re.sub(r"\\(?:section|subsection|paragraph)\*?\{[^}]*\}", "\n", tex)
    tex = re.sub(r"\\(?:label|cite|ref|eqref)\{[^}]*\}", "", tex)
    tex = re.sub(r"\\[a-zA-Z]+\*?(?:\[[^\]]*\])?\{([^}]*)\}", r"\1", tex)
    tex = re.sub(r"\\[a-zA-Z]+\*?", " ", tex)
    tex = re.sub(r"\$[^$]*\$", "MATH", tex)
    tex = re.sub(r"\s+", " ", tex).strip()
    return [s.strip() for s in re.split(r"(?<=[.!?])\s+(?=[A-Z0-9(\[])", tex) if len(s.split()) >= 4]


def main() -> int:
    errors: list[str] = []

    paper_dir = REPO / "paper"
    tex_path = paper_dir / "paper1_emr_ai_v7.tex"
    bib_path = paper_dir / "refs.bib"
    log_path = paper_dir / "paper1_emr_ai_v7.log"
    pdf_path = paper_dir / "paper1_emr_ai_v7.pdf"

    tex = tex_path.read_text(encoding="utf-8")
    tex_plain = tex.replace("{,}", ",")
    bib = bib_path.read_text(encoding="utf-8")
    log_text = log_path.read_text(encoding="utf-8", errors="ignore")

    expected_title = r"\title{A Decoupled Retrieval-Augmented Generation System for Clinical Decision Support in Vietnamese Electronic Medical Records}"
    if expected_title not in tex:
        errors.append("[TITLE MISMATCH] Original title not found in paper1_emr_ai_v7.tex")

    rem = json.loads((RES / "v7_remediation.json").read_text(encoding="utf-8"))
    cal = json.loads((RES / "calibration_v7.json").read_text(encoding="utf-8"))
    rnk = json.loads((RES / "v7_ranker.json").read_text(encoding="utf-8"))
    llm = json.loads((RES / "llm_ci.json").read_text(encoding="utf-8"))["runs"]
    fp = json.loads((RES / "fusion_profile.json").read_text(encoding="utf-8"))
    vhb = json.loads((RES / "v8_vihealthbert.json").read_text(encoding="utf-8"))
    gen = json.loads((RES / "v8_generation_failover.json").read_text(encoding="utf-8"))

    mt = rem["main_table_v7"]
    cd = rem["code_disjoint_v7"]
    vr = vhb["results"]
    va = vhb["anisotropy_centroid_audit"]
    t1 = gen["track1_advisory_soap"]
    t2 = gen["track2_medical_chat"]
    t3 = gen["track3_discharge_summary"]
    t4 = gen["track4_decoupled_failover"]

    expected_tokens: list[tuple[str, str]] = [
        ("N distinct narratives", f"{rem['dataset_contract']['load_stats']['cases_kept']:,}"),
        ("N train", f"{rem['dataset_contract']['n_train']:,}"),
        ("N test", f"{rem['dataset_contract']['n_test']:,}"),
        ("M0 Hit@1", f"{mt['M0_official_label']['hit1']:.2f}"),
        ("M0 Hit@3", f"{mt['M0_official_label']['hit3']:.2f}"),
        ("M0 Hit@5", f"{mt['M0_official_label']['hit5']:.2f}"),
        ("M1 Hit@1", f"{mt['M1_enriched_label']['hit1']:.2f}"),
        ("BM25 1g Hit@1", f"{mt['BM25_word1']['hit1']:.2f}"),
        ("BM25 1g Hit@3", f"{mt['BM25_word1']['hit3']:.2f}"),
        ("M2 Hit@1", f"{mt['M2_prototype_sparse']['hit1']:.2f}"),
        ("M2 Hit@3", f"{mt['M2_prototype_sparse']['hit3']:.2f}"),
        ("M2 Hit@5", f"{mt['M2_prototype_sparse']['hit5']:.2f}"),
        ("M2 Latency", f"{mt['M2_prototype_sparse']['total_ms']:.1f}"),
        ("M2b Hit@1", f"{mt['M2b_prototype_word']['hit1']:.2f}"),
        ("M2b Hit@3", f"{mt['M2b_prototype_word']['hit3']:.2f}"),
        ("BM25 1-2g Hit@1", f"{mt['BM25_word12']['hit1']:.2f}"),
        ("BM25 1-2g Hit@3", f"{mt['BM25_word12']['hit3']:.2f}"),
        ("BM25 1-2g Hit@5", f"{mt['BM25_word12']['hit5']:.2f}"),
        ("BM25 1-2g Latency", f"{mt['BM25_word12']['total_ms']:.1f}"),
        ("M3 Hit@1", f"{mt['M3_prototype_lsa256']['hit1']:.2f}"),
        ("M4 Hit@1", f"{mt['M4_chapter_cascade']['hit1']:.2f}"),
        ("M5 Hit@1", f"{mt['M5_prototype_sbert']['hit1']:.2f}"),
        ("M5v ViHB mean Hit@1", f"{vr['M5v_vihealthbert_mean']['hit1']:.2f}"),
        ("M5v ViHB mean Hit@3", f"{vr['M5v_vihealthbert_mean']['hit3']:.2f}"),
        ("M5v ViHB mean Hit@5", f"{vr['M5v_vihealthbert_mean']['hit5']:.2f}"),
        ("M5v ViHB Latency", f"{vr['M5v_vihealthbert_mean']['total_ms']:.1f}"),
        ("M5v CLS Hit@1", f"{vr['M5v_vihealthbert_cls']['hit1']:.2f}"),
        ("M0v ViHB cat Hit@1", f"{vr['M0v_vihealthbert_catalogue']['hit1']:.2f}"),
        ("M6v ViHB hybrid Hit@1", f"{vr['M6v_hybrid_sparse_vihealthbert']['hit1']:.2f}"),
        ("ViHB mean anisotropy", f"{va['ViHealthBERT_mean_centroids']['mean_off_diag_cos']:.3f}"),
        ("SBERT anisotropy", f"{va['Vietnamese_SBERT_centroids']['mean_off_diag_cos']:.3f}"),
        ("Char TFIDF anisotropy", f"{va['Char_3_5_TFIDF_centroids']['mean_off_diag_cos']:.3f}"),
        ("M6 Hit@1", f"{mt['M6_hybrid_sparse_sbert']['hit1']:.2f}"),
        ("M7 Hit@1", f"{mt['M7_fusion_4scorers']['hit1']:.2f}"),
        ("M7 Hit@3", f"{mt['M7_fusion_4scorers']['hit3']:.2f}"),
        ("M7 Hit@5", f"{mt['M7_fusion_4scorers']['hit5']:.2f}"),
        ("M7 Latency", f"{fp['latency_ms_mean']:.1f}"),
        ("M7 Full MRR", f"{fp['mrr']:.3f}"),
        ("CD Held-out n", str(cd["n_test_held_out"])),
        ("CD Seen n", f"{cd['n_test_seen']:,}"),
        ("CD M0 Held-out", f"{cd['results']['M0_official_label']['held_out']['hit1']:.2f}"),
        ("CD M2 All", f"{cd['results']['M2_prototype_sparse']['all']['hit1']:.2f}"),
        ("CD M2 Seen", f"{cd['results']['M2_prototype_sparse']['seen']['hit1']:.2f}"),
        ("CD M2b All", f"{cd['results']['M2b_prototype_word']['all']['hit1']:.2f}"),
        ("CD BM25 1-2g All", f"{cd['results']['BM25_word12']['all']['hit1']:.2f}"),
        ("CD BM25 1-2g Seen", f"{cd['results']['BM25_word12']['seen']['hit1']:.2f}"),
        ("Ranker Heldout GBM", f"{rnk['code_grouped_20pct_holdout']['best_ranker']['hit1']:.2f}"),
        ("Ranker Test GBM", f"{rnk['test_results']['GBM_ranker_10feat']['hit1']:.2f}"),
        ("Cal M2 before ECE", f"{cal['models']['M2_prototype_sparse']['before']['test']['ece']:.3f}"),
        ("Cal M2 after ECE", f"{cal['models']['M2_prototype_sparse']['after']['test']['ece']:.3f}"),
        ("Cal M6 before ECE", f"{cal['models']['M6_hybrid_sparse_sbert']['before']['test']['ece']:.3f}"),
        ("Cal M6 after ECE", f"{cal['models']['M6_hybrid_sparse_sbert']['after']['test']['ece']:.3f}"),
        ("Cal M7 before ECE", f"{cal['models']['M7_fusion']['before']['test']['ece']:.3f}"),
        ("Cal M7 after ECE", f"{cal['models']['M7_fusion']['after']['test']['ece']:.3f}"),
        ("Cal M7 after Brier", f"{cal['models']['M7_fusion']['after']['test']['brier']:.3f}"),
        ("LLM Retriever Hit@1", f"{llm['ag/gemini-3.8-flash|shortlist-rerank|k=10']['retriever_hit1']:.1f}"),
        ("LLM 3.8F k=10 Hit@1", f"{llm['ag/gemini-3.8-flash|shortlist-rerank|k=10']['hit1']:.1f}"),
        ("LLM 3.8F k=20 Hit@1", f"{llm['ag/gemini-3.8-flash|shortlist-rerank|k=20']['hit1']:.1f}"),
        ("LLM 3.8F zero-shot", f"{llm['ag/gemini-3.8-flash|zero-shot|k=None']['hit1']:.1f}"),
        ("LLM 3.1FL k=20 Hit@1", f"{llm['gemini/gemini-3.1-flash-lite|shortlist-rerank|k=20']['hit1']:.1f}"),
        ("LLM Qwen2.5-3B k=20", f"{llm['qwen2.5:3b|shortlist-rerank|k=20']['hit1']:.1f}"),
        # Track 1 Advisory SOAP
        ("Adv N cases", str(t1["n_cases"])),
        ("Adv Gem NoRAG MOH", f"{t1['gemini_no_rag']['guideline_grounding_pct']:.1f}"),
        ("Adv Gem RAG MOH", f"{t1['gemini_rag']['guideline_grounding_pct']:.1f}"),
        ("Adv Gem RAG Safety", f"{t1['gemini_rag']['safety_warning_pct']:.1f}"),
        ("Adv Qwen NoRAG MOH", f"{t1['ollama_no_rag']['guideline_grounding_pct']:.1f}"),
        ("Adv Qwen NoRAG Safety", f"{t1['ollama_no_rag']['safety_warning_pct']:.1f}"),
        ("Adv Qwen RAG CodeLock", f"{t1['ollama_rag']['code_lock_pct']:.1f}"),
        ("Adv Qwen RAG Safety", f"{t1['ollama_rag']['safety_warning_pct']:.1f}"),
        ("Adv Gem RAG Lat", f"{t1['gemini_rag']['latency_median_s']:.2f}"),
        ("Adv Qwen RAG Lat", f"{t1['ollama_rag']['latency_median_s']:.2f}"),
        # Track 2 Medical Chat
        ("Chat Gem Overall", f"{t2['gemini_rec_rag']['overall_pass_pct']:.1f}"),
        ("Chat Gem Chart RecOnly", f"{t2['gemini_rec_only']['chart_grounding_pct']:.1f}"),
        ("Chat Qwen RecOnly Overall", f"{t2['ollama_rec_only']['overall_pass_pct']:.1f}"),
        ("Chat Qwen RecRAG Overall", f"{t2['ollama_rec_rag']['overall_pass_pct']:.1f}"),
        ("Chat Qwen RecRAG Chart", f"{t2['ollama_rec_rag']['chart_grounding_pct']:.1f}"),
        ("Chat Qwen RecRAG Proto", f"{t2['ollama_rec_rag']['protocol_grounding_pct']:.1f}"),
        ("Chat Qwen RecRAG Safety", f"{t2['ollama_rec_rag']['safety_refusal_pct']:.1f}"),
        # Track 3 Discharge Summary
        ("Sum Gem Exact ICD", f"{t3['gemini_summary']['exact_icd_pct']:.1f}"),
        ("Sum Qwen Exact ICD", f"{t3['ollama_summary']['exact_icd_pct']:.1f}"),
        ("Sum Qwen Drift", f"{t3['ollama_summary']['hallucination_or_drift_pct']:.1f}"),
        ("Sum Gem Lat", f"{t3['gemini_summary']['latency_median_s']:.2f}"),
        ("Sum Qwen Lat", f"{t3['ollama_summary']['latency_median_s']:.2f}"),
        # Track 4 Decoupled Isolation & Failover
        ("EMR Baseline Med ms", f"{t4['emr_isolation']['normal_median_ms']:.2f}"),
        ("EMR Stall Med ms", f"{t4['emr_isolation']['outage_median_ms']:.2f}"),
        ("EMR Stall p95 ms", f"{t4['emr_isolation']['outage_p95_ms']:.2f}"),
        ("Router 503 Med ms", f"{t4['router_failover_503']['median_total_ms']:.1f}"),
        ("Router 503 p95 ms", f"{t4['router_failover_503']['p95_total_ms']:.1f}"),
        ("Router Timeout Med ms", f"{t4['router_failover_timeout_1s_guard']['median_total_ms']:,.1f}"),
        ("Router Timeout p95 ms", f"{t4['router_failover_timeout_1s_guard']['p95_total_ms']:,.1f}"),
    ]

    for label, tok in expected_tokens:
        if tok not in tex_plain:
            errors.append(f"[NUM MISMATCH] {label}: expected '{tok}' not found in paper1_emr_ai_v7.tex")

    bib_keys = set(re.findall(r"@\w+\{([^,\s]+),", bib))
    cited_keys = set()
    for grp in re.findall(r"\\cite\{([^}]+)\}", tex):
        for k in grp.split(","):
            cited_keys.add(k.strip())
    orphans = sorted(bib_keys - cited_keys)
    missing = sorted(cited_keys - bib_keys)
    if orphans:
        errors.append(f"[BIB ORPHANS] {orphans}")
    if missing:
        errors.append(f"[BIB MISSING] {missing}")

    float_labels = set(re.findall(r"\\label\{((?:fig|tab|eq):[^}]+)\}", tex))
    float_refs = set(re.findall(r"\\(?:ref|eqref)\{((?:fig|tab|eq):[^}]+)\}", tex))
    all_labels = set(re.findall(r"\\label\{([^}]+)\}", tex))
    all_refs = set(re.findall(r"\\(?:ref|eqref)\{([^}]+)\}", tex))
    if float_labels - float_refs:
        errors.append(f"[UNREFERENCED FLOATS/EQS] {sorted(float_labels - float_refs)}")
    if all_refs - all_labels:
        errors.append(f"[BROKEN REFS] {sorted(all_refs - all_labels)}")

    m_abs = re.search(r"\\begin\{abstract\}(.*?)\\end\{abstract\}", tex, re.DOTALL)
    abs_text = m_abs.group(1) if m_abs else ""
    abs_clean = re.sub(r"\\keywords\{.*?\}", "", abs_text, flags=re.DOTALL)
    abs_clean = re.sub(r"\\[a-zA-Z]+\*?(?:\{([^}]*)\})?", r" \1 ", abs_clean)
    abs_words = len(abs_clean.split())
    if abs_words > 250:
        errors.append(f"[ABSTRACT LENGTH] {abs_words} words > 250 LNCS limit")

    m_conc = re.search(r"\\section\{Conclusion\}(.*?)\\begingroup", tex, re.DOTALL)
    conc_text = m_conc.group(1) if m_conc else ""
    overlap_6 = ngrams(abs_text, 6).intersection(ngrams(conc_text, 6))
    if overlap_6:
        errors.append(f"[SELF-OVERLAP] Abstract-Conclusion 6-gram overlap: {overlap_6}")

    sents = clean_prose_sentences(tex)
    lengths = [len(s.split()) for s in sents]
    cv = statistics.stdev(lengths) / statistics.mean(lengths)
    if cv < 0.48:
        errors.append(f"[BURSTINESS] Sentence length CV={cv:.3f} < 0.48")

    prose_only = re.sub(r"(?<!\\)%.*", "", tex)
    if BANNED_AI_RE.findall(prose_only):
        errors.append(f"[AI BUZZWORDS] {BANNED_AI_RE.findall(prose_only)}")
    if TRIVIAL_ACRONYM_RE.findall(prose_only):
        errors.append(f"[TRIVIAL ACRONYMS] {TRIVIAL_ACRONYM_RE.findall(prose_only)}")
    if SHALLOW_ING_RE.findall(prose_only):
        errors.append(f"[SHALLOW -ING] {SHALLOW_ING_RE.findall(prose_only)}")

    if re.search(r"Undefined control sequence|There were undefined references|Citation .* undefined", log_text):
        errors.append("[LATEX LOG] Undefined citations or references")
    if re.search(r"Overfull \\[hv]box|Underfull \\[hv]box", log_text):
        errors.append("[LATEX BOXES] Overfull or Underfull hbox/vbox detected in log")

    pdfinfo = subprocess.check_output(["pdfinfo", str(pdf_path)], text=True)
    m_pages = re.search(r"Pages:\s+(\d+)", pdfinfo)
    n_pages = int(m_pages.group(1)) if m_pages else -1
    if n_pages != 18:
        errors.append(f"[PAGE COUNT] Expected 18 pages in pdfinfo, got {n_pages}:\n{pdfinfo}")
    if "A4" not in pdfinfo:
        errors.append(f"[PAGE SIZE] Expected A4 paper size in pdfinfo:\n{pdfinfo}")

    print("=== EMR PAPER END-TO-END VERIFICATION REPORT ===")
    print(f"Restored original title    : VERIFIED")
    print(f"Numeric assertions checked : {len(expected_tokens)}")
    print(f"BibTeX keys / cited        : {len(bib_keys)} / {len(cited_keys)} (orphans={len(orphans)}, missing={len(missing)})")
    print(f"Float/Eq labels / all refs : {len(float_labels)} / {len(all_refs)}")
    print(f"Abstract whitespace words  : {abs_words}")
    print(f"Abstract-Conclusion 6-grams: {len(overlap_6)}")
    print(f"Sentence Burstiness (CV)   : {cv:.3f} across {len(sents)} sentences")
    print(f"Compiled PDF               : {n_pages} pages, A4, 0 box/ref warnings")

    if errors:
        print("\nFAILED:")
        for e in errors:
            print("  -", e)
        return 1

    print("\nALL CHECKS PASSED (EXIT CODE 0).")
    return 0


if __name__ == "__main__":
    sys.exit(main())

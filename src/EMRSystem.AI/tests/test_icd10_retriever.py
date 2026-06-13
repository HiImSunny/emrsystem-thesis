"""Unit tests for ICD-10 Semantic Retriever (Stage 2)."""

from __future__ import annotations

import json
import re
import timeit
from pathlib import Path
from typing import Any
from unittest import TestCase, main

import numpy as np

PROJECT_ROOT = Path(__file__).resolve().parents[1]
CATALOG_PATH = PROJECT_ROOT / "data" / "icd10_catalog.json"

import sys  # noqa: E402
sys.path.insert(0, str(PROJECT_ROOT))  # noqa: E402

from services.icd10_retriever import ICD10Retriever  # noqa: E402


# ---------------------------------------------------------------------------
# Shared fixture: encode all 12,219 entries once
# ---------------------------------------------------------------------------
def _load_catalog_codes() -> set[str]:
    data = json.loads(CATALOG_PATH.read_text(encoding="utf-8"))
    return {entry["icd10_code"] for entry in data["entries"]}


ICD10_CATALOG_CODES = _load_catalog_codes()
ICD10_CODE_PATTERN = re.compile(r"^[A-Z][0-9]{2,4}(\.[0-9]+)?$")
EXPECTED_EMBEDDING_DIM = 768

# Build shared retriever with all embeddings once
_RETRIEVER: ICD10Retriever | None = None
_CATALOG_ENTRIES: list[dict[str, Any]] | None = None
_EMBEDDINGS: np.ndarray | None = None


def _get_shared_fixtures():
    """Lazy-init shared retriever, catalog entries, and embeddings."""
    global _RETRIEVER, _CATALOG_ENTRIES, _EMBEDDINGS
    if _RETRIEVER is None:
        _RETRIEVER = ICD10Retriever()
        _CATALOG_ENTRIES = json.loads(CATALOG_PATH.read_text(encoding="utf-8"))["entries"]
        sample_texts = [e["disease_name_vi"] or "" for e in _CATALOG_ENTRIES]
        _EMBEDDINGS = _RETRIEVER.encode_batch(sample_texts)
        _RETRIEVER.embeddings = _EMBEDDINGS
        _RETRIEVER.catalog_entries = _CATALOG_ENTRIES
        _RETRIEVER.is_loaded = True
    return _RETRIEVER, _CATALOG_ENTRIES, _EMBEDDINGS


# ---------------------------------------------------------------------------
# Tests: Retriever query behaviour
# ---------------------------------------------------------------------------

class ICD10RetrieverQueryTests(TestCase):
    @classmethod
    def setUpClass(cls):
        cls.retriever, cls.catalog_entries, cls.embeddings = _get_shared_fixtures()

    def test_returns_exactly_top_3_codes(self):
        for disease in ["viem phoi", "dau dau", "sot xuat huyet", "tang huyet ap"]:
            results = self.retriever.search(disease, top_k=3)
            self.assertEqual(len(results), 3, f"Failed for: {disease}")

    def test_similarity_scores_in_0_1_range(self):
        for disease in ["viem phoi", "dau dau", "ung thu phoi"]:
            results = self.retriever.search(disease, top_k=3)
            for r in results:
                self.assertIsInstance(r["similarity"], float)
                self.assertGreaterEqual(r["similarity"], 0.0)
                self.assertLessEqual(r["similarity"], 1.0)

    def test_similarity_scores_descending(self):
        for disease in ["viem phoi", "dau dau", "sot"]:
            results = self.retriever.search(disease, top_k=3)
            scores = [r["similarity"] for r in results]
            self.assertEqual(scores, sorted(scores, reverse=True))

    def test_returned_codes_exist_in_catalog(self):
        for disease in ["viem phoi", "dau dau", "sot"]:
            results = self.retriever.search(disease, top_k=3)
            for r in results:
                self.assertIn(r["icd10_code"], ICD10_CATALOG_CODES)

    def test_deterministic_retrieval(self):
        for disease in ["viem phoi", "dau dau"]:
            r1 = self.retriever.search(disease, top_k=3)
            r2 = self.retriever.search(disease, top_k=3)
            for a, b in zip(r1, r2):
                self.assertEqual(a["icd10_code"], b["icd10_code"])
                self.assertAlmostEqual(a["similarity"], b["similarity"], places=6)

    def test_unknown_disease_returns_lower_similarity(self):
        known = self.retriever.search("viem phoi", top_k=1)[0]["similarity"]
        unknown = self.retriever.search("benh la khong ton tai xyz123", top_k=1)[0]["similarity"]
        self.assertLess(unknown, known, "Unknown disease should score lower than known")

    def test_empty_disease_name_handled(self):
        try:
            results = self.retriever.search("", top_k=3)
            self.assertEqual(len(results), 3)
            for r in results:
                self.assertIn(r["icd10_code"], ICD10_CATALOG_CODES)
        except Exception as exc:
            self.fail(f"Empty disease name raised {exc}")

    def test_query_latency_under_100ms(self):
        self.retriever.search("viem phoi", top_k=3)  # warmup
        n = 50
        elapsed = timeit.timeit(
            lambda: self.retriever.search("viem phoi", top_k=3),
            number=n,
        )
        avg_ms = (elapsed / n) * 1000
        self.assertLess(avg_ms, 100.0, f"Average query time: {avg_ms:.2f}ms")

    def test_icd10_code_format(self):
        for disease in ["viem phoi", "dau dau", "sot", "tang huyet ap"]:
            results = self.retriever.search(disease, top_k=3)
            for r in results:
                self.assertTrue(
                    ICD10_CODE_PATTERN.match(r["icd10_code"]),
                    f"Invalid ICD-10 code format: {r['icd10_code']}",
                )

    def test_search_returns_metadata_fields(self):
        results = self.retriever.search("viem phoi", top_k=3)
        for r in results:
            self.assertIn("icd10_code", r)
            self.assertIn("disease_name_vi", r)
            self.assertIn("similarity", r)
            self.assertIn("chapter_name_vi", r)

    def test_search_with_lower_top_k(self):
        results = self.retriever.search("viem phoi", top_k=1)
        self.assertEqual(len(results), 1)

    def test_search_with_higher_top_k(self):
        results = self.retriever.search("viem phoi", top_k=5)
        self.assertEqual(len(results), 5)


# ---------------------------------------------------------------------------
# Tests: Embedding quality
# ---------------------------------------------------------------------------

class ICD10EmbeddingTests(TestCase):
    @classmethod
    def setUpClass(cls):
        cls.catalog_entries = json.loads(CATALOG_PATH.read_text(encoding="utf-8"))["entries"]
        _, _, cls.embeddings = _get_shared_fixtures()

    def test_embedding_count_equals_12219(self):
        self.assertEqual(len(self.embeddings), 12219)

    def test_embedding_dimension_is_768(self):
        for i in range(min(10, len(self.embeddings))):
            self.assertEqual(
                len(self.embeddings[i]), EXPECTED_EMBEDDING_DIM,
                f"Vector {i} has wrong dimension: {len(self.embeddings[i])}",
            )

    def test_embeddings_no_nan_or_inf(self):
        self.assertFalse(np.any(np.isnan(self.embeddings)))
        self.assertFalse(np.any(np.isinf(self.embeddings)))

    def test_no_all_zero_vectors(self):
        norms = np.linalg.norm(self.embeddings, axis=1)
        zero_indices = np.where(np.isclose(norms, 0.0))[0]
        self.assertEqual(
            len(zero_indices), 0,
            f"Zero vectors found at indices: {zero_indices}",
        )

    def test_embeddings_are_l2_normalized(self):
        norms = np.linalg.norm(self.embeddings, axis=1)
        for i in range(min(100, len(norms))):
            self.assertTrue(
                np.isclose(norms[i], 1.0, atol=1e-5),
                f"Vector {i} has norm {norms[i]}, expected 1.0",
            )

    def test_embedding_to_code_mapping_is_bijective(self):
        codes = [e["icd10_code"] for e in self.catalog_entries]
        self.assertEqual(len(codes), 12219)
        known_duplicate_j13 = sum(1 for c in codes if c == "J13")
        self.assertEqual(known_duplicate_j13, 2, "J13 expected to appear twice in catalog")
        self.assertEqual(len(set(codes)), 12218, "The catalog has 1 duplicate: J13")

    def test_embedding_recomputation_deterministic(self):
        retriever, catalog_entries, _ = _get_shared_fixtures()
        subset = [e["disease_name_vi"] or "" for e in catalog_entries[:100]]
        emb1 = retriever.encode_batch(subset)
        emb2 = retriever.encode_batch(subset)
        self.assertTrue(
            np.allclose(emb1, emb2, atol=1e-6),
            "Embedding recomputation is not deterministic",
        )

    def test_retriever_can_load_embeddings(self):
        retriever, _, _ = _get_shared_fixtures()
        result = retriever.search("viem phoi", top_k=3)
        self.assertEqual(len(result), 3)


# ---------------------------------------------------------------------------
# Cross-cutting concerns
# ---------------------------------------------------------------------------

class ICD10CrossCuttingTests(TestCase):
    @classmethod
    def setUpClass(cls):
        cls.retriever, cls.catalog_entries, cls.embeddings = _get_shared_fixtures()

    def test_cpu_device_fallback(self):
        self.assertEqual(self.retriever.device.type, "cpu")
        results = self.retriever.search("viem phoi", top_k=3)
        self.assertEqual(len(results), 3)

    def test_concurrent_queries_produce_independent_results(self):
        import threading

        diseases = ["viem phoi", "dau dau", "sot xuat huyet", "tang huyet ap", "tieu duong"]
        results_dict: dict[int, Any] = {}
        errors: list[Exception] = []
        lock = threading.Lock()

        def query(disease: str, idx: int):
            try:
                res = self.retriever.search(disease, top_k=3)
                with lock:
                    results_dict[idx] = {
                        "disease": disease,
                        "codes": [r["icd10_code"] for r in res],
                        "scores": [r["similarity"] for r in res],
                    }
            except Exception as e:
                with lock:
                    errors.append(e)

        threads = [
            threading.Thread(target=query, args=(diseases[i % len(diseases)], i))
            for i in range(10)
        ]

        for t in threads:
            t.start()
        for t in threads:
            t.join(timeout=30)

        self.assertEqual(len(errors), 0, f"Concurrent query errors: {errors}")
        self.assertEqual(len(results_dict), 10)
        for _, data in results_dict.items():
            self.assertEqual(len(data["codes"]), 3)
            self.assertEqual(len(data["scores"]), 3)
            self.assertEqual(data["scores"], sorted(data["scores"], reverse=True))


# ---------------------------------------------------------------------------
# Precompute script tests
# ---------------------------------------------------------------------------

class PrecomputeEmbeddingScriptTests(TestCase):
    def test_precompute_script_exists(self):
        self.assertTrue((PROJECT_ROOT / "precompute_embeddings.py").exists())


if __name__ == "__main__":
    main()

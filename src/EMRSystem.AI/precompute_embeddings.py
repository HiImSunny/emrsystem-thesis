"""Precompute ViHealthBERT embeddings for all 12,219 ICD-10 catalog entries.

Usage:
    python precompute_embeddings.py
    python precompute_embeddings.py --catalog data/icd10_catalog.json --output data/

Outputs:
    data/icd10_embeddings.npy  : (12219, 768) float32 L2-normalized embeddings
    data/icd10_index.json      : catalog metadata for each embedding index
"""

from __future__ import annotations

import argparse
import json
import time
from pathlib import Path
from typing import Any

import numpy as np

from services.icd10_retriever import ICD10Retriever


def precompute(
    catalog_path: str | Path,
    output_dir: str | Path,
    model_name: str = "demdecuong/vihealthbert-base-syllable",
    batch_size: int = 64,
) -> dict[str, Any]:
    """Precompute embeddings for all ICD-10 catalog entries.

    Parameters
    ----------
    catalog_path : str | Path
        Path to icd10_catalog.json.
    output_dir : str | Path
        Directory to write output files.
    model_name : str
        HuggingFace model name.
    batch_size : int
        Batch size for encoding.

    Returns
    -------
    dict[str, Any]
        Summary statistics.
    """
    catalog_path = Path(catalog_path)
    output_dir = Path(output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)

    embeddings_path = output_dir / "icd10_embeddings.npy"
    index_path = output_dir / "icd10_index.json"

    print(f"Loading catalog from {catalog_path}")
    catalog = json.loads(catalog_path.read_text(encoding="utf-8"))
    entries = catalog["entries"]
    total = len(entries)
    print(f"Loaded {total} catalog entries")

    # Extract disease names for encoding
    texts: list[str] = []
    for entry in entries:
        disease_name = entry.get("disease_name_vi") or ""
        texts.append(disease_name)

    # Load model and encode
    print(f"Loading model: {model_name}")
    t0 = time.time()
    retriever = ICD10Retriever(model_name=model_name)
    model_load_time = time.time() - t0
    print(f"Model loaded in {model_load_time:.2f}s")

    print(f"Encoding {total} texts (batch_size={batch_size})...")
    t0 = time.time()
    embeddings = retriever.encode_batch(texts, batch_size=batch_size)
    encode_time = time.time() - t0
    print(f"Encoding completed in {encode_time:.2f}s ({encode_time / total * 1000:.2f}ms per text)")

    # Validate embeddings
    assert embeddings.shape == (total, 768), f"Expected ({total}, 768), got {embeddings.shape}"
    assert not np.any(np.isnan(embeddings)), "Embeddings contain NaN!"
    assert not np.any(np.isinf(embeddings)), "Embeddings contain Inf!"

    norms = np.linalg.norm(embeddings, axis=1)
    assert np.allclose(norms, 1.0, atol=1e-5), "Embeddings not L2-normalized!"

    # Save embeddings
    print(f"Saving embeddings to {embeddings_path}")
    np.save(str(embeddings_path), embeddings)

    # Build index
    index_data = [
        {
            "icd10_code": e["icd10_code"],
            "disease_name_vi": e["disease_name_vi"],
            "chapter_name_vi": e["chapter_name_vi"],
            "chapter_code": e["chapter_code"],
        }
        for e in entries
    ]
    print(f"Saving index to {index_path}")
    index_path.write_text(
        json.dumps(index_data, ensure_ascii=False, indent=2),
        encoding="utf-8",
    )

    summary = {
        "catalog_size": total,
        "embedding_dim": 768,
        "model_name": model_name,
        "model_load_time_s": round(model_load_time, 2),
        "encode_time_s": round(encode_time, 2),
        "ms_per_text": round(encode_time / total * 1000, 2),
        "embeddings_path": str(embeddings_path),
        "index_path": str(index_path),
        "l2_normalized": True,
        "no_nan": True,
        "no_inf": True,
        "status": "success",
    }

    # Save summary
    summary_path = output_dir / "precompute_summary.json"
    summary_path.write_text(
        json.dumps(summary, ensure_ascii=False, indent=2),
        encoding="utf-8",
    )
    print(f"Summary saved to {summary_path}")

    return summary


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Precompute ViHealthBERT embeddings for ICD-10 catalog"
    )
    parser.add_argument(
        "--catalog",
        default="data/icd10_catalog.json",
        help="Path to icd10_catalog.json",
    )
    parser.add_argument(
        "--output",
        default="data",
        help="Output directory for embeddings and index",
    )
    parser.add_argument(
        "--model",
        default="demdecuong/vihealthbert-base-syllable",
        help="HuggingFace model name",
    )
    parser.add_argument(
        "--batch-size",
        type=int,
        default=64,
        help="Batch size for encoding",
    )
    args = parser.parse_args()

    summary = precompute(
        catalog_path=args.catalog,
        output_dir=args.output,
        model_name=args.model,
        batch_size=args.batch_size,
    )

    print("\nPrecomputation complete!")
    print(f"  Catalog size: {summary['catalog_size']}")
    print(f"  Embedding dim: {summary['embedding_dim']}")
    print(f"  Encode time: {summary['encode_time_s']}s")
    print(f"  Embeddings: {summary['embeddings_path']}")
    print(f"  Index: {summary['index_path']}")


if __name__ == "__main__":
    main()

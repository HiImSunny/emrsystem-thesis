"""ICD-10 Semantic Retriever using ViHealthBERT embeddings + cosine similarity."""

from __future__ import annotations

from pathlib import Path
from typing import Any
import json

import numpy as np
import torch
from transformers import AutoModel, AutoTokenizer

MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
EXPECTED_DIM = 768


class ICD10Retriever:
    """ViHealthBERT-based semantic search over the 12,219-entry ICD-10 catalog.

    Parameters
    ----------
    model_name : str
        HuggingFace model name for ViHealthBERT.
    device : str | None
        Torch device ("cpu", "cuda", etc.). Auto-detected if None.
    """

    def __init__(
        self,
        model_name: str = MODEL_NAME,
        device: str | None = None,
    ):
        if device is None:
            device = "cuda" if torch.cuda.is_available() else "cpu"
        self.device = torch.device(device)
        self.model_name = model_name

        self.tokenizer: Any = AutoTokenizer.from_pretrained(model_name)
        self.model: Any = AutoModel.from_pretrained(model_name)
        self.model.to(self.device)
        self.model.eval()

        # Loaded after precomputation or manual assignment
        self.embeddings: np.ndarray | None = None
        self.catalog_entries: list[dict[str, Any]] | None = None
        self.is_loaded: bool = False

    # ------------------------------------------------------------------
    # Encoding
    # ------------------------------------------------------------------

    @torch.no_grad()
    def encode(self, text: str) -> np.ndarray:
        """Encode a single text string into a 768-dim L2-normalized embedding.

        Parameters
        ----------
        text : str
            Input text to encode.

        Returns
        -------
        np.ndarray
            Shape (768,) float32 embedding, L2-normalized.
        """
        inputs = self.tokenizer(
            text,
            return_tensors="pt",
            truncation=True,
            padding=True,
            max_length=256,
        ).to(self.device)

        outputs = self.model(**inputs)
        last_hidden = outputs.last_hidden_state  # (1, seq_len, 768)
        attention_mask = inputs["attention_mask"]  # (1, seq_len)

        # Mean pooling
        input_mask_expanded = (
            attention_mask.unsqueeze(-1).expand(last_hidden.size()).float()
        )
        sum_embeddings = torch.sum(last_hidden * input_mask_expanded, dim=1)
        sum_mask = torch.clamp(input_mask_expanded.sum(dim=1), min=1e-9)
        embedding = sum_embeddings / sum_mask  # (1, 768)

        # L2 normalize
        embedding = embedding / embedding.norm(p=2, dim=1, keepdim=True)

        return embedding.cpu().numpy().flatten().astype(np.float32)

    def encode_batch(self, texts: list[str], batch_size: int = 64) -> np.ndarray:
        """Encode a list of texts into a matrix of L2-normalized embeddings.

        Parameters
        ----------
        texts : list[str]
            List of text strings to encode.
        batch_size : int
            Number of texts to encode per batch.

        Returns
        -------
        np.ndarray
            Shape (N, 768) float32 matrix, each row L2-normalized.
        """
        all_embeddings: list[np.ndarray] = []
        for i in range(0, len(texts), batch_size):
            batch = texts[i: i + batch_size]
            inputs = self.tokenizer(
                batch,
                return_tensors="pt",
                truncation=True,
                padding=True,
                max_length=256,
            ).to(self.device)

            with torch.no_grad():
                outputs = self.model(**inputs)
                last_hidden = outputs.last_hidden_state
                attention_mask = inputs["attention_mask"]

                input_mask_expanded = (
                    attention_mask.unsqueeze(-1).expand(last_hidden.size()).float()
                )
                sum_embeddings = torch.sum(last_hidden * input_mask_expanded, dim=1)
                sum_mask = torch.clamp(input_mask_expanded.sum(dim=1), min=1e-9)
                batch_embeds = sum_embeddings / sum_mask
                batch_embeds = batch_embeds / batch_embeds.norm(p=2, dim=1, keepdim=True)

            all_embeddings.append(batch_embeds.cpu().numpy())

        return np.concatenate(all_embeddings, axis=0).astype(np.float32)

    # ------------------------------------------------------------------
    # Search
    # ------------------------------------------------------------------

    def search(
        self,
        disease_name: str,
        top_k: int = 3,
    ) -> list[dict[str, Any]]:
        """Search for top-k ICD-10 codes matching a disease name.

        Parameters
        ----------
        disease_name : str
            Vietnamese disease name to search for.
        top_k : int
            Number of results to return (default 3).

        Returns
        -------
        list[dict[str, Any]]
            List of dicts with keys: icd10_code, disease_name_vi,
            similarity, chapter_name_vi.
        """
        if not self.is_loaded or self.embeddings is None or self.catalog_entries is None:
            raise RuntimeError(
                "ICD10Retriever not loaded. Call load() or assign "
                "embeddings and catalog_entries first."
            )

        # Encode query
        query_embedding = self.encode(disease_name)  # (768,)

        # Cosine similarity via dot product (both L2-normalized)
        similarities = np.dot(self.embeddings, query_embedding)  # (12219,)

        # Get top-k indices
        top_indices = np.argsort(similarities)[::-1][:top_k]

        results: list[dict[str, Any]] = []
        for idx in top_indices:
            entry = self.catalog_entries[idx]
            results.append({
                "icd10_code": entry["icd10_code"],
                "disease_name_vi": entry["disease_name_vi"],
                "similarity": float(similarities[idx]),
                "chapter_name_vi": entry["chapter_name_vi"],
            })

        return results

    # ------------------------------------------------------------------
    # Load / Save
    # ------------------------------------------------------------------

    @classmethod
    def load(
        cls,
        embeddings_path: str | Path,
        index_path: str | Path,
        model_name: str = MODEL_NAME,
        device: str | None = None,
    ) -> ICD10Retriever:
        """Load precomputed embeddings and catalog index into a retriever.

        Parameters
        ----------
        embeddings_path : str | Path
            Path to .npy file with precomputed embeddings (N x 768).
        index_path : str | Path
            Path to .json file with catalog index metadata.
        model_name : str
            HuggingFace model name.
        device : str | None
            Torch device.

        Returns
        -------
        ICD10Retriever
            Loaded retriever instance.
        """

        retriever = cls(model_name=model_name, device=device)
        retriever.embeddings = np.load(str(embeddings_path)).astype(np.float32)
        retriever.catalog_entries = json.loads(
            Path(index_path).read_text(encoding="utf-8")
        )
        retriever.is_loaded = True
        return retriever

    def save_embeddings(
        self,
        embeddings_path: str | Path,
        index_path: str | Path,
    ) -> None:
        """Save precomputed embeddings and index to disk.

        Parameters
        ----------
        embeddings_path : str | Path
            Output path for .npy file.
        index_path : str | Path
            Output path for .json file.
        """
        if self.embeddings is None or self.catalog_entries is None:
            raise RuntimeError("No embeddings or catalog entries to save.")

        np.save(str(embeddings_path), self.embeddings)

        index_data = [
            {
                "icd10_code": e["icd10_code"],
                "disease_name_vi": e["disease_name_vi"],
                "chapter_name_vi": e["chapter_name_vi"],
                "chapter_code": e["chapter_code"],
            }
            for e in self.catalog_entries
        ]
        Path(index_path).write_text(
            json.dumps(index_data, ensure_ascii=False, indent=2),
            encoding="utf-8",
        )

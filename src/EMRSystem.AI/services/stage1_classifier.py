"""Stage 1: ViHealthBERT Disease Classifier (603-class).

Loads a fine-tuned ViHealthBERT model from models/stage1_603/ and provides
inference for disease name prediction from Vietnamese clinical text.
"""

from __future__ import annotations

import time
from pathlib import Path
from typing import Any

import joblib
import numpy as np
import torch
from transformers import AutoModelForSequenceClassification, AutoTokenizer


REQUIRED_FILES = [
    "config.json",
    "model.safetensors",
    "label_encoder.pkl",
    "label_classes.txt",
]


class Stage1Classifier:
    """ViHealthBERT-based 603-class disease name classifier.

    Parameters
    ----------
    model_dir : str | Path
        Path to the directory containing the Stage 1 model artifacts.
    device : str | None
        Torch device. Auto-detected if None.
    """

    def __init__(
        self,
        model_dir: str | Path,
        device: str | None = None,
    ):
        self.model_dir = Path(model_dir)
        if device is None:
            device = "cuda" if torch.cuda.is_available() else "cpu"
        self.device = torch.device(device)

        self.model: Any = None
        self.tokenizer: Any = None
        self.label_encoder: Any = None
        self.label_classes: list[str] = []
        self.is_loaded: bool = False
        self.load_error: str | None = None

        self._load_model()

    # ------------------------------------------------------------------
    # Loading
    # ------------------------------------------------------------------

    def _load_model(self) -> None:
        """Attempt to load the Stage 1 model from disk."""
        if not self.model_dir.exists():
            self.is_loaded = False
            self.load_error = (
                f"Stage 1 model directory not found: {self.model_dir}. "
                "Train the model with train_stage1_603.py first."
            )
            return

        # Check required files
        missing_files = [
            f for f in REQUIRED_FILES
            if not (self.model_dir / f).exists()
        ]
        if missing_files:
            self.is_loaded = False
            self.load_error = (
                f"Stage 1 model missing required files: {', '.join(missing_files)}"
            )
            return

        try:
            # Load label encoder and classes
            self.label_encoder = joblib.load(
                str(self.model_dir / "label_encoder.pkl")
            )
            self.label_classes = (
                (self.model_dir / "label_classes.txt")
                .read_text(encoding="utf-8")
                .strip()
                .splitlines()
            )

            # Load tokenizer and model
            self.tokenizer = AutoTokenizer.from_pretrained(
                str(self.model_dir),
                use_fast=False,
            )
            self.model = AutoModelForSequenceClassification.from_pretrained(
                str(self.model_dir),
            )
            self.model.to(self.device)
            self.model.eval()

            self.is_loaded = True
            self.load_error = None

        except Exception as exc:
            self.is_loaded = False
            self.load_error = f"Failed to load Stage 1 model: {exc}"

    # ------------------------------------------------------------------
    # Inference
    # ------------------------------------------------------------------

    @torch.no_grad()
    def predict(self, text: str, top_k: int = 3) -> list[dict[str, Any]]:
        """Predict top-k disease names from clinical text.

        Parameters
        ----------
        text : str
            Vietnamese clinical text input.
        top_k : int
            Number of top predictions to return (default 3).

        Returns
        -------
        list[dict[str, Any]]
            List of dicts with keys `disease` (str) and `confidence` (float).
            Sorted by confidence descending.

        Raises
        ------
        RuntimeError
            If the model is not loaded.
        ValueError
            If input text is empty or whitespace-only.
        """
        if not self.is_loaded:
            raise RuntimeError(self.load_error or "Stage 1 model not loaded")

        if not text or not text.strip():
            raise ValueError("Input text must not be empty")

        inputs = self.tokenizer(
            text,
            return_tensors="pt",
            truncation=True,
            padding=True,
            max_length=128,
        ).to(self.device)

        outputs = self.model(**inputs)
        logits = outputs.logits

        # Softmax to get probabilities
        probabilities = torch.softmax(logits, dim=-1)
        probs_np = probabilities.cpu().numpy().flatten()

        # Get top-k indices
        top_indices = np.argsort(probs_np)[::-1][:top_k]

        predictions: list[dict[str, Any]] = []
        for idx in top_indices:
            disease_name = (
                self.label_classes[idx]
                if idx < len(self.label_classes)
                else f"LABEL_{idx}"
            )
            predictions.append({
                "disease": disease_name,
                "confidence": float(round(probs_np[idx], 6)),
            })

        return predictions

    def predict_with_timing(
        self, text: str, top_k: int = 3
    ) -> tuple[list[dict[str, Any]], float]:
        """Predict and return results with inference time.

        Parameters
        ----------
        text : str
            Vietnamese clinical text input.
        top_k : int
            Number of top predictions to return.

        Returns
        -------
        tuple[list[dict[str, Any]], float]
            Predictions and inference time in milliseconds.
        """
        t0 = time.perf_counter()
        predictions = self.predict(text, top_k=top_k)
        elapsed_ms = (time.perf_counter() - t0) * 1000.0
        return predictions, elapsed_ms

    # ------------------------------------------------------------------
    # Info
    # ------------------------------------------------------------------

    def get_info(self) -> dict[str, Any]:
        """Return metadata about the Stage 1 classifier."""
        num_classes = len(self.label_classes) if self.label_classes else 0
        return {
            "model": "ViHealthBERT",
            "type": "text-classification",
            "num_classes": num_classes,
            "is_loaded": self.is_loaded,
            "device": self.device.type,
            "error": self.load_error,
        }

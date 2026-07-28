"""Clinical routing service using fine-tuned ViHealthBERT.

POST /api/clinical-routing

Input: {"clinical_text": "..."}
Output: {"group": "...", "confidence": 0.0, "confidence_level": "...", "show_suggestion": true|false}
"""
from __future__ import annotations
import json, os, logging, warnings
from pathlib import Path

import numpy as np
import torch
import torch.nn as nn
from transformers import AutoTokenizer, AutoModel

warnings.filterwarnings("ignore")

_logger = logging.getLogger(__name__)

MODEL_DIR = Path(__file__).resolve().parent.parent / "models" / "routing_classifier"
MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
NUM_CLASSES = 15

CLASS_LABELS = [
    "Cơ xương khớp", "Da liễu", "Hô hấp", "Khác",
    "Mắt Tai", "Nhiễm trùng", "Nội tiết", "Sản phụ",
    "Thần kinh", "Tim mạch", "Tiêu hóa", "Tiết niệu Sinh dục",
    "Triệu chứng", "Tâm thần", "Ung bướu",
]

class BertClassifier(nn.Module):
    def __init__(self, n_classes=NUM_CLASSES, dim=768):
        super().__init__()
        self.bert = AutoModel.from_pretrained(MODEL_NAME)
        self.dropout = nn.Dropout(0.3)
        self.classifier = nn.Linear(dim, n_classes)

    def forward(self, input_ids, attention_mask):
        out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
        return self.classifier(self.dropout(out.last_hidden_state[:, 0, :]))

class ClinicalRoutingService:
    """Load-once, serve-many clinical routing classifier."""

    def __init__(self):
        self.device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
        self.model = None
        self.tokenizer = None
        self.loaded = False

    def load(self):
        """Load model and tokenizer."""
        self.tokenizer = AutoTokenizer.from_pretrained(MODEL_NAME)
        self.model = BertClassifier(NUM_CLASSES).to(self.device)

        # Load fine-tuned ViHealthBERT weights (end-to-end trained on GPU)
        bert_path = MODEL_DIR / "bert_weights.pt"
        if bert_path.exists() and bert_path.stat().st_size > 0:
            missing, unexpected = self.model.bert.load_state_dict(
                torch.load(bert_path, map_location=self.device, weights_only=True),
                strict=False
            )
            _logger.info("  Loaded fine-tuned ViHealthBERT weights from %s", bert_path)
            if missing: print(f"    Missing keys: {len(missing)}")
            if unexpected: print(f"    Unexpected keys: {len(unexpected)}")
        else:
            _logger.warning("  WARNING: No fine-tuned BERT weights at %s", bert_path)

        # Load trained classifier head
        head_path = MODEL_DIR / "classifier_head.pt"
        if head_path.exists() and head_path.stat().st_size > 0:
            head_state = torch.load(head_path, map_location=self.device, weights_only=True)
            self.model.classifier.load_state_dict(head_state)
            _logger.info("  Loaded trained classifier head from %s", head_path)
        else:
            _logger.warning("  WARNING: No trained classifier head found at %s", head_path)

        self.model.eval()
        self.loaded = True

    @torch.no_grad()
    def predict(self, clinical_text: str) -> dict:
        if not self.loaded:
            self.load()

        enc = self.tokenizer(
            clinical_text,
            padding="max_length",
            truncation=True,
            max_length=128,
            return_tensors="pt",
        )
        input_ids = enc["input_ids"].to(self.device)
        attention_mask = enc["attention_mask"].to(self.device)

        logits = self.model(input_ids, attention_mask)
        probs = torch.softmax(logits, dim=1)[0]
        max_prob = float(probs.max())
        pred_idx = int(probs.argmax())
        group = CLASS_LABELS[pred_idx]

        # Confidence level
        if max_prob >= 0.90:
            level = "high"
            show = True
        elif max_prob >= 0.70:
            level = "moderate"
            show = True
        else:
            level = "low"
            show = False

        return {
            "group": group,
            "confidence": round(max_prob, 4),
            "confidence_level": level,
            "show_suggestion": show,
            "disclaimer": "Nội dung do AI tạo, chỉ mang tính hỗ trợ phân luồng ban đầu; không thay thế quyết định chuyên môn của bác sĩ.",
        }


# Singleton for Flask
_service: ClinicalRoutingService | None = None


def get_routing_service() -> ClinicalRoutingService:
    global _service
    if _service is None or not _service.loaded:
        _service = ClinicalRoutingService()
        _service.load()
    return _service

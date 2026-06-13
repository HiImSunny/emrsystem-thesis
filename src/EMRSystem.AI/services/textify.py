"""
Textify module: Converts UI form fields into Vietnamese clinical text strings
for NLP model input.

Fields handled:
- chief_complaint (ly do kham)
- symptom_ids -> symptom names (trieu chung)
- clinical_notes (ghi chu lam sang)
- vitals: temperature, blood_pressure, heart_rate, respiratory_rate (sinh hieu)
"""

from __future__ import annotations

import json
from pathlib import Path

_BASE_DIR = Path(__file__).resolve().parents[1]
_DATA_DIR = _BASE_DIR / "data"


def _load_symptom_vocabulary() -> dict[int, str]:
    """Load symptom vocabulary and return {symptom_id: symptom_name} map."""
    path = _DATA_DIR / "symptom_vocabulary.json"
    if not path.exists():
        raise FileNotFoundError(
            f"symptom_vocabulary.json not found at {path}. "
            "Cannot map symptom IDs to names."
        )
    payload = json.loads(path.read_text(encoding="utf-8"))
    return {
        item["symptom_id"]: item["symptom_name"]
        for item in payload.get("symptoms", [])
    }


def _lookup_symptom_names(symptom_ids: list[int] | None) -> str:
    """Convert symptom IDs to comma-separated Vietnamese symptom names."""
    if not symptom_ids:
        return ""

    vocab = _load_symptom_vocabulary()
    names: list[str] = []
    for sid in symptom_ids:
        name = vocab.get(sid)
        if name:
            names.append(name)

    return ", ".join(names)


def _format_vitals_text(
    temperature: float | None = None,
    blood_pressure: str | None = None,
    heart_rate: int | None = None,
    respiratory_rate: int | None = None,
) -> str:
    """Format vital signs as a readable Vietnamese string."""
    parts: list[str] = []

    if temperature is not None:
        parts.append(f"Nhiet do {temperature}C")
    if blood_pressure:
        # blood_pressure format is typically "120/80" or "120/80 mmHg"
        bp = blood_pressure.replace(" mmHg", "").strip()
        parts.append(f"Huyet ap {bp}")
    if heart_rate is not None:
        parts.append(f"Nhip tim {heart_rate} l/p")
    if respiratory_rate is not None:
        parts.append(f"Nhip tho {respiratory_rate} l/p")

    if not parts:
        return ""

    return "Sinh hieu: " + ", ".join(parts)


def textify(
    chief_complaint: str | None = None,
    symptom_ids: list[int] | None = None,
    clinical_notes: str | None = None,
    temperature: float | None = None,
    blood_pressure: str | None = None,
    heart_rate: int | None = None,
    respiratory_rate: int | None = None,
    age: int | None = None,
    gender: str | None = None,
) -> str:
    """
    Convert UI form fields into a coherent Vietnamese clinical text string.

    Parameters
    ----------
    chief_complaint : str, optional
        The patient's chief complaint (ly do kham).
    symptom_ids : list[int], optional
        List of symptom IDs to look up in the vocabulary.
    clinical_notes : str, optional
        Free-text clinical notes (ghi chu lam sang).
    temperature : float, optional
        Body temperature in Celsius.
    blood_pressure : str, optional
        Blood pressure reading (e.g., "120/80").
    heart_rate : int, optional
        Heart rate in beats per minute.
    respiratory_rate : int, optional
        Respiratory rate in breaths per minute.
    age : int, optional
        Patient age in years.
    gender : str, optional
        Patient gender.

    Returns
    -------
    str
        Coherent Vietnamese clinical text. Empty fields are omitted.
        Returns an empty string if all fields are empty/None.
    """
    parts: list[str] = []

    # Chief complaint
    if chief_complaint:
        chief = chief_complaint.strip()
        if chief:
            parts.append(f"Ly do kham: {chief}")

    # Symptoms - look up names from vocabulary
    symptom_names = _lookup_symptom_names(symptom_ids)
    if symptom_names:
        parts.append(f"Trieu chung: {symptom_names}")

    # Age and gender
    if age is not None:
        parts.append(f"Tuoi: {age}")
    if gender:
        g = gender.strip()
        if g:
            parts.append(f"Gioi tinh: {g}")

    # Clinical notes
    if clinical_notes:
        notes = clinical_notes.strip()
        if notes:
            parts.append(f"Ghi chu lam sang: {notes}")

    # Vital signs
    vitals_text = _format_vitals_text(
        temperature=temperature,
        blood_pressure=blood_pressure,
        heart_rate=heart_rate,
        respiratory_rate=respiratory_rate,
    )
    if vitals_text:
        parts.append(vitals_text)

    return ". ".join(parts)

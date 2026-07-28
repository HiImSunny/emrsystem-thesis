"""Test clinical routing service."""
import sys
sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, ".")
from services.clinical_routing import get_routing_service, CLASS_LABELS

s = get_routing_service()
tests = [
    "Toi bi dau dau, sot va ho nhieu",
    "Toi dau nguc trai, kho tho khi gang suc",
    "Toi tieu nhieu, khat nuoc, sut can",
    "Toi dau bung vung thuong vi, buon non",
    "Toi bi ngua, noi man do khap nguoi",
]
for t in tests:
    r = s.predict(t)
    show = "HIEN THI" if r["show_suggestion"] else "an"
    print("  [%20s] conf=%.2f [%7s] (%s) | %s" % (r["group"], r["confidence"], r["confidence_level"], show, t[:40]))

"""Test clinical routing with proper Vietnamese diacritics."""
import sys
sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, ".")
from services.clinical_routing import get_routing_service

s = get_routing_service()
tests = [
    "Tôi bị đau đầu, sốt và ho nhiều",
    "Tôi đau ngực trái, khó thở khi gắng sức",
    "Tôi tiểu nhiều, khát nước, sụt cân",
    "Tôi đau bụng vùng thượng vị, buồn nôn",
    "Tôi bị ngứa, nổi mẩn đỏ khắp người",
    "Tôi đau khớp gối, sưng đỏ, khó vận động",
    "Tôi bị chóng mặt, hoa mắt, ù tai",
]
for t in tests:
    r = s.predict(t)
    show = "HIEN THI" if r["show_suggestion"] else "an"
    print("  [%20s] conf=%.2f [%7s] (%s) | %s" % (
        r["group"], r["confidence"], r["confidence_level"], show, t[:50]))

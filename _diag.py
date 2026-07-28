filepath = r"D:\Code Project\Website Coding\Code - Luận Văn\emr-system\paper1_emr_ai_v2.tex"
with open(filepath, "rb") as f:
    content = f.read()
crlf = content.count(b"\r\n")
lf = content.count(b"\n") - crlf
print(f"CRLF: {crlf}, LF-only: {lf}")
text = content.decode("utf-8")
idx = text.find("Keyword matching guarantees")
if idx != -1:
    chunk = text[idx:idx+200]
    for i, c in enumerate(chunk):
        if ord(c) > 127:
            print(f"  non-ascii[{i}] = U+{ord(c):04X}")
    print("CHUNK:", repr(chunk[:120]))
else:
    print("Guarantees NOT FOUND")
idx2 = text.find("\item \textbf{Completeness")
if idx2 != -1:
    chunk2 = text[idx2:idx2+300]
    print("FORMULA CHUNK:", repr(chunk2[:250]))

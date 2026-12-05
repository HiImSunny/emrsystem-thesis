#!/usr/bin/env python3
"""Convert the LNCS LaTeX paper to a Word .docm built on templates/splnproc2501.docm.

Pipeline:
  tex -> cleaned tex (cites/refs resolved from .aux, figures rasterised, tabularx
  flattened) -> pandoc with an LNCS reference docx -> inject macro-enabled content
  type -> .docm

Usage:
  scripts/tex2docm.py paper1_emr_ai_v5.tex paper1_emr_ai_v5.aux out.docm
  scripts/tex2docm.py chk.tex chk.aux out.docm
"""
import os
import re
import shutil
import subprocess
import sys
import tempfile
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TEMPLATE = os.path.join(ROOT, "templates", "splnproc2501.docm")
PANDOC = os.path.expanduser("~/.local/bin/pandoc")
TEXTWIDTH_IN = 4.8  # LNCS text width

PANDOC_STYLES = {
    "papertitle": "Title",
    "p1a": "Body Text",
    "tablecaption": "Table Caption",
    "figurecaption": "Image Caption",
    "referenceitem": "Bibliography",
    "keywords": "Keywords",
    "abstract": "Abstract",
    "author": "Author",
}
TABLE_STYLE = (
    '<w:style w:type="table" w:styleId="Table"><w:name w:val="Table"/>'
    '<w:basedOn w:val="TableNormal"/><w:tblPr><w:tblBorders>'
    '<w:top w:val="single" w:sz="8" w:space="0" w:color="auto"/>'
    '<w:left w:val="none" w:sz="0" w:space="0" w:color="auto"/>'
    '<w:bottom w:val="single" w:sz="8" w:space="0" w:color="auto"/>'
    '<w:right w:val="none" w:sz="0" w:space="0" w:color="auto"/>'
    '<w:insideH w:val="single" w:sz="4" w:space="0" w:color="auto"/>'
    '<w:insideV w:val="none" w:sz="0" w:space="0" w:color="auto"/>'
    '</w:tblBorders><w:tblCellMar>'
    '<w:top w:w="10" w:type="dxa"/><w:left w:w="60" w:type="dxa"/>'
    '<w:bottom w:w="10" w:type="dxa"/><w:right w:w="60" w:type="dxa"/>'
    '</w:tblCellMar></w:tblPr><w:rPr><w:sz w:val="15"/></w:rPr></w:style>'
)


def make_reference_docx(path):
    """Template docm -> docx whose styles carry the names pandoc looks for."""
    zin = zipfile.ZipFile(TEMPLATE)
    zout = zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED)
    for item in zin.infolist():
        data = zin.read(item.filename)
        if item.filename == "word/styles.xml":
            x = data.decode("utf-8")
            for sid, name in PANDOC_STYLES.items():
                pat = re.compile(
                    r'(<w:style [^>]*w:styleId="%s"[^>]*>\s*<w:name w:val=")[^"]*(")'
                    % re.escape(sid)
                )
                x = pat.sub(lambda m: m.group(1) + name + m.group(2), x, count=1)
            m = re.search(r'<w:style [^>]*w:styleId="p1a".*?</w:style>', x, re.S)
            if m:
                block = m.group(0)
                for sid, name in (("FirstParagraph", "First Paragraph"),
                                  ("Compact", "Compact")):
                    copy = block.replace('w:styleId="p1a"', 'w:styleId="%s"' % sid, 1)
                    copy = re.sub(r'(<w:name w:val=")[^"]*(")',
                                  lambda mm: mm.group(1) + name + mm.group(2), copy, count=1)
                    x = x.replace(block, block + copy, 1)
            x = x.replace("</w:styles>", TABLE_STYLE + "</w:styles>")
            data = x.encode("utf-8")
        zout.writestr(item, data)
    zout.close()


def plain(s):
    """Crude LaTeX -> plain text for reference lists."""
    s = re.sub(r"\\providecommand\{[^}]*\}\{[^}]*\}\{[^}]*\}", "", s)
    s = re.sub(r"\\url\{([^}]*)\}", r"\1", s)
    s = re.sub(r"\\href\{[^}]*\}\{([^}]*)\}", r"\1", s)
    for _ in range(3):
        s = re.sub(r"\\(?:emph|textit|textbf|texttt|textsc|textrm|textsuperscript)\{([^{}]*)\}",
                   r"\1", s)
    s = s.replace(r"\%", "%").replace(r"\&", "&").replace(r"\_", "_").replace(r"\#", "#")
    s = re.sub(r"\\doi\{([^}]*)\}", r"\1", s)
    s = s.replace("---", "\u2014").replace("--", "\u2013").replace("~", " ")
    s = s.replace("{", "").replace("}", "")
    s = re.sub(r"\s+", " ", s)
    return s.strip()


def read(path):
    with open(path, encoding="utf-8") as fh:
        return fh.read()


def bibliography(tex, bbl_path, aux):
    """Return [(number, text)] for the reference list."""
    if bbl_path and os.path.exists(bbl_path):
        entries = re.split(r"\\bibitem\{([^}]*)\}", read(bbl_path))[1:]
    else:
        body = tex[tex.index(r"\begin{thebibliography}"):tex.index(r"\end{thebibliography}")]
        entries = re.split(r"\\bibitem\{([^}]*)\}", body)[1:]
    num = {}
    for m in re.finditer(r"\\bibcite\{([^}]*)\}\{(\d+)\}", aux):
        num[m.group(1)] = int(m.group(2))
    out, order = [], 0
    for i in range(0, len(entries), 2):
        key, text = entries[i], entries[i + 1]
        order += 1
        out.append((num.get(key, order), plain(text)))
    expected = len(num) if num else len(out)
    assert len(out) == expected, "reference count %d != %d" % (len(out), expected)
    return sorted(out)


def figure(path_map, spec, src):
    """Rasterise a PDF figure once and return an absolute PNG path."""
    path = os.path.join(ROOT, src) if not os.path.isabs(src) else src
    if path.lower().endswith(".pdf"):
        png = os.path.join(path_map["dir"], os.path.basename(src)[:-4] + ".png")
        if not os.path.exists(png):
            subprocess.run(["pdftoppm", "-png", "-r", "300", "-singlefile", path,
                            png[:-4]], check=True)
        path = png
    return path


def clean_tex(tex, aux, fig_dir):
    # --- title block -------------------------------------------------------
    title = plain(re.search(r"\\title\{(.*?)\}\s*\n", tex, re.S).group(1))
    author_raw = re.search(r"\\author\{(.*?)\}\s*\n", tex, re.S).group(1)
    author_raw = re.sub(r"\[0009[^\]]*\]", "", author_raw)
    author_raw = re.sub(r"\\mbox\{([^}]*)\}", r"\1", author_raw)
    author_raw = re.sub(r"\\inst\{\d+\}", "", author_raw)
    author = plain(re.sub(r"\\and", ",", author_raw))
    author = re.sub(r"\s+,", ",", author).replace(" ,", ",")
    author = re.sub(r"\s{2,}", " ", author)
    institute = re.search(r"\\institute\{(.*?)\}\s*\n", tex, re.S)
    affils = []
    if institute:
        a = institute.group(1)
        for part in re.split(r"\\and", a):
            part = re.sub(r"\\\\", " ", part)
            part = re.sub(r"\\email\{([^}]*)\}", r"\1", part)
            affils.append(plain(part))

    # --- body --------------------------------------------------------------
    body = tex[tex.index(r"\maketitle") + len(r"\maketitle"):]
    for marker in (r"\bibliographystyle", r"\begin{thebibliography}"):
        if marker in body:
            body = body[: body.index(marker)]
    body = re.sub(r"\\end\{document\}.*$", "", body, flags=re.S)
    # --- abstract ----------------------------------------------------------
    am = re.search(r"\\begin\{abstract\}(.*?)\\end\{abstract\}", body, re.S)
    abstract_tex = re.sub(r"\s+", " ", am.group(1)).strip() if am else ""
    if am:
        body = body.replace(am.group(0), "")
    body = re.sub(r"\\renewcommand\{\\abstractname\}\{[^}]*\}", "", body)

    # --- tabularx -> tabular ----------------------------------------------
    def spec(m):
        cols = re.sub(r">\{[^}]*\}", "", m.group(1))
        cols = cols.replace("Y", "p{0.18\\textwidth}")
        return r"\begin{tabular}{" + cols + "}"
    body = re.sub(r"\\begin\{tabularx\}\{[^}]*\}\{((?:[^{}]|\{[^{}]*\})*)\}", spec, body)
    body = body.replace(r"\end{tabularx}", r"\end{tabular}")

    # --- figures -----------------------------------------------------------
    def pic(m):
        width, src = float(m.group(1)), m.group(2)
        return r"\includegraphics[width=%.2fin]{%s}" % (
            width * TEXTWIDTH_IN, figure(fig_dir, m.group(1), src))
    body = re.sub(r"\\includegraphics\[width=([0-9.]+)\\textwidth\]\{([^}]+)\}", pic, body)

    # --- citations and cross references -----------------------------------
    num = {}
    for m in re.finditer(r"\\bibcite\{([^}]*)\}\{(\d+)\}", aux):
        num[m.group(1)] = m.group(2)
    body = re.sub(r"\\cite\{([^}]*)\}",
                  lambda m: "[" + ",".join(num.get(k.strip(), "?")
                                           for k in m.group(1).split(",")) + "]", body)
    labels = {}
    for m in re.finditer(r"\\newlabel\{([^}]*)\}\{\{([^}]*)\}", aux):
        labels[m.group(1)] = m.group(2)
    body = re.sub(r"\\(?:page|auto)?ref\{([^}]*)\}",
                  lambda m: labels.get(m.group(1), "??"), body)

    # --- commands pandoc should not see -----------------------------------
    for pat in (r"\\titlerunning\{[^}]*\}", r"\\authorrunning\{[^}]*\}",
                r"\\label\{[^}]*\}", r"\\keywords\{[^}]*\}", r"\\inst\{\d+\}",
                r"\\renewcommand\{[^}]*\}\{[^}]*\}", r"\\setlength\{[^}]*\}\{[^}]*\}",
                r"\\vspace\{[^}]*\}", r"\\emergencystretch=\S+", r"\\allowbreak",
                r"\\footnotesize", r"\\small", r"\\centering", r"\\noindent",
                r"\\bibliographystyle\{[^}]*\}", r"\\bibliography\{[^}]*\}"):
        body = re.sub(pat, "", body)
    body = body.replace(r"\mbox{", "{").replace(r"\hfill", "")
    body = re.sub(r"(\\begin\{(?:figure|table)\})\[[^\]]*\]", r"\1", body)
    # run-in paragraph headings -> bold lead-in of the following paragraph
    body = re.sub(r"\\paragraph\{([^{}]*)\}\s*\n*", r"\\textbf{\1} ", body)

    head = "\\documentclass{article}\n\\begin{document}\n"
    head += "\\title{%s}\n\\author{%s}\n\\date{}\n\\maketitle\n" % (title, author)
    head += "".join("AFFIL:%s\n\n" % a for a in affils)
    kw = re.search(r"\\keywords\{([^}]*)\}", tex)
    kw_text = ""
    if kw:
        kw_text = "\\textbf{Keywords:} " + re.sub(
            r"\s*\\and\s*", ", ", kw.group(1).strip()) + "\n\n"
    if abstract_tex:
        head += "\\textbf{Abstract.} " + abstract_tex + "\n\n"
    head += kw_text
    running = re.search(r"\\titlerunning\{([^}]*)\}", tex)
    authors_running = re.search(r"\\authorrunning\{([^}]*)\}", tex)
    return head, body, kw_text, (plain(running.group(1)) if running else title), \
        (plain(authors_running.group(1)) if authors_running else author)


def run_pandoc(clean_path, ref_docx, out_docx):
    env = dict(os.environ, PATH=os.path.expanduser("~/.local/bin") + ":" + os.environ["PATH"])
    proc = subprocess.run([PANDOC, clean_path, "--reference-doc", ref_docx,
                           "--resource-path", ROOT, "-o", out_docx],
                          env=env, capture_output=True, text=True)
    if proc.returncode:
        sys.exit("pandoc failed (%d):\n%s\n%s" % (proc.returncode, proc.stdout, proc.stderr))


def to_docm(docx, docm):
    """Macro-enabled content type on the main document part."""
    zin = zipfile.ZipFile(docx)
    zout = zipfile.ZipFile(docm, "w", zipfile.ZIP_DEFLATED)
    for item in zin.infolist():
        data = zin.read(item.filename)
        if item.filename == "[Content_Types].xml":
            x = data.decode("utf-8")
            x = x.replace(
                'application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml',
                'application/vnd.ms-word.document.macroEnabled.main+xml')
            data = x.encode("utf-8")
        zout.writestr(item, data)
    zout.close()


def postprocess(docm, running_title="", running_authors=""):
    """Affiliation style, table pagination, running headers."""
    src = zipfile.ZipFile(docm)
    parts = {i.filename: src.read(i.filename) for i in src.infolist()}
    src.close()
    xml = parts["word/document.xml"].decode("utf-8")

    # affiliation paragraphs use the template's centred address style
    for para in re.findall(r"<w:p>.*?</w:p>|<w:p .*?</w:p>", xml, re.S):
        if "AFFIL:" not in para:
            continue
        fixed = para.replace("AFFIL:", "")
        fixed = re.sub(r"<w:pPr>\s*</w:pPr>", "", fixed)
        if "<w:pPr>" in fixed:
            fixed = fixed.replace("<w:pPr>", '<w:pPr><w:pStyle w:val="address" />', 1)
        else:
            fixed = fixed.replace("<w:p>", '<w:p><w:pPr><w:pStyle w:val="address" /></w:pPr>', 1)
        xml = xml.replace(para, fixed)

    # tables: full width, rows that do not split across pages
    def fix_table(m):
        tbl = m.group(0)
        tbl = re.sub(r'<w:tblW w:type="auto" w:w="0" />',
                     '<w:tblW w:type="pct" w:w="5000" />', tbl, count=1)
        tbl = tbl.replace("<w:tr><w:trPr>", "<w:tr><w:trPr><w:cantSplit />")
        tbl = tbl.replace("<w:tr>", "<w:tr><w:trPr><w:cantSplit /></w:trPr>")
        # keep the whole table on one page: every row but the last holds with next
        rows = re.findall(r"<w:tr>.*?</w:tr>", tbl, re.S)
        for row in rows[:-1]:
            fixed = row.replace("<w:p>", '<w:p><w:pPr><w:keepNext /></w:pPr>')
            fixed = fixed.replace("<w:p><w:pPr><w:keepNext /></w:pPr><w:pPr>",
                                  "<w:p><w:pPr><w:keepNext />")
            fixed = fixed.replace("<w:p><w:pPr>", '<w:p><w:pPr><w:keepNext />')
            tbl = tbl.replace(row, fixed)
        return tbl
    xml = re.sub(r"<w:tbl>.*?</w:tbl>", fix_table, xml, flags=re.S)

    # a figure holds with its caption
    for para in re.findall(r"<w:p>.*?</w:p>|<w:p .*?</w:p>", xml, re.S):
        if "<w:drawing>" not in para:
            continue
        fixed = para.replace("<w:pPr>", "<w:pPr><w:keepNext />", 1)
        if fixed == para:
            heart = para.find(">") + 1
            fixed = para[:heart] + "<w:pPr><w:keepNext /></w:pPr>" + para[heart:]
        xml = xml.replace(para, fixed)

    # captions stay with their table/figure
    xml = re.sub(r'(<w:p><w:pPr><w:pStyle w:val="TableCaption" />)',
                 r'<w:p><w:pPr><w:keepNext /><w:pStyle w:val="TableCaption" />', xml)
    parts["word/document.xml"] = xml.encode("utf-8")

    placeholders = {
        "Contribution Title (shortened if too long)": running_title,
        "F. Author and S. Author": running_authors,
    }
    for name in list(parts):
        if not re.match(r"word/header\d+\.xml$", name):
            continue
        hdr = parts[name].decode("utf-8")
        for old, new in placeholders.items():
            if old in hdr and new:
                hdr = hdr.replace(old, new)
        parts[name] = hdr.encode("utf-8")

    with zipfile.ZipFile(docm, "w", zipfile.ZIP_DEFLATED) as out:
        for name, data in parts.items():
            out.writestr(name, data)


def main():
    if len(sys.argv) != 4:
        sys.exit(__doc__)
    tex_path, aux_path, out = sys.argv[1:]
    tex, aux = read(tex_path), read(aux_path)
    tmp = tempfile.mkdtemp(prefix="tex2docm-")
    fig_dir = {"dir": os.path.join(tmp, "fig")}
    os.makedirs(fig_dir["dir"])
    ref_docx = os.path.join(tmp, "ref.docx")
    make_reference_docx(ref_docx)

    head, body, keywords, run_title, run_authors = clean_tex(tex, aux, fig_dir)
    refs = bibliography(tex, os.path.splitext(tex_path)[0] + ".bbl", aux)
    tail = "\n\n\\section*{References}\n\n" + "\n\n".join(
        "%d. %s" % (n, t) for n, t in refs)
    clean = os.path.join(tmp, "clean.tex")
    with open(clean, "w", encoding="utf-8") as fh:
        fh.write(head + body + tail + "\n\\end{document}\n")

    docx = os.path.join(tmp, "out.docx")
    run_pandoc(clean, ref_docx, docx)
    to_docm(docx, out)
    postprocess(out, run_title, run_authors)
    print("wrote", out, os.path.getsize(out), "bytes,", len(refs), "references")


if __name__ == "__main__":
    main()

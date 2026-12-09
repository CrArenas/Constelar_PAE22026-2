"""Exporta a PDF los manuales Markdown de esta carpeta, con el mismo nombre.

Uso (desde cualquier carpeta):  PYTHONUTF8=1 python docs/exportar_pdf.py
Requiere el paquete `markdown` de Python y Google Chrome o Microsoft Edge, que imprime el HTML a PDF.
"""
import os
import pathlib
import shutil
import subprocess
import tempfile

import markdown

CARPETA = pathlib.Path(__file__).resolve().parent
NAVEGADORES = [
    r"C:\Program Files\Google\Chrome\Application\chrome.exe",
    r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
    shutil.which("chrome") or "",
    shutil.which("msedge") or "",
]

ESTILO = """
@page { size: A4; margin: 18mm 16mm; }
body { font-family: "Segoe UI", Arial, sans-serif; font-size: 10.5pt; line-height: 1.5; color: #1b2233; }
h1 { color: #0b1430; border-bottom: 3px solid #e8c26b; padding-bottom: 6px; font-size: 22pt; }
h2 { color: #0b1430; border-left: 5px solid #4fe3f5; padding-left: 8px; margin-top: 26px; page-break-after: avoid; }
h3 { color: #22305a; page-break-after: avoid; }
table { border-collapse: collapse; width: 100%; margin: 10px 0; page-break-inside: avoid; font-size: 9.5pt; }
th { background: #0b1430; color: #f3e3b5; text-align: left; }
th, td { border: 1px solid #c9d1e3; padding: 5px 7px; vertical-align: top; }
tr:nth-child(even) td { background: #f4f7fc; }
code { background: #eef2f9; padding: 1px 4px; border-radius: 3px; font-size: 9pt; }
pre { background: #0b1430; color: #e8f4ff; padding: 10px; border-radius: 6px; font-size: 8.5pt; line-height: 1.35; page-break-inside: avoid; }
pre code { background: none; color: inherit; padding: 0; }
blockquote { border-left: 4px solid #e8c26b; background: #fbf6e8; margin: 10px 0; padding: 6px 12px; }
img { display: block; max-width: 75%; max-height: 95mm; margin: 10px auto; border-radius: 6px; box-shadow: 0 2px 8px rgba(0,0,0,.25); }
hr { border: none; border-top: 1px solid #d5dbe8; margin: 18px 0; }
nav.indice { background: #f4f7fc; border: 1px solid #c9d1e3; border-radius: 6px; padding: 8px 16px; margin: 14px 0; page-break-inside: avoid; }
nav.indice .titulo { color: #0b1430; font-weight: 600; margin: 4px 0 6px; font-size: 13pt; }
nav.indice ul { margin: 0; padding-left: 4px; list-style: none; }
nav.indice a { color: #22305a; text-decoration: none; }
"""


def navegador():
    for ruta in NAVEGADORES:
        if ruta and os.path.exists(ruta):
            return ruta
    raise SystemExit("No se encontró Chrome ni Edge para imprimir a PDF.")


def exportar(md: pathlib.Path, exe: str):
    conversor = markdown.Markdown(extensions=["tables", "fenced_code", "toc"],
                                  extension_configs={"toc": {"toc_depth": "2-2"}})
    cuerpo = conversor.convert(md.read_text(encoding="utf-8"))
    # Índice con enlaces a cada título principal (##), antes de la primera sección.
    indice = f'<nav class="indice"><p class="titulo">Contenido</p>{conversor.toc}</nav>'
    cuerpo = cuerpo.replace("<h2", indice + "<h2", 1)
    html = (f'<!DOCTYPE html><html lang="es"><head><meta charset="utf-8">'
            f'<base href="{CARPETA.as_uri()}/"><title>{md.stem}</title><style>{ESTILO}</style></head>'
            f"<body>{cuerpo}</body></html>")
    with tempfile.TemporaryDirectory() as tmp:
        pagina = pathlib.Path(tmp) / "manual.html"
        pagina.write_text(html, encoding="utf-8")
        pdf = md.with_suffix(".pdf")
        subprocess.run([exe, "--headless", "--disable-gpu", "--no-pdf-header-footer",
                        "--generate-pdf-document-outline",
                        f"--print-to-pdf={pdf}", pagina.as_uri()], check=True, capture_output=True)
    print(f"{pdf.name}")


if __name__ == "__main__":
    exe = navegador()
    for md in sorted(CARPETA.glob("* - Constelar.md")):
        exportar(md, exe)

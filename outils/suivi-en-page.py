#!/usr/bin/env python3
"""Fabrique la page du suivi des étapes (artefact claude.ai) à partir de memoire/suivi-des-etapes.md.

Usage : python3 outils/suivi-en-page.py [sortie.html]   (par défaut /home/user/suivi/index.html)
Le CEO republie ensuite ce fichier dans l'artefact noté dans memoire/protocole-mise-a-jour.md.
"""
import html, re, sys, pathlib

RACINE = pathlib.Path(__file__).resolve().parent.parent
src = (RACINE / "memoire/suivi-des-etapes.md").read_text(encoding="utf-8")
sortie = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else "/home/user/suivi/index.html")


def inline(t):
    t = html.escape(t, quote=False)
    t = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", t)
    t = re.sub(r"`(.+?)`", r"<code>\1</code>", t)
    for sym, cls in (("✅", "ok"), ("🔄", "cours"), ("⏳", "avenir")):
        t = t.replace(sym, f'<span class="m {cls}">{sym}</span>')
    return t


lignes = src.split("\n")
corps, i, titre, sections = [], 0, "Suivi des étapes", []
while i < len(lignes):
    l = lignes[i]
    if l.startswith("# "):
        titre = l[2:].strip()
    elif l.startswith("## "):
        n = len(sections) + 1
        sections.append((n, l[3:].strip()))
        corps.append(f'<h2 id="s{n}">{inline(l[3:].strip())}</h2>')
    elif l.startswith("|"):
        bloc = []
        while i < len(lignes) and lignes[i].startswith("|"):
            bloc.append(lignes[i]); i += 1
        cells = [[c.strip() for c in r.strip("|").split("|")] for r in bloc if not re.match(r"^\|[\s\-|:]+\|$", r)]
        tete, rangs = cells[0], cells[1:]
        t = '<div class="tab"><table class="stack"><thead><tr>' + "".join(f"<th>{inline(c)}</th>" for c in tete) + "</tr></thead><tbody>"
        for r in rangs:
            t += "<tr>" + "".join(f'<td data-l="{html.escape(tete[k] if k < len(tete) else "")}">{inline(c)}</td>' for k, c in enumerate(r)) + "</tr>"
        corps.append(t + "</tbody></table></div>")
        continue
    elif l.startswith("- "):
        items = []
        while i < len(lignes) and lignes[i].startswith("- "):
            items.append(f"<li>{inline(lignes[i][2:])}</li>"); i += 1
        corps.append("<ul>" + "".join(items) + "</ul>")
        continue
    elif l.strip() == "---":
        pass
    elif l.strip():
        cls = ' class="resume"' if l.startswith("**En résumé") else ""
        corps.append(f"<p{cls}>{inline(l)}</p>")
    i += 1

# Le résumé remonte en tête, sous le titre.
resume = next((c for c in corps if 'class="resume"' in c), "")
if resume:
    corps.remove(resume)
nav = "".join(f'<a href="#s{n}">{html.escape(re.sub(r"[✅🔄⏳]", "", t).split(":")[0].strip())}</a>' for n, t in sections)

page = f"""<!DOCTYPE html>
<html lang="fr"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Suivi des étapes du moteur de match</title>
<meta name="claude:search" content="Page de suivi de l'avancement du moteur de match d'un jeu de gestion de football. Tableaux des étapes et des tâches avec leur état (faite, en cours, à venir) et les vérifications à faire sur Mac. Style feuille de route sur fond vert pelouse.">
<link rel="preconnect" href="https://fonts.googleapis.com"><link href="https://fonts.googleapis.com/css2?family=Barlow+Condensed:wght@600&family=Inter:wght@400;600&display=swap" rel="stylesheet">
<style>
:root{{color-scheme:light dark;--bg:light-dark(#ffffff,#0f1712);--ink:light-dark(#14201a,#e8efe9);--herbe:light-dark(#1f6b3a,#1d4f2f);--pale:light-dark(#eef4ef,#16231b);--trait:light-dark(#d5e1d8,#2a3a2f);--acc:light-dark(#c8102e,#ff5a6e)}}
:root[data-theme=light]{{color-scheme:light}}:root[data-theme=dark]{{color-scheme:dark}}
*{{box-sizing:border-box;min-width:0}}
body{{margin:0;background:var(--bg);color:var(--ink);font:16px/1.55 Inter,system-ui,sans-serif;overflow-x:clip}}
header{{background:var(--herbe);color:#fff;padding:28px 16px 22px;background-image:repeating-linear-gradient(90deg,rgba(255,255,255,.05) 0 60px,transparent 60px 120px)}}
header div,main{{max-width:1040px;margin:0 auto}}
h1{{font:600 clamp(32px,6vw,48px)/1.05 'Barlow Condensed',Inter,sans-serif;margin:0 0 10px}}
header p{{margin:0;opacity:.92}}
.resume{{background:rgba(255,255,255,.12);border-left:4px solid #fff;padding:12px 14px;margin:14px 0 0!important;font-size:17px}}
nav{{display:flex;gap:8px;overflow-x:auto;padding:12px 16px;border-bottom:1px solid var(--trait);background:var(--bg)}}
nav a{{flex:none;color:var(--ink);text-decoration:none;font-size:14px;padding:8px 12px;border-radius:20px;background:var(--pale)}}
main{{padding:0 16px 48px}}
h2{{font:600 28px/1.1 'Barlow Condensed',Inter,sans-serif;margin:36px 0 12px;padding-top:8px;border-top:3px solid var(--herbe)}}
.tab{{overflow-x:auto}}
table{{border-collapse:collapse;width:100%;font-size:15px}}
th{{text-align:start;font-size:13px;color:var(--herbe);border-bottom:2px solid var(--herbe);padding:8px 6px}}
td{{border-bottom:1px solid var(--trait);padding:10px 6px;vertical-align:top}}
td:first-child{{width:28%}}
.m.cours{{color:var(--acc)}}
code{{font-size:14px;background:var(--pale);padding:1px 4px;border-radius:4px;overflow-wrap:anywhere}}
html{{scroll-padding-top:16px}}
@media(max-width:600px){{table{{font-size:14px}}td:first-child{{width:auto}}.stack thead{{display:none}}.stack tr{{display:grid;padding-block:10px;border-bottom:1px solid var(--trait)}}.stack td{{display:flow-root;border:0;padding:3px 0;padding-inline-start:7em;text-align:start}}.stack td::before{{content:attr(data-l);float:inline-start;width:6.5em;margin-inline-start:-7em;color:var(--herbe);font-size:13px;font-weight:600}}.stack td:empty{{display:none}}}}
</style></head><body>
<header><div><h1>{html.escape(titre)}</h1>{inline(lignes[2]) if len(lignes) > 2 else ""}{resume}</div></header>
<nav>{nav}</nav>
<main>{"".join(c for c in corps if not c.startswith("<p>Fiche mise à jour"))}</main>
</body></html>"""
sortie.parent.mkdir(parents=True, exist_ok=True)
sortie.write_text(page, encoding="utf-8")
print(f"Page écrite : {sortie}")

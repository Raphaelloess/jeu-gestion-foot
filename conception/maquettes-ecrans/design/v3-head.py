import json,re
src=open("/tmp/gen/gen4.py").read()
exec(src.split("OUT={}")[0])
FD="'Barlow Condensed','Arial Narrow',sans-serif";FS_="'Source Sans 3',system-ui,sans-serif";FSE="'Source Serif 4',Georgia,serif"
FILET="rgba(255,255,255,.09)"
def warn(c=ALR,s=15): return f'<svg width="{s}" height="{s}" viewBox="0 0 20 20" fill="none" stroke="{c}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="flex-shrink:0;vertical-align:-2px"><path d="M10 3l8 14H2z"/><path d="M10 8v4M10 14.5v.1"/></svg>'
def xs(c=NEG,s=15): return f'<svg width="{s}" height="{s}" viewBox="0 0 20 20" fill="none" stroke="{c}" stroke-width="2.2" stroke-linecap="round" aria-hidden="true" style="flex-shrink:0;vertical-align:-2px"><circle cx="10" cy="10" r="8"/><path d="M7 7l6 6M13 7l-6 6"/></svg>'
def pill(t,k="n"):
    if k=="w": return f'<span style="color:{ALR};font-weight:600;white-space:nowrap">{warn()} {t}</span>'
    if k=="r": return f'<span style="color:{NEG};font-weight:600;white-space:nowrap">{xs()} {t}</span>'
    if k=="y": return f'<span style="display:inline-block;font-weight:600;color:#1A0C10;background:{S};border-radius:2px;padding:1px 9px;white-space:nowrap">{t}</span>'
    return f'<span style="color:{T2};white-space:nowrap">{t}</span>'
def q(text,name,role,size=16,col=TX,w=None):
    return f'<div style="{"max-width:%dpx;"%w if w else ""}"><div style="font-family:{FSE};font-style:italic;font-size:{size}px;line-height:1.45;color:{col}">« {text} »</div><div style="font-size:13px;color:{T2};margin-top:5px">— {name}, {role}</div></div>'
def chip(n,r=""): return f'<span style="font-size:13px;color:{T2}">— {n}{", "+r if r else ""}</span>'
def h1(t,sub="",size=34): return f'<div style="display:flex;align-items:baseline;gap:16px"><span style="font-family:{FD};font-weight:600;font-size:{size}px;line-height:1.1;text-transform:uppercase;letter-spacing:.5px">{t}</span><span style="font-size:15px;color:{T2}">{sub}</span></div>'
def h2(t,right=""): return f'<div style="display:flex;justify-content:space-between;align-items:baseline;margin-bottom:12px"><div><span style="font-family:{FD};font-weight:600;font-size:21px;line-height:1.2">{t}</span><div style="width:32px;height:2px;background:{S};margin-top:3px"></div></div><span style="font-size:13px;color:{T2}">{right}</span></div>'
def lab(t): return f'<div style="font-size:13px;font-weight:600;color:{T2};margin-bottom:6px">{t}</div>'
def box(inner,style="",pad=18): return f'<div style="background:{PN};border:1px solid {BD};border-radius:4px;box-sizing:border-box;padding:{pad}px;{style}">{inner}</div>'
def kv(rows,sz=15): return "".join(f'<div style="display:flex;justify-content:space-between;gap:10px;padding:5px 0;border-bottom:1px solid {FILET};font-size:{sz}px"><span style="color:{T2}">{a}</span><span style="font-weight:600;text-align:right">{b}</span></div>' for a,b in rows)
def btn(t,pr=False,st=""):
    if pr: return f'<span style="display:inline-block;background:{BTN};color:{TX};font-family:{FD};font-weight:600;font-size:18px;letter-spacing:.4px;text-transform:uppercase;padding:6px 18px;border-radius:2px;{st}">{t}</span>'
    return f'<span style="display:inline-block;border:1.5px solid {FB};color:{TX};font-size:14px;font-weight:600;padding:6px 13px;border-radius:2px;{st}">{t}</span>'
def table(cols,rows,sel_i=None,h=30,sz=15):
    g="display:grid;grid-template-columns:"+" ".join(c[1] for c in cols)+f";gap:10px;align-items:center;padding:0 10px;min-height:{h}px"
    o=f'<div style="{g};border-bottom:1px solid {FB};font-size:13px;font-weight:600;color:{T2};min-height:28px">'+"".join(f'<span>{c[0]}</span>' for c in cols)+'</div>'
    for i,r in enumerate(rows):
        on=i==sel_i
        o+=f'<div style="{g};font-size:{sz}px;border-bottom:1px solid {FILET};background:{SEL if on else "transparent"};border-left:4px solid {S if on else "transparent"};{"font-weight:600;" if on else ""}">'+"".join(f'<span>{c}</span>' for c in r)+'</div>'
    return o
def subtabs(items,act=0,real=False): return ""
def page(active,ctx,sub,menus,body,cont="Continuer",menuact=0,badge=True,ctxcrest=None):
    nav=""
    for n,i,f in NAV:
        if i is None: nav+=f'<div style="height:1px;background:{BD};margin:6px 12px"></div>';continue
        on=n==active
        inner=f'<span style="display:flex;align-items:center;gap:10px;padding:7px 12px;font-size:14.5px;color:{TX if on else T2};font-weight:{600 if on else 400};background:{SEL if on else "transparent"};border-left:4px solid {S if on else "transparent"}">{ic(i,S if on else T2)}{n}{"<span style=margin-left:auto;background:"+BTN+";color:#fff;font-size:12px;font-weight:700;border-radius:8px;padding:0 6px>3</span>" if n=="Boîte" and badge else ""}</span>'
        nav+=(f'<a href="{f}" style="text-decoration:none;display:block">{inner}</a>' if f else f'<div style="opacity:.6">{inner}</div>')
    mn="".join(f'<span style="padding:0 16px;height:38px;display:flex;align-items:center;font-family:{FD};font-size:18px;font-weight:600;letter-spacing:.3px;color:{TX if k==menuact else T2};border-bottom:3px solid {S if k==menuact else "transparent"};box-sizing:border-box">{t}</span>' for k,t in enumerate(menus))
    return f'''<!doctype html>
<html lang="fr">
<head>
<meta charset="utf-8">
<title>{active}</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Barlow+Condensed:wght@500;600;700&amp;family=Source+Sans+3:ital,wght@0,400;0,600;0,700;1,400&amp;family=Source+Serif+4:ital,wght@1,400;1,600&amp;display=swap">
<style>
body{{margin:0}}
a:hover{{filter:brightness(1.25)}}
</style>
</helmet>
<div style="width:1440px;height:900px;background:linear-gradient(135deg,#281017,#130E12);font-family:{FS_};color:{TX};display:flex;overflow:hidden;font-variant-numeric:tabular-nums;line-height:1.4">
<div style="width:178px;background:#321119;border-right:1px solid {BD};flex-shrink:0;padding-top:6px;display:flex;flex-direction:column"><div style="flex:1">{nav}</div><div style="padding:10px 12px;display:flex;align-items:center;gap:8px;border-top:1px solid {BD}">{av("Étienne Carvalle",2,28)}<span style="font-size:13px;color:{T2}">Étienne Carvalle<br>Manager</span></div></div>
<div style="flex:1;display:flex;flex-direction:column;min-width:0">
<div style="height:56px;background:#3D121B;border-bottom:1px solid {BD};display:flex;align-items:center;padding:0 16px;gap:14px;flex-shrink:0">
<span style="display:flex;gap:6px">{ic("back",TX,22)}{ic("fwd",FB,22)}</span>{crest(34) if not ctxcrest else ctxcrest}
<div style="line-height:1.15"><div style="font-family:{FD};font-size:24px;font-weight:600;text-transform:uppercase">{ctx}</div><div style="font-size:13px;color:{T2}">{sub}</div></div>
<span style="margin-left:auto;font-size:14px;color:{T2};text-align:right;line-height:1.25">Mardi 15 décembre 2026<br>10 h 00</span><span style="background:{BTN};color:{TX};font-family:{FD};font-weight:700;font-size:21px;letter-spacing:1px;text-transform:uppercase;padding:7px 28px;border-radius:2px">{cont} »</span></div>
<div style="height:38px;display:flex;padding:0 14px;border-bottom:1px solid {BD};flex-shrink:0;background:rgba(0,0,0,.18)">{mn}<span style="margin-left:auto;font-size:13px;color:{T2};align-self:center">Maquette, données fictives, niveau d’information : mots</span></div>
<div style="flex:1;min-height:0;padding:18px 32px 16px;box-sizing:border-box;display:flex;flex-direction:column;position:relative">{body}</div>
</div></div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":1440,"height":900}}}}'>
class Component extends DCLogic {{
renderVals() {{ return {{}}; }}
}}
</script>
</body>
</html>
'''
OUT={}
def save(f,*a,**k): open(f"/tmp/gen5/project/{f}.dc.html","w").write(page(*a,**k)); OUT[f]=1
def big(av_,s,x,y): return f'<div style="position:absolute;left:{x}px;top:{y}px;z-index:3">{av_}</div>'

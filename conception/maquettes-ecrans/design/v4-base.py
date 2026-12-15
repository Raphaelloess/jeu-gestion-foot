exec(open("/tmp/gen5/head.py").read().replace('/tmp/gen5/project','/tmp/gen6/project'))
PGB="#140A0E";MENUC="#0D0608";SURF="#1D0F14";HOV="#2B141C";TOPC="#3A111A"
TX="#F3EDE8";T2="#B9A9AB";SEL="#4A1522";BD="#3A2229";ALR="#FF9548";FB="#8A7479";FILET="#3A2229";PN="#1D0F14";ZB="transparent"
GOLD_BTN_TX="#1A0C10"
FD="'Archivo','Arial Narrow',sans-serif;font-stretch:75%";FS_="'Archivo',system-ui,sans-serif;font-stretch:87.5%"
def warn(c=ALR,s=15): return f'<svg width="{s}" height="{s}" viewBox="0 0 20 20" fill="none" stroke="{c}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="flex-shrink:0;vertical-align:-2px"><path d="M10 3l8 14H2z"/><path d="M10 8v4M10 14.5v.1"/></svg>'
def btn(t,pr=False,st=""):
    if pr: return f'<span style="display:inline-block;background:{S};color:{GOLD_BTN_TX};font-family:{FD};font-weight:700;font-size:18px;letter-spacing:.4px;text-transform:uppercase;padding:7px 20px;border-radius:2px;white-space:nowrap;{st}">{t}</span>'
    return f'<span style="display:inline-block;border:1.5px solid {TX};color:{TX};font-size:14px;font-weight:600;padding:6px 14px;border-radius:2px;{st}">{t}</span>'
def pill(t,k="n"):
    if k=="w": return f'<span style="display:inline-block;background:{ALR};color:#0D0608;font-weight:700;border-radius:2px;padding:1px 8px;white-space:nowrap">{warn("#0D0608",14)} {t}</span>'
    if k=="r": return f'<span style="color:{NEG};font-weight:700;white-space:nowrap">{xs()} {t}</span>'
    if k=="y": return f'<span style="font-weight:700;color:{S}">{t}</span>'
    return f'<span style="color:{T2};white-space:nowrap">{t}</span>'
def table(cols,rows,sel_i=None,h=30,sz=15):
    g="display:grid;grid-template-columns:"+" ".join(c[1] for c in cols)+f";gap:10px;align-items:center;padding:0 10px;min-height:{h}px"
    o=f'<div style="{g};border-bottom:1px solid {FB};font-size:13px;font-weight:500;color:{T2};min-height:28px">'+"".join(f'<span>{c[0]}</span>' for c in cols)+'</div>'
    for i,r in enumerate(rows):
        on=i==sel_i
        o+=f'<div style="{g};font-size:{sz}px;border-bottom:1px solid {FILET};background:{SEL if on else "transparent"};border-left:4px solid {S if on else "transparent"};{"font-weight:600;" if on else ""}">'+"".join(f'<span>{c}</span>' for c in r)+'</div>'
    return o
GRAIN='<svg width="100%" height="100%" style="position:absolute;inset:0;pointer-events:none;z-index:0" aria-hidden="true"><filter id="pg"><feTurbulence type="fractalNoise" baseFrequency=".8" numOctaves="2"/><feColorMatrix values="0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 .6 0"/></filter><rect width="100%" height="100%" filter="url(#pg)" opacity=".04"/></svg>'
GROUPS=[("Boîte","mail","Messages.dc.html"),("Actualités","eye","Actualites.dc.html"),("Calendrier","cal","Calendrier.dc.html"),None,("Effectif","users","Effectif.dc.html"),("Tactique","tact","Tactique.dc.html"),("Entraînement","train","Entrainement.dc.html"),None,("Recrutement","scout","Recrutement.dc.html"),("Transferts","trans","Transferts.dc.html"),("Infos club","club","Club.dc.html"),("Finances","fin","Finances.dc.html")]
def page(active,ctx,sub,menus,body,cont="Continuer",menuact=0,badge=True,ctxcrest=None,menu_active=None):
    ma=menu_active or active
    nav=""
    for g in GROUPS:
        if g is None: nav+='<div style="height:22px"></div>';continue
        n,i,f=g;on=n==ma
        nav+=f'<a href="{f}" style="text-decoration:none;display:block"><span style="display:flex;align-items:center;gap:11px;height:40px;padding:0 14px 0 14px;font-size:16px;font-weight:{600 if on else 500};color:{TX if on else T2};background:{SEL if on else "transparent"};border-left:4px solid {S if on else "transparent"}">{ic(i,TX if on else T2,18)}{n}{"<span style=margin-left:auto;background:"+P+";color:#fff;font-size:12px;font-weight:700;border-radius:8px;padding:0 6px>3</span>" if n=="Boîte" and badge else ""}</span></a>'
    tabs="".join(f'<span style="padding:0 0;margin-right:28px;height:36px;display:flex;align-items:center;font-size:15px;color:{TX if k==menuact else T2};font-weight:{600 if k==menuact else 400};border-bottom:2px solid {S if k==menuact else "transparent"};box-sizing:border-box">{t}</span>' for k,t in enumerate(menus))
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
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Archivo:wdth,wght@62..125,400..800&amp;family=Source+Serif+4:ital,wght@0,600;1,400;1,600&amp;display=swap">
<style>
body{{margin:0}}
a:hover{{filter:brightness(1.3)}}
</style>
</helmet>
<div style="width:1440px;height:900px;background:{PGB};font-family:{FS_};color:{TX};display:flex;overflow:hidden;font-variant-numeric:tabular-nums;line-height:1.4;position:relative">
{GRAIN}
<div style="width:168px;background:{MENUC};flex-shrink:0;display:flex;flex-direction:column;position:relative;z-index:5"><div style="height:56px;display:flex;align-items:center;padding-left:14px">{crest(52)}</div><div style="margin-top:14px;flex:1">{nav}</div><div style="padding:12px 14px;display:flex;align-items:center;gap:8px">{av("Étienne Carvalle",2,30)}<span style="font-size:13px;color:{T2};line-height:1.25">Étienne Carvalle<br>Manager</span></div></div>
<div style="flex:1;display:flex;flex-direction:column;min-width:0;position:relative;z-index:2">
<div style="height:56px;background:{TOPC};display:flex;align-items:center;padding:0 18px 0 30px;gap:16px;flex-shrink:0">
<span style="display:flex;gap:6px">{ic("back",TX,22)}{ic("fwd",FB,22)}</span>
<div style="line-height:1.1"><div style="font-family:{FD};font-size:26px;font-weight:600;text-transform:uppercase">{ctx}</div><div style="font-size:13px;color:{T2}">{sub}</div></div>
<div style="margin-left:60px;width:300px;border-bottom:1px solid {FB};padding:6px 0;font-size:14px;color:{T2};display:flex;gap:8px;align-items:center">{ic("scout",T2,16)} Chercher un joueur, un club</div>
<span style="margin-left:auto;font-size:14px;color:{T2};text-align:right;line-height:1.25">Mardi 15 décembre 2026<br>10 h 00</span>{btn(cont+" »",True,"font-size:21px;padding:8px 26px;letter-spacing:1px")}</div>
<div style="height:36px;display:flex;padding:0 32px;flex-shrink:0;border-bottom:1px solid {FILET}">{tabs}<span style="margin-left:auto;font-size:13px;color:{T2};align-self:center">Maquette, données fictives · Affichage : mots</span></div>
<div style="flex:1;min-height:0;padding:22px 32px 18px;box-sizing:border-box;display:flex;flex-direction:column;position:relative">{body}</div>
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
ACT={"Messages":"Boîte","Actualites":"Actualités","Joueur":"Effectif","Effectif":"Effectif","Tactique":"Tactique","Entrainement":"Entraînement","Recrutement":"Recrutement","Transferts":"Transferts","Club":"Infos club","Calendrier":"Calendrier","Finances":"Finances"}
def save(f,*a,**k): open(f"/tmp/gen6/project/{f}.dc.html","w").write(page(ACT[f],*a,**k)); OUT[f]=1
def sec(t,inner,w=None,st=""): return f'<div style="{"width:%s;flex-shrink:0;"%w if w else ""}{st}"><div style="font-family:{FD};font-size:22px;font-weight:600;line-height:1.2">{t}</div><div style="width:28px;height:2px;background:{S};margin:3px 0 10px"></div>{inner}</div>'
def col3(t,rows,who): return f'<div style="flex:1">{sec(t,kv(rows,15)+f"<div style=margin-top:6px>{who}</div>")}</div>'
def hero(t,sz=64): return f'<div style="font-family:{FD};font-weight:700;font-size:{sz}px;line-height:.95;text-transform:uppercase">{t}</div>'

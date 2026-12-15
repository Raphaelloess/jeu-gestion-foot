import json
BG="#151C26";PN="#1E2733";P2="#19222D";DV="#2C3847";LN="#7A8899";TX="#E8ECF1";SE="#A3AFBF";AC="#5AA2F2";AL="#E0A030";PO="#5CC184";NE="#F27A72";SL="#2A4A75";AB="#2A5FA5";GR="#3FB36B";BAR="#101720"
ICON={"mail":'<rect x="3" y="5" width="14" height="10" rx="2"/><path d="M3 7l7 5 7-5"/>',"users":'<circle cx="8" cy="7" r="3"/><path d="M2 16c0-3 3-5 6-5s6 2 6 5"/><circle cx="14.5" cy="7.5" r="2"/><path d="M15 11c2 0 3.5 1.5 3.5 4"/>',"tact":'<rect x="3" y="3" width="14" height="14" rx="2"/><path d="M3 10h14"/><circle cx="10" cy="10" r="2.5"/>',"train":'<path d="M3 8v4M6 6v8M14 6v8M17 8v4M6 10h8"/>',"scout":'<circle cx="9" cy="9" r="5"/><path d="M13 13l4 4"/>',"club":'<path d="M3 17V8l7-4 7 4v9M8 17v-5h4v5"/>',"fin":'<rect x="3" y="5" width="14" height="10" rx="2"/><circle cx="10" cy="10" r="2.2"/>',"cal":'<rect x="3" y="4" width="14" height="13" rx="2"/><path d="M3 8h14M7 2v4M13 2v4"/>',"ball":'<circle cx="10" cy="10" r="7"/><path d="M10 6l3 2-1 4H8L7 8z"/>',"back":'<path d="M12 4l-6 6 6 6"/>',"fwd":'<path d="M8 4l6 6-6 6"/>'}
def ic(n,c=SE,s=18): return f'<svg width="{s}" height="{s}" viewBox="0 0 20 20" fill="none" stroke="{c}" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">{ICON[n]}</svg>'
SK=["#C98F6B","#E0B393","#8D5A3C","#F0CDAE","#6B4330"];HR=["#1B1B1F","#4A3425","#8A6A3E","#2B2B33","#B5B0A8"];BGc=["#2C3E5C","#3B3A5E","#2A4A4A","#4A3A3A","#35405A"]
def av(name,seed=0,s=40,ring=None):
    i=sum(map(ord,name))+seed;sk=SK[i%5];hr=HR[(i//3)%5];bg=BGc[(i//2)%5]
    st=f'stroke="{ring}" stroke-width="3"' if ring else ""
    return f'<svg width="{s}" height="{s}" viewBox="0 0 40 40" aria-hidden="true" style="flex-shrink:0"><circle cx="20" cy="20" r="19" fill="{bg}" {st}/><path d="M7 38c1-8 6-11 13-11s12 3 13 11a19 19 0 0 1-26 0z" fill="{sk}" opacity=".9"/><circle cx="20" cy="16" r="7" fill="{sk}"/><path d="M13 15c0-6 3-8 7-8s7 2 7 8c-2-3-5-4-7-4s-5 1-7 4z" fill="{hr}"/></svg>'
def crest(s=34,c=AC): return f'<svg width="{s}" height="{s}" viewBox="0 0 34 34" aria-hidden="true"><path d="M4 3h26v14c0 8-8 12-13 14C12 29 4 25 4 17z" fill="#1B2A41" stroke="{c}" stroke-width="2"/><path d="M17 8l7 11H10z" fill="{c}"/><path d="M10 22h14" stroke="#E6E8EB" stroke-width="2"/></svg>'
def pill(t,k="n"):
    c={"n":(SE,DV,""),"w":(AL,"#3A2E14","▲ "),"g":(PO,"#16301F","✓ "),"r":(NE,"#3A1D1B","✕ "),"b":(AC,SL,"")}[k]
    return f'<span style="display:inline-block;font-size:12px;font-weight:500;color:{c[0]};background:{c[1]};border-radius:10px;padding:2px 9px;white-space:nowrap">{c[2]}{t}</span>'
def chip(n,r):
    return f'<span style="display:inline-flex;align-items:center;gap:6px;font-size:12px;color:{SE}">{av(n,0,18)}{n}, {r}</span>'
def card(title,inner,style="",right=""):
    hd=f'<div style="display:flex;align-items:center;justify-content:space-between;padding:12px 16px;border-bottom:1px solid {DV};font-size:14px;font-weight:600;letter-spacing:.2px">{title}<span style="font-weight:400;font-size:12px;color:{SE}">{right}</span></div>' if title else ""
    return f'<div style="background:{PN};border:1px solid {DV};border-radius:4px;box-sizing:border-box;overflow:hidden;{style}">{hd}<div style="padding:14px 16px">{inner}</div></div>'
def btn(t,p=False,st=""):
    if p: return f'<span style="display:inline-block;background:{AB};color:#fff;font-weight:600;font-size:13.5px;padding:8px 14px;border-radius:6px;{st}">{t}</span>'
    return f'<span style="display:inline-block;border:1.5px solid {LN};color:{TX};font-weight:500;font-size:13.5px;padding:6px 12px;border-radius:6px;{st}">{t}</span>'
def tabs(items,act):
    return ""
def tabs_real(items,act):
    return '<div style="display:flex;gap:4px;border-bottom:1px solid '+DV+'">'+"".join(f'<span style="padding:10px 16px;font-size:14px;font-weight:{600 if i==act else 400};color:{TX if i==act else SE};border-bottom:3px solid {AC if i==act else "transparent"};margin-bottom:-1px">{t}</span>' for i,t in enumerate(items))+'</div>'
def sg(t,n,r): return f'<div style="font-size:13.5px;line-height:1.5;color:{TX}">{t}<div style="margin-top:4px">{chip(n,r)}</div></div>'
NAV=[("Club",None),("Messages","mail","Messages.dc.html"),("Effectif","users","Effectif.dc.html"),("Tactique","tact","Tactique.dc.html"),("Entraînement","train","Entrainement.dc.html"),("Recrutement","scout","Recrutement.dc.html"),("Calendrier","cal",None),("Finances","fin",None),("Le club","club",None)]
SUBS={"Messages":["Boîte de réception","Actualités","Tâches en attente"],"Effectif":["Sélection","Vestiaire","Médical","Contrats"],"Tactique":["Plans A / B / C","Philosophie","Les six couches","Analyse"],"Entraînement":["Agenda","Modèles de semaine","Compte rendu","Staff et délégation"],"Recrutement":["Cibles","Missions","Bilan des recruteurs","Fiches de poste"]}
def page(active,title,body,tb,act=0,sub=0):
    nav=""
    for it in NAV:
        if it[1] is None: continue
        n,i,f=it;on=n==active
        inner=f'<span style="display:flex;align-items:center;gap:12px;padding:10px 18px;font-size:14.5px;color:{TX if on else SE};font-weight:{600 if on else 400};background:{P2 if on else "transparent"};border-left:4px solid {AC if on else "transparent"}">{ic(i,AC if on else SE)}{n}{"<span style=margin-left:auto;background:"+AL+";color:#101720;font-size:11px;font-weight:700;border-radius:9px;padding:1px 7px>3</span>" if n=="Messages" else ""}</span>'
        nav+=(f'<a href="{f}" style="text-decoration:none;display:block">{inner}</a>' if f else f'<div style="opacity:.5">{inner}</div>')
        if on:
            nav+="".join(f'<div style="padding:7px 18px 7px 54px;font-size:13px;color:{TX if k==sub else SE};font-weight:{500 if k==sub else 400};background:{P2}">{"• " if k==sub else ""}{t}</div>' for k,t in enumerate(SUBS[n]))
    tab="".join(f'<span style="padding:0 20px;height:42px;display:flex;align-items:center;font-size:14px;font-weight:{600 if i==act else 400};color:{TX if i==act else SE};background:{PN if i==act else "transparent"};border-bottom:3px solid {AC if i==act else "transparent"};box-sizing:border-box">{t}</span>' for i,t in enumerate(tb))
    forme="".join(f'<span style="width:22px;height:22px;border-radius:3px;background:rgba(255,255,255,.18);display:inline-flex;align-items:center;justify-content:center;font-size:12px;font-weight:600">{x}</span>' for x in "VNVDN")
    return f'''<!doctype html>
<html lang="fr">
<head>
<meta charset="utf-8">
<title>{title}</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&amp;display=swap">
<style>
body{{margin:0}}
a:hover{{filter:brightness(1.2)}}
</style>
</helmet>
<div style="width:1440px;height:900px;background:{BG};font-family:Inter,system-ui,sans-serif;color:{TX};display:flex;flex-direction:column;overflow:hidden;font-variant-numeric:tabular-nums">
<div style="height:56px;background:{BAR};border-bottom:1px solid {DV};display:flex;align-items:center;padding:0 20px;gap:18px;flex-shrink:0">
<span style="display:flex;gap:8px">{ic("back",TX,22)}{ic("fwd",LN,22)}</span>
<div style="background:{P2};border:1px solid {DV};border-radius:16px;padding:7px 16px;font-size:13px;color:{SE};width:300px">Rechercher un joueur, un membre du staff, un club…</div>
<div style="margin-left:auto;text-align:right;font-size:13px;color:{SE};line-height:1.35">Lundi 14 déc. 2026 · 09:00<br><span style="font-size:12px">Prochain : match, samedi 19 à 15 h</span></div>
<span style="background:{GR};color:#08170E;font-weight:700;font-size:15px;padding:11px 26px;border-radius:4px;display:flex;align-items:center;gap:10px">Continuer ▶</span>
</div>
<div style="flex:1;display:flex;min-height:0">
<div style="width:220px;background:{BAR};border-right:1px solid {DV};padding-top:8px;flex-shrink:0;display:flex;flex-direction:column"><div style="flex:1">{nav}</div><div style="padding:12px 18px;border-top:1px solid {DV};display:flex;align-items:center;gap:10px">{av("Étienne Carvalle",2,32)}<div style="font-size:12.5px"><b style="font-weight:500">Étienne Carvalle</b><div style="color:{SE}">Manager</div></div></div></div>
<div style="flex:1;display:flex;flex-direction:column;min-width:0">
<div style="height:72px;background:linear-gradient(90deg,#8E1B2E,#5C1220);border-bottom:4px solid #F2C14E;display:flex;align-items:center;padding:0 24px;gap:16px;flex-shrink:0;color:#fff">{crest(48,"#F2C14E")}<div><div style="font-size:22px;font-weight:600">US Valbrune</div><div style="font-size:13px;opacity:.92">Championnat régional · milieu de tableau · maquette, données fictives</div></div>
<div style="margin-left:auto;display:flex;align-items:center;gap:28px;font-size:13px"><div style="text-align:right"><div style="opacity:.85">Forme (5 derniers)</div><div style="display:flex;gap:4px;margin-top:3px">{forme}</div></div><div style="text-align:right"><div style="opacity:.85">Prochain match</div><div style="font-weight:600;margin-top:3px">AS Corvelle · domicile</div></div></div></div>
<div style="height:42px;background:{P2};display:flex;border-bottom:1px solid {DV};flex-shrink:0">{tab}</div>
<div style="flex:1;min-height:0;padding:16px 20px;box-sizing:border-box;display:flex;flex-direction:column">{body}</div>
</div></div></div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":1440,"height":900}}}}'>
class Component extends DCLogic {{
renderVals() {{ return {{}}; }}
}}
</script>
</body>
</html>
'''
TB={"Messages":["Boîte de réception","À traiter","Staff","Direction"],"Effectif":["Sélection","Vestiaire","Médical","Contrats"],"Tactique":["Plan A","Plan B","Plan C","Analyse"],"Entraînement":["Calendrier","Séances individuelles","Modèles"],"Recrutement":["Cibles","Missions","Bilan"]}
SBI={"Messages":0,"Effectif":0,"Tactique":2,"Entraînement":0,"Recrutement":0}
ACT={"Messages":0,"Effectif":0,"Tactique":0,"Entraînement":0,"Recrutement":0}
def save(n,a,t,b): open(f"/tmp/gen/project/{n}.dc.html","w").write(page(a,t,b,TB[a],ACT[a],SBI[a]))
col=lambda *a,**k:None

# ---------------- MESSAGES
ms=[("Marc Valiot","adjoint","Le plan pour samedi, à confirmer","14 déc.","t"),("Paul Dessange","recruteur","Rapport sur Tomas Aubrenne, ailier","14 déc.","t"),("Dr Inès Ferrand","médecin","Saint-Aubry : reprise légère dans deux semaines","13 déc.",""),("Marc Valiot","adjoint","Séance de la semaine : mise en place défensive","12 déc.",""),("Élodie Marchetaux","présidente","Budget de la saison : point d’étape","10 déc.","")]
lst=""
for i,(a,r,o,d,t) in enumerate(ms):
    sel=i==2
    lst+=f'<div style="display:flex;gap:12px;padding:12px 14px;border-bottom:1px solid {DV};background:{SL if sel else "transparent"};border-left:4px solid {AC if sel else "transparent"}">{av(a,0,38)}<div style="flex:1;min-width:0"><div style="display:flex;justify-content:space-between;font-size:12.5px;color:{SE}"><span>{a} · {r}</span><span>{d}</span></div><div style="font-size:14px;font-weight:{600 if t else 400};margin:3px 0 5px;line-height:1.3">{o}</div>{pill("À traiter","w") if t else ""}</div></div>'
cal="".join(f'<div style="flex:1;text-align:center;padding:8px 0;border-radius:6px;background:{"#2F6FBF" if d=="Sam" else (SL if d=="Lun" else P2)};font-size:12px"><div style="color:{TX if d in ("Sam","Lun") else SE}">{d}</div><div style="margin-top:4px;font-size:11px;color:{TX if d=="Sam" else SE}">{x}</div></div>' for d,x in [("Lun","Récup."),("Mar","Phys."),("Mer","Plan"),("Jeu","Opp."),("Ven","Prép."),("Sam","MATCH"),("Dim","Récup.")])
body=f'''<div style="display:flex;gap:18px;flex:1;min-height:0">
<div style="width:420px;display:flex;flex-direction:column;gap:12px"><div style="display:flex;gap:8px">{pill("Tous","b")}{pill("À traiter · 2")}{pill("Staff")}{pill("Direction")}</div>{card("Boîte de messages",f'<div style="margin:-14px -16px">{lst}</div>',"flex:1","5 messages")}</div>
<div style="flex:1;display:flex;flex-direction:column;gap:18px;min-width:0">
{card("",f'<div style="display:flex;gap:14px;align-items:center">{av("Dr Inès Ferrand",0,54)}<div><div style="font-size:20px;font-weight:600">Saint-Aubry : reprise légère dans deux semaines</div><div style="font-size:13px;color:{SE};margin-top:3px">Dr Inès Ferrand · médecin · 13 décembre</div></div></div><div style="font-size:16px;line-height:1.65;margin:16px 0 18px">« Léo a une entorse de cheville. Je l’estime de retour à l’entraînement léger dans deux semaines environ, en match dans <b>3 à 5 semaines</b>. Le risque de rechute est faible à moyen s’il ne force pas avant. Je déconseille de l’aligner samedi, même sur le banc. »</div><div style="display:flex;gap:10px">{btn("Confirmer le repos",True)}{btn("Voir sa fiche")}{btn("Plus tard")}</div>',"")}
<div style="display:flex;gap:18px;flex:1;min-height:0">
{card("Cette semaine",f'<div style="display:flex;gap:6px">{cal}</div><div style="font-size:13px;color:{SE};margin-top:12px;line-height:1.5">Une semaine à un match : de la place pour travailler le plan de rechange.</div>',"flex:1")}
{card("Prochain match",f'<div style="display:flex;align-items:center;justify-content:space-around;margin:4px 0 12px">{crest(46)}<span style="color:{SE};font-size:13px">contre</span>{crest(46,"#E0A030")}</div><div style="text-align:center;font-size:15px;font-weight:600">US Valbrune – AS Corvelle</div><div style="text-align:center;font-size:13px;color:{SE};margin-top:3px">Samedi 19, 15 h · à domicile</div><div style="margin-top:12px;font-size:13px;line-height:1.5">« Ils pressent bas et jouent long. Deux matchs vus seulement. »<br>{chip("Paul Dessange","recruteur")}</div>',"flex:1")}
{card("Mots du staff",f'<div style="display:flex;flex-direction:column;gap:12px">{sg("Le calendrier est chargé : Valcourt et Maury accumulent la fatigue.","Marc Valiot","adjoint")}{sg("Pradier progresse, mais manque de minutes.","Marc Valiot","adjoint")}</div>',"flex:1")}
</div></div></div>'''
save("Messages","Messages","Messages",body)

# ---------------- EFFECTIF
P=[("Lucien Barral","GB",31,"2028","En forme","Stable"),("Tom Escarpit","GB",20,"2027","En forme","En progrès"),("Yanis Colombet","DC",28,"2029","En forme","Stable"),("Étienne Maury","DC",33,"2027","Fatigué","Début de déclin"),("Hugo Delvaux","LD",24,"2028","En forme","Stable"),("Mathis Roquelaure","LG",19,"2030","En forme","Progrès net"),("Samir Tavernier","MD",27,"2028","Fatigué","Stable"),("Baptiste Orsini","MC",25,"2029","En forme","En progrès"),("Noé Valcourt","MC",30,"2027","À surveiller","Stable"),("Rémi Chauvet","MO",22,"2030","En forme","En progrès"),("Léo Saint-Aubry","AD",26,"2028","Blessé","Stable"),("Karim Belmont","AG",23,"2029","En forme","En progrès"),("Anselme Rivoire","AC",29,"2028","En forme","Stable"),("Jules Pradier","AC",18,"2031","En forme","Progrès net"),("Victor Aubanel","DC",21,"prêt, 2027","En forme","En progrès"),("Gaspard Lemoine","MC",34,"2027","Récidive possible","Déclin net")]
g="display:grid;grid-template-columns:44px 1fr 44px 40px 110px 150px 130px;gap:10px;align-items:center;padding:0 14px"
r=f'<div style="{g};height:34px;border-bottom:1px solid {LN};font-size:12px;font-weight:600;color:{SE}"><span></span><span>Joueur</span><span>Poste</span><span>Âge</span><span>Contrat</span><span>État · Dr Ferrand</span><span>Évolution · M. Valiot</span></div>'
for p in P:
    sel=p[0]=="Noé Valcourt";k={"En forme":"g","Fatigué":"w","À surveiller":"w","Blessé":"r","Récidive possible":"w"}[p[4]]
    r+=f'<div style="{g};height:36px;border-bottom:1px solid {DV};font-size:13.5px;background:{SL if sel else "transparent"};border-left:4px solid {AC if sel else "transparent"}">{av(p[0],0,28)}<b style="font-weight:500">{p[0]}</b><span style="color:{SE}">{p[1]}</span><span>{p[2]}</span><span style="color:{SE}">{p[3]}</span><span>{pill(p[4],k)}</span><span>{p[5]}</span></div>'
body=f'''<div style="display:flex;gap:18px;flex:1;min-height:0">
<div style="flex:1;display:flex;flex-direction:column;gap:12px;min-width:0">{tabs(["Aperçu","Santé","Évolution","Contrats","Statistiques"],0)}<div style="display:flex;gap:8px;align-items:center">{btn("Poste ▾")}{btn("État ▾")}{btn("Contrat ▾")}<span style="margin-left:auto;font-size:12px;color:{SE}">Informations :</span>{pill("Mots","b")}{pill("Fourchettes")}{pill("Chiffres")}</div>
<div style="background:{PN};border:1px solid {DV};border-radius:4px;overflow:hidden;flex:1">{r}</div></div>
<div style="width:400px;display:flex;flex-direction:column;gap:14px">
{card("",f'<div style="display:flex;gap:16px;align-items:center">{av("Noé Valcourt",0,84,AC)}<div><div style="font-size:22px;font-weight:600">Noé Valcourt</div><div style="font-size:13px;color:{SE};margin-top:3px">Milieu central · 30 ans · droitier</div><div style="margin-top:8px">{pill("À surveiller","w")} {pill("Contrat 2027")}</div></div></div>')}
{card("Ce qu’en dit le staff",f'<div style="display:flex;flex-direction:column;gap:12px">{sg("Charge élevée : je le ferais souffler une semaine.","Dr Inès Ferrand","médecin")}{sg("Stable. Joue beaucoup, rien de neuf à travailler.","Marc Valiot","adjoint")}{sg("Très régulier, courageux dans les duels. Moins à l’aise quand il faut accélérer le jeu.","Marc Valiot","adjoint")}</div>')}
{card("Aisance par poste",f'<div style="font-size:13.5px;line-height:1.9"><div style="display:flex;justify-content:space-between"><span>Milieu central</span>{pill("Poste naturel","g")}</div><div style="display:flex;justify-content:space-between"><span>Milieu défensif</span>{pill("À l’aise")}</div><div style="display:flex;justify-content:space-between"><span>Ailier droit</span>{pill("L’apprend encore","w")}</div></div>')}
<div style="display:flex;gap:8px;flex-wrap:wrap">{btn("Fixer un axe de travail",True)}{btn("Proposer un prêt")}{btn("Contrat")}</div>
</div></div>'''
save("Effectif","Effectif","Effectif",body)

# ---------------- TACTIQUE
pl=[("Barral","GB",260,585),("Roquelaure","LG",70,470),("Colombet","DC",190,490),("Maury","DC",330,490),("Delvaux","LD",450,470),("Tavernier","MD",260,390),("Orsini","MC",140,295),("Valcourt","MC",380,295),("Belmont","AG",80,150),("Rivoire","AC",260,105),("Chauvet","AD",440,150)]
sv=f'<svg viewBox="0 0 520 640" width="450" height="554" role="img" aria-label="Terrain, plan A en 4-3-3" style="display:block"><defs><pattern id="g" width="520" height="80" patternUnits="userSpaceOnUse"><rect width="520" height="40" fill="#1E3326"/><rect y="40" width="520" height="40" fill="#1A2E22"/></pattern></defs><rect width="520" height="640" fill="url(#g)" rx="8"/>'
for e in ['<rect x="12" y="12" width="496" height="616" fill="none"','<line x1="12" y1="320" x2="508" y2="320"','<circle cx="260" cy="320" r="52" fill="none"','<rect x="140" y="12" width="240" height="96" fill="none"','<rect x="140" y="532" width="240" height="96" fill="none"']: sv+=e+' stroke="#4C6A57" stroke-width="2"/>'
sv+=f'<line x1="14" y1="250" x2="506" y2="250" stroke="{AC}" stroke-width="2" stroke-dasharray="6 6"/><text x="20" y="244" font-size="12" fill="{AC}" font-family="Inter">Hauteur du bloc</text>'
for a,b,c,d in [(80,130,80,80),(440,130,440,80),(140,275,170,215),(380,275,350,215),(260,370,260,330)]: sv+=f'<path d="M{a} {b+20 if False else a and b} L{c} {d}" stroke="{PO}" stroke-width="2" stroke-dasharray="5 4" marker-end="url(#a)"/>'
sv=sv.replace('<defs>',f'<defs><marker id="a" markerWidth="8" markerHeight="8" refX="6" refY="4" orient="auto"><path d="M0 0L8 4L0 8z" fill="{PO}"/></marker>')
for n,k,x,y in pl:
    sv+=f'<circle cx="{x}" cy="{y}" r="21" fill="#2F6FBF" stroke="#fff" stroke-width="2"/><text x="{x}" y="{y+5}" text-anchor="middle" font-size="13" font-weight="600" fill="#fff" font-family="Inter">{k}</text><rect x="{x-38}" y="{y+26}" width="76" height="19" rx="4" fill="#0F1217" opacity=".85"/><text x="{x}" y="{y+40}" text-anchor="middle" font-size="12" fill="#E6E8EB" font-family="Inter">{n}</text>'
sv+='<circle cx="335" cy="205" r="9" fill="#fff" stroke="#14171C" stroke-width="2.5"/></svg>'
layers=[("1","Où se placent les joueurs","ouverte"),("2","Qui occupe quelle place","ouverte"),("3","Comment chacun se comporte","ouverte"),("4","Quels mouvements se répondent","expert"),("5","Comment le ballon circule","lecture seule"),("6","Comment l’équipe défend","lecture seule")]
ly="".join(f'<div style="display:flex;gap:12px;align-items:center;padding:11px 14px;border-bottom:1px solid {DV};background:{SL if i==0 else "transparent"};border-left:4px solid {AC if i==0 else "transparent"};opacity:{1 if i<3 else .6}"><span style="width:24px;height:24px;border-radius:50%;border:1.5px solid {AC if i==0 else LN};display:flex;align-items:center;justify-content:center;font-size:12px;font-weight:600">{a}</span><div style="font-size:13.5px;flex:1">{b}</div><span style="font-size:11.5px;color:{SE}">{c if i>=3 else ""}</span></div>' for i,(a,b,c) in enumerate(layers))
ax=[("Possession","Verticalité",2),("Largeur","Jeu intérieur",2),("Pressing haut","Bloc bas",1),("Ordre","Liberté",3),("Risque","Sécurité",3)]
axh=""
for a,b,n in ax:
    dots="".join(f'<span style="width:{14 if i+1==n else 8}px;height:{14 if i+1==n else 8}px;border-radius:50%;background:{AC if i+1==n else "transparent"};border:2px solid {AC if i+1==n else LN};box-sizing:border-box"></span>' for i in range(5))
    axh+=f'<div style="padding:7px 0"><div style="display:flex;justify-content:space-between;font-size:12.5px"><span>{a}</span><span style="color:{SE}">{b}</span></div><div style="display:flex;justify-content:space-between;align-items:center;margin:5px 8px 0;border-top:2px solid {DV};padding-top:0;position:relative;top:-0px">{dots}</div></div>'
body=f'''<div style="display:flex;flex-direction:column;flex:1;min-height:0;gap:12px">
<div style="display:flex;align-items:center;gap:10px">{pill("Plan A","b")}{pill("Plan B")}{pill("Plan C")}<span style="margin-left:auto;font-size:12px;color:{SE}">Niveau d’édition :</span>{pill("Simple","b")}{pill("Intermédiaire")}{pill("Expert · plus tard")}</div>
<div style="display:flex;gap:18px;flex:1;min-height:0">
<div style="width:330px;display:flex;flex-direction:column;gap:14px">{card("Six couches",f'<div style="margin:-14px -16px">{ly}</div>')}{card("Philosophie de jeu",axh,"flex:1")}</div>
<div style="border:1px solid {DV};border-radius:8px;overflow:hidden;width:450px;height:554px;flex-shrink:0">{sv}</div>
<div style="flex:1;display:flex;flex-direction:column;gap:14px;min-width:0">
{card("Ce que ça change",f'<div style="font-size:13.5px;line-height:1.55">« Pressing très haut : on récupère près du but, mais on court beaucoup. »<br>{chip("Marc Valiot","adjoint")}</div>')}
{card("Avertissements",f'<div style="display:flex;flex-direction:column;gap:12px">{sg("<span style=color:"+AL+">▲</span> Pressing haut sur trois matchs en huit jours : Tavernier et Orsini risquent la blessure.","Dr Inès Ferrand","médecin")}{sg("<span style=color:"+AL+">▲</span> Leur latéral gauche relance mal sous pression (deux matchs vus).","Paul Dessange","recruteur")}{sg("<span style=color:"+AL+">▲</span> Roquelaure ne connaît pas encore le rôle de latéral qui rentre.","Marc Valiot","adjoint")}</div>',"flex:1")}
{card("Budget de complexité",f'<div style="font-size:13.5px;line-height:1.5">Le plan reste à la portée de l’effectif. Structure bien assimilée, pressing encore approximatif.<br>{chip("Marc Valiot","adjoint")}</div>')}
<div style="display:flex;gap:8px">{btn("Confier à l’adjoint")}{btn("Enregistrer",True)}</div></div></div></div>'''
save("Tactique","Tactique","Tactique",body)

# ---------------- ENTRAINEMENT
TH={"Physique":("#3A2E14",AL,"▲"),"Technique":("#16301F",PO,"●"),"Plan":(SL,AC,"■"),"Opposition":("#3A1D1B",NE,"◆"),"Prépa":("#2E2A4A","#B7A8F5","◐"),"Récup":(P2,SE,"○"),"Repos":("transparent",LN,"—")}
def sl(t,i=""):
    if t=="MATCH": return f'<div style="background:#2F6FBF;border-radius:6px;padding:14px;text-align:center;font-weight:600;font-size:14px;height:100%;box-sizing:border-box">Match · US Valbrune reçoit</div>'
    if t=="Repos": return f'<div style="border:1px dashed {LN};border-radius:6px;padding:12px;font-size:13px;color:{SE};height:100%;box-sizing:border-box">Repos</div>'
    k=t.split()[0];bg,fg,sy=TH[k]
    return f'<div style="background:{bg};border:1px solid {fg};border-radius:6px;padding:9px 12px;height:100%;box-sizing:border-box"><div style="font-size:13.5px;font-weight:500;color:{TX}"><span style="color:{fg}">{sy}</span> {t}</div><div style="font-size:12px;color:{SE};margin-top:2px">Intensité {i}</div></div>'
days=[("Lun",("Récup. légère","légère"),"Repos"),("Mar",("Physique","normale"),("Technique","normale")),("Mer",("Plan principal","forte"),("Plan de rechange","normale")),("Jeu",("Opposition interne","forte"),("Coups de pied arrêtés","légère")),("Ven",("Prépa adversaire","normale"),"Repos"),("Sam","MATCH","MATCH"),("Dim",("Récup. légère","légère"),"Repos")]
def cell(x):
    if isinstance(x,str): return sl(x)
    return sl(x[0].replace("Récup. légère","Récup légère").replace("Coups de pied arrêtés","Technique CPA").replace("Prépa adversaire","Prépa adversaire").replace("Opposition interne","Opposition interne").replace("Plan principal","Plan principal").replace("Plan de rechange","Plan de rechange"),x[1])
gr=f'<div style="display:grid;grid-template-columns:60px 1fr 1fr;gap:8px;align-items:stretch"><span></span><span style="font-size:12px;font-weight:600;color:{SE}">Matin</span><span style="font-size:12px;font-weight:600;color:{SE}">Après-midi</span>'
for d,m,a in days: gr+=f'<b style="font-size:13.5px;align-self:center">{d}</b>{cell(m)}{cell(a)}'
gr+="</div>"
leg="".join(f'<span style="font-size:12px;color:{SE}"><span style="color:{v[1]}">{v[2]}</span> {k}</span>' for k,v in TH.items())
body=f'''<div style="display:flex;gap:18px;flex:1;min-height:0">
<div style="flex:1;display:flex;flex-direction:column;gap:12px;min-width:0">{tabs(["Calendrier","Séances individuelles","Modèles"],0)}{card("Semaine 12 · un match",gr,"","Choisir thème et intensité de chaque créneau")}<div style="display:flex;gap:16px;flex-wrap:wrap">{leg}</div></div>
<div style="width:400px;display:flex;flex-direction:column;gap:14px">
{card("Retour du staff",f'<div style="display:flex;flex-direction:column;gap:12px">{sg("<span style=color:"+AL+">▲</span> La semaine est lourde. Si on garde ce rythme, les blessures musculaires vont arriver.","Marc Valiot","adjoint")}{sg("<span style=color:"+AL+">▲</span> Maury et Valcourt ont besoin de repos. Saint-Aubry reprend l’entraînement léger dans environ deux semaines.","Dr Inès Ferrand","médecin")}{sg("<span style=color:"+PO+">✓</span> Le pressing s’installe, mais Pradier manque de minutes pour progresser.","Marc Valiot","adjoint")}</div>')}
{card("Délégation",f'<div style="display:flex;align-items:center;gap:12px"><span style="width:44px;height:24px;border-radius:12px;background:{LN};position:relative;flex-shrink:0"><span style="position:absolute;left:3px;top:3px;width:18px;height:18px;border-radius:50%;background:#fff"></span></span><span style="font-size:13.5px">Confier l’entraînement à Marc Valiot : <b>non</b></span></div>')}
{card("Modèles de semaine",f'<div style="display:flex;gap:8px;flex-wrap:wrap">{btn("Un match")}{btn("Deux matchs")}{btn("Mes modèles")}</div><div style="margin-top:12px">{btn("Lancer l’opposition interne",True)}</div>')}
</div></div>'''
save("Entrainement","Entraînement","Entraînement",body)

# ---------------- RECRUTEMENT
tg=[("Tomas Aubrenne","Ailier droit · 21 ans","Suivi","Bonne, avec doute","Libre dans 3 semaines"),("Hugo Ferlande","Milieu relayeur · 27 ans","Aperçu","À confirmer","Contrat : 6 mois"),("Yanis Torvelle","Défenseur central · 19 ans","Signalé","Inconnue","Aucun")]
lst="".join(f'<div style="display:flex;gap:12px;padding:12px 14px;border-bottom:1px solid {DV};background:{SL if i==0 else "transparent"};border-left:4px solid {AC if i==0 else "transparent"}">{av(n,1,44)}<div style="flex:1"><div style="font-weight:600;font-size:14.5px">{n}</div><div style="font-size:12.5px;color:{SE}">{p}</div><div style="margin-top:6px;display:flex;gap:6px;flex-wrap:wrap">{pill("Connaissance : "+k,"b")}{pill(a)}</div><div style="font-size:12px;color:{SE};margin-top:5px">{d}</div></div></div>' for i,(n,p,k,a,d) in enumerate(tg))
lv=["Inconnu","Signalé","Aperçu","Suivi","Connu","Intime"]
ld="".join(f'<div style="flex:1;text-align:center;padding:8px 0;font-size:12.5px;border:1.5px solid {AC if i<=3 else LN};{"background:"+AB+";color:#fff;font-weight:600" if i==3 else "color:"+(TX if i<3 else SE)};{"border-radius:6px 0 0 6px" if i==0 else "border-radius:0 6px 6px 0" if i==5 else ""}">{t}{" ◀" if i==3 else ""}</div>' for i,t in enumerate(lv))
att=[("Vitesse","rapide à très rapide","Paul Dessange","recruteur"),("Technique","bonne à très bonne","Paul Dessange","recruteur"),("Mental","à peine connu (huit matchs nécessaires)","Paul Dessange","recruteur"),("Potentiel","peut devenir très bon, avec réserve","Paul Dessange","recruteur"),("Fragilité","inconnue avant visite médicale","Dr Inès Ferrand","médecin")]
at="".join(f'<div style="display:grid;grid-template-columns:80px 1fr;gap:8px;padding:8px 0;border-top:1px solid {DV};font-size:13.5px"><span style="color:{SE}">{a}</span><div>{b}<div style="margin-top:3px">{chip(c,d)}</div></div></div>' for a,b,c,d in att)
body=f'''<div style="display:flex;gap:18px;flex:1;min-height:0">
<div style="width:380px;display:flex;flex-direction:column;gap:12px">{tabs(["Cibles","Missions","Bilan"],0)}<div style="display:flex;gap:8px">{btn("Poste ▾")}{btn("Âge ▾")}{btn("Statut ▾")}</div>{card("Liste de suivi",f'<div style="margin:-14px -16px">{lst}</div>',"","3 cibles")}<div style="font-size:12px;color:{SE};line-height:1.5">Aucun prix ici : le montant n’apparaît qu’en négociation.</div>{btn("Demander une mission à Paul Dessange",True,"text-align:center")}</div>
<div style="flex:1;display:flex;flex-direction:column;gap:14px;min-width:0">
{card("",f'<div style="display:flex;gap:16px;align-items:center">{av("Tomas Aubrenne",1,68)}<div><div style="font-size:22px;font-weight:600">Tomas Aubrenne</div><div style="font-size:13px;color:{SE};margin-top:3px">Ailier droit · 21 ans · FC Roquemont · libre dans 3 semaines</div></div></div><div style="font-size:12px;font-weight:600;color:{SE};margin:16px 0 8px">CE QUE NOUS SAVONS DE LUI</div><div style="display:flex">{ld}</div><div style="font-size:13px;line-height:1.6;margin-top:10px">Vu par Paul Dessange : 4 matchs, dernier il y a 9 jours. Aperçu par Marc Valiot : 1 match, il y a 5 semaines.<br><span style="color:{AL}">▲</span> Sans nouvelle observation d’ici 6 semaines, retour au niveau « aperçu ». Jamais observé : jeu de tête.</div>')}
<div style="display:flex;gap:14px;flex:1;min-height:0">
{card("Rapport",f'<div style="font-size:14px;line-height:1.55">« Ailier vif, utile en transition, dribbleur courageux. Forces : démarrage, un contre un, jeu sans ballon. Doutes : placement défensif, jeu de tête non vu, adversaires modestes. Plus rapide que Rémi Chauvet, moins complet. »<div style="margin:8px 0">{pill("À suivre de près","b")} {pill("Confiance moyenne")}</div>{chip("Paul Dessange","recruteur · 14 déc.")}</div><div style="border-top:1px solid {DV};margin-top:12px;padding-top:10px;font-size:13px;line-height:1.5">Second avis : « Plus réservé, je ne l’ai vu que sur un match. »<br>{chip("Marc Valiot","adjoint")}</div>',"flex:1")}
{card("Ce qu’on estime",at,"flex:1")}
</div>
<div style="display:flex;gap:8px;flex-wrap:wrap;align-items:center">{btn("Aller le voir")}{btn("Entretien")}{btn("Références")}{btn("Essai d’une semaine")}{btn("Visite médicale")}<span style="font-size:12.5px;color:{SE};margin-left:8px">Deux clubs le suivent. Un suivi trop appuyé peut faire monter son prix.</span>{btn("Passer à l’offre",True,"margin-left:auto")}</div>
</div></div>'''
save("Recrutement","Recrutement","Recrutement",body)

W,H=1440,900
files=["Messages.dc.html","Effectif.dc.html","Tactique.dc.html","Entrainement.dc.html","Recrutement.dc.html"]
json.dump({"v":3,"createdOnFiles":{"v":1,"at":"2026-12-15T15:30:00Z"},"title":"Maquettes des écrans de gestion","launch":{"view":"canvas"},"pages":[],"boards":{f:{"x":i*(W+80),"y":0,"w":W,"h":H,"title":f.split(".")[0],"is_interactive":True} for i,f in enumerate(files)},"order":files,"notes":{},"designSystems":[]},open("/tmp/gen/project/canvas.json","w"),ensure_ascii=False)

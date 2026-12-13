#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Diagnostic de la tâche 2.1e, étape 0 (2026-12-12) : les passes au sol où le partenaire visé ne prend pas le
ballon, classées par cause (A dépasse son point, B en retard, C traversé entre deux pas, D contrôle raté,
E autre). Lit seulement le journal ; reconstruit le point d'accès de R57 (départ arrêté, gardé) d'après les
trames. Réglages recopiés de jeu/donnees/reglages/agents.json (attributs tous à 50).

Commande, depuis la racine du dépôt (après « cd jeu && ./simu match --graine 42 ») :
    python3 specs/moteur-de-match/calculs/diagnostic_passes_sol.py jeu/sorties/matchs/match-42.journal.jsonl 20
"""
import json, math, sys, collections
CHEMIN = sys.argv[1]
# Tâche 2.2e : REACTION = anticipation.reaction_moyenne, réaction à anticipation 50 (0,3 s avant).
DT=0.1; RAYON=1.0; A=4.0; M=7.0; DELAI_PASSEUR=5
# Retouche (c) du CTO : la réaction est lue dans jeu/donnees/reglages/agents.json, comme dans defense.py.
import json as _json, os as _os
def _lire_reaction():
    chemin=_os.path.join(_os.path.dirname(_os.path.abspath(__file__)),'..','..','..','jeu','donnees','reglages','agents.json')
    d=_json.load(open(chemin, encoding='utf-8'))
    def cherche(o):
        if isinstance(o,dict):
            if 'anticipation.reaction_moyenne' in o: return o['anticipation.reaction_moyenne']['valeur']
            for v in o.values():
                r=cherche(v)
                if r is not None: return r
        return None
    return float(cherche(d))
REACTION=_lire_reaction()
BASE,PARV,AIR=0.4,0.17,0.009
trames={}; evs=[]
for l in open(CHEMIN):
    d=json.loads(l)
    if d['type']=='trame':
        pj={}
        for eq in ('A','B'):
            for j in d['joueurs'][eq]: pj[(eq,j['numero'])]=(j['position'][0],j['position'][1],j['motif'])
        b=d['ballon']; trames[d['pas']]=(b['position'][0],b['position'][1],b['hauteur'],b['etat'],pj)
    elif d['type']=='evenement': evs.append(d)
ctrl=collections.defaultdict(list)
for e in evs:
    if e['genre']=='controle': ctrl[e['pas']].append(e)
def dist(a,b): return math.hypot(a[0]-b[0],a[1]-b[1])
def ral(w): return BASE+PARV*w+AIR*w*w
def pas_roul(w):
    r=ral(w); baisse=r*DT
    if baisse>=w*(1-1e-9): return w*w/(2*r),0.0
    ap=w-baisse; return DT*(w+ap)/2,ap
def duree(x):
    if x<=M*M/(2*A): return math.sqrt(2*x/A)
    return M/A+(x-M*M/(2*A))/M
def pos(s,k): t=trames[s]; return t[4][k][:2]
def bal(s): t=trames[s]; return (t[0],t[1])
def minseg(p0,p1,q):  # distance min du point q au segment p0p1
    dx,dy=p1[0]-p0[0],p1[1]-p0[1]; a=dx*dx+dy*dy
    u=0 if a==0 else max(0,min(1,((q[0]-p0[0])*dx+(q[1]-p0[1])*dy)/a))
    return math.hypot(p0[0]+u*dx-q[0],p0[1]+u*dy-q[1])
def minrel(b0,b1,j0,j1):  # distance min, les deux bougeant en ligne droite pendant le pas
    r0=(b0[0]-j0[0],b0[1]-j0[1]); r1=(b1[0]-j1[0],b1[1]-j1[1])
    return minseg(r0,r1,(0,0))
# vitesse de frappe w0 : le ballon a parcouru d1 au pas de la frappe
def w_depuis(d1):
    lo,hi=0.0,40.0
    for _ in range(60):
        mid=(lo+hi)/2
        if pas_roul(mid)[0]<d1: lo=mid
        else: hi=mid
    return (lo+hi)/2
def prevue(p, ux,uy, w0, depart):
    # positions prévues du ballon aux trames p, p+1, ...
    pts={}; x,y=depart; w=w0; s=p
    while w>0 and s<p+400:
        d,w=pas_roul(w); x+=d*ux; y+=d*uy; pts[s]=(x,y,w); s+=1
    return pts
resultats=[]; ecart_max=0.0
for e in evs:
    if e['genre']!='passe' or e['trajectoire']!='sol' or e['vise'] is None: continue
    p=e['pas']; eq=e['equipe']; adv='B' if eq=='A' else 'A'; vise=(eq,e['vise'])
    tp=e.get('touche_par'); pf=e['pas_fin']
    rec_ok = e['issue']=='recue' and tp and tp['numero']==e['vise']
    ctl=[c for c in ctrl[pf] if tp and c['joueur']==tp['numero'] and c['equipe']==tp['equipe']]
    ctl_issue=ctl[0]['issue'] if ctl else None
    okp = bool(rec_ok and ctl_issue=='reussi')
    depart=tuple(e['position']); b1=bal(p)
    if pf<=p+1:
        resultats.append(dict(ok=okp,pas=p,passeur=eq+str(e['joueur']),vise=eq+str(e['vise']),issue=e['issue'],par=(tp['equipe']+str(tp['numero'])) if tp else '-',pf=pf,P=None,cause='E-coupee-au-depart',dmin_moteur=-1,dmin_cont=-1)); continue
    d1=dist(depart,b1); ux,uy=(b1[0]-depart[0])/d1,(b1[1]-depart[1])/d1
    w0=w_depuis(d1); pts=prevue(p,ux,uy,w0,depart)
    for s in range(p,pf):
        if s in pts and trames[s][3]=='libre': ecart_max=max(ecart_max,dist(pts[s][:2],bal(s)))
    # le point d'accès du visé, comme R57 (départ arrêté, gardé une fois trouvé)
    # Le visé cherche son point au pas p + N, N = plafond(REACTION / DT − 1e-9) (3 avant la tâche 2.2e, 7 depuis).
    c=p+int(math.ceil(REACTION/DT-1e-9)); P=None
    s=c
    while s<=pf and P is None:
        j=pos(s-1,vise)
        for k in range(s, max(pts)+1):
            if k<=s-1: continue
            acc=duree(max(0,dist(j,pts[k][:2])-RAYON))
            if acc<= (k-(s-1))*DT+1e-12:
                P=(pts[k][0],pts[k][1]); kb=k; s_choix=s; t_est=acc; break
        s+=1
    r=dict(ok=okp,pas=p,passeur=eq+str(e['joueur']),vise=eq+str(e['vise']),issue=e['issue'],
           par=(tp['equipe']+str(tp['numero'])) if tp else '-',pf=pf,ctl=ctl_issue,w0=w0)
    # distance la plus courte au ballon (fin de pas, test du moteur ; et continue)
    dmin_moteur=1e9; dmin_cont=1e9; s_cont=None
    for s in range(p+1,pf+1):
        if s-1 not in trames or s not in trames: break
        dm=minseg(bal(s-1),bal(s),pos(s,vise)); dc=minrel(bal(s-1),bal(s),pos(s-1,vise),pos(s,vise))
        dmin_moteur=min(dmin_moteur,dm)
        if dc<dmin_cont: dmin_cont=dc; s_cont=s
    r.update(dmin_moteur=dmin_moteur,dmin_cont=dmin_cont,s_cont=s_cont)
    if P is None:
        r.update(P=None,cause='D' if (tp and tp['equipe']==eq and tp['numero']==e['vise'] and ctl_issue=='rate') else 'E-sans-point'); resultats.append(r); continue
    r.update(P=P,kb=kb,s_choix=s_choix,t_est=t_est,t_ballon=(kb-(s_choix-1))*DT)
    # arrivée réelle du joueur à RAYON du point
    arr=None; dmin_P=1e9; s_dminP=None
    for s in range(s_choix, max(kb,pf)+15):
        if s not in trames: break
        dd=dist(pos(s,vise),P)
        if dd<dmin_P: dmin_P=dd; s_dminP=s
        if arr is None and dd<=RAYON+1e-9: arr=s
    r.update(t_reel=None if arr is None else (arr-(s_choix-1))*DT, arr=arr, dmin_P=dmin_P, s_dminP=s_dminP)
    if s_choix-2 in trames:
        j1=pos(s_choix-1,vise); j0=pos(s_choix-2,vise); vx,vy=(j1[0]-j0[0])/DT,(j1[1]-j0[1])/DT
        dx,dy=P[0]-j1[0],P[1]-j1[1]; dd=math.hypot(dx,dy) or 1
        r['v0']=math.hypot(vx,vy); r['v0vers']=(vx*dx+vy*dy)/dd
    sk=min(kb,pf)
    if sk in trames and sk-1 in trames:
        r['vit']=dist(pos(sk,vise),pos(sk-1,vise))/DT; r['dP_kb']=dist(pos(sk,vise),P)
    # cause
    if tp and tp['equipe']==eq and tp['numero']==e['vise'] and ctl_issue=='rate': cause='D'
    elif tp and tp['equipe']==adv and pf<kb: cause='E-coupee'   # coupée avant son point
    elif dmin_cont<=RAYON and dmin_moteur>RAYON: cause='C'
    elif arr is not None and arr<=kb and r['dP_kb']>RAYON: cause='A'
    elif arr is None or arr>kb: cause='B'
    else: cause='E'
    r['cause']=cause
    resultats.append(r)
ok=sum(1 for r in resultats if r['ok']); tot=len(resultats)
print('passes au sol avec visé:',tot,' prises par le visé (contrôle réussi):',ok, '%.1f %%'%(100*ok/tot))
print('écart max ballon prévu / trame (contrôle de la reconstruction):',round(ecart_max,4))
rate=[r for r in resultats if not r['ok']]
reussies=[r for r in resultats if r['ok']]
print('ratées:',len(rate),collections.Counter(r['cause'] for r in rate))
# Pour E-coupee : le visé serait-il arrivé à temps ?
ec=[r for r in rate if r['cause']=='E-coupee']
print('  coupées : visé à son point avant le ballon prévu',sum(1 for r in ec if r['arr'] is not None and r['arr']<=r['kb']),'/',len(ec))
print('  coupées par issue',collections.Counter(r['issue'] for r in ec))
# vitesses en passant le point, pour toutes les causes
for cz in ('A','B','C','D'):
    L=[r for r in rate if r['cause']==cz]
    if L: print(cz,'n=',len(L),'vitesse moy au passage %.2f'%(sum(r.get('vit',0) for r in L)/len(L)),
               'retard moyen réel-estimé %.2f'%(sum((r['t_reel'] or 99)-r['t_est'] for r in L if r.get('t_reel'))/max(1,sum(1 for r in L if r.get('t_reel')))))
n=int(sys.argv[2]) if len(sys.argv)>2 else 20
print('\n pas  passeur visé issue        par   pf  choix kb  t_est t_bal t_reel  vit  dP_kb dminP@pas  dmin_mot dmin_cont cause')
for r in rate[:n]:
    if r.get('P') is None:
        print('%5d %-4s %-4s %-12s %-4s %5d  (aucun point d accès)  dmin_mot %.2f cont %.2f %s'%(r['pas'],r['passeur'],r['vise'],r['issue'],r['par'],r['pf'],r['dmin_moteur'],r['dmin_cont'],r['cause'])); continue
    print('%5d %-4s %-4s %-12s %-4s %5d %5d %5d %5.2f %5.2f %6s %5.2f %5.2f %5.2f@%d %8.2f %8.2f  %s'%(r['pas'],r['passeur'],r['vise'],r['issue'],r['par'],r['pf'],r['s_choix'],r['kb'],r['t_est'],r['t_ballon'],
      '-' if r['t_reel'] is None else '%.2f'%r['t_reel'],r.get('vit',-1),r.get('dP_kb',-1),r['dmin_P'],r['s_dminP'],r['dmin_moteur'],r['dmin_cont'],r['cause']))

print()
for cz in ('A','B'):
    L=[r for r in rate if r['cause']==cz and 'v0' in r]
    print(cz,'vitesse au choix moy %.2f, composante vers le point moy %.2f ; part qui partait en s eloignant (composante<0) %d/%d'%(
        sum(r['v0'] for r in L)/len(L), sum(r['v0vers'] for r in L)/len(L), sum(1 for r in L if r['v0vers']<0), len(L)))
    if cz=='A':
        print('  A : avance réelle sur le ballon (t_bal - t_reel) moy %.2f s ; estimée (t_bal - t_est) moy %.2f s ; estimée < 0,05 s : %d'%(
          sum(r['t_ballon']-r['t_reel'] for r in L)/len(L), sum(r['t_ballon']-r['t_est'] for r in L)/len(L), sum(1 for r in L if r['t_ballon']-r['t_est']<0.05)))
        print('  A : distance au point quand le ballon y passe, moy %.2f'%(sum(r['dP_kb'] for r in L)/len(L)))
    if cz=='B':
        print('  B : retard réel moy %.2f s'%(sum(((r['t_reel'] or 99)-r['t_ballon']) for r in L if r['t_reel'])/max(1,sum(1 for r in L if r['t_reel']))),
              ' jamais arrivé :',sum(1 for r in L if r['t_reel'] is None))
cc=[r for r in rate if r.get('dmin_cont',-1)>=0 and r['dmin_cont']<=RAYON and r['dmin_moteur']>RAYON]
print('C au sens large (contact continu manqué par le test fin de pas), toutes causes :',len(cc), collections.Counter(r['cause'] for r in cc))
dep=[r for r in rate if r['cause']=='E-coupee-au-depart']
print('coupées au départ : pf==p',sum(1 for r in dep if r['pf']==r['pas']),' issue',collections.Counter(r['issue'] for r in dep))

print()
avec=[r for r in resultats if r.get('P') is not None and r.get('t_est') is not None]
print('avance estimée (t_bal - t_est) sur toutes les passes avec point :', collections.Counter(round(min(r['t_ballon']-r['t_est'],0.5),1) for r in avec))
def tranche(r):
    if r['t_reel'] is None: return 'jamais'
    a=r['t_ballon']-r['t_reel']
    return 'retard' if a<0 else ('0-0,2' if a<0.2 else ('0,2-0,5' if a<0.5 else '>=0,5'))
tab=collections.defaultdict(lambda:[0,0])
for r in avec:
    if r.get('cause') in ('E-coupee',): continue
    tab[tranche(r)][0 if r['ok'] else 1]+=1
print('avance réelle -> [réussies, ratées hors coupées avant le point] :',dict(tab))
for m in (0.1,0.2,0.3):
    L=[r for r in rate if r['cause']=='A']
    print('marge %.1f s sur l estimation départ arrêté : A qui attendraient %d/%d'%(m,sum(1 for r in L if r['t_ballon']-r['t_est']>=m-1e-9),len(L)))
print()
dd=[]
for r in rate:
    if r['cause']!='E-coupee-au-depart' or r['par']=='-': continue
    eqp=r['passeur'][0]; num=int(r['passeur'][1:]); t=r['par']
    dd.append(dist(pos(r['pas']-1,(eqp,num)), pos(r['pas'],(t[0],int(t[1:])))))
dd.sort(); print('coupées au départ : distance passeur-toucheur, médiane %.2f, 90e centile %.2f'%(dd[len(dd)//2],dd[int(.9*len(dd))]))
for r in rate:
    if r['pas'] in (124,1474,718):
        print(r['pas'],{k:(round(v,2) if isinstance(v,float) else v) for k,v in r.items()})
print()
for r in rate[:20]:
    eqv=r['vise'][0]; nv=int(r['vise'][1:])
    if r.get('P') is None:
        s=r['pf']; v=dist(pos(s,(eqv,nv)),pos(s-1,(eqv,nv)))/DT; d=dist(pos(s,(eqv,nv)),bal(s))
        print('%5d %5s %-4s %-4s %-11s est - bal - reel -  vit@pf %.1f  dist@pf %.1f %s'%(r['pas'],'%d:%02d'%(r['pas']//600,(r['pas']%600)//10),r['vise'],r['par'],r['issue'],v,d,r['cause']))
    else:
        print('%5d %5s %-4s %-4s %-11s est %.2f bal %.2f reel %s vit %.1f dmin %.2f dP %.2f %s'%(r['pas'],'%d:%02d'%(r['pas']//600,(r['pas']%600)//10),r['vise'],r['par'],r['issue'],r['t_est'],r['t_ballon'],'-' if r['t_reel'] is None else '%.2f'%r['t_reel'],r['vit'],r['dmin_cont'],r['dP_kb'],r['cause']))

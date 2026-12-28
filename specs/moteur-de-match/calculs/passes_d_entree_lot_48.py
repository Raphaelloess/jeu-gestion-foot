#!/usr/bin/env python3
"""Lot 48 : les passes tentées qui vont de 25 m ou plus du but adverse vers la zone de moins de 25 m, par distance de départ, nature (sol, lobée, centre), couloir de départ et d'arrivée (réel et moteur, même définition que le lot 47).

Usage :
  python3 -I specs/moteur-de-match/calculs/passes_d_entree_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_d_entree_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

Sorties par équipe et par match : le total des tentatives, puis les quatorze groupes les plus fréquents (distance de départ, nature, couloir de départ, couloir d'arrivée) avec leur part précise. Le couloir est « couloir » à
11,33 m de l'axe ou plus, « axe » sinon (le tiers de la largeur).
"""
import importlib.util,os,sys,json
from collections import Counter, defaultdict
ICI=os.path.dirname(os.path.abspath(__file__))
spec=importlib.util.spec_from_file_location("l48",os.path.join(ICI,"entrees_dans_la_zone_lot_48.py")); L=importlib.util.module_from_spec(spec); spec.loader.exec_module(L)
L47=L.L47
def kind(e):
    return 'centre' if e['centre'] else e['traj']
c=Counter(); ok=Counter(); n=0
mode=sys.argv[1]
periodes=[]
if mode=='moteur':
    for ch in sys.argv[2:]:
        ps,_=L.lire_moteur(ch); periodes+=ps; n+=1
else:
    from collections import defaultdict
    for nom in L47.FICHIERS:
        pm=defaultdict(list)
        for e in json.load(open(f"{sys.argv[2]}/events_{nom}.json")): pm[(e["matchId"],e["matchPeriod"])].append(e)
        n+=len({m for m,_ in pm})
        for (m,p),evs in pm.items():
            if p not in('1H','2H'):continue
            evs.sort(key=lambda e:(e['eventSec'],e['id'])); periodes.append(L.evenements_reel(evs))
pm_=2*n
for norm in periodes:
    for e in norm:
        if e['genre']!='passe' or e['x1'] is None: continue
        d0=L47.dist_but(e['x0'],e['y0']); d1=L47.dist_but(e['x1'],e['y1'])
        if d0>=25 and d1<25:
            band='25-35' if d0<35 else ('35-45' if d0<45 else '45+')
            k=(band,kind(e),L.couloir(e['y0']),L.couloir(e['y1']))
            c[k]+=1; ok[k]+=e['ok']
tot=sum(c.values())
print(mode,'tentees vers la zone depuis 25m+ :',tot/pm_)
for k,v in sorted(c.items(),key=lambda x:-x[1])[:14]:
    print(k, f"{v/pm_:.2f}", f"{100*ok[k]/v:.0f}%")

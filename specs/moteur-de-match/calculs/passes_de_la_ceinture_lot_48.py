#!/usr/bin/env python3
"""Lot 48 : la direction des passes dans la ceinture de 25 à 60 m du but adverse, et leur précision (réel et moteur, même définition ; centres exclus, remises exclues).

Usage :
  python3 -I specs/moteur-de-match/calculs/passes_de_la_ceinture_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/passes_de_la_ceinture_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]

Une passe va « vers l'avant » quand son arrivée est à plus de 5 m plus loin en x que son départ, « vers l'arrière » à plus de 5 m moins loin, « latérale » sinon (repère où l'équipe attaque vers x croissant). Sorties par équipe et par match :
nombre et part précise, par bande de distance du départ au but (25-35, 35-45, 45-60 m) et par direction.
"""
import importlib.util,sys,json,math,os
from collections import defaultdict
ICI=os.path.dirname(os.path.abspath(__file__))
spec=importlib.util.spec_from_file_location("l48",os.path.join(ICI,"entrees_dans_la_zone_lot_48.py")); L=importlib.util.module_from_spec(spec); spec.loader.exec_module(L)
L47=L.L47
mode=sys.argv[1]; per=[]; n=0
if mode=='moteur':
    for ch in sys.argv[2:]:
        ps,_=L.lire_moteur(ch); per+=ps; n+=1
else:
    for nom in L47.FICHIERS:
        pm=defaultdict(list)
        for e in json.load(open(f"{sys.argv[2]}/events_{nom}.json")): pm[(e["matchId"],e["matchPeriod"])].append(e)
        n+=len({m for m,_ in pm})
        for (m,p),evs in pm.items():
            if p not in('1H','2H'):continue
            evs.sort(key=lambda e:(e['eventSec'],e['id'])); per.append(L.evenements_reel(evs))
B=((25,35),(35,45),(45,60))
t=defaultdict(lambda:[0,0])
for norm in per:
    for e in norm:
        if e['genre']!='passe' or e['x1'] is None or e['centre']: continue
        d0=L47.dist_but(e['x0'],e['y0'])
        for b in B:
            if b[0]<=d0<b[1]:
                dx=e['x1']-e['x0']
                dirn='avant' if dx>5 else ('arriere' if dx<-5 else 'lat')
                for k in ((b,dirn,e['traj']),(b,dirn,'tout')):
                    t[k][0]+=1; t[k][1]+=e['ok']
pm_=2*n
print(mode)
for b in B:
    for d in('avant','lat','arriere'):
        for tr in ('sol','lobee','tout'):
            a,o=t[(b,d,tr)]
            if tr=='tout': print(f"  {b} {d} {tr}: {a/pm_:.2f} par equipe et par match, precises {100*o/max(a,1):.1f} %")

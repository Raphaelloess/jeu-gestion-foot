#!/usr/bin/env python3
"""Lot 48 : les visites classées « conduite » (lot 48, entrees_dans_la_zone_lot_48.py) : qu'y a-t-il avant le premier événement dans la zone ? Une passe précise arrivée hors de la zone, ou un geste neutre (le moteur écrit ses
conduites comme des événements, le réel non) ; et, après une passe, la distance de la réception au premier événement dans la zone.

Usage :
  python3 -I specs/moteur-de-match/calculs/conduites_avant_la_zone_lot_48.py reel /tmp/wyscout
  python3 -I specs/moteur-de-match/calculs/conduites_avant_la_zone_lot_48.py moteur journal1.jsonl [journal2.jsonl ...]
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
dist=[];tavant={'passe':0,'neutre':0,'autre':0};dt=[]
for norm in per:
    seqs=L47.sequences(norm)
    for k,(eq,evs,r,f) in enumerate(seqs):
        i0=None
        for j,e in enumerate(evs):
            if e['genre']=='remise':continue
            if L47.arrive(e) or L47.zone(e): i0=j;break
        if i0 is None: continue
        cl,dep=L.classer(seqs,k,i0)
        if cl!='conduite': continue
        a=evs[i0-1]; e0=evs[i0]
        tavant[a['genre'] if a['genre'] in tavant else 'autre']+=1
        if a['genre']=='passe':
            dist.append(math.hypot(e0['x0']-a['x1'],e0['y0']-a['y1'])); 
            dt.append(L47.dist_but(a['x1'],a['y1']))
dist.sort(); dt.sort()
pm_=2*n
print(mode,'conduite: avant=',{k:round(v/pm_,2) for k,v in tavant.items()})
if dist: print(' apres passe: n/pm=%.2f distance reception->premier evenement en zone: mediane %.1f m, p25 %.1f p75 %.1f p90 %.1f ; reception a mediane %.1f m du but, p25 %.1f p75 %.1f'%(len(dist)/pm_,dist[len(dist)//2],dist[len(dist)//4],dist[3*len(dist)//4],dist[int(.9*len(dist))],dt[len(dt)//2],dt[len(dt)//4],dt[3*len(dt)//4]))

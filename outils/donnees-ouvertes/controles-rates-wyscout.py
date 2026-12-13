# Taux de perte au premier contact après une passe réussie, données Wyscout (Pappalardo et coll., 2019).
# Usage : python3 outils/donnees-ouvertes/controles-rates-wyscout.py events_England.json events_France.json ...
# Fichiers : events.zip de https://figshare.com/articles/dataset/Events/7770599 (77 Mo, à décompresser hors du dépôt).
import json, sys, math, collections
SUB = {80:'centre',83:'passe haute',84:'longue (launch)',85:'passe simple',86:'passe en profondeur',82:'tête'}
POSS = {85,83,84,86,80,82,71,72,100,70}  # l'adversaire joue le ballon (hors duels)
def cls(m):
    return '<10 m' if m<10 else '10-20 m' if m<20 else '20-30 m' if m<30 else '30-40 m' if m<40 else '40 m et +'
out = collections.defaultdict(lambda: [0,0,0]); matchs=set()
for f in sys.argv[1:]:
    ev = json.load(open(f))
    for i,e in enumerate(ev[:-2]):
        if e['eventId']!=8 or len(e['positions'])<2: continue
        if 1801 not in {t['id'] for t in e['tags']}: continue
        n=ev[i+1]; m=ev[i+2]
        if n['matchId']!=e['matchId'] or n['teamId']!=e['teamId']: continue
        matchs.add(e['matchId'])
        nt={t['id'] for t in n['tags']}
        bas = n['subEventId']==72 and 1302 in nt
        haut = n['subEventId']==72 and m['matchId']==n['matchId'] and m['teamId']!=n['teamId'] and m['subEventId'] in POSS
        p0,p1=e['positions'][0],e['positions'][1]
        d=math.hypot((p1['x']-p0['x'])*1.05,(p1['y']-p0['y'])*0.68)
        for k in (('type',SUB.get(e['subEventId'],'autre')),('longueur',cls(d)),('tout','tout')):
            o=out[k]; o[0]+=1; o[1]+=bas; o[2]+=(bas or haut)
    del ev
print('matchs:',len(matchs))
print('classe | passes réussies | « missed ball » | fourchette haute')
for k in sorted(out):
    a,b,c=out[k]; print(f'{k[0]} {k[1]} | {a} | {100*b/a:.2f} % | {100*c/a:.2f} %')

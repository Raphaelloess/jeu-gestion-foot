# Lot 41. Usage : python3 -I matrice_des_passes_lot_41.py reel /tmp/wyscout   |   python3 -I matrice_des_passes_lot_41.py moteur journal1.jsonl ...  (matrice tiers de départ -> tiers d'arrivée des passes réussies, par équipe et par match ; tiers 0-35 / 35-70 / 70-105 m vus de son but)
# Passes réussies : matrice tiers de départ -> tiers d'arrivée, par équipe et par match
import json,sys
from collections import Counter
mode=sys.argv[1]
c=Counter()
T=lambda u:0 if u<35 else (1 if u<70 else 2)
if mode=='reel':
    PAYS=["England","France","Germany","Italy","Spain"]; n_eq=0
    for pays in PAYS:
        ev=json.load(open(f"{sys.argv[2]}/events_{pays}.json",encoding='utf-8')); mt=set()
        for e in ev:
            mt.add((e['matchId'],e['teamId']))
            if e['eventName']=='Pass' and e['subEventName'] not in ('Hand pass','Cross') and len(e.get('positions',[]))>=2:
                tags={t['id'] for t in e['tags']}
                if 1801 in tags: c[(T(e['positions'][0]['x']*1.05),T(e['positions'][1]['x']*1.05))]+=1
        n_eq+=len(mt)
else:
    n_eq=2*len(sys.argv[2:])
    for ch in sys.argv[2:]:
        sens={}
        with open(ch,encoding='utf-8') as f:
            for l in f:
                if not l.startswith('{"type":"evenement"'): continue
                e=json.loads(l)
                if e['genre']=='debut_de_periode': sens[e['pas']]=e['sens']
                elif e['genre']=='passe' and e.get('remise')=='non' and e['issue']=='recue' and e.get('arrivee'):
                    s=None
                    for p in sorted(sens):
                        if p<=e['pas']: s=sens[p][e['equipe']]
                    c[(T(e['position'][0]*s+52.5),T(e['arrivee'][0]*s+52.5))]+=1
print('depart\\arrivee   def     med     off    (par equipe et par match)')
for a in range(3):
    print(a,' '.join('%7.1f'%(c[(a,b)]/n_eq) for b in range(3)))

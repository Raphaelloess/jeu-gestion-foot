# Lot 41. Usage : python3 -I duree_des_prises_reel_lot_41.py /tmp/wyscout  (le réel : temps entre le début d'une passe précise et la passe suivante de la même équipe, par tiers de départ de la seconde)
# Réel : temps entre le début d'une passe précise et le début de la passe suivante de la même équipe (chaîne), par tiers de DÉPART de la 2e passe
import json,sys,statistics as S
from collections import defaultdict,Counter
PAYS=["England","France","Germany","Italy","Spain"]
d=sys.argv[1]
gaps=defaultdict(list); nb=Counter(); chains=Counter(); acc=Counter(); ev_types=Counter()
for pays in PAYS:
    ev=json.load(open(f"{d}/events_{pays}.json",encoding='utf-8'))
    ev.sort(key=lambda e:(e['matchId'],e['matchPeriod'],e['eventSec']))
    prev=None
    for e in ev:
        nm=e['eventName']
        if nm in ('Interruption','Save attempt','Shot'): prev=None; continue
        if nm=='Pass' and e['subEventName'] not in ('Hand pass','Cross') and len(e.get('positions',[]))>=2:
            tags={t['id'] for t in e['tags']}
            x0=e['positions'][0]['x']
            if prev and prev['m']==e['matchId'] and prev['p']==e['matchPeriod'] and prev['team']==e['teamId'] and prev['acc']:
                g=e['eventSec']-prev['t']
                if 0<g<20:
                    t=0 if x0<100/3 else (1 if x0<200/3 else 2)
                    gaps[t].append(g)
            prev={'m':e['matchId'],'p':e['matchPeriod'],'team':e['teamId'],'acc':1801 in tags,'t':e['eventSec']}
        elif nm=='Pass':
            prev=None
        else:
            # un autre événement (duel, touche...) : la chaîne n'est plus une simple suite de passes
            prev=None
for t in range(3):
    g=sorted(gaps[t]); n=len(g)
    print('tiers',t,'n',n,'mediane %.2f moyenne %.2f p25 %.2f p75 %.2f'%(S.median(g),S.mean(g),g[n//4],g[3*n//4]))

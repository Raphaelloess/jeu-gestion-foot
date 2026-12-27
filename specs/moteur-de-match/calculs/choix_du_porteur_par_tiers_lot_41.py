# Lot 41. Usage : python3 -I choix_du_porteur_par_tiers_lot_41.py match-N.decisions.jsonl ...  (fichiers de ./simu match --notes-du-porteur ; le choix du porteur par tiers de départ, sens d'attaque lu sur les conduites vers le but)
import json,sys
from collections import Counter,defaultdict
# decisions du porteur par tiers de départ (sens lu sur conduite_but), choix par tiers
c=defaultdict(Counter); cas=Counter(); n=0
for ch in sys.argv[1:]:
    with open(ch,encoding='utf-8') as f:
        for l in f:
            if not l.startswith('{"genre":"decision"'): continue
            d=json.loads(l)
            s=None
            for o in d['options']:
                if o['option']=='conduite_but':
                    s=1 if o['point'][0]-d['position'][0]>0 else -1
            if s is None: continue
            u=d['position'][0]*s+52.5
            t=0 if u<35 else (1 if u<70 else 2)
            cas[d['cas']]+=1
            if d['cas']!='jeu': continue
            c[t][d['choix']]+=1
            c[t]['_n']+=1
print(cas)
for t in range(3):
    n=c[t]['_n']
    print(t,n,[(k,v,round(100*v/n,1)) for k,v in c[t].most_common() if k!='_n'])

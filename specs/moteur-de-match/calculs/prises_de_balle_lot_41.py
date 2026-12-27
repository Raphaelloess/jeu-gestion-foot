# Lot 41. Usage : python3 -I prises_de_balle_lot_41.py match-N.decisions.jsonl ...  (les « prises » : décisions consécutives d'un même joueur ; durée et progression par tiers du premier pas)
import json,sys
from collections import Counter,defaultdict
# possessions individuelles (« prises ») : décisions consécutives du même joueur ; tiers au premier pas
st=defaultdict(lambda: defaultdict(list))
for ch in sys.argv[1:]:
    cur=None; prev=None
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
            key=(d['equipe'],d['numero'])
            if prev and prev[0]==key and d['pas']-prev[1]<=15:
                cur['n']+=1; cur['fin']=d['choix']; cur['pas_fin']=d['pas']; cur['u_fin']=u
            else:
                if cur: 
                    t=0 if cur['u0']<35 else (1 if cur['u0']<70 else 2)
                    st[t]['x'].append(cur)
                cur={'u0':u,'n':1,'fin':d['choix'],'pas0':d['pas'],'pas_fin':d['pas'],'u_fin':u,'cle':key}
            prev=(key,d['pas'])
    if cur:
        t=0 if cur['u0']<35 else (1 if cur['u0']<70 else 2); st[t]['x'].append(cur)
import statistics as S
for t in range(3):
    x=st[t]['x']; n=len(x)
    fins=Counter(('passe' if c['fin'].startswith('passe') else c['fin'].split('_')[0]) for c in x)
    dur=[(c['pas_fin']-c['pas0']+1)/10 for c in x]
    prog=[(c['u_fin']-c['u0']) for c in x]
    print('tiers',t,'prises',n,'(par equipe-match: %.1f)'%(n/8),'decisions/prise %.2f'%(sum(c['n'] for c in x)/n),'duree med %.1f moy %.1f s'%(S.median(dur),S.mean(dur)),'progression med %.1f m moy %.1f'%(S.median(prog),S.mean(prog)))
    print('   fin:',[(k,v,round(100*v/n,1)) for k,v in fins.most_common()])
    seule=sum(1 for c in x if c['n']==1)
    print('   prises a une seule decision: %.1f%%'%(100*seule/n))

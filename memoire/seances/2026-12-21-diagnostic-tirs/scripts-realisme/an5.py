import json,collections,sys,statistics,math
def load(dirn,s):
    return [json.loads(x) for x in open(f'{dirn}/match-{s}.journal.jsonl') if '"evenement"' in x[:25]]
def goal_sign_fn(ev):
    # A attaque +x en 1re période ; détecte par position des tirs
    pass
def analyse(dirn,seeds,team):
    P=[]  # possessions
    for s in seeds:
        ev=load(dirn,s)
        # bascule de période
        cur=None
        for e in ev:
            g=e['genre']
            if g=='possession':
                if cur: P.append(cur)
                cur={'eq':e['equipe'],'pas':e['pas'],'pos':e['position'],'mode':e['issue'],'tirs':[],'passes':0,'but':0,'s':s,'conduites':0}
            elif cur and g=='tir' and e['equipe']==cur['eq']:
                cur['tirs'].append(e)
            elif cur and g=='passe' and e['equipe']==cur['eq'] and e['issue'] in('recue','interceptee','contree','hors_jeu'):
                cur['passes']+=1
            elif cur and g=='but' and e['pour']==cur['eq']:
                cur['but']+=1
        if cur: P.append(cur)
    return P
if __name__=='__main__':
    dirn,team=sys.argv[1],sys.argv[2]
    P=[p for p in analyse(dirn,range(1,11),team) if p['eq']==team]
    n=len(P); print(dirn,team,'possessions',n)
    st=[p for p in P if p['tirs']]
    print(' avec >=1 tir %.1f%%'%(100*len(st)/n),' tirs total',sum(len(p['tirs']) for p in P),'tirs/poss %.2f'%(sum(len(p['tirs']) for p in P)/n), 'max tirs dans une possession',max(len(p['tirs']) for p in P))
    print(' mode d obtention:',collections.Counter(p['mode'] for p in P).most_common())
    print(' tir par mode: ',{m:'%.2f'%(sum(len(p['tirs']) for p in P if p['mode']==m)/max(1,sum(1 for p in P if p['mode']==m))) for m in set(p['mode'] for p in P)})
    # temps du début au 1er tir
    dt=[(p['tirs'][0]['pas']-p['pas'])/10 for p in st]
    print(' delai debut->1er tir (s) quartiles',statistics.quantiles(dt,n=4), ' part <=3 s %.1f%%'%(100*sum(1 for x in dt if x<=3)/len(dt)))
    print(' passes avant le tir (par possession tirante): ',collections.Counter(min(p['passes'],6) for p in st))
    # distance au but adverse de l obtention : en x absolu, + on prend |x| du côté du but attaqué : approx via 1er tir
    # position d'obtention vs signe du but : le but visé a le signe de x du tir
    def depth(p):
        t=[e for e in P if False]
    ds=[]
    for p in st:
        sg=1 if p['tirs'][0]['vise_but'] is not None and p['tirs'][0]['position'][0]>0 else -1
        ds.append(52.5-sg*p['pos'][0])
    print(' distance au but adverse au moment de l obtention, possessions tirantes quartiles',[round(x,1) for x in statistics.quantiles(ds,n=4)])
    # distance du 1er tir
    dd=[]
    for p in st:
        for t in p['tirs']:
            x,y=t['position']; sg=1 if x>0 else -1
            dd.append(math.hypot(52.5-sg*x,y))
    print(' distance des tirs: quartiles',[round(x,1) for x in statistics.quantiles(dd,n=4)],' 12-18m %.1f%%'%(100*sum(1 for x in dd if 12<=x<18)/len(dd)),' >18 %.1f%%'%(100*sum(1 for x in dd if x>=18)/len(dd)))
    # possessions sans tir: distribution durée
    ds2=[p['passes'] for p in P if not p['tirs']]; print(' passes dans possessions sans tir moy %.1f ; avec tir moy %.1f'%(statistics.mean(ds2),statistics.mean(p['passes'] for p in st)))

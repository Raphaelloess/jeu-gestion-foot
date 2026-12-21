import sys,json,collections,statistics,math,os,bisect
exec(open('/tmp/an6.py').read())
dirn='/tmp/res/'+os.environ['SC']
poss=collections.defaultdict(list); nposs=0; stats=collections.Counter()
for sd in range(1,11):
    L=charge(dirn,sd)
    ev=[json.loads(x) for x in open(f'{dirn}/match-{sd}.journal.jsonl') if '"genre":"possession"' in x]
    starts=[(e['pas'],e['equipe'],e['issue']) for e in ev]
    ps=[s[0] for s in starts]
    nposs+=sum(1 for s in starts if s[1]=='A')
    for d in L:
        if d['equipe']!='A': continue
        i=bisect.bisect_right(ps,d['pas'])-1
        if i<0 or starts[i][1]!='A': continue
        poss[(sd,starts[i][0])].append(d)
P=list(poss.values()); n=nposs
print(dirn,'possessions A (journal)',n,'avec >=1 décision de jeu',len(P))
def tire(p): return any(d['choix']=='tir' for d in p)
for lim in (25,18,12):
    z=[p for p in P if any(d['dist']<lim for d in p)]
    print(' atteignent <%d m: %.1f%% des possessions ; parmi elles %.1f%% tirent'%(lim,100*len(z)/n,100*sum(1 for p in z if tire(p))/len(z)))
print(' tirent: %.1f%% des possessions'%(100*sum(1 for p in P if tire(p))/n))
# dans les possessions qui atteignent <25m : première décision à <25m est-elle un tir ?
z=[p for p in P if any(d['dist']<25 for d in p)]
fi=[next(d for d in p if d['dist']<25) for p in z]
print(' 1re décision de la possession à <25 m : tir dans %.1f%% des cas'%(100*sum(1 for d in fi if d['choix']=='tir')/len(fi)))
dd=collections.Counter(); 
# décisions à <25 m dans la possession avant tir ou fin
k=[sum(1 for d in p if d['dist']<25) for p in z]
print(' nb de décisions à <25 m par possession: quartiles',statistics.quantiles(k,n=4),' dont possessions où une seule décision: %.1f%%'%(100*sum(1 for x in k if x==1)/len(k)))
# temps passé à <25 m avant le tir

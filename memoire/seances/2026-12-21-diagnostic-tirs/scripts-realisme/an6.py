import json,collections,sys,math,statistics
def charge(dirn,seed):
    L=[json.loads(x) for x in open(f'{dirn}/match-{seed}.decisions.jsonl')][1:-1]
    sg={}
    for d in L:
        for o in d['options']:
            if o['option']=='tir': sg[(d['equipe'],d['pas'])]=1 if o['point'][0]>0 else -1
    sw={}
    for e in 'AB':
        ps=sorted(p for (ee,p) in sg if ee==e)
        if not ps: continue
        first=sg[(e,ps[0])]; ch=[p for p in ps if sg[(e,p)]!=first]
        sw[e]=(first,ch[0] if ch else 10**9)
    for d in L:
        if d['equipe'] in sw:
            first,p=sw[d['equipe']]; gx=first*52.5 if d['pas']<p else -first*52.5
            d['dist']=math.hypot(gx-d['position'][0],d['position'][1])
        else: d['dist']=999
    return L

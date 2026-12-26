import json,math,sys
J='/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-1.journal.jsonl'
sens={'A':1,'B':-1}; ev=[]; tr={}
for l in open(J):
    d=json.loads(l)
    if d['type']=='trame': tr[d['pas']]=d
    elif d['type']=='evenement':
        if d['genre']=='debut_de_periode': sens=d['sens']
        if d['genre']=='passe' and d['issue']=='recue':
            ev.append((d,dict(sens)))
out=[]
for d,s in ev:
    e=d['equipe']; sg=s[e]
    x0,y0=d['position']; x1,y1=d['arrivee']
    def dans(x,y): return x*sg>=36 and abs(y)<=20.16
    if dans(x0,y0) or not dans(x1,y1): continue
    t=tr.get(d['pas_fin'])
    if not t: continue
    o='B' if e=='A' else 'A'
    ds=sorted(math.hypot(j['position'][0]-x1,j['position'][1]-y1) for j in t['joueurs'][o][1:])
    out.append((d['pas'],d['pas_fin'],e,d['joueur'],d['vise'],round(ds[0],1),round(ds[1],1),sg,(x0,y0),(x1,y1)))
for o in out: print(o)

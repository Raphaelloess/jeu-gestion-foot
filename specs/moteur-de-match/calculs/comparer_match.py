import json,sys,collections as C
ev=[];n=l=0;prev=None
for line in open(sys.argv[1]):
    d=json.loads(line)
    if d['type']=='evenement': ev.append(d)
    elif d['type']=='trame':
        cur={}
        for e in ('A','B'):
            for j in d.get('joueurs',{}).get(e,[]) if isinstance(d.get('joueurs'),dict) else []:
                cur[(e,j.get('numero'))]=(j.get('position'),j.get('motif'))
        if prev:
            for k,(q,m) in cur.items():
                if m=='interception' and k in prev and q and prev[k][0]:
                    o=prev[k][0];n+=1;l+=((q[0]-o[0])**2+(q[1]-o[1])**2)**.5<0.15
        prev=cur
g=C.Counter(e['genre'] for e in ev)
print('buts',g.get('but'),'tirs',g.get('tir'),'passes',g.get('passe'))
print('possession',C.Counter(e.get('issue') for e in ev if e['genre']=='possession').most_common(6))
print('pas en interception',n,'dont sous 1,5 m/s',l)

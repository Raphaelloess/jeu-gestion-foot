import sys,json,collections,statistics,math,os
exec(open('/tmp/an6.py').read())
dirn='/tmp/res/'+os.environ['SC']; lo,hi=float(os.environ['LO']),float(os.environ['HI'])
allD=[]
for sd in range(1,11):
    L=charge(dirn,sd); allD+=[d for d in L if d['equipe']=='A' and d['cas']=='jeu']
sel=[d for d in allD if lo<=d['dist']<hi]
print(dirn,lo,hi,len(sel))
tir=[d for d in sel if d['choix']=='tir']
print(' tirs',len(tir),'%.1f%%'%(100*len(tir)/len(sel)))
def best(d,k):
    c=[x for x in d['options'] if x['option']==k]; return max(c,key=lambda x:x['note_sans_bruit']) if c else None
cs=[best(d,'tir')['p'] for d in sel if best(d,'tir')]
print(' c tir quartiles',[round(x,3) for x in statistics.quantiles(cs,n=4)])
for k in ['passe_sol','conduite_but','temporisation','dribble']:
    v=[best(d,k) for d in sel if best(d,k)]
    print(' ',k,'n',len(v),'p med %.2f q med %.3f note med %.3f'%(statistics.median(x['p'] for x in v),statistics.median(x.get('q',0) for x in v),statistics.median(x['note_sans_bruit'] for x in v)))
# premiere decision vs autres, parmi tirs
print(' tirs par possession_pas:',collections.Counter(min(d['possession_pas']//5*5,30) for d in tir))
print(' composante Q de la meilleure alternative lorsqu on tire/ne tire pas')
for flag in (True,False):
    cc=collections.Counter()
    for d in sel:
        if (d['choix']=='tir')!=flag: continue
        alts=[x for x in d['options'] if x['option']!='tir' and 'composante' in x]
        if not alts: continue
        b=max(alts,key=lambda x:x['note_sans_bruit']); cc[b['composante']]+=1
    print('  tir choisi' if flag else '  tir non choisi',cc)
# ratio c/Qmax pour tirs non choisis et choisis : p*Q de la meilleure passe vs c
r=[]
for d in sel:
    t=best(d,'tir')
    if not t: continue
    ps=[x for x in d['options'] if x['option'] in('passe_sol','passe_lobee')]
    if not ps: continue
    bp=max(ps,key=lambda x:x['note_sans_bruit'])
    r.append((d['choix']=='tir',t['p'],bp['p']*bp['q'], bp['q']))
print(' c du tir moyen quand tir %.3f / quand pas tir %.3f ; p*Q meilleure passe %.3f / %.3f'%(statistics.mean(x[1] for x in r if x[0]),statistics.mean(x[1] for x in r if not x[0]),statistics.mean(x[2] for x in r if x[0]),statistics.mean(x[2] for x in r if not x[0])))

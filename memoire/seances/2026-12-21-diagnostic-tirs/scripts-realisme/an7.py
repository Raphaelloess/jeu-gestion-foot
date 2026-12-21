import sys,json,collections,statistics,math
exec(open('/tmp/an6.py').read())
dirn=sys.stdin.readline().strip() if False else '/tmp/res/'+__import__('os').environ['SC']
team=__import__('os').environ.get('TEAM','A')
rows=[];allD=[]
for sd in range(1,11):
    L=charge(dirn,sd)
    allD+=[d for d in L if d['equipe']==team and d['cas']=='jeu']
sel=[d for d in allD if 12<=d['dist']<18]
print(dirn,team,'décisions jeu',len(allD),'dont 12-18 m',len(sel))
# par bande: part du tir
for lo,hi in [(0,6),(6,12),(12,18),(18,25),(25,35)]:
    S=[d for d in allD if lo<=d['dist']<hi]; t=[d for d in S if d['choix']=='tir']
    print(' bande',lo,hi,'decisions',len(S),'tir %.1f%%'%(100*len(t)/max(1,len(S))))
# marge
marg=[];ratios=[];cats=collections.Counter();winners=collections.Counter()
tot=0
for d in sel:
    o={}
    for x in d['options']:
        k=x['option']
        if k not in o or x['note_sans_bruit']>o[k]['note_sans_bruit']: o[k]=x
    if 'tir' not in o: continue
    c=o['tir']['p']
    alts={k:v for k,v in o.items() if k!='tir'}
    best=max(alts,key=lambda k:alts[k]['note_sans_bruit'])
    bx=alts[best]
    winners[(d['choix']=='tir',best)]+=1
    # Q max parmi alternatives et p
    qmax=max((v.get('q',0) for v in alts.values()),default=0)
    ratios.append(qmax/c if c>0 else 0)
    # pour battre le tir, une passe de p donné doit avoir Q > c/p
    marg.append(o['tir']['note_sans_bruit']-bx['note_sans_bruit'])
print(' Qmax des alternatives / c du tir : quartiles',[round(x,2) for x in statistics.quantiles(ratios,n=4)])
print(' marge note tir - meilleure alt : quartiles',[round(x,3) for x in statistics.quantiles(marg,n=4)])
print(' tir choisi ? , meilleure alt (sans bruit) :',sorted(winners.items(),key=lambda x:-x[1])[:8])
# p moyen des passes vs temporisation ; perte moyenne
pp=[];lossterm=[];gain=[]
for d in sel:
    for x in d['options']:
        if x['option'] in('passe_sol','passe_lobee','conduite_but','temporisation','dribble') and 'q' in x:
            gain.append(x['p']*x['q']); lossterm.append((1-x['p'])*x['q_adv'])
print(' gain moyen p*Q des options non-tir %.4f ; terme de perte moyen (1-p)*Qadv (w=1) %.4f ; rapport %.1f'%(statistics.mean(gain),statistics.mean(lossterm),statistics.mean(gain)/statistics.mean(lossterm)))
print(' c du tir médiane %.3f ; Qadv médiane %.4f'%(statistics.median(o['tir']['p'] for d in sel for o in [{x['option']:x for x in d['options']}] if 'tir' in o), statistics.median(x['q_adv'] for d in sel for x in d['options'] if 'q_adv' in x)))

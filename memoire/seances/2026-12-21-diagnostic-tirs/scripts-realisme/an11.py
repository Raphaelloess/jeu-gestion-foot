import sys,json,collections,statistics,math,os,bisect
exec(open('/tmp/an6.py').read())
dirn='/tmp/res/'+os.environ['SC']
res=collections.defaultdict(lambda:[0,0,[]])
for sd in range(1,11):
    L=charge(dirn,sd)
    ev=[json.loads(x) for x in open(f'{dirn}/match-{sd}.journal.jsonl') if '"genre":"possession"' in x]
    chg=sorted(e['pas'] for e in ev if e['equipe']=='B')  # A perd le ballon quand B obtient
    for d in L:
        if d['equipe']!='A' or d['cas']!='jeu' or d['dist']>30: continue
        ch=d['choix']
        if ch not in('conduite_but','conduite_droite','conduite_gauche','temporisation','dribble','passe_sol'): continue
        o=[x for x in d['options'] if x['option']==ch and (x.get('cible')==d['choix_cible'] if ch in('passe_sol','dribble') else True)]
        pest=o[0]['p'] if o else None
        i=bisect.bisect_right(chg,d['pas']); lost = i<len(chg) and chg[i]<=d['pas']+10
        r=res[ch]; r[0]+=1; r[1]+=lost
        if pest is not None: r[2].append(pest)
print(dirn,'décisions à <30 m du but, A : balle perdue dans la seconde qui suit, contre p estimé')
for k,(n,l,ps) in res.items():
    print('  %-16s n=%5d perte réelle %.1f%% ; perte estimée moyenne (1-p) %.1f%%'%(k,n,100*l/n,100*(1-statistics.mean(ps))))

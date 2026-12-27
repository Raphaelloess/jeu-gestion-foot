# Lot 41. Usage : python3 -I duree_des_prises_moteur_lot_41.py match-N.journal.jsonl ...  (même mesure dans le journal du moteur, chaîne coupée par une conduite puis chaîne qui la permet)
import json,sys,statistics as S
from collections import defaultdict
def run(chemins,permet):
    gaps=defaultdict(list)
    for ch in chemins:
        sens={}
        prev=None
        with open(ch,encoding='utf-8') as f:
            for l in f:
                if not l.startswith('{"type":"evenement"'): continue
                e=json.loads(l); g=e['genre']
                if g=='debut_de_periode': sens[e['pas']]=e['sens']; prev=None; continue
                if g in ('phase','possession','anticipation','controle'): continue
                if g=='passe' and e.get('remise')=='non' and e.get('point_vise'):
                    s=None
                    for p in sorted(sens):
                        if p<=e['pas']: s=sens[p][e['equipe']]
                    u=e['position'][0]*s+52.5 if s else None
                    if prev and prev[0]==e['equipe'] and u is not None:
                        gp=(e['pas']-prev[1])/10
                        if 0<gp<20:
                            t=0 if u<35 else (1 if u<70 else 2); gaps[t].append(gp)
                    prev=(e['equipe'],e['pas']) if e['issue']=='recue' else None
                elif g=='conduite' and permet: continue
                else: prev=None
    for t in range(3):
        x=sorted(gaps[t]); n=len(x)
        print(' tiers',t,'n',n,'mediane %.2f moyenne %.2f p25 %.2f p75 %.2f'%(S.median(x),S.mean(x),x[n//4],x[3*n//4]))
print('strict (conduite coupe la chaine)'); run(sys.argv[1:],False)
print('conduite permise'); run(sys.argv[1:],True)

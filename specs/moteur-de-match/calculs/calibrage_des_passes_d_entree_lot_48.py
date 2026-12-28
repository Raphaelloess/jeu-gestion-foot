#!/usr/bin/env python3
"""Lot 48 : la réussite que le porteur attend d'une passe qui entre dans la zone, comparée à la réussite obtenue (moteur seulement : les notes du porteur donnent « p »).

Usage : python3 -I specs/moteur-de-match/calculs/calibrage_des_passes_d_entree_lot_48.py match-1 match-2 ... (préfixes sans extension : <préfixe>.journal.jsonl et <préfixe>.decisions.jsonl)

Pour chaque décision du jeu dont la passe va de 25 m ou plus du but adverse à moins de 25 m : nature (centre, lobée, sol), bande de départ, nombre par équipe et par match, « p » moyen de l'option jouée, part reçue.
"""
import json,sys,math
from collections import Counter,defaultdict
tot=Counter(); ok=Counter(); psum=defaultdict(float)
rows=[]
for base in sys.argv[1:]:
    ev={}
    sens=[]
    for l in open(base+'.journal.jsonl'):
        if l.startswith('{"type":"evenement"'):
            e=json.loads(l)
            if e['genre']=='debut_de_periode': sens.append((e['pas'],e['sens']))
            if e['genre'] in('passe','centre') and e.get('remise','non')=='non' and e.get('point_vise'):
                ev[(e['pas'],e['equipe'],e['joueur'])]=e
    for l in open(base+'.decisions.jsonl'):
        o=json.loads(l)
        if o['genre']!='decision' or o['cas']!='jeu': continue
        e=ev.get((o['pas'],o['equipe'],o['numero']))
        if not e: continue
        s=sens[0][1]
        for p,d in sens:
            if p<=o['pas']: s=d
        sa=s[o['equipe']]
        x0,y0=e['position'][0]*sa,e['position'][1]*sa; x1,y1=e['point_vise'][0]*sa,e['point_vise'][1]*sa
        d0=math.hypot(52.5-x0,y0); d1=math.hypot(52.5-x1,y1)
        if d0>=25 and d1<25:
            # option choisie
            ch=[op for op in o['options'] if op['option']==o['choix'] and op.get('cible')==o['choix_cible']]
            if not ch: continue
            op=ch[0]
            kind='centre' if e['genre']=='centre' else e.get('trajectoire')
            band='25-35' if d0<35 else '35+'
            k=(kind,band)
            tot[k]+=1; ok[k]+=e['issue']=='recue'; psum[k]+=op['p']
            rows.append((kind,band,op['p'],op.get('composante'),op['issue'] if 'issue' in op else None, e['issue']))
for k in sorted(tot): print(k,tot[k]/(2*len(sys.argv[1:])),'par equipe et par match ; p moyen',round(psum[k]/tot[k],3),'; recues',round(ok[k]/tot[k],3))
import statistics
sol=[r for r in rows if r[0]=='sol']


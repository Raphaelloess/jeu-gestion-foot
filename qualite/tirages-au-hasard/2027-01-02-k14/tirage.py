# Tirage au hasard des 10 actions (2027-01-02). Lancer : python3 -I tirage.py <dossier des journaux> <dossier de sortie>
# Ne dépend d'aucun jugement : listes construites par règles, puis random avec graines fixes.
import json, random, sys, os
JD, OUT = sys.argv[1], sys.argv[2]
GRAINES_MATCH = [438, 254, 352, 301, 849]   # random.seed(20270102); random.sample(range(201,1000),5)
CATS = ['tir', 'but', 'corner', 'coup_franc', 'duel', 'perte_de_balle', 'passe_cle', 'arret']
def charge(g):
    ev = []
    for l in open(f'{JD}/match-{g}.journal.jsonl'):
        if l.startswith('{"type":"trame"'): continue
        d = json.loads(l)
        if d.get('type') == 'evenement': ev.append(d)
    return ev
def liste(g):
    ev = charge(g); out = []
    buts = [e for e in ev if e['genre'] == 'but']
    tirs = [e for e in ev if e['genre'] == 'tir']
    for e in ev:
        G = e['genre']; c = None; eq = e['equipe']; j = e['joueur']
        if G == 'tir':
            # un tir suivi d'un but de la même équipe dans les 80 pas est compté comme le « but », pas deux fois
            if any(b['equipe'] == eq and 0 <= b['pas'] - e['pas'] <= 80 for b in buts): continue
            c = 'tir'
        elif G == 'but': c = 'but'
        elif G == 'remise_en_jeu' and e['sorte'] == 'corner': c = 'corner'
        elif G == 'remise_en_jeu' and e['sorte'] in ('coup_franc', 'penalty'): c = 'coup_franc'
        elif G == 'duel': c = 'duel'
        elif G == 'possession' and e['issue'] in ('interception', 'tacle') and e['perdue_par']:
            c = 'perte_de_balle'; eq = 'B' if eq == 'A' else 'A'; j = e['perdue_par']
        elif G == 'arret': c = 'arret'
        elif G == 'passe' and e['issue'] == 'recue':
            # passe-clé : passe reçue suivie, dans les 40 pas après son arrivée, d'un tir de la même équipe
            if any(t['equipe'] == eq and 0 <= t['pas'] - e['pas_fin'] <= 40 for t in tirs): c = 'passe_cle'
        if c: out.append(dict(graine=g, pas=e['pas'], cat=c, equipe=eq, joueur=j, detail=e.get('issue') or e.get('sorte')))
    return out
rng = random.Random(20270103)
tout, choisies = {}, []
for g in GRAINES_MATCH:
    L = liste(g); tout[g] = L
    par = {c: [x for x in L if x['cat'] == c] for c in CATS}
    pris = []
    while len(pris) < 2:
        c = rng.choice([c for c in CATS if par[c]])          # 1. la catégorie au hasard
        x = rng.choice(par[c])                               # 2. l'événement au hasard dans la catégorie
        if all(abs(x['pas'] - p['pas']) > 300 for p in pris): pris.append(x)   # deux clips d'un même match ne se chevauchent pas
    choisies += pris
order = list(range(10)); rng.shuffle(order)   # ordre des numéros d'action : mélangé (les deux d'un même match ne se suivent pas forcément)
choisies = [choisies[i] for i in order]
for n, x in enumerate(choisies, 1): x['action'] = n
json.dump(choisies, open(f'{OUT}/tirage.json', 'w'), ensure_ascii=False, indent=1)
with open(f'{OUT}/liste-complete.txt', 'w') as f:
    for g in GRAINES_MATCH:
        f.write(f'== graine {g} : {len(tout[g])} événements\n')
        for i, x in enumerate(tout[g], 1):
            f.write(f"{g}-{i:04d}\tpas {x['pas']}\tmin {x['pas']/600:.1f}\t{x['cat']}\téquipe {x['equipe']}\tn°{x['joueur']}\t{x['detail']}\n")
for x in choisies: print(x)

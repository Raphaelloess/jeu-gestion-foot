#!/usr/bin/env python3
"""
Contrôle indépendant des mesures du lot (tâche 1.5b).

Ce programme relit UN journal de match (.jsonl) et recalcule, SANS utiliser le code du jeu, les 31 quantités
entières que `./simu lot` écrit dans matchs.csv. Il compare ensuite avec la ligne du même match dans ce fichier.
Si une seule valeur diffère, il le dit et s'arrête avec le code 1.

Usage (depuis la racine du dépôt) :
  ./jeu/simu match --graine 1 --scenario bloc-large        (écrit le journal)
  python3 specs/equilibrage/mesures_de_controle.py JOURNAL MATCHS.CSV SCENARIO

Les définitions sont celles de `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (formules, M7, M8) ;
les noms des quantités sont ceux de matchs.csv.
"""
import csv
import json
import math
import sys


def cm(v):
    """Mètres du journal (deux décimales) vers centimètres entiers, sans passer par un réel."""
    return round(v * 100)


def arrondi(x):
    """Le demi s'éloigne de zéro, comme le jeu (Maths.Arrondir)."""
    return int(math.floor(x + 0.5)) if x >= 0 else -int(math.floor(-x + 0.5))


def lire(chemin):
    entete, evenements, trames, fin = None, [], [], None
    with open(chemin, encoding="utf-8") as f:
        for ordre, ligne in enumerate(f):
            o = json.loads(ligne)
            t = o["type"]
            if t == "entete":
                entete = o
            elif t == "trame":
                trames.append(o)
            elif t == "evenement":
                o["_ordre"] = ordre
                evenements.append(o)
            elif t == "fin":
                fin = o
    return entete, evenements, trames, fin


def mesurer(chemin):
    entete, evs, trames, fin = lire(chemin)
    evs.sort(key=lambda e: (e["pas"], e["_ordre"]))
    terrain = cm(entete["terrain"]["longueur"])
    demi = terrain // 2
    periodes = [(e["pas"], e["sens"]["A"], e["sens"]["B"]) for e in evs if e["genre"] == "debut_de_periode"]

    def sens(equipe, pas):
        choisi = periodes[0]
        for p in periodes:
            if p[0] <= pas:
                choisi = p
        return choisi[1] if equipe == "A" else choisi[2]

    q = {}

    def plus(nom, n=1):
        q[nom] = q.get(nom, 0) + n

    def pt(v):
        return (cm(v[0]), cm(v[1]))

    passes = []
    for e in evs:
        if e["genre"] != "passe" or e["remise"] == "touche":
            continue
        passes.append(e)
    for e in passes:
        eq = e["equipe"]
        jugee = e["issue"] != "sans_suite"
        reussie = jugee and e["issue"] == "recue"
        d, a = pt(e["position"]), pt(e["arrivee"])
        non = e["remise"] == "non"
        plus("passes_tentees")
        plus("passes_jugees", jugee)
        plus("passes_reussies", reussie)
        if eq == "A":
            plus("passes_tentees_A")
            plus("passes_jugees_A", jugee)
            plus("passes_reussies_A", reussie)
            longue = (a[0] - d[0]) ** 2 + (a[1] - d[1]) ** 2 >= 3200 ** 2
            plus("passes_longues_jugees_A", jugee and longue)
        if eq == "B" and non:
            plus("passes_remise_non_tentees_B")
            plus("passes_remise_non_jugees_B", jugee)
            if sens("A", e["pas"]) * d[0] < 0:
                plus("passes_remise_non_tentees_B_camp_de_A")
            if jugee and sens("B", e["pas"]) * (a[0] - d[0]) <= 0:
                plus("passes_remise_non_sans_gain_B")
            if reussie:
                plus("passes_remise_non_reussies_B")
                if abs(a[1]) > 2040:
                    plus("passes_remise_non_reussies_couloirs_B")

    for e in evs:
        if e["genre"] == "tir":
            plus("tirs")
            plus("tirs_juges", e["issue"] != "sans_suite")
            plus("tirs_cadres", e["issue"] == "cadre")
            if e["equipe"] == "A":
                plus("tirs_A")
                p = pt(e["position"])
                but = sens("A", e["pas"]) * demi
                plus("tirs_distance_cm_A", arrondi(math.sqrt((p[0] - but) ** 2 + p[1] ** 2)))
        if e["genre"] == "centre" and e["equipe"] == "B":
            plus("centres_B")

    # Possession, séquences, récupérations : on rejoue la chronologie.
    en_jeu, poss, depuis = False, None, 0
    dernier = max([fin["pas"]] + [e["pas"] for e in evs] + [t["pas"] for t in trames])

    def arreter(pas):
        nonlocal depuis
        if en_jeu:
            plus("ballon_en_jeu_pas", pas - depuis)
            if poss == "A":
                plus("possession_pas_A", pas - depuis)
            depuis = pas

    for e in evs:
        g = e["genre"]
        if g == "remise_en_jeu":
            arreter(e["pas"])
            en_jeu, depuis = True, e["pas"]
            if e["equipe"] == "A":
                plus("sequences_A")
        elif g == "ballon_mort":
            arreter(e["pas"])
            en_jeu = False
        elif g == "possession":
            arreter(e["pas"])
            poss = e["equipe"]
            if e["equipe"] == "A" and e["issue"] in ("interception", "tacle", "ballon_libre", "gardien"):
                plus("sequences_A")
            if e["equipe"] == "A" and e["issue"] in ("interception", "tacle", "ballon_libre"):
                plus("recuperations_A")
                plus("recuperations_hauteur_cm_A", demi + sens("A", e["pas"]) * cm(e["position"][0]))
    arreter(dernier)

    # Trames : états « possession » et « phase » à chaque pas.
    gard = entete["equipes"]["A"]["gardien"]
    defense = set(entete["equipes"]["A"]["ligne_defensive"])
    milieu = set(entete["equipes"]["A"]["ligne_du_milieu"])
    etats = [e for e in evs if e["genre"] in ("possession", "phase")]
    i, possede, att = 0, None, False
    par_pas = {}
    for t in sorted(trames, key=lambda t: t["pas"]):
        while i < len(etats) and etats[i]["pas"] <= t["pas"]:
            e = etats[i]
            i += 1
            if e["genre"] == "possession":
                possede = e["equipe"]
            else:
                att = e["equipe"] == "A" and e["issue"] == "attaque_placee"
        champ = [j for j in t["joueurs"]["A"] if j["numero"] != gard]
        xs = [cm(j["position"][0]) for j in champ]
        ys = [cm(j["position"][1]) for j in champ]
        sd = sum(cm(j["position"][0]) for j in t["joueurs"]["A"] if j["numero"] in defense)
        sm = sum(cm(j["position"][0]) for j in t["joueurs"]["A"] if j["numero"] in milieu)
        par_pas[t["pas"]] = (sd, sm)
        sa = sens("A", t["pas"])
        if possede == "B":
            plus("trames_possession_B")
            plus("bloc_dernier_defenseur_cm_A", min(demi + sa * x for x in xs))
            plus("bloc_longueur_cm_A", max(demi + sa * x for x in xs) - min(demi + sa * x for x in xs))
            plus("bloc_largeur_cm_A", max(ys) - min(ys))
        if att:
            plus("trames_attaque_placee_A")
            plus("bloc_largeur_en_attaque_cm_A", max(ys) - min(ys))

    nd, nm = len(defense), len(milieu)
    for e in passes:
        if e["equipe"] == "B" and e["remise"] == "non" and e["issue"] == "recue" and e["pas_fin"] in par_pas:
            sd, sm = par_pas[e["pas_fin"]]
            s = sens("A", e["pas_fin"])
            ud, um = demi + s * sd / nd, demi + s * sm / nm
            u = demi + s * cm(e["arrivee"][0])
            if ud < um and ud < u < um:
                plus("passes_entre_les_lignes_B")
    return q


def main():
    if len(sys.argv) != 4:
        print(__doc__)
        return 2
    journal, fichier_csv, scenario = sys.argv[1:4]
    entete = lire(journal)[0]
    graine = str(entete["graine"])
    mes = mesurer(journal)
    with open(fichier_csv, encoding="utf-8") as f:
        lignes = list(csv.DictReader(f, delimiter=";"))
    cible = [l for l in lignes if l["graine"] == graine and l.get("scenario", scenario) == scenario]
    if len(cible) != 1:
        print(f"ERREUR : la graine {graine} du scénario {scenario} n'est pas (ou est plusieurs fois) dans {fichier_csv}.")
        return 2
    ligne = cible[0]
    ecarts = 0
    for nom in sorted(set(mes) | set(k for k in ligne if k not in ("scenario", "graine", "empreinte"))):
        a = mes.get(nom, 0)
        if nom not in ligne:
            continue
        b = int(ligne[nom])
        # Les quantités de l'ancien socle (positions, rebonds…) ne sont pas recalculées ici : on ne compare que les 31 nouvelles.
        if nom not in NOUVELLES:
            continue
        marque = "ok" if a == b else "ÉCART"
        if a != b:
            ecarts += 1
        print(f"{nom:45} programme de contrôle {a:>10}   matchs.csv {b:>10}   {marque}")
    print()
    print("RÉSULTAT : " + ("aucun écart" if ecarts == 0 else f"{ecarts} écart(s)"))
    return 0 if ecarts == 0 else 1


NOUVELLES = {
    "passes_tentees", "passes_jugees", "passes_reussies", "tirs", "tirs_juges", "tirs_cadres", "possession_pas_A",
    "ballon_en_jeu_pas", "passes_tentees_A", "passes_jugees_A", "passes_reussies_A", "passes_longues_jugees_A",
    "sequences_A", "recuperations_A", "recuperations_hauteur_cm_A", "tirs_A", "tirs_distance_cm_A", "centres_B",
    "passes_remise_non_tentees_B", "passes_remise_non_tentees_B_camp_de_A", "passes_remise_non_jugees_B",
    "passes_remise_non_sans_gain_B", "passes_remise_non_reussies_B", "passes_remise_non_reussies_couloirs_B",
    "passes_entre_les_lignes_B", "trames_possession_B", "bloc_dernier_defenseur_cm_A", "bloc_longueur_cm_A",
    "bloc_largeur_cm_A", "trames_attaque_placee_A", "bloc_largeur_en_attaque_cm_A",
}

if __name__ == "__main__":
    sys.exit(main())

#!/usr/bin/env python3
"""Lot 55 : la conduite du porteur (suite des options, changements de direction, avance réelle, pression subie) mesurée sur les journaux du moteur,
et le même porteur dans les données ouvertes Wyscout 2017-18 (durée et vitesse d'une conduite, délai avant le premier duel défensif subi).
Rien ici ne touche au moteur. Définitions (les mêmes partout, écrites avant les chiffres) :

 - un « pas » dure 0,1 s ; une « possession » est une suite de trames où le même joueur de champ (pas le gardien) tient le ballon (état « tenu ») sans interruption ;
   « longue » : plus de 3 s (au moins 31 trames de suite) ;
 - une « décision de conduite » est une décision du porteur (cas « jeu », fichier des notes du porteur) dont le choix est conduite_but, conduite_aile, conduite_gauche ou conduite_droite ;
   un « changement d'option » est un couple de décisions consécutives du même porteur dans la même possession (écart d'au plus 0,6 s), toutes deux des conduites, d'options différentes ;
 - « l'angle de changement » est l'angle, en degrés, entre les deux directions choisies (du porteur au point visé de chaque décision, repère du terrain) ;
 - « avance réelle » : la distance parcourue de la première à la dernière trame de la possession, projetée sur le sens d'attaque de l'équipe (positive vers le but adverse) ;
 - « pressé » : au moins un adversaire (gardien compris) à 3 m ou moins du porteur à la trame ; « adversaires à moins de 3 m » : leur nombre ;
   « en course vers lui » : un adversaire de champ à 10 m ou moins, dont la vitesse (position de la trame moins celle de la trame d'avant, divisée par 0,1 s) projetée sur la direction du porteur vaut 2 m/s ou plus ;
 - « délai de pression » : le temps entre l'obtention du ballon et la première trame pressée de la possession (0 si la première trame l'est déjà ; pas de délai si la possession n'est jamais pressée).

Modes :
  possessions JOURNAL:DECISIONS [JOURNAL:DECISIONS ...]  : le diagnostic des possessions longues (suite des options, changements, avance, pression), agrégé sur les matchs donnés ;
  vitesse_selon_le_temps JOURNAL:DECISIONS ...            : la vitesse du porteur en conduite, sans adversaire à 5 m, selon le temps depuis l'obtention du ballon ;
  vitesse_selon_la_pression JOURNAL:DECISIONS ...         : la vitesse du porteur selon le nombre d'adversaires à 3 m et le motif ;
  minutes JOURNAL:DECISIONS DEBUT FIN                     : par minute de jeu (de DEBUT à FIN exclue) : vitesse du porteur, changements d'option, la plus longue possession ;
  exemples JOURNAL:DECISIONS [N]                          : les N (8) plus longues possessions : suite des options, avance, pression ;
  le_porteur NOM JOURNAL:DECISIONS ...                    : les mesures de la section 3 du lot (vitesse du porteur, parts de pas, changements d'option par seconde, temporisation, adversaires à moins de 3 m) ;
  cout_du_changement JOURNAL:DECISIONS ...               : la vitesse après un changement d'option, selon l'angle, et l'écart de note qui le fait naître ;
  devant JOURNAL:DECISIONS ...                            : le porteur qui avance : les adversaires devant lui, leur motif et leur vitesse d'approche ;
  reel DOSSIER_WYSCOUT                                    : les mêmes grandeurs dans Wyscout (voir plus bas), et les duels par équipe et par match ;
  memes_definitions JOURNAL [JOURNAL ...]                 : dans le journal du moteur, les grandeurs de « reel » avec les mêmes définitions.
"""
import json
import math
import sys
from collections import Counter

DT = 0.1
CONDUITES = ("conduite_but", "conduite_aile", "conduite_gauche", "conduite_droite")
COURT = {"conduite_but": "B", "conduite_aile": "A", "conduite_gauche": "G", "conduite_droite": "D", "temporisation": "T"}


def court(choix):
    if choix is None:
        return "?"
    if choix in COURT:
        return COURT[choix]
    if choix.startswith("passe"):
        return "p"
    return {"tir": "t", "dribble": "x", "centre": "c", "degagement": "d"}.get(choix, "?")


# ------------------------------------------------------------------ lecture
def charger(chemin):
    """Les trames du journal : liste de (pas, etat, porteur ou None, {joueur: (x, y, motif)}), et le sens d'attaque de chaque équipe par période."""
    trames = []
    sens = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d["type"] == "trame":
                joueurs = {}
                for eq in ("A", "B"):
                    for j in d["joueurs"][eq]:
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"))
                pr = d["ballon"].get("porteur")
                trames.append((d["pas"], d["ballon"]["etat"], (pr["equipe"], pr["numero"]) if pr else None, joueurs))
            elif d["type"] == "evenement" and d["genre"] == "debut_de_periode":
                sens[d["pas"]] = d["sens"]
    return trames, sens


def charger_decisions(chemin):
    """Les décisions de jeu du porteur, par joueur, dans l'ordre du match."""
    par_joueur = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision" or d["cas"] != "jeu":
                continue
            par_joueur.setdefault((d["equipe"], d["numero"]), []).append(d)
    return par_joueur


def sens_a(sens, pas, equipe):
    """Le sens d'attaque (+1 vers les x croissants) de l'équipe au pas donné : celui de la dernière période commencée."""
    dernier = max(p for p in sens if p <= pas)
    return sens[dernier][equipe]


def possessions(trames):
    """Les possessions de joueur de champ : liste de (porteur, rang de la première trame, rang de la dernière trame) ; les rangs sont ceux de la liste « trames »."""
    sortie = []
    courant = None
    for rang, (pas, etat, porteur, _) in enumerate(trames):
        if etat == "tenu" and porteur is not None and porteur[1] != 1:
            if courant is not None and courant[0] == porteur and trames[courant[2]][0] == pas - 1:
                courant[2] = rang
            else:
                if courant is not None:
                    sortie.append(tuple(courant))
                courant = [porteur, rang, rang]
        else:
            if courant is not None:
                sortie.append(tuple(courant))
            courant = None
    if courant is not None:
        sortie.append(tuple(courant))
    return sortie


def adversaires(joueurs, equipe):
    return [(k, v) for k, v in joueurs.items() if k[0] != equipe]


def pression_a_la_trame(trames, rang, porteur):
    """(distance de l'adversaire le plus proche, nombre à 3 m ou moins, nombre en course vers le porteur) à la trame de rang « rang »."""
    _, _, _, joueurs = trames[rang]
    precedente = trames[rang - 1][3] if rang > 0 else None
    px, py, _ = joueurs[porteur]
    plus_proche, moins3, courent = 1e9, 0, 0
    for (eq, num), (x, y, _) in adversaires(joueurs, porteur[0]):
        d = math.hypot(x - px, y - py)
        plus_proche = min(plus_proche, d)
        if d <= 3.0:
            moins3 += 1
        if d <= 10.0 and num != 1 and precedente is not None and d > 0.0:
            ax, ay, _ = precedente[(eq, num)]
            vx, vy = (x - ax) / DT, (y - ay) / DT
            if (vx * (px - x) + vy * (py - y)) / d >= 2.0:
                courent += 1
    return plus_proche, moins3, courent


def decisions_de_la_possession(par_joueur, porteur, pas_debut, pas_fin):
    """Les décisions du porteur dont le geste est joué pendant la possession (pas de la décision : celui où le geste est joué)."""
    return [d for d in par_joueur.get(porteur, []) if pas_debut <= d["pas"] <= pas_fin]


def direction(d):
    """La direction (dx, dy) de la conduite choisie à la décision d, du porteur au point visé."""
    for o in d["options"]:
        if o["option"] == d["choix"]:
            return o["point"][0] - d["position"][0], o["point"][1] - d["position"][1]
    return None


def angle(a, b):
    na, nb = math.hypot(*a), math.hypot(*b)
    if na == 0 or nb == 0:
        return None
    c = max(-1.0, min(1.0, (a[0] * b[0] + a[1] * b[1]) / (na * nb)))
    return math.degrees(math.acos(c))


def mediane(l):
    l = sorted(l)
    if not l:
        return float("nan")
    n = len(l)
    return l[n // 2] if n % 2 else (l[n // 2 - 1] + l[n // 2]) / 2


def centile(l, q):
    l = sorted(l)
    if not l:
        return float("nan")
    return l[min(len(l) - 1, int(q * len(l)))]


def moyenne(l):
    return sum(l) / len(l) if l else float("nan")


# ------------------------------------------------------------------ une possession
def analyser(trames, sens, par_joueur, poss):
    porteur, r0, r1 = poss
    pas0, pas1 = trames[r0][0], trames[r1][0]
    equipe = porteur[0]
    decs = decisions_de_la_possession(par_joueur, porteur, pas0, pas1)
    x0, y0, _ = trames[r0][3][porteur]
    x1, y1, _ = trames[r1][3][porteur]
    sg = sens_a(sens, pas0, equipe)
    chemin = 0.0
    for r in range(r0 + 1, r1 + 1):
        a, b = trames[r - 1][3][porteur], trames[r][3][porteur]
        chemin += math.hypot(b[0] - a[0], b[1] - a[1])
    pressees, n3, courent, premier_presse = 0, [], [], None
    for r in range(r0, r1 + 1):
        d1, m3, c = pression_a_la_trame(trames, r, porteur)
        if d1 <= 3.0:
            pressees += 1
            if premier_presse is None:
                premier_presse = (r - r0) * DT
        n3.append(m3)
        courent.append(c)
    n = r1 - r0 + 1
    return {
        "porteur": porteur, "pas0": pas0, "pas1": pas1, "duree": (n - 1) * DT, "decisions": decs,
        "avance": sg * (x1 - x0), "chemin": chemin, "deplacement": math.hypot(x1 - x0, y1 - y0),
        "part_pressee": pressees / n, "n3": n3, "courent": courent, "delai": premier_presse,
        "pressee_jamais": pressees == 0,
    }


def changements(decs):
    """Les couples de décisions consécutives (même possession, 0,5 s d'écart au plus 0,6 s) : (conduite→conduite, options différentes, angle)."""
    couples = []
    for a, b in zip(decs, decs[1:]):
        if b["pas"] - a["pas"] > 6:
            continue
        couples.append((a, b))
    return couples


def diagnostic(paires):
    longues = []
    toutes = 0
    for chemin_j, chemin_d in paires:
        trames, sens = charger(chemin_j)
        par_joueur = charger_decisions(chemin_d)
        for poss in possessions(trames):
            toutes += 1
            if poss[2] - poss[1] + 1 > 31:
                longues.append(analyser(trames, sens, par_joueur, poss))
    n = len(paires)
    print(f"{n} match(s) ; {toutes} possessions de joueur de champ ; {len(longues)} longues (plus de 3 s), soit {len(longues) / n:.1f} par match")
    if not longues:
        return
    durees = [p["duree"] for p in longues]
    print(f"  durée d'une possession longue : moyenne {moyenne(durees):.1f} s, médiane {mediane(durees):.1f} s, p90 {centile(durees, 0.9):.1f} s ; temps total {sum(durees) / n:.0f} s par match")
    # suite des options
    nb_dec = sum(len(p["decisions"]) for p in longues)
    comptes = Counter(court(d["choix"]) for p in longues for d in p["decisions"])
    print(f"  décisions du porteur dans ces possessions : {nb_dec} ({nb_dec / n:.0f} par match) ; " + ", ".join(f"{k} {100 * v / nb_dec:.1f} %" for k, v in comptes.most_common()))
    # changements de direction
    couples = [c for p in longues for c in changements(p["decisions"])]
    cc = [(a, b) for a, b in couples if a["choix"] in CONDUITES and b["choix"] in CONDUITES]
    diff = [(a, b) for a, b in cc if a["choix"] != b["choix"]]
    print(f"  couples de décisions consécutives : {len(couples)} ; conduite puis conduite : {len(cc)} ({100 * len(cc) / len(couples):.1f} %) ; "
          f"d'option différente : {len(diff)} ({100 * len(diff) / len(cc):.1f} % des couples conduite-conduite ; {100 * len(diff) / len(couples):.1f} % de tous les couples)")
    angles = []
    for a, b in diff:
        da, db = direction(a), direction(b)
        if da and db:
            g = angle(da, db)
            if g is not None:
                angles.append(g)
    if angles:
        print(f"  angle du changement : médiane {mediane(angles):.0f}°, p90 {centile(angles, 0.9):.0f}° ; de 90° ou plus : {100 * sum(1 for g in angles if g >= 90) / len(angles):.1f} %")
    # par durée de conduite continue : suites de décisions de conduite sans changement d'option
    suites, courante, derniere = [], 0, None
    for p in longues:
        courante, derniere = 0, None
        for d in p["decisions"]:
            if d["choix"] in CONDUITES and (derniere is None or d["choix"] == derniere):
                courante += 1
            else:
                if courante:
                    suites.append(courante)
                courante = 1 if d["choix"] in CONDUITES else 0
            derniere = d["choix"] if d["choix"] in CONDUITES else None
        if courante:
            suites.append(courante)
    if suites:
        print(f"  suites de conduites de même option (en décisions de 0,5 s) : {len(suites)} ; durée médiane {0.5 * mediane(suites):.1f} s, moyenne {0.5 * moyenne(suites):.2f} s, p90 {0.5 * centile(suites, 0.9):.1f} s ; "
              f"une seule décision : {100 * sum(1 for s in suites if s == 1) / len(suites):.1f} %")
    # avance et distance
    av = [p["avance"] for p in longues]
    ch = [p["chemin"] for p in longues]
    vit = [p["chemin"] / p["duree"] for p in longues]
    print(f"  avance vers le but adverse : médiane {mediane(av):.1f} m, moyenne {moyenne(av):.1f} m ; chemin parcouru médian {mediane(ch):.1f} m ; vitesse moyenne (chemin/durée) {moyenne(vit):.2f} m/s ; "
          f"avance négative ou nulle : {100 * sum(1 for a in av if a <= 0) / len(av):.1f} % ; moins de 5 m : {100 * sum(1 for a in av if a < 5) / len(av):.1f} %")
    # pression
    pas_total = sum(len(p["n3"]) for p in longues)
    pas_presses = sum(sum(1 for m in p["n3"] if m > 0) for p in longues)
    par_nombre = Counter(min(m, 3) for p in longues for m in p["n3"])
    print(f"  temps pressé (au moins un adversaire à 3 m ou moins) : {100 * pas_presses / pas_total:.1f} % des trames ; non pressé : {100 - 100 * pas_presses / pas_total:.1f} % ; "
          f"nombre d'adversaires à 3 m : 0 {100 * par_nombre[0] / pas_total:.1f} %, 1 {100 * par_nombre[1] / pas_total:.1f} %, 2 {100 * par_nombre[2] / pas_total:.1f} %, 3 ou plus {100 * par_nombre[3] / pas_total:.1f} %")
    moyens = [sum(p["n3"]) / len(p["n3"]) for p in longues]
    print(f"  nombre moyen d'adversaires à 3 m ou moins : {moyenne([m for p in longues for m in p['n3']]):.2f} ; en course vers le porteur (10 m, 2 m/s) : {moyenne([m for p in longues for m in p['courent']]):.2f} en moyenne ; "
          f"au moins un en course : {100 * sum(1 for p in longues for m in p['courent'] if m > 0) / pas_total:.1f} % des trames")
    delais = [p["delai"] for p in longues if p["delai"] is not None]
    print(f"  possessions longues jamais pressées : {100 * sum(1 for p in longues if p['pressee_jamais']) / len(longues):.1f} % ; délai de pression (obtention → premier adversaire à 3 m) : médiane {mediane(delais):.1f} s, p90 {centile(delais, 0.9):.1f} s ; "
          f"pressées dès la première trame : {100 * sum(1 for d in delais if d == 0) / len(longues):.1f} %")
    # possessions longues sans pression pendant plus de 3 s de suite
    non_pressee_longue = 0
    for p in longues:
        suite = 0
        meilleure = 0
        for m in p["n3"]:
            suite = suite + 1 if m == 0 else 0
            meilleure = max(meilleure, suite)
        if meilleure * DT > 3.0:
            non_pressee_longue += 1
    print(f"  possessions longues avec plus de 3 s de suite sans adversaire à 3 m : {100 * non_pressee_longue / len(longues):.1f} % ({non_pressee_longue})")


def exemples(chemin_j, chemin_d, combien=8):
    trames, sens = charger(chemin_j)
    par_joueur = charger_decisions(chemin_d)
    longues = [analyser(trames, sens, par_joueur, poss) for poss in possessions(trames) if poss[2] - poss[1] + 1 > 31]
    longues.sort(key=lambda p: -p["duree"])
    for p in longues[:combien]:
        suite = "".join(court(d["choix"]) for d in p["decisions"])
        print(f"  {p['porteur'][0]}{p['porteur'][1]} pas {p['pas0']}-{p['pas1']} ({p['duree']:.1f} s) : options {suite} ; avance {p['avance']:.1f} m, chemin {p['chemin']:.1f} m ({p['chemin'] / p['duree']:.2f} m/s) ; "
              f"pressée {100 * p['part_pressee']:.0f} % du temps, 3 m ou moins : {moyenne(p['n3']):.2f} adversaire(s) en moyenne, délai {('%.1f s' % p['delai']) if p['delai'] is not None else 'jamais'}")


# ------------------------------------------------------------------ la section 3 : les mesures de comparaison
def le_porteur(nom, paires):
    vitesses, moins1, moins3, tempo, n3moy, courent = [], [], [], [], [], []
    couples_cc, couples_diff, secondes_conduite = 0, 0, 0.0
    temporisations, decisions_jeu = 0, 0
    for chemin_j, chemin_d in paires:
        trames, sens = charger(chemin_j)
        par_joueur = charger_decisions(chemin_d)
        pas, motifs_t, moy3 = [], [], []
        for porteur, r0, r1 in possessions(trames):
            for r in range(r0 + 1, r1 + 1):
                a, b = trames[r - 1][3][porteur], trames[r][3][porteur]
                pas.append(math.hypot(b[0] - a[0], b[1] - a[1]) / DT)
                motifs_t.append(b[2])
                moy3.append(pression_a_la_trame(trames, r, porteur)[1])
            decs = decisions_de_la_possession(par_joueur, porteur, trames[r0][0], trames[r1][0])
            for a, b in changements(decs):
                if a["choix"] in CONDUITES and b["choix"] in CONDUITES:
                    couples_cc += 1
                    secondes_conduite += (b["pas"] - a["pas"]) * DT
                    if a["choix"] != b["choix"]:
                        couples_diff += 1
            decisions_jeu += len(decs)
            temporisations += sum(1 for d in decs if d["choix"] == "temporisation")
        vitesses.append(moyenne(pas))
        moins1.append(sum(1 for v in pas if v < 1) / len(pas))
        moins3.append(sum(1 for v in pas if v < 3) / len(pas))
        tempo.append(sum(1 for m in motifs_t if m == "temporisation") / len(motifs_t))
        n3moy.append(moyenne(moy3))
    n = len(paires)
    print(f"{nom} ({n} matchs) : vitesse moyenne du porteur {moyenne(vitesses):.2f} m/s ; pas à moins de 1 m/s {100 * moyenne(moins1):.1f} % ; à moins de 3 m/s {100 * moyenne(moins3):.1f} % ; "
          f"pas de temporisation {100 * moyenne(tempo):.1f} % ; décisions de temporisation {100 * temporisations / decisions_jeu:.1f} % des décisions de jeu ; "
          f"changements d'option de conduite {couples_diff} sur {couples_cc} couples ({100 * couples_diff / max(1, couples_cc):.1f} %), {couples_diff / max(1.0, secondes_conduite):.3f} par seconde de conduite ; "
          f"adversaires à 3 m ou moins du porteur {moyenne(n3moy):.3f} en moyenne")


# ------------------------------------------------------------------ le réel : Wyscout ouvert 2017-18
PAYS = ["England", "France", "Germany", "Italy", "Spain"]
M = 1.05, 0.68  # x et y de Wyscout vont de 0 à 100 : 105 m et 68 m


def reel(dossier):
    # (a) les événements « Acceleration » (« Others on the ball ») : la conduite que le fournisseur marque ; durée = jusqu'à l'événement suivant de l'équipe ou du jeu
    # (b) le receveur : pour chaque passe réussie à un partenaire dont l'événement suivant est de lui (même période) : durée et déplacement jusqu'à cet événement
    # (c) les duels au sol par équipe et par match
    acc_vit, acc_dist, acc_dur = [], [], []
    rec_dur, rec_depl, rec_vit, rec_suite = [], [], [], Counter()
    duels = Counter()
    matchs = set()
    for pays in PAYS:
        with open(f"{dossier}/events_{pays}.json", encoding="utf-8") as f:
            ev = json.load(f)
        par_match = {}
        for e in ev:
            par_match.setdefault(e["matchId"], []).append(e)
        for mid, lst in par_match.items():
            matchs.add(mid)
            for e in lst:
                if e["eventName"] == "Duel":
                    duels[e["subEventName"]] += 1
            for periode in ("1H", "2H"):
                evs = sorted((e for e in lst if e["matchPeriod"] == periode), key=lambda e: e["eventSec"])
                for i, e in enumerate(evs[:-1]):
                    suivant = evs[i + 1]
                    if e["subEventName"] == "Acceleration" and len(e["positions"]) == 2:
                        p0, p1 = e["positions"]
                        dist = math.hypot((p1["x"] - p0["x"]) * M[0], (p1["y"] - p0["y"]) * M[1])
                        dur = suivant["eventSec"] - e["eventSec"]
                        if dur > 0.2 and suivant["teamId"] == e["teamId"] and suivant["playerId"] == e["playerId"]:
                            acc_dist.append(dist)
                            acc_dur.append(dur)
                            acc_vit.append(dist / dur)
                    # (b) passe de balle jouée à un partenaire : l'événement suivant est d'un joueur de la même équipe, autre que le passeur
                    if e["eventName"] == "Pass" and len(e["positions"]) == 2 and suivant["teamId"] == e["teamId"] and suivant["playerId"] != e["playerId"] \
                            and suivant["eventName"] != "Interruption" and {"id": 1801} in e["tags"]:
                        p1 = e["positions"][1]
                        s0 = suivant["positions"][0]
                        longueur_passe = math.hypot((p1["x"] - e["positions"][0]["x"]) * M[0], (p1["y"] - e["positions"][0]["y"]) * M[1])
                        if longueur_passe <= 20.0:
                            dur = suivant["eventSec"] - e["eventSec"]
                            depl = math.hypot((s0["x"] - p1["x"]) * M[0], (s0["y"] - p1["y"]) * M[1])
                            rec_dur.append(dur)
                            rec_depl.append(depl)
                            rec_suite[suivant["eventName"] + "/" + suivant["subEventName"]] += 1
    n = len(matchs)
    print(f"Wyscout ouvert 2017-18 : {n} matchs, 5 championnats")
    print(f"  duels au sol par équipe et par match : attaque {duels['Ground attacking duel'] / (2 * n):.1f}, défense {duels['Ground defending duel'] / (2 * n):.1f}, ballon libre {duels['Ground loose ball duel'] / (2 * n):.1f}, aériens {duels['Air duel'] / (2 * n):.1f}")
    print(f"  événements « Acceleration » (conduite marquée par le fournisseur) : {sum(1 for _ in acc_dist)} retenus (suivis d'un événement du même joueur), {len(acc_dist) / n / 2:.2f} par équipe et par match")
    if acc_dist:
        print(f"    distance : médiane {mediane(acc_dist):.1f} m, p10 {centile(acc_dist, 0.1):.1f}, p90 {centile(acc_dist, 0.9):.1f} ; durée jusqu'à l'événement suivant : médiane {mediane(acc_dur):.1f} s, p90 {centile(acc_dur, 0.9):.1f} s ; "
              f"vitesse « distance / durée » : médiane {mediane(acc_vit):.2f} m/s (NON PHYSIQUE au-delà de 8,5 m/s : l'heure de l'événement n'est pas le départ de la conduite, la vitesse n'est pas mesurable ici)")
    print(f"  receveur après une passe réussie de 20 m ou moins (suivie d'un événement d'un autre joueur du même camp) : {len(rec_dur)} cas")
    if rec_dur:
        print(f"    durée de la passe (départ) à l'événement suivant : médiane {mediane(rec_dur):.1f} s, moyenne {moyenne(rec_dur):.2f} s, p90 {centile(rec_dur, 0.9):.1f} s ; "
              f"(le déplacement est nul par construction : Wyscout écrit le départ de l'événement suivant à l'arrivée de la passe, la conduite du receveur n'y est pas)")
        for k, v in rec_suite.most_common(6):
            print(f"      événement suivant {k} : {100 * v / len(rec_dur):.1f} %")


def memes_definitions(chemins):
    """Dans le journal du moteur : les grandeurs de « reel », mêmes définitions.
    (a) les passes reçues (20 m ou moins) dont l'événement suivant du journal (passe, tir, centre, duel, dégagement, tête : pas les « conduite », que Wyscout n'a pas) est du receveur : durée du départ de la passe
        à cet événement ; (b) les possessions de joueur de champ dont le chemin parcouru est de 14 m ou plus (le p10 des « Acceleration » de Wyscout) : combien par équipe et par match, distance médiane ;
        (c) les duels du journal par équipe et par match."""
    rec_dur = []
    longues, toutes_poss, duels = [], 0, 0
    for chemin in chemins:
        evs = []
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d["type"] == "evenement":
                    evs.append(d)
        evs.sort(key=lambda e: e["pas"])
        duels += sum(1 for e in evs if e["genre"] == "duel")
        gestes = [e for e in evs if e["genre"] in ("passe", "tir", "centre", "duel", "degagement", "tete") and e.get("joueur") is not None]
        for i, e in enumerate(gestes[:-1]):
            if e["genre"] != "passe" or e.get("issue") != "recue" or not e.get("touche_par") or not e.get("arrivee"):
                continue
            longueur = math.hypot(e["arrivee"][0] - e["position"][0], e["arrivee"][1] - e["position"][1])
            suivant = gestes[i + 1]
            if longueur <= 20.0 and suivant["equipe"] == e["touche_par"]["equipe"] and suivant["joueur"] == e["touche_par"]["numero"] and suivant["joueur"] != e["joueur"]:
                rec_dur.append((suivant["pas"] - e["pas"]) * DT)
        trames, sens = charger(chemin)
        for porteur, r0, r1 in possessions(trames):
            toutes_poss += 1
            chemin_m = sum(math.hypot(trames[r][3][porteur][0] - trames[r - 1][3][porteur][0], trames[r][3][porteur][1] - trames[r - 1][3][porteur][1]) for r in range(r0 + 1, r1 + 1))
            if chemin_m >= 14.0:
                longues.append(chemin_m)
    n = len(chemins)
    print(f"Moteur ({n} matchs, mêmes définitions que « reel ») : duels du journal {duels / (2 * n):.1f} par équipe et par match")
    print(f"  possessions de joueur de champ dont le chemin parcouru est de 14 m ou plus : {len(longues) / n / 2:.1f} par équipe et par match (sur {toutes_poss / n / 2:.0f} possessions) ; distance médiane {mediane(longues):.1f} m, p90 {centile(longues, 0.9):.1f} m")
    print(f"  receveur ({len(rec_dur)} cas) : durée du départ de la passe à son geste suivant médiane {mediane(rec_dur):.1f} s, moyenne {moyenne(rec_dur):.2f} s, p90 {centile(rec_dur, 0.9):.1f} s")


def devant(paires):
    """Le porteur qui avance (vitesse de 3 m/s ou plus sur les 5 trames d'avant, possession longue) : qui est devant lui, et que fait-il ?
    « devant » : adversaire de champ dans le cône de 45° de part et d'autre du cap du porteur (la position de la trame moins celle de 5 trames avant), à 12 m ou moins.
    Mesures : part des trames avec au moins un adversaire devant ; motif du plus proche d'entre eux ; sa vitesse d'approche (projection de sa vitesse sur la direction du porteur, positive vers le porteur) ;
    l'écart des adversaires de derrière (cône opposé) à 3 m ou moins."""
    trames_avance, avec_devant, motifs, approches, derriere3, devant_seul = 0, 0, Counter(), [], 0, 0
    nb_devant = Counter()
    for chemin_j, chemin_d in paires:
        trames, sens = charger(chemin_j)
        for porteur, r0, r1 in possessions(trames):
            if r1 - r0 + 1 <= 31:
                continue
            for r in range(r0 + 5, r1 + 1):
                a, b = trames[r - 5][3][porteur], trames[r][3][porteur]
                vx, vy = (b[0] - a[0]) / (5 * DT), (b[1] - a[1]) / (5 * DT)
                v = math.hypot(vx, vy)
                if v < 3.0:
                    continue
                trames_avance += 1
                prec = trames[r - 1][3]
                plus_proche, devant_n, derriere_proche = None, 0, False
                for (eq, num), (x, y, motif) in adversaires(trames[r][3], porteur[0]):
                    if num == 1:
                        continue
                    dx, dy = x - b[0], y - b[1]
                    d = math.hypot(dx, dy)
                    if d == 0.0 or d > 12.0:
                        continue
                    cosinus = (dx * vx + dy * vy) / (d * v)
                    if cosinus >= math.cos(math.radians(45)):
                        devant_n += 1
                        if plus_proche is None or d < plus_proche[0]:
                            ax, ay, _ = prec[(eq, num)]
                            ux, uy = (x - ax) / DT, (y - ay) / DT
                            approche = (ux * (-dx) + uy * (-dy)) / d
                            plus_proche = (d, motif, approche)
                    elif cosinus <= -math.cos(math.radians(45)) and d <= 3.0:
                        derriere_proche = True
                nb_devant[min(devant_n, 3)] += 1
                if plus_proche is not None:
                    avec_devant += 1
                    motifs[plus_proche[1]] += 1
                    approches.append(plus_proche[2])
                if derriere_proche:
                    derriere3 += 1
    n = len(paires)
    print(f"{n} match(s) : {trames_avance} trames de porteur qui avance à 3 m/s ou plus en possession longue ({trames_avance / n:.0f} par match)")
    print(f"  adversaires de champ dans le cône de 45° devant lui, à 12 m ou moins : 0 {100 * nb_devant[0] / trames_avance:.1f} %, 1 {100 * nb_devant[1] / trames_avance:.1f} %, 2 {100 * nb_devant[2] / trames_avance:.1f} %, 3 ou plus {100 * nb_devant[3] / trames_avance:.1f} % des trames ; "
          f"un adversaire de champ à 3 m ou moins dans son dos : {100 * derriere3 / trames_avance:.1f} %")
    if approches:
        print(f"  le plus proche des adversaires de devant : vitesse d'approche médiane {mediane(approches):.2f} m/s, p10 {centile(approches, 0.1):.2f}, p90 {centile(approches, 0.9):.2f} ; "
              f"il s'éloigne ou reste (approche sous 0,5 m/s) : {100 * sum(1 for a in approches if a < 0.5) / len(approches):.1f} % ; motifs : " + ", ".join(f"{m} {100 * c / avec_devant:.1f} %" for m, c in motifs.most_common(7)))


def le_cout_du_changement(paires):
    """Le changement d'option coûte-t-il de la vitesse, et vient-il d'une raison nette ?
    Pour chaque couple de décisions de conduite consécutives (a puis b, 0,5 s) d'un porteur qui court à 3 m/s ou plus à b (vitesse des 5 trames avant le pas de b) : la vitesse moyenne de la demi-seconde qui suit b
    (les 5 trames après le pas de b), selon que b garde l'option de a ou la change, et selon l'angle ; et, au pas de b, l'écart entre la note de b et celle de l'option de a (avec le bruit de R48 : « note » ;
    sans le bruit : « note_sans_bruit »), en part de la note de b."""
    gardent, changent = [], []
    par_angle = {}
    ecarts, ecarts_sans_bruit, absents = [], [], 0
    for chemin_j, chemin_d in paires:
        trames, sens = charger(chemin_j)
        par_pas = {t[0]: t for t in trames}
        par_joueur = charger_decisions(chemin_d)
        for porteur, r0, r1 in possessions(trames):
            decs = decisions_de_la_possession(par_joueur, porteur, trames[r0][0], trames[r1][0])
            for a, b in changements(decs):
                if not (a["choix"] in CONDUITES and b["choix"] in CONDUITES):
                    continue
                pb = b["pas"]
                if pb not in par_pas or pb + 5 not in par_pas or pb - 5 not in par_pas:
                    continue
                avant = par_pas[pb - 5][3].get(porteur)
                milieu = par_pas[pb][3].get(porteur)
                apres = par_pas[pb + 5][3].get(porteur)
                if avant is None or milieu is None or apres is None or par_pas[pb + 5][2] != porteur:
                    continue
                v_avant = math.hypot(milieu[0] - avant[0], milieu[1] - avant[1]) / (5 * DT)
                if v_avant < 3.0:
                    continue
                v_apres = math.hypot(apres[0] - milieu[0], apres[1] - milieu[1]) / (5 * DT)
                if a["choix"] == b["choix"]:
                    gardent.append(v_apres)
                    continue
                changent.append(v_apres)
                da, db = direction(a), direction(b)
                g = angle(da, db) if da and db else None
                if g is not None:
                    tranche = "moins de 60°" if g < 60 else ("60 à 90°" if g < 90 else "90° ou plus")
                    par_angle.setdefault(tranche, []).append(v_apres)
                nb = next((o for o in b["options"] if o["option"] == b["choix"]), None)
                na = next((o for o in b["options"] if o["option"] == a["choix"]), None)
                if nb is None or na is None:
                    absents += 1
                    continue
                if abs(nb["note"]) > 1e-9:
                    ecarts.append((nb["note"] - na["note"]) / abs(nb["note"]))
                if abs(nb["note_sans_bruit"]) > 1e-9:
                    ecarts_sans_bruit.append((nb["note_sans_bruit"] - na["note_sans_bruit"]) / abs(nb["note_sans_bruit"]))
    print(f"{len(paires)} match(s) : couples de conduites consécutives d'un porteur qui court à 3 m/s ou plus : option gardée {len(gardent)}, changée {len(changent)} ({100 * len(changent) / max(1, len(gardent) + len(changent)):.1f} %)")
    print(f"  vitesse moyenne de la demi-seconde qui suit : option gardée {moyenne(gardent):.2f} m/s ; option changée {moyenne(changent):.2f} m/s")
    for k in ("moins de 60°", "60 à 90°", "90° ou plus"):
        if k in par_angle:
            print(f"    changement de {k} : {len(par_angle[k])} cas, {moyenne(par_angle[k]):.2f} m/s")
    if ecarts:
        print(f"  note de la nouvelle option moins note de l'ancienne, en part de la nouvelle (avec bruit) : médiane {100 * mediane(ecarts):.1f} %, p25 {100 * centile(ecarts, 0.25):.1f} %, p75 {100 * centile(ecarts, 0.75):.1f} %, p90 {100 * centile(ecarts, 0.9):.1f} % ; "
              f"sous 10 % : {100 * sum(1 for e in ecarts if e < 0.10) / len(ecarts):.1f} %, sous 20 % : {100 * sum(1 for e in ecarts if e < 0.20) / len(ecarts):.1f} %, sous 30 % : {100 * sum(1 for e in ecarts if e < 0.30) / len(ecarts):.1f} % ({len(ecarts)} cas)")
        print(f"  même écart sans le bruit de R48 : médiane {100 * mediane(ecarts_sans_bruit):.1f} %, p25 {100 * centile(ecarts_sans_bruit, 0.25):.1f} %, p75 {100 * centile(ecarts_sans_bruit, 0.75):.1f} %, p90 {100 * centile(ecarts_sans_bruit, 0.9):.1f} % ; "
              f"négatif (l'ancienne option valait plus sans le bruit) : {100 * sum(1 for e in ecarts_sans_bruit if e < 0) / len(ecarts_sans_bruit):.1f} %")


def minutes(chemin_j, chemin_d, debut, fin):
    """Les minutes à regarder : pour chaque minute de jeu de « debut » à « fin » (minutes entières, le pas 600 par minute), la vitesse moyenne du porteur de champ, la part de ses pas sous 3 m/s, les changements
    d'option de conduite sur les couples de décisions, les possessions longues (plus de 3 s) et la plus longue : joueur, pas, durée, options, avance, chemin, pression."""
    trames, sens = charger(chemin_j)
    par_joueur = charger_decisions(chemin_d)
    poss = possessions(trames)
    for minute in range(debut, fin):
        p0, p1 = minute * 600, (minute + 1) * 600
        vit, longues, couples, changes = [], [], 0, 0
        for porteur, r0, r1 in poss:
            pas0, pas1 = trames[r0][0], trames[r1][0]
            if not (p0 <= pas0 < p1):
                continue
            for r in range(r0 + 1, r1 + 1):
                a, b = trames[r - 1][3][porteur], trames[r][3][porteur]
                vit.append(math.hypot(b[0] - a[0], b[1] - a[1]) / DT)
            decs = decisions_de_la_possession(par_joueur, porteur, pas0, pas1)
            for a, b in changements(decs):
                if a["choix"] in CONDUITES and b["choix"] in CONDUITES:
                    couples += 1
                    changes += 1 if a["choix"] != b["choix"] else 0
            if r1 - r0 + 1 > 31:
                longues.append(analyser(trames, sens, par_joueur, (porteur, r0, r1)))
        if not vit:
            print(f"  minute {minute} : aucune possession de joueur de champ")
            continue
        ligne = f"  minute {minute} (pas {p0} à {p1 - 1}) : vitesse moyenne du porteur {moyenne(vit):.2f} m/s ; pas sous 3 m/s {100 * sum(1 for v in vit if v < 3) / len(vit):.0f} % ; changements d'option {changes} sur {couples} couples ; possessions longues {len(longues)}"
        if longues:
            p = max(longues, key=lambda x: x["duree"])
            ligne += (f" ; la plus longue : {p['porteur'][0]}{p['porteur'][1]} pas {p['pas0']}-{p['pas1']} ({p['duree']:.1f} s), options {''.join(court(d['choix']) for d in p['decisions'])}, avance {p['avance']:.1f} m, "
                      f"chemin {p['chemin']:.1f} m ({p['chemin'] / p['duree']:.2f} m/s), pressée {100 * p['part_pressee']:.0f} % du temps ({moyenne(p['n3']):.2f} adversaire à 3 m en moyenne)")
        print(ligne)


def vitesse_selon_la_pression(paires):
    """La vitesse du porteur de champ selon la pression qu'il subit à la trame (nombre d'adversaires à 3 m ou moins : 0, 1, 2 ou plus) et selon son motif (conduite, temporisation, autre) : part des pas et vitesse moyenne.
    Dit si la lenteur vient de la pression ou de la conduite elle-même."""
    cases = {}
    total = 0
    for chemin_j, chemin_d in paires:
        trames, _ = charger(chemin_j)
        for porteur, r0, r1 in possessions(trames):
            for r in range(r0 + 1, r1 + 1):
                a, b = trames[r - 1][3][porteur], trames[r][3][porteur]
                v = math.hypot(b[0] - a[0], b[1] - a[1]) / DT
                n3 = min(2, pression_a_la_trame(trames, r, porteur)[1])
                motif = b[2] if b[2] in ("conduite", "temporisation") else "autre"
                cases.setdefault((n3, motif), []).append(v)
                total += 1
    print(f"{len(paires)} match(s), {total} pas de porteur de champ : part des pas et vitesse moyenne selon le nombre d'adversaires à 3 m ou moins et le motif")
    for n3 in (0, 1, 2):
        ligne = []
        for motif in ("conduite", "temporisation", "autre"):
            v = cases.get((n3, motif), [])
            ligne.append(f"{motif} {100 * len(v) / total:.1f} % à {moyenne(v):.2f} m/s")
        toutes = [x for m in ("conduite", "temporisation", "autre") for x in cases.get((n3, m), [])]
        print(f"  {n3 if n3 < 2 else '2 ou plus'} adversaire(s) : {100 * len(toutes) / total:.1f} % des pas, {moyenne(toutes):.2f} m/s en moyenne ; " + " ; ".join(ligne))


def vitesse_selon_le_temps(paires):
    """La vitesse du porteur de champ en conduite, sans adversaire à 5 m ou moins, selon le temps écoulé depuis l'obtention du ballon : où la vitesse se perd, dans la course ou dans le démarrage."""
    tranches = (("moins de 0,5 s", 0.5), ("0,5 à 1 s", 1.0), ("1 à 2 s", 2.0), ("2 à 3 s", 3.0), ("3 à 5 s", 5.0), ("5 s et plus", 1e9))
    cases = {k: [] for k, _ in tranches}
    for chemin_j, _ in paires:
        trames, _ = charger(chemin_j)
        for porteur, r0, r1 in possessions(trames):
            for r in range(r0 + 1, r1 + 1):
                a, b = trames[r - 1][3][porteur], trames[r][3][porteur]
                if b[2] != "conduite" or pression_a_la_trame(trames, r, porteur)[0] <= 5.0:
                    continue
                t = (r - r0) * DT
                for nom, borne in tranches:
                    if t < borne:
                        cases[nom].append(math.hypot(b[0] - a[0], b[1] - a[1]) / DT)
                        break
    print(f"{len(paires)} match(s) : vitesse du porteur en conduite, aucun adversaire à 5 m ou moins, selon le temps depuis l'obtention du ballon (vitesse de croisière du moteur : 5,6 m/s)")
    for nom, _ in tranches:
        v = cases[nom]
        if v:
            print(f"  {nom} : {len(v)} pas, moyenne {moyenne(v):.2f} m/s, médiane {mediane(v):.2f} m/s")


def paires_de(args):
    sortie = []
    for a in args:
        j, d = a.split(":")
        sortie.append((j, d))
    return sortie


def main():
    if len(sys.argv) < 3:
        print(__doc__)
        return 1
    mode = sys.argv[1]
    if mode == "possessions":
        diagnostic(paires_de(sys.argv[2:]))
    elif mode == "exemples":
        j, d = sys.argv[2].split(":")
        exemples(j, d, int(sys.argv[3]) if len(sys.argv) > 3 else 8)
    elif mode == "le_porteur":
        le_porteur(sys.argv[2], paires_de(sys.argv[3:]))
    elif mode == "vitesse_selon_le_temps":
        vitesse_selon_le_temps(paires_de(sys.argv[2:]))
    elif mode == "vitesse_selon_la_pression":
        vitesse_selon_la_pression(paires_de(sys.argv[2:]))
    elif mode == "minutes":
        j, d = sys.argv[2].split(":")
        minutes(j, d, int(sys.argv[3]), int(sys.argv[4]))
    elif mode == "cout_du_changement":
        le_cout_du_changement(paires_de(sys.argv[2:]))
    elif mode == "devant":
        devant(paires_de(sys.argv[2:]))
    elif mode == "reel":
        reel(sys.argv[2])
    elif mode == "memes_definitions":
        memes_definitions(sys.argv[2:])
    else:
        print(__doc__)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())

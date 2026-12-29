"""Lot 53 : les arrêts du porteur (diagnostic puis mesure). Jugement de Raphaël (27 et 29/12) : « les joueurs s'arrêtent avec le ballon ».

Lit un journal de match (trames, 10 pas par seconde) et, si on le donne, son fichier de décisions (--notes-du-porteur). Rien ici ne touche au moteur.

Définitions (fixées avant toute mesure, les mêmes pour tous les modes) :
- « pas de porteur » : une trame où le ballon est « tenu » par un joueur de champ (numéro 2 à 11 ; le gardien est exclu), dont le même joueur le tenait à la trame d'avant (le premier pas
  d'une possession est donc écarté : sa vitesse est celle du contrôle).
- « vitesse du porteur » : la distance parcourue entre la trame d'avant et celle-ci, divisée par 0,1 s.
- « arrêt » : une suite d'au moins `--pas-min` pas de porteur consécutifs (même porteur) à moins de 1 m/s.
- « pas de conduite » : un pas de porteur dont le motif écrit par la Décision est « conduite ».

Modes :
  diagnostic JOURNAL [DECISIONS]  : vitesse du porteur, part des pas de conduite lents, arrêts de 1 s et de 1,5 s ou plus, et, pour chaque arrêt de plus d'une seconde, le motif et le geste
                                    dominants, les décisions prises pendant l'arrêt (choix, adversaire le plus proche), la distance de l'adversaire le plus proche lue sur les trames.
  resume JOURNAL...               : une ligne par journal (pour comparer des configurations, graine par graine) ; sortie CSV avec --csv.
  chaines DECISIONS               : les suites de décisions de temporisation (longueur, ce qui suit), les attentes « par attente » tenues.
  virages JOURNAL DECISIONS       : le virage (angle entre le cap du porteur et la conduite choisie) à chaque décision de conduite prise à 3 m/s ou plus, la vitesse qui suit,
                                    et les conduites sûres qui demanderaient moins de 90° ; la vitesse du porteur après son contrôle, selon le virage de sa première conduite.
  minutes JOURNAL                 : par minute de jeu (pas ÷ 600) : pas de porteur, vitesse moyenne du porteur, arrêts d'au moins 1 s, durée du plus long.
  minute JOURNAL N                : le détail de la minute N (horloge du pas, 0 = première minute) seconde par seconde : porteur, vitesse moyenne de la seconde, motifs, adversaire le plus proche.
  deficit JOURNAL DECISIONS       : où part la vitesse perdue : écart à la vitesse de croisière du joueur (98e centile de ses vitesses en conduite) par cause.

Usage : python3 -I arrets_du_porteur_lot_53.py diagnostic jeu/sorties/matchs/match-1.journal.jsonl jeu/sorties/matchs/match-1.decisions.jsonl
"""
import json
import math
import sys
from collections import Counter


def charger(chemin):
    """Trames : par pas, le ballon (état, porteur) et, par joueur, (x, y, motif, geste)."""
    trames = []
    evenements = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            t = d["type"]
            if t == "trame":
                joueurs = {}
                for eq in ("A", "B"):
                    for j in d["joueurs"][eq]:
                        joueurs[(eq, j["numero"])] = (j["position"][0], j["position"][1], j.get("motif"), j.get("geste"))
                pr = d["ballon"].get("porteur")
                trames.append((d["pas"], d["ballon"]["etat"], (pr["equipe"], pr["numero"]) if pr else None, d["ballon"]["position"], joueurs))
            elif t == "evenement":
                evenements.append(d)
    return trames, evenements


def charger_decisions(chemin):
    """Les décisions du porteur, par joueur ; « pas » est le pas où le geste est joué."""
    par_joueur = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") != "decision":
                continue
            par_joueur.setdefault((d["equipe"], d["numero"]), []).append(d)
    return par_joueur


def distance(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


def pas_de_porteur(trames):
    """Les pas de porteur de champ : (rang dans trames, joueur, vitesse en m/s)."""
    sortie = []
    for i in range(1, len(trames)):
        pas, etat, porteur, _, joueurs = trames[i]
        _, etat0, porteur0, _, joueurs0 = trames[i - 1]
        if etat != "tenu" or porteur is None or porteur != porteur0 or etat0 != "tenu" or porteur[1] == 1:
            continue
        v = distance(joueurs[porteur], joueurs0[porteur]) / 0.1
        sortie.append((i, porteur, v))
    return sortie


def arrets(trames, pas_porteur, pas_min, seuil=1.0):
    """Les suites d'au moins pas_min pas de porteur consécutifs à moins de `seuil` m/s : (premier rang, dernier rang, joueur)."""
    sortie = []
    courant = None
    for i, joueur, v in pas_porteur:
        if v < seuil and courant is not None and courant[2] == joueur and i == courant[1] + 1:
            courant = (courant[0], i, joueur)
        elif v < seuil:
            if courant is not None and courant[1] - courant[0] + 1 >= pas_min:
                sortie.append(courant)
            courant = (i, i, joueur)
        else:
            if courant is not None and courant[1] - courant[0] + 1 >= pas_min:
                sortie.append(courant)
            courant = None
    if courant is not None and courant[1] - courant[0] + 1 >= pas_min:
        sortie.append(courant)
    return sortie


def adversaire_le_plus_proche(joueurs, joueur):
    """Distance du joueur à l'adversaire le plus proche (gardien compris) lue sur une trame."""
    autre = "B" if joueur[0] == "A" else "A"
    # Un joueur exclu n'est plus sur la trame : on ne lit que les joueurs présents.
    return min(distance(joueurs[joueur], joueurs[cle]) for cle in joueurs if cle[0] == autre)


def mesure(trames, evenements):
    """Les nombres d'un match, sous forme de dictionnaire."""
    pp = pas_de_porteur(trames)
    n = len(pp)
    vit = [v for _, _, v in pp]
    conduite = [(i, j, v) for i, j, v in pp if trames[i][4][j][2] == "conduite"]
    tempo = [(i, j, v) for i, j, v in pp if trames[i][4][j][2] == "temporisation"]
    lents = sum(1 for _, _, v in conduite if v < 1.0)
    a10 = arrets(trames, pp, 10)
    a15 = arrets(trames, pp, 15)
    periodes = sum(1 for e in evenements if e["genre"] == "debut_de_periode")
    return {
        "pas_de_porteur": n,
        "vitesse_moyenne": sum(vit) / n if n else float("nan"),
        "part_pas_a_moins_de_1ms": sum(1 for v in vit if v < 1.0) / n if n else float("nan"),
        "pas_de_conduite": len(conduite),
        "part_conduite_a_moins_de_1ms": lents / len(conduite) if conduite else float("nan"),
        "vitesse_moyenne_en_conduite": sum(v for _, _, v in conduite) / len(conduite) if conduite else float("nan"),
        "pas_de_temporisation": len(tempo),
        "part_temporisation": len(tempo) / n if n else float("nan"),
        "arrets_1s": len(a10),
        "arrets_1_5s": len(a15),
        "periodes": periodes,
    }


def mediane(l):
    l = sorted(l)
    if not l:
        return float("nan")
    m = len(l) // 2
    return l[m] if len(l) % 2 else (l[m - 1] + l[m]) / 2


def quantile(l, q):
    l = sorted(l)
    return l[min(len(l) - 1, int(q * len(l)))] if l else float("nan")


def diagnostic(chemin_journal, chemin_decisions):
    trames, evenements = charger(chemin_journal)
    m = mesure(trames, evenements)
    pp = pas_de_porteur(trames)
    vit = [v for _, _, v in pp]
    print(f"Journal : {chemin_journal}")
    print(f"Pas de porteur de champ (premier pas d'une possession écarté) : {m['pas_de_porteur']}")
    print(f"Vitesse du porteur : moyenne {m['vitesse_moyenne']:.2f} m/s, médiane {mediane(vit):.2f}, p10 {quantile(vit, 0.10):.2f}, p90 {quantile(vit, 0.90):.2f} ; "
          f"pas à moins de 1 m/s : {100 * m['part_pas_a_moins_de_1ms']:.1f} %")
    print(f"Pas de conduite : {m['pas_de_conduite']} ({100 * m['pas_de_conduite'] / m['pas_de_porteur']:.1f} % des pas de porteur), vitesse moyenne {m['vitesse_moyenne_en_conduite']:.2f} m/s, "
          f"à moins de 1 m/s : {100 * m['part_conduite_a_moins_de_1ms']:.1f} %")
    print(f"Pas de temporisation : {m['pas_de_temporisation']} ({100 * m['part_temporisation']:.1f} % des pas de porteur)")
    print(f"Arrêts du porteur (suites à moins de 1 m/s) : d'au moins 1 s {m['arrets_1s']}, d'au moins 1,5 s {m['arrets_1_5s']}")
    # Motif du pas, selon la distance de l'adversaire le plus proche : où est la vitesse basse ?
    print()
    print("Vitesse du porteur par motif du pas et par distance de l'adversaire le plus proche (lue sur la trame) :")
    cases = {}
    for i, j, v in pp:
        motif = trames[i][4][j][2] or "(aucun)"
        d = adversaire_le_plus_proche(trames[i][4], j)
        classe = "< 2 m" if d < 2 else "2 à 4 m" if d < 4 else "4 à 8 m" if d < 8 else "8 m et plus"
        cases.setdefault((motif, classe), []).append(v)
    for motif in sorted({k[0] for k in cases}):
        for classe in ("< 2 m", "2 à 4 m", "4 à 8 m", "8 m et plus"):
            l = cases.get((motif, classe))
            if l and len(l) >= 50:
                print(f"  {motif:16s} adversaire {classe:12s} : {len(l):6d} pas, moyenne {sum(l) / len(l):.2f} m/s, à moins de 1 m/s {100 * sum(1 for v in l if v < 1) / len(l):.1f} %")
    # Les arrêts
    print()
    decisions = charger_decisions(chemin_decisions) if chemin_decisions else {}
    a10 = arrets(trames, pp, 10)
    motifs = Counter()
    gestes = Counter()
    premiere = Counter()
    adv = []
    sans_adversaire_proche = 0
    for i0, i1, joueur in a10:
        motif = Counter(trames[i][4][joueur][2] for i in range(i0, i1 + 1)).most_common(1)[0][0]
        geste = Counter(trames[i][4][joueur][3] for i in range(i0, i1 + 1)).most_common(1)[0][0]
        d = mediane([adversaire_le_plus_proche(trames[i][4], joueur) for i in range(i0, i1 + 1)])
        adv.append(d)
        if d >= 4.0:
            sans_adversaire_proche += 1
        motifs[motif] += 1
        gestes[geste] += 1
        if decisions:
            pas0, pas1 = trames[i0][0], trames[i1][0]
            dec = [x for x in decisions.get(joueur, []) if pas0 <= x["pas"] <= pas1 + 1]
            if dec:
                premiere[dec[0]["choix"]] += 1
    print(f"Arrêts d'au moins 1 s : {len(a10)} ; adversaire le plus proche (médiane sur l'arrêt) : médiane {mediane(adv):.1f} m, à 4 m ou plus dans {sans_adversaire_proche} arrêts "
          f"({100 * sans_adversaire_proche / max(1, len(a10)):.0f} %)")
    print("  motif dominant : " + ", ".join(f"{k} {v}" for k, v in motifs.most_common()))
    print("  geste dominant : " + ", ".join(f"{k} {v}" for k, v in gestes.most_common()))
    if decisions:
        print("  première décision de l'arrêt : " + ", ".join(f"{k} {v}" for k, v in premiere.most_common()))
    print()
    print("Liste des arrêts de 1,5 s ou plus (pas, joueur, durée, motif, geste, adversaire médian, décisions : choix@distance) :")
    for i0, i1, joueur in arrets(trames, pp, 15):
        motif = Counter(trames[i][4][joueur][2] for i in range(i0, i1 + 1)).most_common(1)[0][0]
        geste = Counter(trames[i][4][joueur][3] for i in range(i0, i1 + 1)).most_common(1)[0][0]
        d = mediane([adversaire_le_plus_proche(trames[i][4], joueur) for i in range(i0, i1 + 1)])
        texte = ""
        if decisions:
            pas0, pas1 = trames[i0][0], trames[i1][0]
            dec = [x for x in decisions.get(joueur, []) if pas0 <= x["pas"] <= pas1 + 1]
            texte = " ; ".join(f"{x['choix']}@{x['adv_proche_m']:.1f}" if x.get("adv_proche_m") is not None else f"{x['choix']}@-" for x in dec[:6])
        print(f"  pas {trames[i0][0]}-{trames[i1][0]} {joueur[0]}{joueur[1]} {(i1 - i0 + 1) / 10:.1f} s {motif} {geste} adv {d:.1f} m ; {texte}")


def resume(chemins, csv):
    lignes = []
    for c in chemins:
        trames, evenements = charger(c)
        m = mesure(trames, evenements)
        m["journal"] = c
        lignes.append(m)
        print(f"{c} : vitesse {m['vitesse_moyenne']:.2f} m/s, conduite lente {100 * m['part_conduite_a_moins_de_1ms']:.1f} %, arrêts 1 s {m['arrets_1s']}, 1,5 s {m['arrets_1_5s']}", file=sys.stderr)
    if csv:
        cles = ["journal", "pas_de_porteur", "vitesse_moyenne", "part_pas_a_moins_de_1ms", "pas_de_conduite", "part_conduite_a_moins_de_1ms", "vitesse_moyenne_en_conduite",
                "pas_de_temporisation", "part_temporisation", "arrets_1s", "arrets_1_5s"]
        with open(csv, "w", encoding="utf-8") as f:
            f.write(";".join(cles) + "\n")
            for m in lignes:
                f.write(";".join(str(m[k]) for k in cles) + "\n")


def lire_possessions(trames):
    """Les possessions de joueurs de champ : (joueur, premier rang, dernier rang) de suites de trames « tenu » par le même joueur."""
    suites = []
    courant = None
    for i, (pas, etat, por, bal, j) in enumerate(trames):
        if etat == "tenu" and por is not None and por[1] != 1:
            if courant and courant[0] == por and courant[2] == i - 1:
                courant = (por, courant[1], i)
            else:
                if courant:
                    suites.append(courant)
                courant = (por, i, i)
        elif courant:
            suites.append(courant)
            courant = None
    if courant:
        suites.append(courant)
    return suites


def virage_de_la_decision(trames, rang_de_pas, joueur, d, option):
    """(vitesse avant, virage en degrés) du porteur à la décision d pour l'option de conduite donnée ; rien si le porteur ne court pas (moins de 0,5 m/s) ou si la trame manque."""
    i = rang_de_pas.get(d["pas"] - 1)
    if i is None or i < 3:
        return None
    p = lambda k: trames[k][4][joueur][:2]
    vx = (p(i)[0] - p(i - 2)[0]) / 0.2
    vy = (p(i)[1] - p(i - 2)[1]) / 0.2
    w = math.hypot(vx, vy)
    if w < 0.5:
        return None
    tx = option["point"][0] - d["position"][0]
    ty = option["point"][1] - d["position"][1]
    return w, abs(math.degrees(math.atan2(vx * ty - vy * tx, vx * tx + vy * ty)))


def chaines(chemin_decisions):
    decisions = charger_decisions(chemin_decisions)
    longueurs = Counter()
    suite = Counter()
    for joueur, ds in decisions.items():
        ds = [d for d in ds if d["cas"] == "jeu"]
        i = 0
        while i < len(ds):
            d = ds[i]
            if d["choix"] != "temporisation":
                i += 1
                continue
            j = i
            while j + 1 < len(ds) and ds[j + 1]["choix"] == "temporisation" and ds[j + 1]["possession_pas"] == ds[j]["possession_pas"] + 5:
                j += 1
            longueurs[j - i + 1] += 1
            if j + 1 < len(ds) and ds[j + 1]["possession_pas"] == ds[j]["possession_pas"] + 5:
                suite[ds[j + 1]["choix"]] += 1
            else:
                suite["(le ballon est perdu ou rendu avant)"] += 1
            i = j + 1
    total = sum(1 for ds in decisions.values() for d in ds if d["cas"] == "jeu" and d["choix"] == "temporisation")
    print(f"Décisions de temporisation : {total}")
    print("Longueur des suites de temporisation (nombre de décisions de suite, une décision = 0,5 s) : " + ", ".join(f"{k} : {v}" for k, v in sorted(longueurs.items())))
    print("Ce qui suit une suite : " + ", ".join(f"{k} {v}" for k, v in suite.most_common()))
    adv = sorted(d["adv_proche_m"] for ds in decisions.values() for d in ds if d["cas"] == "jeu" and d["choix"] == "temporisation" and d["adv_proche_m"] is not None)
    if adv:
        print(f"Adversaire le plus proche à la temporisation : minimum {adv[0]:.1f} m, médiane {adv[len(adv) // 2]:.1f} m, maximum {adv[-1]:.1f} m")
    par_distance = {}
    for ds in decisions.values():
        for d in ds:
            if d["cas"] != "jeu" or d["adv_proche_m"] is None:
                continue
            x = d["adv_proche_m"]
            k = "< 1,5 m" if x < 1.5 else "1,5 à 2,5 m" if x < 2.5 else "2,5 à 4 m" if x < 4 else "4 à 6 m" if x < 6 else "6 m et plus"
            par_distance.setdefault(k, Counter())[d["choix"].split("_")[0]] += 1
    print("Choix par distance de l'adversaire le plus proche (décisions de jeu) :")
    for k in ("< 1,5 m", "1,5 à 2,5 m", "2,5 à 4 m", "4 à 6 m", "6 m et plus"):
        c = par_distance.get(k)
        if c:
            t = sum(c.values())
            print(f"  {k:12s} {t:5d} décisions : " + ", ".join(f"{a} {100 * n / t:.0f} %" for a, n in c.most_common()))


def virages(chemin_journal, chemin_decisions):
    trames, _ = charger(chemin_journal)
    rang = {t[0]: i for i, t in enumerate(trames)}
    decisions = charger_decisions(chemin_decisions)
    lignes = []
    premieres = []
    for joueur, ds in decisions.items():
        for d in ds:
            if d["cas"] != "jeu" or not d["choix"].startswith("conduite"):
                continue
            choisie = [o for o in d["options"] if o["option"] == d["choix"]][0]
            lu = virage_de_la_decision(trames, rang, joueur, d, choisie)
            i = rang.get(d["pas"] - 1)
            if lu is None or i is None:
                continue
            w, angle = lu
            # La première conduite après un contrôle : le ballon reste tenu de la trame d'avant à onze trames après.
            if d["possession_pas"] == 2 and i + 12 < len(trames) and all(trames[k][2] == joueur for k in range(i - 1, i + 12)):
                premieres.append((angle, [A_distance(trames[i + k][4][joueur], trames[i + k - 1][4][joueur]) / 0.1 for k in range(-2, 12)]))
            if i + 8 >= len(trames) or any(trames[k][2] != joueur for k in range(i - 3, i + 6)):
                continue
            v5 = [A_distance(trames[i + k][4][joueur], trames[i + k - 1][4][joueur]) / 0.1 for k in range(1, 6)]
            sures = [o for o in d["options"] if o["option"].startswith("conduite") and o["p"] >= 0.7
                     and virage_de_la_decision(trames, rang, joueur, d, o)[1] < 90.0]
            lignes.append((w, angle, sum(v5) / 5, bool(sures)))
    rapides = [x for x in lignes if x[0] >= 3.0]
    print(f"Décisions de conduite avec un élan d'au moins 0,5 m/s : {len(lignes)} ; d'au moins 3 m/s : {len(rapides)}")
    for lo, hi in ((0, 20), (20, 45), (45, 90), (90, 135), (135, 181)):
        r = [x for x in rapides if lo <= x[1] < hi]
        if r:
            print(f"  virage de {lo} à {hi}° : {len(r)} ({100 * len(r) / len(rapides):.0f} %), vitesse avant {sum(x[0] for x in r) / len(r):.2f} m/s, "
                  f"vitesse moyenne sur la demi-seconde qui suit {sum(x[2] for x in r) / len(r):.2f} m/s")
    grands = [x for x in rapides if x[1] >= 90.0]
    print(f"Virages de 90° ou plus à 3 m/s ou plus : {len(grands)} ; avec une conduite sûre (p d'au moins 0,7) qui demande moins de 90° : {sum(1 for x in grands if x[3])}")
    print(f"Premières conduites après un contrôle (possession de 2 pas), ballon tenu 1 s de suite : {len(premieres)} ; virage de 90° ou plus : {sum(1 for x in premieres if x[0] >= 90)} ({100 * sum(1 for x in premieres if x[0] >= 90) / max(1, len(premieres)):.0f} %)")
    for lo, hi in ((0, 45), (45, 90), (90, 181)):
        r = [x for x in premieres if lo <= x[0] < hi]
        if r:
            print(f"  première conduite, virage de {lo} à {hi}° ({len(r)}) : vitesse par pas du contrôle (pas −2 à 11) : " + " ".join(f"{sum(x[1][j] for x in r) / len(r):.1f}" for j in range(14)))
    if premieres:
        print("  toutes : " + " ".join(f"{sum(x[1][j] for x in premieres) / len(premieres):.1f}" for j in range(14)))


def A_distance(a, b):
    return distance(a, b)


def deficit(chemin_journal, chemin_decisions):
    trames, _ = charger(chemin_journal)
    rang = {t[0]: i for i, t in enumerate(trames)}
    decisions = charger_decisions(chemin_decisions)
    pp = pas_de_porteur(trames)
    vitesses = {}
    for i, joueur, v in pp:
        if trames[i][4][joueur][2] == "conduite":
            vitesses.setdefault(joueur, []).append(v)
    croisiere = {j: sorted(l)[int(0.98 * (len(l) - 1))] for j, l in vitesses.items() if len(l) > 20}
    virage = {}
    for joueur, ds in decisions.items():
        for d in ds:
            if d["cas"] != "jeu":
                continue
            angle = None
            if d["choix"].startswith("conduite"):
                choisie = [o for o in d["options"] if o["option"] == d["choix"]][0]
                lu = virage_de_la_decision(trames, rang, joueur, d, choisie)
                angle = lu[1] if lu else None
            virage[(joueur, d["pas"])] = (angle, d["possession_pas"])
    total = Counter()
    perte = Counter()
    for i, joueur, v in pp:
        if joueur not in croisiere:
            continue
        pas = trames[i][0]
        derniere = None
        for k in range(30):
            if (joueur, pas + 1 - k) in virage:
                derniere = (k, virage[(joueur, pas + 1 - k)])
                break
        k, (angle, possession) = derniere if derniere else (99, (None, 0))
        if trames[i][4][joueur][2] == "temporisation":
            cause = "temporisation (attente choisie, ou 1er pas après le contrôle)"
        elif angle is not None and angle >= 90 and k <= 15:
            cause = "conduite après un virage de 90° ou plus"
        elif angle is not None and angle >= 45 and k <= 15:
            cause = "conduite après un virage de 45 à 90°"
        elif possession == 2 and k <= 15:
            cause = "conduite après la 1re décision (virage de moins de 45°)"
        else:
            cause = "conduite, autre (accélération, contact)"
        total[cause] += 1
        perte[cause] += max(0.0, croisiere[joueur] - v)
    somme = sum(perte.values())
    n = sum(total.values())
    print("Vitesse perdue du porteur : écart à la vitesse de croisière du joueur (98e centile de ses vitesses en conduite), par cause")
    for c in sorted(perte, key=lambda c: -perte[c]):
        print(f"  {c:62s} {total[c]:6d} pas ({100 * total[c] / n:4.1f} %)  {100 * perte[c] / somme:4.1f} % de la perte  écart moyen {perte[c] / total[c]:.2f} m/s")
    print(f"Vitesse de croisière moyenne : {sum(croisiere.values()) / len(croisiere):.2f} m/s")


def minutes(chemin):
    trames, evenements = charger(chemin)
    pp = pas_de_porteur(trames)
    arrets_1s = arrets(trames, pp, 10)
    par_minute = {}
    for i, joueur, v in pp:
        m = trames[i][0] // 600
        c = par_minute.setdefault(m, {"pas": 0, "somme": 0.0, "arrets": 0, "plus_long": 0})
        c["pas"] += 1
        c["somme"] += v
    for i0, i1, joueur in arrets_1s:
        c = par_minute.setdefault(trames[i0][0] // 600, {"pas": 0, "somme": 0.0, "arrets": 0, "plus_long": 0})
        c["arrets"] += 1
        c["plus_long"] = max(c["plus_long"], i1 - i0 + 1)
    print("minute ; pas de porteur ; vitesse moyenne du porteur (m/s) ; arrêts d'au moins 1 s ; le plus long (s)")
    for m in sorted(par_minute):
        c = par_minute[m]
        if c["pas"]:
            print(f"{m:3d} ; {c['pas']:4d} ; {c['somme'] / c['pas']:.2f} ; {c['arrets']} ; {c['plus_long'] / 10:.1f}")


def minute(chemin, numero):
    trames, evenements = charger(chemin)
    debut, fin = numero * 600, (numero + 1) * 600
    rang = {t[0]: i for i, t in enumerate(trames)}
    print(f"Minute {numero} (pas {debut} à {fin - 1}) : seconde ; porteur ; vitesse moyenne ; motifs ; adversaire le plus proche (m)")
    for s0 in range(debut, fin, 10):
        vit, motifs, porteur, adv = [], Counter(), Counter(), []
        for p in range(s0, s0 + 10):
            i = rang.get(p)
            if i is None or i < 1:
                continue
            _, etat, por, _, joueurs = trames[i]
            _, etat0, por0, _, joueurs0 = trames[i - 1]
            if etat == "tenu" and por is not None and por == por0 and por[1] != 1:
                vit.append(distance(joueurs[por], joueurs0[por]) / 0.1)
                motifs[joueurs[por][2]] += 1
                porteur[por] += 1
                adv.append(adversaire_le_plus_proche(joueurs, por))
        sec = s0 - debut
        if vit:
            who = porteur.most_common(1)[0][0]
            print(f"  {sec // 60:d}:{sec % 60:02d}  {who[0]}{who[1]:<3d} {sum(vit) / len(vit):4.1f} m/s  {', '.join(f'{k} {v}' for k, v in motifs.most_common())}  adv {sum(adv) / len(adv):.1f}")
        else:
            print(f"  {sec // 60:d}:{sec % 60:02d}  (ballon non tenu par un joueur de champ)")


def main():
    args = sys.argv[1:]
    if len(args) >= 2 and args[0] == "diagnostic":
        diagnostic(args[1], args[2] if len(args) > 2 else None)
    elif len(args) == 2 and args[0] == "chaines":
        chaines(args[1])
    elif len(args) == 3 and args[0] == "virages":
        virages(args[1], args[2])
    elif len(args) == 2 and args[0] == "minutes":
        minutes(args[1])
    elif len(args) == 3 and args[0] == "minute":
        minute(args[1], int(args[2]))
    elif len(args) == 3 and args[0] == "deficit":
        deficit(args[1], args[2])
    elif len(args) >= 2 and args[0] == "resume":
        csv = None
        if "--csv" in args:
            k = args.index("--csv")
            csv = args[k + 1]
            args = args[:k] + args[k + 2:]
        resume(args[1:], csv)
    else:
        print(__doc__)
        sys.exit(2)


if __name__ == "__main__":
    main()

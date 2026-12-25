#!/usr/bin/env python3
"""R223 (lot 22, les centres de l'ailier) : le joueur large qui a le ballon centre-t-il, et que deviennent ses centres ?

Le « joueur large » : le porteur à 20 m ou plus de l'axe (« centre.largeur_min »), dans le dernier tiers (les 35 derniers
mètres vers le but attaqué) : la zone de R146, 1, et celle de la fiche recherche/tactique/14-decision-de-centrer.md.
La « surface » : la surface de réparation adverse (16,5 m de profondeur, 20,16 m de part et d'autre de l'axe).

PARTIE 1, sur un ou plusieurs journaux (un par graine ; ils s'additionnent), par équipe et par match :
  - les BALLONS ENVOYÉS DE L'AILE VERS LA SURFACE dans le jeu (point visé dans la surface ; ni corner, ni coup franc, ni
    touche) : c'est un « centre » pour une base de données réelle (Wyscout : 16 par équipe et par match, 24 à 29 %
    réussis). Ils sont rangés selon ce que le journal en dit : « centre » (l'option du moteur), « passe » lobée,
    « passe » au sol ; pour chacun la part reçue (intervalle à 95 %, Wilson) ;
  - ce qui suit : un tir de la même équipe dans les 5 secondes, une tête de l'attaque ou de la défense à l'arrivée,
    un corner dans les 5 secondes ;
  - la distance du centreur à la ligne de but au départ ;
  - les lignes « centre » du journal dans le jeu (hors corner et coup franc), les corners, les tirs, les buts.

PARTIE 2, avec --notes (les notes du porteur des mêmes graines, dans le même ordre, écrites par
« ./simu match --graine N --lots … --notes-du-porteur ») : pourquoi l'option « centre » n'est pas retenue.
  - les décisions du joueur large, par distance à la ligne de but : ce qu'il choisit ;
  - y a-t-il un partenaire de champ dans la surface (lu dans la trame du pas) ? l'option « centre » est-elle notée ?
  - quand elle est notée : sa note, sa réussite et sa valeur, contre la passe lobée vers LE MÊME partenaire, contre
    l'attente (la temporisation) et contre l'option retenue ;
  - les OCCASIONS de centrer (la mesure de la fiche 14, fait 1 : une suite de décisions du même porteur dans la zone ;
    réel, un club : 31 % finissent par un centre) : par quel geste elles finissent.

PARTIE 3, avec --balayage (le fichier écrit par « ./simu balayage --plan lot-22 --graines 1-4 --nom r223-essai ») : une
ligne par configuration (« SANS R223 », « AVEC R223 »), moyennes par équipe et par match : centres du jeu et part reçue,
corners, tirs, buts, penaltys, passes, et les trois répartitions par couloir (aile, couloirs intérieurs, axe).

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/centres_de_l_ailier.py jeu/sorties/matchs/match-1.journal.jsonl
    python3 specs/moteur-de-match/calculs/centres_de_l_ailier.py jeu/sorties/matchs/match-1.journal.jsonl --notes jeu/sorties/matchs/match-1.decisions.jsonl
    python3 specs/moteur-de-match/calculs/centres_de_l_ailier.py --balayage jeu/sorties/balayage/r223-essai.csv
"""
import csv
import json
import math
import statistics
import sys
from collections import Counter

LARGE = 20.0            # mètres de l'axe : « centre.largeur_min »
TIERS = 35.0            # mètres de la ligne de but attaquée : le dernier tiers (105 / 3)
PROFONDEUR, DEMI_LARGEUR = 16.5, 20.16   # la surface de réparation
LONGUEUR = 105.0
SUITE = 50              # pas (5 secondes) pour « ce qui suit »
TRANCHES = ((5.5, "à moins de 5,5 m de la ligne de but"), (16.5, "de 5,5 m à 16,5 m"), (35.0, "de 16,5 m à 35 m"))


def wilson(k, n, z=1.96):
    if n == 0:
        return 0.0, 0.0
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    e = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (c - e if c - e > 0 else 0.0), c + e


def part(k, n):
    if n == 0:
        return "aucun cas"
    bas, haut = wilson(k, n)
    return f"{100 * k / n:.0f} % [{100 * bas:.0f} ; {100 * haut:.0f}] ({k} sur {n})"


def mediane(valeurs, chiffres=3):
    return f"{statistics.median(valeurs):.{chiffres}f}" if valeurs else "sans objet"


def large(u, v):
    return abs(v) >= LARGE and LONGUEUR - u <= TIERS


def surface(u, v):
    return LONGUEUR - PROFONDEUR <= u <= LONGUEUR and abs(v) <= DEMI_LARGEUR


def tranche(u):
    fond = LONGUEUR - u
    for borne, nom in TRANCHES:
        if fond < borne or borne == TRANCHES[-1][0]:
            return nom
    return TRANCHES[-1][1]


def lire_le_journal(chemin, pas_des_trames=()):
    """Rend les événements (dans l'ordre des pas), les changements de sens, et les trames demandées (par pas)."""
    periodes, evenements, trames = [], [], {}
    voulus = {f'{{"type":"trame","pas":{p},' for p in pas_des_trames}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                e = json.loads(ligne)
                if e["genre"] == "debut_de_periode":
                    periodes.append((e["pas"], e["sens"]))
                evenements.append(e)
            elif voulus and ligne[:ligne.find(",", 22) + 1] in voulus:
                t = json.loads(ligne)
                trames[t["pas"]] = t
    evenements.sort(key=lambda e: e["pas"])
    return evenements, periodes, trames


def sens_de(periodes, pas, equipe):
    sens = None
    for debut, s in periodes:
        if pas >= debut:
            sens = s
    return sens[equipe] if sens else 1


def uv(point, sens):
    """Du repère du terrain au repère de l'équipe : u de 0 (son but) à 105 (le but attaqué), v l'écart à l'axe."""
    return point[0] * sens + LONGUEUR / 2.0, point[1]


# ---------------------------------------------------------------------------------------------- partie 1 : le journal

def compter(journaux):
    c, fonds = Counter(), []
    for chemin in journaux:
        evenements, periodes, _ = lire_le_journal(chemin)
        for e in evenements:
            genre = e["genre"]
            if genre == "but":
                c["buts"] += 1
            elif genre == "tir":
                c["tirs"] += 1
            elif genre == "remise_en_jeu":
                c["remise_" + str(e.get("sorte"))] += 1
            if genre == "centre" and e.get("remise") in (None, "non"):
                c["lignes_centre"] += 1
                c["lignes_centre_recues"] += e["issue"] == "recue"
            if genre not in ("passe", "centre") or e.get("remise") not in (None, "non") or not e.get("point_vise"):
                continue
            s = sens_de(periodes, e["pas"], e["equipe"])
            u, v = uv(e["position"], s)
            if not large(u, v) or not surface(*uv(e["point_vise"], s)):
                continue
            sorte = genre + "_" + str(e.get("trajectoire"))
            fin = e.get("pas_fin", e["pas"])
            for cle in ("tous", sorte, tranche(u)):
                c[cle] += 1
                c[cle + "_recus"] += e["issue"] == "recue"
            c["issue_" + str(e["issue"])] += 1
            fonds.append(LONGUEUR - u)
            apres = [x for x in evenements if fin - 5 <= x["pas"] <= fin + SUITE]
            c["suivis_d_un_tir"] += any(x["genre"] == "tir" and x.get("equipe") == e["equipe"] for x in apres)
            c["suivis_d_un_corner"] += any(x["genre"] == "remise_en_jeu" and x.get("sorte") == "corner" for x in apres)
            tetes = [x for x in evenements if x["genre"] == "tete" and abs(x["pas"] - fin) <= 1]
            c["tete_de_l_attaque"] += any(x.get("equipe") == e["equipe"] for x in tetes)
            c["tete_de_la_defense"] += any(x.get("equipe") != e["equipe"] for x in tetes)
    return c, fonds


def afficher(c, fonds, matchs):
    par = 2.0 * matchs  # par équipe et par match
    n = c["tous"]
    print(f"== Centres de l'ailier : {matchs} match(s), comptes par équipe et par match ==")
    print(f"Ballons envoyés de l'aile du dernier tiers vers la surface, dans le jeu : {n / par:.1f} ; reçus : {part(c['tous_recus'], n)} ; "
          f"réel (Wyscout) : 16 centres, 24 à 29 % réussis.")
    for cle, titre in (("centre_lobee", "écrits « centre », en l'air"), ("centre_sol", "écrits « centre », à ras de terre"),
                       ("passe_lobee", "écrits « passe » lobée"), ("passe_sol", "écrits « passe » au sol")):
        print(f"  {titre} : {c[cle] / par:.1f} ; reçus : {part(c[cle + '_recus'], c[cle])}.")
    for _, nom in TRANCHES:
        print(f"  partis {nom} : {c[nom] / par:.1f} ; reçus : {part(c[nom + '_recus'], c[nom])}.")
    print(f"  distance du centreur à la ligne de but, médiane : {mediane(fonds, 1)} m.")
    print(f"  issues : reçus {c['issue_recue']}, interceptés {c['issue_interceptee']}, contrés {c['issue_contree']}, sortis {c['issue_sortie']}, "
          f"sans suite {c['issue_sans_suite']}, hors-jeu {c['issue_hors_jeu']}.")
    print(f"  ce qui suit : un tir de la même équipe dans les 5 s : {part(c['suivis_d_un_tir'], n)} ; tête de l'attaque à l'arrivée : "
          f"{part(c['tete_de_l_attaque'], n)} ; tête de la défense : {part(c['tete_de_la_defense'], n)} ; un corner dans les 5 s : {part(c['suivis_d_un_corner'], n)}.")
    print(f"Lignes « centre » du journal dans le jeu (hors corner et coup franc) : {c['lignes_centre'] / par:.1f} ; reçues : "
          f"{part(c['lignes_centre_recues'], c['lignes_centre'])}.")
    print(f"Corners : {c['remise_corner'] / par:.2f} (réel : 5) ; tirs : {c['tirs'] / par:.1f} ; buts : {c['buts'] / par:.2f} ; "
          f"penaltys : {c['remise_penalty'] / par:.2f}.")


# ---------------------------------------------------------------------------------------------- partie 2 : les notes

def diagnostiquer(journaux, notes):
    c = Counter()
    ecarts = {cle: [] for cle in ("centre_note", "centre_p", "centre_q", "lobee_note", "lobee_p", "lobee_q", "attente_note", "choisie_note")}
    fins, durees, longueurs = Counter(), [], []
    for journal, fichier in zip(journaux, notes):
        decisions = []
        with open(fichier, encoding="utf-8") as f:
            for ligne in f:
                d = json.loads(ligne)
                if d.get("genre") == "decision" and d.get("cas") == "jeu":
                    decisions.append(d)
        _, periodes, _ = lire_le_journal(journal)
        for d in decisions:
            d["_sens"] = sens_de(periodes, d["pas"], d["equipe"])
            d["_u"], d["_v"] = uv(d["position"], d["_sens"])
            d["_large"] = large(d["_u"], d["_v"])
        _, _, trames = lire_le_journal(journal, {d["pas"] for d in decisions if d["_large"]})

        occasion, occasions = None, []
        for d in decisions:
            suite = occasion is not None and occasion[-1]["equipe"] == d["equipe"] and occasion[-1]["numero"] == d["numero"] and d["pas"] - occasion[-1]["pas"] <= 30
            if d["_large"]:
                if suite:
                    occasion.append(d)
                else:
                    if occasion:
                        occasions.append(occasion)
                    occasion = [d]
            elif occasion:
                if suite:
                    occasion.append(d)   # sorti de la zone balle au pied : son dernier geste est hors de la zone
                occasions.append(occasion)
                occasion = None
            if not d["_large"]:
                continue

            s, options = d["_sens"], d["options"]
            choisie = max(options, key=lambda o: o["note"])
            vers_la_surface = choisie["option"] in ("passe_sol", "passe_lobee", "centre") and surface(*uv(choisie["point"], s))
            d["_centre"] = vers_la_surface
            nom = tranche(d["_u"])
            c["decisions"] += 1
            c[nom] += 1
            c[nom + "_" + ("centre" if vers_la_surface else d["choix"])] += 1
            c["choix_" + ("vers_la_surface" if vers_la_surface else d["choix"])] += 1
            # Un partenaire de champ dans la surface, lu dans la trame du pas (le gardien : le numéro de l'en-tête, 1).
            trame = trames.get(d["pas"])
            dans = 0
            if trame:
                for j in trame["joueurs"][d["equipe"]]:
                    if j["numero"] != d["numero"] and j["numero"] != 1 and surface(*uv(j["position"], s)):
                        dans += 1
            c["avec_partenaire"] += dans > 0
            centre = next((o for o in options if o["option"] == "centre"), None)
            if dans > 0:
                c["avec_partenaire_" + ("vers_la_surface" if vers_la_surface else d["choix"])] += 1
                c["avec_partenaire_centre_note"] += centre is not None
            if centre is None:
                continue
            attente = next(o for o in options if o["option"] == "temporisation")
            c["centre_note"] += 1
            c["centre_meilleur"] += choisie is centre
            c["centre_note_choix_" + ("vers_la_surface" if vers_la_surface else d["choix"])] += 1
            c["centre_sous_l_attente"] += centre["note_sans_bruit"] < attente["note_sans_bruit"]
            c["composante_" + str(centre.get("composante"))] += 1
            ecarts["centre_note"].append(centre["note_sans_bruit"])
            ecarts["centre_p"].append(centre["p"])
            ecarts["centre_q"].append(centre.get("q", 0.0))
            ecarts["attente_note"].append(attente["note_sans_bruit"])
            ecarts["choisie_note"].append(choisie["note_sans_bruit"])
            lobee = next((o for o in options if o["option"] == "passe_lobee" and o.get("cible") == centre.get("centre_vers")), None)
            if lobee is not None:
                c["meme_cible"] += 1
                c["meme_cible_lobee_au_dessus"] += lobee["note_sans_bruit"] > centre["note_sans_bruit"]
                ecarts["lobee_note"].append(lobee["note_sans_bruit"])
                ecarts["lobee_p"].append(lobee["p"])
                ecarts["lobee_q"].append(lobee.get("q", 0.0))
        if occasion:
            occasions.append(occasion)
        for o in occasions:
            dernier = o[-1]
            if not dernier["_large"]:
                fins["sortie de la zone balle au pied"] += 1
            elif dernier["_centre"]:
                fins["ballon vers la surface (un centre)"] += 1
            else:
                fins[dernier["choix"]] += 1
            durees.append((dernier["pas"] - o[0]["pas"]) / 10.0)
            longueurs.append(len(o))

    matchs = len(notes)
    par = 2.0 * matchs
    n = c["decisions"]
    print()
    print(f"== Pourquoi l'option « centre » n'est pas retenue : {matchs} match(s), {n} décisions du joueur large ({n / par:.0f} par équipe et par match) ==")
    for _, nom in TRANCHES:
        k = c[nom]
        choix = sorted(((cle[len(nom) + 1:], v) for cle, v in c.items() if cle.startswith(nom + "_")), key=lambda x: -x[1])
        print(f"  {nom} : {k} décisions ({100 * k / n if n else 0:.0f} %)" + (" ; " + ", ".join(f"{g} {v}" for g, v in choix) if choix else "") + ".")
    print(f"Ce qu'il choisit : attendre (temporisation) {part(c['choix_temporisation'], n)} ; un ballon vers la surface {part(c['choix_vers_la_surface'], n)} ; "
          f"l'option « centre » du moteur {part(c['centre_meilleur'], n)}.")
    a = c["avec_partenaire"]
    print(f"Un partenaire de champ dans la surface : {part(a, n)} des décisions. Alors : option « centre » notée {part(c['avec_partenaire_centre_note'], a)} ; "
          f"il attend {part(c['avec_partenaire_temporisation'], a)} ; il envoie le ballon dans la surface {part(c['avec_partenaire_vers_la_surface'], a)}.")
    k = c["centre_note"]
    print(f"Option « centre » notée : {k} décisions. Elle est la meilleure : {part(c['centre_meilleur'], k)} ; elle vaut moins que l'attente : "
          f"{part(c['centre_sous_l_attente'], k)}.")
    print(f"  médianes : centre, note {mediane(ecarts['centre_note'], 4)}, réussite {mediane(ecarts['centre_p'])}, valeur Q {mediane(ecarts['centre_q'], 4)} ; "
          f"attente, note {mediane(ecarts['attente_note'], 4)} ; option retenue, note {mediane(ecarts['choisie_note'], 4)}.")
    composantes = ", ".join(f"{cle[len('composante_'):]} {v}" for cle, v in sorted(c.items()) if cle.startswith("composante_"))
    print(f"  ce que vaut le centre (composante de Q) : {composantes}.")
    m = c["meme_cible"]
    print(f"  passe lobée notée vers le MÊME partenaire : {m} décisions ; la lobée est au-dessus du centre : {part(c['meme_cible_lobee_au_dessus'], m)} ; "
          f"médianes de la lobée : note {mediane(ecarts['lobee_note'], 4)}, réussite {mediane(ecarts['lobee_p'])}, valeur Q {mediane(ecarts['lobee_q'], 4)}.")
    total = sum(fins.values())
    print(f"Occasions de centrer (suites de décisions du même porteur dans la zone) : {total} ({total / par:.0f} par équipe et par match ; réel, un club : 74) ; "
          f"durée moyenne {statistics.mean(durees) if durees else 0:.1f} s, {statistics.mean(longueurs) if longueurs else 0:.1f} décisions.")
    print(f"  elles finissent par un ballon vers la surface : {part(fins['ballon vers la surface (un centre)'], total)} ; réel (fiche 14, fait 1, un club) : 31 %.")
    print("  les fins : " + ", ".join(f"{g} {v}" for g, v in sorted(fins.items(), key=lambda x: -x[1])) + ".")


# ---------------------------------------------------------------------------------------------- partie 3 : le balayage

def lire_le_balayage(chemin):
    par_configuration = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in csv.DictReader(f, delimiter=";"):
            if ligne.get("erreur"):
                continue
            par_configuration.setdefault(ligne["configuration"], []).append(ligne)
    print(f"== {chemin} : moyennes par équipe et par match ==")
    for nom, lignes in sorted(par_configuration.items(), key=lambda x: len(x[0])):
        if "centres_du_jeu" not in lignes[0]:
            print("Ce fichier a été écrit avant le lot 22 : il n'a pas les colonnes des centres du jeu. Relance le balayage.")
            return 1
        lignes.sort(key=lambda x: int(x["graine"]))

        def total(cle):
            return sum(float(x[cle] or 0) for x in lignes)

        def moyenne(cle):
            return total(cle) / len(lignes) / 2

        def trois(prefixe):
            a, c, x = total(prefixe + "aile"), total(prefixe + "couloir"), total(prefixe + "axe")
            n = a + c + x
            return f"aile {part(int(a), int(n))}, couloirs intérieurs {part(int(c), int(n))}, axe {part(int(x), int(n))}"

        def par_graine(cle):
            return ", ".join(f"{float(x[cle] or 0):.0f}" for x in lignes)

        court = "AVEC R223" if "r223-centres-de-l-ailier" in nom.split("+") else "SANS R223"
        print()
        print(f"Configuration : {court} ({len(lignes)} match(s), graines {', '.join(x['graine'] for x in lignes)} ; nom complet : {nom})")
        print(f"  Centres du jeu (lignes « centre », hors corner et coup franc) : {moyenne('centres_du_jeu'):.1f} ; reçus : "
              f"{part(int(total('centres_du_jeu_recus')), int(total('centres_du_jeu')))} ; à ras de terre : {moyenne('centres_du_jeu_au_sol'):.1f} ; "
              f"tous les centres (corners et coups francs compris) : {moyenne('centres'):.1f}.")
        print(f"  Passes lobées de l'aile du tiers offensif arrivées dans la surface (des centres écrits « passe ») : {moyenne('passes_lobees_aile_vers_surface'):.1f}.")
        print(f"  Corners : {moyenne('corners'):.2f} ; tirs : {moyenne('tirs'):.1f} (cadrés {moyenne('tirs_cadres'):.1f}) ; buts : {moyenne('buts'):.2f} ; "
              f"penaltys : {moyenne('penaltys'):.2f} ; touches : {moyenne('touches'):.1f}.")
        print(f"  Passes : {moyenne('passes'):.0f} (reçues : {part(int(total('passes_recues')), int(total('passes')))}) ; passes et centres : "
              f"{moyenne('passes') + moyenne('centres'):.0f}.")
        print(f"  Par graine, total du match : centres du jeu {par_graine('centres_du_jeu')} ; tirs {par_graine('tirs')} ; buts {par_graine('buts')} ; "
              f"corners {par_graine('corners')} ; penaltys {par_graine('penaltys')}.")
        print(f"  Passes qui ARRIVENT dans le tiers offensif (les centres n'y sont pas) : {trois('passes_t3off_')}.")
        print(f"  Actions de ballon PARTIES du tiers offensif (centres compris) : {trois('actions_off_')}.")
        print(f"  Actions de ballon PARTIES du milieu de terrain : {trois('actions_mil_')}.")
    print()
    print("Réel : 16 centres (24 à 29 % réussis), 5 corners, 11 à 12 tirs, 1,3 but, 0,15 penalty, 429 passes (83 % réussies) ; actions du dernier tiers : "
          "aile 54 %, couloirs 22 %, axe 24 % ; actions du milieu de terrain : aile 46 %.")
    return 0


def main():
    arguments = sys.argv[1:]
    if "--balayage" in arguments:
        i = arguments.index("--balayage")
        if i + 1 >= len(arguments):
            print("ERREUR : --balayage veut le chemin du fichier écrit par « ./simu balayage ».")
            return 1
        return lire_le_balayage(arguments[i + 1])
    notes = []
    if "--notes" in arguments:
        i = arguments.index("--notes")
        notes = arguments[i + 1:]
        arguments = arguments[:i]
    journaux = arguments
    if not journaux:
        print(__doc__)
        return 1
    if notes and len(notes) != len(journaux):
        print("ERREUR : --notes veut autant de fichiers de notes que de journaux, dans le même ordre.")
        return 1
    c, fonds = compter(journaux)
    afficher(c, fonds, len(journaux))
    if notes:
        diagnostiquer(journaux, notes)
    return 0


if __name__ == "__main__":
    sys.exit(main())

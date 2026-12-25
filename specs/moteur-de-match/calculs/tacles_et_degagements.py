#!/usr/bin/env python3
"""Lot 25 (R227, le dégagement de première ; R228, les tacles mesurés) : combien de tacles, et que fait le défenseur
qui reçoit un centre dans sa surface ?

PARTIE 1, sur le journal d'un match (un journal par graine ; ils s'additionnent) :
  TACLES. Les duels au sol nés d'un tacle (ligne « duel », sorte « sol », déclencheur « tacle » ou « tacle_et_dribble »),
  par équipe et par match : tentés, gagnés (intervalle à 95 %, Wilson), fautes, tacles en retard sifflés (R226). Puis
  d'où ils sont lancés : de face, de côté ou de dos (l'angle de R83, relu dans les trames : direction de course du
  porteur si elle dépasse 0,5 m/s, sinon direction du but adverse), et la part gagnée de chaque cas.
  CENTRES DU JEU (ligne « centre », ni corner ni coup franc). Ceux qu'un défenseur de champ contrôle du pied dans sa
  surface : la distance de l'attaquant de champ le plus proche au pas du contrôle, et ce que le défenseur fait ensuite.
  DÉGAGEMENTS DE PREMIÈRE (R227) : une ligne « degagement » frappée dans sa surface au pas qui suit le contrôle du même
  joueur. Où finit le ballon : corner, touche, six mètres, repris par la défense, repris par l'attaque. Et la graine
  et la minute de chacun, pour le regarder.
  CORNERS : d'où vient chacun (le dernier geste du défenseur avant la sortie).

PARTIE 2, avec --balayage (le fichier écrit par « ./simu balayage --plan lot-25 --graines 1-4 --nom lot-25 ») : une
ligne par configuration (« SANS LE LOT 25 », « AVEC LE LOT 25 »), moyennes par équipe et par match, avec le détail graine
par graine : corners, tirs, buts, penaltys, tacles, fautes, jaunes, centres du jeu et part reçue, passes, touches.

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/tacles_et_degagements.py jeu/sorties/matchs/match-1.journal.jsonl
    python3 specs/moteur-de-match/calculs/tacles_et_degagements.py --balayage jeu/sorties/balayage/lot-25.csv
"""
import csv
import json
import math
import statistics
import sys
from collections import Counter

LONGUEUR = 105.0
SURFACE_PROFONDEUR = 16.5
SURFACE_DEMI_LARGEUR = 20.16
SUITE_MAX = 100          # pas (10 secondes) : au-delà, le ballon n'est plus « la suite » du dégagement
VITESSE_DIRECTION = 0.5  # « duel_sol.vitesse_direction »
COS_FACE = 0.5           # cos 60° (« duel_sol.angle_face »)
COS_DOS = -0.5           # cos 120° (« duel_sol.angle_dos »)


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
        return "aucun"
    bas, haut = wilson(k, n)
    return f"{k} sur {n}, {100 * k / n:.0f} % [{100 * bas:.0f} ; {100 * haut:.0f}]"


def minute(pas):
    s = pas // 10
    return f"{s // 60:02d}:{s % 60:02d}"


def lire(chemin):
    """Rend la graine, les événements dans l'ordre, et les lignes de trame par pas (texte, lues à la demande)."""
    graine, evenements, trames = None, [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame"'):
                debut = ligne.index('"pas":') + 6
                trames[int(ligne[debut:ligne.index(',', debut)])] = ligne
            elif ligne.startswith('{"type":"evenement"'):
                evenements.append(json.loads(ligne))
            elif ligne.startswith('{"type":"entete"'):
                graine = json.loads(ligne)["graine"]
    return graine, evenements, trames


def place(trames, pas, equipe, numero):
    ligne = trames.get(pas)
    if ligne is None:
        return None
    for j in json.loads(ligne)["joueurs"][equipe]:
        if j["numero"] == numero:
            return j["position"]
    return None


def adversaire_le_plus_proche(trames, pas, equipe, position):
    """La distance de l'adversaire de champ (numéro autre que 1) le plus proche de « position », au pas donné."""
    ligne = trames.get(pas)
    if ligne is None:
        return None
    autre = "B" if equipe == "A" else "A"
    plus_pres = None
    for j in json.loads(ligne)["joueurs"][autre]:
        if j["numero"] == 1:
            continue
        d = math.hypot(j["position"][0] - position[0], j["position"][1] - position[1])
        if plus_pres is None or d < plus_pres:
            plus_pres = d
    return plus_pres


def dans_sa_surface(sens, equipe, position):
    u = sens[equipe] * position[0] + LONGUEUR / 2
    return u <= SURFACE_PROFONDEUR and abs(position[1]) <= SURFACE_DEMI_LARGEUR


def angle_du_tacle(trames, sens, pas, equipe_porteur, porteur, defenseur):
    """« face », « cote » ou « dos » : l'angle de R83, relu sur les deux trames d'avant le duel."""
    equipe_defenseur = "B" if equipe_porteur == "A" else "A"
    p0, p1 = place(trames, pas - 2, equipe_porteur, porteur), place(trames, pas - 1, equipe_porteur, porteur)
    d1 = place(trames, pas - 1, equipe_defenseur, defenseur)
    if p0 is None or p1 is None or d1 is None:
        return None
    vx, vy = (p1[0] - p0[0]) * 10, (p1[1] - p0[1]) * 10
    if math.hypot(vx, vy) > VITESSE_DIRECTION:
        jx, jy = vx, vy
    else:
        jx, jy = sens[equipe_porteur] * LONGUEUR / 2 - p1[0], -p1[1]
    wx, wy = d1[0] - p1[0], d1[1] - p1[1]
    normes = math.hypot(jx, jy) * math.hypot(wx, wy)
    if normes == 0:
        return "cote"
    cosinus = (jx * wx + jy * wy) / normes
    return "face" if cosinus >= COS_FACE else "cote" if cosinus >= COS_DOS else "dos"


def fin_du_degagement(e, morts):
    """Ce que devient le ballon dégagé : sorti (touche, corner, six mètres, lus sur la ligne « ballon_mort » du pas de fin) ou repris."""
    if e.get("issue") == "sortie":
        mort = morts.get(e.get("pas_fin"))
        if mort is None:
            return "sorti"
        if mort["issue"] == "touche":
            return "touche"
        if mort["issue"] == "sortie_de_but":
            return "corner" if mort.get("equipe_remise") != e["equipe"] else "six mètres"
        return mort["issue"]
    touche = e.get("touche_par")
    if not touche:
        return "encore libre"
    return "repris par la défense" if touche["equipe"] == e["equipe"] else "repris par l'attaque"


def analyser(chemin, t):
    graine, evenements, trames = lire(chemin)
    t["matchs"] += 1
    # Une frappe est écrite quand son issue est connue : les lignes ne sont pas rangées par pas. On les range.
    evenements.sort(key=lambda e: e["pas"])
    morts = {e["pas"]: e for e in evenements if e["genre"] == "ballon_mort"}
    controles = {(e["pas"], e["equipe"], e["joueur"]): e for e in evenements if e["genre"] == "controle" and e["issue"] == "reussi"}
    gestes = {}
    for e in evenements:
        if e["genre"] in ("passe", "degagement", "conduite", "tir", "centre", "duel") and e.get("joueur") is not None:
            gestes.setdefault((e["equipe"], e["joueur"]), []).append(e)
    sens = {"A": 1, "B": -1}
    dernier_geste_defensif = None
    origine_de_la_sortie = "sans geste lu"
    for e in evenements:
        g, pas = e["genre"], e["pas"]
        if g == "debut_de_periode":
            sens = e["sens"]
        elif g == "duel" and e.get("sorte") == "sol" and e.get("declencheur") in ("tacle", "tacle_et_dribble"):
            t["tacles"] += 1
            if e.get("en_retard"):
                t["tacles_en_retard"] += 1
                continue
            issue = e["issue"]
            t["tacles_" + issue] += 1
            equipe_porteur = e["equipe"] if issue != "ballon_gagne" else ("B" if e["equipe"] == "A" else "A")
            angle = angle_du_tacle(trames, sens, pas, equipe_porteur, e["porteur"], e["defenseur"])
            if angle is not None:
                t["angle_" + angle] += 1
                if issue == "ballon_gagne":
                    t["angle_" + angle + "_gagne"] += 1
        elif g == "centre" and e.get("remise") == "non":
            t["centres"] += 1
            touche = e.get("touche_par")
            if touche and touche["equipe"] != e["equipe"] and touche["numero"] != 1:
                c = controles.get((e.get("pas_fin"), touche["equipe"], touche["numero"]))
                if c is not None and dans_sa_surface(sens, c["equipe"], c["position"]):
                    t["centres_controles_surface"] += 1
                    d = adversaire_le_plus_proche(trames, c["pas"], c["equipe"], c["position"])
                    if d is not None:
                        t["distances"].append(d)
                    suivant = next((s for s in gestes.get((c["equipe"], c["joueur"]), []) if s["pas"] > c["pas"]), None)
                    if suivant is not None:
                        nom = "dégagement de première" if suivant["genre"] == "degagement" and suivant["pas"] == c["pas"] + 1 else suivant["genre"]
                        t["apres_centre"][nom] += 1
        elif g == "degagement":
            if (pas - 1, e["equipe"], e["joueur"]) in controles and e["joueur"] != 1 and dans_sa_surface(sens, e["equipe"], e["position"]):
                t["premieres"] += 1
                fin = fin_du_degagement(e, morts)
                t["fins"][fin] += 1
                t["a_regarder"].append(f"graine {graine}, {minute(pas)} (pas {pas}) : le n° {e['joueur']} de {e['equipe']} dégage de première : {fin}")
        if g in ("tete", "degagement", "arret", "controle") or (g == "tir" and e.get("issue") == "contre"):
            nom = {"tete": "tête", "degagement": "dégagement", "arret": "arrêt", "controle": "contrôle", "tir": "tir contré"}[g]
            if g == "degagement" and (pas - 1, e["equipe"], e["joueur"]) in controles:
                nom = "dégagement de première"
            dernier_geste_defensif = (nom, e.get("issue"), pas, e["equipe"])
        if g == "ballon_mort" and e.get("issue") == "sortie_de_but":
            # La sortie derrière la ligne de but : on retient le dernier geste de l'équipe du dernier toucheur ; la remise dira si c'est un corner.
            origine_de_la_sortie = "sans geste lu"
            if dernier_geste_defensif and dernier_geste_defensif[3] == e["equipe"] and pas - dernier_geste_defensif[2] <= SUITE_MAX:
                origine_de_la_sortie = dernier_geste_defensif[0] + (" repoussé" if dernier_geste_defensif[1] == "repousse" else "")
        if g == "remise_en_jeu" and e.get("sorte") == "corner":
            t["corners"] += 1
            t["corners_par_origine"][origine_de_la_sortie] += 1
            t["a_regarder_corners"].append(f"graine {graine}, {minute(pas)} (pas {pas}) : corner, après : {origine_de_la_sortie}")


def journaux(chemins):
    t = Counter()
    t["distances"], t["apres_centre"], t["fins"], t["a_regarder"], t["corners_par_origine"], t["a_regarder_corners"] = [], Counter(), Counter(), [], Counter(), []
    for chemin in chemins:
        analyser(chemin, t)
    n = 2 * t["matchs"]

    def pe(k):
        return f"{k / n:.2f} par équipe et par match"

    print(f"{t['matchs']} match(s) lu(s).")
    print("TACLES")
    print(f"  Tentés : {t['tacles']}, {pe(t['tacles'])} (repère réel : 15 à 18 ; recherche/statistiques/03-duels-fautes-tacles.md).")
    a_l_heure = t['tacles'] - t['tacles_en_retard']
    print(f"  Dont tacles en retard sifflés (R226 : toujours une faute) : {t['tacles_en_retard']}, {pe(t['tacles_en_retard'])} ; tacles à l'heure : {a_l_heure}, {pe(a_l_heure)}.")
    print(f"  Gagnés, sur tous les tacles : {part(t['tacles_ballon_gagne'], t['tacles'])} (repère réel : environ 60 %) ; sur les tacles à l'heure : {part(t['tacles_ballon_gagne'], a_l_heure)}. Défenseur éliminé : {t['tacles_defenseur_elimine']}. Faute à l'heure : {t['tacles_faute']}.")
    for angle, nom in (("face", "de face"), ("cote", "de côté"), ("dos", "de dos")):
        k = t["angle_" + angle]
        print(f"  À l'heure, lancés {nom} : {k}, {pe(k)} ; gagnés : {part(t['angle_' + angle + '_gagne'], k)}.")
    print("CENTRES DU JEU")
    print(f"  Centres du jeu : {t['centres']}, {pe(t['centres'])}. Contrôlés du pied par un défenseur de champ dans sa surface : {part(t['centres_controles_surface'], t['centres'])}.")
    if t["distances"]:
        d = sorted(t["distances"])
        print(f"  Attaquant de champ le plus proche au pas du contrôle : médiane {statistics.median(d):.1f} m (de {d[0]:.1f} à {d[-1]:.1f}) ; "
              f"à 2 m ou moins : {part(sum(1 for x in d if x <= 2), len(d))} ; à 4 m ou moins : {part(sum(1 for x in d if x <= 4), len(d))} ; à 6 m ou moins : {part(sum(1 for x in d if x <= 6), len(d))}.")
    if t["apres_centre"]:
        print("  Ce que fait ensuite ce défenseur : " + " ; ".join(f"{nom} {k}" for nom, k in t["apres_centre"].most_common()) + ".")
    print("DÉGAGEMENTS DE PREMIÈRE (R227 : dans sa surface, au pas qui suit son contrôle)")
    print(f"  {t['premieres']}, {pe(t['premieres'])}.")
    if t["premieres"]:
        print("  Où finit le ballon : " + " ; ".join(f"{nom} {k}" for nom, k in t["fins"].most_common()) + ".")
    print(f"CORNERS : {t['corners']}, {pe(t['corners'])} (repère réel : 4,7 à 5,4).")
    if t["corners"]:
        print("  Dernier geste lu avant la sortie : " + " ; ".join(f"{nom} {k}" for nom, k in t["corners_par_origine"].most_common()) + ".")
    if t["a_regarder"] or t["a_regarder_corners"]:
        print("À REGARDER")
        for ligne in t["a_regarder"] + t["a_regarder_corners"]:
            print("  " + ligne)


def balayage(chemin):
    with open(chemin, encoding="utf-8") as f:
        lignes = [l for l in csv.DictReader(f, delimiter=";") if not l.get("erreur")]
    configurations = []
    for l in lignes:
        if l["configuration"] not in configurations:
            configurations.append(l["configuration"])
    for c in configurations:
        les = sorted((l for l in lignes if l["configuration"] == c), key=lambda l: int(l["graine"]))
        n = 2 * len(les)
        # Une configuration « reglages:… » (plan « calibrage ») ne nomme pas ses lots : on écrit son nom tel quel.
        if c.startswith("reglages:"):
            titre = "ESSAI DE RÉGLAGE (" + c[len("reglages:"):] + ")"
        else:
            seule = [nom for nom, cle in (("R227", "r227-degagement-de-premiere"), ("R228", "r228-tacles-mesures")) if cle in c]
            titre = "SANS LE LOT 25" if not seule else "AVEC LE LOT 25" if len(seule) == 2 else f"AVEC {seule[0]} SEULE"
            if "r217-tir-devie" in c:
                titre += ", AVEC R217"

        def somme(nom):
            return sum(int(l[nom]) for l in les if l.get(nom) not in (None, ""))

        def moyenne(nom):
            return somme(nom) / n

        def liste(nom):
            return ", ".join(l.get(nom) or "?" for l in les)

        print(f"{titre} : {len(les)} match(s), graines {les[0]['graine']} à {les[-1]['graine']}. Par équipe et par match :")
        print(f"  Corners : {moyenne('corners'):.2f} (repère réel : 4,7 à 5,4). Graine par graine (match entier) : {liste('corners')}.")
        print(f"  Tirs : {moyenne('tirs'):.1f} (cadrés {moyenne('tirs_cadres'):.1f}, contrés {moyenne('tirs_contres'):.1f}). Graine par graine : {liste('tirs')}.")
        print(f"  Buts : {moyenne('buts'):.2f}. Graine par graine : {liste('buts')}.")
        print(f"  Penaltys : {moyenne('penaltys'):.2f}. Graine par graine : {liste('penaltys')}.")
        # Les fichiers d'avant le lot 25 n'ont pas la colonne « tacles » : c'est alors les duels au sol moins les dribbles seuls (le même compte).
        def tacles_de(l):
            return int(l["tacles"]) if l.get("tacles") not in (None, "") else int(l["duels_sol"]) - int(l["dribbles"])

        tacles = [tacles_de(l) for l in les]
        avec_gagnes = [l for l in les if l.get("tacles_gagnes") not in (None, "")]
        gagnes = f" ; gagnés : {part(sum(int(l['tacles_gagnes']) for l in avec_gagnes), sum(tacles_de(l) for l in avec_gagnes))} (repère réel : environ 60 %)" if avec_gagnes else ""
        print(f"  Tacles tentés, tacles en retard sifflés compris : {sum(tacles) / n:.1f} (repère réel : 15 à 18){gagnes}. Graine par graine : {', '.join(str(k) for k in tacles)}.")
        print(f"  Fautes : {moyenne('fautes'):.2f} (repère réel : 11 à 13) ; jaunes : {moyenne('jaunes'):.2f} ; rouges : {moyenne('rouges'):.2f}. Graine par graine (fautes) : {liste('fautes')}.")
        print(f"  Centres du jeu : {moyenne('centres_du_jeu'):.1f} ; reçus : {part(somme('centres_du_jeu_recus'), somme('centres_du_jeu'))} (repère réel : 24 à 29 %).")
        if len(les) >= 8:
            # Par match (les deux équipes ensemble), avec l'intervalle à 95 % de la moyenne : 1,96 × écart-type / √n.
            def intervalle(valeurs):
                return f"{statistics.mean(valeurs):.2f} ± {1.96 * statistics.stdev(valeurs) / math.sqrt(len(valeurs)):.2f}"

            print("  Par match, avec l'intervalle à 95 % de la moyenne : corners " + intervalle([int(l['corners']) for l in les]) + " ; tirs " + intervalle([int(l['tirs']) for l in les])
                  + " ; buts " + intervalle([int(l['buts']) for l in les]) + " ; penaltys " + intervalle([int(l['penaltys']) for l in les])
                  + " ; fautes " + intervalle([int(l['fautes']) for l in les]) + " ; tacles " + intervalle(tacles) + ".")
        print(f"  Passes : {moyenne('passes'):.0f} (reçues : {100 * somme('passes_recues') / somme('passes'):.0f} %). Touches : {moyenne('touches'):.1f}. Dégagements : {moyenne('degagements'):.1f}. Hors-jeu : {moyenne('hors_jeu'):.2f}.")


def principal(arguments):
    if not arguments:
        print("ERREUR : il faut un journal, ou --balayage et un fichier. Exemple : python3 specs/moteur-de-match/calculs/tacles_et_degagements.py jeu/sorties/matchs/match-1.journal.jsonl")
        return 1
    if arguments[0] == "--balayage":
        if len(arguments) < 2:
            print("ERREUR : --balayage attend un fichier. Exemple : python3 specs/moteur-de-match/calculs/tacles_et_degagements.py --balayage jeu/sorties/balayage/lot-25.csv")
            return 1
        balayage(arguments[1])
        return 0
    journaux(arguments)
    return 0


if __name__ == "__main__":
    sys.exit(principal(sys.argv[1:]))

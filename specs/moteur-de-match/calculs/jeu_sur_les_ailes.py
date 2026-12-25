#!/usr/bin/env python3
"""R222 (lot 21, le jeu sur les ailes) : où se joue le ballon, par couloir, et pourquoi le porteur n'écarte pas.

PARTIE 1, sur un ou plusieurs journaux (un par graine ; ils s'additionnent), par équipe et par match :
  - les passes qui ARRIVENT dans le tiers offensif de l'équipe qui passe (les 35 derniers mètres vers le but qu'elle
    attaque), par couloir d'arrivée : aile (à plus de 20,2 m de l'axe), couloir intérieur (de 11,33 m à 20,2 m), axe ;
  - les ACTIONS de ballon (passes, centres, tirs, têtes, dégagements, duels, remises en jeu) rangées à leur place de
    DÉPART, dans le tiers offensif puis au milieu : c'est la façon de compter de la fiche
    recherche/statistiques/09-wyscout-ouvert-repartition-par-zone.md (réel : dernier tiers, aile 54 %, couloirs
    intérieurs 22 %, axe 24 % ; milieu de terrain, aile 46 %) ;
  - les passes, leur part reçue, les centres du moteur (option « centre »), les passes lobées parties de l'aile du tiers
    offensif et arrivées dans la surface (un « centre » au sens de Wyscout), les corners, les touches, les tirs, les buts.
Les parts sont données avec leur intervalle à 95 % (Wilson). Rien n'est jugé : des comptes.

PARTIE 2, avec --notes (le fichier des notes du porteur de la même graine, écrit par
« ./simu match --graine N --lots … --notes-du-porteur ») : pour chaque décision du porteur dans la moitié adverse et
chaque partenaire de champ placé dans un couloir (à plus de 20,2 m de l'axe, pas à plus de 10 m derrière le porteur) :
est-il libre, à quelle distance, la passe vers lui est-elle notée (donc vue), que vaut-elle face à l'option choisie.

PARTIE 3, avec --balayage (le fichier écrit par « ./simu balayage --plan lot-21 --graines 1-4 --nom r222-essai ») : les
mêmes comptes que la partie 1, lus dans les colonnes du fichier, une ligne par configuration (moyennes par équipe et par match).

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/jeu_sur_les_ailes.py jeu/sorties/matchs/match-1.journal.jsonl
    python3 specs/moteur-de-match/calculs/jeu_sur_les_ailes.py jeu/sorties/matchs/match-1.journal.jsonl --notes jeu/sorties/matchs/match-1.decisions.jsonl
    python3 specs/moteur-de-match/calculs/jeu_sur_les_ailes.py --balayage jeu/sorties/balayage/r222-essai.csv
"""
import csv
import json
import math
import statistics
import sys
from collections import Counter

AILE = 20.2          # mètres de l'axe : au-delà, l'aile (13,8 m de la touche, la zone de centre de la fiche tactique 14)
COULOIR = 68.0 / 6   # mètres de l'axe : au-delà, le couloir intérieur ; en deçà, l'axe (le tiers central de la largeur)
TIERS = 17.5         # mètres du centre : au-delà, vers le but attaqué, le tiers offensif
ACTIONS = ("passe", "centre", "tir", "tete", "degagement", "duel", "remise_en_jeu")


def wilson(k, n, z=1.96):
    if n == 0:
        return 0.0, 0.0
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    e = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return c - e, c + e


def part(k, n):
    if n == 0:
        return "aucune"
    bas, haut = wilson(k, n)
    return f"{100 * k / n:.0f} % [{100 * bas:.0f} ; {100 * haut:.0f}]"


def couloir(v):
    return "aile" if abs(v) > AILE else "couloir" if abs(v) > COULOIR else "axe"


def dans_la_surface(u, v):
    return u > 52.5 - 16.5 and abs(v) < 20.16


def lire_les_evenements(chemin):
    """Rend les événements du journal, chacun avec le sens de son équipe pour la période (1 : elle attaque vers les x positifs)."""
    sens, evenements = None, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"'):
                continue
            e = json.loads(ligne)
            if e["genre"] == "debut_de_periode":
                sens = e["sens"]
                continue
            if e.get("equipe") in ("A", "B") and sens is not None:
                e["_sens"] = sens[e["equipe"]]
            evenements.append(e)
    return evenements


def compter(journaux):
    c = Counter()
    for chemin in journaux:
        for e in lire_les_evenements(chemin):
            s, genre = e.get("_sens"), e["genre"]
            if genre == "but":
                c["buts"] += 1
            if s is None:
                continue
            if genre == "tir":
                c["tirs"] += 1
            elif genre == "centre":
                c["centres"] += 1
            elif genre == "remise_en_jeu":
                c["remise_" + str(e.get("sorte"))] += 1
            elif genre == "passe":
                c["passes"] += 1
                c["passes_recues"] += e["issue"] == "recue"
                a, d = e.get("arrivee"), e.get("position")
                if a:
                    if a[0] * s > TIERS:
                        c["arrivee_offensif"] += 1
                        c["arrivee_offensif_" + couloir(a[1])] += 1
                    elif abs(a[0]) <= TIERS:
                        c["arrivee_milieu"] += 1
                        c["arrivee_milieu_" + couloir(a[1])] += 1
                    if d and e.get("trajectoire") == "lobee" and d[0] * s > TIERS and abs(d[1]) > AILE and dans_la_surface(a[0] * s, a[1]):
                        c["lobees_aile_vers_surface"] += 1
            if genre in ACTIONS and e.get("position"):
                p = e["position"]
                if p[0] * s > TIERS:
                    c["action_offensif"] += 1
                    c["action_offensif_" + couloir(p[1])] += 1
                elif abs(p[0]) <= TIERS:
                    c["action_milieu"] += 1
                    c["action_milieu_" + couloir(p[1])] += 1
    return c


def afficher(c, matchs):
    par = 2.0 * matchs  # par équipe et par match
    print(f"== Jeu sur les ailes : {matchs} match(s), comptes par équipe et par match ==")
    print(f"Passes : {c['passes'] / par:.0f} (reçues : {part(c['passes_recues'], c['passes'])}) ; réel : 429, 83 % réussies.")
    print(f"Tirs : {c['tirs'] / par:.1f} ; buts : {c['buts'] / par:.2f} ; corners : {c['remise_corner'] / par:.2f} ; touches : {c['remise_touche'] / par:.1f} ; "
          f"penaltys : {c['remise_penalty'] / par:.2f}.")
    print(f"Centres du moteur (option « centre », corners compris) : {c['centres'] / par:.2f} ; passes lobées de l'aile du tiers offensif vers la surface : "
          f"{c['lobees_aile_vers_surface'] / par:.1f} ; réel : 16 centres.")
    for cle, titre, reel in (
            ("arrivee_offensif", "Passes qui ARRIVENT dans le tiers offensif", ""),
            ("arrivee_milieu", "Passes qui ARRIVENT au milieu de terrain", ""),
            ("action_offensif", "Actions de ballon PARTIES du tiers offensif", " ; réel : aile 54 %, couloirs 22 %, axe 24 %"),
            ("action_milieu", "Actions de ballon PARTIES du milieu de terrain", " ; réel : aile 46 %")):
        n = c[cle]
        print(f"{titre} : {n / par:.0f} ; aile {part(c[cle + '_aile'], n)}, couloirs intérieurs {part(c[cle + '_couloir'], n)}, "
              f"axe {part(c[cle + '_axe'], n)}{reel}.")


def diagnostiquer(journal, notes):
    decisions = []
    with open(notes, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("genre") == "decision" and d["cas"] == "jeu":
                decisions.append(d)
    utiles = {d["pas"] - 1 for d in decisions}
    trames, sens = {}, []
    with open(journal, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame"'):
                i = ligne.index('"pas":') + 6
                pas = int(ligne[i:ligne.index(",", i)])
                if pas in utiles:
                    trames[pas] = json.loads(ligne)
            elif '"genre":"debut_de_periode"' in ligne:
                e = json.loads(ligne)
                sens.append((e["pas"], e["sens"]))

    def sens_de(pas, equipe):
        s = None
        for p, ss in sens:
            if p <= pas:
                s = ss
        return s[equipe]

    n_decisions = avec = 0
    couples = []
    for d in decisions:
        equipe = d["equipe"]
        autre = "B" if equipe == "A" else "A"
        s = sens_de(d["pas"], equipe)
        t = trames.get(d["pas"] - 1)
        pu, pv = d["position"][0] * s, d["position"][1]
        if t is None or pu < 0:
            continue
        n_decisions += 1
        adversaires = [(j["position"][0] * s, j["position"][1]) for j in t["joueurs"][autre] if j["numero"] != 1]
        larges = [(j["numero"], j["position"][0] * s, j["position"][1]) for j in t["joueurs"][equipe]
                  if j["numero"] not in (1, d["numero"]) and abs(j["position"][1]) > AILE and j["position"][0] * s >= pu - 10]
        if not larges:
            continue
        avec += 1
        choisie = max(d["options"], key=lambda o: o["note"])
        for numero, u, v in larges:
            sol = next((o for o in d["options"] if o["option"] == "passe_sol" and o["cible"] == numero), None)
            lob = next((o for o in d["options"] if o["option"] == "passe_lobee" and o["cible"] == numero), None)
            couples.append({
                "libre": min(math.hypot(u - a[0], v - a[1]) for a in adversaires), "distance": math.hypot(u - pu, v - pv),
                "sol": sol, "lob": lob, "choisie": choisie,
                "servi": d["choix"] in ("passe_sol", "passe_lobee") and d["choix_cible"] == numero})
    print()
    print("== Pourquoi le porteur n'écarte pas (notes du porteur, moitié adverse, cas « jeu ») ==")
    print(f"Décisions : {n_decisions}, dont {avec} avec au moins un partenaire dans un couloir (à plus de {AILE} m de l'axe, pas à plus de 10 m derrière).")
    n = len(couples)
    if n == 0:
        return
    mediane = statistics.median
    print(f"Occasions (une par décision et par partenaire large) : {n}. Il est servi {sum(x['servi'] for x in couples)} fois.")
    print(f"  Est-il libre ? Adversaire le plus proche à {mediane([x['libre'] for x in couples]):.1f} m en médiane ; à 5 m ou plus : {part(sum(x['libre'] >= 5 for x in couples), n)}.")
    print(f"  Est-il à portée ? À {mediane([x['distance'] for x in couples]):.1f} m du porteur en médiane.")
    vus = [x for x in couples if x["sol"] is not None]
    print(f"  Est-il vu ? Aucune passe notée vers lui (ni au sol ni lobée) : {part(sum(x['sol'] is None and x['lob'] is None for x in couples), n)}.")
    if not vus:
        return
    print(f"  Quand la passe au sol est notée ({len(vus)} occasions), médianes, passe vers lui contre option choisie :")
    for nom, cle, chiffres in (("réussite crue p", "p", 2), ("valeur du lieu Q", "q", 4), ("note sans bruit", "note_sans_bruit", 4),
                               ("fermeture de la ligne", "fermeture", 2), ("longueur (m)", "longueur_m", 1)):
        lui = mediane([x["sol"].get(cle) or 0.0 for x in vus])
        choix = mediane([x["choisie"].get(cle) or 0.0 for x in vus])
        print(f"    {nom:<22} {lui:.{chiffres}f} contre {choix:.{chiffres}f}")
    proches = sum(x["choisie"]["note_sans_bruit"] - x["sol"]["note_sans_bruit"] < 0.002 for x in vus)
    print(f"    Sa note est à moins de 0,002 de celle de l'option choisie {proches} fois sur {len(vus)}.")


def lire_le_balayage(chemin):
    """Une ligne par configuration du fichier de balayage : les comptes de la partie 1, par équipe et par match."""
    par_configuration = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in csv.DictReader(f, delimiter=";"):
            if ligne.get("erreur"):
                continue
            par_configuration.setdefault(ligne["configuration"], []).append(ligne)
    print(f"== {chemin} : moyennes par équipe et par match ==")
    for nom, lignes in par_configuration.items():
        if any(cle not in lignes[0] for cle in ("passes_t3off_aile", "passes_recues", "actions_off_aile", "actions_mil_aile")):
            print("Ce fichier a été écrit avant le lot 21 : il n'a pas les colonnes des couloirs. Relance le balayage.")
            return

        def total(cle):
            return sum(float(x[cle] or 0) for x in lignes)

        def moyenne(cle):
            return total(cle) / len(lignes) / 2

        def trois(prefixe):
            a, c, x = total(prefixe + "aile"), total(prefixe + "couloir"), total(prefixe + "axe")
            n = a + c + x
            return f"aile {part(int(a), int(n))}, couloirs intérieurs {part(int(c), int(n))}, axe {part(int(x), int(n))}"

        court = "AVEC R222" if "r222-jeu-sur-les-ailes" in nom.split("+") else "SANS R222"
        print()
        print(f"Configuration : {court} ({len(lignes)} match(s) ; nom complet : {nom})")
        print(f"  Passes : {moyenne('passes'):.0f} (reçues : {part(int(total('passes_recues')), int(total('passes')))}) ; tirs : {moyenne('tirs'):.1f} "
              f"(cadrés {moyenne('tirs_cadres'):.1f}) ; buts : {moyenne('buts'):.2f} ; penaltys : {moyenne('penaltys'):.2f} ; corners : {moyenne('corners'):.2f} ; "
              f"touches : {moyenne('touches'):.1f}.")
        print(f"  Centres du moteur : {moyenne('centres'):.2f} ; passes lobées de l'aile du tiers offensif vers la surface : {moyenne('passes_lobees_aile_vers_surface'):.1f}.")
        print(f"  Passes qui ARRIVENT dans le tiers offensif : {trois('passes_t3off_')}.")
        print(f"  Actions de ballon PARTIES du tiers offensif : {trois('actions_off_')}.")
        print(f"  Actions de ballon PARTIES du milieu de terrain : {trois('actions_mil_')}.")
    print()
    print("Réel : 429 passes (83 % réussies), 11 à 12 tirs, 1,3 but, 0,15 penalty, 5 corners, 16 centres ; actions du dernier tiers : aile 54 %, "
          "couloirs 22 %, axe 24 % ; actions du milieu de terrain : aile 46 %.")


def main():
    arguments = sys.argv[1:]
    if "--balayage" in arguments:
        lire_le_balayage(arguments[arguments.index("--balayage") + 1])
        return
    notes = None
    if "--notes" in arguments:
        i = arguments.index("--notes")
        notes = arguments[i + 1]
        del arguments[i:i + 2]
    if not arguments:
        print(__doc__)
        sys.exit(1)
    afficher(compter(arguments), len(arguments))
    if notes:
        diagnostiquer(arguments[0], notes)


if __name__ == "__main__":
    main()

#!/usr/bin/env python3
"""Lot 51 : ce que devient le ballon quand un défenseur ou le gardien le touche près de sa ligne de but, dans les journaux du moteur.

Usage, depuis la racine du dépôt (un ou plusieurs journaux, ou un dossier de journaux match-N.journal.jsonl ; écrit aussi le CSV d'une ligne par contact si --csv) :
    python3 -I specs/moteur-de-match/calculs/contacts_du_defenseur_lot_51.py [--csv fichier.csv] journal1.jsonl [journal2.jsonl ...]

MÊME DÉFINITION QUE LE RÉEL (`contacts_du_defenseur_wyscout_lot_51.py`, sortie `lot-51-contacts-du-defenseur-wyscout.txt`) :
un CONTACT est le premier toucher d'un joueur de l'équipe qui défend (gardien compris) sur un ballon joué par l'autre équipe, à 16,8 m ou moins de la ligne de but (le x de
16 sur 100 du réel : 16 x 1,05 = 16,8 m). Les contacts du journal :
  - un événement « arret » (gardien : « capte » ou « repousse ») ;
  - un tir « contre » (contre_par : un joueur de l'autre équipe que le tireur) : instant pas_fin ;
  - une passe, un centre ou un dégagement dont touche_par est un joueur de l'autre équipe (issues « contree » ou « interceptee ») : instant pas_fin. La nature du geste du défenseur :
    « tête » (un événement « tete » du même joueur à l'instant du contact), « dégagement du pied » (un événement « degagement » du même joueur), sinon « toucher du pied ».
Le contact est à lui-même exclu. La CHAÎNE du défenseur : ses gestes dans les 5 pas (0,5 s) qui suivent (il contrôle puis dégage, passe ou tire) font partie du contact. L'ISSUE : le premier événement du journal après la
fin de cette chaîne (contrôle, passe, centre, tir, tête, dégagement, arrêt, duel, conduite d'un autre joueur, ou sortie du ballon) : si c'est un « ballon_mort » (sortie de but ou touche), le ballon sort et la remise qui suit dit « corner », « six mètres »
ou « touche » ; sinon « le jeu continue ». LA SORTIE DU BALLON APRÈS LE CONTACT : vitesse du ballon (écart des positions des trames aux pas tc+1 et tc+3, divisé par 0,2 s) et angle avec la perpendiculaire à la ligne
de but (0 : droit devant, 90 : le long de la ligne, 180 : droit vers la ligne de but).
Rien n'est jugé : ce sont des repères à comparer au réel.
"""
import csv
import json
import math
import sys
from collections import Counter, defaultdict

LIMITE = 16.8
CHAINE = 5  # pas : 0,5 s, la durée où le geste d'un défenseur qui contrôle puis dégage fait encore partie de son contact
GESTES = ("controle", "passe", "centre", "tir", "tete", "degagement", "arret", "duel", "conduite", "ballon_mort")
MOYEN = {"tir": "tir", "centre": "centre", "passe": "autre passe", "degagement": "autre"}


def lire(chemin):
    ev, tr = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            e = json.loads(ligne)
            if e.get("type") == "evenement":
                ev.append(e)
            elif e.get("type") == "trame":
                tr[e["pas"]] = e["ballon"]["position"]
    return ev, tr


def lire_les_joueurs(chemin, pas_utiles):
    """Les positions des joueurs aux seuls pas demandés (deuxième lecture du journal : les trames pèsent 60 Mo)."""
    res = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"trame"' not in ligne[:20] and '"type": "trame"' not in ligne[:20]:
                continue
            t = json.loads(ligne)
            if t["pas"] in pas_utiles:
                res[t["pas"]] = {(eq, j["numero"]): j["position"] for eq, l in t["joueurs"].items() for j in l}
    return res


def instant(e):
    # le toucher d'un geste de ballon (passe, centre, tir, dégagement, conduite) a lieu à sa fin ; les autres événements ont lieu à leur pas
    if e["genre"] in ("passe", "centre", "tir", "degagement", "conduite"):
        return e.get("pas_fin", e["pas"])
    return e["pas"]


def analyser(chemin, rangees):
    ev, tr = lire(chemin)
    graine = int(chemin.split("match-")[-1].split(".")[0])
    gestes = sorted((e for e in ev if e["genre"] in GESTES), key=instant)
    remises = sorted((e for e in ev if e["genre"] == "remise_en_jeu"), key=lambda e: e["pas"])
    contacts = []
    controles = {}
    for e in ev:
        if e["genre"] == "arret":
            contacts.append((e["pas"], e["equipe"], e["joueur"], "arrêt " + ("capté" if e["issue"] == "capte" else "repoussé"), "tir", tuple(e["position"]), e))
        elif e["genre"] == "tir" and e.get("contre_par") and e["contre_par"]["equipe"] != e["equipe"]:
            c = e["contre_par"]
            contacts.append((e.get("pas_fin", e["pas"]), c["equipe"], c["numero"], "tir contré", "tir", None, e))
        elif e["genre"] in ("passe", "centre", "degagement") and e.get("touche_par") and e["touche_par"]["equipe"] != e["equipe"] and e["issue"] in ("contree", "interceptee"):
            c = e["touche_par"]
            tc = e.get("pas_fin", e["pas"])
            nature = "toucher du pied"
            for g in ev:
                if g["equipe"] == c["equipe"] and g.get("joueur") == c["numero"] and tc <= g["pas"] <= tc + CHAINE:
                    if g["genre"] == "tete":
                        nature = "tête"
                        break
                    if g["genre"] == "degagement":
                        nature = "dégagement du pied"
            moyen = "corner tiré" if e.get("remise") == "corner" else MOYEN[e["genre"]]
            contacts.append((tc, c["equipe"], c["numero"], nature, moyen, tuple(e["arrivee"]) if e.get("arrivee") else None, e))
            controle = next((g["issue"] for g in ev if g["genre"] == "controle" and g["pas"] == tc and g["equipe"] == c["equipe"] and g["joueur"] == c["numero"]), "")
            controles[(tc, c["equipe"], c["numero"])] = controle
    utiles = set()
    for tc, *_ in contacts:
        utiles.update((tc - 1, tc + 1))
    joueurs = lire_les_joueurs(chemin, utiles)
    for tc, equipe, numero, nature, moyen, pos, source in contacts:
        b = tr.get(tc)
        if b is None:
            continue
        if pos is None:
            pos = tuple(b)
        # le ballon est joué par l'équipe qui n'a pas le contact ; il est près de la ligne de but qu'elle défend si 52,5 − |x| <= 16,8
        if 52.5 - abs(pos[0]) > LIMITE:
            continue
        sens = 1.0 if pos[0] > 0 else -1.0  # vers la ligne de but
        # issue : le premier événement après l'instant du contact (hors le joueur du contact au même pas)
        # la CHAÎNE du défenseur : ses propres gestes dans les CHAINE pas qui suivent le contact (il contrôle puis dégage, passe...) ne comptent pas comme « le jeu continue » ;
        # la chaîne finit au dernier instant de ces gestes ; l'issue est le premier événement d'un autre joueur, ou une sortie du ballon, à partir de là
        fin_chaine = tc
        for g in gestes:
            if g["equipe"] == equipe and g.get("joueur") == numero and g["genre"] != "ballon_mort" and tc <= g["pas"] <= tc + CHAINE and g is not source:
                fin_chaine = max(fin_chaine, instant(g))
        suivant = None
        for g in gestes:
            t = instant(g)
            if g is source or t < fin_chaine:
                continue
            if g["genre"] != "ballon_mort" and (t == fin_chaine or (g["equipe"] == equipe and g.get("joueur") == numero and g["pas"] <= tc + CHAINE)):
                continue
            suivant = g
            break
        issue = "le jeu continue"
        sortie = None
        if suivant is not None and suivant["genre"] == "ballon_mort" and suivant.get("issue") in ("sortie_de_but", "touche"):
            sortie = suivant
            if suivant["issue"] == "touche":
                issue = "touche"
            else:
                r = next((x for x in remises if x["pas"] >= suivant["pas"]), None)
                issue = {"corner": "corner", "six_metres": "six mètres"}.get(r.get("sorte") if r else None, "sortie (autre)")
        # le ballon juste après le contact
        p1, p3 = tr.get(tc + 1), tr.get(tc + 3)
        vitesse = angle = None
        if p1 is not None and p3 is not None:
            dx, dy = p3[0] - p1[0], p3[1] - p1[1]
            vitesse = math.hypot(dx, dy) / 0.2
            if vitesse > 0.5:
                # vers la ligne de but : composante x signée par sens ; 0 degré = droit devant (loin de la ligne)
                angle = math.degrees(math.atan2(abs(dy), -sens * dx))
        # la vitesse du défenseur vers la ligne de but qu'il défend (positive : il recule vers son but), lue sur les trames des pas tc − 1 et tc + 1
        vers_la_ligne = None
        a, c = joueurs.get(tc - 1, {}).get((equipe, numero)), joueurs.get(tc + 1, {}).get((equipe, numero))
        if a is not None and c is not None:
            vers_la_ligne = sens * (c[0] - a[0]) / 0.2
        rangees.append({"graine": graine, "pas": tc, "equipe": equipe, "joueur": numero, "nature": nature, "moyen": moyen, "x": round(pos[0], 2), "y": round(pos[1], 2),
                        "issue": issue, "controle": controles.get((tc, equipe, numero), ""), "recule": None if vers_la_ligne is None else round(vers_la_ligne, 2), "vitesse": None if vitesse is None else round(vitesse, 2), "angle": None if angle is None else round(angle, 1)})
    return len(ev)


def mediane(v):
    v = sorted(v)
    return v[len(v) // 2] if v else float("nan")


def main(arguments):
    sortie_csv = None
    if arguments and arguments[0] == "--csv":
        sortie_csv = arguments[1]
        arguments = arguments[2:]
    rangees = []
    for c in arguments:
        analyser(c, rangees)
    graines = len({r["graine"] for r in rangees})
    equipes_matchs = 2 * len(arguments)
    print("%d journaux (%d équipes-matchs) ; contacts du défenseur ou du gardien à %.1f m ou moins de la ligne de but : %d (%.2f par équipe et par match)" % (len(arguments), equipes_matchs, LIMITE, len(rangees), len(rangees) / equipes_matchs))
    print("\n| Contact | Joué par l'attaquant | n | par équipe et par match | corner | touche | six mètres | le jeu continue | vitesse après (médiane, m/s) | angle (quartiles) |")
    print("|---|---|---|---|---|---|---|---|---|---|")
    clef = lambda r: (r["nature"], r["moyen"])
    groupes = defaultdict(list)
    for r in rangees:
        groupes[clef(r)].append(r)
    for (nature, moyen), l in sorted(groupes.items(), key=lambda kv: (kv[0][0], -len(kv[1]))):
        n = len(l)
        pct = lambda i: "%.1f %% (%d)" % (100.0 * sum(1 for r in l if r["issue"] == i) / n, sum(1 for r in l if r["issue"] == i))
        v = [r["vitesse"] for r in l if r["vitesse"] is not None]
        a = sorted(r["angle"] for r in l if r["angle"] is not None)
        q = "%.0f ; %.0f ; %.0f" % (a[len(a) // 4], a[len(a) // 2], a[3 * len(a) // 4]) if a else "-"
        print("| %s | %s | %d | %.3f | %s | %s | %s | %s | %.1f | %s |" % (nature, moyen, n, n / equipes_matchs, pct("corner"), pct("touche"), pct("six mètres"), pct("le jeu continue"), mediane(v), q))
    print("\nPar nature seule :")
    for nature in sorted({r["nature"] for r in rangees}):
        l = [r for r in rangees if r["nature"] == nature]
        n = len(l)
        k = sum(1 for r in l if r["issue"] == "corner")
        print("  %-22s %4d contacts (%.3f par équipe et par match) ; corner %d (%.1f %%) ; touche %d ; six mètres %d ; continue %d" % (
            nature, n, n / equipes_matchs, k, 100.0 * k / n, sum(1 for r in l if r["issue"] == "touche"), sum(1 for r in l if r["issue"] == "six mètres"), sum(1 for r in l if r["issue"] == "le jeu continue")))
    # La même table dans les classes du réel (Wyscout : « Touch », « Clearance », « Save attempt ») : la tête et le dégagement du pied sont des dégagements, le tir contré est un toucher.
    classe = {"arrêt capté": "arrêt du gardien", "arrêt repoussé": "arrêt du gardien", "tir contré": "toucher", "toucher du pied": "toucher", "dégagement du pied": "dégagement", "tête": "dégagement"}
    print("\nDans les classes du réel (le tir contré compte comme un toucher, la tête et le dégagement du pied comme des dégagements ; le « corner tiré » est classé à part, le réel le compte dans « autre ») :")
    for moyen in ("tir", "centre", "autre passe", "corner tiré", "autre"):
        for cl in ("arrêt du gardien", "dégagement", "toucher"):
            l = [r for r in rangees if r["moyen"] == moyen and classe[r["nature"]] == cl]
            if not l:
                continue
            n = len(l)
            pct = lambda i: "%.1f %% (%d)" % (100.0 * sum(1 for r in l if r["issue"] == i) / n, sum(1 for r in l if r["issue"] == i))
            print("  après %-11s ; %-17s : %4d contacts (%.3f par équipe et par match) ; corner %s ; touche %s ; le jeu continue %s" % (moyen, cl, n, n / equipes_matchs, pct("corner"), pct("touche"), pct("le jeu continue")))
    # Le défenseur qui recule (« dos au but ») : sa vitesse vers la ligne de but qu'il défend, lue sur les trames, est de 1 m/s ou plus (RECULE) ; sinon il est immobile ou avance (NON)
    print("\nLe défenseur qui recule vers sa ligne de but à 1 m/s ou plus au moment du contact (vitesse lue sur les trames aux pas tc − 1 et tc + 1) :")
    for nature in ("tir contré", "toucher du pied", "dégagement du pied", "tête", "arrêt repoussé", "arrêt capté"):
        l = [r for r in rangees if r["nature"] == nature and r["recule"] is not None]
        if not l:
            continue
        rec = [r for r in l if r["recule"] >= 1.0]
        non = [r for r in l if r["recule"] < 1.0]
        vit = sorted(r["recule"] for r in l)
        print("  %-20s %4d contacts ; recule : %3d (%.1f %%) dont %d corners ; ne recule pas : %3d dont %d corners ; vitesse vers la ligne : quartiles %.2f ; %.2f ; %.2f m/s" % (
            nature, len(l), len(rec), 100.0 * len(rec) / len(l), sum(1 for r in rec if r["issue"] == "corner"), len(non), sum(1 for r in non if r["issue"] == "corner"), vit[len(vit) // 4], vit[len(vit) // 2], vit[3 * len(vit) // 4]))
    rates = [r for r in rangees if r["controle"] == "rate"]
    print("  contrôles ratés d'un défenseur sur une passe ou un centre adverse (toucher du pied) : %d (%.2f par équipe et par match) ; ils reculent à 1 m/s ou plus : %d ; ballon après : vitesse médiane %.1f m/s ; corners : %d" % (
        len(rates), len(rates) / equipes_matchs, sum(1 for r in rates if r["recule"] is not None and r["recule"] >= 1.0), mediane([r["vitesse"] for r in rates if r["vitesse"] is not None]), sum(1 for r in rates if r["issue"] == "corner")))
    k = sum(1 for r in rangees if r["issue"] == "corner")
    print("\nCorners donnés par ces contacts : %d (%.3f par équipe et par match)" % (k, k / equipes_matchs))
    if sortie_csv:
        with open(sortie_csv, "w", newline="", encoding="utf-8") as f:
            w = csv.DictWriter(f, fieldnames=list(rangees[0].keys()))
            w.writeheader()
            w.writerows(rangees)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))

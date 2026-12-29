#!/usr/bin/env python3
"""Lot 51. Les minutes à regarder dans un match (une graine) joué avec R272 et R273 : le premier endroit où le match diffère de F, et ce que deviennent les ballons repoussés par le gardien.

Usage (depuis la racine du dépôt) :
    python3 -I specs/moteur-de-match/calculs/minutes_a_regarder_lot_51.py <journal de F> <journal de F + R272 + R273>

Les journaux sont ceux de `./simu match --graine N --lots ...` (avec et sans les clés r272-arret-devie-par-la-main et r273-corps-en-mouvement). Sortie : (1) le premier pas où les positions de
la balle ou des joueurs diffèrent, avec l'événement qui précède dans chaque journal ; (2) pour chaque journal, les arrêts repoussés du gardien : heure (pas ÷ 10, mm:ss,d), gardien, direction du ballon
juste après (vitesse lue sur les trames des pas p + 1 et p + 3) et ce qui suit (corner, six mètres, touche, ou le jeu continue) ; (3) les corners de chaque journal. Aucun jugement.
"""
import json
import math
import sys


def heure(pas):
    s = pas / 10.0
    return "%d:%04.1f" % (int(s // 60), s % 60)


def lire(chemin):
    ev, tr = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            e = json.loads(ligne)
            if e.get("type") == "evenement":
                ev.append(e)
            elif e.get("type") == "trame":
                tr[e["pas"]] = (tuple(e["ballon"]["position"]), tuple((eq, j["numero"], tuple(j["position"])) for eq in ("A", "B") for j in e["joueurs"][eq]))
    return ev, tr


def premier_pas_different(ta, tb):
    for p in sorted(set(ta) & set(tb)):
        if ta[p] != tb[p]:
            return p
    return None


def arrets(ev, tr):
    remises = [e for e in ev if e["genre"] == "remise_en_jeu"]
    sortie = []
    for e in ev:
        if e["genre"] != "arret" or e["issue"] != "repousse":
            continue
        p = e["pas"]
        a, c = tr.get(p + 1), tr.get(p + 3)
        direction = vitesse = None
        if a and c:
            dx, dy = (c[0][0] - a[0][0]) / 0.2, (c[0][1] - a[0][1]) / 0.2
            vitesse = math.hypot(dx, dy)
            direction = (dx, dy)
        suivant = next((g for g in sorted(ev, key=lambda g: g["pas"]) if g["pas"] > p and g["genre"] in ("ballon_mort", "controle", "tir", "passe", "tete", "degagement", "arret", "conduite")), None)
        issue = "le jeu continue"
        if suivant is not None and suivant["genre"] == "ballon_mort":
            r = next((x for x in remises if x["pas"] >= suivant["pas"]), None)
            issue = {"corner": "corner", "six_metres": "six mètres", "touche": "touche"}.get(r.get("sorte") if r else None, suivant.get("issue", "sortie"))
        sortie.append((p, e["equipe"], e["joueur"], direction, vitesse, issue))
    return sortie


def corners(ev):
    remises = {e["pas"]: e for e in ev if e["genre"] == "remise_en_jeu" and e.get("sorte") == "corner"}
    return sorted(remises)


def main(base, deux):
    ea, ta = lire(base)
    eb, tb = lire(deux)
    p = premier_pas_different(ta, tb)
    if p is None:
        print("les deux matchs sont identiques")
        return 0
    print("(1) PREMIER PAS OÙ LES DEUX MATCHS DIFFÈRENT : pas %d, %s" % (p, heure(p)))
    for nom, ev in (("F", ea), ("F + R272 + R273", eb)):
        avant = [e for e in ev if e["pas"] <= p and e["genre"] not in ("phase", "possession", "anticipation")]
        if avant:
            e = avant[-1]
            print("   %s : dernier événement jusque-là : pas %d, %s, %s%s, issue %s" % (nom, e["pas"], e["genre"], e.get("equipe", ""), e.get("joueur", ""), e.get("issue")))
    for nom, ev, tr in (("F", ea, ta), ("F + R272 + R273", eb, tb)):
        liste = arrets(ev, tr)
        print("\n(2) %s : %d arrêts repoussés" % (nom, len(liste)))
        for (pas, eq, num, d, v, issue) in liste:
            if d is None:
                print("   %s (pas %d) : gardien %s%d, issue : %s" % (heure(pas), pas, eq, num, issue))
            else:
                print("   %s (pas %d) : gardien %s%d, ballon à %.1f m/s dans la direction (%.2f ; %.2f), issue : %s" % (heure(pas), pas, eq, num, v, d[0] / max(v, 1e-9), d[1] / max(v, 1e-9), issue))
        print("   (3) corners : %d ; %s" % (len(corners(ev)), ", ".join(heure(c) for c in corners(ev))))
    return 0


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1], sys.argv[2]))

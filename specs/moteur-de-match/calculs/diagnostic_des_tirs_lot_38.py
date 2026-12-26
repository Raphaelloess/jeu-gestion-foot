#!/usr/bin/env python3
"""Lot 38 : pourquoi le moteur tire trop de 11 à 18 m ? Mesure sur journaux, une ligne par tir (aucune cible).

Usage :
  python3 -I specs/moteur-de-match/calculs/diagnostic_des_tirs_lot_38.py extraire sortie.csv journal1.jsonl [journal2.jsonl ...]
  python3 -I specs/moteur-de-match/calculs/diagnostic_des_tirs_lot_38.py resume sortie.csv

Colonnes ajoutées à ce que lit `tirs_en_trop_lot_37.py` (même lecture des trames, même définition du sens d'attaque) :
- ligne_min : plus petite distance, entre le ballon du tir (segments entre les trames de la frappe à la fin du tir) et un joueur de champ
  (tireur exclu, gardiens exclus), lue sur la trame d'après chaque segment ; « de qui » : adversaire ou coéquipier ;
- ligne_min_adv : la même, adversaires seulement ; haut : hauteur du ballon à ce moment ;
- ferme_03, ferme_05 : adversaires de champ qui, partant de leur place à la trame de la décision, atteignent à 7 m/s en 0,3 s (0,5 s)
  le cercle de 1 m autour du tireur (distance au tireur - 1 m <= 7 x t) ;
- recept_tir : pas écoulés entre la fin de la dernière passe reçue par le tireur et la frappe (vide : pas de passe) ;
- balle_au_tireur : pas écoulés depuis qu'il tient le ballon (dernier « controle » ou « possession » à son nom avant la frappe).
Le journal écrit un tir au pas de sa frappe ; l'état où le tireur décide est la trame du pas d'avant (la photo d'un pas montre l'état APRÈS).
"""
import csv
import importlib.util
import math
import os
import sys

import numpy as np

ICI = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("tirs_en_trop_lot_37", os.path.join(ICI, "tirs_en_trop_lot_37.py"))
base = importlib.util.module_from_spec(spec)
spec.loader.exec_module(base)

BANDES = [("moins de 11 m", 0, 11), ("11 a 18 m", 11, 18), ("18 a 25 m", 18, 25), ("25 m et plus", 25, 999)]
CHAMPS = ["journal", "graine", "pas", "pas_fin", "equipe", "joueur", "issue", "contre", "dist", "surface", "partie", "origine", "repli",
          "ligne_min", "ligne_min_de", "ligne_min_adv", "ligne_haut", "def_proche", "ferme_03", "ferme_05", "recept_tir", "passe_tir", "balle_au_tireur"]


def extraire(chemins, sortie):
    lignes = []
    for chemin in chemins:
        m = base.Match(chemin)
        nom = chemin.rsplit("/", 1)[-1]
        ev = m.evenements
        passes = [e for e in ev if e["genre"] in ("passe", "centre") and e.get("remise") == "non"]
        for t in [e for e in ev if e["genre"] == "tir"]:
            if t.get("sorte") == "penalty":
                continue
            eq = t["equipe"]
            P = t["pas"]
            Pf = t["pas_fin"]
            sens = m.sens_de(eq, P)
            x, y = t["position"]
            moi = 0 if eq == "A" else 1
            autre = 1 - moi
            tr = max(P - 1, 0)
            # ligne du tir : plus petite distance à un joueur de champ, tireur exclu
            meilleur, de_qui, haut, meilleur_adv = 99.0, "", 0.0, 99.0
            for k in range(max(P - 1, 0), min(Pf, len(m.balle) - 1)):
                a, b = m.balle[k, :2], m.balle[k + 1, :2]
                for e_i in (0, 1):
                    for j in range(1, 11):
                        if e_i == moi and j == t["joueur"] - 1:
                            continue
                        q = m.joueurs[k + 1, e_i, j, :]
                        d = base.dist_point_segment(q, a, b)
                        if d < meilleur:
                            meilleur, de_qui, haut = d, ("adv" if e_i == autre else "coeq"), float(m.balle[k + 1, 2])
                        if e_i == autre and d < meilleur_adv:
                            meilleur_adv = d
            adv = m.adversaires(tr, eq)
            dd = np.hypot(adv[:, 0] - x, adv[:, 1] - y)
            ferme_03 = int(np.sum(dd - 1.0 <= 7.0 * 0.3))
            ferme_05 = int(np.sum(dd - 1.0 <= 7.0 * 0.5))
            recues = [p for p in passes if p["equipe"] == eq and p["issue"] == "recue" and p.get("vise") == t["joueur"] and p["pas_fin"] <= P]
            recues.sort(key=lambda p: p["pas_fin"])
            recept = ""
            passe_tir = ""
            if recues and P - recues[-1]["pas_fin"] <= 100:
                recept = P - recues[-1]["pas_fin"]
                passe_tir = P - recues[-1]["pas"]
            # depuis combien de pas le tireur tient-il le ballon ?
            tenu = ""
            for e in reversed([e for e in ev if e["pas"] <= P and e["genre"] in ("controle", "possession") and e.get("joueur") == t["joueur"] and e.get("equipe") == eq]):
                tenu = P - e["pas"]
                break
            lignes.append({
                "journal": nom, "graine": m.graine, "pas": P, "pas_fin": Pf, "equipe": eq, "joueur": t["joueur"], "issue": t["issue"],
                "contre": 0 if t.get("contre_par") is None else 1, "dist": round(math.hypot(x - sens * 52.5, y), 1),
                "surface": int(base.dans_la_surface(x * sens, y)), "partie": t.get("partie", "pied"), "origine": "",
                "repli": t.get("repli", ""), "ligne_min": round(meilleur, 2), "ligne_min_de": de_qui, "ligne_min_adv": round(meilleur_adv, 2),
                "ligne_haut": round(haut, 2), "def_proche": round(float(np.min(dd)), 2), "ferme_03": ferme_03, "ferme_05": ferme_05,
                "recept_tir": recept, "passe_tir": passe_tir, "balle_au_tireur": tenu,
            })
        print(f"{nom} : fait", file=sys.stderr)
    with open(sortie, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=CHAMPS)
        w.writeheader()
        w.writerows(lignes)


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = p + z * z / (2 * n)
    r = z * (p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5
    return (100 * (c - r) / d, 100 * (c + r) / d)


def resume(chemin):
    lignes = list(csv.DictReader(open(chemin, encoding="utf-8")))
    graines = {(l["journal"]) for l in lignes}
    equipes_matchs = 2 * len(graines)
    print(f"{len(lignes)} tirs (hors penaltys), {len(graines)} matchs, {len(lignes) / equipes_matchs:.2f} par equipe et par match")
    for nom, lo, hi in BANDES:
        s = [l for l in lignes if lo <= float(l["dist"]) < hi]
        n = len(s)
        if n == 0:
            continue
        k = sum(int(l["contre"]) for l in s)
        a, b = wilson(k, n)
        print(f"\n== {nom} : {n} tirs ({n / equipes_matchs:.2f} par equipe et par match), contres {k} ({100 * k / n:.1f} % [{a:.1f} ; {b:.1f}])")
        nc = [l for l in s if not int(l["contre"])]
        for lib, f in (("non contres dont l'adversaire passe a <= 0,5 m de la ligne", lambda l: float(l["ligne_min_adv"]) <= 0.5),
                       ("non contres dont l'adversaire passe de 0,5 a 1 m", lambda l: 0.5 < float(l["ligne_min_adv"]) <= 1.0),
                       ("non contres dont l'adversaire passe de 1 a 2 m", lambda l: 1.0 < float(l["ligne_min_adv"]) <= 2.0)):
            c = sum(1 for l in nc if f(l))
            print(f"   {lib} : {c} sur {len(nc)}")
        for lib, cle in (("adversaire pouvant fermer le tireur en 0,3 s (>= 1)", "ferme_03"), ("... en 0,5 s (>= 1)", "ferme_05")):
            c = sum(1 for l in s if int(l[cle]) >= 1)
            a, b = wilson(c, n)
            print(f"   {lib} : {c} sur {n} ({100 * c / n:.0f} % [{a:.0f} ; {b:.0f}])")
        r = sorted(int(l["recept_tir"]) for l in s if l["recept_tir"] != "")
        if r:
            print(f"   apres une passe recue ({len(r)}) : pas entre la reception et la frappe, mediane {r[len(r) // 2]} ; <= 2 pas {sum(v <= 2 for v in r)} ; <= 5 pas {sum(v <= 5 for v in r)} ; > 10 pas {sum(v > 10 for v in r)}")
        pt = sorted(int(l["passe_tir"]) for l in s if l["passe_tir"] != "")
        if pt:
            print(f"   debut de la passe -> frappe ({len(pt)}) : mediane {pt[len(pt) // 2] / 10:.2f} s ; <= 1 s {sum(v <= 10 for v in pt)} ({100 * sum(v <= 10 for v in pt) / len(pt):.0f} %) ; <= 1,5 s {sum(v <= 15 for v in pt)} ({100 * sum(v <= 15 for v in pt) / len(pt):.0f} %)")
        bt = sorted(int(l["balle_au_tireur"]) for l in s if l["balle_au_tireur"] != "")
        if bt:
            print(f"   ballon tenu avant la frappe ({len(bt)}) : mediane {bt[len(bt) // 2]} pas ; <= 3 pas {sum(v <= 3 for v in bt)} ; <= 5 pas {sum(v <= 5 for v in bt)}")


if __name__ == "__main__":
    if len(sys.argv) >= 4 and sys.argv[1] == "extraire":
        extraire(sys.argv[3:], sys.argv[2])
    elif len(sys.argv) == 3 and sys.argv[1] == "resume":
        resume(sys.argv[2])
    else:
        print(__doc__)

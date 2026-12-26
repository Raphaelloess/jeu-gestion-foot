#!/usr/bin/env python3
"""Lot 37 : d'où viennent les tirs en trop quand R246 est allumée ? (mesure sur journaux, aucune cible)

Usage :
  python3 -I specs/moteur-de-match/calculs/tirs_en_trop_lot_37.py extraire tirs.csv passes.csv journal1.jsonl [journal2.jsonl ...]
      tirs.csv   : une ligne par tir (hors penalty), lue sur les trames
      passes.csv : une ligne par passe ou centre du jeu (remise « non »), avec « frolee » : un adversaire de champ est passé à
                   moins de 1 m du ballon pendant son vol et la passe a pourtant été reçue (le contact manqué de R246)
  python3 -I specs/moteur-de-match/calculs/tirs_en_trop_lot_37.py resume tirs.csv passes.csv
      les tableaux du lot 37 (comptes, intervalles de Wilson à 95 %)

Lecture (la photo d'un pas montre l'état APRÈS le pas ; le journal écrit un événement à sa fin, pas à son début) : un tir frappé
au pas P est lu sur la trame P-1, l'état où le tireur décide. Le sens d'attaque vient des lignes « debut_de_periode »
(jamais un pas fixe). Défenseur de champ = joueur adverse de numéro 2 à 11 (le 1 est le gardien dans toutes les équipes du jeu).

Définitions (chacune se lit dans la fonction du même nom) :
- couloir : triangle tireur - poteau gauche - poteau droit (même définition que `jeu/src/Mesures/DefenseDesTirs.cs`) ;
- derrière le ballon : défenseurs de champ plus près de leur ligne de but que le tireur ;
- pression : distance du défenseur de champ le plus proche du tireur ;
- chaîne : les passes et centres de l'équipe depuis la dernière prise de ballon (événement « possession » de l'équipe) ;
- frôlée : voir plus haut ; le ballon est pris entre deux trames, la distance est celle d'un point au segment parcouru.
"""
import csv
import json
import math
import sys
from collections import defaultdict

import numpy as np

DEMI_LONGUEUR = 52.5
POTEAU = 3.66
SURFACE_PROFONDEUR = 16.5
SURFACE_DEMI_LARGEUR = 20.16
RAYON_CONTACT = 1.0   # controle.rayon

CHAMPS_TIRS = ["journal", "graine", "pas", "equipe", "joueur", "issue", "contre", "repli", "dist", "surface", "partie", "p_estime", "x", "y",
               "def_couloir", "def_couloir_1s", "def_derriere", "def_proche", "def_proche_2m", "def_proche_5m", "att_zone",
               "garde_x", "dist_gardien",
               "origine", "delai_depuis_reception", "nb_passes", "chaine_frolee", "passe_dist_avant", "passe_gain",
               "passe_depart_x", "passe_depart_y", "passe_u0", "passe_u1", "delai_passe_tir", "passe_tiers", "passe_trajectoire", "passe_passeur", "pas_possession",
               "duree_possession_s", "def_derriere_a_la_passe", "def_proche_a_la_reception"]
CHAMPS_PASSES = ["journal", "graine", "pas", "equipe", "genre", "joueur", "vise", "issue", "traj", "dist", "gain", "tiers",
                 "x0", "y0", "x1", "y1", "u0", "u1", "entre_surface", "dans_surface", "frolee", "frolee_dist", "def_proche_receveur",
                 "def_derriere", "tir_suivant"]


def dans_triangle(p, a, b, c):
    def signe(p1, p2, p3):
        return (p1[0] - p3[0]) * (p2[1] - p3[1]) - (p2[0] - p3[0]) * (p1[1] - p3[1])
    d1, d2, d3 = signe(p, a, b), signe(p, b, c), signe(p, c, a)
    return not ((d1 < 0 or d2 < 0 or d3 < 0) and (d1 > 0 or d2 > 0 or d3 > 0))


def dist_point_segment(p, a, b):
    ax, ay = a
    bx, by = b
    dx, dy = bx - ax, by - ay
    n = dx * dx + dy * dy
    t = 0.0 if n == 0 else max(0.0, min(1.0, ((p[0] - ax) * dx + (p[1] - ay) * dy) / n))
    return math.hypot(p[0] - (ax + t * dx), p[1] - (ay + t * dy))


class Match:
    """Un journal lu : événements (liste) et trames (tableaux : ballon [T,3], joueurs [T,2,11,2], 0 = A, 1 = B)."""

    def __init__(self, chemin):
        self.chemin = chemin
        self.evenements = []
        balles, joueurs = [], []
        self.graine = None
        self.sens = []   # (pas, {A: s, B: s})
        with open(chemin, encoding="utf-8") as f:
            for ligne in f:
                if ligne.startswith('{"type":"trame"'):
                    t = json.loads(ligne)
                    b = t["ballon"]["position"]
                    balles.append((b[0], b[1], t["ballon"]["hauteur"]))
                    # un joueur expulsé n'est plus dans la trame : sa place, par numéro, est posée très loin (jamais « proche »)
                    tr = []
                    for e in ("A", "B"):
                        ligne_e = [[9999.0, 9999.0] for _ in range(11)]
                        for j in t["joueurs"][e]:
                            ligne_e[j["numero"] - 1] = j["position"]
                        tr.append(ligne_e)
                    joueurs.append(tr)
                elif ligne.startswith('{"type":"evenement"'):
                    e = json.loads(ligne)
                    self.evenements.append(e)
                    if e["genre"] == "debut_de_periode":
                        self.sens.append((e["pas"], {k: float(v) for k, v in e["sens"].items()}))
                elif ligne.startswith('{"type":"entete"'):
                    self.graine = json.loads(ligne)["graine"]
        self.balle = np.array(balles)
        self.joueurs = np.array(joueurs)

    def sens_de(self, equipe, pas):
        s = self.sens[0][1][equipe]
        for p, d in self.sens:
            if p <= pas:
                s = d[equipe]
        return s

    def adversaires(self, trame, equipe):
        """Positions (x, y) des 10 joueurs de champ adverses à la trame, numéros 2 à 11."""
        autre = 1 if equipe == "A" else 0
        return self.joueurs[trame, autre, 1:, :]

    def gardien_adverse(self, trame, equipe):
        autre = 1 if equipe == "A" else 0
        return self.joueurs[trame, autre, 0, :]

    def coequipiers(self, trame, equipe):
        mien = 0 if equipe == "A" else 1
        return self.joueurs[trame, mien, :, :]


def tiers_de(u):
    return "1 défensif" if u < -DEMI_LONGUEUR / 3.0 else ("3 offensif" if u > DEMI_LONGUEUR / 3.0 else "2 médian")


def dans_la_surface(u, y):
    return u >= DEMI_LONGUEUR - SURFACE_PROFONDEUR and abs(y) <= SURFACE_DEMI_LARGEUR


def frolee(m, pas0, pas_fin, equipe):
    """(vrai/faux, distance minimale) : un adversaire de champ passe-t-il à moins de RAYON_CONTACT du ballon entre les trames pas0 et
    pas_fin - 1 (la trame du pas du contact exclue : si un contact a eu lieu il a donné « interceptee »), la reçue seulement."""
    meilleur = 99.0
    fin = min(pas_fin, len(m.balle))
    for k in range(max(pas0, 0), fin):
        a = m.balle[k, :2]
        b = m.balle[k + 1, :2] if k + 1 < len(m.balle) else a
        adv = m.adversaires(k + 1 if k + 1 < len(m.balle) else k, equipe)
        for q in adv:
            d = dist_point_segment(q, a, b)
            if d < meilleur:
                meilleur = d
    return meilleur <= RAYON_CONTACT, meilleur


def extraire(chemins, tirs_csv, passes_csv):
    lignes_tirs, lignes_passes = [], []
    for chemin in chemins:
        m = Match(chemin)
        nom = chemin.rsplit("/", 1)[-1]
        ev = m.evenements
        # passes et centres du jeu, par équipe, dans l'ordre ; prises de ballon
        passes = [e for e in ev if e["genre"] in ("passe", "centre") and e.get("remise") == "non"]
        prises = defaultdict(list)    # équipe -> pas des prises de ballon
        for e in ev:
            if e["genre"] == "possession" and e["equipe"] is not None:
                prises[e["equipe"]].append(e["pas"])
        tirs = [e for e in ev if e["genre"] == "tir"]
        tirs_par_pas = defaultdict(list)
        for t in tirs:
            tirs_par_pas[t["equipe"]].append(t["pas"])
        # ---- passes
        info_passes = {}
        for e in passes:
            equipe = e["equipe"]
            sens = m.sens_de(equipe, e["pas"])
            x0, y0 = e["position"]
            x1, y1 = e["point_vise"]
            u0, u1 = x0 * sens, x1 * sens
            fr, fd = (False, 99.0)
            if e["issue"] == "recue" and e.get("trajectoire") == "sol":
                fr, fd = frolee(m, e["pas"] - 1, e["pas_fin"], equipe)
            tr = max(e["pas"] - 1, 0)
            adv = m.adversaires(tr, equipe)
            derriere = int(np.sum(adv[:, 0] * sens > x0 * sens))
            vise = e.get("vise")
            dpr = ""
            if vise is not None and e["issue"] == "recue":
                fin = min(e["pas_fin"], len(m.balle) - 1)
                autre = m.adversaires(fin, equipe)
                rec = m.coequipiers(fin, equipe)[vise - 1]
                dpr = round(float(np.min(np.hypot(autre[:, 0] - rec[0], autre[:, 1] - rec[1]))), 2)
            suivant = ""
            ligne = {
                "journal": nom, "graine": m.graine, "pas": e["pas"], "equipe": equipe, "genre": e["genre"], "joueur": e["joueur"],
                "vise": vise if vise is not None else "", "issue": e["issue"], "traj": e.get("trajectoire", ""),
                "dist": round(math.hypot(x1 - x0, y1 - y0), 1), "gain": round(u1 - u0, 1), "tiers": tiers_de(u0),
                "x0": round(x0, 1), "y0": round(y0, 1), "x1": round(x1, 1), "y1": round(y1, 1),
                "u0": round(u0, 1), "u1": round(u1, 1), "entre_surface": int((not dans_la_surface(u0, y0)) and dans_la_surface(u1, y1)),
                "dans_surface": int(dans_la_surface(u1, y1)), "frolee": int(fr), "frolee_dist": round(fd, 2) if fr else "",
                "def_proche_receveur": dpr, "def_derriere": derriere, "tir_suivant": suivant,
            }
            info_passes[(e["pas"], e["equipe"], e["joueur"])] = ligne
            lignes_passes.append(ligne)
        # ---- tirs
        for t in tirs:
            if t.get("sorte") == "penalty":
                pass
            equipe = t["equipe"]
            P = t["pas"]
            sens = m.sens_de(equipe, P)
            x, y = t["position"]
            u = x * sens
            tr = max(P - 1, 0)
            adv = m.adversaires(tr, equipe)
            but = (sens * DEMI_LONGUEUR, 0.0)
            a, b = (but[0], -POTEAU), (but[0], POTEAU)
            couloir = sum(1 for q in adv if dans_triangle(q, (x, y), a, b))
            tr1 = max(P - 11, 0)
            adv1 = m.adversaires(tr1, equipe)
            xy1 = m.joueurs[tr1, 0 if equipe == "A" else 1, t["joueur"] - 1, :]
            couloir_1s = sum(1 for q in adv1 if dans_triangle(q, (xy1[0], xy1[1]), a, b))
            derriere = int(np.sum(adv[:, 0] * sens > x * sens))
            dd = np.hypot(adv[:, 0] - x, adv[:, 1] - y)
            att = m.coequipiers(tr, equipe)[1:]
            att_zone = int(np.sum(np.hypot(att[:, 0] - but[0], att[:, 1]) <= 25.0)) - (1 if math.hypot(x - but[0], y) <= 25.0 else 0)
            g = m.gardien_adverse(tr, equipe)
            # dernière passe reçue par le tireur, dans la chaîne
            debut_chaine = 0
            for p in prises[equipe]:
                if p <= P:
                    debut_chaine = p
            chaine = [e for e in passes if e["equipe"] == equipe and debut_chaine <= e["pas"] and e["pas_fin"] <= P]
            chaine.sort(key=lambda e: e["pas"])
            derniere = None
            for e in reversed(chaine):
                if e["issue"] == "recue" and e.get("vise") == t["joueur"]:
                    derniere = e
                break
            nb_frolees = sum(1 for e in chaine if info_passes[(e["pas"], e["equipe"], e["joueur"])]["frolee"])
            dist_but = math.hypot(x - but[0], y)
            origine = "autre"
            delai = ""
            lp = {}
            if derniere is not None:
                lp = info_passes[(derniere["pas"], derniere["equipe"], derniere["joueur"])]
                origine = "centre" if derniere["genre"] == "centre" else "passe"
                delai = round((P - derniere["pas_fin"]) / 10.0, 1)
            else:
                # pas de passe vers ce tireur : prise de ballon, conduite, remise en jeu ?
                pr = [e for e in ev if e["genre"] == "possession" and e["equipe"] == equipe and e["pas"] == debut_chaine]
                origine = ("prise_" + str(pr[0]["issue"])) if pr else "autre"
                rj = [e for e in ev if e["genre"] == "remise_en_jeu" and e["equipe"] == equipe and 0 <= P - e["pas"] <= 60]
                if rj:
                    origine = "remise_" + rj[-1]["sorte"]
            dpr_rec = ""
            if derniere is not None:
                dpr_rec = lp.get("def_proche_receveur", "")
            lignes_tirs.append({
                "journal": nom, "graine": m.graine, "pas": P, "equipe": equipe, "joueur": t["joueur"], "issue": t["issue"],
                "contre": 0 if t.get("contre_par") is None else 1, "repli": t.get("repli", ""), "dist": round(dist_but, 1),
                "surface": int(dans_la_surface(u, y)), "partie": t.get("partie", "pied"), "p_estime": t.get("p_estime", ""),
                "x": round(x, 1), "y": round(y, 1), "def_couloir": couloir, "def_couloir_1s": couloir_1s, "def_derriere": derriere,
                "def_proche": round(float(np.min(dd)), 2), "def_proche_2m": int(np.sum(dd <= 2.0)), "def_proche_5m": int(np.sum(dd <= 5.0)),
                "att_zone": att_zone, "garde_x": round(float(g[0] * sens), 1), "dist_gardien": round(math.hypot(g[0] - x, g[1] - y), 1),
                "origine": origine, "delai_depuis_reception": delai, "nb_passes": len(chaine), "chaine_frolee": nb_frolees,
                "passe_dist_avant": lp.get("dist", ""), "passe_gain": lp.get("gain", ""), "passe_depart_x": lp.get("x0", ""),
                "passe_depart_y": lp.get("y0", ""), "passe_u0": lp.get("u0", ""), "passe_u1": lp.get("u1", ""),
                "delai_passe_tir": round((P - derniere["pas"]) / 10.0, 1) if derniere is not None else "", "passe_tiers": lp.get("tiers", ""), "passe_trajectoire": lp.get("traj", ""),
                "passe_passeur": lp.get("joueur", ""), "pas_possession": debut_chaine,
                "duree_possession_s": round((P - debut_chaine) / 10.0, 1),
                "def_derriere_a_la_passe": lp.get("def_derriere", ""), "def_proche_a_la_reception": dpr_rec,
            })
        # quelle passe a précédé un tir (même équipe, tireur = receveur, reçue, tir dans les 10 s)
        print(f"{nom} : {len(tirs)} tirs, {len(passes)} passes/centres", file=sys.stderr)
    with open(tirs_csv, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=CHAMPS_TIRS)
        w.writeheader()
        w.writerows(lignes_tirs)
    with open(passes_csv, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=CHAMPS_PASSES)
        w.writeheader()
        w.writerows(lignes_passes)


if __name__ == "__main__":
    if len(sys.argv) >= 5 and sys.argv[1] == "extraire":
        extraire(sys.argv[4:], sys.argv[2], sys.argv[3])
    else:
        print(__doc__)

#!/usr/bin/env python3
"""Lot 46 : l'exécution d'une passe du moteur : la dispersion d'arrivée (erreur de visée, en degrés puis en mètres à la distance de la
passe) selon la distance, la direction, la trajectoire, la pression sur le passeur, la vitesse du passeur et du receveur ; le contrôle
du receveur (rate-t-il ?) ; ce que deviennent les passes (reçue, interceptée, contrée, sortie...). Aucune cible : des lectures.

Usage, depuis la racine du dépôt :
  python3 -I specs/moteur-de-match/calculs/mesure_lot_46.py extraire sortie.csv nom=dossier [nom=dossier ...]
      « dossier » contient des match-N.journal.jsonl ; une ligne par passe du jeu (remise « non », hors centres) dans le CSV
  python3 -I specs/moteur-de-match/calculs/mesure_lot_46.py resume sortie.csv [nom ...]
      les tableaux, par configuration (« nom ») ; sans nom : toutes les configurations du CSV
  python3 -I specs/moteur-de-match/calculs/mesure_lot_46.py echantillon sortie.csv nom
      les 12 premières lignes d'une configuration, pour vérifier la lecture des trames

Lecture (la photo d'un pas montre l'état APRÈS le pas) : la frappe a lieu au pas P ; les joueurs sont lus sur la trame P-1 (l'état au
moment de la frappe), leur vitesse par l'écart des trames P-2 et P-1. La direction réelle du ballon est celle du segment « position du
passeur à la frappe -> ballon à la trame P » (un pas de vol) ; l'erreur d'angle est l'écart avec la direction du point visé, positif
dans le sens inverse des aiguilles d'une montre. L'erreur latérale (m) est d × sin(erreur d'angle) : de combien le ballon passe à côté du
point visé, mesuré à la distance de la passe. Une passe dont le premier contact a lieu au pas de la frappe, ou dont le ballon fait moins de
0,5 m au premier pas (passe très lente), n'a pas d'erreur lue. Pour une lobée, « portee_ratio » est la portée estimée sur la vitesse
horizontale et la hauteur du ballon à la trame P, divisée par la distance visée (1 : aucune erreur de longueur) ; la portée estimée suppose
g = 9,81 m/s² et une intégration d'Euler explicite (une lecture, pas une mesure : le rapport médian dit son biais).
"""
import csv
import json
import math
import sys
from collections import defaultdict

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

G = 9.81
DT = 0.1
CHAMPS = ["config", "graine", "pas", "equipe", "joueur", "vise", "traj", "issue", "direction", "tiers", "dist", "gain", "dans_surface", "d_but",
          "adv_proche_passeur", "adv_ligne", "adv_a_3m", "v_passeur", "v_vise", "adv_proche_vise", "v_ballon0", "angle_err", "lat_err", "portee_ratio",
          "pas_fin", "touche_equipe", "ctrl_issue", "ctrl_vitesse", "ctrl_hauteur", "ctrl_pression", "ctrl_chance", "ctrl_cause", "v_receveur_contact"]


def dist_segment(px, py, ax, ay, bx, by):
    """Distance d'un point au segment (a, b)."""
    dx, dy = bx - ax, by - ay
    n = dx * dx + dy * dy
    if n == 0.0:
        return math.hypot(px - ax, py - ay)
    t = max(0.0, min(1.0, ((px - ax) * dx + (py - ay) * dy) / n))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def dans_la_surface(x, y, sens):
    """Le point (x, y) est dans la surface du but attaqué (16,5 m de profondeur, 40,32 m de large)."""
    return x * sens > 52.5 - 16.5 and abs(y) < 20.16


def lire(chemin, nom_config):
    nom = chemin.rsplit("/", 1)[-1]
    graine = int(nom.split("-")[1].split(".")[0])
    sens = {"A": 1.0, "B": -1.0}
    passes, controles = [], {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if not ligne.startswith('{"type":"evenement"'):
                continue
            if '"genre":"debut_de_periode"' in ligne:
                sens = {k: float(v) for k, v in json.loads(ligne)["sens"].items()}
            elif '"genre":"passe"' in ligne:
                d = json.loads(ligne)
                if d.get("remise") == "non" and d.get("point_vise"):
                    d["_sens"] = sens[d["equipe"]]
                    passes.append(d)
            elif '"genre":"controle"' in ligne:
                d = json.loads(ligne)
                controles[(d["pas"], d["equipe"], d["joueur"])] = d
    voulus = set()
    for d in passes:
        for k in (d["pas"] - 2, d["pas"] - 1, d["pas"], d["pas_fin"] - 1, d["pas_fin"]):
            voulus.add(k)
    trames = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame","pas":'):
                pas = int(ligne[22:ligne.index(",", 22)])
                if pas in voulus:
                    t = json.loads(ligne)
                    trames[pas] = (t["ballon"], {e: {j["numero"]: j["position"] for j in t["joueurs"][e]} for e in "AB"})
    lignes = []
    for d in passes:
        p, fin = d["pas"], d["pas_fin"]
        if p - 1 not in trames or p not in trames or p - 2 not in trames:
            continue
        x0, y0 = d["position"]
        vx, vy = d["point_vise"]
        s = d["_sens"]
        dx, dy = vx - x0, vy - y0
        dist = math.hypot(dx, dy)
        if dist <= 0.0:
            continue
        eq, adv = d["equipe"], ("B" if d["equipe"] == "A" else "A")
        avant = trames[p - 1][1]
        avant2 = trames[p - 2][1]
        passeur = avant[eq].get(d["joueur"])
        if passeur is None:
            continue
        ps2 = avant2[eq].get(d["joueur"], passeur)
        v_passeur = math.hypot(passeur[0] - ps2[0], passeur[1] - ps2[1]) / DT
        dists = sorted(math.hypot(q[0] - x0, q[1] - y0) for q in avant[adv].values())
        adv_proche = dists[0] if dists else 99.0
        adv_ligne = min([dist_segment(q[0], q[1], x0, y0, vx, vy) for q in avant[adv].values()] or [99.0])
        adv_3 = sum(1 for q in dists if q < 3.0)
        vise = d.get("vise")
        v_vise, adv_vise = "", ""
        if vise is not None and vise in avant[eq]:
            q = avant[eq][vise]
            q2 = avant2[eq].get(vise, q)
            v_vise = math.hypot(q[0] - q2[0], q[1] - q2[1]) / DT
            adv_vise = min(math.hypot(a[0] - q[0], a[1] - q[1]) for a in avant[adv].values())
        # direction réelle du ballon au premier pas de vol
        angle_err, lat_err, v0, portee = "", "", "", ""
        b = trames[p][0]
        bx, by = b["position"]
        ux, uy = bx - x0, by - y0
        n = math.hypot(ux, uy)
        if fin > p and n >= 0.5:
            v0 = n / DT
            angle = math.atan2(dx * uy - dy * ux, dx * ux + dy * uy)  # de la direction visée vers la direction réelle
            angle_err = math.degrees(angle)
            lat_err = dist * math.sin(angle)
            if d["trajectoire"] == "lobee" and b["hauteur"] > 0.0:
                vz = b["hauteur"] / DT + G * DT / 2.0
                portee = (n / DT) * 2.0 * vz / G / dist
        c = controles.get((fin, d["touche_par"]["equipe"], d["touche_par"]["numero"])) if d.get("touche_par") else None
        v_contact = ""
        if c is not None and fin - 1 in trames and fin in trames and d["touche_par"]["equipe"] in "AB":
            te, tn = d["touche_par"]["equipe"], d["touche_par"]["numero"]
            a, a2 = trames[fin][1][te].get(tn), trames[fin - 1][1][te].get(tn)
            if a and a2:
                v_contact = math.hypot(a[0] - a2[0], a[1] - a2[1]) / DT
        gain = (vx - x0) * s
        lignes.append({
            "config": nom_config, "graine": graine, "pas": p, "equipe": eq, "joueur": d["joueur"], "vise": vise if vise is not None else "",
            "traj": d["trajectoire"], "issue": d["issue"], "direction": pm.direction(gain), "tiers": pm.tiers(x0 * s), "dist": f"{dist:.3f}",
            "gain": f"{gain:.3f}", "dans_surface": int(dans_la_surface(vx, vy, s)),
            "d_but": f"{math.hypot(52.5 - vx * s, vy):.3f}", "adv_proche_passeur": f"{adv_proche:.3f}", "adv_ligne": f"{adv_ligne:.3f}", "adv_a_3m": adv_3,
            "v_passeur": f"{v_passeur:.3f}", "v_vise": v_vise if v_vise == "" else f"{v_vise:.3f}",
            "adv_proche_vise": adv_vise if adv_vise == "" else f"{adv_vise:.3f}", "v_ballon0": v0 if v0 == "" else f"{v0:.3f}",
            "angle_err": angle_err if angle_err == "" else f"{angle_err:.3f}", "lat_err": lat_err if lat_err == "" else f"{lat_err:.3f}",
            "portee_ratio": portee if portee == "" else f"{portee:.4f}", "pas_fin": fin,
            "touche_equipe": d["touche_par"]["equipe"] if d.get("touche_par") else "",
            "ctrl_issue": c["issue"] if c else "", "ctrl_vitesse": c["vitesse"] if c else "", "ctrl_hauteur": c["hauteur"] if c else "",
            "ctrl_pression": c["pression"] if c else "", "ctrl_chance": c["chance_rate"] if c else "", "ctrl_cause": c["cause"] if c else "",
            "v_receveur_contact": v_contact if v_contact == "" else f"{v_contact:.3f}",
        })
    return lignes


def extraire(sortie, specs):
    toutes = []
    for spec in specs:
        nom, dossier = spec.split("=", 1)
        import glob
        chemins = sorted(glob.glob(f"{dossier}/match-*.journal.jsonl"), key=lambda c: int(c.rsplit("-", 1)[1].split(".")[0]))
        for chemin in chemins:
            toutes += lire(chemin, nom)
    with open(sortie, "w", newline="", encoding="utf-8") as f:
        w = csv.DictWriter(f, fieldnames=CHAMPS)
        w.writeheader()
        w.writerows(toutes)
    print(f"{len(toutes)} passes écrites dans {sortie}")


def charger(chemin):
    par = defaultdict(list)
    with open(chemin, encoding="utf-8") as f:
        for r in csv.DictReader(f):
            for k in ("dist", "gain", "d_but", "adv_proche_passeur", "adv_ligne", "v_passeur", "v_vise", "adv_proche_vise", "v_ballon0", "angle_err", "lat_err",
                      "portee_ratio", "ctrl_vitesse", "ctrl_hauteur", "ctrl_pression", "ctrl_chance", "v_receveur_contact"):
                r[k] = float(r[k]) if r[k] != "" else None
            r["adv_a_3m"] = int(r["adv_a_3m"])
            r["dans_surface"] = int(r["dans_surface"])
            par[r["config"]].append(r)
    return par


def ecart_type(xs):
    n = len(xs)
    if n < 2:
        return None
    m = sum(xs) / n
    return math.sqrt(sum((x - m) ** 2 for x in xs) / (n - 1))


def mediane(xs):
    xs = sorted(xs)
    n = len(xs)
    if n == 0:
        return None
    return xs[n // 2] if n % 2 else (xs[n // 2 - 1] + xs[n // 2]) / 2.0


def sigma_robuste(xs):
    """1,4826 x l'écart absolu médian : l'écart-type d'une loi normale qui aurait le même cœur (insensible aux rares grandes erreurs)."""
    m = mediane(xs)
    if m is None:
        return None
    return 1.4826 * mediane([abs(x - m) for x in xs])


def f1(x, unite=""):
    return "-" if x is None else f"{x:.2f}{unite}"


def bande_dist(d):
    for lo, hi in ((0, 10), (10, 15), (15, 20), (20, 30), (30, 40), (40, 999)):
        if lo <= d < hi:
            return f"{lo:02d} à {hi} m" if hi < 999 else f"{lo} m et plus"


def bande_pression(a):
    return "a. adversaire à moins de 2 m" if a < 2 else ("b. de 2 à 4 m" if a < 4 else ("c. de 4 à 8 m" if a < 8 else "d. à 8 m et plus"))


def bande_vitesse(v):
    return "a. moins de 1 m/s" if v < 1 else ("b. de 1 à 4 m/s" if v < 4 else "c. 4 m/s et plus")


def tableau_dispersion(titre, lignes, cle):
    print(f"\n{titre} (passes avec erreur lue ; écart-type de l'angle en degrés, robuste = 1,4826 x écart absolu médian ; écart-type de l'erreur latérale en mètres ; part des passes avec plus de 1,5 m de côté)")
    g = defaultdict(list)
    for r in lignes:
        if r["angle_err"] is not None:
            g[cle(r)].append(r)
    for k in sorted(g):
        a = [r["angle_err"] for r in g[k]]
        la = [r["lat_err"] for r in g[k]]
        gros = sum(1 for x in la if abs(x) > 1.5)
        print(f"  {k} : {len(a)} passes, angle : écart-type {f1(ecart_type(a))}, robuste {f1(sigma_robuste(a))}, médiane {f1(mediane(a))} ; latéral : écart-type {f1(ecart_type(la))} m, robuste {f1(sigma_robuste(la))} m ; plus de 1,5 m : {100 * gros / len(la):.1f} %")


def issues(titre, lignes, cle):
    print(f"\n{titre} (part de chaque issue)")
    g = defaultdict(list)
    for r in lignes:
        g[cle(r)].append(r)
    for k in sorted(g):
        n = len(g[k])
        c = defaultdict(int)
        for r in g[k]:
            c[r["issue"]] += 1
        ratees_sans_interception = n - c["recue"] - c["interceptee"]
        morceaux = ", ".join(f"{i} {100 * v / n:.1f} %" for i, v in sorted(c.items(), key=lambda t: -t[1]))
        rate_ctrl = sum(1 for r in g[k] if r["issue"] == "recue" and r["ctrl_issue"] == "rate")
        print(f"  {k} : {n} passes ; {morceaux} ; ratées sans interception {100 * ratees_sans_interception / n:.1f} % ; reçues mais contrôle raté {100 * rate_ctrl / n:.2f} %")


def resume(chemin, noms):
    par = charger(chemin)
    for nom in (noms or sorted(par)):
        lignes = par[nom]
        print(f"\n===== {nom} : {len(lignes)} passes du jeu (hors centres), {len({(r['graine']) for r in lignes})} graines =====")
        sol = [r for r in lignes if r["traj"] == "sol"]
        lob = [r for r in lignes if r["traj"] == "lobee"]
        print(f"Au sol {len(sol)}, lobées {len(lob)} ({100 * len(lob) / len(lignes):.1f} %)")
        lues = [r for r in lignes if r["angle_err"] is not None]
        print(f"Erreur d'angle lue sur {len(lues)} passes ({100 * len(lues) / len(lignes):.1f} %)")
        tableau_dispersion("Par trajectoire", lues, lambda r: r["traj"])
        tableau_dispersion("Par distance, au sol", [r for r in lues if r["traj"] == "sol"], lambda r: bande_dist(r["dist"]))
        tableau_dispersion("Par distance, lobées", [r for r in lues if r["traj"] == "lobee"], lambda r: bande_dist(r["dist"]))
        tableau_dispersion("Par direction, au sol", [r for r in lues if r["traj"] == "sol"], lambda r: r["direction"])
        tableau_dispersion("Par pression sur le passeur (adversaire le plus proche à la frappe), au sol", [r for r in lues if r["traj"] == "sol"], lambda r: bande_pression(r["adv_proche_passeur"]))
        tableau_dispersion("Par vitesse du passeur, au sol", [r for r in lues if r["traj"] == "sol"], lambda r: bande_vitesse(r["v_passeur"]))
        tableau_dispersion("Par vitesse du receveur visé, au sol", [r for r in lues if r["traj"] == "sol" and r["v_vise"] is not None], lambda r: bande_vitesse(r["v_vise"]))
        ports = [r["portee_ratio"] for r in lob if r["portee_ratio"] is not None]
        if ports:
            print(f"\nLobées : rapport de portée estimée sur distance visée : médiane {f1(mediane(ports))}, écart-type {f1(ecart_type(ports))} ({len(ports)} passes)")
        issues("Issues par trajectoire", lignes, lambda r: r["traj"])
        issues("Issues au sol par distance", sol, lambda r: bande_dist(r["dist"]))
        issues("Issues par direction", lignes, lambda r: r["direction"])
        issues("Issues par tiers", lignes, lambda r: r["tiers"])
        issues("Issues dans la surface adverse (point visé)", [r for r in lignes if r["dans_surface"]], lambda r: "dans la surface" + (", moins de 15 m" if r["dist"] < 15 else ", 15 m et plus"))
        issues("Issues par distance de l'adversaire le plus proche du passeur", lignes, lambda r: bande_pression(r["adv_proche_passeur"]))
        issues("Issues au sol des passes dont le point visé est à moins de 25 m du but, par distance", [r for r in sol if r["d_but"] < 25.0], lambda r: bande_dist(r["dist"]))
        issues("Issues lobées des passes dont le point visé est à moins de 25 m du but", [r for r in lob if r["d_but"] < 25.0], lambda r: "toutes")
        issues("Issues par trajectoire des passes dont le point visé est à moins de 25 m du but", [r for r in lignes if r["d_but"] < 25.0], lambda r: r["traj"])
        issues("Issues par trajectoire des passes dont le point visé est à 25 m ou plus du but", [r for r in lignes if r["d_but"] >= 25.0], lambda r: r["traj"])
        issues("Issues au sol de moins de 10 m par distance de l'adversaire le plus proche de la ligne de passe", [r for r in sol if r["dist"] < 10.0], lambda r: "a. moins de 1 m" if r["adv_ligne"] < 1 else ("b. de 1 à 2 m" if r["adv_ligne"] < 2 else ("c. de 2 à 4 m" if r["adv_ligne"] < 4 else "d. 4 m et plus")))
        issues("Issues au sol de 10 m et plus par distance de l'adversaire le plus proche de la ligne de passe", [r for r in sol if r["dist"] >= 10.0], lambda r: "a. moins de 1 m" if r["adv_ligne"] < 1 else ("b. de 1 à 2 m" if r["adv_ligne"] < 2 else ("c. de 2 à 4 m" if r["adv_ligne"] < 4 else "d. 4 m et plus")))
        # contrôle du receveur
        print("\nContrôle du receveur visé (passes reçues : lignes « controle » de nature réception)")
        recues = [r for r in lignes if r["issue"] == "recue" and r["ctrl_issue"] != ""]
        ratees = [r for r in recues if r["ctrl_issue"] == "rate"]
        print(f"  {len(recues)} contrôles de passes reçues, {len(ratees)} ratés ({100 * len(ratees) / max(len(recues), 1):.2f} %) ; chance moyenne de rater {100 * sum(r['ctrl_chance'] for r in recues) / max(len(recues), 1) / 1.0:.2f} %")
        for titre, cle in (("trajectoire", lambda r: r["traj"]), ("vitesse du ballon au contact", lambda r: "a. moins de 8 m/s" if r["ctrl_vitesse"] < 8 else ("b. de 8 à 12 m/s" if r["ctrl_vitesse"] < 12 else "c. 12 m/s et plus")),
                           ("vitesse du receveur au contact", lambda r: "?" if r["v_receveur_contact"] is None else bande_vitesse(r["v_receveur_contact"]))):
            g = defaultdict(list)
            for r in recues:
                g[cle(r)].append(r)
            for k in sorted(g):
                n = len(g[k])
                rr = sum(1 for r in g[k] if r["ctrl_issue"] == "rate")
                print(f"    par {titre}, {k} : {n} contrôles, {100 * rr / n:.2f} % ratés")
        # erreur de visée et réception
        print("\nPasses au sol dont le receveur est visé : issue selon l'erreur latérale")
        g = defaultdict(list)
        for r in lues:
            if r["traj"] == "sol":
                a = abs(r["lat_err"])
                g["a. moins de 0,5 m" if a < 0.5 else ("b. de 0,5 à 1 m" if a < 1 else ("c. de 1 à 2 m" if a < 2 else "d. plus de 2 m"))].append(r)
        for k in sorted(g):
            n = len(g[k])
            rec = sum(1 for r in g[k] if r["issue"] == "recue")
            print(f"  {k} : {n} passes, reçues {100 * rec / n:.1f} %")


if __name__ == "__main__":
    if len(sys.argv) >= 4 and sys.argv[1] == "extraire":
        extraire(sys.argv[2], sys.argv[3:])
    elif len(sys.argv) >= 3 and sys.argv[1] == "resume":
        resume(sys.argv[2], sys.argv[3:])
    elif len(sys.argv) == 4 and sys.argv[1] == "echantillon":
        for r in [r for r in charger(sys.argv[2])[sys.argv[3]]][:12]:
            print(r)
    else:
        print(__doc__)
        sys.exit(1)

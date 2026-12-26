#!/usr/bin/env python3
"""Lot 36 : qui coupe les passes au sol, d'où, à quelle vitesse ? (mesure sur journaux, aucune cible)

Usage :
  python3 -I specs/moteur-de-match/calculs/interceptions_physique.py extraire sortie.csv journal1.jsonl [journal2.jsonl ...]
      une ligne par passe au sol du jeu (remise « non », trajectoire « sol ») : tout ce qui sert aux tableaux, lu dans les trames
  python3 -I specs/moteur-de-match/calculs/interceptions_physique.py resume sortie.csv [sortie2.csv ...]
      les tableaux du lot 36 (comptes, intervalles de Wilson à 95 %)

Lecture (la photo d'un pas montre l'état APRÈS le pas) : la frappe a lieu au pas P ; les joueurs sont lus sur la trame P-1 (l'état
au moment de la frappe), leur vitesse par l'écart des trames P-2 et P-1 ; le ballon à chaque trame de P à « pas_fin » (le pas du
premier contact) : à l'instant (k - (P-1)) / 10 s après l'état de la frappe.

Course nécessaire d'un adversaire : pour chaque point k de la trajectoire du ballon, la distance d à parcourir est celle du joueur
au ballon moins « controle.rayon » (1 m), en partant à l'arrêt avec l'accélération et la vitesse de pointe de R8 d'un joueur
moyen (4 m/s², 7 m/s) ; sa marge est l'instant du ballon moins la durée de cette course ; la meilleure marge sur la trajectoire
est « marge » ; la vitesse moyenne qu'il lui faut est (d - 1) / instant, la plus petite sur la trajectoire est « v_requise ».
Ces deux nombres sont des lectures de diagnostic (un joueur qui court déjà est plus rapide qu'un joueur à l'arrêt) ; aucune
règle du moteur n'en dépend.
"""
import csv
import json
import math
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import precision_des_passes_moteur as pm  # noqa: E402

RAYON = 1.0       # controle.rayon
ACCEL = 4.0       # lecture : un joueur moyen
VMAX = 7.0        # lecture : un joueur moyen
CHAMPS = ["graine", "pas", "equipe", "direction", "tiers", "gain", "longueur", "issue", "touche_equipe", "v0", "temps", "fraction",
          "nb_adv_a_portee", "adv_pres_ligne", "meilleure_marge", "adv_min_dist_ligne", "adv_min_dist_vise",
          "t_marge", "t_a_portee", "t_dist_ligne", "t_dist_ligne_apres_reaction", "t_couru", "t_vitesse", "t_vitesse_au_contact", "t_motif", "t_numero", "t_v_contact", "t_corde",
          "rec_dist_pt", "rec_vitesse", "rec_motif", "rec_geste"]


def duree_course(x):
    """Durée de course sur x mètres, départ arrêté (R57)."""
    if x <= 0.0:
        return 0.0
    seuil = VMAX * VMAX / (2.0 * ACCEL)
    if x <= seuil:
        return math.sqrt(2.0 * x / ACCEL)
    return VMAX / ACCEL + (x - seuil) / VMAX


REACTION = 0.7    # anticipation.reaction_moyenne


def duree_lancee(x, s0):
    """Durée de course sur x mètres avec la vitesse initiale s0 (m/s, vers la cible, 0 au moins), accélération ACCEL, pointe VMAX."""
    if x <= 0.0:
        return 0.0
    if s0 >= VMAX:
        return x / VMAX
    da = (VMAX * VMAX - s0 * s0) / (2.0 * ACCEL)
    if x <= da:
        return (-s0 + math.sqrt(s0 * s0 + 2.0 * ACCEL * x)) / ACCEL
    return (VMAX - s0) / ACCEL + (x - da) / VMAX


def portee_du_joueur(pos, vit, ball, temps):
    """(à portée, marge) d'un adversaire au moment de la frappe, avec sa vitesse (vecteur, m/s) : pendant REACTION s il garde sa vitesse
    (il n'a pas encore vu la passe : il ne touche que dans RAYON_SURPRIS), puis il court au mieux vers le point du ballon.
    Marge : au plus grand des instants du ballon moins la durée de la course (en secondes ; négatif : trop tard)."""
    px, py = pos
    vx, vy = vit
    ok = False
    marge = -1e9
    for (bx, by), t in zip(ball, temps):
        if t <= REACTION:
            d = math.hypot(px + vx * t - bx, py + vy * t - by)
            if d <= 0.4:
                ok = True
            m = (0.4 - d) / VMAX
        else:
            qx, qy = px + vx * REACTION, py + vy * REACTION
            d = math.hypot(bx - qx, by - qy)
            ux, uy = ((bx - qx) / d, (by - qy) / d) if d > 0.0 else (0.0, 0.0)
            s0 = vx * ux + vy * uy
            s0 = 0.0 if s0 < 0.0 else s0
            m = (t - REACTION) - duree_lancee(d - RAYON, s0)
            if m >= 0.0:
                ok = True
        if m > marge:
            marge = m
    return ok, marge


def dist_ligne(px, py, ax, ay, bx, by):
    """Distance d'un point à la droite (a, b) ; au point a si a et b sont confondus."""
    dx, dy = bx - ax, by - ay
    n = math.hypot(dx, dy)
    if n == 0.0:
        return math.hypot(px - ax, py - ay)
    return abs((px - ax) * dy - (py - ay) * dx) / n


def dist_segment(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    n = dx * dx + dy * dy
    if n == 0.0:
        return math.hypot(px - ax, py - ay)
    t = ((px - ax) * dx + (py - ay) * dy) / n
    t = 0.0 if t < 0.0 else 1.0 if t > 1.0 else t
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def lire_journal(chemin):
    """Les passes au sol, leurs trames utiles. Rend la liste des lignes du CSV."""
    sens = {"A": 1.0, "B": -1.0}
    passes = []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"evenement"'):
                if '"genre":"debut_de_periode"' in ligne:
                    sens = {k: float(v) for k, v in json.loads(ligne)["sens"].items()}
                elif '"genre":"passe"' in ligne:
                    d = json.loads(ligne)
                    if d.get("remise") == "non" and d["trajectoire"] == "sol" and d.get("point_vise"):
                        d["_sens"] = sens[d["equipe"]]
                        passes.append(d)
    voulus = set()
    for d in passes:
        for k in range(d["pas"] - 2, d["pas_fin"] + 1):
            voulus.add(k)
    trames = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if ligne.startswith('{"type":"trame","pas":'):
                pas = int(ligne[22:ligne.index(",", 22)])
                if pas in voulus:
                    t = json.loads(ligne)
                    trames[pas] = (t["ballon"]["position"], {e: {j["numero"]: j for j in t["joueurs"][e]} for e in "AB"})
    nom = chemin.rsplit("/", 1)[-1]
    graine = int(nom.split("-")[1].split(".")[0])
    lignes = []
    for d in passes:
        p, fin = d["pas"], d["pas_fin"]
        if p - 2 not in trames or any(k not in trames for k in range(p - 1, fin + 1)) or fin <= p:
            continue
        eq = d["equipe"]
        adv = "B" if eq == "A" else "A"
        x0, y0 = d["position"]
        x1, y1 = d["point_vise"]
        longueur = math.hypot(x1 - x0, y1 - y0)
        gain = (x1 - x0) * d["_sens"]
        ball = [trames[k][0] for k in range(p, fin + 1)]
        temps = [(k - (p - 1)) / 10.0 for k in range(p, fin + 1)]
        avant, avant2 = trames[p - 1][1], trames[p - 2][1]
        v0 = math.hypot(ball[0][0] - x0, ball[0][1] - y0) * 10.0
        a_portee = 0
        pres_ligne = 0
        meilleur = None
        plus_pres = 1e9
        plus_pres_du_vise = 1e9
        for num, j in avant[adv].items():
            pos = j["position"]
            j2 = avant2[adv][num]["position"]
            vit = ((pos[0] - j2[0]) * 10.0, (pos[1] - j2[1]) * 10.0)
            ok, marge = portee_du_joueur(pos, vit, ball, temps)
            if ok:
                a_portee += 1
            dsl = dist_segment(pos[0], pos[1], x0, y0, x1, y1)
            if dsl <= RAYON:
                pres_ligne += 1
            if dsl < plus_pres:
                plus_pres = dsl
            dv = math.hypot(pos[0] - x1, pos[1] - y1)
            if dv < plus_pres_du_vise:
                plus_pres_du_vise = dv
            if meilleur is None or marge > meilleur[0]:
                meilleur = (marge, num)
        toucher = d.get("touche_par")
        ax, ay = d["arrivee"]
        ux, uy = ((x1 - x0) / longueur, (y1 - y0) / longueur) if longueur > 0.0 else (0.0, 0.0)
        frac = ((ax - x0) * ux + (ay - y0) * uy) / longueur if longueur > 0.0 else 0.0
        if d["issue"] == "interceptee" and toucher and toucher.get("equipe") == adv:
            num = toucher["numero"]
            j = avant[adv][num]
            pos = j["position"]
            j2 = avant2[adv][num]["position"]
            vit = ((pos[0] - j2[0]) * 10.0, (pos[1] - j2[1]) * 10.0)
            ok, marge = portee_du_joueur(pos, vit, ball, temps)
            fin_pos = trames[fin][1][adv][num]["position"]
            couru = math.hypot(fin_pos[0] - pos[0], fin_pos[1] - pos[1])
            t_touche = temps[-1]
            vitesse = math.hypot(*vit)
            # distance du joueur à la trajectoire du ballon (du passeur au point touché), au moment de la frappe
            dl = dist_segment(pos[0], pos[1], x0, y0, ax, ay)
            # sa distance à la même trajectoire une réaction plus tard (s'il continue tout droit)
            dl_r = dist_segment(pos[0] + vit[0] * REACTION, pos[1] + vit[1] * REACTION, x0, y0, ax, ay)
            motif = j["motif"]
            vit_fin = math.hypot(fin_pos[0] - trames[fin - 1][1][adv][num]["position"][0], fin_pos[1] - trames[fin - 1][1][adv][num]["position"][1]) * 10.0
            # fenêtre de contact estimée : la corde du cercle de 1 m le long de la trajectoire du ballon (v lue entre les trames fin-2 et fin-1)
            b1 = trames[fin - 1][0]
            b2 = trames[fin - 2][0] if fin - 2 in trames else ball[0]
            vc = math.hypot(b1[0] - b2[0], b1[1] - b2[1]) * 10.0
            dperp = dist_ligne(fin_pos[0], fin_pos[1], b2[0], b2[1], b1[0], b1[1])
            corde = 2.0 * math.sqrt(max(0.0, RAYON * RAYON - dperp * dperp))
            tir = (marge, ok, dl, dl_r, couru, vitesse, vit_fin, motif, num, vc, corde)
        else:
            tir = ("", "", "", "", "", "", "", "", "", "", "")
        rec = avant[eq].get(d["vise"])
        if rec is not None:
            rx, ry = rec["position"]
            drec = math.hypot(rx - ax, ry - ay)
            r2 = avant2[eq][d["vise"]]["position"]
            rvit = math.hypot(rx - r2[0], ry - r2[1]) * 10.0
            rmotif = trames[p][1][eq][d["vise"]]["motif"]
            rgeste = trames[p][1][eq][d["vise"]]["geste"] or ""
        else:
            drec = rvit = 0.0
            rmotif = rgeste = ""
        lignes.append([graine, p, eq, pm.direction(gain), pm.tiers(x0 * d["_sens"]), f"{gain:.2f}", f"{longueur:.2f}", d["issue"],
                       (toucher or {}).get("equipe", ""), f"{v0:.2f}", f"{temps[-1]:.1f}", f"{frac:.2f}",
                       a_portee, pres_ligne, f"{meilleur[0]:.3f}", f"{plus_pres:.2f}", f"{plus_pres_du_vise:.2f}",
                       *(f"{x:.3f}" if isinstance(x, float) else x for x in tir[:1]), tir[1], *(f"{x:.2f}" if isinstance(x, float) else x for x in tir[2:7]), tir[7], tir[8],
                       *(f"{x:.2f}" if isinstance(x, float) else x for x in tir[9:11]),
                       f"{drec:.2f}", f"{rvit:.2f}", rmotif, rgeste])
    return lignes


def extraire(sortie, journaux):
    with open(sortie, "w", encoding="utf-8", newline="") as f:
        w = csv.writer(f, delimiter=";")
        w.writerow(CHAMPS)
        for c in journaux:
            for l in lire_journal(c):
                w.writerow(l)


def part(k, n):
    a, b = pm.wilson(k, n)
    return f"{100.0 * k / n:.1f} % [{a:.1f} ; {b:.1f}] ({k} sur {n})" if n else "—"


def mediane(v):
    v = sorted(v)
    return v[len(v) // 2] if v else float("nan")


def tableau_par(lignes, titre, colonne, cases):
    print(f"\n## {titre}\n\n| {colonne[0]} | Passes | Interceptées |\n|---|---|---|")
    for nom, test in cases:
        g = [l for l in lignes if test(l)]
        print(f"| {nom} | {len(g)} | {part(sum(1 for l in g if l['issue'] == 'interceptee'), len(g))} |")


def resume(fichiers):
    lignes = []
    for fn in fichiers:
        lignes += list(csv.DictReader(open(fn, encoding="utf-8"), delimiter=";"))
    n = len(lignes)
    inter = [l for l in lignes if l["issue"] == "interceptee"]
    f = lambda l, c: float(l[c])
    print(f"Passes au sol (hors remises) : {n} ; interceptées : {part(len(inter), n)}")
    tableau_par(lignes, "Par direction (gain vers le but adverse)", ("Direction",),
                [(d, lambda l, d=d: l["direction"] == d) for d in ("avant", "latérale", "arrière")])
    tableau_par(lignes, "Par tiers de départ", ("Tiers",), [(t, lambda l, t=t: l["tiers"] == t) for t in ("1 défensif", "2 médian", "3 offensif")])
    tableau_par(lignes, "Par longueur de passe", ("Longueur",),
                [(f"{a} à {b} m", lambda l, a=a, b=b: a <= f(l, "longueur") < b) for a, b in ((0, 10), (10, 15), (15, 20), (20, 30), (30, 200))])
    tableau_par(lignes, "Par vitesse de la passe, pour les passes de 15 à 25 m (la longueur ne se mélange plus à la vitesse)", ("Vitesse",),
                [(f"{a} à {b} m/s", lambda l, a=a, b=b: 15 <= f(l, "longueur") < 25 and a <= f(l, "v0") < b) for a, b in ((0, 12), (12, 14), (14, 16), (16, 18), (18, 100))])
    tableau_par(lignes, "Par nombre d'adversaires à portée (modèle : réaction 0,7 s à vitesse gardée, puis course lancée, 4 m/s², 7 m/s, contrôle.rayon 1 m)", ("À portée",),
                [(str(k) + ("+" if k == 2 else ""), lambda l, k=k: int(l["nb_adv_a_portee"]) == k if k < 2 else int(l["nb_adv_a_portee"]) >= k) for k in (0, 1, 2)])
    tableau_par(lignes, "Par nombre d'adversaires à `controle.rayon` ou moins de la ligne passeur-point visé, au moment de la frappe", ("Près de la ligne",),
                [(str(k) + ("+" if k == 2 else ""), lambda l, k=k: int(l["adv_pres_ligne"]) == k if k < 2 else int(l["adv_pres_ligne"]) >= k) for k in (0, 1, 2)])
    tableau_par(lignes, "Par distance de l'adversaire le plus proche de la ligne passeur-point visé, à la frappe", ("Plus proche adversaire",),
                [(f"{a} à {b} m", lambda l, a=a, b=b: a <= f(l, "adv_min_dist_ligne") < b) for a, b in ((0, 1), (1, 2), (2, 3), (3, 5), (5, 8), (8, 200))])
    tableau_par(lignes, "Par distance de l'adversaire le plus proche du point visé (le receveur est-il libre ?)", ("Plus proche adversaire du point visé",),
                [(f"{a} à {b} m", lambda l, a=a, b=b: a <= f(l, "adv_min_dist_vise") < b) for a, b in ((0, 2), (2, 4), (4, 6), (6, 10), (10, 200))])
    tableau_par(lignes, "Par position du contact le long de la passe (0 : au pied du passeur ; 1 : au point visé)", ("Fraction",),
                [(f"{a} à {b}", lambda l, a=a, b=b: a <= f(l, "fraction") < b) for a, b in ((-1, 0.3), (0.3, 0.7), (0.7, 1.0), (1.0, 9))])
    print("\n## Le défenseur qui touche (passes au sol interceptées, mesures à la frappe)\n")
    v = lambda c: [float(l[c]) for l in inter if l[c] != ""]
    pc = lambda lst, test: part(sum(1 for x in lst if test(x)), len(lst))
    print(f"- le modèle de portée le dit à portée : {part(sum(1 for l in inter if l['t_a_portee'] == 'True'), len(inter))} ; marge médiane {mediane(v('t_marge')):.2f} s")
    print(f"- marge du modèle sous -0,3 s (hors de portée de plus de 0,3 s) : {pc(v('t_marge'), lambda x: x < -0.3)} ; entre -0,3 et -0,1 s : {pc(v('t_marge'), lambda x: -0.3 <= x < -0.1)} ; à portée ou à moins de 0,1 s : {pc(v('t_marge'), lambda x: x >= -0.1)}")
    print(f"- sa vitesse à la frappe : médiane {mediane(v('t_vitesse')):.2f} m/s ; moins de 1 m/s : {pc(v('t_vitesse'), lambda x: x < 1.0)} ; plus de 6 m/s : {pc(v('t_vitesse'), lambda x: x > 6.0)}")
    print(f"- sa distance à la trajectoire du ballon à la frappe : médiane {mediane(v('t_dist_ligne')):.2f} m ; au plus 1 m : {pc(v('t_dist_ligne'), lambda x: x <= 1.0)} ; plus de 3 m : {pc(v('t_dist_ligne'), lambda x: x > 3.0)} ; plus de 5 m : {pc(v('t_dist_ligne'), lambda x: x > 5.0)}")
    print(f"- sa distance à la trajectoire une réaction (0,7 s) plus tard, s'il va tout droit : médiane {mediane(v('t_dist_ligne_apres_reaction')):.2f} m ; au plus 1 m : {pc(v('t_dist_ligne_apres_reaction'), lambda x: x <= 1.0)}")
    print(f"- distance qu'il a couru entre la frappe et le contact : médiane {mediane(v('t_couru')):.1f} m ; temps du contact : médiane {mediane(v('temps')):.1f} s ; contact en moins de 0,7 s (avant la fin de sa réaction) : {pc(v('temps'), lambda x: x < 0.7)}")
    taux = 4.3
    p_est = [1.0 - math.exp(-taux * float(l["t_corde"]) / float(l["t_v_contact"])) for l in inter if l["t_corde"] != "" and float(l["t_v_contact"]) > 0.0]
    print(f"- fenêtre de contact (corde de 1 m ÷ vitesse du ballon au contact) : médiane {mediane([float(l['t_corde']) / float(l['t_v_contact']) for l in inter if l['t_corde'] != '' and float(l['t_v_contact']) > 0.0]):.3f} s ; "
          f"chance de toucher 1 - exp(-{taux} x fenêtre) : moyenne {sum(p_est) / len(p_est):.2f} ; vitesse du ballon au contact : médiane {mediane(v('t_v_contact')):.1f} m/s")
    print("\n| Motif du défenseur à la frappe | Interceptions | Part | Distance à la trajectoire (médiane, m) |\n|---|---|---|---|")
    motifs = {}
    for l in inter:
        motifs.setdefault(l["t_motif"], []).append(l)
    for m, g in sorted(motifs.items(), key=lambda kv: -len(kv[1])):
        print(f"| {m} | {len(g)} | {100 * len(g) / len(inter):.0f} % | {mediane([float(l['t_dist_ligne']) for l in g]):.1f} |")
    print("\n## Le receveur visé, passes interceptées\n")
    vrec = [(float(l['rec_dist_pt']) - 1.0) / float(l['temps']) for l in inter]
    print(f"- vitesse moyenne qu'il lui aurait fallu pour être à 1 m du point touché au moment du contact : médiane {mediane(vrec):.1f} m/s ; au plus 7 m/s : {pc(vrec, lambda x: x <= 7.0)} ; au plus 3 m/s : {pc(vrec, lambda x: x <= 3.0)}")
    print(f"- distance du receveur au point touché : médiane {mediane(v('rec_dist_pt')):.1f} m ; sa vitesse à la frappe : médiane {mediane(v('rec_vitesse')):.2f} m/s ; à l'arrêt (moins de 1 m/s) : {pc(v('rec_vitesse'), lambda x: x < 1.0)}")
    cm = {}
    for l in inter:
        cle = l["rec_motif"] + " / " + (l["rec_geste"] or "-")
        cm[cle] = cm.get(cle, 0) + 1
    print("- motif / geste du receveur au pas de la frappe : " + ", ".join(f"{k} {c}" for k, c in sorted(cm.items(), key=lambda kv: -kv[1])[:6]))


if __name__ == "__main__":
    if len(sys.argv) >= 4 and sys.argv[1] == "extraire":
        extraire(sys.argv[2], sys.argv[3:])
    elif len(sys.argv) >= 3 and sys.argv[1] == "resume":
        resume(sys.argv[2:])
    else:
        sys.exit(__doc__)

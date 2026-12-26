#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Lot 39 : combien de passes du jeu sont tentées alors qu'un défenseur est déjà près de la ligne de passe, ou déjà
lancé vers elle, et combien réussissent.

Pour chaque passe du jeu du journal (genre « passe », remise « non » ; les centres, dégagements, tirs et remises en jeu
ne sont pas des « passe ») : on regarde l'état du pas d'avant la frappe (la photo d'un pas montre l'état APRÈS le pas),
c'est-à-dire ce que le porteur voyait. Pour chaque adversaire de champ (le gardien est exclu) :

- d_ligne : sa distance au segment du passeur au point visé ;
- e_arret : son plus petit retard sur le ballon, départ arrêté (le modèle du porteur, LaLigneDePasse : réaction
  0,7 s, puis course de 4 m/s² jusqu'à 7 m/s, jusqu'à 1 m du ballon), sur les points de la trajectoire RÉELLE du ballon
  (les trames) où le ballon est à 1,0 m ou moins du sol (au-delà, seule la tête touche) ;
- e_elan : le même retard, mais le défenseur garde sa vitesse du moment (écart des deux photos d'avant) pendant sa
  réaction, puis court depuis cette vitesse (« un défenseur déjà lancé à 5 à 6 m/s couvre nettement plus »,
  recherche/tactique/03, 2.3, calcul de la fiche).
Un retard négatif ou nul : il touche le ballon avant qu'il passe. Le temps du ballon au point k est
(k − pas + 1) × 0,1 s (la frappe a lieu au pas « pas »).

Classes (cumulatives sur la passe, chaque passe peut être dans plusieurs) :
  tout ; d_ligne ≤ 1, 2, 3 m (le plus proche des adversaires) ; e_arret ≤ 0 (la ligne est déjà coupée dans le modèle du
  porteur) ; e_elan ≤ 0 ; e_elan ≤ 0 et e_arret > 0,3 (le porteur ne voit pas ce défenseur : sa marge de 0,3 s ne le
  retient pas : « passe.marge_ligne ») ; e_elan ≤ 0,3.
Pour chacune : nombre de passes, part reçue (intervalle de Wilson à 95 %), réussite estimée moyenne (« p » des notes du
porteur), part interceptée.

Commande, depuis la racine du dépôt (les journaux viennent de `./simu match --graine N --lots ... --notes-du-porteur`) :
    python3 -I specs/moteur-de-match/calculs/passes_a_ligne_coupee_lot_39.py [--csv sortie.csv] j1.journal.jsonl d1.decisions.jsonl [j2 d2 ...]
"""
import json
import math
import sys

REACTION = 0.7        # anticipation.reaction_moyenne
ACCEL = 4.0           # deplacement : 2 + 4 x 0,5 pour une note de 50 (equipes par defaut)
VMAX = 7.0            # deplacement : 5 + 4 x 0,5
RAYON = 1.0           # controle.rayon
HAUTEUR_PIED = 1.0    # ballon.hauteur_pied
PAS = 0.1
ECRAN_DISTANCE = 3.0   # lobee.ecran_distance (lot 39, sans source dans le réel : L39-1)
ECRAN_LARGEUR = 1.5    # lobee.ecran_largeur (lot 39, sans source dans le réel : L39-1)


def course_arretee(x):
    """Durée de course sur x mètres, départ arrêté (R57)."""
    if x <= 0.0:
        return 0.0
    seuil = VMAX * VMAX / (2.0 * ACCEL)
    if x <= seuil:
        return math.sqrt(2.0 * x / ACCEL)
    return VMAX / ACCEL + (x - seuil) / VMAX


def course_lancee(x, s0):
    """Durée de course sur x mètres avec la vitesse initiale s0 (vers la cible, 0 au moins)."""
    if x <= 0.0:
        return 0.0
    if s0 >= VMAX:
        return x / VMAX
    da = (VMAX * VMAX - s0 * s0) / (2.0 * ACCEL)
    if x <= da:
        return (-s0 + math.sqrt(s0 * s0 + 2.0 * ACCEL * x)) / ACCEL
    return (VMAX - s0) / ACCEL + (x - da) / VMAX


def dist_segment(px, py, ax, ay, bx, by):
    dx, dy = bx - ax, by - ay
    n2 = dx * dx + dy * dy
    t = 0.0 if n2 == 0 else ((px - ax) * dx + (py - ay) * dy) / n2
    t = 0.0 if t < 0 else (1.0 if t > 1 else t)
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / d
    return (c - h, c + h)


def lire_journal(chemin):
    """Trames compactes {pas: (ballon(x, y, h), A[(x, y)...], B[...])} et passes du jeu."""
    trames, passes = {}, []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"type":"trame"' in ligne:
                t = json.loads(ligne)
                b = t["ballon"]
                trames[t["pas"]] = ((b["position"][0], b["position"][1], b["hauteur"]),
                                    {j["numero"]: (j["position"][0], j["position"][1]) for j in t["joueurs"]["A"]},
                                    {j["numero"]: (j["position"][0], j["position"][1]) for j in t["joueurs"]["B"]})
            elif '"genre":"passe"' in ligne:
                e = json.loads(ligne)
                if e.get("remise") == "non":
                    passes.append(e)
    return trames, passes


def lire_decisions(chemin):
    res = {}
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            if '"genre":"decision"' not in ligne:
                continue
            d = json.loads(ligne)
            for o in d["options"]:
                if o["option"] == d["choix"] and o["cible"] == d["choix_cible"]:
                    res[(d["pas"], d["equipe"], d["numero"])] = o
                    break
    return res


def vitesse_de_depart(trames, e):
    """
    La vitesse du ballon pendant le premier pas (m/s), ou None si la passe est contrée ou coupée dans ses deux premiers
    pas (le ballon est alors arrêté ou touché : sa vitesse n'est plus celle de la frappe).
    """
    pas = e["pas"]
    if e["issue"] == "contree" or e["pas_fin"] - pas <= 2 or pas not in trames:
        return None
    ax, ay = e["position"]
    b1 = trames[pas][0]
    return math.hypot(b1[0] - ax, b1[1] - ay) / PAS


def vitesses_de_reference(trames, passes):
    """Médiane de la vitesse de départ des passes au sol non contrées, par tranche de 5 m de longueur (pour les passes contrées ou coupées dès le départ)."""
    par = {}
    for e in passes:
        if e["trajectoire"] != "sol":
            continue
        v = vitesse_de_depart(trames, e)
        if v is None or v < 1.0:
            continue
        lg = math.hypot(e["point_vise"][0] - e["position"][0], e["point_vise"][1] - e["position"][1])
        par.setdefault(int(lg // 5), []).append(v)
    return {k: sorted(v)[len(v) // 2] for k, v in par.items()}


def points_du_ballon(trames, e, ref):
    """
    Les points (temps, x, y) du ballon tel que le porteur peut le prévoir à la frappe, SANS regarder si la passe a été
    coupée ensuite (sinon toute passe interceptée aurait un défenseur « à temps » : celui qui l'a prise).
    - Passe au sol : une ligne droite du passeur au point visé, à la vitesse du premier pas du
      ballon (la vitesse de départ, que le passeur connaît ; le ballon ralentit ensuite, donc cette borne est basse : elle
      voit moins de coupes qu'il n'y en a). On s'arrête à 3 m du point visé : le dernier bout est la réception, que
      le receveur dispute (le terme de réception du porteur), pas une coupe.
    - Passe lobée : le vol réel, seulement les pas où le ballon est à 1,0 m ou moins du sol (au-delà, seule la tête
      touche) ; ces premiers pas ne dépendent pas de la fin de la passe.
    """
    pas, fin = e["pas"], e["pas_fin"]
    ax, ay = e["position"]
    bx, by = e["point_vise"]
    longueur = math.hypot(bx - ax, by - ay)
    points = []
    if e["trajectoire"] == "sol":
        vit = vitesse_de_depart(trames, e)
        if vit is None:
            vit = ref.get(int(longueur // 5))
        if vit is None or vit < 1.0 or longueur <= 0.0:
            return points
        ux, uy = (bx - ax) / longueur, (by - ay) / longueur
        t = PAS
        while vit * t <= longueur - 3.0:
            points.append((t, ax + ux * vit * t, ay + uy * vit * t))
            t += PAS
        return points
    for k in range(pas, fin + 1):
        if k not in trames:
            break
        bal = trames[k][0]
        if bal[2] <= HAUTEUR_PIED:
            points.append(((k - pas + 1) * PAS, bal[0], bal[1]))
    return points


def mesurer(graine, trames, passes, decisions):
    lignes = []
    ref = vitesses_de_reference(trames, passes)
    for e in passes:
        pas, eq = e["pas"], e["equipe"]
        adv = 2 if eq == "A" else 1          # indice du dictionnaire des adversaires dans la trame
        if pas - 2 not in trames or pas - 1 not in trames or e["pas_fin"] not in trames:
            continue
        a0 = trames[pas - 2][adv]
        a1 = trames[pas - 1][adv]
        ax, ay = e["position"]
        bx, by = e["point_vise"]
        points = points_du_ballon(trames, e, ref)
        d_min, e_arret, e_elan, e_pi = 1e9, 1e9, 1e9, 1e9
        ecran = False
        for num, (px, py) in a1.items():
            if num == 1:
                continue
            d_min = min(d_min, dist_segment(px, py, ax, ay, bx, by))
            # Écran (R250) : à « lobee.ecran_distance » (3 m) du passeur ou moins, devant lui, à « lobee.ecran_largeur » (1,5 m) ou moins de sa ligne.
            if (math.hypot(px - ax, py - ay) <= ECRAN_DISTANCE and (px - ax) * (bx - ax) + (py - ay) * (by - ay) > 0.0
                    and dist_segment(px, py, ax, ay, bx, by) <= ECRAN_LARGEUR):
                ecran = True
            vx, vy = (px - a0[num][0]) / PAS, (py - a0[num][1]) / PAS
            qx, qy = px + vx * REACTION, py + vy * REACTION
            for t, x, y in points:
                ea = REACTION + course_arretee(math.hypot(px - x, py - y) - RAYON) - t
                if ea < e_arret:
                    e_arret = ea
                dq = math.hypot(x - qx, y - qy)
                s0 = 0.0
                if dq > 0.0:
                    s0 = (vx * (x - qx) + vy * (y - qy)) / dq
                    s0 = s0 if s0 > 0.0 else 0.0
                ee = REACTION + course_lancee(dq - RAYON, s0) - t
                if ee < e_elan:
                    e_elan = ee
                # Modèle de la défense projetée du dépôt (ValeurDuJeu.TempsDeCourse) : réaction sans bouger, puis course
                # lancée depuis sa place avec sa vitesse du moment vers le point.
                dd = math.hypot(x - px, y - py)
                v0 = 0.0
                if dd > 0.0:
                    v0 = (vx * (x - px) + vy * (y - py)) / dd
                    v0 = v0 if v0 > 0.0 else 0.0
                ep = REACTION + course_lancee(dd - RAYON, v0) - t
                if ep < e_pi:
                    e_pi = ep
        o = decisions.get((pas, eq, e["joueur"]))
        lignes.append({
            "graine": graine, "pas": pas, "equipe": eq, "passeur": e["joueur"], "receveur": e["vise"],
            "trajectoire": e["trajectoire"], "issue": e["issue"],
            "longueur": math.hypot(bx - ax, by - ay),
            "d_ligne": d_min, "ecran": ecran, "e_arret": e_arret, "e_elan": e_elan, "e_pi": e_pi,
            "p": o["p"] if o else None,
            "f": o["fermeture"] if o else None,
        })
    return lignes


CLASSES = [
    ("toutes les passes", lambda r: True),
    ("adversaire à 3 m ou moins de la ligne", lambda r: r["d_ligne"] <= 3.0),
    ("adversaire à 2 m ou moins de la ligne", lambda r: r["d_ligne"] <= 2.0),
    ("adversaire à 1 m ou moins de la ligne", lambda r: r["d_ligne"] <= 1.0),
    ("ligne déjà coupée, départ arrêté (e_arret <= 0)", lambda r: r["e_arret"] <= 0.0),
    ("ligne coupée par l'élan (e_elan <= 0)", lambda r: r["e_elan"] <= 0.0),
    ("ligne coupée avec la vitesse du moment après la réaction (e_pi <= 0, modèle Π du dépôt)", lambda r: r["e_pi"] <= 0.0),
    ("coupée par l'élan, pas par le départ arrêté (e_elan <= 0 et e_arret > 0,3)", lambda r: r["e_elan"] <= 0.0 and r["e_arret"] > 0.3),
    ("à moins de 0,3 s de la coupe par l'élan (e_elan <= 0,3)", lambda r: r["e_elan"] <= 0.3),
    ("ligne libre (d_ligne > 3 m et e_elan > 0,3)", lambda r: r["d_ligne"] > 3.0 and r["e_elan"] > 0.3),
    ("écran : adversaire de champ à 3 m du passeur, devant lui, à 1,5 m de la ligne (R250)", lambda r: r["ecran"]),
    ("sans écran, adversaire à 6 m ou moins de la ligne", lambda r: not r["ecran"] and r["d_ligne"] <= 6.0),
]


def tableau(lignes, titre):
    out = ["", titre, "%-78s %6s %8s %17s %8s %8s" % ("classe", "passes", "par éq.", "reçue [Wilson 95 %]", "p moyen", "interc.")]
    n_matchs = len({r["graine"] for r in lignes}) * 2
    for nom, f in CLASSES:
        sel = [r for r in lignes if f(r)]
        n = len(sel)
        if n == 0:
            out.append("%-78s %6d" % (nom, 0))
            continue
        k = sum(1 for r in sel if r["issue"] == "recue")
        ki = sum(1 for r in sel if r["issue"] == "interceptee")
        lo, hi = wilson(k, n)
        ps = [r["p"] for r in sel if r["p"] is not None]
        out.append("%-78s %6d %8.1f %5.1f %% [%4.1f ; %4.1f] %8s %7.1f %%" % (
            nom, n, n / n_matchs, 100.0 * k / n, 100 * lo, 100 * hi, ("%.3f" % (sum(ps) / len(ps))) if ps else "-", 100.0 * ki / n))
    return out


def main():
    args = sys.argv[1:]
    csv = None
    if args and args[0] == "--csv":
        csv = args[1]
        args = args[2:]
    toutes = []
    for i in range(0, len(args), 2):
        trames, passes = lire_journal(args[i])
        decisions = lire_decisions(args[i + 1])
        graine = int(args[i].split("match-")[-1].split(".")[0])
        toutes.extend(mesurer(graine, trames, passes, decisions))
        print("graine %d : %d passes du jeu lues" % (graine, len(passes)), file=sys.stderr)
    issues = {}
    for r in toutes:
        issues[r["issue"]] = issues.get(r["issue"], 0) + 1
    sortie = ["Issues des passes du jeu : " + ", ".join("%s %d" % (k, v) for k, v in sorted(issues.items()))]
    sortie += tableau(toutes, "Toutes les passes du jeu (sol et lobées)")
    sortie += tableau([r for r in toutes if r["trajectoire"] == "sol"], "Passes au sol")
    sortie += tableau([r for r in toutes if r["trajectoire"] == "lobee"], "Passes lobées (seul le début du vol, à 1 m ou moins du sol, compte pour e_arret et e_elan)")
    print("\n".join(sortie))
    if csv:
        cles = ["graine", "pas", "equipe", "passeur", "receveur", "trajectoire", "issue", "longueur", "d_ligne", "ecran", "e_arret", "e_elan", "e_pi", "p", "f"]
        with open(csv, "w", encoding="utf-8") as f:
            f.write(";".join(cles) + "\n")
            for r in toutes:
                f.write(";".join(("%.3f" % r[c]) if isinstance(r[c], float) else str(r[c]) for c in cles) + "\n")


main()

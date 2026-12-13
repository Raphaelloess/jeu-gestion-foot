#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Proposition du 2026-12-12 (design-technique) : specs/moteur-de-match/propositions/2026-12-12-joueurs-au-ballon.md

À lancer depuis la racine du dépôt :

    python3 specs/moteur-de-match/calculs/joueurs_au_ballon.py

Python 3.8 ou plus, sans bibliothèque à installer. Il réutilise course.py (R8, R9), ballon.py (R12, R52) et
course_sol.py (point d'accès de la variante 2.1e retouchée : « là en attaque » et n_attente).

ÉTAT : écrit par design-technique, qui n'a aucun outil pour exécuter un programme. Première version lancée par le
CEO le 2026-12-12 : « RÉSULTAT : aucun écart » (sortie dans joueurs_au_ballon-sortie.txt).
RETOUCHÉ LE 2026-12-12 (consigne du CTO, étape 1), PAS RELANCÉ : section 1 avec le filtre « avant le receveur »
(est candidat seulement l'adversaire dont le point d'accès a une abscisse sur la trajectoire strictement inférieure
à celle du point d'accès du partenaire visé ; si le visé n'a pas de point, pas de filtre), pour k = 1 et k = 2,
et une variante 1b (B8 et B9 rapprochés de la ligne) où le filtre laisse des candidats. Les valeurs écrites des
nouveaux contrôles viennent de la première sortie (pas des points) et de la géométrie seule.
Les autres nombres sont affichés sans contrôle : ce sont les « VALEURS À REPORTER », à recopier dans la spécification.

Section 1 (sujet 1, « au plus k joueurs au ballon ») : une passe au sol de 20,9 m, un bloc de dix adversaires.
  Pour chacun : son point d'accès (variante 2.1e retouchée), le pas où le ballon y arrive, son choix.
  Avant (R57 d'aujourd'hui) : tous ceux qui ont un point courent. Après : les k premiers du classement.
Section 2 (sujet 2, « passes coupées dès la frappe ») : un presseur immobile à d mètres du passeur, sous l'angle θ
  (0 = devant, dans l'axe de la passe ; 180 = derrière). Premier contact pendant les 4 premiers pas (0,4 s),
  avec R58 d'aujourd'hui puis avec la proposition (rayon réduit pendant la réaction). Part des directions où il
  touche, chance de contrôle de R59, fermeture f de R37 avant et après la variante (b).

Simplifications, dites telles quelles :
- Les adversaires sont immobiles pendant leur réaction (7 pas à anticipation 50 depuis la tâche 2.2e, 3 avant), puis cherchent leur point
  depuis la même position. Attributs à 50. Pas de bord du terrain.
- Le receveur A10 reste immobile ; son contact est le premier pas où le ballon passe à 1 m de lui.
- Dans la section 2, le presseur ne bouge pas (il vient de se poser sur le porteur).
"""

import math
import sys

import ballon
import course
import course_sol as cs
import defense

DT = 0.1
RAYON = 1.0                 # controle.rayon
RAYON_SURPRIS = 0.4         # controle.rayon_surpris, proposé
# Tâche 2.2e (R57, « Le temps de réaction ») : lue dans agents.json, 0,7 s à anticipation 50, soit 7 pas (3 avant).
REACTION_PAS = defense.reaction_en_pas(50)
MARGE_ATTENTE = 0.1         # chasse.marge_attente
EPS = 1e-9

fr = course.fr


# ---------------------------------------------------------------------------------------- section 1

DEPART = (0.0, 0.0)
RECEVEUR = ("A10", (20.0, 6.0))
DEFENSEURS = [
    ("B2", (23.0, -12.0)), ("B3", (25.0, -3.0)), ("B4", (25.0, 4.0)), ("B5", (23.0, 13.0)),
    ("B6", (9.0, -11.0)), ("B7", (1.6, -1.2)), ("B8", (8.0, 5.5)), ("B9", (10.0, 13.0)),
    ("B10", (-7.0, -4.0)), ("B11", (-7.0, 5.0)),
]
PAS_TRAJECTOIRE = 150


def numero(nom):
    return int(nom[1:])


def passe_type():
    vise = RECEVEUR[1]
    d = cs.distance(DEPART, vise)
    u = ((vise[0] - DEPART[0]) / d, (vise[1] - DEPART[1]) / d)
    v0 = ballon.vitesse_de_frappe(d, "nouveau", 9.0)
    traj, vit = cs.trajectoire(DEPART, u, v0, PAS_TRAJECTOIRE)
    return d, v0, traj, vit


def pas_d_arret(vit):
    for t, w in enumerate(vit):
        if w <= 0.0:
            return t
    return None


def contact_receveur(traj):
    p = RECEVEUR[1]
    for t in range(1, len(traj)):
        if cs.distance_au_segment(p, traj[t - 1], traj[t]) <= RAYON + EPS:
            return t
    return None


def abscisse(traj, pas):
    """Abscisse du point traj[pas] sur la trajectoire : distance parcourue par le ballon depuis la frappe (traj[0]).
    Ce n'est pas le u du repère d'équipe."""
    s = 0.0
    for t in range(1, pas + 1):
        s += cs.distance(traj[t - 1], traj[t])
    return s


def point_du_vise(traj):
    """Point d'accès du partenaire visé (variante 2.1e retouchée), cherché comme celui des adversaires, au pas REACTION_PAS.
    Rend (pas, abscisse) ou (None, None)."""
    j = course.Joueur(RECEVEUR[1][0], RECEVEUR[1][1])
    k, _att, _nw = cs.point_retouche(j, traj[REACTION_PAS:])
    if k is None:
        return None, None
    return REACTION_PAS + k, abscisse(traj, REACTION_PAS + k)


def candidats(traj, defenseurs=None):
    """Chaque adversaire cherche son point au pas REACTION_PAS, sur la trajectoire qui reste."""
    reste = traj[REACTION_PAS:]
    lignes = []
    for nom, pos in (DEFENSEURS if defenseurs is None else defenseurs):
        j = course.Joueur(pos[0], pos[1])
        k, att, nw = cs.point_retouche(j, reste)
        if k is None:
            lignes.append({"nom": nom, "pos": pos, "point": None})
            continue
        choix = cs.choisir_retouche(att, nw, k, MARGE_ATTENTE)
        q = reste[k]
        lignes.append({"nom": nom, "pos": pos, "point": q, "pas": REACTION_PAS + k, "u": abscisse(traj, REACTION_PAS + k),
                       "distance": cs.distance(pos, q), "choix": choix, "n_attente": nw, "la": att})
    return lignes


def retenus(lignes, k, u_vise=None):
    """Règle : les k premiers par (pas du ballon au point, distance au point, numéro). Personne ne court encore : le
    critère « celui qui court déjà » ne joue pas. Filtre (2026-12-12) : si u_vise n'est pas None, seuls les adversaires
    dont le point a une abscisse strictement inférieure à u_vise sont candidats."""
    avec = [l for l in lignes if l["point"] is not None and (u_vise is None or l["u"] < u_vise - EPS)]
    avec.sort(key=lambda l: (l["pas"], l["distance"], numero(l["nom"])))
    return [l["nom"] for l in avec[:k]]


def noms(liste):
    return ", ".join(liste) if liste else "personne"


def section_1(a_reporter):
    print("=" * 100)
    print("SECTION 1. Au plus k joueurs par équipe au ballon : une passe type")
    print("=" * 100)
    d, v0, traj, vit = passe_type()
    arret = pas_d_arret(vit)
    t_rec = contact_receveur(traj)
    print("Passe au sol de A6 (0 ; 0) vers A10 (20 ; 6) : %s m, frappée à %s m/s." % (fr(d, 2), fr(v0, 2)))
    print("Le ballon s'arrête au pas %s, en (%s ; %s). A10 immobile le touche au pas %s."
          % (arret, fr(traj[-1][0], 2), fr(traj[-1][1], 2), t_rec))
    print("Les adversaires cherchent leur point au pas %d (réaction %s s)." % (REACTION_PAS, fr(defense.reaction_en_secondes(50), 2)))
    print()
    lignes = candidats(traj)
    print("%-4s %-16s %-18s %-5s %-9s %-9s %-8s %s" % ("Qui", "Position", "Point d'accès", "Pas", "Distance",
                                                       "n_attente", "Choix", "Après A10 ?"))
    for l in lignes:
        if l["point"] is None:
            print("%-4s (%s ; %s)  aucun point" % (l["nom"], fr(l["pos"][0], 1), fr(l["pos"][1], 1)))
            continue
        apres = "oui" if (t_rec is not None and l["pas"] > t_rec) else "non"
        print("%-4s %-16s %-18s %-5d %-9s %-9s %-8s %s" % (
            l["nom"], "(%s ; %s)" % (fr(l["pos"][0], 1), fr(l["pos"][1], 1)),
            "(%s ; %s)" % (fr(l["point"][0], 2), fr(l["point"][1], 2)), l["pas"], fr(l["distance"], 2),
            "jamais" if l["n_attente"] is None else str(l["n_attente"]), l["choix"], apres))
    avant = [l["nom"] for l in lignes if l["point"] is not None]
    apres_k1 = retenus(lignes, 1)
    apres_k2 = retenus(lignes, 2)
    apres_rec = [l["nom"] for l in lignes if l["point"] is not None and t_rec is not None and l["pas"] > t_rec]
    print()
    print("AVANT (R57 d'aujourd'hui) : %d courent au ballon : %s" % (len(avant), ", ".join(avant)))
    print("APRÈS, k = 1, sans filtre : %s ; les autres gardent la cible de leur Décision." % noms(apres_k1))
    print("APRÈS, k = 2, sans filtre : %s." % noms(apres_k2))
    print("Points situés après le contact prévu de A10 (le ballon n'y arrive que si A10 le manque) : %s"
          % (", ".join(apres_rec) if apres_rec else "aucun"))

    # Le filtre « avant le receveur » (consigne du CTO, 2026-12-12).
    pas_vise, u_vise = point_du_vise(traj)
    filtre_k1 = retenus(lignes, 1, u_vise)
    filtre_k2 = retenus(lignes, 2, u_vise)
    print()
    print("FILTRE « avant le receveur » : point d'accès de A10 (cherché au pas %d comme les adversaires) : %s"
          % (REACTION_PAS, "aucun (pas de filtre)" if pas_vise is None
             else "pas %d, abscisse %s m sur la trajectoire" % (pas_vise, fr(u_vise, 2))))
    for l in lignes:
        if l["point"] is not None:
            print("  %-4s point au pas %-3d abscisse %s m : %s" % (l["nom"], l["pas"], fr(l["u"], 2),
                  "candidat" if (u_vise is None or l["u"] < u_vise - EPS) else "écarté (pas avant A10)"))
    print("APRÈS, k = 1, avec filtre : %s." % noms(filtre_k1))
    print("APRÈS, k = 2, avec filtre : %s." % noms(filtre_k2))
    print()
    print("Contrôles :")
    course.controle_vrai("au plus 1 retenu pour k = 1", len(apres_k1) <= 1)
    course.controle_vrai("au plus 2 retenus pour k = 2", len(apres_k2) <= 2)
    course.controle_vrai("le premier retenu pour k = 2 est celui de k = 1", apres_k2[:1] == apres_k1[:1])
    course.controle_vrai("le ballon s'arrête dans la trajectoire calculée", arret is not None)
    course.controle_vrai("sans filtre, k = 1 : B4 (première sortie, 2026-12-12)", apres_k1 == ["B4"])
    course.controle_vrai("sans filtre, k = 2 : B4, B5 (première sortie, 2026-12-12)", apres_k2 == ["B4", "B5"])
    course.controle_vrai("A10 a un point d'accès, au plus tard au pas de son contact immobile (%s)" % t_rec,
                         pas_vise is not None and t_rec is not None and pas_vise <= t_rec)
    course.controle_vrai("tous les points des adversaires sont au pas 18 ou après (première sortie)",
                         all(l["pas"] >= 18 for l in lignes if l["point"] is not None))
    course.controle_vrai("avec filtre, k = 1 : personne ne court", filtre_k1 == [])
    course.controle_vrai("avec filtre, k = 2 : personne ne court", filtre_k2 == [])
    a_reporter.append("Section 1 : passe %s m à %s m/s ; arrêt au pas %s ; contact de A10 au pas %s"
                      % (fr(d, 2), fr(v0, 2), arret, t_rec))
    a_reporter.append("Section 1 : avant, %d au ballon (%s) ; sans filtre, k = 1 : %s ; k = 2 : %s ; points après A10 : %s"
                      % (len(avant), ", ".join(avant), noms(apres_k1), noms(apres_k2),
                         ", ".join(apres_rec) if apres_rec else "aucun"))
    a_reporter.append("Section 1, filtre : point d'accès de A10 %s ; avec filtre, k = 1 : %s ; k = 2 : %s"
                      % ("aucun" if pas_vise is None else "au pas %d, abscisse %s m" % (pas_vise, fr(u_vise, 2)),
                         noms(filtre_k1), noms(filtre_k2)))
    for l in lignes:
        if l["point"] is not None:
            a_reporter.append("  %s : point au pas %d, abscisse %s m, à %s m, %s" % (l["nom"], l["pas"], fr(l["u"], 2),
                                                                             fr(l["distance"], 2), l["choix"]))
        else:
            a_reporter.append("  %s : aucun point" % l["nom"])

    # Variante 1b : B8 et B9 rapprochés de la ligne de passe, avant A10 (à 0,77 et 0,67 m de la droite de passe).
    # Elle sert au test 2 du développeur : le filtre laisse alors des candidats, et k les départage.
    print()
    print("VARIANTE 1b : B8 en (10 ; 3,8) et B9 en (14 ; 4,9), à moins d'1 m de la ligne de passe, avant A10 ; le reste inchangé.")
    variante = [(nom, {"B8": (10.0, 3.8), "B9": (14.0, 4.9)}.get(nom, pos)) for nom, pos in DEFENSEURS]
    lignes_b = candidats(traj, variante)
    for l in lignes_b:
        if l["nom"] in ("B8", "B9") and l["point"] is not None:
            print("  %-4s point au pas %d, abscisse %s m, à %s m, %s" % (l["nom"], l["pas"], fr(l["u"], 2),
                                                                     fr(l["distance"], 2), l["choix"]))
    b_k1, b_k2 = retenus(lignes_b, 1, u_vise), retenus(lignes_b, 2, u_vise)
    b_sans = retenus(lignes_b, 10)
    print("Variante 1b, avec filtre : k = 1 : %s ; k = 2 : %s. Sans filtre ni plafond (k = 10) : %s."
          % (noms(b_k1), noms(b_k2), noms(b_sans)))
    course.controle_vrai("variante 1b, avec filtre, k = 1 : B8 (le ballon passe devant lui en premier)", b_k1 == ["B8"])
    course.controle_vrai("variante 1b, avec filtre, k = 2 : B8, B9", b_k2 == ["B8", "B9"])
    a_reporter.append("Section 1, variante 1b : avec filtre, k = 1 : %s ; k = 2 : %s ; %s"
                      % (noms(b_k1), noms(b_k2),
                         " ; ".join("%s point au pas %d, abscisse %s m, %s" % (l["nom"], l["pas"], fr(l["u"], 2), l["choix"])
                                    for l in lignes_b if l["nom"] in ("B8", "B9") and l["point"] is not None)))


# ---------------------------------------------------------------------------------------- section 2

PAS_FENETRE = 4             # 0,4 s, la fenêtre de la source R19 (3,12 % des passes touchées par un adversaire)


def premier_contact(p, traj, rayon_du_pas):
    for t in range(1, PAS_FENETRE + 1):
        if cs.distance_au_segment(p, traj[t - 1], traj[t]) <= rayon_du_pas(t) + EPS:
            return t
    return None


def rayon_aujourdhui(_t):
    return RAYON


def rayon_propose(t):
    return RAYON_SURPRIS if t <= REACTION_PAS else RAYON


def presseur(d, theta):
    a = math.radians(theta)
    return (d * math.cos(a), d * math.sin(a))


def part_des_directions(d, traj, rayon_du_pas):
    n = 0
    for theta in range(360):
        if premier_contact(presseur(d, theta), traj, rayon_du_pas) is not None:
            n += 1
    return n


def fermeture(p, D, variante_b):
    """R37 : f = borner01(1 − dseg / passe.couloir_ouvert). Variante (b) : un adversaire au niveau ou derrière le ballon ne compte pas."""
    ux, uy = D[0], D[1]
    longueur = math.hypot(ux, uy)
    projection = (p[0] * ux + p[1] * uy) / longueur
    if variante_b and projection <= EPS:
        return 0.0
    return course.borner(1.0 - cs.distance_au_segment(p, (0.0, 0.0), D) / 3.0, 0.0, 1.0)


def section_2(a_reporter):
    print()
    print("=" * 100)
    print("SECTION 2. Les passes coupées dès la frappe : un presseur collé au passeur")
    print("=" * 100)
    passes = {}
    for longueur in (10.0, 20.0):
        v0 = ballon.vitesse_de_frappe(longueur, "nouveau", 9.0)
        traj, vit = cs.trajectoire((0.0, 0.0), (1.0, 0.0), v0, PAS_FENETRE + 1)
        passes[longueur] = (v0, traj, vit)
        print("Passe de %s m vers (%s ; 0) : frappée à %s m/s ; premier pas %s m, pas suivants %s m et %s m."
              % (fr(longueur, 0), fr(longueur, 0), fr(v0, 2), fr(traj[1][0], 2),
                 fr(traj[2][0] - traj[1][0], 2), fr(traj[3][0] - traj[2][0], 2)))
    print()
    print("Premier contact du presseur (pas depuis la frappe, la frappe étant le pas 1), passe de 20 m :")
    print("%-6s %-6s %-12s %s" % ("d (m)", "θ (°)", "aujourd'hui", "proposition (0,4 m pendant 3 pas)"))
    _v0, traj20, vit20 = passes[20.0]
    for d in (0.3, 0.5, 0.77, 1.0):
        for theta in (0, 30, 45, 60, 90, 135, 180):
            p = presseur(d, theta)
            a = premier_contact(p, traj20, rayon_aujourdhui)
            b = premier_contact(p, traj20, rayon_propose)
            print("%-6s %-6d %-12s %s" % (fr(d, 2), theta, "-" if a is None else "pas %d" % a,
                                         "-" if b is None else "pas %d" % b))
    print()
    print("Part des 360 directions (1 degré) où le presseur touche pendant les 0,4 s :")
    attendus_propose = {0.3: 360, 0.5: 107, 0.77: 63, 1.0: 47}
    for longueur in (10.0, 20.0):
        _v0, traj, _vit = passes[longueur]
        for d in (0.3, 0.5, 0.77, 1.0):
            n_auj = part_des_directions(d, traj, rayon_aujourdhui)
            n_pro = part_des_directions(d, traj, rayon_propose)
            print("  passe %s m, d = %s m : aujourd'hui %d / 360 (%s %%), proposition %d / 360 (%s %%)"
                  % (fr(longueur, 0), fr(d, 2), n_auj, fr(100.0 * n_auj / 360, 1), n_pro, fr(100.0 * n_pro / 360, 1)))
            course.controle("aujourd'hui, passe %s m, d = %s" % (fr(longueur, 0), fr(d, 2)), n_auj, 360)
            course.controle("proposition, passe %s m, d = %s" % (fr(longueur, 0), fr(d, 2)), n_pro, attendus_propose[d])
    n77 = part_des_directions(0.77, traj20, rayon_propose)
    estime = 230.0 * n77 / 360.0
    print()
    print("Match 42 : 230 passes au sol coupées par un adversaire au pas de la frappe ou au suivant (d médiane 0,77 m).")
    print("Si les presseurs étaient répartis au hasard autour du passeur : environ %s coupées avec la proposition,"
          " soit %s %% des 1 100 passes au sol (repère R19 : 3,12 %% touchées par un adversaire en 0,4 s)."
          % (fr(estime, 0), fr(100.0 * estime / 1100.0, 1)))
    a_reporter.append("Section 2 : à 0,77 m, %d directions sur 360 touchent avec la proposition ; ~%s coupées sur 1 100 (%s %%)"
                      % (n77, fr(estime, 0), fr(100.0 * estime / 1100.0, 1)))

    # R59 : ce que devient une passe coupée par le presseur à 0,77 m, de face.
    t = premier_contact(presseur(0.77, 0), traj20, rayon_aujourdhui)
    w = vit20[t]
    pression = 1.0 - 0.77 / 4.0
    p = 0.95 - 0.02 * max(0.0, w - 14.0) - 0.15 * pression - 0.25
    print()
    print("R59 pour le presseur à 0,77 m, de face, passe de 20 m : ballon à %s m/s au contact (pas %d), pression %s,"
          " chance du contrôle %s : interceptée %s fois sur 100, contrée sinon." % (fr(w, 2), t, fr(pression, 3), fr(p, 3), fr(100 * p, 0)))
    a_reporter.append("Section 2 : R59, presseur de face à 0,77 m : ballon %s m/s, chance %s" % (fr(w, 2), fr(p, 3)))

    # R37 : la fermeture que voit le porteur.
    print()
    print("R37, fermeture f de la ligne vers (20 ; 0) pour un presseur à 0,77 m (passe.couloir_ouvert = 3 m) :")
    print("%-6s %-12s %s" % ("θ (°)", "aujourd'hui", "variante (b)"))
    for theta in (0, 30, 45, 60, 90, 135, 180):
        p_ = presseur(0.77, theta)
        print("%-6d %-12s %s" % (theta, fr(fermeture(p_, (20.0, 0.0), False), 3), fr(fermeture(p_, (20.0, 0.0), True), 3)))
    course.controle("f aujourd'hui, θ = 180", fermeture(presseur(0.77, 180), (20.0, 0.0), False), 1.0 - 0.77 / 3.0, 1e-9)
    course.controle("f aujourd'hui, θ = 90", fermeture(presseur(0.77, 90), (20.0, 0.0), False), 1.0 - 0.77 / 3.0, 1e-6)
    course.controle("f variante (b), θ = 180", fermeture(presseur(0.77, 180), (20.0, 0.0), True), 0.0, 1e-9)
    course.controle("f aujourd'hui, θ = 0", fermeture(presseur(0.77, 0), (20.0, 0.0), False), 1.0, 1e-9)


def main():
    a_reporter = []
    section_1(a_reporter)
    section_2(a_reporter)
    print()
    print("=" * 100)
    print("VALEURS À REPORTER (dans la proposition, par le CEO)")
    for ligne in a_reporter:
        print("  " + ligne)
    print()
    if course.ECARTS == 0:
        print("RÉSULTAT : aucun écart")
    else:
        print("RÉSULTAT : %d écart(s) : renvoyer la sortie à design-technique" % course.ECARTS)
    return 0 if course.ECARTS == 0 else 1


if __name__ == "__main__":
    sys.exit(main())

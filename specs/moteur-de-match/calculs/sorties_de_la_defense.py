#!/usr/bin/env python3
"""R224 (lot 23, les sorties de la défense) : où part le ballon que la défense renvoie ?

Trois gestes de l'équipe qui défend, lus dans le journal d'un match (un journal par graine ; ils s'additionnent) :
  - le DÉGAGEMENT DE LA TÊTE (ligne « tete », issue « degagement » : R110, R111), avec ou sans duel ;
  - le TIR CONTRÉ (ligne « tir », issue « contre » : R55), au pas du contre (« pas_fin ») ;
  - l'ARRÊT REPOUSSÉ du gardien (ligne « arret », issue « repousse » : R204).

Pour chacun, le ballon est suivi dans les trames, du pas du geste jusqu'au premier pas où il n'est plus libre (un
joueur le tient, ou il est mort) ou jusqu'au contact suivant (contrôle, tête, arrêt, tir contré). On lit :
  - la DIRECTION du départ, dans le repère de l'équipe qui défend : « vers le terrain » (il s'éloigne de sa ligne de
    but) ou « vers sa ligne de but » ; « vers la touche » (il s'éloigne de l'axe) ou « vers l'axe » ;
  - la DISTANCE parcourue (médiane, plus petite, plus grande) et la VITESSE au sol du ballon juste après le geste ;
  - la FIN : corner, six mètres, touche, but, repris par la défense, repris par l'attaque.
Et, pour les arrêts : captés et repoussés, avec la vitesse du tir arrêté (champ « vitesse » de la ligne « tir »).
Et, pour les têtes de dégagement : la distance à sa propre ligne de but au moment de la tête.
Et, pour les CENTRES DU JEU (ligne « centre », ni corner ni coup franc) : qui touche le ballon le premier, et comment
(contrôle du pied, tête, mains du gardien).

PARTIE 2, avec --balayage (le fichier écrit par « ./simu balayage --plan lot-23 --graines 1-4 --nom r224-essai ») : une
ligne par configuration (« SANS R224 », « AVEC R224 »), moyennes par équipe et par match : corners, tirs, cadrés,
contrés, buts, arrêts captés et repoussés, centres du jeu et part reçue, penaltys, passes.

Lancer, depuis la racine du dépôt :
    python3 specs/moteur-de-match/calculs/sorties_de_la_defense.py jeu/sorties/matchs/match-1.journal.jsonl
    python3 specs/moteur-de-match/calculs/sorties_de_la_defense.py --balayage jeu/sorties/balayage/r224-essai.csv
"""
import csv
import json
import math
import statistics
import sys
from collections import Counter

SUITE_MAX = 100          # pas (10 secondes) : au-delà, le ballon n'est plus « la suite » du geste
LONGUEUR = 105.0
PAS_PAR_SECONDE = 10
CONTACTS = ("controle", "tete", "arret")
FINS = ("corner", "six mètres", "touche", "but", "repris par la défense", "repris par l'attaque", "encore libre")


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


def lire(chemin):
    """Rend les trames (pas -> ballon), les événements rangés par pas, et le sens de chaque équipe par période."""
    ballons, evenements, sens = {}, [], []
    with open(chemin, encoding="utf-8") as f:
        for ligne in f:
            d = json.loads(ligne)
            if d.get("type") == "trame":
                b = d["ballon"]
                ballons[d["pas"]] = (b["position"][0], b["position"][1], b["etat"], b.get("hauteur", 0.0))
            elif d.get("type") == "evenement":
                evenements.append(d)
                if d["genre"] == "debut_de_periode":
                    sens.append((d["pas"], d["sens"]))
    return ballons, evenements, sens


def sens_de(sens, pas, equipe):
    """+1 si l'équipe attaque vers les x positifs à ce pas (elle défend alors la ligne x = −longueur / 2)."""
    courant = sens[0][1]
    for debut, s in sens:
        if debut <= pas:
            courant = s
    return courant[equipe]


def suivre(ballons, evenements_par_pas, pas, equipe):
    """Du pas du geste au premier pas où le ballon n'est plus libre, ou au contact suivant. Rend (départ, arrivée, fin)."""
    depart = ballons.get(pas)
    if depart is None:
        return None
    dernier, fin = depart, "encore libre"
    for p in range(pas + 1, pas + SUITE_MAX + 1):
        b = ballons.get(p)
        if b is None:
            break
        dernier = b
        evs = evenements_par_pas.get(p, ())
        mort = next((e for e in evs if e["genre"] == "ballon_mort"), None)
        if mort is not None:
            if mort["issue"] == "sortie_de_but":
                fin = "six mètres" if mort.get("equipe_remise") == equipe else "corner"
            elif mort["issue"] == "touche":
                fin = "touche"
            elif mort["issue"] == "but":
                fin = "but"
            else:
                fin = "encore libre"
            break
        contact = next((e for e in evs if e["genre"] in CONTACTS or (e["genre"] == "possession" and e.get("issue") != "remise")), None)
        if contact is not None and contact.get("equipe") is not None:
            fin = "repris par la défense" if contact["equipe"] == equipe else "repris par l'attaque"
            break
        if b[2] != "libre":
            break
    # La vitesse au sol du ballon juste après le geste (entre les deux trames qui suivent), en m/s ; rien s'il est déjà repris.
    b1, b2 = ballons.get(pas + 1), ballons.get(pas + 2)
    vitesse = math.hypot(b2[0] - b1[0], b2[1] - b1[1]) * PAS_PAR_SECONDE if b1 and b2 and b1[2] == "libre" and b2[2] == "libre" else None
    return depart, dernier, fin, vitesse


def premier_contact(centre, evenements_par_pas):
    """Qui touche un centre le premier, et comment : lu sur « touche_par » et sur les événements du pas « pas_fin »."""
    par = centre.get("touche_par")
    if par is None:
        return "personne (sorti ou sans suite)"
    evs = evenements_par_pas.get(centre.get("pas_fin"), ())
    genres = {(e["genre"], e.get("issue")) for e in evs if e.get("equipe") == par["equipe"] and e.get("joueur") == par["numero"]}
    if par["equipe"] == centre["equipe"]:
        return "l'attaque, de la tête" if any(g == "tete" for g, _ in genres) else "l'attaque, du pied"
    if ("possession", "gardien") in genres or ("arret", "capte") in genres:
        return "le gardien, dans ses mains"
    if any(g == "tete" for g, _ in genres):
        return "un défenseur, de la tête"
    if ("controle", "rate") in genres:
        return "un défenseur, du pied, contrôle raté"
    if ("controle", "reussi") in genres:
        return "un défenseur, du pied, contrôle réussi"
    return "un défenseur, autrement"


class Famille:
    def __init__(self, nom):
        self.nom = nom
        self.n = 0
        self.fins = Counter()
        self.vers_sa_ligne = 0
        self.vers_la_touche = 0
        self.distances = []
        self.a_sa_ligne = []
        self.vitesses = []
        self.exemples = []

    def ajouter(self, sens, depart, arrivee, fin, vitesse, graine, pas):
        if vitesse is not None:
            self.vitesses.append(vitesse)
        # Repère de l'équipe qui défend : u = distance à sa ligne de but ; l'écart à l'axe est |y|.
        du = sens * (arrivee[0] - depart[0])
        ecart = abs(arrivee[1]) - abs(depart[1])
        self.n += 1
        self.fins[fin] += 1
        if du < 0:
            self.vers_sa_ligne += 1
        if ecart > 0:
            self.vers_la_touche += 1
        self.distances.append(math.hypot(arrivee[0] - depart[0], arrivee[1] - depart[1]))
        self.a_sa_ligne.append(LONGUEUR / 2 + sens * depart[0])
        if fin == "corner" and len(self.exemples) < 6:
            self.exemples.append((graine, pas))

    def ecrire(self):
        print(f"\n{self.nom} : {self.n}")
        if self.n == 0:
            return
        d = sorted(self.distances)
        print(f"  direction : vers sa ligne de but {part(self.vers_sa_ligne, self.n)} ; vers la touche {part(self.vers_la_touche, self.n)}")
        print(f"  distance jusqu'au contact suivant : médiane {statistics.median(d):.1f} m, de {d[0]:.1f} à {d[-1]:.1f} m")
        if self.vitesses:
            print(f"  vitesse au sol du ballon après le geste : médiane {statistics.median(self.vitesses):.1f} m/s ({len(self.vitesses)} ballons encore libres deux pas après)")
        u = sorted(self.a_sa_ligne)
        print(f"  lieu du geste, distance à sa ligne de but : médiane {statistics.median(u):.1f} m, de {u[0]:.1f} à {u[-1]:.1f} m ; à moins de 11 m : {part(sum(1 for x in u if x < 11.0), self.n)}")
        for fin in FINS:
            if self.fins[fin]:
                print(f"  fin, {fin} : {part(self.fins[fin], self.n)}")
        for graine, pas in self.exemples:
            print(f"  à regarder : graine {graine}, {pas // 600:02d}:{pas // 10 % 60:02d} (pas {pas}), corner")


def journaux(chemins):
    tetes_duel, tetes_seul = Famille("Dégagements de la tête, en duel"), Famille("Dégagements de la tête, sans duel")
    contres, repousses = Famille("Tirs contrés"), Famille("Arrêts repoussés")
    captes, vitesses_captes, vitesses_repousses = 0, [], []
    corners, matchs = 0, 0
    centres, premiers = 0, Counter()
    for chemin in chemins:
        ballons, evenements, sens = lire(chemin)
        if not sens:
            continue
        matchs += 1
        graine = "?"
        with open(chemin, encoding="utf-8") as f:
            graine = json.loads(f.readline()).get("graine", "?")
        par_pas = {}
        for e in evenements:
            par_pas.setdefault(e["pas"], []).append(e)
        tirs_par_fin = {e["pas_fin"]: e for e in evenements if e["genre"] == "tir" and "pas_fin" in e}
        for e in evenements:
            genre, issue = e["genre"], e.get("issue")
            if genre == "remise_en_jeu" and e.get("sorte") == "corner":
                corners += 1
            if genre == "centre" and e.get("remise") in ("non", None):
                centres += 1
                premiers[premier_contact(e, par_pas)] += 1
            if genre == "tete" and issue == "degagement":
                famille, pas, equipe = (tetes_duel if e.get("duel") == "oui" else tetes_seul), e["pas"], e["equipe"]
            elif genre == "tir" and issue == "contre" and e.get("contre_par"):
                # Le repère est celui de l'équipe qui défend (l'adversaire du tireur), même si un partenaire du tireur contre.
                famille, pas, equipe = contres, e["pas_fin"], ("B" if e["equipe"] == "A" else "A")
            elif genre == "arret":
                tir = tirs_par_fin.get(e["pas"])
                vitesse = tir.get("vitesse") if tir else None
                if issue == "capte":
                    captes += 1
                    if vitesse is not None:
                        vitesses_captes.append(vitesse)
                    continue
                if vitesse is not None:
                    vitesses_repousses.append(vitesse)
                famille, pas, equipe = repousses, e["pas"], e["equipe"]
            else:
                continue
            suite = suivre(ballons, par_pas, pas, equipe)
            if suite is None:
                continue
            depart, arrivee, fin, vitesse = suite
            famille.ajouter(sens_de(sens, pas, equipe), depart, arrivee, fin, vitesse, graine, pas)
    print(f"{matchs} match(s) lus. Repère : l'équipe qui défend ; « vers sa ligne de but » = le ballon recule vers son but.")
    for f in (tetes_duel, tetes_seul, contres, repousses):
        f.ecrire()
    total = captes + repousses.n
    print(f"\nArrêts du gardien : {total} ; captés {part(captes, total)} ; repoussés {repousses.n}")
    if vitesses_captes:
        print(f"  vitesse des tirs captés : médiane {statistics.median(vitesses_captes):.1f} m/s ({len(vitesses_captes)} tirs)")
    if vitesses_repousses:
        v = sorted(vitesses_repousses)
        print(f"  vitesse des tirs repoussés : médiane {statistics.median(v):.1f} m/s, de {v[0]:.1f} à {v[-1]:.1f} ({len(v)} tirs)")
    print(f"\nCentres du jeu : {centres} ; le premier à toucher le ballon :")
    for nom, k in premiers.most_common():
        print(f"  {nom} : {part(k, centres)}")
    if matchs:
        print(f"\nCorners joués : {corners}, soit {corners / (2 * matchs):.2f} par équipe et par match (réel : 4,7 à 5,4)")
        venus = tetes_duel.fins["corner"] + tetes_seul.fins["corner"] + contres.fins["corner"] + repousses.fins["corner"]
        print(f"  dont venus d'une tête de dégagement {tetes_duel.fins['corner'] + tetes_seul.fins['corner']}, d'un tir contré {contres.fins['corner']}, d'un arrêt repoussé {repousses.fins['corner']} (total {venus})")


def balayage(chemin):
    with open(chemin, encoding="utf-8", newline="") as f:
        lignes = list(csv.DictReader(f, delimiter=";"))
    configurations = []
    for l in lignes:
        if l["configuration"] not in configurations:
            configurations.append(l["configuration"])
    for c in configurations:
        les = sorted((l for l in lignes if l["configuration"] == c and not l.get("erreur")), key=lambda l: int(l["graine"]))
        n = len(les)
        if n == 0:
            continue

        def somme(nom):
            return sum(float(l[nom]) for l in les if l.get(nom) not in (None, ""))

        def moyenne(nom):
            return somme(nom) / (2 * n)

        def liste(nom):
            return ", ".join(f"{float(l[nom]):.0f}" for l in les if l.get(nom) not in (None, ""))

        titre = ("AVEC R224" if "r224-sorties-de-la-defense" in c else "SANS R224") + (" ET R217" if "r217-tir-devie" in c else "")
        print(f"\n{titre} ({n} matchs, graines {', '.join(l['graine'] for l in les)}) ; par équipe et par match :")
        print(f"  corners : {moyenne('corners'):.2f} (réel 4,7 à 5,4) ; par match : {liste('corners')}")
        print(f"  tirs : {moyenne('tirs'):.1f} (cadrés {moyenne('tirs_cadres'):.1f}, contrés {moyenne('tirs_contres'):.1f}) ; par match : {liste('tirs')}")
        print(f"  buts : {moyenne('buts'):.2f} ; par match : {liste('buts')}")
        if "arrets_captes" in les[0]:
            captes, repousses = somme("arrets_captes"), somme("arrets_repousses")
            print(f"  arrêts : {moyenne('arrets'):.1f} ; captés {part(int(captes), int(captes + repousses))} ; repoussés {int(repousses)}")
        else:
            print(f"  arrêts : {moyenne('arrets'):.1f} (fichier d'avant le lot 23 : captés et repoussés non comptés)")
        recus, centres = somme("centres_du_jeu_recus"), somme("centres_du_jeu")
        print(f"  centres du jeu : {centres / (2 * n):.1f} ; reçus {part(int(recus), int(centres))}")
        print(f"  têtes : {moyenne('tetes'):.1f} ; six mètres : {moyenne('six_metres'):.1f} ; touches : {moyenne('touches'):.1f}")
        print(f"  penaltys : {moyenne('penaltys'):.2f} ; passes : {moyenne('passes'):.0f}")


def principal(arguments):
    if not arguments:
        print(__doc__)
        return 1
    if arguments[0] == "--balayage":
        if len(arguments) != 2:
            print("ERREUR : --balayage attend un fichier. Exemple : python3 specs/moteur-de-match/calculs/sorties_de_la_defense.py --balayage jeu/sorties/balayage/r224-essai.csv")
            return 1
        balayage(arguments[1])
        return 0
    journaux(arguments)
    return 0


if __name__ == "__main__":
    sys.exit(principal(sys.argv[1:]))

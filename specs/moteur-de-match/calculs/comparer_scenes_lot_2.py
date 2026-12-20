# -*- coding: utf-8 -*-
"""
Le moteur contre le programme, pour les 35 scènes du lot 2 du cycle 2.6 (S71 à S78 et leurs variantes, R119 à R125).

Écrit le 2026-12-20 par tech-moteur-ia, à la reprise du code du lot 2, pour vérifier une phrase du LISEZMOI : « à chaque
pas, chaque rond bleu est à la même place, avec le même motif, que dans le programme de calcul ».

À lancer depuis la racine du dépôt :
    python3 -I specs/moteur-de-match/calculs/comparer_scenes_lot_2.py

Ce qu'il fait, pour chaque fichier jeu/donnees/situations/s71*.json à s78*.json :
1. il joue la scène avec le moteur (./simu situation <nom> --graine 1 --sans-ouvrir) et lit son journal ;
2. il construit la MÊME scène pour declenchement_pression.py À PARTIR DU FICHIER DE SITUATION (postes, joueurs figés,
   déplacements, ligne imposée, règles allumées, tactique, réglages), et non avec les fonctions s71() à s78() du programme :
   une scène mal recopiée dans le fichier se verrait ;
3. il compare, à chaque pas, la place (à 1,1 cm : les 6 mm du programme plus l'arrondi au centimètre du journal) et le motif
   de chaque joueur de A qui décide.
Une scène dont le porteur est « figé puis libre » (S72 « cote », S75) n'est comparée que jusqu'au dernier pas où il est
figé : le programme ne joue pas la suite, il note seulement la décision du porteur.

Ce qu'on doit voir : une ligne « CONFORME » par scène, puis « RÉSULTAT : 35 scènes comparées, 0 en écart ».
Une ligne « ÉCART » donne le premier pas, le joueur, et les deux places : à porter à design-technique et à tech-moteur-ia.
"""
import contextlib
import glob
import io
import json
import os
import subprocess
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.dirname(os.path.dirname(os.path.dirname(ICI)))
sys.path.insert(0, ICI)
with contextlib.redirect_stdout(io.StringIO()):
    import declenchement_pression as dp  # noqa: E402

TOLERANCE = 0.011
REGLES = {"sortie_couverte": "r119", "angle_de_sortie": "r120", "couvreur_au_point": "r121", "partage_de_la_ligne": "r122",
          "profondeur_de_sortie": "r123", "approche_freinee": "r124", "resserrement_de_la_ligne": "r125",
          "ombre_de_couverture": "r116", "repartition_des_lignes": "r117", "lignes_deja_fermees": "r118"}
# Les deux tactiques des scènes qui changent un curseur lu par le lot (les autres scènes jouent base-442, crans 3).
EFFORT = {"base-442-pressing-5": 5}
SERRAGE = {"base-442-serrage-5": 5}


def point(p):
    return (float(p[0]), float(p[1]))


def scene_du_fichier(o):
    """La scène du programme, lue dans le fichier de situation ; et le dernier pas comparable."""
    deplacements = {(d["qui"]["equipe"], d["qui"]["numero"]): d for d in o.get("deplacements", [])}
    a, b, figes = {}, {}, {}
    fin = o["duree"]
    for j in o["joueurs"]:
        n = j["numero"]
        if j["equipe"] == "A":
            if j["statut"] == "libre":
                a[n] = point(j["poste"])
            else:
                figes[n] = point(j["position"])
        elif j["statut"] == "fige":
            b[n] = dp.fixe(point(j["position"]))
        else:
            d = deplacements[("B", n)]
            depart, arrivee = point(d["depart"]), point(d["arrivee"])
            if depart == arrivee:
                b[n] = dp.fixe(depart)
                fin = min(fin, d["au_pas"] - 1)
            else:
                b[n] = dp.deplace(depart, arrivee, d["du_pas"], d["au_pas"])
    imposee = o.get("lignes_defensives", {}).get("A", {})
    ligne = tuple(n for n in imposee.get("membres", []) if n in a)
    tactique = o["equipes"]["A"]["tactique"]
    sc = dp.scene(o["ballon"]["porteur"]["numero"], b, a, fin,
                  regles={REGLES[r] for r in o.get("regles_allumees", [])}, ligne=ligne, figes=figes,
                  effort=EFFORT.get(tactique, 3), serrage=SERRAGE.get(tactique, 3), reglages=o.get("reglages"))
    if ligne:
        sc["meneur"] = imposee["meneur"]
    return sc, fin


def trames_du_moteur(nom):
    simu = os.path.join(RACINE, "jeu", "simu")
    fait = subprocess.run([simu, "situation", nom, "--graine", "1", "--sans-ouvrir"], capture_output=True, text=True)
    if fait.returncode != 0:
        raise RuntimeError("./simu situation %s a échoué :\n%s%s" % (nom, fait.stdout, fait.stderr))
    trames = {}
    with open(os.path.join(RACINE, "jeu", "sorties", "situations", nom + "-1.journal.jsonl"), encoding="utf-8") as f:
        for ligne in f:
            t = json.loads(ligne)
            if t.get("type") == "trame":
                trames[t["pas"]] = {j["numero"]: j for j in t["joueurs"]["A"]}
    return trames


def main():
    total = ecarts = 0
    for fichier in sorted(glob.glob(os.path.join(RACINE, "jeu", "donnees", "situations", "s7[1-8]*.json"))):
        nom = os.path.basename(fichier)[:-5]
        with open(fichier, encoding="utf-8") as f:
            sc, fin = scene_du_fichier(json.load(f))
        with contextlib.redirect_stdout(io.StringIO()):
            res = dp.jouer(sc)
        trames = trames_du_moteur(nom)
        pire, premier, motifs = 0.0, None, []
        for k in range(1, fin + 1):
            for n, (u, v) in sorted(res["trames"][k - 1].items()):
                j = trames[k][n]
                # Journal : repère du terrain, x = u − 52,5 et y = −v.
                mu, mv = j["position"][0] + 52.5, -j["position"][1]
                e = max(abs(mu - u), abs(mv - v))
                pire = max(pire, e)
                if e > TOLERANCE and premier is None:
                    premier = (k, n, round(u, 3), round(v, 3), mu, mv)
                attendu = res["pas"][k - 1]["motifs"][n]
                if j["motif"] != attendu:
                    motifs.append("pas %d, A%d : programme « %s », moteur « %s »" % (k, n, attendu, j["motif"]))
        total += 1
        conforme = premier is None and not motifs
        ecarts += 0 if conforme else 1
        ligne = "%-8s %-26s pas 1 à %2d : plus grand écart de place %.1f mm" % (
            "CONFORME" if conforme else "ÉCART", nom, fin, 1000.0 * pire)
        if premier is not None:
            ligne += " ; premier écart au pas %d, A%d : programme (%.3f ; %.3f), moteur (%.2f ; %.2f)" % premier
        if motifs:
            ligne += " ; motifs : " + " | ".join(motifs[:5])
        print(ligne.replace(".", ",") if conforme else ligne)
    print("RÉSULTAT : %d scènes comparées, %d en écart" % (total, ecarts))
    return 1 if ecarts else 0


if __name__ == "__main__":
    sys.exit(main())

# -*- coding: utf-8 -*-
"""
S72 « cote » (R120, rotation vers l'intérieur), point M de la spécification du lot 2 : libéré, le porteur part-il vers la
touche avec la règle, et autrement sans elle ? declenchement_pression.py répond « selon la graine » (écart de notes sous le
bruit). Ce programme joue donc la scène avec beaucoup de graines et compte. Un SIGNAL à lire, jamais une cible.

Écrit le 2026-12-20 par tech-moteur-ia, à la reprise du code du lot 2.

À lancer depuis la racine du dépôt (200 graines par défaut, environ quatre minutes) :
    python3 -I specs/moteur-de-match/calculs/s72_cote_selon_la_graine.py
    python3 -I specs/moteur-de-match/calculs/s72_cote_selon_la_graine.py 50        (50 graines)

Pour chaque graine, il joue « s72-cote » (R120 allumée) et « s72-cote-sans-regle », lit le journal, et range la première
conduite du carré 6 après sa libération (il décide à partir du pas 22, sur l'état du pas 21 ; la scène dure 40 pas) :
- « vers la touche » : elle finit plus loin de l'axe que son départ (v plus grand que 15) ;
- « vers l'axe » : elle finit plus près de l'axe ;
- « autre » : aucune conduite avant la fin de la scène (il temporise).
Il compte aussi les scènes où le rond 6 est éliminé en dribble (ligne « duel », issue « defenseur_elimine »).
Les intervalles à 95 % sont ceux de Wilson.
"""
import json
import os
import subprocess
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.dirname(os.path.dirname(os.path.dirname(ICI)))
V_DU_PORTEUR = 15.0


def wilson(k, n, z=1.96):
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    d = 1 + z * z / n
    c = (p + z * z / (2 * n)) / d
    h = z * ((p * (1 - p) / n + z * z / (4 * n * n)) ** 0.5) / d
    return (max(0.0, c - h), min(1.0, c + h))


def pct(k, n):
    bas, haut = wilson(k, n)
    return ("%d sur %d (%.1f %% ; Wilson 95 %% : %.1f à %.1f %%)" % (k, n, 100.0 * k / n, 100 * bas, 100 * haut)).replace(".", ",")


def jouer(nom, graine):
    simu = os.path.join(RACINE, "jeu", "simu")
    fait = subprocess.run([simu, "situation", nom, "--graine", str(graine), "--sans-ouvrir"], capture_output=True, text=True)
    if fait.returncode != 0:
        raise RuntimeError("./simu situation %s --graine %d a échoué :\n%s%s" % (nom, graine, fait.stdout, fait.stderr))
    base = os.path.join(RACINE, "jeu", "sorties", "situations", "%s-%d" % (nom, graine))
    premiere, elimine = "autre", False
    with open(base + ".journal.jsonl", encoding="utf-8") as f:
        evenements = [e for e in map(json.loads, f) if e.get("type") == "evenement"]
    for e in sorted(evenements, key=lambda e: e["pas"]):
        if e["genre"] == "duel" and e.get("issue") == "defenseur_elimine":
            elimine = True
        if premiere == "autre" and e["genre"] == "conduite" and e.get("equipe") == "B" and e.get("joueur") == 6:
            # Journal : y = −v ; le porteur part de v = 15.
            premiere = "vers la touche" if -e["arrivee"][1] > V_DU_PORTEUR else "vers l'axe"
    # Les pages et les journaux des graines ne servent plus : on ne laisse pas grossir sorties/.
    for suffixe in (".journal.jsonl", ".html"):
        if graine != 1 and os.path.exists(base + suffixe):
            os.remove(base + suffixe)
    return premiere, elimine


def main():
    graines = int(sys.argv[1]) if len(sys.argv) > 1 else 200
    print("S72 « cote », graines 1 à %d : la première conduite du carré 6, libéré au pas 22." % graines)
    for nom, titre in (("s72-cote", "R120 allumée (le rond 6 posé 0,69 m plus près de l'axe)"),
                       ("s72-cote-sans-regle", "R120 éteinte (le rond 6 droit devant le but)")):
        compte = {"vers la touche": 0, "vers l'axe": 0, "autre": 0}
        elimines = 0
        for g in range(1, graines + 1):
            premiere, elimine = jouer(nom, g)
            compte[premiere] += 1
            elimines += 1 if elimine else 0
        print("  %s :" % titre)
        for cle in ("vers la touche", "vers l'axe", "autre"):
            print("    %-15s : %s" % (cle, pct(compte[cle], graines)))
        print("    rond 6 éliminé en dribble avant la fin : %s" % pct(elimines, graines))
    return 0


if __name__ == "__main__":
    sys.exit(main())

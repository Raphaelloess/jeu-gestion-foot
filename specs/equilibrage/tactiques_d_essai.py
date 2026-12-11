#!/usr/bin/env python3
"""Les quatre tactiques d'essai de seuils.md : les fabriquer, et prouver qu'elles ne diffèrent de
base-442 que par ce qui est voulu.

À lancer depuis la racine du projet :
    python3 specs/equilibrage/tactiques_d_essai.py            (compare seulement, n'écrit rien)
    python3 specs/equilibrage/tactiques_d_essai.py --ecrire   (refabrique les quatre fichiers, puis compare)
Doit finir par « RÉSULTAT : aucun écart ».

- base-442-large, base-442-etroit : convention M6 de la liste des tests. Dans chaque photo
  « sans_ballon », m est la moyenne des v des dix joueurs de champ (emplacements 2 à 11) ; chaque v
  devient m + (v - m) x 1,3 (large) ou x 0,7 (étroit), puis est ramené entre -33 et +33.
  Le gardien (emplacement 1) et tous les u ne bougent pas.
- base-442-tirs-de-loin-1 et -5 : seule la consigne dernier_tiers.tirs_de_loin change (1, puis 5).

Les calculs se font en décimal exact : aucun arrondi, aucune erreur de virgule flottante.
"""
import json
import os
import re
import sys
from decimal import Decimal

ICI = os.path.dirname(os.path.abspath(__file__))
DOSSIER = os.path.join(ICI, "..", "..", "jeu", "donnees", "tactiques")
BASE = "base-442"
BORNE_M6 = Decimal(33)        # M6 : v ramené entre -33 et +33
DEMI_LARGEUR = Decimal(34)    # le terrain fait 68 m de large
FACTEURS = {"base-442-large": Decimal("1.3"), "base-442-etroit": Decimal("0.7")}
CRANS = {"base-442-tirs-de-loin-1": 1, "base-442-tirs-de-loin-5": 5}
POSITION = re.compile(r'"(\d+)": \[([-0-9.]+), ([-0-9.]+)\]')


def chemin(nom):
    return os.path.join(DOSSIER, nom + ".json")


def texte_nombre(d):
    """Un décimal écrit comme dans base-442 : sans zéros inutiles, mais toujours avec une décimale."""
    t = format(d.normalize(), "f")
    if t in ("-0", "0"):
        return "0.0"
    return t if "." in t else t + ".0"


def nouveau_v(v, moyenne, facteur):
    return max(-BORNE_M6, min(BORNE_M6, moyenne + (v - moyenne) * facteur))


def fabriquer(texte_base, nom):
    """Le texte du nouveau fichier : celui de base-442, où seul ce qui est voulu est remplacé."""
    texte = texte_base.replace('"nom": "%s"' % BASE, '"nom": "%s"' % nom, 1)
    if nom in CRANS:
        ancien = '"tirs_de_loin": 3'
        assert texte.count(ancien) == 1, "la consigne tirs_de_loin doit figurer une seule fois à 3"
        return texte.replace(ancien, '"tirs_de_loin": %d' % CRANS[nom])
    lignes = texte.split("\n")
    for i, ligne in enumerate(lignes):
        if '"etat": "sans_ballon"' not in ligne:
            continue
        assert '"positions"' in lignes[i + 1], "la ligne des positions doit suivre celle de l'état"
        trouves = POSITION.findall(lignes[i + 1])
        assert len(trouves) == 11
        champ = [Decimal(v) for (e, _, v) in trouves if e != "1"]
        moyenne = sum(champ) / 10

        def remplacer(m):
            if m.group(1) == "1":
                return m.group(0)
            v = nouveau_v(Decimal(m.group(3)), moyenne, FACTEURS[nom])
            return '"%s": [%s, %s]' % (m.group(1), m.group(2), texte_nombre(v))

        lignes[i + 1] = POSITION.sub(remplacer, lignes[i + 1])
    return "\n".join(lignes)


def differences(a, b, ou=""):
    """Tous les chemins où deux contenus JSON diffèrent (clés en plus ou en moins comprises)."""
    if isinstance(a, dict) and isinstance(b, dict):
        r = []
        for k in sorted(set(a) | set(b)):
            if k not in a or k not in b:
                r.append(ou + "/" + k)
            else:
                r += differences(a[k], b[k], ou + "/" + k)
        return r
    if isinstance(a, list) and isinstance(b, list) and len(a) == len(b):
        r = []
        for i, (x, y) in enumerate(zip(a, b)):
            r += differences(x, y, "%s[%d]" % (ou, i))
        return r
    return [] if a == b and type(a) is type(b) else [ou]


def comparer(nom, base, ecarts):
    if not os.path.exists(chemin(nom)):
        ecarts.append("%s : fichier absent" % nom)
        return
    with open(chemin(nom), encoding="utf-8") as f:
        autre = json.load(f, parse_float=Decimal)
    diffs = differences(base, autre)
    if nom in CRANS:
        attendu = ["/nom", "/reglages/consignes/dernier_tiers/tirs_de_loin"]
        if diffs != attendu:
            ecarts.append("%s : différences %s, attendu %s" % (nom, diffs, attendu))
        elif autre["reglages"]["consignes"]["dernier_tiers"]["tirs_de_loin"] != CRANS[nom]:
            ecarts.append("%s : tirs_de_loin ne vaut pas %d" % (nom, CRANS[nom]))
        print("%-26s : %d différences avec %s : %s" % (nom, len(diffs), BASE, ", ".join(diffs)))
        return

    # Large et étroit : on recalcule chaque v attendu, et tout le reste doit être identique.
    voulus, ramenes, plus_loin = set(["/nom"]), 0, Decimal(0)
    for i, (pb, pa) in enumerate(zip(base["reglages"]["photos"], autre["reglages"]["photos"])):
        if pb["etat"] != "sans_ballon":
            continue
        moyenne = sum(pb["positions"][str(e)][1] for e in range(2, 12)) / 10
        for e in range(2, 12):
            v = pb["positions"][str(e)][1]
            brut = moyenne + (v - moyenne) * FACTEURS[nom]
            attendu = nouveau_v(v, moyenne, FACTEURS[nom])
            ramenes += brut != attendu
            lu = pa["positions"][str(e)][1]
            plus_loin = max(plus_loin, abs(lu))
            ou = "/reglages/photos[%d]/positions/%d[1]" % (i, e)
            if lu != attendu:
                ecarts.append("%s : %s vaut %s, attendu %s" % (nom, ou, lu, attendu))
            if abs(lu) > DEMI_LARGEUR:
                ecarts.append("%s : %s = %s, hors du terrain" % (nom, ou, lu))
            if attendu != v:
                voulus.add(ou)
    imprevus = sorted(set(diffs) - voulus)
    manquants = sorted(voulus - set(diffs))
    if imprevus or manquants:
        ecarts.append("%s : différences imprévues %s, différences manquantes %s" % (nom, imprevus, manquants))
    print("%-26s : %d différences avec %s : le nom et %d v de photos sans ballon (aucun u, aucune photo avec ballon, "
          "gardien inchangé) ; %d v ramenés à la borne de 33 m ; v le plus loin de l'axe : %s m (bord du terrain : 34 m)"
          % (nom, len(diffs), BASE, len(diffs) - 1, ramenes, texte_nombre(plus_loin)))


def main():
    with open(chemin(BASE), encoding="utf-8") as f:
        texte_base = f.read()
    base = json.loads(texte_base, parse_float=Decimal)
    noms = list(FACTEURS) + list(CRANS)
    if "--ecrire" in sys.argv[1:]:
        for nom in noms:
            with open(chemin(nom), "w", encoding="utf-8", newline="") as f:
                f.write(fabriquer(texte_base, nom))
            print("écrit : jeu/donnees/tactiques/%s.json" % nom)
    ecarts = []
    for nom in noms:
        comparer(nom, base, ecarts)
    for e in ecarts:
        print("ÉCART : " + e)
    print("RÉSULTAT : aucun écart" if not ecarts else "RÉSULTAT : %d écart(s)" % len(ecarts))
    return 1 if ecarts else 0


if __name__ == "__main__":
    sys.exit(main())

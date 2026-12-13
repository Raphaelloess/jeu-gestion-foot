# Consigne de design-technique, tour 2 : mettre le calcul à jour (2026-12-13)

design-tactique a tranché les points de fond de ta relecture (section « Tour 2 » de `memoire/seances/2026-12-13-defense-de-l-axe/design-tactique.md` ; bloc « Décisions du tour 2 » dans `specs/moteur-de-match/01-etapes-1-2.md`) : entrée progressive sur 3 m (`axe.marge_entree`), recul d'un fermeur limité à 1 m (`axe.recul_max`), deux fermeurs du même côté (R100 corrigée), variante `cran-3` de S50, ballon mort près du but.

Retouche ciblée, pas de relecture entière :
1. Mets `specs/moteur-de-match/calculs/proteger_axe.py` à jour avec ces décisions et chiffre les trois « cas à chiffrer » (frontière, ballon excentré, deux fermeurs du même côté) avec les nouvelles règles, plus la variante `cran-3`.
2. Vérifie en lisant les nouveaux textes qu'ils restent codables ; corrige une petite ambiguïté, signale un problème de fond.
Tu ne peux pas lancer le programme : le CEO le lance.

Format du rapport (imposé) : 8 lignes au plus, numérotées : VERDICT, RETOUCHES, PROBLÈMES, CE QUE LA SORTIE DOIT MONTRER, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 2 » de `memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md`.

# Consigne de design-technique, tour 3 : calcul de l'axe après la correction de R100 (2026-12-13)

design-tactique a corrigé R100 pour le ballon excentré (« Décision du tour 3 » sous la relecture, dans `specs/moteur-de-match/01-etapes-1-2.md` ; son rapport : `memoire/seances/2026-12-13-principes-suivants/design-tactique.md`, lignes 1 à 4) : F redevient le point de la ligne de tir le plus proche ; la limite de recul réduit le trajet par une part q = `axe.recul_max` / recul demandé (1 sous la limite).

Retouche ciblée : mets `specs/moteur-de-match/calculs/proteger_axe.py` à jour, de façon que la sortie contrôle (CONFORME / ÉCART) ses nombres faits à la main : ballon excentré F (4,36 ; 7,69), écart 4,00 m, q 0,275, cible (7,12 ; 6,43), déplacement 0,97 m ; S49 à S51 et frontière inchangés ; « deux fermeurs du même côté » rechiffré. Vérifie en lisant que le nouveau texte est codable. Tu ne peux pas lancer le programme : le CEO le lance.

Format du rapport (imposé) : 6 lignes au plus, numérotées : VERDICT, RETOUCHES, PROBLÈMES, CE QUE LA SORTIE DOIT MONTRER, FICHIERS. Ajoute ton rapport mot pour mot en section « Tour 3 » de `memoire/seances/2026-12-13-defense-de-l-axe/design-technique.md`.

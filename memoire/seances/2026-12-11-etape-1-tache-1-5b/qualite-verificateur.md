FAIT : tâche 1.5b ACCEPTÉE. 848/848, empreintes 42 inchangées, lot factice de 6 identique à l'avant-1.5b, lots de 10 identiques (sauf durée et durée estimée). Rapport : qualite/rapports/2026-12-11-verification-etape-1-tache-1-5b.md.
- Recomptage par script indépendant (graine 3, trois scénarios) : passes, tirs de A, distances de tir, trames de possession B, dernier défenseur identiques à matchs.csv, au centimètre.
- paquets.csv : règle des dix paquets juste (SOU-C9 10/10, SOU-C5b 5/10, égalités comptées non).
- SOU-C5b : effet réel mais petit (57 contre 99 centres sur 100 matchs), test trop fin à 100 matchs (2 à 13 centres par paquet, deux échecs sont des égalités). Poisson : 10/10 à 15 % au lot de 100, plus de 99 % au lot de 1 000 (hypothèse non mesurée).
- Les tests savent échouer : seuil ou sens changé, tactique changée, une seule ligne bouge, total 10 devient 9.
- Fiche suivie, lot de 100 compris : tout exact (18,57/9,50 ; 43,08/32,04 ; 10 sur 14 ; 13 sur 14 ; 8 min 37 s).
FICHIERS : qualite/rapports/2026-12-11-verification-etape-1-tache-1-5b.md
COMMENT VÉRIFIER : relire le rapport ; ./simu lot --matchs 10 et lire les lignes SOU-C9, EXE-F1.
À VALIDER PAR RAPHAËL : constat à 100 matchs ou paquets plus gros ; durée Mac inconnue (fiche dit 5 min, 8 min 37 s sur 4 cœurs ici). La ligne « Durée estimée » varie aussi d'un lancement à l'autre.
CE QUI RESTE : lot de 1 000 et Mac non lancés.

---

## Rapport rendu au CEO (recopié mot pour mot par le CEO, le texte ci-dessus en étant un résumé)

FAIT : tâche 1.5b ACCEPTÉE. 848/848, empreintes 42 inchangées (agents bfca.f943.0f09, factice 2bc9.97be.63b1), lot factice de 6 identique à celui d'avant 1.5b, deux lots de 10 identiques (sauf la durée et les lignes « Durée estimée », qui varient aussi).
- Mon script sur trois journaux (graine 3 ; base, tirs-de-loin-5, bloc-hauteur-5) redonne exactement matchs.csv : passes, tirs de A, distances de tir, trames de possession B, dernier défenseur.
- Règle des dix paquets juste : SOU-C9 10/10, SOU-C5b 5/10 (égalité = non).
- SOU-C5b : l'effet est réel mais petit, 57 contre 99 centres sur 100 matchs. Le ROUGE vient d'un test trop fin à 100 matchs (2 à 13 centres par paquet ; les deux échecs sont des égalités 6-6 et 11-11). Selon un calcul de Poisson, 10/10 arrive 15 % du temps à 100 matchs, plus de 99 % à 1 000. Poisson est une hypothèse non mesurée.
- Les tests savent échouer. Seuil ou sens changé : 10 sur 14 devient 9 sur 14. Consigne tirs_de_loin remise à 1 : SOU-C9 passe ROUGE, seule ligne qui bouge. À 2 matchs, NON MESURÉ.
- Fiche suivie, lot de 100 lancé : tout est exact (18,57/9,50 ; 43,08/32,04 ; 10 sur 14 ; 13 sur 14 ; 8 min 37 s sur 4 cœurs).

FICHIERS : /home/user/jeu-gestion-foot/qualite/rapports/2026-12-11-verification-etape-1-tache-1-5b.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-11-etape-1-tache-1-5b/qualite-verificateur.md (le contenu de ce fichier est un résumé court, pas ce texte mot pour mot). Copie /tmp supprimée, ./simu nettoyer fait.

COMMENT VÉRIFIER : lire le rapport ; lancer `./simu lot --matchs 10` et lire SOU-C9 et EXE-F1.

À VALIDER PAR RAPHAËL : constat à 100 matchs, ou paquets plus gros pour SOU-C5b. La fiche annonce environ 5 min sur le Mac pour 100 matchs, alors que j'ai mesuré 8 min 37 s sur 4 cœurs ; la durée sur le Mac est inconnue.

CE QUI RESTE : lot de 1 000 et Mac non lancés. Mon script de recomptage n'est pas gardé.

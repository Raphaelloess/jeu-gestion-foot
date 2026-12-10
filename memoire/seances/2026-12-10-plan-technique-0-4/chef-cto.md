# chef-cto : relecture du plan technique 0.4 (2026-12-10)

Mission : `memoire/missions/2026-12-10-plan-technique-0-4.md`. Rendu au CEO, recopié mot pour mot.

RELECTURE DU PLAN 0.4 (CTO)

1. AVIS : oui sous réserve. On peut lancer 1.0a dès maintenant. Les trois retouches du point 5 doivent être faites avant 1.1.

2. MES POINTS (liste « 4. Plan 0.4 »)
- Empreinte calculée sans l'en-tête : traité (l. 296).
- Sens d'attaque : traité, dans `debut_de_periode` (l. 295).
- Poids, plafond de 150 Mo, remède, ménage de `sorties/` : traités (l. 307-323).
- Terrain dans `conditions`, pas par seconde en réglage, aucun nombre à virgule brut dans le journal, lecteur des seuils dans Données, les 22 choix, demandes 1 à 17, point décimal : traités.
- Rôle du Noyau, déclarations de `IMoteurDeMatch`, hasard, graine jusqu'à 2^53 − 1, codes de sortie : l'historique les annonce, je n'ai pas relu leurs sections.
- Part du texte de l'empreinte dans la durée du lot : mesurée en 1.5a. Rien ne manque.

3. POINT 9 (un pas de 0,1 s) : je le confirme. Les chiffres : tir maximal 28 m/s, soit 2,8 m par pas ; joueur maximal 9 m/s, soit 0,9 m. Grâce au calcul des contacts sur le trajet du pas (R10), un tir ne traverse pas un défenseur. Trois conditions :
- 10 pas par seconde est une constante, hors d'atteinte de l'Équilibreur : la changer change toutes les empreintes ;
- la durée du pas est un nombre fixe exact, pas un nombre à virgule brut ;
- le contact se calcule sur la plus petite distance entre le ballon et le joueur, les deux en mouvement pendant le pas, et pas seulement contre la position du joueur en fin de pas.

4. DÉCOUPAGE
L'ordre tient. Deux réserves :
- 1.2b ne se vérifie pas sur S01 : l'horloge, la phase et la ligne défensive n'arrivent qu'en 1.3 et 1.4a.
- `specs/equilibrage/seuils.md` est à demander dès maintenant à la Conception (`design-equilibrage`), sinon 1.5b bloque.

Peuvent s'enchaîner sans Raphaël, avec relecture CTO et Qualité à chaque tâche : 1.0a puis 1.0b, et 1.4a puis 1.4b.

Raphaël lance une commande et voit quelque chose à sept moments :
- après 1.0b : `verifier`, graine 42, `nettoyer`, lot inchangé ;
- après 1.1 : première page du moteur à agents ;
- après 1.2a et 1.2b ;
- après 1.3 : le placement, son vrai jugement ;
- après 1.4b ;
- après 1.4c, sur son Mac, même empreinte que sous Linux ;
- après 1.5b. En 1.5a, il lit seulement le fichier de mesures.

5. RETOUCHES
- Ordre de construction, l. 772. Remplacer « chacune relue par le CTO et constatée par Raphaël avant la suivante » par : « Chacune est relue par le CTO et contrôlée par la Qualité ; Raphaël constate après 1.0b, 1.1, 1.2b, 1.3, 1.4b, 1.4c (sur le Mac) et 1.5b. »
- Ligne 1.2b, ajouter : « Un journal d'essai écrit à la main porte tous les champs de la demande 8 ; Raphaël ouvre sa page et y voit chaque élément. » Ligne 1.1, ajouter `gardien` et `gardien_provisoire` dans l'en-tête (demande 13).
- L. 177 et section Contrat, ajouter : « Pas de 0,1 s confirmé par le CTO : `pas_par_seconde` vaut 10, n'est pas une valeur d'équilibrage, durée du pas en nombre fixe ; le contact est la plus petite distance entre le ballon et le joueur, tous deux en mouvement pendant le pas. »

Hors périmètre : `specs/modele-de-donnees.md` est périmé (signalé par l'Architecte).

> Note du CEO : les trois retouches ont été appliquées par le CEO dans `technique/plan-technique.md` le 2026-12-10.

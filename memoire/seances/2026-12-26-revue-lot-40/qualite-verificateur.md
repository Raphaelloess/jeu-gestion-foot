# Vérification : lot 40 (R251 passe risquée rare et millimétrée, R252 marqueur du receveur), 2026-12-26

VERDICT : OK avec 3 réserves non bloquantes. Rien corrigé, rien commité, branche claude/project-thread-mftm5h inchangée.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- Rejeu plus17 + R251, graine 1, --notes-du-porteur : Empreinte bbca.b985.2b53. 45 décisions "pari_risque":"refuse", 0 "tente". Pas 417 (0:41,7), joueur 10 de A : meilleure option lobée vers le 11, longueur 28,04 m, p 0,5398 ; choix enregistré passe au sol vers le 2 (p 0,739) : conforme. Pas 153 (0:15,3), joueur 11 de A : pression 1,0, adversaire 0,28 m, lobée vers le 6 p 0,4422, choix conduite_droite : conforme.
- TestsDuLot40 : 20 réussis, 0 échec. Réglages : agents.json = 343 valeurs (clé « valeurs ») ; Assert.Equal(343) dans TestsDeLaPhysiqueMinimale l. 100 ; ValeursDeLaSpecification = 343 ; 4 clés risque.* présentes.
- Scripts : resume_du_lot_40.py relancé sur lot-40.csv + lot-40-graines-9-16.csv = lot-40-resume.txt (identique) ; sur lot-39*.csv + les 4 lot-40-plus17-r251* / r249-r251* = lot-40-resume-plus17.txt (identique).
- Chiffres relus dans les fichiers : plus19 + R251 tirs +1,09 [-0,35 ; +2,54] ; plus17 + R251 tirs 19,34 -> 16,94, écart -2,41 [-5,12 ; +0,31] ; R252 passes entrant surface +2,22 [+0,90 ; +3,54] ; refus 45+41+52+33 = 171, tentatives 0 ; lobées sous écran 14,6 -> 0 (p17 l. 49 / p17r251) ; centres 321/326 = 98,5 % de l'ailier, 87/326 = 26,7 % reçus, 273/326 = 83,7 % ligne coupée ; Smart pass 7,78, 1,90 %, 40,0 %, 3 652 équipes-matchs ; cas 4 : 0,834 / 0,579 / 0,834 ; cas 3 0,753 / 0,253 ; cas 2 0,590 -> refusée avec R251 : tous justes.
- Textes : aucun @@TESTS@@ ; « 339 » restants datés lot 39 (l. 4932, 5004, 5006) ; Plans.cs et Interrupteurs.cs portent lot-40, r251, r252 ; aucun Math.Min/Math.Max dans les lignes ajoutées de src et tests ; modules touchés du LISEZMOI = git show --stat (dont NotesDuPorteurEnFichier.cs, Interrupteurs.cs, Plans.cs annoncés « hors ma ligne ») ; retour d'expérience (a à f) présent.
- Disque : 171 /tmp/simu-tests-* avant, 171 après (aucun des miens ne reste, aucun des autres touché).

## Honnêteté
- « Ne rien allumer seul » : titre et À valider point 3. Oui.
- Valeurs risque.* SANS SOURCE (L40-1 à L40-3) : LISEZMOI, agents.json (mécanisme), À valider point 1. Oui. Repère Wyscout présenté comme majorant. Oui.
- « Aucune passe millimétrée vue réussir » : écrit (point 5 des lectures et « Ce qui n'est pas fait »). Oui.
- Aucune tentative avec les valeurs du fichier : dit, avec essai de sensibilité hors fichier (1 tentative, hors-jeu).

## Réserves non bloquantes
1. « plus19 + R251 seule : 5 refus, 0 tentative (4 conduites ou dribbles, 1 passe au sol) » : aucun journal gardé (les fichiers lot-40-journaux sont base, lot40 = R251+R252, p17, p17r251, large). Le nombre est invérifiable depuis le dépôt ; à garder le journal ou à écrire « non conservé ».
2. Le LISEZMOI annonce 378 cas réussis sur 13 classes de tests : non relancé ici (consigne : pas de suite complète) ; seul TestsDuLot40 (20) a été refait.
3. Le détail « conduites ou dribbles / passe au sol » du point 1 et le jeu de 4 graines de plus19 + R251 n'ont pas pu être recomptés (voir 1). Les valeurs exactes des cas 1 à 4 viennent de lot-40-les-quatre-cas-scenes.txt (lu), pas d'une commande de Raphaël.

## À reprendre
Rien de bloquant. Facultatif : réserve 1.

FAIT : lot 40 relu et rejoué : empreintes éteintes, rejeu bbca.b985.2b53 et deux refus, 20 tests, 343 réglages, scripts de résumé et chiffres recalculés : OK.
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-26-revue-lot-40/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef) ; la commande « Pour regarder R251 » du LISEZMOI (bbca.b985.2b53) ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot40"` (20 réussis).
À VALIDER PAR RAPHAËL : valeurs risque.* sans source ; règle « confiant » ; allumer ou non (recommandation : non).
CE QUI RESTE : suite complète, 378 cas, journaux des 16 graines, 5 refus de plus19 + R251 : non refaits.

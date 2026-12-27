# Vérification : lot 42 (R255, les attaquants partent avant le centre), 2026-12-27

VERDICT : À REPRENDRE, pour des textes seulement (1 bloquante légère, 6 non bloquantes). Le moteur, les empreintes, les rejeux, les tests et les chiffres sont bons. Rien corrigé, rien commité, branche claude/project-thread-mftm5h, `git status` propre.

## Refait, un par un
- Éteint : graine 42 = 6adb.4c65.52ef ; graine 18 = 6902.564c.223a. Conformes.
- Rejeu `./simu rejouer --graine 1 --lots "$L,r255-appels-anticipes" --a 16:08 --sans-ouvrir` : « Identique au journal enregistré : OUI », Empreinte 4b36.1549.849b. Conforme.
- Scènes (script à moi, /tmp/verif-lot42/c.py, joueurs de A ou B dans la surface, hors centreur et gardien, 3 s, 2 s et 0 s avant) : pas 9737 A6 [2, 3, 3] ; 31690 A9 [4, 4, 4] ; 4976 B6 [3, 4, 4] ; contre-exemples 645 A6 [0, 0, 0] et 11196 A9 [0, 0, 0] ; 34 centres sur 41 sans attaquant 3 s avant. Tous conformes au LISEZMOI. Heures (pas ÷ 10) justes. Note : à 16:13,7 le centre est « sol », pas lobé ; ça ne change rien.
- Tests : `dotnet test --filter TestsDuLot42|TestsDesDonneesDuMoteurAgents|TestsDeLaPhysiqueMinimale` : 73 réussis, 0 échec (21 min 52 s). Le LISEZMOI annonce 95 avec TestsDuMoteurAgents en plus (non relancé).
- Réglages : agents.json (+1 clé `appel.avance_m` 17,5), NomsDesReglages.cs, `Assert.Equal(347)` (TestsDeLaPhysiqueMinimale), `ValeursDeLaSpecification = 347` et DisplayName « 347 » (TestsDesDonnees...), LISEZMOI l. 5198 et 5303 : 347 partout, aucun 346 resté comme total.
- Chiffres recalculés depuis lot-42-resume.txt, lot-42-journaux-1 à 4 et lot-42-reel-wyscout.txt : receveur offert 86,5 % [86,0 ; 87,0] (Wilson refait) ; sous pression 68,9 % [67,9 ; 70,0] (5 275 sur 7 651) ; passent 22,7 % / 10,1 % ; centres sans attaquant 66,7 % [59,4 ; 73,2] (116 sur 174, Wilson refait) ; appel 1,7 -> 3,2 s ; tiers médian 70,5 -> 82,4 % ; passes 499,56 -> 594,62 (+95,06 *) ; tirs 12,38 -> 9,97 (−2,41 *) ; centres 25,28 -> 20,34 (−4,94 *) ; hors-jeu 2,09 -> 4,91 (+2,81 *) ; buts −0,12 (sans *) ; fautes −1,75 * ; séries 0,62 -> 0,12 et 1,25 -> 1,62 ; zone 36,6 -> 32,6 et 52,6 -> 59,5 ; réel 2,2 à 2,64 s : tous justes.
- Textes : pas de `@@TESTS@@` ; pas de Math.Min/Math.Max dans le code ajouté ; clé et plan `lot-42` présents dans Interrupteurs.cs et Plans.cs ; modules touchés = `git show --stat` ; retour d'expérience (a à e) présent.
- Disque : 171 /tmp/simu-tests-* avant, 213 après la série, 171 après suppression de mes 42.

## Honnêteté : oui sur les points demandés
« À ne pas allumer sans décision » dans le titre ; L42-1 `appel.avance_m` « SANS SOURCE » (agents.json, LISEZMOI, LeLot42.cs) ; hypothèse des appelants pris au milieu marquée « Hypothèse (non mesurée) » ; deux essais antérieurs (10 m, 17,5 m porteur seul) « sans que les sorties soient gardées », non cités comme mesure ; cas 2 de Raphaël « n'est pas rendu par ce lot » (À valider et Ce qui n'est pas fait) ; l'appel du receveur écarté, dit sans détour ; « la règle ne remplit pas la surface au départ » (59,3 % contre 66,7 %, intervalles qui se recouvrent) dit en clair.

## À reprendre
Bloquante légère
1. `jeu/donnees/reglages/agents.json` (clé `appel.avance_m`, « mecanisme ») cite `qualite/balayage/2026-12-23/lot-42-mesure-avant.txt` : ce fichier n'existe pas (ni dans le commit, ni ailleurs). La mesure est dans `lot-42-journaux-1-ensemble.txt` (1,7 s, 32 % sous une seconde, lignes 48 et 53). Remplacer le nom. Même phrase : « 17,5 m = un tiers de la longueur du terrain moins la moitié » est faux en arithmétique (35 − 52,5 est négatif) ; écrire « la moitié de la longueur moins un tiers » ; et une espace de trop avant le point (« pour un score . »).

Non bloquantes
2. Texte périmé (description affichée par la liste des lots) : `Interrupteurs.cs` (nouvelle ligne r255) : « ils y sont quand il centre » promet ce que la mesure dément (59,3 % de centres sans attaquant dans la surface au départ) et ne dit rien de la passe en l'air ; idem le commentaire de `MoteurAgents.cs` (propriété AvecAppelsAnticipes) et le résumé de `InterrupteursDuLot42.cs`, qui ne décrivent que le porteur. Écrire « partent plus tôt (porteur large avant le dernier tiers, passe en l'air vers l'aile) ».
3. `LISEZMOI.md` titre du lot 42 : « mesuré sur 16 graines : l'appel part 1,5 s plus tôt (3,2 s contre 1,7 s) » : 1,7 et 3,2 viennent des graines 1 à 4 seulement (journaux). Ajouter « (graines 1 à 4) ».
4. `LISEZMOI.md` 1.2 : « le moteur, mesuré de la même façon, 1,4 à 1,8 s » mélange deux variantes du fichier de journaux : conduite coupant la chaîne 1,1 à 1,4 s, conduite permise 1,7 à 1,8 s. La conclusion (moteur plus rapide que 2,2 à 2,64 s) tient dans les deux cas ; citer la variante comparable (1,7 à 1,8 s) ou les deux.
5. `LISEZMOI.md` « Les tests » : « 6 tests » ; il y en a 7 (`--list-tests` : 7 contenant R255 ; 7 [Fact] dans TestsDuLot42.cs, dont InterrupteurMatchs). La liste du paragraphe en décrit bien 7. Idem dans la consigne (« 6 »).
6. `LISEZMOI.md` « Ce qui n'est pas fait » du lot 41 (l. 5279) : « faire partir la passe plus tôt (le jugement de Raphaël : demande un appel du receveur, hors de cette Décision) » : le lot 42 a écarté cet appel par la mesure. Texte daté du lot 41, mais à compléter d'un renvoi au lot 42 pour ne pas laisser deux versions.
7. Hors périmètre dans le commit : `specs/moteur-de-match/calculs/clips_de_match_pour_telephone.py` (vidéos pour téléphone, mentionnées seulement dans le message de commit) : absent du LISEZMOI du lot 42, chemins absolus et graines en dur dans le script, dépend de PIL. À documenter ou à sortir du lot ; le CEO décide.

## À signaler (hors de ma spécialité)
Le cas 2 de Raphaël (passe plus tôt) reste ouvert : le LISEZMOI le dit et le renvoie à `design-equilibrage` (note de la conduite 1,00). R255 coûte 95 passes en plus (surcirculation) : le lot dit de ne pas l'allumer, d'accord.

FAIT : lot 42 relu et rejoué : empreintes éteintes, rejeu 4b36.1549.849b, 5 scènes, 73 tests réussis, 347 réglages, chiffres recalculés. Seules corrections : textes (1 légère, 6 non bloquantes).
FICHIERS : /home/user/jeu-gestion-foot/memoire/seances/2026-12-27-revue-lot-42/qualite-verificateur.md
COMMENT VÉRIFIER : depuis jeu/ : `./simu match --graine 42` (6adb.4c65.52ef), la commande « Pour regarder » du LISEZMOI (4b36.1549.849b) ; `ls qualite/balayage/2026-12-23/lot-42-mesure-avant.txt` doit échouer (réserve 1).
À VALIDER PAR RAPHAËL : L42-1 (17,5 m sans source) ; qui part en appel (attaquants seulement ou milieux aussi) ; ne pas allumer R255 seul (surcirculation +95 passes).
CE QUI RESTE : TestsDuMoteurAgents (95 annoncés) et la suite complète non relancés ; mutations non refaites ; clips téléphone non regardés.

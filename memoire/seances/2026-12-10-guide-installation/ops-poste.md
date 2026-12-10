# ops-poste

FAIT : guide écrit, 37 étapes : vérifier le Mac, installer le kit .NET 10, contrôler, récupérer le dépôt (GitHub Desktop), ouvrir le Terminal dans le dossier, mettre à jour. 28 pages officielles lues le 2026-12-10, souvent en copie datée. Essayé sur aucun Mac.

FICHIERS : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-guide-installation/ops-poste.md

COMMENT VÉRIFIER : ouvrir le guide. On doit voir l'avertissement en tête, les rubriques SI ÇA COINCE, POUR DÉSINSTALLER, VÉRIFIÉ LE (tableau de 28 liens datés), et la liste finale des « non vérifié ». Preuve réelle : Raphaël le suit ; à l'étape 11, un numéro en 10.0. ; à l'étape 31, `ls` montre CLAUDE.md et memoire.

À VALIDER PAR RAPHAËL :
1. GitHub Desktop pour récupérer le dépôt (tableau des trois méthodes en fin de guide).
2. macOS 27 ou 14 : le guide fait arrêter Raphaël ; je propose d'accepter 27.
3. Prendre le premier kit de la page (10.0.405).

NON VÉRIFIÉ : écrans de l'installateur .NET et demande du mot de passe ; premier écran de GitHub Desktop, plusieurs intitulés, emplacement par défaut, remplissage du champ « Local Path » ; ce qui s'affiche sans nouveauté ; intitulés français du Terminal et de la corbeille ; accès au dossier personnel dans le Finder ; `cd` (repris du plan) ; méthodes B et C en partie. Liste complète en fin de guide.

ÉCARTS AVEC LE PLAN TECHNIQUE :
- La page de Microsoft propose deux kits : 10.0.405 et 10.0.116. Le plan n'en connaît qu'un. Le second est de la même série que le 10.0.115 du cloud : à trancher par la Technique avant l'installation.
- Les deux listes de macOS se contredisent toujours : 27, 26, 15 (2026/09/28) contre 26, 15, 14 (2026-04-23).
- `cd ~/jeu-gestion-foot/jeu` ne reste vrai que si « Choose... » range bien le dépôt dans le dossier personnel : non vérifié.
- Le contrôle `ls` du plan (LISEZMOI.md, simu) ne vaut pas encore : le guide contrôle CLAUDE.md et memoire.

CE QUI RESTE : rien n'est essayé. Certaines étapes enchaînent deux clics (10, 24, 29). Désinstaller .NET passe par `sudo rm -rf` : le guide l'annonce et renvoie au CEO pour les lignes exactes. Le chef suppose que le CEO pousse sur `main` : non contrôlé par moi.

## Reprise après relecture

FAIT : guide repris une fois (version 2, 47 étapes au lieu de 37). Les cinq points, f, g, i, k et le critère 5 sont traités. Essayé sur aucun Mac.

FICHIERS : /home/user/jeu-gestion-foot/operations/guides/01-installer-le-necessaire.md ; /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-guide-installation/ops-poste.md

POINTS :
1 et i. Corrigé : l. 27 réécrite ; cadre qui supprime retiré ; désinstallation toujours avec le CEO, décrite sans commande (l. 491-493).
2. Corrigé : kit, l. 91-93 (plan 0.3) ; macOS, l. 47-56 (décision du CEO) ; étiquettes retirées. La page liste plus de deux kits : phrase rectifiée.
3. En partie : page d'Apple trouvée, Maj + Commande + H (l. 284, 338). Dans la fenêtre « Choose... » : non vérifié.
4 et critère 5. Corrigé : « Tu dois voir » aux étapes 29 (l. 274) et 44 (l. 400) ; aussi 14, 43, 45, 46.
5. Corrigé : l. 415.
f. En partie : étapes 30 à 32 ; emplacement par défaut et ajout du nom au chemin non vérifiés.
g. En partie : « rien de nouveau » non vérifié (page relue, muette) ; conduite à tenir écrite, l. 405.
k. Corrigé : anciennes étapes 10, 17, 23, 24, 25, 29 découpées ; « dépôt » expliqué l. 12. Ajout : étape 39, cliquer dans le Terminal avant Entrée (non vérifié).

COMMENT VÉRIFIER : ouvrir le guide ; chercher « sudo » : aucun résultat ; « À VALIDER PAR RAPHAËL » : deux fois, sur GitHub Desktop (l. 176, 549).

À VALIDER PAR RAPHAËL : GitHub Desktop, seul point.

NON VÉRIFIÉ : les 17 points l. 595-611 ; 31 liens, souvent lus en copies datées.

CE QUI RESTE : l'étape 24 garde trois gestes (formulaire de connexion). Aucune page refusée.

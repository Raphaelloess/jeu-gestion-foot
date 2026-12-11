FAIT : les trois reprises. `--seulement <test>` joue les scénarios du test, juge sa seule ligne (« Lot partiel », dossier `seulement-…`) ; nom inconnu : erreur française avec la liste. Estimation tirée de la deuxième vague seule (la première, à froid, est gardée mais non comptée). Test de sens ROUGE sous 1 000 : « ; à confirmer à 1 000 », toujours compté rouge.
FICHIERS : `jeu/src/Commande/Commandes/CommandeLot.cs`, `CommandeAide.cs`, `jeu/src/Lot/Verdicts.cs`, `jeu/src/Donnees/TableauDesSeuils.cs`, `jeu/LISEZMOI.md`, `jeu/tests/Lot/TestsDuLotAConfirmer.cs`, `jeu/tests/Commande/TestsDeLot.cs`.
COMMENT VÉRIFIER : `cd jeu && ./simu lot --matchs 10 --seulement SOU-C5b` (14 s) : une ligne ROUGE « à confirmer à 1 000 ». `--seulement NOPE` : liste des tests. Tests : 853 réussis (848 + 5), 0 échec.
À VALIDER PAR RAPHAËL : rien.
CE QUI RESTE : estimation de la deuxième vague non chronométrée sur un lot long (aucun lot de plus de 10 matchs lancé).

# Rapport 1.2b (tech-affichage-match)

FAIT : la visionneuse lit état du ballon, porteur, jeu effectif, phase, motif/geste/position d'une pastille désignée, calques (zones, ligne défensive, valeur), bandeau GARDIEN PROVISOIRE, anomalies en clair. Titre « Situation <nom> ». Ballon `absent` non dessiné.
FICHIERS : jeu/src/Visionneuse/FabriqueDePage.cs, modele/{page.html,style.css,visionneuse.js} ; jeu/tests/Visionneuse/TestsDeLaVisionneuse.cs (+8 tests, 489 sur 489) ; jeu/tests/Visionneuse/journal-d-essai.journal.jsonl (nouveau) ; jeu/LISEZMOI.md (paragraphe + puce S01). Aucun autre fichier. Empreintes inchangées : graine 42 = 2bc9.97be.63b1, immobile = c437.e914.5f26, S01/S02/S03 inchangées.

PAGES OUVERTES (Chromium Playwright, aucune erreur) :
- Journal d'essai (`./simu verifier` fabrique sorties/essai-visionneuse/page-du-journal-d-essai.html ; capture /tmp/capture-1-2b.png) : bandeau jaune, ligne bleue de situation, ballon tenu/mort/libre, jeu effectif figé pendant « mort », phases, anomalie en rouge, trois cases. Cases cochées : traits jaunes, pointillés orange, anneaux orange, dégradé noir. Clic sur le carré 9 : « Équipe B n° 9 … Motif : pressing ».
- immobile, S03 : ballon, jeu effectif, « Aucune pastille désignée ». S03 hauteur 1,23 m au pas 25.
- S01 : pas de ballon (« état absent »), « Position affichée : (7,22 ; 0,00) m », motif « aucun » au pas 0, « placement » ensuite.
- Graine 42 : page du socle, bandeau MOTEUR FACTICE, sans ligne ajoutée ni calque.

FICHE DE TEST : `./simu situation S01 --graine 1` ; texte « Pastille désignée : Équipe A n° 7. Position affichée » ; bouton `Lecture`. Calques : cases « Zones », « Ligne défensive », « Valeur du terrain » (journal d'essai seulement).

ÉCARTS ET CHOIX À VALIDER PAR RAPHAËL : jeu effectif = pas où l'état est « tenu » ou « libre » (« absent » ne compte pas). Valeur du terrain sans `sens` d'attaque : autour des deux buts. Hors situation et sans ajouts, la ligne « pastille désignée » n'apparaît qu'après un clic.

NON ESSAYÉ : Safari, Chrome sur Mac ; calques sur un vrai moteur (aucun journal ne porte encore zones, ligne défensive ni carte avant 1.3 ; la forme de `zones` suit le plan, en mètres, origine au centre) ; lecture animée.

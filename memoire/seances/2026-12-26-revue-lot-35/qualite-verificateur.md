# Vérification : lot 35 (R244, R245), 2026-12-26

VERDICT : OK, avec 2 réserves non bloquantes (un chiffre de lecture inexact, une formulation de cause). Rien corrigé, rien commité, branche inchangée.

## Refait
- Éteint : graine 42 = 6adb.4c65.52ef, graine 18 = 6902.564c.223a. Conformes.
- Rejeux (un par un) : graine 1, 07:33, plus14 + R244 : Empreinte 5413.a3ae.90d7 (conforme). Graine 1, 20:55, plus14 + R245 : 441b.d059.d6d2 (conforme). « Identique au journal enregistré : NON » les deux fois : normal, le journal enregistré était celui d'une autre liste (le LISEZMOI le prévient). Les 32 empreintes de lot-35.csv sont les mêmes que celles écrites au LISEZMOI (lues, comparées). Le contenu des journaux aux pas 4534 et 12556 n'est pas relu.
- Tests : TestsDuLot35 = 12 réussis, 0 échec. Avec les trois classes de comptes de réglages : 100 réussis, 0 échec. 333 lu dans TestsDeLaPhysiqueMinimale l. 95 et TestsDesDonneesDuMoteurAgents l. 16 ; LISEZMOI dit 333. Les « 373 » et « 102 » du LISEZMOI ne sont pas refaits (pas de suite complète).
- Chiffres recalculés depuis les fichiers : passes avant du tiers offensif 338/2652 = 12,7 % → 441/2719 = 16,2 % ; précision 157/338 = 46,4 % → 271/441 = 61,5 % (lot-35-passes-16-graines.md) ; 1,59 s au geste dans le tiers offensif, 1 038 gestes (diagnostic graines 1-4) ; 141/152 = 92,8 % ; 37, 17 et 54 cas (csv graines 1-4) ; 658 paires 0,0903/0,0725 (0,80), 2 613 paires 0,0916/0,0757 (0,83), 1 679 sous N* = 64,3 % ; conduite 3 503 cas 0,0535/0,0824 ; 1,90 s et 1,92 s ; 155/3969 (3,9 %) et 124/4020 (3,1 %) ; tableau des comptes de lot-35-resume.txt : tous justes. 36/1073 = 3,4 % (« une possession sur 29 ») juste.
- Marqueurs : aucun `@@TESTS@@`. Aucun `Math.Min`/`Math.Max` dans LeLot35.cs, InterrupteursDuLot35.cs, TestsDuLot35.cs. Modules touchés : clés dans Interrupteurs.cs l. 86-87, plan `lot-35` dans Plans.cs (l. 9 et 214) ; aucun module de la Physique. Retour d'expérience (étape 6) présent (a à e). Textes périmés : « 329 → 333 » cohérent ; rien d'ancien trouvé sur le lot 35.
- `/tmp/simu-tests-*` : 35 créés par mes tests, supprimés (0 restant).

## Réserves non bloquantes
1. **« Le lot ne ferme qu'un tiers de l'écart de ce tiers » (section 4, point 2) est inexact.** Part des passes avant : 12,7 → 16,2 pour 20,5, soit 3,5 sur 7,8 = 45 % de l'écart. Précision : 46,4 → 61,5 pour 74,2, soit 15,1 sur 27,8 = 54 %. Correction exacte : « ferme environ la moitié de l'écart (45 % pour la part, 54 % pour la précision) ». La conclusion (le reste n'est ni de l'attente ni de la Décision) n'est pas touchée ; le chiffre est plus favorable que le texte.
2. **« N* surévaluée de 20 % »** : l'écart est un fait mesuré (4 graines : 0,0903 contre 0,0725, rapport 0,80 ; 16 graines : 2 613 paires, 0,0916 contre 0,0757, rapport 0,83). Mais sur seize graines c'est 17 %, pas 20 % : les titres et le retour d'expérience (b) citent 20 % (valeur des 4 graines). Dire « 17 à 20 % ». La cause (les receveurs s'arrêtent) est bien présentée comme hypothèse non vérifiée dans « Ce qui n'est pas fait » : honnête. Réserve de méthode, non signalée : comparer un maximum (N*) à la meilleure option d'une décision suivante est un écart de prévision, qui peut venir en partie d'un effet de sélection du maximum ; le LISEZMOI ne distingue pas les deux. Il le présente comme « prédiction trop haute », ce qui est le fait mesuré, pas sa cause.

## Honnêteté
- R245 : présenté tel quel. Titre « le tir sans attendre ne change pas la part des tirs de près » ; section 4 « R245 ne change aucune mesure » ; à moins de 11 m : 10,6 % [8,2 ; 13,6] contre 11,8 % [9,2 ; 15,1] : intervalles qui se recouvrent, vrai. Penaltys 0,25 → 0,09 et tirs 14,53 → 15,91 sont cités avec leurs intervalles (qui se recouvrent). Pas de gain annoncé qui n'existe pas. Bon.
- R244 : gain réel mesuré et limité aux passes (Wilson qui ne se recouvrent pas), « aucun effet sur les comptes » dit clairement. Hypothèse de consigne réfutée avec chiffres (1,59 s ; 92,8 %), pas habillée en succès.
- « Un tiers » (réserve 1) est le seul chiffre de lecture faux, et il minore le gain.

## À reprendre (pour l'auteur, facultatif avant allumage)
Corriger deux phrases du LISEZMOI « Le lot 35 » : section 4 point 2 (« un tiers » → « environ la moitié : 45 % de l'écart de part, 54 % de l'écart de précision ») et « 20 % » → « 17 % sur seize graines (20 % sur les quatre premières) » dans la section 1 et le retour d'expérience (b).

FAIT : lot 35 relu et rejoué ; empreintes, 12 tests, 333, chiffres, honnêteté vérifiés. OK, deux réserves non bloquantes.
FICHIERS : memoire/seances/2026-12-26-revue-lot-35/qualite-verificateur.md
COMMENT VÉRIFIER : `./simu match --graine 42` depuis jeu/ (6adb.4c65.52ef) ; les deux `./simu rejouer` du LISEZMOI « Pour le regarder » (5413.a3ae.90d7 et 441b.d059.d6d2) ; `dotnet test tests/Tests.csproj --filter "FullyQualifiedName~TestsDuLot35"` (12 réussis).
À VALIDER PAR RAPHAËL : rien de nouveau ; les points L35-1 à L35-4 du LISEZMOI restent à lui (valeurs SANS SOURCE).
CE QUI RESTE : suite complète (373, 102) non relancée par consigne ; journaux aux pas 4534 et 12556 non relus ; les 16 graines des balayages non refaites (seuls les fichiers de résultats ont été relus).

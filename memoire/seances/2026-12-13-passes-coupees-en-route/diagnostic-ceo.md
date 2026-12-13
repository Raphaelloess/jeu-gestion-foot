# Diagnostic du CEO : passes coupées en route (match 42, 2026-12-13)

Mesuré sur `./simu match --graine 42` (empreinte `af5d.9893.72f2`), script de lecture du journal hors dépôt. Les chiffres sont des signaux, pas des cibles (principe de Raphaël).

## Ce que montre le match

- 454 passes coupées par l'adversaire, dont 321 en route (contact plus de 0,4 s après la frappe).
- Pour ces 321 : vol avant le contact, médiane 1,1 s (0,8 à 1,4) ; course du coupeur depuis la frappe, médiane 4,7 m (3,3 à 6,0) ; distance du coupeur à la ligne visée au moment de la frappe, médiane 3,6 m (2,8 à 5,2) ; longueur visée, médiane 21,5 m.
- Au moment de la frappe, l'adversaire le plus proche de la ligne est à 2,3 m en médiane (1,4 à 3,1). 88 passes coupées en route avaient pourtant une ligne « ouverte » (aucun adversaire à moins de 3 m).

## Deux défauts de comportement

1. **Les défenseurs réagissent trop vite.** Le moteur donne une réaction de `anticipation.reaction_max` × (1 − anticipation/100) = 0,6 × 0,5 = **0,3 s** à tous les joueurs (anticipation 50 partout). Le réel est de **0,65 à 0,75 s** (fiche `recherche/tactique/03-passes-coupees-en-route.md`, repère 1, « probable » : test de laboratoire à 0,65 s, modèles publiés à 0,7 s). Calcul grossier : avec 0,7 s de réaction, **167 des 321** coupures en route demanderaient une course moyenne au-dessus de 8,8 m/s (vitesse de pointe réelle, « établi ») ou un départ avant d'avoir vu la frappe. La moitié des coupures en route tient donc à une réaction trop courte.
2. **Le passeur lit la ligne à l'arrêt.** `LePorteurDecide` juge une ligne par la distance des adversaires au segment (`passe.couloir_ouvert` = 3 m, pénalité `passe.perte_ligne` = 0,5), sans tenir compte de ce qu'un défenseur peut atteindre pendant le vol. Le réel (fiche 03, repère 3, « probable ») : le passeur compare, pour chaque ligne, le temps d'arrivée des défenseurs (réaction + course) au temps du ballon, avec une marge, ou renonce. La marge n'a pas de source.

## Ce qui n'est pas en cause d'après ces chiffres

- Vitesse (7 m/s pour un joueur moyen) et accélération (4 m/s²) : dans les repères réels (8 à 8,8 m/s de pointe, 4,8 à 5,4 m/s² au maximum).
- Vitesse d'arrivée d'une passe au sol (9 m/s) : plausible face aux 10 à 13 m/s mesurés au départ.

## Proposition (à faire spécifier par `design-technique`, relire par le CTO)

- A. Réaction : un joueur moyen réagit en 0,7 s environ (source probable, fiche 03) ; l'écart dû à l'anticipation reste « sans source ».
- B. Le passeur compare les temps d'arrivée (même calcul que `CourseAuBallon`, réaction comprise) au temps du ballon, avec une marge « sans source » à valider par Raphaël.
- A d'abord, seul, puis mesure ; B ensuite. Ne pas régler un taux.

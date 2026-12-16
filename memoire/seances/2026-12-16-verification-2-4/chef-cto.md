# Relecture technique de 2.4, R113, 2.5b par chef-cto (2026-12-16)
(Recopiée par le CEO ; l'agent n'a pas Write. Version abrégée aux points de décision.)

VERDICT : ACCEPTÉ AVEC RETOUCHES POUR LE CYCLE. Rien de bloquant. Condition avant fusion : `./simu verifier` sur l'arbre final et le test « tout coupé » = empreintes de main (fait ensuite : 1678 sur 1678, `b318.a678.e3f9` / `8708.c627.e00f`).

1. Découpage respecté : Physique (R85, R86, R108 à R111, écrit « ballon disputé » dans l'État), Décision (R112 lit la photo un pas plus tard ; R113 entièrement dans `TirerDeLoin.cs`, aucun tirage), Mesures (journal seulement, un seul switch, pas de double compte). Un interrupteur par règle plus `SansJeuDeTete`.
2. Duplication acceptable : `EnvoyeAuBallonDispute`/`EnvoyeVu` (même schéma que l'anticipation) ; test « à `axe.distance_danger` du but » écrit deux fois (R110 et R97) ; repères réels en dur dans `RenduDuLot.cs`.
3. « Le moteur produit le résultat » respecté : R113 ne lit ni score, ni temps, ni poste ; R112 ni réglage tactique ni attribut ; mesures sans seuil.
4. Raphaël peut vérifier : commandes et ce qu'il doit voir dans chaque rapport.
5. Trois lacunes : (a) R79 n'écarte pas les envoyés de R57 : cycle de correction, à aligner sur la spec (ligne 1468) avec le point 2 de tech-moteur-ia (l'envoyé peut fermer l'axe pendant sa réaction) ; (b) `axe.distance_danger` partagé R110/axe : acceptable, séparer = question de spec à `design-tactique` ; (c) champ `repli` écrit seulement quand R113 allumée : correct.
6. Retouches pour le cycle : cas limite R108 (le ballon cesse d'être disputé un pas puis le redevient : points de tête recalculés, contredit « une fois par vol ») à couvrir par un test ou documenter ; coût de calcul du détail des notes du porteur quand R113 est allumée (`tech-performance`) ; commentaires en retard (`JeuDeTete.cs` R112 « à coder » : corrigé le 16 ; « 191 valeurs » dans `MoteurAgents.cs` ; 214/216 valeurs dans `NomsDesReglages.cs` à recompter ; spec ligne 3251) ; LISEZMOI `s34-surface --graine 3` (corrigé le 16).
À valider par Raphaël (via `design-tactique`) : `repli: oui` quand le tir était le meilleur choix (9 sur 35) ; dégagement de 15 m sans source ; pas de départ de la couverture de S58 ; A5 qui marque au lieu de couvrir.

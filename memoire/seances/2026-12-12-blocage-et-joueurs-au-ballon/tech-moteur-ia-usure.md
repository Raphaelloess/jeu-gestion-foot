# tech-moteur-ia : code de l'usure de la temporisation (étape 2, branche etape-2-2-usure) (2026-12-12, lancé sur Opus)

Vérifié par le CEO : 998 sur 998 ; graine 42 `de8b.029f.5ec0` ; graine 18 : 43 741 pas, 7 996 événements, `b417.952f.649b`. Commité sur `etape-2-2-usure`. **Mis en attente** le soir même : Raphaël demande que chaque correction reproduise un comportement réel avec sa source (la Recherche documente d'abord ce que font les défenseurs face à un porteur arrêté).

Rapport rendu (points principaux) :
- Règle dans `LePorteurDecide.cs` (t depuis l'obtention ; la temporisation perd usure × max(0, t − délai) × 0,1) ; deux réglages (194 valeurs) ; compteur « porteur bloqué » (`porteurs_bloques`, `plus_longue_possession_pas`) ; s43.json et s43-blocage-sans-usure.json (clé facultative `"reglages"` ajoutée au format des situations, à confirmer par `tech-architecte`).
- Graine 18 : identique jusqu'au pas 6 819 ; A4 obtient le ballon au pas 6 773 ; à t = 47 il passe au sol vers A5 au pas 6 820, comme prévu par la partie 10. Plus longue possession du match : 77 pas.
- Partenaire X de B10 au pas 6 780 : A10 (R76 et code d'accord). Au point fixe (pas 6 800), B10 à 3,76 m de A4.
- Événements avant/après : graine 8 5 062 → 7 700 ; graine 10 4 018 → 8 141 ; graine 18 2 819 → 7 996 (8 et 10 bloquées par la même cause).
- Matchs : graine 1 `3572.4cd9.eb27`, 42 `de8b.029f.5ec0`, 43 `eef8.18c9.28a6`, 2026 `67f6.aead.7598`. Réglages `c049.b9b5.35eb`. S40 inchangée ; seules s14-courte (graines 3, 42, 2026) et s27 (graine 43) changent.
- Lot : porteurs bloqués 196 dans 179 matchs sur 1 300 → 0 ; 13 verts sur 14 ; tirs 95,48 → 103,20 ; graine 42 : 29 → 38 buts ; FRA2 7,38 → 1,23 ; durée 41 min 23 s.
- CE QUI RESTE : S43 dans la spec (« au pas 100, conduite ») faux ; P0 = 6 773 ; seuil 300 pas dans les Mesures (à `design-equilibrage` s'il doit aller dans seuils.md) ; mesures_de_controle.py ne recalcule pas les deux colonnes.

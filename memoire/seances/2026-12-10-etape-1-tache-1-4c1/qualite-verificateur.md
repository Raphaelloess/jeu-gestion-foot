# qualite-verificateur : tâche 1.4c1 (2026-12-11)

VERDICT : ACCEPTÉ, avec deux retouches de texte. Rapport complet : `qualite/rapports/2026-12-11-verification-etape-1-tache-1-4c1.md`.

TESTS : 788 sur 788 ; graine 42 `2bc9.97be.63b1` ; lot 6 sur 6. 55 situations jouées deux fois, identiques ; 54 empreintes du tableau et 57 empreintes (graines 42, 43, 2026) retrouvées, 0 écart.

NOTES RECALCULÉES (programme à moi, depuis la spécification) : S11 0,1238 / 0,1002 / 0,0948 / 0,0838 ; S13 cran 1 passe 0,0118 contre temporisation 0,0253, cran 5 passe 0,0344 : les choix du journal suivent.

PROBABILITÉS (200 graines, Wilson 95 %) : S12 qualité 10 : 61 vers A11, 0,305 [0,245 ; 0,372], annoncé 0,31. s14-longue : latéraux 94, 0,47 [0,402 ; 0,539], axiaux 106, annoncé 100 % latéral : écart confirmé. Explication vérifiée dans le journal (7 et 8 en `demarquage`, notes −0,0141 contre −0,0158). s14-courte : 90 vers le 3, 110 vers le 4.

PORTEUR : un seul point de tirage (flux `decision`, par le porteur, 2 par option) ; la Décision ne rend que des gestes et des cibles. Conforme.

TESTS QUI ÉCHOUENT : `decision.poids_risque` 2,0 : 15 rouges, `s14-courte`, `s14-longue`, `s27` changent d'empreinte ; `risque_passe` 1 à 5 dans la variante : 4 rouges, `s13-risque-1` change.

PAGES : s41, s24, s14-courte sans erreur ; `phase_arretee` visible sur s24.

FICHE : tous les « Tu dois voir » exacts (s41 vers le 10 ; s27 engagement 5,0 s ; s13-risque-1 le 7 garde ; s14-courte vers le 3 ; s08 ligne jamais dépassée, −0,70 m au plus près). Aucune erreur de fiche.

ERREURS À REPRENDRE : `jeu/LISEZMOI.md` l. 131 dit « un demi-mètre, (7,00 ; -8,00) » : réel 1 m, `(6,50 ; -8,00)`. Intervalle S12 du rapport développeur [0,241 ; 0,369] : Wilson donne [0,245 ; 0,372].

NON VÉRIFIABLE : Mac et Safari, 16 pages sur 19, jugement à l'œil, match complet.

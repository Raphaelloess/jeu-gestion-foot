# Fiche de recherche : passes coupées en route (2026-12-13)

Demandée par le CEO à `recherche-tactique`. Contexte en quelques lignes :

- Jeu de gestion de foot, monde fictif, moteur de match à 22 agents (le moteur produit le résultat). Principe de Raphaël : reproduire le comportement de vrais joueurs avec une source, jamais viser un chiffre ; un chiffre anormal n'est qu'un signal.
- Signal : dans le match de la graine 42, 1 307 passes, 454 coupées, dont **321 coupées en route** (après les 0,4 premières secondes) ; c'est 87 % des pertes de balle. Les passes lobées sont touchées à 27,5 % dans les 0,4 s. Repère réel déjà établi : 77 à 86 % de passes réussies, environ 3 % de passes bloquées sur leur trajectoire (`recherche/statistiques/04-passes-controles-choix.md`, `recherche/tactique/01-effets-tactiques-etapes-1-2.md` S16).
- Déjà documenté, ne pas refaire : passes contrées au départ, receveur qui vient au ballon, défenseur qui presse ou couvre (`recherche/tactique/02-comportements-defensifs.md`), physique du ballon (`recherche/statistiques/02-physique-du-ballon.md`). Lis `recherche/index-recherches-web.md` avant de chercher.

## Questions

1. **Le passeur** : comment un vrai joueur choisit-il une passe que personne ne peut couper ? Lit-il la ligne de passe (angle, distance du défenseur à la trajectoire) ? Comment dose-t-il la vitesse (plus fort quand un défenseur est près de la ligne, vitesses réelles d'une passe au sol courte, moyenne, longue en m/s) ? Renonce-t-il à une passe risquée ?
2. **Le défenseur qui coupe** : temps de réaction à la frappe, vitesse et rayon qu'il peut couvrir pendant le vol, à quelle distance de la trajectoire il peut encore toucher le ballon (allonge, jambe tendue, tacle glissé), différence entre toucher (dévier) et intercepter (garder).
3. **Les modèles publiés** qui calculent qui atteint le ballon en premier (par exemple les modèles physiques de probabilité de passe et de contrôle du terrain, Spearman et coll. 2017, 2018, s'ils existent bien) : leurs paramètres (réaction, vitesse max, accélération, temps de contrôle) et d'où ils viennent.
4. Ordres de grandeur réels : interceptions et passes bloquées par équipe et par match, part des pertes de balle dues aux passes coupées en vol.

## Rendu

Une fiche `recherche/tactique/03-passes-coupees-en-route.md` au format de la méthode fiche-de-recherche : pour chaque comportement, ce que font les vrais joueurs, les chiffres avec leur source (lien, date, données), et ce qui reste sans source. Marque clairement « établi », « probable », « non trouvé ». Termine par 3 à 6 repères utilisables par le moteur. Ligne « RECHERCHES WEB : question → fichier » dans ton rapport. Rapport final au CEO : 15 lignes au plus.

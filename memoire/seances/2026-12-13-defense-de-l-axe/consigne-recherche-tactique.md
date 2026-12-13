# Consigne du CEO à `recherche-tactique` : protéger l'axe et le but (2026-12-13)

Contexte : jeu de gestion de foot, moteur à 22 agents ; principe de Raphaël : reproduire de vrais comportements avec une source, jamais viser un chiffre. Raphaël veut finir d'abord les grands principes de la défense, puis ajuster.

**Constat du CEO** (match 42 de main, empreinte `5bb6.6063.391a`) : 155 tirs, **aucun** n'a un défenseur de champ dans le triangle tireur → poteaux ; médiane des tirs à 13,8 m du but. Exemple : tir à 14 m, plein axe ; les deux défenseurs centraux sont à 7 m sur le côté (« couverture » et « placement »), un troisième « cadre » le porteur de biais ; personne entre le ballon et le but. Déjà documenté, ne pas refaire : un défenseur presse, un couvre, les autres tiennent le bloc et coulissent ; marquage ; hauteur et compacité du bloc (`recherche/tactique/01-effets-tactiques-etapes-1-2.md`, `02-comportements-defensifs.md`). Lis `recherche/index-recherches-web.md` avant de chercher.

## Questions
1. **Près de la surface, que font les défenseurs entre le ballon et le but ?** Principe de « protéger l'axe » ou « défendre le but » : le bloc se resserre vers l'axe quand le ballon approche ; le défenseur qui sort sur le porteur se place côté but (« goal-side », entre le porteur et le but) et ferme l'axe de tir ; les autres ferment l'espace entre les lignes (zone devant la surface, « zone 14 »). Les sources de formation (fédérations, UEFA) et d'analyse.
2. **Ordres de grandeur** : nombre de défenseurs entre le tireur et le but au moment d'un tir (modèles de buts attendus qui comptent les défenseurs dans le cône ou le triangle de tir), part des tirs « ouverts » (aucun défenseur dans le triangle), tirs contrés par match, distance moyenne des tirs en première division.
3. **Priorités du défenseur** quand l'adversaire est à portée de tir : fermer l'angle de tir avant de presser, ne pas se faire éliminer côté axe, rester côté but.

## Rendu
Fiche `recherche/tactique/04-proteger-l-axe.md`, format de la méthode fiche-de-recherche : comportements, chiffres avec source (lien, date, données), « établi », « probable », « non trouvé » ; 3 à 6 repères utilisables par le moteur. **Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-defense-de-l-axe/recherche-tactique.md`**, puis rends-le au CEO : 15 lignes au plus, avec la ligne « RECHERCHES WEB : question → fichier ».

## Ajouts après le board du 13 (méthode A validée par Raphaël à 13 h 29)

4. **Inventaire des grands principes de la défense** (proposition P16, avec les colonnes de P9). Liste fermée, pour une défense « complète » à l'étape 2 : se placer côté but, fermer l'angle de tir, couverture du partenaire qui sort, orienter le porteur vers l'extérieur, tenir et faire coulisser la ligne, compenser un partenaire éliminé ou absent, plus les gestes déjà prévus (duel au sol et faute, tacle, jeu de tête). Pour chacun : ce que fait le vrai défenseur, sa source et sa fiabilité, et **ce qu'on doit voir à l'écran** quand il marche. Dis lesquels sont déjà décrits dans les fiches 01 à 03 (et donc probablement déjà dans le moteur) et lesquels manquent. Mets cet inventaire dans une section à part de la fiche 04.
5. **Anticipation du receveur et du marqueur.** Le moteur fait partir le receveur visé dès la frappe (« il sait que la passe est pour lui ») et tous les autres après 0,7 s (fiche 03). Le receveur anticipe-t-il réellement, et de combien ? Un défenseur qui lit le corps du passeur réagit-il plus tôt, et de combien ? « Non trouvé » est une réponse acceptable.

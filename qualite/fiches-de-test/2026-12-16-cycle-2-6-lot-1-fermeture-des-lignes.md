# Fiche de test : cycle 2.6, lot 1, fermer les lignes de passe (R116 à R118)

Dans `jeu/` sur ton Mac, après « Pull origin ». Le lot est ÉTEINT dans le jeu : ces tests le montrent allumé dans les scènes. Rien n'est réglé pour viser un chiffre.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1723 sur 1723).` | [x] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `6adb.4c65.52ef` (lot éteint = comme avant). | [x] | [ ] |
| 3 | `./simu situation s65 --graine 1` | Empreinte `1d30.ce08.b6fa`. Le rond 8 (milieu) se pose sur le trait ballon, carré 10 au pas 20 (`Motif : ombre`) : il coupe la passe vers le 10. | [x] | [ ] |
| 4 | `./simu situation s65-sans-regle --graine 1` | Empreinte `941d.eca9.8d0a`. Le rond 8 ne bouge pas : la passe vers le 10 reste ouverte. | [x] | [ ] |
| 5 | `./simu situation s66 --graine 1` | Empreinte `d7e4.c164.6e7f`. Deux ronds ferment deux lignes différentes (pas 14 et 17). | [x] | [ ] |
| 6 | `./simu situation s66-chacun-pour-soi --graine 1` | Empreinte `5c6f.c89f.e003`. Les deux ronds se mettent sur la même ligne (le doublon que le lot évite). | [x] | [ ] |
| 7 | `./simu situation s67 --graine 1` | Empreinte `599d.f885.efe8`. Le rond 6 sort sur le porteur, le rond 8 ferme la ligne vers le carré 11 (celle du 10 est déjà fermée par le rond 6). | [x] | [ ] |
| 8 | `./simu situation s68 --graine 1` | Empreinte `8c24.4f62.5f88`. Le rond 8 cadre ; dès le pas 1, les ronds 10, 7 et 11 se posent sur les lignes vers les carrés 10, 9 et 11 ; le rond 5 marque le carré 9. Au pas 42 le carré 8 dribble puis passe au carré 7. | [x] | [ ] |
| 9 | `./simu situation s70 --graine 1` | Empreinte `26b9.d889.3349`. Au pas 32, le carré 6 conduit : aucune passe vers l'avant n'est ouverte. Avec `s70-sans-regle`, il passe au carré 11. | [x] | [ ] |
| 10 | **Ton regard** : `./simu match --graine 42 --avec-fermeture-des-lignes` puis `./simu rejouer --graine 42` (lot allumé, empreinte `abde.a9d4.c182`) | Quand un défenseur sort, les milieux se placent-ils pour fermer les lignes vers l'avant ? Reste-t-il de l'espace entre les lignes ? Un joueur ferme-t-il une ligne déjà fermée ? Des va-et-vient (3 122 relais de menace) ? Dis ce que tu vois. | [x] | [ ] |
| 11 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [x] | [ ] |

Signaux sans cible (graine 42, lot allumé) : tirs 111 → 88, graine 18 : 115 → 98. Points sans source : `ombre.rayon` 8 m et `ombre.distance_receveur` 2 m. Détail : `memoire/seances/2026-12-16-cycle-2-6-lot-1/`.

## Résultat

Validée 11 sur 11 par Raphaël le 2026-12-16 au soir. Son regard (ligne 10, lot allumé) : les défenseurs centraux sortent trop tôt et trop fort sur le porteur, ce qui laisse beaucoup d'espace derrière eux, et les latéraux participent peu ; il faut un juste milieu entre récupérer le ballon et fermer les espaces : la défense ne doit pas systématiquement tenter de reprendre la balle. Ses 3 principes collectifs (protéger l'axe, coulisser en bloc, déclencher le pressing sur un signal favorable) et ses 4 principes individuels (cadrer sans se jeter, orienter le corps, ombre de couverture, anticiper la passe suivante) : `recherche/tactique/09-principes-de-raphael-defense.md`.

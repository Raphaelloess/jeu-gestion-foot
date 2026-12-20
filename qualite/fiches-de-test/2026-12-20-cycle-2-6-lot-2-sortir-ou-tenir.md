# Fiche de test : cycle 2.6, lot 2, sortir ou tenir (R119 à R125)

Dans `jeu/` sur ton Mac, après « Pull origin ». Le lot est ÉTEINT dans le jeu ; les scènes le montrent allumé. **Nouveau : `./simu rejouer` accepte maintenant les options de lot.** Avant, il rejouait toujours le match éteint : ton regard sur « match allumé » du lot 1 avait porté sur le match éteint (tes constats sur les centraux restent valables : c'est ce que fait le jeu aujourd'hui). Attention : S76 « sans-regle », S76 « il-avance » et S78 « conduite » montrent un défaut connu de R119 (la sortie change de mains toutes les 0,5 s) : ce n'est pas une panne, c'est à retoucher avant d'allumer.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1798 sur 1798).` | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `6adb.4c65.52ef` (tout éteint, comme avant). | [ ] | [ ] |
| 3 | `./simu match --graine 42 --avec-fermeture-des-lignes` puis `./simu rejouer --graine 42 --avec-fermeture-des-lignes` | `Identique au journal enregistré : OUI`, empreinte `abde.a9d4.c182`. | [ ] | [ ] |
| 4 | `./simu situation s75 --graine 1` (ton exemple : un central sort, un milieu reçoit entre les lignes) | Empreinte `1f3f.ec7d.f5d6`. Le rond 3 (central) tient, le rond 6 sort, le rond 7 le couvre ; au pas 42 le carré 9 passe au carré 10. | [ ] | [ ] |
| 5 | `./simu situation s76 --graine 1` | Le central ne sort pas trop tôt : il reste dans sa ligne, un milieu presse. Avec `s76-sans-regle` : il sort à 7 m devant ses partenaires. | [ ] | [ ] |
| 6 | `./simu situation s78-cote --graine 1` | Le latéral rentre vers l'axe et couvre ; les autres glissent vers lui. Avec `s78-cote-sans-regle` : un trou de 17,5 m dans l'axe. | [ ] | [ ] |
| 7 | `./simu situation s72-cote --graine 1` | Le sortant se place pour orienter le porteur vers la touche. | [ ] | [ ] |
| 8 | **Ton regard** : `./simu match --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` puis `./simu rejouer --graine 42 --avec-fermeture-des-lignes --avec-sortir-ou-tenir` (empreinte `5f2f.eb47.40a2`) | Les centraux sortent-ils moins tôt et moins fort ? Le dos de la ligne est-il moins vide ? Les latéraux participent-ils ? Vois-tu des sorties qui changent de mains (défaut connu) ? Dis ce que tu vois. | [ ] | [ ] |
| 9 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |

Signaux sans cible (graine 42, tout éteint → lot 1 → lots 1 et 2) : tirs 111 → 88 → 128 ; cadreurs dépassés 15,7 → 20,3 → 35,6 % ; profondeur moyenne des sorties de la ligne 5,23 → 5,69 → 0,85 m (max 21,3 → 5,0 m). La hausse des tirs vient de R119 et R123 : signal, pas objectif. Sept valeurs sans source (voir `specs/moteur-de-match/03-...`). Détail : `memoire/seances/2026-12-16-cycle-2-6-lot-2/` et `2026-12-20-verification-lot-2/`.

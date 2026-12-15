# Fiche de test : R115, qui sort sur le porteur

Depuis `jeu/`, après avoir récupéré main dans GitHub Desktop. Coche Oui ou Non ; si Non, copie ce que tu vois. **Nouveau** : le défenseur qui cadre est celui qui atteint d'abord le point côté but, plus le plus proche. Un milieu déjà dépassé ne reçoit plus le cadrage quand un autre peut arriver avant. Une retouche du va-et-vient est codée mais **éteinte** (elle aggravait).

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| 1 | `./simu verifier` | Dernière ligne : `RÉSULTAT : TOUS LES TESTS PASSENT (1603 sur 1603)`. | [ ] | [ ] |
| 2 | `./simu match --graine 42` | Empreinte `b318.a678.e3f9` ; `Cadreurs dépassés … 1967 sur 13210 … (14,9 %)` ; `Allers-retours … : 84` ; la ligne « Retouche … éteinte par défaut ». | [ ] | [ ] |
| 3 | `./simu match --graine 18` | Empreinte `8708.c627.e00f`. | [ ] | [ ] |
| 4 | `./simu situation s63 --graine 1` | Empreinte `51ab.75ff.3d12`, aucune ligne `duel`. Dans la page, un milieu dépassé ne garde pas le cadrage : le défenseur placé côté but sort sur le porteur. | [ ] | [ ] |
| 5 | `./simu situation s63-sans-regle --graine 1` | Une empreinte différente de l'étape 4 : le milieu dépassé garde le cadrage (c'est l'ancien comportement). | [ ] | [ ] |
| 6 | **Ton regard** : `./simu rejouer --graine 42` | Le défenseur qui sort sur le porteur est-il bien placé entre lui et le but ? Un milieu déjà dépassé reçoit-il encore le cadrage pendant que des centraux « alignent » ? Dis ce que tu vois. | [ ] | [ ] |
| 7 | `./simu nettoyer` | Une ligne qui commence par `sorties/ vidé`. | [ ] | [ ] |

**À savoir** : le va-et-vient du cadrage (le rond qui sort, le rond d'à côté qui lui prend la place, puis le premier qui la reprend) reste : 84 par match. La retouche qui devait le corriger l'aggravait (136), on l'a éteinte (option `--avec-retouche-du-va-et-vient` si tu veux la voir). Points sans source à valider : 112 à 116 seulement si la retouche revient ; les autres sont dans la spec (R115, points 106 à 111).

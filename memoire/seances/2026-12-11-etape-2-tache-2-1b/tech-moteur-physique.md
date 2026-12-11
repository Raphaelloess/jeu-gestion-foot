# tech-moteur-physique : tâche 2.1b (rapport rendu, mot pour mot)

## Tâche 2.1b : rapport

**FAIT.** Le gardien provisoire prend `gardien_provisoire.vitesse` et `.acceleration` partout dans la Physique. `./simu verifier` passe, 925 sur 925.

**Point à trancher d'abord.** « Coup d'envoi 11,0 s après le but » n'est pas atteint : 11,5 s mesuré dans `s27-engagement` (pas 119), soit 5 pas d'écart, identique avant et après. Je n'ai rien réglé. L'écart vient du retour de A10, joueur de champ ; la spécification le note déjà (« le moteur a mesuré 11,5 »). Dans `s27`, A10 est figé : le coup d'envoi part à 5,5 s. J'ai quand même terminé tests et empreintes, sans quoi 44 tests restaient rouges.

**Constat de départ confirmé** : le gardien courait à 7 m/s (attributs à 50).

**Endroit changé** (un seul fichier de code, `PhysiqueDuPas.cs`) : `VitesseMaximale` et `AccelerationMaximale`. Tout passe par elles :
- R8 (`DeplacerLeJoueur`) et le freinage (`FreinageMaximal`) ;
- R57 (`CourseAuBallon.cs`, `Acces`), sans y toucher ;
- R51 (`TirEtGardien.cs`, `FacteurDErreur`, part de course du gardien) : non demandé nommément, changé par « partout ».

**Endroits laissés** :
- R57 : la réaction du gardien lit encore son attribut `anticipation`, contraire à R73, hors consigne.
- Décision : elle ne calcule aucune vitesse maximale.

**Valeurs, graine 1** (avant → après ; toutes au pas près, sauf le point ci-dessus) :

| | Avant | Après | Visé |
|---|---|---|---|
| S25 sortie | pas 8 | pas 8 | pas 8 |
| S25 ramassé | 2,4 s | 3,2 s | 3,2 s |
| S25 posé | 7,0 s | 8,8 s | 8,8 s |
| S25 remise | pas 78 | pas 96 | vers 96 |
| S27 but | pas 4 | pas 4 | pas 4 |
| S27 ramassé | 1,2 s | 1,5 s | 1,5 s |
| S27 pris par B10 | 5,2 s | 5,5 s | 5,5 s |

**`reglages_moteur_non_lus`** : 51 → 49, perd exactement les deux noms.

**Commandes, dernière ligne** :
- `./simu verifier` : `RÉSULTAT : TOUS LES TESTS PASSENT (925 sur 925).`
- `./simu match --graine 42`, deux fois : `0af8.d87c.2597` (avant `bfca.f943.0f09`).
- Factice graine 42 : `2bc9.97be.63b1`.
- `./simu lot --matchs 1000 --moteur factice --scenario essai` : tableau identique à l'ancien code.
- `./simu nettoyer` : `jeu/sorties/` est vide.

`mathematiques.json` intact, aucun paquet nouveau, rien écrit dans `specs/` ni `technique/`.

**Tests** : 13 nouveaux. Rejoués contre l'ancien comportement dans une copie hors dépôt, 10 des 18 cas « R68 » échouent. Le seul message d'erreur nouveau (réglage négatif) n'affiche pas d'exemple ; il est testé.

**Matchs** : graine 1 `163b.81b4.efe9` → `a85c.1559.5f36` ; 43 `88ba.4d11.0d0e` → `1438.5f80.b658` ; 2026 `9340.c761.6784` → `87b5.fb3c.480c`.

**Situations, graine 1** : 24 changées sur 56, plus que la liste de la spécification (s04 à s08, s14, s26, s36 en plus). Dans chacune, la première différence du journal est la position d'un gardien.

| Situation | Avant | Après | Raison |
|---|---|---|---|
| s04 | b647.47f3.09f9 | 085b.7850.2327 | gardien A1 en placement, seul à différer |
| s05-hauteur-1 | f4ac.ff2c.934e | da8b.2d0b.6350 | idem |
| s05-hauteur-5 | 04c3.dcca.db2f | 317b.886f.303b | idem |
| s05-ligne-1 | 8c2c.3ddd.d4e9 | 23fe.6917.cd1f | idem |
| s05-ligne-5 | 5a6b.c610.d931 | 220f.f022.378d | idem |
| s06-compacite-1 | 3a11.6bc0.c395 | 78cf.4c44.9891 | idem |
| s06-compacite-5 | 283e.b727.b0aa | 58d8.61b0.e400 | idem |
| s07-largeur-1 | 9ea9.3a7a.8412 | b5ab.2eb1.e60a | idem |
| s07-largeur-5 | 275e.efc0.e873 | 8748.7bd0.16e8 | idem |
| s08 | a0b8.733a.3fb3 | 4974.57fc.05a4 | idem |
| s36 | caf3.e906.4e34 | d88d.fc91.800a | idem |
| s14-courte | bf8d.75f9.5bfb | 4a6a.ddb3.8a01 | gardien A1 va au six mètres ; la suite diverge |
| s14-longue | 93f5.c8ac.b0aa | 06e3.fc39.ded4 | idem (second six mètres : pas 166 → 182) |
| s16 | 910a.1cea.f266 | d50b.1c16.b898 | gardien B1 suit le tir |
| s25 | 84a7.6814.4b23 | 0e1d.1cbf.bcb6 | va chercher le ballon à 3 m/s |
| s25-passe | e12f.5194.a3fe | 5509.1c79.fec1 | idem (remise : pas 89 → 114) |
| s26 | fd7e.3bed.f498 | 2e4b.bfc3.688a | gardien B1 court vers la passe en retrait |
| s27 | 29bd.8ecb.1fff | f524.dc68.7066 | ramassage dans le filet plus lent |
| s27-engagement | d271.55c4.fe2d | cb16.d860.d2f9 | idem (ballon au centre : pas 56 → 59) |
| s28 | ffeb.542e.4a9e | d0e8.c2ac.2b2b | placement du gardien, seul à différer |
| s42 | 4a8d.d674.f83a | f3e4.e982.0e7c | gardien B1 suit le tir |
| s42-arret | 5cff.8f5a.66f4 | aa41.f0b6.0213 | idem |
| s42-non-cadre | 69c0.f5c7.ec9a | 9907.f680.9005 | idem |
| s42-pression | e93a.9d36.dc5f | 3237.7d0d.6f51 | idem |

Inchangées (32) :

| Situation | Empreinte |
|---|---|
| immobile | b30e.835c.11d7 |
| s01 | 9f24.376f.ae93 |
| s01-cible-dehors | 6d3c.c992.8086 |
| s01-vitesse-90 | 179a.f6da.2db1 |
| s02 | 1d22.445b.1471 |
| s03 | 21de.5fd3.ac45 |
| s03-b | 7861.37bd.ff70 |
| s09-rayon-1 | 3a04.9c00.4e18 |
| s09-rayon-5 | f7dc.649d.482c |
| s10-rigueur-1 | 874d.6bef.431f |
| s10-rigueur-5 | b070.8a46.8d99 |
| s11 | 3d3d.1873.2de1 |
| s12-qualite-10 | ab00.7236.d1be |
| s12-qualite-90 | d0c0.e478.0d95 |
| s13-risque-1 | 7e62.2775.8536 |
| s13-risque-5 | 57ea.9483.bee7 |
| s15-vision-10 | 5056.f3f5.e8f0 |
| s15-vision-90 | e6b0.3d5c.783d |
| s17 | 6c79.4158.8644 |
| s18-tirs-de-loin-1 | 65e3.96ca.b130 |
| s18-tirs-de-loin-5 | 11c1.5297.a747 |
| s19-centre-1 | 1859.88d5.89bd |
| s19-centre-5 | c263.7bcb.715a |
| s20 | 9611.0115.1b79 |
| s20-adversaire | 57b0.378e.1fa1 |
| s21 | e520.30f5.faa0 |
| s21-un-adversaire | 3568.5d27.24b7 |
| s22 | 52d0.b087.0fa1 |
| s23 | 5bfd.47d2.6b16 |
| s24 | 4118.fda6.907d |
| s40 | 35e1.b94f.50b5 |
| s41 | 8356.cea2.86a3 |

**LISEZMOI** : empreintes des autres graines corrigées aussi (S16 graines 2 et 3, les six de s14, `s18-tirs-de-loin-5` graine 2026), ainsi que les heures, comptes et le score 27 à 28 de la graine 42. Trois lignes y étaient déjà fausses avant moi (coup d'envoi par le 7 et non le 8, pas de la mi-temps, « 817 sur 817 »), corrigées. Les comptes sur 200 graines sont remesurés et inchangés (S16 : 77/54/69 ; s14-longue : 94/106).

**FICHIERS** (dans `/home/user/jeu-gestion-foot/jeu/`) :
- `src/Match.Agents.Physique/PhysiqueDuPas.cs`
- `tests/Match.Agents/TestsDuTirEtDuGardien.cs`
- `tests/Match.Agents/TestsDuBallonJoue.cs`
- `tests/Match.Agents/TestsDeLaPhysiqueMinimale.cs`
- `tests/Match.Agents/TestsDuMoteurAgents.cs`
- `tests/references/empreintes-agents.json`
- `LISEZMOI.md`

**COMMENT VÉRIFIER**
```
Commande à copier : ./simu situation S25 --graine 1
Ce que tu dois voir : Empreinte : 0e1d.1cbf.bcb6 ; dans la page, le gardien jaune remet le ballon à 00:09 (00:07 avant).
Si tu vois autre chose : copie le message et donne-le au CEO.
```

**À VALIDER PAR RAPHAËL** : rien.

**CE QUI RESTE** :
- L'écart de 11,5 s contre 11,0 s, à trancher (Conception ou tâche à part).
- L'attribut `anticipation` du gardien dans R57.
- Les nouvelles empreintes ne sont pas retrouvées sur le Mac.
- La spécification dit encore « écart connu » sous R68 : je n'écris pas dans `specs/`.
- R57 avec freinage (2.1c) et R75 à R86 : non faits, comme demandé.

---
Note du CEO, vérification faite selon la liste du CTO : 925 sur 925 ; graine 42 deux fois `0af8.d87c.2597` ; factice `2bc9.97be.63b1` ; s25 `0e1d.1cbf.bcb6`, s27 `f524.dc68.7066` ; trois situations déclarées inchangées (s24, s11, s41) identiques ; `reglages_moteur_non_lus` de s08 : 49 noms, aucun `gardien_provisoire`. L'écart 11,5 s contre 11,0 s existait avant 2.1b (calcul à la main de `defense.py`, qui le signale) : il ne vient pas du gardien.

# tech-moteur-physique : tâche 2.1d (rapport rendu, mot pour mot ; lancé sur Opus, quota Fable épuisé, choix de Raphaël)

## Tâche 2.1d : rapport

**FAIT.** Vers un ballon en l'air, le joueur choisit maintenant une seule fois, au pas où R57 l'envoie vers le point : il **attend** (il freine, comme en 2.1c) s'il estime y arriver avant le ballon ou en même temps, à 10⁻⁹ s près ; sinon il **attaque** (sans freinage). Le choix est gardé dans l'état. Il est refait après une nouvelle trajectoire ou un rebond, et effacé dès que R57 n'envoie plus le joueur vers un ballon en l'air. Les deux commentaires périmés sont corrigés.

**Fichiers** (sous `/home/user/jeu-gestion-foot/jeu/`)
- `src/Match.Agents.Physique/CourseAuBallon.cs` et `LeBallonJoue.cs` (l'appel qui efface les choix).
- `src/Match.Agents.Etat/EtatDuMatch.cs` : nouveau champ `ChoixDeCourseEnLAir` par joueur. Ce module n'est pas sur ma ligne du plan, mais la consigne demande le choix dans l'état. Il n'est ni dans la photo ni dans le journal.
- `src/Match.Agents.Etat/ListeDActions.cs` et `PhysiqueDuPas.cs` : les deux commentaires.
- `tests/Match.Agents/TestsDuBallonJoue.cs` et `TestsDuTirEtDuGardien.cs` (InlineData de s28).
- `tests/references/empreintes-agents.json` et `LISEZMOI.md` (constats, empreintes, la section 2.1c récrite en « 2.1c et 2.1d », match 42).

**Tests : N = 936** (933 + 3).
- `R53_Centre` : A9 remis à 6 m, contrôle au pas 18, centre « recue ».
- `R57_CeQueCouteLeFreinage` inversé : A9 attaque. La course retrouve au mm la colonne « variante » de la section 4.2 (5,141 ; 5,495 ; 5,838 m/s).
- Les tests 2.1c sur A10 posé passent sans changer une valeur.
- Trois tests nouveaux : le cas limite (égalité : il attend), le choix gardé d'un pas à l'autre (A9 à 4 m), le choix refait à chaque rebond puis effacé quand le ballon roule.
- Contre-épreuve, code cassé puis remis : « toujours attendre », « toujours attaquer », « refait à chaque pas », « jamais refait au rebond » et « jamais effacé » font chacun échouer au moins un test.

**Commandes lancées**
- `./simu verifier` : `RÉSULTAT : TOUS LES TESTS PASSENT (936 sur 936).`
- `./simu match --graine 42`, deux fois : `Empreinte : 2244.d78b.932c` (2.1c : `f4b9.67c8.2e5c`). Score 33 à 32, mi-temps au pas 24861.
- Moteur factice : `2bc9.97be.63b1`. Lot factice de 1 000 matchs : `6 verts sur 6.`, tableau identique au LISEZMOI.
- `chute_lobee.py` et `controle_ballon_naturel.py` (match 42) : `RÉSULTAT : aucun écart`.
- `reglages_moteur_non_lus` : 49. `mathematiques.json` intact. Aucun paquet nouveau, aucun message d'erreur nouveau.
- `./simu nettoyer` : `jeu/sorties/` est vide.

**Les trois contrôles simples (graine 1) : réussis.**
- `s14-longue` : `06e3.fc39.ded4`, A10 contrôle au pas 231.
- `s28` : `d0e8.c2ac.2b2b`, B4 contrôle au pas 69.
- `s14-courte` : `4a6a.ddb3.8a01`.

Sur les graines 42, 43 et 2026, `s14-*` donnent une troisième empreinte (des joueurs attendent, d'autres attaquent). Seule `s14-longue` en graine 43 retrouve celle de 2.1b. J'ai mis à jour le tableau du LISEZMOI.

**Lot de 100** : `12 verts sur 14.` Contrôle du code : `anomalies techniques 0, attendu 0. CORRECT`. Les deux rouges restent rouges :
- `SOU-C4b` : 9 paquets sur 10 (+1,20).
- `SOU-C5b` : 6 paquets sur 10 (+0,25).

Tous deux « à confirmer à 1 000 ».

**Matchs** (2.1c → 2.1d) :

| Graine | 2.1c | 2.1d | Pas simulés | Événements |
|---|---|---|---|---|
| 1 | `7d42.a373.555e` | `fb18.9229.02b1` | 47877 | 5305 |
| 42 | `f4b9.67c8.2e5c` | `2244.d78b.932c` | 47919 | 5407 |
| 43 | `6d4a.a6ca.ea9d` | `f331.0d04.e0d9` | 48412 | 5590 |
| 2026 | `9135.cd73.1e99` | `fbd4.ca91.21c2` | 46509 | 5420 |

**Situations, graine 1 : 3 changées sur 56.**

| Situation | Avant (2.1c) | Après | Raison |
|---|---|---|---|
| s14-courte | 64d1.064f.d8dc | 4a6a.ddb3.8a01 | B11 attaque la passe lobée : empreinte de 2.1b retrouvée |
| s14-longue | c4f0.a43d.20af | 06e3.fc39.ded4 | A10 attaque le dégagement, contrôle au pas 231 (264 en 2.1c) |
| s28 | ea15.e7ef.52b7 | d0e8.c2ac.2b2b | B4 attaque la relance lobée, contrôle au pas 69, 11 événements |

Les 53 autres sont inchangées, avec la même empreinte avant et après : immobile b30e.835c.11d7 ; s01 9f24.376f.ae93 ; s01-cible-dehors 6d3c.c992.8086 ; s01-vitesse-90 179a.f6da.2db1 ; s02 1d22.445b.1471 ; s03 21de.5fd3.ac45 ; s03-b 7861.37bd.ff70 ; s04 085b.7850.2327 ; s05-hauteur-1 da8b.2d0b.6350 ; s05-hauteur-5 317b.886f.303b ; s05-ligne-1 23fe.6917.cd1f ; s05-ligne-5 220f.f022.378d ; s06-compacite-1 78cf.4c44.9891 ; s06-compacite-5 58d8.61b0.e400 ; s07-largeur-1 b5ab.2eb1.e60a ; s07-largeur-5 8748.7bd0.16e8 ; s08 4974.57fc.05a4 ; s09-rayon-1 3a04.9c00.4e18 ; s09-rayon-5 f7dc.649d.482c ; s10-rigueur-1 874d.6bef.431f ; s10-rigueur-5 b070.8a46.8d99 ; s11 3d3d.1873.2de1 ; s12-qualite-10 ab00.7236.d1be ; s12-qualite-90 d0c0.e478.0d95 ; s13-risque-1 7e62.2775.8536 ; s13-risque-5 57ea.9483.bee7 ; s15-vision-10 5056.f3f5.e8f0 ; s15-vision-90 e6b0.3d5c.783d ; s16 d50b.1c16.b898 ; s17 6c79.4158.8644 ; s18-tirs-de-loin-1 65e3.96ca.b130 ; s18-tirs-de-loin-5 11c1.5297.a747 ; s19-centre-1 1859.88d5.89bd ; s19-centre-5 c263.7bcb.715a ; s20 9611.0115.1b79 ; s20-adversaire 57b0.378e.1fa1 ; s21 e520.30f5.faa0 ; s21-un-adversaire 3568.5d27.24b7 ; s22 52d0.b087.0fa1 ; s23 5bfd.47d2.6b16 ; s24 4118.fda6.907d ; s25 0e1d.1cbf.bcb6 ; s25-passe 5509.1c79.fec1 ; s26 2e4b.bfc3.688a ; s27 f524.dc68.7066 ; s27-engagement cb16.d860.d2f9 ; s36 d88d.fc91.800a ; s40 35e1.b94f.50b5 ; s41 8356.cea2.86a3 ; s42 f3e4.e982.0e7c ; s42-arret aa41.f0b6.0213 ; s42-non-cadre 9907.f680.9005 ; s42-pression 3237.7d0d.6f51.

**COMMENT VÉRIFIER**
```
Commande à copier : ./simu situation s14-longue --graine 1
Ce que tu dois voir : Empreinte : 06e3.fc39.ded4 ; dans la page, clique sur Lecture : le rond 10 reçoit le
  dégagement en pleine course et le contrôle à 00:23 (pas 231), sans le laisser rebondir devant lui.
Si tu vois autre chose : copie le message et donne-le au CEO.
```
```
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : la mi-temps, pas 24861 (41 min 26 s)
Ce qu'on doit voir : tout le monde posé, côtés échangés, le carré 7 au centre avec le ballon.
```

**À VALIDER PAR RAPHAËL** : rien de nouveau.

**CE QUI RESTE**
- Le cas (c), « cesser d'être envoyé puis l'être de nouveau », n'a pas de test propre. Le code le traite en effaçant le choix de tout joueur non envoyé, et le test « jamais effacé » couvre cet effacement.
- Les tests qui lisent le choix rejouent la boucle des situations dans le test, parce que le choix n'est pas dans la photo. Ils vérifient d'abord que cette copie donne les mêmes événements que le vrai moteur.
- Pas faits, comme demandé : `s35*`, R75 à R86, la réaction du gardien dans R57. Rien n'est écrit dans `specs/` ni dans `technique/`.
- Les nouvelles empreintes n'ont pas encore été vérifiées sur le Mac.

---
Note du CEO : relancé : 936 sur 936 ; graine 42 deux fois `2244.d78b.932c` ; factice `2bc9.97be.63b1` ; s14-longue, s28, s14-courte retrouvent leur empreinte de 2.1b ; s22, s25 inchangées ; `chute_lobee.py` : aucun écart.

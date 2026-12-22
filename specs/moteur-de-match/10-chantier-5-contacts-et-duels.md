# Chantier 5 : contacts et duels (R170 à R173)

SOURCE : chapitre 7 du doc (« Duels et défense » : « Le duel dribble contre tacle […] donne un ballon gagné, une faute ou un défenseur éliminé » ; « Le duel aérien se résout par la taille, la détente et le sens du timing » ; « Arbitre et aléas » : « Fautes détectées par des règles de contact » ; « Coups de pied arrêtés » : « Un écran est un contact, résolu comme un duel, que l'arbitre peut siffler »). Audit du 2026-12-20 (`memoire/audit-moteur-2026-12-20.md`) : problème 5, axe 4, chantier 5. Recherche : `recherche/statistiques/03-duels-fautes-tacles.md` (fiche 03), `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (fiche 05 : H1, H2, H5, T1). Code lu : `DuelsAuSol.cs`, `JeuDeTete.cs`, `CourseAuBallon.cs` (R57, R108), `ChanceDuDuelAuSol.cs` (R83). Format et état du moteur : `09-lot-valeur-de-la-possession.md` (R155, le corps qui bloque, vient de `07-chantier-4-defense-collective.md`).

CE QUE LE JOUEUR CHERCHE À FAIRE : voir ses joueurs se disputer les ballons hauts et se heurter comme au football (un grand qui gagne les têtes, un défenseur qui va au même ballon que son attaquant, un dribble qui finit en faute), sans qu'aucun chiffre soit fabriqué pour « faire réaliste ».

## En bref, pour Raphaël

| Ce que l'audit a vu | Règle | En une phrase |
|---|---|---|
| Tout le monde touche de la tête un ballon à 2,60 m, quelle que soit sa taille | **R170** | On ne joue de la tête qu'un ballon à sa portée : le grand le touche plus haut, donc plus tôt. |
| Les deux joueurs envoyés au ballon haut visent chacun leur propre point : 61 têtes sur 68 sans duel | **R171** | Le joueur qui arriverait après l'autre va disputer le premier contact au lieu d'attendre un point que le ballon n'atteindra jamais. |
| Le duel de dribble ne finit jamais en faute | **R172** | Un dribble est un duel ; comme le tacle, il peut finir en faute du défenseur. |
| Aucune faute dans un duel aérien | **R173** | Un duel aérien est un contact ; l'arbitre peut le siffler. |

Quatre interrupteurs, éteints par défaut. Une option de match, `--avec-contacts-et-duels`, les allume ensemble. **Aucun réglage nouveau.** Le maillot, la charge, la protection de balle et le penalty **ne reçoivent pas de règle** : rien dans `recherche/` ne les source (section 12).

## 0. Ce que le chantier change, et ce qu'il ne change pas

- **Le rayon du duel aérien n'est pas touché** (`duel_aerien.rayon` reste 1,5 m). L'essai de l'audit (rayon 4 m : 43 duels au lieu de 7) montre un mécanisme ; reprendre 4 m reviendrait à viser un nombre. Ce chantier change *qui va où* et *à quelle hauteur on touche*, pas la distance du contact.
- **Lecture tranchée sur source : « plus d'un chasseur par équipe ».** La fiche 05 (implication 1, d'après H1 et H2) dit : « le défenseur le plus proche de la trajectoire et du but attaque le ballon ; les autres se placent pour le second ballon […]. Les adversaires disputent le premier contact. » Les sources ne demandent donc **pas** deux joueurs d'une même équipe sur le même ballon ; elles demandent que **les deux équipes disputent le même contact**. R171 fait cela : deux chasseurs sur un même point, un par équipe. La couverture du joueur qui va au duel existe déjà (R112). La place des autres au second ballon n'a pas de mesure : question (vi), section 12.
- **Le tacle reste réservé au défenseur désigné** (R80, R102, R152) : hors chantier (la question de qui d'autre tacle n'est pas posée par l'audit pour ce chantier).
- **Aucune faute sur un porteur arrêté par un corps (R155).** R155 dit déjà « ni faute ni duel n'est créé par cette règle » ; aucune source de `recherche/` ne dit qui commet la faute quand un porteur bute sur un défenseur (charge de l'un ou de l'autre). Question (iii).
- **Pas de penalty.** La faute dans la surface reste ramenée sur la limite de la surface (`LieuDuCoupFranc`, précision de R82) pour R172 et R173 aussi. Les Lois du jeu ne sont pas dans `recherche/` (recherche faite sur « IFAB », « lois du jeu », « Loi 12 », « penalty » : seules des données de tir au penalty, fiche 10). Question (iii). **Renvoi (2026-12-22)** : R202 (`15-lot-coups-de-pied-arretes-et-cartons.md`), éteinte par défaut, crée le penalty pour R82, R172 et R173 ; la question (iii) reste ouverte.

## 1. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| D1 | Qui gagne un ballon haut dépend de la taille et du saut : le grand touche le ballon plus haut. | Chapitre 7 (« taille, détente, sens du timing ») ; fiche 05, H5 (la taille explique 22 % de la variation de la chance de gagner un duel aérien, environ +0,007 par centimètre ; modèle sur plus de 60 000 joueurs) : **moyenne** | R170 |
| D2 | Sur un ballon haut, chaque équipe envoie un joueur au **premier contact**, et l'adversaire le dispute ; on lit la trajectoire pour y être. | Fiche 05 : H1 (« gagner le premier contact en lisant la trajectoire »), implication 1 (« les adversaires disputent le premier contact ») : **moyenne** (formation, sans mesure) | R171 |
| D3 | Un duel au sol entre un dribbleur et un défenseur peut finir en faute du défenseur, pas seulement un tacle. | Chapitre 7 (« le duel dribble contre tacle […] donne un ballon gagné, une faute ou un défenseur éliminé ») ; fiche 03 §2 (Opta / Stats Perform : la famille « duel » compte 19,9 % de « fautes dans un un-contre-un ») : **forte** pour l'existence, aucune part mesurée | R172 |
| D4 | Un duel aérien est un contact que l'arbitre peut siffler. | Chapitre 7 (« fautes détectées par des règles de contact » ; « un écran est un contact, résolu comme un duel, que l'arbitre peut siffler ») : **doc**, aucune part mesurée | R173 |

## 2. Les règles

**Notations.** Repère (u ; v) de l'équipe qui attaque, pas de 0,1 s. R_J = portée de tête du joueur J, formule de R85 (`PorteeDeTete`) : taille / 100 + `duel_aerien.detente` × detente / 100 + `duel_aerien.timing` × (timing / 100 − 0,5). Acces(J, P) = la formule de R57 (`Acces` dans `CourirAuBallon`) : réaction restante + DureeDeCourse(max(0 ; |J − P| − `controle.rayon`), a_J, v_J). v_J : vitesse maximale de J (R7).

R170. **On joue de la tête un ballon à sa portée.** Allumée (Physique). Pour chaque joueur de champ J, sa **fenêtre de tête** est l'ensemble des hauteurs h du ballon, en descente, telles que `ballon.hauteur_pied` < h ≤ H_J, avec **H_J = min(`ballon.hauteur_tete` ; R_J)**. Partout où la Physique lit « à hauteur de tête » pour un joueur, elle lit sa fenêtre :
1. **R108, point de tête** (`PointDeTeteDe`) : un point Q_k de la découpe compte pour J si Q_k.Hauteur ≤ H_J (au lieu de `ballon.hauteur_tete`), le reste du test inchangé.
2. **R85 et R109** (`ChercherLaTete`, `FenetreDeTete`) : la fenêtre du tronçon se calcule **par joueur**, avec H_J à la place de `ballon.hauteur_tete`. Un joueur ne compte en un point que s'il est dans le rayon (`duel_aerien.rayon`, inchangé) **et** si le ballon y est dans sa fenêtre. Duel (R85) : le premier point où chaque équipe a au moins un tel joueur ; le duel oppose, dans chaque équipe, le plus proche de ces joueurs (comme aujourd'hui). Tête seule (R109) : le premier point où un envoyé est un tel joueur.
3. La chance du duel (R85) ne change pas. La ligne `tete` garde ses champs ; sa `hauteur` est désormais au plus H_J.
4. R_J ≤ `ballon.hauteur_pied` : fenêtre vide, J ne joue jamais de la tête (il peut encore jouer le ballon du pied, R58).
- Éteinte : `ballon.hauteur_tete` pour tous, au bit près. *Comportement réel* : D1. **Sans source** : C5-1 (la portée de R85, faite pour comparer deux joueurs, sert aussi de hauteur de contact ; à 50 partout et 1,80 m : 2,10 m).

R171. **On dispute le premier contact.** Allumée (Physique, retouche de R108 dans `ChoisirPourLeBallonDispute`). Au **premier pas** d'un vol disputé (R108 : un joueur envoyé par chaque équipe), une fois E_A et E_B choisis par R108 avec leurs points :
1. Si les deux ont un point de tête aux pas K_A ≠ K_B, le **premier contact** est le point Pc de celui dont le K est le plus petit (K_c, t_c = K_c × 0,1 s depuis la photo). Si un seul a un point de tête, Pc est le sien. Si aucun n'en a, ou si K_A = K_B (même point de la trajectoire), rien ne change.
2. L'autre envoyé E_o (partenaire visé compris : l'attaquant dispute aussi le contact du défenseur) **va à Pc** si Acces(E_o, Pc) ≤ t_c + `duel_aerien.rayon` / v_{E_o} (à 10⁻⁹ près, la marge de R108). Son entrée dans l'état du ballon disputé devient (E_o, Pc, point de tête vrai, pas du ballon = photo.Pas + K_c). Sinon, il garde le point de R108 (son point de tête plus tardif, ou le point de chute).
3. Les pas suivants du même vol : la règle de R108 (« un envoyé qui a un point de tête le garde […] tant que le ballon n'est pas passé par ce point ») s'applique à Pc. Le choix attendre / attaquer se fait par `EnvoyerVers` avec `choixAuPoint` (inchangé) : un joueur qui arrive après t_c attaque.
4. R171 ne change ni **qui** est envoyé, ni le rayon, ni R85 : c'est R85 qui dit, au contact, s'il y a duel.
- Éteinte : les points de R108, au bit près. *Comportement réel* : D2. **Sans source** : C5-2 (la tolérance de retard = le temps de couvrir `duel_aerien.rayon` à pleine vitesse ; 0,214 s à 7 m/s).

R172. **Le dribble peut finir en faute.** Allumée (Physique, `ResoudreLeDuel`). Pour un duel déclenché par **DRIBBLER seul** (déclencheur `dribble`, aucun tacle) : l'arbitre tire d'abord U (flux « arbitre ») ; si U < Pfaute = borner(`faute.base` + `faute.part_dos` × [a = −1] ; `faute.min` ; `faute.max`), l'issue est `faute`, fautif le défenseur dribblé, victime le porteur, au lieu du porteur : `CommettreLaFaute` sans changement (coup franc, ramené sur la limite si dans la surface du fautif). Sinon, le tirage de R83 (flux « physique ») comme aujourd'hui. a : l'angle de R83 (`EstimationDuDuel.Angle`).
1. A = 0 : le geste DRIBBLER ne porte pas l'agressivité du défenseur, et la Physique ne lit pas la tactique.
2. Tirages imposés d'une situation, règle allumée : ceux du dribble deviennent (U arbitre, U physique), dans cet ordre.
- Éteinte : aucun tirage de l'arbitre sur un dribble seul, au bit près. *Comportement réel* : D3. **Sans source** : C5-3 (la même loi de faute que le tacle, R82), C5-4 (A = 0).

R173. **Le duel aérien peut finir en faute.** Allumée (Physique, `JouerLaTete`). Dans un duel aérien (R85), après le contrôle du hors-jeu et le tirage du gagnant (U du flux « physique », inchangé) : l'arbitre tire U (flux « arbitre ») ; si U < Pfaute_air = borner(`faute.base` ; `faute.min` ; `faute.max`) :
1. le **perdant** du duel est le fautif, le gagnant la victime ;
2. lignes, dans l'ordre : `duel` (aérien, comme aujourd'hui) ; la ligne de la frappe en cours s'il y en a une (issue `recue` si la victime est un partenaire du frappeur, `contree` sinon, comme pour une tête) ; puis `CommettreLaFaute(etat, victime, fautif, cx, cy, …)` au point au sol du contact (coup franc à l'équipe de la victime, ramené sur la limite si c'est la surface du fautif) ;
3. **pas de tête** : ni tirage z, ni ligne `tete`, ni remise ni dégagement ; les deux joueurs sont « servis » (R58) ; le ballon disputé est effacé.
Sinon, la tête comme aujourd'hui.
- Tirages imposés d'une situation : (U physique, U arbitre, z).
- Éteinte : aucun tirage de l'arbitre dans un duel aérien, au bit près. *Comportement réel* : D4. **Sans source** : C5-5 (la chance de faute d'un duel aérien = celle d'un tacle de face à agressivité neutre), C5-6 (le fautif est le perdant).

## 3. Données

**Aucun réglage nouveau.** Valeurs réemployées : `ballon.hauteur_pied` (1,0 m), `ballon.hauteur_tete` (2,6 m, devient le plafond de la portée), `duel_aerien.detente` (0,6), `duel_aerien.timing` (0,2), `duel_aerien.rayon` (1,5 m), `controle.rayon` (1,0 m), `faute.base` (0,10), `faute.part_dos` (0,15), `faute.min` (0,01), `faute.max` (0,6), attributs `taille`, `detente`, `timing`. Tout est caché au joueur.

Avec les valeurs de départ : R_J = 2,10 m à 50 partout et 1,80 m ; 2,43 m pour 1,95 m, detente 80, timing 50 ; 1,77 m pour 1,65 m, detente 20, timing 50. Tolérance de R171 à 7 m/s : 1,5 / 7 = 0,2143 s. Pfaute d'un dribble seul : 0,10 de face, 0,25 de dos ; d'un duel aérien : 0,10.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte | Exige |
|---|---|---|---|---|
| R170 | `AvecTeteASaPortee` | `tete_a_sa_portee` | `ballon.hauteur_tete` pour tous | R85 ou R109 (sinon sans effet) |
| R171 | `AvecPremierContactDispute` | `premier_contact_dispute` | points de R108 | R108 |
| R172 | `AvecFauteSurDribble` | `faute_sur_dribble` | pas de faute sur un dribble seul | duels au sol |
| R173 | `AvecFauteAerienne` | `faute_aerienne` | pas de faute aérienne | R85 |

« Exige » : sans la règle exigée, aucune différence (pas de refus).

**Option de match** `--avec-contacts-et-duels` : R170 à R173. Refusée sans `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective` (chantiers 1 à 4), avec un message qui donne la commande entière. `./simu rejouer` et `./simu lot --differencie` acceptent la même option, et un test le vérifie (règle du 20/12 : un outil de jugement doit voir ce qu'il juge).

## 4. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée, aucune estimation signée par le staff. Les attributs `taille`, `detente`, `timing` comptent désormais aussi pour **quand** un joueur touche le ballon. La consigne `bloc.agressivite_tacles` et le curseur `agressivite_duel` jouent sur la faute du tacle (R82), **pas** sur celle du dribble ni du duel aérien (A = 0, C5-4) : aucun réglage n'est promis là où le moteur ne l'exécute pas. En visionneuse : un défenseur qui court vers le point où son attaquant va sauter ; un grand qui touche le ballon avant un petit ; un coup franc sifflé après un dribble ou un duel de la tête.

## 5. Compteurs (des signaux, jamais des cibles)

Hors journal, sous « Contacts et duels (R170 à R173) » :
- (a) **Têtes** : têtes avec et sans duel ; hauteur moyenne du contact ; contacts refusés par la portée (un joueur dans le rayon, ballon au-dessus de H_J).
- (b) **Premier contact** : vols disputés ; envoyés déplacés vers Pc par R171 ; parmi eux, ceux qui finissent en duel aérien.
- (c) **Fautes par type** (tacle, dribble, aérienne) et **par zone** (tiers défensif, milieu, tiers offensif ; dans la surface, ramenées sur la limite).
- (d) **Duels aériens gagnés par équipe**, en part.
- (e) **Coût** : durée d'un match avant et après.
À comparer **après coup** à la fiche 03 : 10,7 à 13 fautes par équipe et par match ; 24 à 31 duels aériens par match (deux équipes, FBref, contredit de 20 % par la ligue allemande) ; 48 à 52 % de duels aériens gagnés par équipe. Un écart se note pour 2.6 avec le point sans source qu'il met en cause ; il ne se règle pas.

## 6. Validation : situations S118 à S121

Repère : A attaque vers u = 105, positions en (u ; v) de A. Attributs 50 et taille 180 sauf mention (vitesse 7 m/s, accélération 4 m/s²), crans 3. Gardien B en (103 ; 0), gardien A en (1 ; 0), figés. Les joueurs non cités sont à plus de 20 m de tout point de la scène. Chantiers 1 à 4 allumés. Les scènes aériennes posent le ballon en vol au pas 0 (vol en l'air : parabole exacte, aucune résistance de l'air hors du roulement, R12), avec une frappe en cours dont **les réactions sont écoulées** pour tous. **Les temps d'accès sont faits à la main avec la formule de R57, celle du moteur** ; le pas et l'issue d'un contact se lisent dans le journal. Si une scène ne montre pas ce qu'elle annonce, on change la scène (positions), jamais le constat ni une valeur.

**S118 « la tête à sa portée » (R170).** Ballon en (30 ; 0), hauteur 6,0 m, vitesse (10 ; 0) m/s, vz = 0 ; frappe de A6, visé A9. Points de la découpe en descente : P8 (38 ; 0) à 2,861 m, P9 (39 ; 0) à 2,027 m, P10 (40 ; 0) à 1,095 m ; retombée en (41,06 ; 0) à 1,106 s. A9 en (39 ; 0) à l'arrêt (Acces(P9) = 0 : point de tête P9). B4 en (44 ; 6) à l'arrêt : Acces(chute) = 1,685 s ≤ 1,106 + 1,0 : envoyé ; Acces(P9) = 1,848 s, Acces(P10) = 1,762 s : aucun point de tête, il court au point de chute, loin du ballon : pas de duel.
- **Allumée** : ligne `tete` de A9, `duel` non, **hauteur 2,10 m**, au point (38,92 ; 0) (le ballon descend à 2,10 m à 0,8917 s), au pas 9.
- `sans-regle` : **hauteur 2,60 m** au point (38,33 ; 0) (0,8326 s), au pas 9.
- `grand` (A9 taille 195, detente 80) : R = 2,43 m ; **hauteur 2,43 m** au point (38,53 ; 0) (0,8531 s).
- `petit` (A9 taille 165, detente 20) : R = 1,77 m ; P9 (2,027 m) n'est plus dans sa fenêtre, son point de tête est P10 (40 ; 0) ; **hauteur 1,77 m** au point (39,29 ; 0) (0,9286 s).
- Test exact : avec R_J ≥ 2,6 m pour tous (taille 200, detente 100), journal identique à la règle éteinte, au bit près.

**S119 « on dispute le premier contact » (R171, R170 allumée ; l'autre bouge).** Ballon en (30 ; 0), hauteur 2,3 m, vitesse (12 ; 0) m/s, vz = +1 m/s ; frappe de A6, visé A9. Avec R_J = 2,10 m : P3 (33,6 ; 0) à 2,159 m est hors fenêtre ; P4 (34,8 ; 0) à 1,915 m, P5 (36 ; 0) à 1,574 m, P6 (37,2 ; 0) à 1,134 m ; retombée en (39,53 ; 0) à 0,7943 s. A9 en (34,8 ; 1,0) : Acces(P4) = 0 : **Pc = P4, K_c = 4, t_c = 0,4 s**. B4 en (36,3 ; 0,6) à l'arrêt, seul joueur B : Acces(P4) = DureeDeCourse(0,6155) = **0,5548 s** (> 0,4 : P4 n'est pas son point de tête) ; Acces(P5) = 0 : point de tête de R108 **P5**. Tolérance : 0,4 + 1,5 / 7 = **0,6143 s ≥ 0,5548**.
- **Allumée** : la cible de B4 (motif `interception`) est **(34,8 ; 0)** dès le premier pas, et l'état du ballon disputé l'inscrit avec le pas photo + 4. B4 court vers A9 (il attaque). Le journal dit s'il y a duel au contact : **aucun nombre attendu** (R85 en décide au rayon).
- `sans-regle` : cible de B4 **(36 ; 0)**.
- `trop-loin` : B4 en (37,5 ; 1,8) : Acces(P4) = 1,0595 s > 0,6143 ; Acces(P5) = 0,8195 s, Acces(P6) = 0,6422 s : aucun point de tête ; cible **le point de chute (39,53 ; 0)**, avec et sans la règle.
- `miroir` : la même scène jouée par B vers u = 0 : mêmes temps, mêmes cibles en miroir.

**S120 « le dribble peut finir en faute » (R172).** A7 porteur en (70 ; 0), à l'arrêt. B6 en (71,8 ; 0), à l'arrêt, sans geste. Geste imposé à A7 : DRIBBLER B6 (1,8 m < `dribble.distance`). De face (a = +1), e = 0 : Pdef (R83) = 0,5 + 0,15 = **0,65** ; **Pfaute = 0,10**.
- Tirages (U arbitre 0,05 ; U physique 0,70) : **faute** de B6 sur A7 ; lignes `duel` (issue `faute`), `faute`, `ballon_mort` ; coup franc A en (70 ; 0).
- (0,50 ; 0,70) : pas de faute ; 0,70 ≥ 0,65 : **B6 éliminé**, A7 conduit vers (75,8 ; 0).
- `sans-regle`, tirage (0,05) : un seul tirage, le physique : 0,05 < 0,65, **B6 gagne le ballon**.
- `de-dos` : B6 en (68,2 ; 0) : a = −1, Pdef = 0,35, **Pfaute = 0,25** ; tirages (0,20 ; 0,70) : **faute** (0,20 < 0,25), alors que de face le même 0,20 ne donne pas de faute.
- `il-arrive` (l'autre bouge) : B6 court vers A7 à 3 m/s au pas du duel : e = 3 / 4 = 0,75, **Pdef = 0,725** ; Pfaute reste **0,10** (la vitesse n'entre pas dans R82).
- `surface` : A7 en (90 ; 5), B6 en (91,8 ; 5), tirages (0,05 ; 0,70) : faute dans la surface de B (u ≥ 88,5) : coup franc A **ramené en (88,5 ; 5)** ; compteur (c) « dans la surface » + 1.

**S121 « le duel aérien peut finir en faute » (R173 ; R170 allumée).** Ballon et frappe de S118. A9 en (39 ; 0,5), B4 en (39 ; −0,5), à l'arrêt : tous deux ont P9 pour point de tête ; au contact (38,92 ; 0), tous deux à 0,51 m : **duel**, chance de A9 0,50 (portées égales).
- Tirages (U physique 0,30 ; U arbitre 0,05) : A9 gagne, **B4 fautif** ; lignes `duel`, la ligne de la frappe de A6 (issue `recue` : la victime A9 est son visé), `faute`, `ballon_mort` ; coup franc A en (38,92 ; 0) ; **aucune ligne `tete`**, aucun tirage z.
- (0,30 ; 0,50) : pas de faute : la tête de A9 comme aujourd'hui.
- `sans-regle`, (0,30) puis z : la tête de A9, aucun tirage de l'arbitre.
- `dans-sa-surface` : frappe de B6 visé B9 ; ballon en (30 ; 0), hauteur 6 m, vitesse (−20 ; 0) m/s ; P9 en (12 ; 0). A4 en (12 ; 0,5), B9 en (12 ; −0,5). Tirages (0,70 ; 0,05) : B9 gagne, **A4 fautif dans sa surface** : coup franc B **ramené en (16,5 ; 0)**.

**Tests de sens du développeur** :
1. Tout éteint : les empreintes du LISEZMOI en vigueur le jour du code, au bit près (au 21/12 : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`) et celles des lots précédents avec leurs options ; S01 à S117 et leurs variantes inchangées. Aucun test existant affaibli.
2. Chaque interrupteur seul ne change que ce qu'il nomme. R172 et R173 éteintes : le flux « arbitre » n'est tiré que par les tacles (rang identique).
3. R170 : test exact de S118 (portées ≥ 2,6 m : identique à éteinte) ; un joueur plus grand, toutes choses égales, ne touche jamais le ballon plus tard.
4. R171 : un envoyé n'est jamais déplacé vers un point qu'il ne peut pas atteindre dans la tolérance ; les envoyés sont les mêmes qu'avec R171 éteinte.
5. R172, R173 : une faute dans la surface du fautif n'est jamais tirée dans la surface (aucun penalty) ; le fautif est toujours le défenseur dribblé (R172) ou le perdant (R173).
6. Deux photos identiques donnent le même match ; les deux équipes, en miroir, font les mêmes choix.

## 7. Ordre de travail et critères de fin

1. **Code** (`tech-moteur-physique`) : R170 et S118 ; R171 et S119 ; R172 et S120 ; R173 et S121 ; compteurs (a) à (e) ; l'option et son refus. `cd jeu && ./simu verifier` passe en entier.
2. **Textes à récrire dans la même tâche** : l'en-tête de `DuelsAuSol.cs` (« S'il contient un tacle, l'arbitre tire d'abord la faute » : le dribble seul aussi, règle allumée) ; l'en-tête de `JeuDeTete.cs` (fenêtre par joueur, faute aérienne) ; la docstring de `ChoisirPourLeBallonDispute` (R171) ; le `mecanisme` de `ballon.hauteur_tete` dans `agents.json` (« plafond de la portée de tête, R170 ») ; le LISEZMOI (option, empreintes).
3. **Mesure** (lot différencié, 20 graines) : E4 de la spec 09 ; E5 = E4 + `--avec-contacts-et-duels` ; ablations de E5 : sans R170 ; sans R171 ; sans R172 ; sans R173. Le lot `base` (10 graines) avec et sans l'option.

**Fini quand** :
- interrupteurs éteints, empreintes d'avant (test 1) ; les textes du point 2 relus et justes ;
- S118 à S121 montrent leurs constats, aux nombres écrits (hauteurs, cibles, Pdef, Pfaute, lieux des coups francs) ;
- les compteurs (a) à (e) sont relevés sur E4, E5 et les ablations ;
- **aucun nombre de fautes, de duels ni de buts n'est attendu.** On les compare après coup à la fiche 03 ; un écart se note pour 2.6 avec le point sans source qu'il met en cause (C5-1 à C5-6). Rien n'est réglé pour s'en approcher.

## 8. Ce que font les clubs adverses

Les mêmes règles pour les deux équipes, sur la même photo, avec les mêmes tirages. R171 vaut pour l'attaquant comme pour le défenseur ; R173 rend fautif le perdant, quelle que soit son équipe. Aucune information de plus pour l'ordinateur.

## 9. Trois exemples chiffrés

1. **Cas courant (S118)** : un long ballon tombe sur l'avant-centre seul. Aujourd'hui il le touche à 2,60 m, plus haut que sa tête ne peut monter ; avec R170, à 2,10 m (1,80 m, détente moyenne), 6 centièmes de seconde plus tard ; un avant-centre de 1,95 m à la détente de 80 le touche à 2,43 m.
2. **Cas limite, l'autre bouge (S119)** : l'attaquant est sous le ballon (point P4, 0,4 s) ; le défenseur, à 1,6 m de ce point, y arriverait en 0,555 s. Aujourd'hui il court vers son propre point, 1,2 m plus loin, où le ballon ne descendra jamais si l'attaquant le touche avant. Avec R171, il court vers l'attaquant : 0,555 s ≤ 0,4 + 0,214 s. Placé à 3,2 m de P4 (1,06 s), il est trop loin et ne change rien.
3. **Le joueur se trompe** : il monte `bloc.agressivite_tacles` au cran 5 pour que ses défenseurs « fassent plus de fautes » sur les dribbleurs. La faute d'un **tacle** de face passe de 0,10 à 0,18 (R82 : + 0,08 × A, A = 1). Celle d'un **dribble** subi reste 0,10, et celle d'un duel aérien aussi (A = 0) : la consigne ne rend ses défenseurs plus fautifs que quand ils taclent.

## 10. Cas limites

- R_J entre `ballon.hauteur_pied` et `ballon.hauteur_tete` : fenêtre réduite ; ≤ `hauteur_pied` : jamais de tête ; ≥ `hauteur_tete` : comme aujourd'hui.
- Un ballon dont le sommet est sous R_J mais au-dessus de `hauteur_pied` : la fenêtre commence à la descente (inchangé).
- R171 : les deux envoyés au même K : même point, rien ne change. Un envoyé encore dans sa réaction : R57 ne l'envoie pas (inchangé), R171 ne le déplace pas. Le gardien n'est jamais envoyé (R72).
- R172 : positions confondues : a = 0 (R83), Pfaute = `faute.base`.
- R173 : un hors-jeu au contact passe avant tout (aucun tirage). Un duel aérien sans frappe en cours (ballon libre) : pas de ligne de frappe.
- `faute.min` = `faute.max` = 0 : aucune faute, mais le flux « arbitre » est tiré quand même (comme R82).

## 11. Hors périmètre

Le tacle d'un autre joueur que le désigné (R80, R102, R152). Les cartons, l'avantage, la sévérité de l'arbitre (chapitre 7, « Arbitre et aléas » ; chapitre 4) : aucun arbitre nommé dans le moteur. Les écrans et duels sur coups de pied arrêtés (étape 6). Les courses vers le premier ou le second poteau (chantier 6, chapitre 6). Le rayon du duel aérien et la chance du duel (R85). La faute tactique (chapitre 6 : consigne `transition_defensive`, « faute tactique autorisée ou non », non lue avant l'étape 4).

## 12. Points sans source et questions pour la Recherche

C5-1 la portée de R85 comme hauteur de contact ; C5-2 la tolérance de retard de R171 (`duel_aerien.rayon` / v_max) ; C5-3 la loi de faute du dribble = celle du tacle ; C5-4 A = 0 pour le dribble et le duel aérien ; C5-5 la chance de faute d'un duel aérien = `faute.base` ; C5-6 le fautif aérien = le perdant.

**Règles non écrites faute de source** (aucune ne sera codée avant réponse) :
- **Protection de balle** (le porteur met son corps entre le ballon et l'adversaire). Rien dans `recherche/` (recherche sur « shielding », « protection », « protéger le ballon » : aucun résultat). Ce que le moteur fait aujourd'hui : un porteur à l'arrêt (R155 en arrête environ 1 800 par match avec le lot) est supposé tourné vers le but adverse (`duel_sol.vitesse_direction`), donc un défenseur devant le tacle « de face » (Pdef 0,65) ; s'il était dos au défenseur, ce serait « de dos » (Pdef 0,35, faute 0,25). La règle possible, une fois sourcée : le porteur arrêté sous pression se tourne dos au défenseur ; elle ne demande que le sens du corps, la formule de R83 existe déjà.
- **Maillot et charge** : aucune source ne décrit quand un défenseur retient ou charge, ni qui est fautif quand un porteur bute sur un défenseur (R155).
- **Penalty** : les Lois du jeu ne sont pas dans `recherche/`.

**Pour `recherche-football`** (lire d'abord `recherche/index-recherches-web.md`) :
- (i) Part des duels au sol (dribble contre défenseur) qui finissent en faute ; part de ces fautes de dos (C5-3, R172).
- (ii) Part des duels aériens sifflés, et qui est fautif (attaquant ou défenseur, gagnant ou perdant) (C5-5, C5-6).
- (iii) Lois du jeu de l'IFAB, version en vigueur, accès libre : Loi 12 (charger, tenir, contact imprudent), Loi 14 (penalty). Penaltys par match en première division (signal pour le compteur (c), « dans la surface »).
- (iv) Protection de balle : quand un porteur sous pression se tourne dos au défenseur, et ce que cela change à la dépossession (mesure ou source de formation).
- (v) Fautes « tactiques » (retenir un adversaire qui a passé) : part des fautes, zones, phase de jeu (pour l'étape 4).
- (vi) Placement au second ballon : à quelle distance du duel aérien se tiennent les joueurs qui ne sautent pas (fiche 05, H2 : extrait gratuit seulement).
- (vii) Hauteur de contact d'une tête en duel selon la taille et le saut (C5-1 ; H5 donne la taille, pas la hauteur).

## À VALIDER PAR RAPHAËL

A. **Un joueur par équipe attaque le ballon haut, et les deux équipes visent le même contact** (lecture de la fiche 05), plutôt que deux joueurs d'une même équipe sur le même ballon (demande de l'audit). *Proposition* : garder cette lecture ; si tu veux deux chasseurs par équipe, il faut d'abord une source (question vi).
B. **Pas de penalty** tant que les Lois du jeu ne sont pas sourcées. *Proposition* : demander la question (iii) à la Recherche (lecture libre et gratuite), puis une règle de plus dans ce chantier.
C. **La faute tactique (maillot)** attend la consigne `transition_defensive` (étape 4), qui la dit « autorisée ou non ». *Proposition* : l'écrire avec cette consigne, pas avant.
D. **La consigne d'agressivité ne joue pas sur les fautes de dribble ni de tête** (A = 0). *Proposition* : garder ; la faire jouer demanderait que le défenseur porte son agressivité dans chaque duel, sans source qui le demande.
E. **Ton regard** sur S118 (`grand`, `petit`) et S121 en visionneuse : un grand qui touche avant un petit, un coup franc après un duel aérien.

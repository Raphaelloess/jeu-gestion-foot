# v5 : « On se déplace dans le club » — lieux, écrans, système, données

Auteur : Conception (design-interface). Source de vérité : `conception/version-independant/` (chapitres lus : 01, 02 météo, 04, 07 météo, 08, 09, 11, 12 prix et fenêtres, 14, 17 installations, 25, 29) et `BRIEF-v5.md`. Données de départ : `v4/organisation-ecrans.md`, `v2/BRIEF.md`, `v2/ecrans-joueur-effectif.md`, `parties/entrainement-effectif.md`.
Cible : 1920×1080 ; doit tenir en 1366×768 et 2560×1440. Texte ≥ 14 px à 1080p. Tout en 2D.

Ce fichier décrit CE QUE CHAQUE ÉCRAN MONTRE et DANS QUEL ORDRE. Il ne choisit pas la direction artistique (Art) : il suppose seulement des aplats ou une trame, du papier, de la craie, du feutre, et il demande que tout texte soit posé sur une surface unie. Il ne crée aucune règle de jeu : chaque point que le doc ne tranche pas est marqué « À VALIDER PAR RAPHAËL » (récapitulatif en section 6).

Contraintes tenues partout : monde fictif ; aucune note globale, étoile, jauge, valeur marchande, jauge de moral ; chaque avis signé ; seul prix visible = une offre en négociation (écran 5) ; montants irréguliers.

---

## 0. Les 7 écrans retenus, d'un coup d'œil

| N° | Écran (nom v4 gardé) | Lieu | Objet de travail | Rôle |
|---|---|---|---|---|
| 1 | Messages | Bureau du manager | la lettre ouverte sur le sous-main | fil conducteur (obligatoire) |
| 2 | Entraînement | Bord du terrain d'entraînement | la planchette à pince | obligatoire |
| 3 | Effectif | Vestiaire (côté casiers) | la feuille d'effectif punaisée au panneau | écran très dense (obligatoire) |
| 4 | Fiche joueur | Là où l'on se trouve (superposée) | la chemise cartonnée ouverte | obligatoire |
| 5 | Recrutement | Cellule de recrutement | le dossier tapé à la machine + la liste de suivi | second écran dense, seul endroit à montrer un prix |
| 6 | Causerie (jour de match) | Vestiaire, jour de match | le tableau blanc magnétique + la feuille de causerie | jour de match, avant |
| 7 | Banc (jour de match) | Banc de touche, stade | la tablette de l'analyste (match 2D, mi-temps) | jour de match, pendant |

Non maquettés mais présents dans la navigation (carton « pas encore dessiné ») : Tactique (salle vidéo), Actualités et Calendrier (bureau), Transferts et Finances et Infos club (bureau de la présidence), Centre médical (infirmerie). Leur lieu est réservé sur le plan (section 1.1) pour que rien ne change plus tard.

Pourquoi ces 7 : ils couvrent les quatre moments du jeu (courrier, semaine, marché, match), les deux piliers du doc (marché à information imparfaite : écran 5 ; tactique reliée au moteur : écrans 6 et 7), le facteur humain (vestiaire : écrans 3 et 6) et la délégation (écrans 1 et 2).

---

## 1. Géographie du club

### 1.1 Le plan

```
                         NORD
   [CELLULE DE        [SALLE VIDÉO]        [BUREAU DE LA
    RECRUTEMENT]       (Tactique)           PRÉSIDENCE]
    (Recrutement)                           (Finances, Transferts,
         \                  |                Infos club)
          \                 |                /
 [BUREAU DU    ----------  COULOIR  ----------  [INFIRMERIE]
  MANAGER]                  |                   (Centre médical)
  (Messages,                |
  Actualités,         [VESTIAIRE] ---- tunnel ---- [STADE : banc, pelouse]
  Calendrier)          (Effectif,                   (Match)
       |                causerie)
     porte                  |
   extérieure        porte arrière
       \                    /
        [TERRAIN D'ENTRAÎNEMENT]
              (Entraînement)
                         SUD
```

Arêtes (un lieu touche l'autre) : Bureau–Couloir ; Cellule–Couloir ; Salle vidéo–Couloir ; Présidence–Couloir ; Infirmerie–Couloir ; Vestiaire–Couloir ; Bureau–Terrain (porte extérieure, la fenêtre du bureau donne sur ce terrain) ; Vestiaire–Terrain (porte arrière) ; Vestiaire–Tunnel ; Tunnel–Stade.
Règle : on ne saute jamais d'un lieu à un lieu non voisin sans passer, visuellement, par les lieux intermédiaires.

Le doc (ch. 17) ne cite que le terrain d'entraînement, le centre médical, le centre de formation et le stade comme installations. Bureau, salle vidéo, cellule, couloir, tunnel sont des lieux de décor : voir « À VALIDER » 1.

### 1.2 Entrée de navigation ↔ lieu (les noms v4 sont gardés, le lieu s'écrit dessous en petit)

| Entrée (nom v4) | Lieu affiché dessous | Écran |
|---|---|---|
| Messages | Bureau | 1 |
| Effectif | Vestiaire | 3 (4 depuis un nom) |
| Tactique | Salle vidéo | non maquetté |
| Entraînement | Terrain | 2 |
| Recrutement | Cellule | 5 |
| Match (visible seulement les jours de match et la veille) | Stade | 6 puis 7 |
| Plus ▾ : Actualités, Calendrier, Transferts, Finances, Infos club, Centre médical | Bureau, Bureau, Présidence, Présidence, Présidence, Infirmerie | non maquettés |

Raison de garder les mots v4 en premier : un joueur de Football Manager lit « Effectif », « Entraînement », « Recrutement » sans effort ; le lieu est un second niveau de lecture, pas un remplacement.

### 1.3 Transitions (toutes < 400 ms, jamais bloquantes)

| Trajet | Type | Durée |
|---|---|---|
| Bureau → Couloir, Couloir → Salle vidéo / Cellule / Présidence / Infirmerie / Vestiaire | « porte » : le lieu d'arrivée entre par le côté de la porte (glissement horizontal 40 px + fondu) | 180 ms |
| Bureau ↔ Terrain | « sortir / rentrer » : glissement vertical 60 px, la lumière passe de l'intérieur à l'extérieur | 300 ms |
| Vestiaire ↔ Terrain | « porte arrière » : même effet que sortir | 260 ms |
| Vestiaire → Tunnel → Stade | « tunnel » : zoom avant léger, bord sombre, 2 temps | 340 ms au total |
| Trajets de plus de 2 arêtes (Terrain → Cellule = Terrain–Bureau–Couloir–Cellule) | enchaînement accéléré : on voit passer le couloir, durée totale plafonnée à 380 ms | 380 ms |
| Fiche joueur (ouverture / fermeture) | la chemise se pose sur la table du lieu courant : montée de 24 px + fondu, le lieu derrière se voile ; aucun changement de lieu | 160 ms |

- Un nouveau clic pendant une transition l'interrompt : on arrive au bout instantanément.
- `prefers-reduced-motion` ou réglage « Animations : off » : toutes les transitions deviennent un changement immédiat (0 ms) ; les boucles d'ambiance (pluie, vapeur, drapeau, silhouettes, parallaxe) s'arrêtent sur une image fixe.
- Plan du club : touche P ou clic sur l'écusson ouvre un petit plan (celui de 1.1, 320 px, nu), qui marque « vous êtes ici » et permet d'aller dans un lieu.

---

## 2. La couche système (unique, identique partout)

Seule partie franchement « interface ». Barre fine de 48 px en haut (1080p), fond uni, texte clair, aucune ombre diffuse. Hors de cette barre, jamais d'information indispensable dans le décor.

```
| [écusson]  Messages(5)  Effectif  Tactique  Entraînement  Recrutement  Match  Plus▾ |  Mar. 15 déc. 2026 · [Matin | Après-midi]  Couvert 4° |  [ Décider (2) ] |
|            Bureau       Vestiaire Salle v.   Terrain       Cellule      Stade                                                    |
```

1. **Navigation par lieux** : 6 entrées + « Plus ». Entrée active : mot en clair + trait de 2 px sous le mot (couleur d'action du club) ; les autres en gris à contraste ≥ 4,5:1. Sous chaque mot, le nom du lieu en 12 px gris (≥ 12 px, mais jamais porteur d'information unique). Survol : fond plus clair + curseur main. L'entrée du lieu où l'on est n'est pas cliquable en plus.
2. **Messages non lus** : le nombre entre parenthèses accolé à « Messages », en chiffre blanc sur un petit disque de la couleur d'action (le seul disque coloré du système, c'est une alerte). Il passe à « 0 » sans disque quand tout est lu.
3. **Date et moment de la journée** : « Mar. 15 déc. 2026 » puis deux mots, **Matin** et **Après-midi**, dont l'actif est souligné (le doc, ch. 1, découpe la journée en deux demi-journées). La date du match prochain s'écrit dans l'infobulle : « Samedi 19 : AS Verchamp, à domicile, 15 h ».
4. **Météo** : un mot + une température arrondie (« Couvert 4° »). Trois ou quatre états seulement (ch. 2) : Dégagé, Couvert, Pluie, Gel (quatre états proposés, À VALIDER 3). Aucun pictogramme obligatoire : le mot suffit.
5. **Continuer** (bouton unique, à droite, couleur d'action pleine, 150×36 px au minimum). Le libellé dit toujours ce qui bloque :
   - « Décider (n) » tant qu'un message porte l'étiquette Décision non traitée (n messages) ; un clic ouvre le premier ;
   - « Continuer » sinon : avance de Matin à Après-midi, ou à la prochaine journée ; s'arrête sur le prochain événement (ch. 25) ;
   - « Aller au vestiaire » le jour de match, puis « Entrer sur la pelouse », « Reprendre » à la mi-temps.
   Le doc ne dit pas que les décisions bloquent l'avance : à VALIDER 4.
6. **Raccourcis clavier** (ch. 25 : tout au clavier ; le choix des touches est proposé, À VALIDER 5) :

| Touche | Effet |
|---|---|
| Espace | Continuer (si le focus n'est pas dans un champ) |
| 1 à 6 | aller au lieu de l'entrée 1 à 6 |
| P | plan du club |
| Échap | fermer (fiche, fenêtre, plan), sinon retour au lieu précédent |
| J / K | message suivant / précédent (écran 1) |
| Entrée | ouvrir l'élément sélectionné (message, ligne, fiche) |
| R, A, D | répondre, archiver, ouvrir le dossier lié (écran 1) |
| ↑ ↓ | ligne précédente / suivante dans un tableau |
| Tab / Maj+Tab | focus ; anneau de focus visible de 2 px, couleur d'action, jamais supprimé |
| Alt + A | animations on/off |

7. **Bouton d'ambiance (démonstration)** : hors de la barre, en bas à gauche, 11 px, gris, libellé « Ambiance ▾ » avec trois réglages (météo, résultat de la dernière rencontre, heure forcée). À retirer du jeu final : voir section 4.
8. **Messages d'état** : 4 s, en bas à droite de l'écran (« Réponse envoyée », « Séance modifiée »), sur fond uni. Pas de pied de page.
9. **Réglage des trois niveaux d'information** : « Affichage : Mots · Fourchettes · Chiffres » dans l'en-tête de l'objet (pas dans la barre système), global, modifiable sur place (v4, À VALIDER 6). Défaut : Mots. Voir écart 2.
10. **Accessibilité** : contrastes ≥ 4,5:1 (texte de l'objet ≥ 7:1) ; rien ne repose sur la couleur seule (une alerte = un mot ; un statut = un mot) ; taille du texte réglable (3 crans) ; palette daltonisme à prévoir (ch. 25).

Composants communs réutilisables (pas de composants géants) : `BarreSysteme`, `Signature` (nom, fonction, date, jamais sans nom), `Etiquette` (mot d'alerte : Blessé, Fatigué, À surveiller, Décision), `Tableau` (tri, focus, survol), `Chemise` (fiche joueur), `Tampon` (CONFIDENTIEL, REÇU, URGENT : décor sur l'objet, jamais l'information), `Toast`.

---

## 3. Les 7 écrans

Convention de lecture, pour chacun : LIEU, OBJET, CONTENU, INTERACTIONS (avec effet visuel), POINT FOCAL, CE QUI CHANGE (heure, météo, résultat), IMPERFECTIONS VOLONTAIRES, LECTURE EN 3 SECONDES. Les noms de colonnes et les textes entre guillemets sont à reprendre mot pour mot dans la maquette.

### Écran 1 — Messages (le bureau)

**À quoi il sert** : savoir ce qui demande ma décision aujourd'hui (fil conducteur du jeu, ch. 25).
**Lieu** : bureau du manager, au bout du couloir. Il touche le couloir (porte à droite) et le terrain d'entraînement (porte extérieure, fenêtre à gauche sur les terrains). Décor : fenêtre sur le terrain, mug fumant, pile de dossiers, lampe. Le décor est flou et sombre, jamais porteur d'information.
**Objet de travail** : une lettre posée sur le sous-main (feuille de papier, surface unie claire), à droite ; la liste du courrier sur un bloc de papier à lignes, à gauche. Le papier peut être de travers de 0,4° (le fond du papier seulement, le texte reste droit).

**Contenu**
- En-tête de l'objet : onglets « Boîte (5) · Envoyés · Archives », à droite « Affichage : Mots · Fourchettes · Chiffres ».
- Liste (gauche, 32 % de la largeur) : une ligne = signataire en gris, objet en blanc, jour. Non lu : objet en gras + point de 6 px. Décision en attente : le mot « Décision » à droite de la ligne, couleur d'action. Ligne sélectionnée : fond uni plus clair + filet gauche de 3 px. 8 lignes visibles sans défilement.
- Lettre (droite, 68 %) : « De : nom, fonction » ; « À : Étienne Carvalle » ; date et heure ; objet en titre condensé 28 px ; corps en 16 px, 68 caractères par ligne au plus ; signature (manuscrite pour le staff, tapée pour les externes) ; en bas de la lettre, les boutons-textes d'action. Les deux messages à décision portent un tampon « DÉCISION » légèrement de travers, en marge.
- Bande « Cette semaine » (sous la liste, trois lignes, 14 px, filets) :
  1. « Samedi 19, 15 h : AS Verchamp, à domicile (journée 17) »
  2. « Jeudi 17, 17 h : entretien proposé, La Gazette du Sud »
  3. « Mercredi : point médical sur la charge — Dr Ferrand »
- Les 10 messages sont en section 5.1 (données).

**Interactions**
- Clic sur une ligne (ou J/K, Entrée) : la lettre s'échange (la feuille précédente glisse de 20 px, 120 ms) ; le message passe en lu (le point disparaît, le nombre dans la barre baisse).
- « Répondre » (R) : sous la lettre, 2 à 3 réponses prédéfinies en boutons-textes (pas de saisie libre, le doc exclut les conversations libres, ch. 8) ; envoi → la réponse est ajoutée en bas de la lettre en écriture manuscrite et le message est copié dans Envoyés ; toast « Réponse envoyée ».
- « Archiver » (A) : la feuille se replie vers la droite (160 ms) ; la ligne disparaît de la Boîte, apparaît en Archives.
- « Ouvrir le dossier lié » (D) : ouvre l'écran lié avec transition de lieu (messages 3, 5, 9 vers Effectif/Fiche ou Entraînement ; message 5 vers Recrutement).
- Nom d'un joueur souligné dans une lettre : ouvre la Fiche joueur (écran 4) par-dessus le bureau.
- Message de décision traité : l'étiquette « Décision » disparaît ; si c'était le dernier, le bouton Continuer repasse à « Continuer ».
- Délégation (message 2) : « Déléguer la composition » ou « Je décide moi-même » : le choix est toujours montré avec ce que fait le staff (« Marc Valiot préparera la composition et vous la soumettra demain matin » / « Rien n'est préparé »).

**Point focal** : la lettre ouverte (≥ 45 % de la surface utile).
**Ce qui change**
- Heure : matin = lumière rasante froide par la fenêtre ; après-midi = lumière plus chaude et plus basse ; fin d'après-midi sur les jours courts = lampe allumée.
- Météo : pluie sur la vitre (boucle), vitre embuée par temps de gel ; le mug fume plus par temps de gel.
- Résultat : après une défaite, lumière plus froide, fenêtre plus grise, mug refroidi (plus de vapeur) ; après une victoire, une teinte plus chaude, vapeur. Ne change que le décor, jamais le contenu des messages (les messages dépendent des événements du jeu).
**Imperfections** : tache de café sur un coin de lettre, trombone, pli de la feuille, un dossier posé de travers, post-it manuscrit de l'adjoint (« Valcourt ? M.V. ») collé en marge du message 2.
**Lecture en 3 s** : une liste de messages à gauche, un message ouvert à droite, des boutons de réponse en bas : c'est une boîte de réception ; le mot « Décision » dit ce qui attend.

---

### Écran 2 — Entraînement (bord du terrain)

**À quoi il sert** : organiser la semaine de travail sans perdre le fil du prochain match.
**Lieu** : bord du terrain d'entraînement. Il touche le bureau (on est sorti par la porte extérieure) et le vestiaire (porte arrière, à droite de l'écran, derrière les plots). Décor : pelouse, plots, but, drapeau de corner qui bouge, silhouettes en chasubles qui trottinent (boucle), lumière qui tourne.
**Objet de travail** : la planchette à pince tenue au premier plan, à gauche ; une feuille volante scotchée à droite (retour du staff). Surface du papier unie.

**Contenu**
- En-tête de la planchette : onglets « Semaine · Individuel · Charge · Gardiens » (v4).
- **Semaine** (point focal, tableau 7 colonnes) : Lun 14 (passé, gris), **Mar 15 (aujourd'hui, colonne plus large, soulignée)**, Mer 16, Jeu 17, Ven 18 (étroite : veille), **Sam 19 (large : MATCH, écusson AS Verchamp, 15 h, « dom. »)**, Dim 20 (étroite). Deux créneaux par jour, nom de la séance en 14 px + intensité en mot (légère, normale, forte). Contenu : voir 5.5.
- **Séance du moment** (bandeau sous le tableau) : le créneau actif (Matin = Physique ; Après-midi = Technique), ses groupes en quatre listes de noms : Groupe complet · Gardiens · Allégé · Soins (voir 5.5). Chaque nom est un bouton.
- **Retour du staff** (feuille volante, trois notes, chacune signée) :
  - Charge : « La semaine est lourde. Si on garde ce rythme, les blessures musculaires vont arriver. » — Marc Valiot, adjoint
  - Santé : « Maury et Valcourt ont besoin de repos. Saint-Aubry reprend l'entraînement léger dans deux semaines environ. » — Dr Inès Ferrand
  - Progression : « Le pressing s'installe, mais Pradier manque de minutes pour progresser. » — Marc Valiot
- **Axes individuels** (4 lignes sur la planchette) : Chauvet — rôle de relayeur offensif ; Pradier — jeu de tête ; Roquelaure — placement sans ballon ; Saint-Aubry — programme de reprise (Dr Ferrand). Chaque ligne a sa source. Un axe sans créneau de travail l'écrit : « Aucun créneau ne le travaille cette semaine » (ch. 9).
- **Délégation** : « Marc Valiot prépare les séances ; vous validez. » avec le bouton-texte « Changer » (délégation de l'entraînement, ch. 25). Interrupteur « Assister aux séances » (ch. 9 : la présence améliore la séance).
- **Modèles de semaine** : liste déroulante « Semaine à un match · Semaine à deux matchs · Mes modèles ».

**Interactions**
- Clic sur un créneau (ou flèches + Entrée) : une petite feuille s'ouvre au-dessus : thème parmi 8 (physique, technique, plan de jeu principal, plan de rechange, coups de pied arrêtés, opposition, récupération, repos), intensité parmi 3 ; si le thème est tactique, une famille parmi 7 (structure, phases de consignes, pressing, liens, circuits, groupes de rotation, coups de pied arrêtés) avec la phrase « Famille conseillée : circuits » signée Marc Valiot (d'après l'écart entre positions voulues et réelles, ch. 29). Valider : le créneau est réécrit à la main sur la planchette (trait de feutre mal effacé sous l'ancien texte), et les silhouettes du décor changent d'activité si c'est le créneau du moment.
- Mercredi matin, changer « forte » en « normale » : toast signé « Marc Valiot : bien, ça ménage l'axe et les milieux. » (retour en mots, jamais en points).
- Clic sur un nom de groupe puis touches A/G/L/S (ou menu « Déplacer vers ») : le nom passe d'une liste à l'autre ; la chasuble de la silhouette correspondante change de couleur dans le décor ; une phrase signée répond (Valcourt vers Allégé : « Il souffle, c'est bien. » — M.V. ; Barral vers Allégé : « Ça ne le dérange pas, mais je préférais l'entraîner avec Escarpit. » — M.V.).
- « Assister aux séances » : la silhouette du manager apparaît au bord du terrain dans le décor ; une phrase : « Votre présence se verra. » — Marc Valiot.
- « Opposition interne » en jeudi matin : au plus une par semaine ; essayer d'en poser une deuxième : « Une seule opposition par semaine. » (message, créneau refusé).
- Clic sur un nom de joueur (hors manipulation de groupe, ou clic droit) : Fiche joueur (écran 4).
- Une semaine à deux matchs (modèle) : texte « presque aucun créneau de travail nouveau » (ch. 9).

**Point focal** : la colonne « aujourd'hui » de la semaine + les groupes juste dessous.
**Ce qui change**
- Heure : matin = herbe givrée / ombres longues ; après-midi = herbe chaude, ombre courte ; les silhouettes changent de pose selon le thème du créneau.
- Météo : pluie = traits de pluie en boucle, herbe plus sombre, silhouettes en k-way, film plastique sur la planchette (le papier reste lisible) ; gel = souffle blanc des silhouettes ; dégagé = soleil bas d'hiver. Pas d'effet de jeu (À VALIDER 7).
- Résultat : après une défaite, les silhouettes courent plus groupées, moins de bruit ; ambiance sonore plus sourde (asset audio). Décor seulement.
**Imperfections** : une chasuble par terre, trace de craie, ruban adhésif, annotation manuscrite de l'adjoint dans la marge (« Pradier : plus de jeu de tête ! »), ficelle de l'attache de la planchette.
**Lecture en 3 s** : un planning de semaine, aujourd'hui souligné, le match samedi en grand : c'est l'agenda d'entraînement de Football Manager ; les noms en listes dessous sont les groupes.

---

### Écran 3 — Effectif (le vestiaire, côté casiers)

**À quoi il sert** : savoir qui est disponible, qui joue, qui doit être surveillé. Écran très dense.
**Lieu** : vestiaire, mur des casiers vu de face. Il touche le couloir (porte à gauche), le terrain (porte arrière) et le tunnel vers le stade (porte à droite, fermée sauf le jour de match). Décor : casiers avec des noms, bancs, sacs, serviettes, lumière de plafonnier ; un casier est vide (celui de Saint-Aubry, blessé).
**Objet de travail** : une grande feuille d'effectif quadrillée punaisée au panneau, 78 % de la largeur ; à droite, une « fiche rapide » sur une feuille plus petite.

**Contenu** (16 lignes, aucune barre de défilement ; lignes de 32 px)
- En-tête : « Effectif · 16 joueurs », filtres « Poste : Tous ▾ », « État : Tous ▾ » ; « Affichage : Mots · Fourchettes · Chiffres ».
- Bandeau d'alerte (une ligne, 14 px, signé) : « Deux joueurs à surveiller cette semaine : Maury et Valcourt. » — Dr Inès Ferrand
- Colonnes, dans cet ordre (triables, flèche dans l'en-tête, en-tête de 12 px gris, en majuscules fines) : **N°** · **Nom** · **Nat.** · **Poste** · **Âge** · **Contrat** · **Forme** (mot) · **Condition** (mot, Dr Ferrand) · **Avis du staff** (une demi-ligne, signée par initiales) · **Dernier match** · **Statut**.
- Statut : texte gris pour le cas normal ; **seules les exceptions** portent une étiquette (mot + signe) : Blessé, Fatigué, À surveiller. Pas de colonne de moral, aucune couleur par joueur.
- Lignes : les 16 joueurs de 5.2. Dernier match = minutes jouées à Brétigne (« 90' », « 71' », « 19' », « banc », « absent », « prêt »).
- Fiche rapide (droite, joueur sélectionné) : nom 24 px ; poste, âge, contrat ; l'avis complet du staff avec signature ; trois mots (forme, condition, aisance au poste) ; boutons « Ouvrir la fiche », « Repos à la prochaine séance ».

**Interactions**
- Clic sur un en-tête (ou Tab puis Entrée) : tri croissant, puis décroissant, puis ordre d'origine ; la flèche s'affiche, les lignes se réordonnent sans animation longue (100 ms). Maj+clic : tri secondaire. Tri par défaut : poste (gardiens, défenseurs, milieux, attaquants).
- Survol d'une ligne : fond plus clair, curseur main. Flèches ↑↓ : la sélection se déplace, la fiche rapide se met à jour. Entrée ou double-clic : Fiche joueur (écran 4).
- Filtre État : « Disponibles / À surveiller / Blessés ».
- « Repos à la prochaine séance » : le joueur passe en groupe Allégé dans l'écran Entraînement (même source de données), toast « Valcourt sera allégé à la séance de l'après-midi. », sa ligne gagne la mention « allégé ».
- Survol de l'initiale de signature (« M.V. ») : infobulle « Marc Valiot, adjoint ».
- Pas de scroll horizontal. Sous 1500 px de large, les colonnes « Nat. » et « Dernier match » disparaissent (rien d'indispensable dedans).

**Point focal** : le tableau.
**Ce qui change**
- Heure : lumière de plafonnier constante ; le matin, des serviettes et des sacs encore posés ; l'après-midi, le vestiaire est vide (les joueurs sont à l'entraînement) : le décor se vide.
- Météo : chaussures boueuses et sol mouillé devant les casiers par temps de pluie.
- Résultat : après une victoire, des chants/silhouettes en discussion (boucle légère) ; après une défaite, silence, têtes baissées (silhouettes immobiles).
- Le jour de match, la même pièce sert à l'écran 6.
**Imperfections** : un coin de la feuille qui se détache, des punaises de couleur différente, un nom rayé au feutre (Aubanel, prêté) et réécrit à côté, une note adhésive « Maury : 70' max ? ».
**Lecture en 3 s** : un tableau de joueurs avec poste, âge, contrat, un mot sur la forme et la condition, un avis signé : c'est l'écran Effectif de n'importe quel jeu de gestion de foot.

---

### Écran 4 — Fiche joueur (la chemise ouverte)

**À quoi il sert** : me faire une idée de ce joueur avec ce que mon staff en sait.
**Lieu** : aucun lieu à elle : la chemise se pose sur la surface du lieu où l'on est (bureau, vestiaire, terrain, cellule). Le lieu derrière est voilé (plus sombre, flou). Fermer (Échap) ramène exactement au même lieu. Cela évite qu'un clic sur un nom fasse traverser tout le club.
**Objet de travail** : une chemise cartonnée ouverte, deux pages face à face, languettes d'onglets au bord (Aperçu · Contrat · Développement · Rapports · Historique, noms v4).

**Contenu (onglet Aperçu, page de gauche)**
- Carte d'identité agrafée en haut à gauche : à la place d'un portrait photographique, un cadre de portrait sobre (v3-v4 : « portraits sobres ») : tension avec le brief v5, voir À VALIDER 2.
- Nom en titre (36 px), puis une ligne : « Noé Valcourt · Armoricain · 30 ans · milieu central · pied droit · 1,81 m, 76 kg (mesuré) ».
- **Niveau de connaissance** (mot en gras, un des six du ch. 11 : inconnu, signalé, aperçu, suivi, connu, intime) + lien « Qui l'a observé ? » (liste des signataires). Pour Valcourt : « Intime ».
- **Résumé du staff** : pour (filet vert + mot « Pour ») et contre (filet rouge + mot « Contre »), 2 à 3 lignes chacun, chacune signée : voir 5.2. Tout le texte en police de rapport (machine à écrire ou serif), 16 px.
- **Statut** : « Titulaire régulier, ménagé samedi » (M.V.) ; « Pas sur le marché » ; contrat « jusqu'en juin 2027 ».

**Contenu (page de droite)**
- Trois colonnes **Technique / Mental / Physique** : en-tête gris 12 px, une ligne par attribut = libellé + mot (« Passe — bonne »). Signature en pied de colonne : Technique et Mental — Marc Valiot ; Physique — Dr Inès Ferrand. Niveau « Fourchettes » : « entre 12 et 14 » ; niveau « Chiffres » : « 13 (estimation de M. Valiot) ». Un attribut jamais sollicité en match : « pas observé » (ch. 11). Seule la fiche de Valcourt (et celles du recrutement) a ces trois niveaux (5.2) : les autres fiches affichent « Détail non rédigé dans cette maquette ».
- **Positions** : mini-terrain en 3 mots (« à l'aise », « correct », « gêné », v2), signés Marc Valiot.
- **Forme sur 20 matchs** : une frise de faits (V/N/D, minutes) + une phrase : « 17 titularisations, 2 entrées, 1 absence. 1 540 minutes. 2 buts, 3 passes décisives. » Aucune note de match.
- **Santé** : « Aucune blessure. Charge cumulée élevée. » — Dr Inès Ferrand.
- Boutons-textes : « Parler au joueur », « Ouvrir la négociation de contrat », « Proposer un prêt » ; « Retour » (Échap).

**Interactions**
- Clic sur une languette d'onglet : la page se retourne (140 ms). Clic sur « Qui l'a observé ? » : une petite fiche liste les signataires et le nombre de vues (pour un joueur du club : « suivi chaque semaine »).
- Survol d'un mot d'attribut : infobulle « d'après Marc Valiot, intime depuis 2 ans ».
- Survol du mot de connaissance : infobulle qui définit les six niveaux.
- Bascule des niveaux d'information : tous les mots des colonnes se transforment (largeur de colonne inchangée) ; signature toujours visible.

**Point focal** : le résumé du staff, en haut de la page de gauche.
**Ce qui change** : l'ambiance du lieu voilé derrière (heure, météo, résultat). La chemise reste identique. Pour un joueur d'un autre club : tampon « OBSERVÉ SEULEMENT PAR… » (nom) sur la chemise, attributs non observés écrits « pas observé », contrat « inconnu » tant qu'aucune offre n'est ouverte (v4).
**Imperfections** : une photo mal agrafée, un tampon « CONFIDENTIEL » partiel sur la page de droite, une annotation de l'adjoint au crayon.
**Lecture en 3 s** : un nom, un poste, un avis d'entraîneur et trois colonnes de qualités : c'est la fiche d'un joueur.

---

### Écran 5 — Recrutement (la cellule)

**À quoi il sert** : repérer des joueurs à suivre et savoir ce que mon recruteur en dit ; seul écran où l'on voit un prix, quand une offre est en négociation.
**Lieu** : la cellule de recrutement, pièce à gauche du couloir : mur de liège avec une carte punaisée de l'Armorie (épingles = clubs suivis), photos agrafées, étagère de classeurs. Elle ne touche que le couloir ; on y arrive du bureau en 2 temps (porte puis couloir).
**Objet de travail** : à gauche, la liste de suivi sur une feuille de tableur imprimée ; à droite, le rapport tapé à la machine, posé sur le bureau.

**Contenu**
- Onglets (v4) : « Suivi · Recherche · Rapports · Missions de repérage ».
- **Liste de suivi** (point focal secondaire, 44 % de la largeur, 8 lignes, triable) : colonnes **Nom · Nat. · Poste · Âge · Club · Connaissance · Avis de Paul Dessange** (mot court : « à recruter », « à revoir », « pas assez vu »). Voir 5.6.
- **Rapport signé** (point focal, 56 %) pour le joueur sélectionné (Tiago Velasco par défaut) : appréciation en mots ; trois forces ; trois doutes ; comparaison avec un joueur de l'effectif ; recommandation ; degré de confiance (ch. 11). Texte : 5.6. La citation de Paul Dessange est en machine à écrire, 18 px. En-tête : niveau de connaissance (mot gras, « Suivi ») + « Vu 4 fois par Paul Dessange ».
- **Offre en négociation** (bande en bas du rapport, seulement pour Velasco) — seul endroit du jeu où un prix s'affiche : « Négociation ouverte avec le CA Rivasol. Demande du club : 1 460 000 €. Notre dernière offre : 1 180 000 €. Réponse attendue avant vendredi midi. » Boutons « Ouvrir la négociation » (renvoie à Transferts, non maquetté), « Retirer l'offre ». Signature du conseil : « Le budget permet un renfort, pas deux. » — Élodie Marchetaux. Aucun autre prix ailleurs.
- **Mission de repérage** : bouton « Confier à Paul Dessange » + durée annoncée en jours (« 5 jours ») ; sur la carte, une épingle passe en couleur d'action quand la mission est en cours (décor + ligne de texte, car la couleur seule ne porte pas l'info).
- Panneau « Rapport sur le prochain adversaire » : lien « Rapport d'avant-match AS Verchamp » (ch. 11) vers la Causerie.

**Interactions**
- Tri par clic sur l'en-tête (comme Effectif) ; sélection d'une ligne = le rapport s'échange (feuille tapée qui glisse, 120 ms), la photo agrafée change.
- Survol d'une épingle de la carte : infobulle « CA Rivasol — 1 joueur suivi ».
- « Confier à Paul Dessange » : une ligne apparaît en tête de l'onglet Missions : « Repérage Dravie, ailiers, 5 jours » ; toast « Paul Dessange part mardi prochain. » (cohérent avec ch. 11 : capacité, trajets).
- Nom du joueur : Fiche joueur (écran 4, version « observé seulement par Paul Dessange »).
- Pas de colonne de prix, pas de classement d'un joueur par note.

**Ce qui change** : matin = lampe de bureau éteinte et fenêtre claire ; fin d'après-midi = lampe allumée ; pluie visible sur le lanterneau ; après une défaite, moins de monde dans la pièce ; les épingles de la carte ne bougent pas.
**Imperfections** : la machine à écrire a un « e » qui saute (le texte reste lisible), une photo décolorée, un classeur renversé.
**Lecture en 3 s** : une liste de joueurs observés à gauche, le rapport du recruteur à droite, le prix seulement quand il y a une offre.

---

### Écran 6 — Causerie d'avant-match (le vestiaire, jour de match)

**À quoi il sert** : annoncer l'équipe et choisir le ton de la causerie, juste avant le coup d'envoi (ch. 8 : « causerie définie par un ton parmi cinq et une cible : équipe, ligne ou joueur »).
**Lieu** : le vestiaire de l'écran 3, vu depuis le centre, côté tableau blanc. Il touche le couloir (arrière), le terrain d'entraînement (porte arrière) et le tunnel vers le stade (porte à droite, ouverte). Décor : joueurs assis sur le banc, silhouettes floutées, maillots accrochés.
**Objet de travail** : un tableau blanc magnétique à gauche (composition) ; une feuille de causerie sur un chevalet à droite.

**Contenu**
- Barre d'état (une ligne) : « Samedi 19 déc., 14 h 10 · AS Verchamp · à domicile · Dégagé, 7° » (la météo est une information de la couche système, reprise ici en lecture).
- **Tableau blanc** : le onze en 4-4-2 en aimants avec nom en dessous, banc à droite du terrain : voir 5.7. Lecture seule ; bouton « Modifier la composition » (renvoie à Tactique, salle vidéo).
- **Rapport d'avant-match** (3 lignes sous le tableau, signé Paul Dessange) : « Verchamp attend bas et sort vite sur son ailier gauche, Bastien Lacaze. » / « Il reçoit souvent seul dans le dos du latéral droit. » / « Je ne l'ai vu que deux fois : confiance moyenne. »
- **Feuille de causerie** (point focal) : trois étapes numérotées : 1. « Annonce au groupe » (case à cocher « Annoncer la composition maintenant »), 2. « Cible » : Équipe / Ligne (défense, milieu, attaque) / Joueur (menu avec les 16 noms) ; 3. « Ton » : cinq tons (À VALIDER 8) : Calme · Exigeant · Encourageant · Sec · Détendu ; chaque ton avec une ligne d'exemple (« Vous connaissez le plan. Restez simples. » pour Calme).
- Le capitaine parle en second (« Colombet a proposé de dire un mot », voir message 6) : case « Laisser parler Yanis Colombet » (décision du manager).
- Bouton principal : « Aller sur la pelouse » (le Continuer devient ce libellé).

**Interactions**
- Choisir un ton : la ligne d'exemple s'affiche sur la feuille en écriture manuscrite et une réaction **signée** apparaît à côté du chevalet, en mots, jamais en jauge : « Colombet hoche la tête. Chauvet fixe ses lacets. » — Marc Valiot. (La justesse de ces signes dépend de l'adjoint, ch. 14.)
- Choisir « Ligne : défense » puis « Sec » : « Delvaux serre la mâchoire, Maury ne dit rien. » — M.V.
- Clic sur un aimant (joueur) : Fiche joueur ; sur un joueur du banc : même chose.
- « Aller sur la pelouse » : transition « tunnel » vers l'écran 7.
- Le moteur produit le résultat : cette maquette ne montre qu'un état fictif de scène.

**Point focal** : la feuille de causerie.
**Ce qui change** : heure (14 h 10 : lumière de plafonnier + fenêtre haute avec ciel) ; météo (pas de pluie visible, un soleil bas par la fenêtre : « Dégagé ») ; résultat (la veille d'une défaite, le tableau porte une inscription effacée au feutre « 1–2 » encore visible ; après une victoire, le tableau est propre).
**Imperfections** : feutre mal effacé sur le tableau, aimants de travers, bouteille d'eau, maillot froissé.
**Lecture en 3 s** : la composition sur un tableau, le choix du ton à droite : c'est la causerie d'avant-match.

---

### Écran 7 — Banc de touche (match 2D sur la tablette de l'analyste)

**À quoi il sert** : suivre le match, crier une consigne, faire un remplacement, choisir deux actions à la mi-temps.
**Lieu** : le banc de touche, stade, assis à côté de l'analyste (Yaëlle Morin). Il touche le tunnel (derrière). Décor : pelouse, gradins flous, drapeau de corner, la pluie en boucle s'il pleut, lumière du jour qui baisse (un match à 15 h en décembre finit sous un soleil bas).
**Objet de travail** : la tablette de l'analyste tenue devant soi, 2D (le doc exclut la 3D, ch. 1). Surface d'écran unie sombre : texte clair, contraste élevé.

**Contenu — mode « pendant le match »**
- Barre de la tablette : « 34' · Valbrune 0 – 0 AS Verchamp » ; vitesse : « II  ×1  ×2  ×4 » (ch. 25 : pause autorisée sauf mode réaliste) ; bascule « Mode réaliste : pause interdite ».
- **Terrain 2D** vu de dessus : pions des 22 joueurs (maillots grenat / adverses), ballon, lignes tracées ; nom du joueur au survol seulement. Pas de numéro d'attribut.
- **Alertes en direct** (colonne de droite, ch. 29) : « Verchamp reçoit seul dans notre couloir droit (3 fois). — Yaëlle Morin » avec le bouton « Ouvrir le réglage ». En début de match : « Échantillon trop mince pour conclure. » (le panneau le dit).
- **Consignes criées** (4 à 5 boutons-textes, ch. 8) : « Remonter le bloc », « Serrer le couloir droit », « Jouer plus simple », « Presser plus haut », « Garder le ballon ». Effet : un délai de propagation s'affiche (« Le message arrive dans quelques secondes. — M.V. », ch. 7-8).
- **Remplaçants** (liste verticale à gauche, 3 noms : Escarpit, Valcourt, Lemoine) avec un mot : « Valcourt s'échauffe » / « Lemoine pas prêt » : un remplaçant non préparé n'entre qu'après un délai (ch. 8).

**Contenu — mode « mi-temps »** (s'ouvre à 45')
- Titre « Mi-temps · 0 – 1 · 12 minutes ».
- **Synthèse de l'analyste** (3 constats en mots, ch. 29) : « 1. Nous perdons trop de ballons dans notre tiers. 2. Lacaze est seul trois fois. 3. Chauvet s'éteint à droite. » — Yaëlle Morin.
- **Quatre actions, deux au choix** (ch. 8) : « Discours » · « Ajustement tactique » · « Entretien individuel » · « Soins ». Après deux choix, les deux autres sont grisées avec « Plus de temps. ».
- Bouton « Reprendre » (le Continuer du système).

**Interactions**
- Vitesse : clic sur ×2 = pions plus rapides + toast « ×2 ». Pause : un voile sombre sur le terrain, la tablette reste active.
- Alerte : clic sur « Ouvrir le réglage » : une feuille de réglage propose « Serrer le couloir droit » ; valider = la consigne est criée.
- Remplacement : clic sur Valcourt puis sur un pion (par ex. Tavernier) : « Valcourt entre dans quelques minutes. » ; une fois prêt, le pion change.
- « Entretien individuel » (mi-temps) : choisir un joueur puis un ton ; réponse en mots signée Marc Valiot.
- Clic sur un pion : Fiche joueur par-dessus la tablette.
- Dans cette maquette, 3 minutes de match fictives défilent en boucle (aucun résultat réel : « le moteur produit le résultat »).

**Point focal** : le terrain 2D de la tablette.
**Ce qui change** : heure (ombre plus longue en fin de match, lumière rasante) ; météo (pluie = traits en boucle, pelouse brillante, capuche de l'analyste ; gel = souffle blanc) ; résultat (si l'équipe mène, silhouettes du banc debout ; si elle perd, assises).
**Imperfections** : tablette un peu de travers, empreinte de doigt, petit autocollant du club sur le coin, tasse de café posée sur le banc.
**Lecture en 3 s** : un score, un terrain vu de dessus avec des points, des boutons de consigne : c'est l'écran de match.

---

## 4. L'ambiance variable et le scénario de démonstration

### 4.1 La variation choisie

**Sur le même écran : Entraînement (écran 2), « pluie » contre « dégagé »**, avec en second plan la Messagerie (écran 1), « défaite » contre « victoire » (lumière froide ou chaude). Les deux sont pilotés par le bouton « Ambiance ▾ » (hors couche système) et par Continuer.

| Variable | Effet décor | Effet sur l'objet (jamais l'information) |
|---|---|---|
| Heure (matin / après-midi) | lumière rasante froide ou plus chaude ; ombres longues ou courtes ; lampe allumée tard | aucun |
| Météo : Dégagé | ciel clair, soleil bas d'hiver | aucun |
| Météo : Couvert | ciel gris uniforme | aucun |
| Météo : Pluie | pluie en boucle, herbe sombre, k-way | film plastique sur la planchette (décor) |
| Météo : Gel | herbe givrée, souffle blanc | aucun |
| Résultat : dernière défaite | teinte plus froide et plus désaturée, silence | le message « Décision » de la présidente reste identique |
| Résultat : dernière victoire | teinte plus chaude, un son de rire dans le couloir | idem |

Les textes et les données ne changent jamais avec l'ambiance : seuls les événements du jeu (Continuer) les changent.

### 4.2 Scénario de démonstration (3 minutes, une main sur la souris)

1. **0:00** Mardi 15 déc., matin, Couvert 4°, défaite à Brétigne : on arrive sur le bureau (écran 1). Compteur de la barre : « Messages (5) » ; bouton « Décider (2) » ; lumière froide, mug qui ne fume plus. On lit la lettre de la présidente (message 1, ligne du haut, déjà ouverte).
2. **0:20** J : message 2 (Marc Valiot). Clic sur « Déléguer la composition » : la lettre se marque « Fait », toast « Marc Valiot préparera la composition ». Le bouton passe à « Décider (1) ».
3. **0:40** Dans la lettre du message 3 (Dr Ferrand), clic sur « Valcourt » : la Fiche joueur se pose sur le bureau (écran 4). Lire : résumé, « Intime », signature. Échap.
4. **1:00** Touche 2 (ou clic « Effectif ») : transition « porte » (couloir) : le vestiaire (écran 3). Trier par « Âge » (clic sur l'en-tête). Sélectionner Valcourt : « Repos à la prochaine séance ». Toast.
5. **1:25** Touche 4 (Entraînement) : trajet vestiaire → terrain (porte arrière, 260 ms). Valcourt est maintenant dans « Allégé ». Cliquer mercredi matin, passer « forte » à « normale » : toast signé Marc Valiot.
6. **1:50** Bouton « Ambiance » : passer en Pluie : la scène se met à pleuvoir, la planchette reste lisible. Retour en Dégagé.
7. **2:05** Touche 5 (Recrutement) : sortie du terrain, passage par le bureau et le couloir (380 ms), la cellule (écran 5) : Tiago Velasco sélectionné, rapport de Paul Dessange, la bande « Négociation ouverte… 1 460 000 € ». Trier la liste par « Connaissance ».
8. **2:30** « Décider (1) » est repassé à « Continuer » (message 1 traité plus tôt) ; bouton Continuer : après-midi, lumière plus chaude ; Continuer encore jusqu'à samedi : la barre propose « Aller au vestiaire ».
9. **2:45** Écran 6 (causerie : Cible Équipe, ton « Calme », réaction signée) puis « Aller sur la pelouse » : le tunnel, l'écran 7 : la tablette, une alerte « Verchamp reçoit seul dans notre couloir droit », clic sur « Ouvrir le réglage ». Mi-temps : choisir « Discours » et « Soins ».
10. **3:00** Fin.

---

## 5. Les données (une seule source, fichiers séparés de l'affichage)

Chaque sous-section est un fichier à créer dans `maquette/donnees/` : `club.js`, `joueurs.js`, `staff.js`, `messages.js`, `calendrier.js`, `meteo.js`, `entrainement.js`, `recrutement.js`, `causerie-match.js`. Aucun affichage ne recopie un nom ou un avis : tout se lit dans ces fichiers.

### 5.0 Club (`club.js`)

- **Nom** : US Valbrune, Division 2 (monde fictif, pays : Armorie, v2). Couleurs : grenat et or (v2). Stade : « Stade Marc-Aurel ». Capacité : 11 800 places. Pelouse : « à surveiller » (Marc Valiot).
- **Histoire en deux lignes** : « Fondé en 1923 par les ouvriers de la fonderie de Valbrune, le club a connu deux saisons en première division, il y a vingt-sept ans, puis une longue traversée de la Division 2. Descendu en 2019, remonté en 2022 et resté dans la première moitié du tableau depuis, il vit sur sa réputation de club qui forme ses jeunes. »
- **Manager** : Étienne Carvalle. **Présidente** : Élodie Marchetaux.
- **Classement de D2 (après 16 journées)** : Plaine-Haute 36 · Mont-Clair 34 · **US Valbrune 32** · Cap-Rouge 30 · AS Verchamp 28 · Brétigne 27 · Lorvane 26 · Haut-Val 24 · Fontclair 22 (liste partielle). Changement par rapport à v4 : l'adversaire « Saint-Aubry » devient **AS Verchamp** (homonymie avec le joueur Léo Saint-Aubry).
- **Série** : D, D, V, N, V (la plus récente d'abord), Valbrune est passée de la 2e à la 3e place.

### 5.1 Messages (`messages.js`) — les 10 messages, écrits comme de vrais mails

Chaque message : id, expéditeur (nom + fonction), date, objet, lu/non lu, décision (oui/non), corps, boutons, dossier lié. Dates : mardi 15 déc. 2026.

| id | De | Date | Objet | État | Décision | Dossier lié |
|---|---|---|---|---|---|---|
| 1 | Élodie Marchetaux, présidente | Mar. 08 h 12 | Samedi, Verchamp : j'attends votre position | non lu | oui | Effectif / Fiche Valcourt |
| 2 | Marc Valiot, adjoint | Mar. 07 h 40 | Valcourt : je le ménagerais samedi | non lu | oui | Fiche Valcourt |
| 3 | Dr Inès Ferrand, médecin | Mar. 07 h 55 | Point médical du mardi 15 décembre | non lu | non | Effectif |
| 4 | Gianni Tessaro, agent | Mar. 09 h 03 | Rémi, et un petit mot entre amis | non lu | non | Fiche Chauvet |
| 5 | Paul Dessange, recruteur | Mar. 08 h 30 | Velasco (CA Rivasol) : mon rapport après la quatrième vue | non lu | non | Recrutement |
| 6 | Yanis Colombet, capitaine | Lun. 18 h 20 | Le groupe | lu | non | Causerie (samedi) |
| 7 | Yaëlle Morin, analyste | Lun. 21 h 05 | Synthèse Brétigne : trois constats | lu | non | Effectif |
| 8 | Willem Haverkamp, agent de Jules Pradier | Lun. 14 h 20 | Jules Pradier : une date | lu | non | Fiche Pradier |
| 9 | Tomasz Wrona, préparateur physique | Lun. 17 h 10 | Charge de la semaine | lu | non | Entraînement |
| 10 | Camille Rouvier, La Gazette du Sud | Lun. 11 h 30 | Un entretien jeudi ? | lu | non | Calendrier |

Textes complets (à reprendre tels quels) :

**1. Élodie Marchetaux** — « Étienne,
Je ne vais pas tourner autour : deux défaites de suite, dont une à domicile devant 6 400 personnes, ça se paie à la billetterie dès ce week-end. Les abonnés m'écrivent, et le conseil d'administration m'a demandé hier, très poliment, si nous tenions la trajectoire.
Je vous demande trois choses avant jeudi 18 h. Un : me dire si Valcourt jouera samedi, parce qu'on me dit qu'il est cuit. Deux : me confirmer que le dossier de l'ailier avance, Rivasol veut une réponse avant vendredi midi. Trois : une victoire contre Verchamp. Ce n'est pas une option, c'est ce qui me permet de défendre votre travail jeudi soir.
Je reste disponible.
Élodie Marchetaux, présidente »
*Réponses* : « Valcourt est à ménager, je vous le dis maintenant » · « Je décide samedi matin, après la séance » · « Je préfère qu'on en parle de vive voix jeudi ».

**2. Marc Valiot** — « Patron,
Valcourt a mal repris hier : cinq matchs en dix-sept jours, ça se voit aux courses de la fin de séance. Il fléchit après l'heure de jeu depuis trois semaines, vous l'avez vu comme moi à Brétigne. Je le mettrais sur le banc samedi et je le garderais pour la seconde période. Orsini peut tenir le milieu.
Maury me préoccupe aussi, mais derrière on n'a personne : Aubanel est prêté et Tavernier n'a pas le jeu de tête d'un axial. À vous de voir.
Si vous voulez, je prépare la composition et je vous la soumets demain matin. Sinon, dites-moi et je range ma feuille.
M.V.
P.S. J'ai mis une croix au crayon à côté du nom de Valcourt. »
*Boutons* : « Déléguer la composition » (effet : « Marc Valiot préparera la composition et vous la soumettra demain matin ») · « Je décide moi-même » (effet : « Rien n'est préparé »).

**3. Dr Inès Ferrand** — « Étienne,
Point médical, sans commentaire.
Saint-Aubry : entorse de la cheville droite, lésion modérée. Course légère dans deux semaines environ. Retour à la compétition : 3 à 5 semaines. Risque de récidive à la reprise : moyen.
Maury : raideur des ischio-jambiers, fatigue accumulée. Apte. Je déconseille 90 minutes samedi.
Valcourt : pas de blessure. Charge cumulée élevée. Séance allégée recommandée mercredi.
Lemoine : douleur au mollet gauche, la même qu'en octobre. Surveillée.
Tavernier : fatigué, apte.
Les autres sont aptes.
Dr I. Ferrand »

**4. Gianni Tessaro** — « Cher Étienne,
Permettez-moi d'abord de vous dire à quel point Rémi vous est reconnaissant : jamais il n'avait été aussi bien dirigé, il me le répète à chaque appel. Voilà pourquoi je me permets, en toute amitié, de vous écrire.
Vous avez sûrement entendu les échos : deux clubs de première division s'intéressent à lui, discrètement, comme il se doit. Rémi ne veut pas partir, cela va sans dire. Mais un garçon de 22 ans qui progresse ainsi, il serait naturel que son contrat dise un peu mieux ce qu'il représente pour vous. Je pense à quelque chose de simple, de propre, qui rassurerait tout le monde, la présidente la première.
Je suis à Valbrune jeudi. Un café ? Je connais un endroit.
Bien à vous, très cordialement,
Gianni Tessaro »
*Réponses* : « Proposer un rendez-vous jeudi » · « Répondre qu'on en parlera en janvier » · « Déléguer à Marc Valiot ».

**5. Paul Dessange** — « Patron,
J'ai vu Velasco dimanche à Rivasol, et trois fois avant. Quatre vues en tout. Ce que je peux dire : bon dans les duels, il redouble d'efforts quand son équipe est menée, il centre des deux pieds. Ce que je ne sais pas encore : s'il tient 90 minutes à notre rythme, et comment il réagit quand on le siffle. Je suis à moitié sûr de mon coup.
Pour un ailier droit, avec Saint-Aubry absent, c'est le profil qui nous manque. Rivasol a fini par répondre : ils demandent 1 460 000 €. J'ai mis le dossier en lien.
Paul Dessange »

**6. Yanis Colombet** — « Coach,
Je vous écris plutôt que d'en parler devant tout le monde. Après Brétigne, le bus est resté très silencieux, ce n'est pas bon signe. Les anciens pensent qu'on joue trop long. Les jeunes se demandent pourquoi Pradier n'a eu que dix-neuf minutes. Je ne dis pas que c'est juste, je dis ce que j'entends.
Si vous voulez, je peux dire un mot à l'équipe avant samedi. Dites-moi.
Yanis »

**7. Yaëlle Morin** — « Synthèse de Brétigne, trois constats.
1. Nous avons perdu la plupart de nos ballons dans notre propre tiers, surtout sur la relance de Maury vers Valcourt.
2. L'ailier gauche de Brétigne s'est trouvé seul trois fois dans le dos de Delvaux avant l'heure de jeu.
3. Nos centres ont rapporté peu : nous n'étions que trois dans la surface quand le ballon arrivait.
Un seul match : à lire avec prudence.
Y. Morin, analyste »

**8. Willem Haverkamp** — « Monsieur Carvalle,
Jules a 18 ans, il marque en réserve, et il joue dix-neuf minutes par quinzaine. Je ne demande pas de promesse, je demande une date. À défaut, deux clubs de D2 sont prêts à le prendre en prêt dès janvier, et je ne vous cache pas que la famille y réfléchit. Réponse avant Noël.
W. Haverkamp »
*Réponses* : « Lui donner du temps de jeu samedi » · « Proposer un prêt à son agent » · « Ne pas répondre ».

**9. Tomasz Wrona** — « Étienne,
À Brétigne, le groupe a couru plus que sur les trois matchs précédents. La charge de la semaine est déjà lourde. Je propose de ramener la séance de mercredi matin de forte à normale pour tout le monde, et de garder forte pour les attaquants seuls. Je vous laisse décider. T. Wrona »

**10. Camille Rouvier** — « Monsieur Carvalle,
Après deux défaites, mes lecteurs aimeraient vous entendre. Quinze minutes jeudi à 17 h, au centre d'entraînement. Je vous poserai deux questions : l'absence de Saint-Aubry et la recherche d'un ailier. Je tiendrai compte de ce que vous direz, et seulement de cela.
Camille Rouvier, La Gazette du Sud »
*Réponses* : « Accepter jeudi » · « Déléguer à Marc Valiot (presse) » · « Refuser poliment ».

### 5.2 Joueurs (`joueurs.js`) — les 16, une seule source

Champs : id, n°, nom, nationalité, poste, âge, pied, taille/poids (mesure), contrat, forme (mot), condition (mot + signataire), statut, connaissance, avis court (signé), dernier match (minutes à Brétigne). **Aucun salaire** (À VALIDER 9).
Nationalités fictives (le doc ne tranche pas) : Armoricain (Armorie), Castelmarais (Castelmar), Dravien (Dravie), Norvaldais (Norvald), Mandalien (Mandalie). Voir À VALIDER 10.

| N° | Nom | Nat. | Poste | Âge | Pied | Contrat | Forme | Condition (signé) | Statut | Connaissance | Dernier match |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Lucien Barral | Armoricain | Gardien | 31 | droit | juin 2028 | régulier | Frais (I.F.) | Titulaire | Intime | 90' |
| 16 | Nils Escarpit* | Norvaldais | Gardien | 20 | droit | juin 2027 | en progrès | Frais (I.F.) | Remplaçant | Intime | banc |
| 4 | Yanis Colombet | Armoricain | Défenseur central | 28 | droit | juin 2029 | régulier | Frais (I.F.) | Titulaire, capitaine | Intime | 90' |
| 5 | Gilbert Maury* | Armoricain | Défenseur central | 33 | droit | juin 2027 | en baisse | Fatigué (I.F.) | Titulaire, Fatigué | Intime | 90' |
| 2 | Hugo Delvaux | Armoricain | Latéral droit | 24 | droit | juin 2028 | régulier | Frais (I.F.) | Titulaire | Intime | 90' |
| 3 | Mathis Roquelaure | Armoricain | Latéral gauche | 19 | gauche | juin 2030 | en progrès | Frais (I.F.) | Titulaire, jeune à suivre | Intime | 90' |
| 6 | Luka Tavernier* | Dravien | Milieu défensif | 27 | droit | juin 2028 | régulier | Fatigué (I.F.) | Titulaire, Fatigué | Intime | 90' |
| 8 | Baptiste Orsini | Castelmarais | Milieu central | 25 | droit | juin 2029 | en jambes | Frais (I.F.) | Titulaire | Intime | 90' |
| 14 | Noé Valcourt | Armoricain | Milieu central | 30 | droit | juin 2027 | irrégulier | À surveiller, charge (I.F.) | Remplaçant utile, À surveiller | Intime | 90' |
| 10 | Rémi Chauvet | Armoricain | Milieu offensif | 22 | droit | juin 2030 | en jambes | Frais (I.F.) | Titulaire | Intime | 90' |
| 7 | Léo Saint-Aubry | Armoricain | Ailier droit | 26 | droit | juin 2028 | — | Blessé : entorse de cheville, retour dans 3 à 5 semaines (I.F.) | Blessé | Intime | absent |
| 11 | Karim Belmont | Mandalien | Ailier gauche | 23 | gauche | juin 2029 | régulier | Frais (I.F.) | Titulaire | Intime | 71' |
| 9 | Anselme Rivoire | Armoricain | Avant-centre | 29 | droit | juin 2028 | régulier | Frais (I.F.) | Titulaire | Intime | 90' |
| 19 | Jules Pradier | Armoricain | Avant-centre | 18 | droit | juin 2031 | en progrès net | Frais (I.F.) | Jeune à suivre | Connu | 19' |
| 15 | Matteo Aubanel* | Castelmarais | Défenseur central | 21 | droit | prêté jusqu'en juin 2027 | en progrès | Frais (I.F.) | Prêté | Connu | prêt |
| 17 | Gaspard Lemoine* | Armoricain | Milieu central | 34 | droit | juin 2027 (derniers mois) | en baisse | Récidive possible (I.F.) | Remplaçant, À surveiller | Intime | non utilisé |

\* = changé par rapport à v4 : Étienne Maury → Gilbert Maury (homonymie avec le manager Étienne Carvalle) ; Tom Escarpit → Nils Escarpit, Samir Tavernier → Luka Tavernier, Victor Aubanel → Matteo Aubanel (diversité de nationalités demandée par le brief) ; contrat de Lemoine « jusqu'en 2026 » → « juin 2027 » (le 15 décembre 2026, un contrat « jusqu'en 2026 » finirait dans deux semaines : incohérent avec une saison qui finit en juin).

**Avis court** (colonne « Avis du staff » de l'Effectif, signature par initiales : M.V. Marc Valiot, I.F. Dr Inès Ferrand, T.W. Tomasz Wrona, P.D. Paul Dessange) :

| Joueur | Avis | Signé |
|---|---|---|
| Barral | Rassure sa défense, relance courte soignée. | M.V. |
| Escarpit | Réflexes francs, pas encore prêt pour un match à enjeu. | M.V. |
| Colombet | Capitaine naturel, parle à tout le monde. | M.V. |
| Maury | Lit bien le jeu, mais les jambes ne suivent plus après 70 minutes. | M.V. |
| Delvaux | Fiable, monte moins qu'avant. | M.V. |
| Roquelaure | Très vif, oublie parfois de revenir. | M.V. |
| Tavernier | Bon bloqueur, peut dépanner dans l'axe de la défense. | M.V. |
| Orsini | Passe sans trembler, tient mieux le ballon que le duel. | M.V. |
| Valcourt | A mal repris, à ménager samedi. | M.V. |
| Chauvet | Voit le jeu avant les autres, souffre quand on le presse fort. | M.V. |
| Saint-Aubry | Absent, reprise légère dans deux semaines environ. | I.F. |
| Belmont | Court beaucoup, se décide trop tard devant le but. | M.V. |
| Rivoire | Gagne ses duels aériens, se perd quand le bloc remonte. | M.V. |
| Pradier | Progresse vite, manque de minutes pour confirmer. | M.V. |
| Aubanel | Prêté, de bonnes nouvelles de son entraîneur. | M.V. |
| Lemoine | Expérimenté, le mollet revient régulièrement. | I.F. |

**Fiches détaillées** (5 joueurs ; les autres : « Détail non rédigé dans cette maquette ») : Valcourt, Chauvet, Pradier, Maury, Saint-Aubry.

**Noé Valcourt** (intime) — Pour : « Lit les temps de passe, rassure la défense. » (M.V.) · « Se replace sans qu'on le lui demande. » (M.V.) · Contre : « Il fléchit après l'heure de jeu. » (M.V.) · « Cinq matchs en dix-sept jours : les jambes en paient le prix. » (I.F.)
Attributs : mots, fourchettes, chiffres (« estimation », ±1, mapping : 8–9 limité ; 10–11 correct ; 12–13 bon ; 14–15 très bon) :

| Colonne | Attribut | Mot | Fourchette | Chiffre |
|---|---|---|---|---|
| Technique (M.V.) | Passe | bon | entre 12 et 14 | 13 |
| | Contrôle | bon | entre 11 et 13 | 12 |
| | Frappe de loin | correct | entre 10 et 12 | 11 |
| | Jeu de tête | limité | entre 8 et 10 | 9 |
| | Coups de pied arrêtés | correct | entre 9 et 11 | 10 |
| Mental (M.V.) | Vision | bon | entre 12 et 14 | 13 |
| | Décision | bon | entre 12 et 14 | 13 |
| | Sang-froid | très bon | entre 13 et 15 | 14 |
| | Placement défensif | bon | entre 12 et 14 | 13 |
| | Leadership | correct | entre 10 et 12 | 11 |
| | Intelligence tactique | bon | entre 12 et 14 | 13 |
| Physique (I.F.) | Endurance | correct (« fléchit après 60 minutes ») | entre 9 et 11 | 10 |
| | Vitesse | correct | entre 10 et 12 | 11 |
| | Force | correct | entre 10 et 12 | 11 |
| | Récupération | limité | entre 8 et 10 | 9 |

Aisance au poste (M.V.) : milieu central « à l'aise » ; milieu défensif « correct » ; milieu offensif « gêné ». Forme (20 derniers) : 17 titularisations, 2 entrées, 1 absence, 1 540 minutes, 2 buts, 3 passes décisives (faits, pas de note).

**Rémi Chauvet** (intime) — Pour : « Voit le jeu avant les autres, bonne qualité de passe. » (M.V.) · « Se replace bien quand l'équipe perd le ballon. » (M.V.) · « Récupère vite. » (I.F.) · Contre : « Souffre dans les duels quand on le presse fort. » (M.V.) · « Reste muet quand le match s'enlise, peu leader. » (M.V.) · Aisance : milieu offensif axe « à l'aise », ailes « correct », défense « gêné ». Mots d'attributs v2 (Passe très bonne, Contrôle bon, Dribble bon, Vision très bonne, Leadership faible…). Pas de fourchettes saisies.
**Jules Pradier** (connu) — Pour : « Marque en réserve, vif dans les petits espaces. » (M.V.) · Contre : « Joue dix-neuf minutes par quinzaine : il stagne faute de matchs. » (M.V.)
**Gilbert Maury** (intime) — Pour : « Lit bien le jeu, parle à sa ligne. » (M.V.) · Contre : « Les jambes ne suivent plus après 70 minutes. » (M.V.) · « Raideur des ischio-jambiers, apte, 90 minutes déconseillées. » (I.F.)
**Léo Saint-Aubry** (intime) — Santé (I.F.) : « Entorse de la cheville droite, lésion modérée. Retour dans 3 à 5 semaines (diagnostic assez précis). Risque de récidive : moyen. »

### 5.3 Staff (`staff.js`)

| Nom | Fonction | Initiales | Rôle dans la maquette |
|---|---|---|---|
| Marc Valiot | adjoint | M.V. | avis sur l'équipe, charge, progression, composition ; presse (délégation) |
| Dr Inès Ferrand | médecin | I.F. | santé, condition physique |
| Paul Dessange | recruteur | P.D. | rapports, missions, adversaire |
| Yaëlle Morin | analyste (ch. 4 : poste à part) | Y.M. | synthèses, alertes en direct |
| Tomasz Wrona | préparateur physique (ch. 4) | T.W. | charge de la semaine |
| Élodie Marchetaux | présidente | E.M. | budget, trajectoire, pression |
| Yanis Colombet | capitaine (joueur) | — | remarques du vestiaire |
| Gianni Tessaro | agent de Rémi Chauvet | — | acteur externe, mielleux |
| Willem Haverkamp | agent de Jules Pradier | — | acteur externe, direct |
| Camille Rouvier | journaliste, La Gazette du Sud | — | presse |

Chaque personne a 3 à 5 attributs cachés au joueur (ch. 4) : la maquette n'en montre aucun ; seuls les écrits les trahissent (agent gourmand, président patient ou pas).

### 5.4 Calendrier et météo (`calendrier.js`, `meteo.js`)

Date de départ : mardi 15 décembre 2026, matin.

| Date | Rencontre | Lieu | Résultat / heure |
|---|---|---|---|
| Sam. 14 nov. | Cap-Rouge | ext. | V 3–1 |
| Sam. 21 nov. | Haut-Val | dom. | N 1–1 |
| Sam. 28 nov. | Fontclair | ext. | V 2–0 |
| Sam. 5 déc. | Lorvane | dom. | D 0–1 |
| Sam. 12 déc. | Brétigne | ext. | D 1–2 |
| **Sam. 19 déc.** | **AS Verchamp (journée 17)** | **dom.** | **15 h** |
| Sam. 26 déc. | Mont-Clair | ext. | 15 h |
| Mer. 30 déc. | Cap-Rouge | dom. | 18 h |
| Sam. 2 janv. | Plaine-Haute | ext. | 15 h |
| Sam. 9 janv. | Brétigne | dom. | 15 h |

Changement par rapport à v4 (« journée 12 ») : 16 journées sont jouées avant le 19 décembre, donc la prochaine est la 17e.

Météo (quatre états : Dégagé, Couvert, Pluie, Gel ; températures arrondies, irrégulières ; À VALIDER 3) :

| Jour | Matin | Après-midi |
|---|---|---|
| Mar. 15 | Couvert 4° | Dégagé 8° |
| Mer. 16 | Pluie 6° | Pluie 7° |
| Jeu. 17 | Pluie 5° | Couvert 8° |
| Ven. 18 | Couvert 3° | Dégagé 9° |
| Sam. 19 | Gel −1° | Dégagé 7° (match 15 h) |
| Dim. 20 | Couvert 4° | Couvert 6° |
| Lun. 21 | Pluie 5° | Pluie 6° |

### 5.5 Séances et groupes (`entrainement.js`)

Semaine du match (cohérente avec `parties/entrainement-effectif.md` ; ch. 9 : un à deux créneaux par jour, huit thèmes, trois intensités) :

| Jour | Matin | Après-midi |
|---|---|---|
| Lun. 14 | Récupération, légère | Repos |
| Mar. 15 | Physique, normale | Technique, normale |
| Mer. 16 | Plan de jeu principal, forte | Plan de rechange, normale |
| Jeu. 17 | Opposition interne 11 contre 11, forte | Coups de pied arrêtés, légère |
| Ven. 18 | Préparation de l'adversaire (Verchamp), normale | Repos |
| Sam. 19 | MATCH, 15 h | — |
| Dim. 20 | Récupération, légère | Repos |

**Groupes** (séance Technique du mardi après-midi ; 16 joueurs répartis sans doublon) :

| Groupe | Chasuble | Joueurs |
|---|---|---|
| Groupe complet | jaune | Colombet, Delvaux, Roquelaure, Tavernier, Orsini, Chauvet, Belmont, Rivoire, Pradier |
| Gardiens | verte | Barral, Escarpit |
| Allégé | blanche | Maury, Valcourt, Lemoine |
| Soins | aucune | Saint-Aubry |
| Absent (prêt) | — | Aubanel |

Le doc (ch. 9) ne prévoit pas de groupes d'entraînement : voir À VALIDER 11.
**Axes individuels** : Chauvet (rôle de relayeur offensif), Pradier (jeu de tête), Roquelaure (placement sans ballon), Saint-Aubry (programme de reprise, I.F.).

### 5.6 Recrutement (`recrutement.js`)

Liste de suivi (8) ; pour chaque joueur : nom, nationalité, poste, âge, club, connaissance, avis de Paul Dessange.

| Nom | Nat. | Poste | Âge | Club | Connaissance | Avis (P.D.) |
|---|---|---|---|---|---|---|
| Tiago Velasco | Castelmarais | Ailier droit | 24 | CA Rivasol | suivi | à recruter |
| Idriss Sangaré | Mandalien | Ailier droit | 21 | Étoile de Maravel | aperçu | à revoir |
| Matej Hrabal | Dravien | Défenseur central | 27 | FK Vlatna | connu | à recruter |
| Anders Fjellberg | Norvaldais | Milieu défensif | 29 | Hjelmsund IF | signalé | pas assez vu |
| Oscar Delmotte | Armoricain | Milieu central | 19 | Cap-Rouge | aperçu | à revoir |
| Rafael Quintero | Castelmarais | Avant-centre | 26 | sans club | suivi | essai possible |
| Lamine Doumbia | Mandalien | Latéral droit | 22 | US Kéryan | signalé | pas assez vu |
| Piotr Zelenko | Dravien | Ailier gauche | 20 | FK Orlava | aperçu | à revoir |

**Rapport signé sur Velasco** (ch. 11 : appréciation, trois forces, trois doutes, comparaison, recommandation, confiance) :
- Appréciation : « Bon dans les duels, il se sacrifie pour l'équipe. »
- Trois forces : « Duels gagnés » ; « Centre des deux pieds » ; « Redouble d'efforts quand l'équipe est menée ».
- Trois doutes : « Tient-il 90 minutes à notre rythme ? » ; « Réaction quand on le siffle chez lui » ; « Jeu de tête : pas observé ».
- Comparaison avec l'effectif : « Plus direct que Belmont, moins fin que Chauvet. »
- Recommandation : « À recruter pour remplacer Saint-Aubry sur la durée de son absence. »
- Confiance : « Je suis à moitié sûr de mon coup. » — Paul Dessange
- Attributs (niveau « suivi », fourchettes larges, signées P.D.) : Duels « entre 12 et 15 » ; Centre « entre 11 et 14 » ; Endurance « entre 9 et 14 » ; Jeu de tête « pas observé ».
- **Négociation** : demande du CA Rivasol 1 460 000 € ; offre faite 1 180 000 € ; réponse avant vendredi 18 déc., 12 h. C'est le seul prix du jeu affiché. Fenêtre de transferts supposée ouverte du 1er décembre au 31 janvier : À VALIDER 12.
**Mission** : « Repérage en Dravie, ailiers, 5 jours » (en cours dans la démonstration, démarrée par le joueur).

### 5.7 Causerie et banc (`causerie-match.js`)

- Onze en 4-4-2 (samedi, composition préparée par Marc Valiot si délégation acceptée) : Barral ; Delvaux, Colombet, Maury, Roquelaure ; Chauvet (droite), Tavernier, Orsini, Belmont ; Rivoire, Pradier. Banc (3, l'effectif étant court) : Escarpit, Valcourt, Lemoine. Absents : Saint-Aubry (blessé), Aubanel (prêté).
- Rapport d'avant-match sur AS Verchamp (P.D.) : voir écran 6. Adversaire : Bastien Lacaze, ailier gauche.
- Alerte en direct à 34' (Y.M.) : « Verchamp reçoit seul dans notre couloir droit (3 fois). » Mi-temps : 0–1, score fictif de démonstration.
- Cinq tons de causerie (À VALIDER 8) : Calme · Exigeant · Encourageant · Sec · Détendu, chacun avec une ligne d'exemple.

---

## 6. Écarts entre le brief et le doc, et ce que le doc ne tranche pas

### 6.1 Écarts brief v5 ↔ doc (le doc fait foi)

1. **Adjoint « J. Ferrand »** dans le brief (exemple d'avis) contre **Marc Valiot (adjoint) et Dr Inès Ferrand (médecin)** dans v2 et v4, donc dans les données. J'ai gardé v4. Le doc (ch. 4) ne nomme personne : c'est le choix de v4.
2. **« Pas de note sur 20 »** (brief) contre le **niveau « chiffres exacts »** du doc (ch. 25 : « mots seuls, fourchettes chiffrées, ou chiffres exacts pour ceux qui les préfèrent »). Le doc l'emporte : le niveau « Chiffres » existe comme option, défaut « Mots », toujours signé « estimation » (ch. 11 : estimation et incertitude), et seulement pour Valcourt et le rapport de Velasco dans la maquette.
3. **« Pas de jauge colorée par défaut »** (brief) : le doc ne prévoit aucune jauge de moral (ch. 14) ; on n'en met aucune, pas même en option.
4. **Vestiaire lu par remarques du capitaine, attitude à l'entraînement, rumeurs** : conforme au doc (ch. 14 : remarques de l'adjoint et du capitaine, comportement à l'entraînement ; rumeurs dans « Le marché dans le vestiaire »). Seul point à noter : le doc cite aussi la « baisse des notes » comme signe ; la maquette ne le montre pas (aucune note affichée).
5. **« Match 2D sur la tablette de l'analyste »** : le doc (ch. 1 hors périmètre : la trois dimensions ; ch. 8, 29) ne décrit ni une vue 2D ni une tablette. Je l'utilise comme véhicule de présentation (panneau en direct, alertes, mi-temps), ce qui est cohérent avec ch. 29 (« panneau de données en direct »).
6. **Lieux du club (bureau, salle vidéo, cellule, couloir, tunnel)** : le doc ne les définit pas ; ch. 17 ne cite que terrain d'entraînement, centre médical, centre de formation, stade (niveaux de 1 à 5). Ce sont des lieux de décor. Au maximum, le niveau d'installation pourrait changer le décor (terrain plus ou moins soigné) : non spécifié.
7. **Groupes d'entraînement** : brief ; ch. 9 ne parle que de thèmes et intensités par créneau, et d'un axe individuel par joueur. Les groupes que je montre ne sont pas dans le doc.
8. **Météo qui change le décor et l'entraînement** : ch. 2 donne « trois ou quatre états » ; ch. 7 : météo et pelouse modifient le ballon et le taux d'erreur ; ch. 8 : report rare pour intempéries. Aucun effet sur l'entraînement : le décor de pluie sur l'écran 2 est de l'ambiance seule.
9. **Photos** : décision v3-v4 de Raphaël (« vraies photos libres, portraits sobres ») contre brief v5 (« pas de fausses photos, de visages réalistes inventés »). Je ne tranche pas : la maquette prévoit un cadre de portrait sobre, sans visage inventé (silhouette au trait) en attendant la décision (À VALIDER 2).
10. **Écran « Effectif » sélection multiple et actions groupées (v4)** : absentes du doc ; je les ai retirées, remplacées par une action sur une seule ligne (« Repos à la prochaine séance »).
11. **« Scrolling horizontal »** : aucun conflit avec le doc.

### 6.2 Ce que le doc ne tranche pas — À VALIDER PAR RAPHAËL

1. **Lieux et plan du club** (1.1) : le doc n'a pas de géographie. Option proposée : celle de la section 1.1 ; à valider avant de dessiner les décors.
2. **Portraits** : vraies photos libres (décision du 15/12) ou silhouettes au trait (brief v5). Option proposée : silhouettes au trait pour la maquette, photos libres plus tard si Raphaël maintient sa décision.
3. **Quatre états de météo** : Dégagé, Couvert, Pluie, Gel. Le doc dit « trois ou quatre états, selon le pays et la saison » (ch. 2) sans les nommer.
4. **Le bouton Continuer bloqué par les décisions** : le doc dit « jusqu'au prochain événement » (ch. 25). Option : un message à décision en attente est un événement qui arrête l'avance ; sans décision, Continuer avance.
5. **Raccourcis clavier** : le doc dit « tout au clavier » sans fixer les touches. Option : la liste de 2.
6. **Réglage des trois niveaux d'information** : global ou par écran (déjà posé en v4). Option : global, modifiable sur place.
7. **Effet de la météo sur l'entraînement** : non défini ; décor seulement.
8. **Les cinq tons de causerie** : le doc dit « un ton parmi cinq » sans les nommer (ch. 8). Option : Calme, Exigeant, Encourageant, Sec, Détendu.
9. **Salaire d'un joueur de mon club** : v4 le montrait dans la fiche ; le doc ne le précise pas. Option : ne pas l'afficher (seule la date de fin de contrat), le salaire étant une donnée de négociation.
10. **Nationalités et noms** : pays fictifs (Armorie, Castelmar, Dravie, Norvald, Mandalie). Le doc ne dit pas si les nationalités sont réelles ou inventées.
11. **Groupes d'entraînement** (Complet, Gardiens, Allégé, Soins) : le doc ne les prévoit pas. Option : les garder comme réglage de l'intensité individuelle d'une séance (un joueur allégé = une intensité plus basse pour lui), ce qui se calcule avec la charge et la fatigue (ch. 9).
12. **Dates de la fenêtre de transferts** : « deux fenêtres, dates variables selon les pays » (ch. 12) ; la maquette suppose la fenêtre d'hiver ouverte au 15 décembre.
13. **Fiche d'un joueur d'un autre club** : contrat « inconnu » sans offre ouverte (v4) ; le doc (ch. 12 : demander un prix renseigne mais révèle son intérêt) le laisse implicite.
14. **Le tampon « DÉCISION » et la couleur d'action** : choix de style (Art), non du doc.
15. **Un message peut-il être « délégué » (réponse à l'agent par Marc Valiot) ?** : ch. 25 liste « entraînement, amicaux, contrats des jeunes, presse » ; la négociation avec un agent n'y est pas. Option : proposer « Déléguer à Marc Valiot » pour la presse (message 10) et pour le contrat d'un jeune (message 8, Pradier, 18 ans) ; pas pour l'agent de Chauvet (message 4), le doc ne définissant pas l'âge limite d'un « jeune ».

---

## 7. Contrôle « un joueur de Football Manager comprend chaque écran en 3 secondes »

Fait sur cette spec. « Lu » = ce que l'œil attrape en premier.

| Écran | Lu en 3 s | Risque | Correction faite dans la spec |
|---|---|---|---|
| 1 Messages | liste à gauche, message ouvert à droite, mot « Décision » | le lieu (bureau) pourrait détourner l'œil du courrier | le décor est flou et sombre, la lettre fait ≥ 45 % de la surface, le bouton système dit « Décider (2) » |
| 2 Entraînement | planning de semaine, aujourd'hui souligné, match samedi en grand | les groupes en listes sous la planchette peuvent être pris pour une décoration | le bandeau « Séance du moment » nomme les quatre groupes en mots, avec des noms cliquables |
| 3 Effectif | tableau de 16 joueurs avec poste, âge, contrat, forme, condition, avis | 11 colonnes à 1366 px | « Nat. » et « Dernier match » disparaissent sous 1500 px |
| 4 Fiche joueur | nom, poste, résumé du staff, trois colonnes | la chemise à deux pages peut sembler décorative | tout le texte est sur un papier uni, les onglets gardent les noms v4 |
| 5 Recrutement | liste de joueurs suivis à gauche, rapport à droite, prix seulement dans la bande « Négociation » | la carte punaisée pourrait voler l'attention | elle est dans le décor flou, la liste et le rapport sont sur surfaces nettes |
| 6 Causerie | composition sur le tableau, choix du ton à droite | cinq tons qu'un joueur de FM ne connaît pas par leur nom | chaque ton porte une phrase d'exemple |
| 7 Banc | score, terrain vu de dessus, boutons de consigne | l'alerte peut se perdre pendant le match | l'alerte est en colonne de droite avec un bouton « Ouvrir le réglage » |

Limite assumée : ce contrôle est écrit par l'auteur de la spec, pas par un joueur ; il faut le refaire sur la maquette navigable avec deux personnes qui connaissent Football Manager, en leur montrant chaque écran 3 secondes puis en leur demandant ce qu'il sert à faire.

Audit des interdits du brief (sur la spec) : aucun dégradé violet/bleu/rose, aucune lueur, aucun néon ; pas de grille de cartes identiques (chaque écran a un objet unique) ; mise en page asymétrique (liste à gauche, lettre à droite ; tableau 78 % + fiche) ; aucun emoji ; icônes remplacées par des mots (Blessé, Fatigué, À surveiller, Décision) ; aucun lorem ipsum ; montants irréguliers (1 460 000 €, 1 180 000 €), noms de plusieurs nationalités, mails écrits comme de vrais mails. Reste à contrôler par Art : « 3 familles de polices au plus », le grain des matières, la DA tenue.

---

## 8. Ce qui reste

- Aucun fichier de données n'est écrit : cette spec contient le contenu exact des neuf fichiers de `maquette/donnees/`.
- Direction artistique et assets (photos, sons d'ambiance, illustrations) : non traités ici.
- Tactique, Actualités, Calendrier, Transferts, Finances, Infos club, Centre médical : lieux réservés, non maquettés.
- Vérification des droits des polices et des matières : `business-droits`.
- Je n'ai pas relu le ch. 3 (modèle du joueur), 6 (tactique), 7 en entier, 10, 12 (en dehors de prix/fenêtres), 15 : les attributs et les positions sont repris de v2.

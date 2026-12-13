# chef-bon-sens (Tour 1, 2026-12-13, lancé sur Opus)

POSITION : ni A, ni B, ni C tout de suite. D'abord corriger le défaut de contact déjà connu (R58, joueur surpris) et remesurer. Ensuite, C maintenant, A plus tard. B seulement en version gratuite.

POURQUOI :
1. **Le 43 % est un symptôme, pas la cause.** 530 contrôles « après interception » dans un seul match, c'est énorme : il n'y a que 1 307 passes. La spec le dit déjà sous R58 : 230 passes au sol sur 1 100 sont touchées par un presseur dans les 0,2 s, même dans son dos. Le repère réel est d'environ 3 % (R19). Le cas typique est chiffré (presseur de face à 0,77 m, ballon à 14,87 m/s) : p = 0,562, donc 44 % de ratés, exactement le taux observé. On mesure le contrôle de ballons que, dans le vrai football, personne n'aurait touchés. Si on règle R59 maintenant, on corrige le mauvais étage, ce qui est contraire au principe. Les 64 % de passes reçues viennent en partie de là aussi.
2. **Le principe, lu à la lettre, n'est pas tenable. Lu correctement, il l'est.** Il demande une source pour le *comportement* reproduit, pas pour chaque coefficient. Pour le contrôle, ce comportement est sourcé (coaching, D3 et D10 : contrôle lourd = pressing). Les valeurs (0,95, −0,25…) relèvent d'un raisonnement, comme les 0,4 m de `rayon_surpris`, déjà acceptés sur ce modèle. Il faut l'écrire noir sur blanc. Sinon, chaque paramètre sans source bloquera le moteur.
3. **La question oublie une piste évidente, gratuite.** StatsBomb publie des données ouvertes gratuites (dépôt public, sans compte), avec des événements « Miscontrol » et des réceptions marquées incomplètes. C'est un souvenir de ma part, pas une lecture : l'index des recherches n'en parle pas. Si c'est confirmé, on peut compter soi-même les contrôles ratés pour 100 réceptions sur quelques compétitions. Cela ferait de B une option à 0 €. Les licences pro d'Opta ou de Wyscout se négocient sur devis. Je n'ai pas leur prix, mais ce n'est pas un produit à 200 € par mois. B payant : non.

RISQUE PRINCIPAL : après la correction de R58, le taux de ratés reste haut et on a perdu une itération. C'est un risque réversible : la tâche 2.2 est déjà décidée, rien n'est jeté. Le risque inverse est pire : on baisse les malus de R59 pour masquer le défaut de contact, puis on les remonte quand R58 sera corrigé. Deux réglages faux empilés.

CONDITIONS :
- Ordre fixé : la tâche 2.2 (joueur surpris) est codée, puis le match 42 et un lot de matchs sont rejoués avant toute retouche de R59.
- Le compteur sépare les contrôles « après contact de départ » (moins de 0,4 s) des vraies interceptions, pour que Raphaël voie lui-même d'où viennent les ratés.
- Chaque valeur de R59 est marquée « raisonnement, sans source » dans la spec, avec la source qui permettrait de la revoir.
- La Recherche vérifie les données ouvertes de StatsBomb (existence, compétitions couvertes, événements disponibles). Elle compte les contrôles ratés pour 100 réceptions et range le résultat comme repère de plausibilité, pas comme cible.
- Plus tard, A remplace le tirage par des causes modélisées. C'est le bon objectif, mais pas le premier pas.
- Ce que Raphaël vérifie : avant et après R58, la part des passes touchées au départ (cible de signal : quelques %), puis le taux de contrôles ratés après interception sur la nouvelle base.

CE QUI ME FERAIT CHANGER D'AVIS : si, une fois R58 corrigé, les passes touchées au départ tombent vers 3 à 5 % et que les contrôles ratés après interception restent au-dessus de 30 %, R59 est vraiment en cause : je passe alors à C immédiatement, puis A. Et si les données ouvertes n'existent pas ou n'ont pas ces événements, B tombe entièrement.

CONFIANCE : forte sur le diagnostic (le chiffre 0,562 de la spec colle au 43 %), moyenne sur les données ouvertes (à vérifier).

Fichiers lus : /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md, /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R58, R59, R60), /home/user/jeu-gestion-foot/recherche/statistiques/04-passes-controles-choix.md. À noter pour la mémoire : aucune mention des données ouvertes de StatsBomb dans /home/user/jeu-gestion-foot/recherche/ (vérifié par une recherche dans les fichiers, 2026-12-13).

# chef-bon-sens (Tour 2, lancé sur Opus)

DÉSACCORDS :
- **Moi-même, au tour 1.** Mon diagnostic était faux sur un point. J'attribuais les 43 % au défaut de R58 (p = 0,562). Or R58 est déjà fusionné, et les 43 % sont mesurés après la correction. Je le retire.
- **chef-game-director** veut qu'on puisse attribuer plus de 30 % des ratés à une cause visible en revoyant l'action. Raphaël ne peut pas mesurer ça à la main sur des centaines d'actions : c'est un critère invérifiable. De plus, l'orientation du corps ne se voit pas sur des points en 2D tant qu'on ne la dessine pas. Elle doit être affichée, sinon elle n'est pas « visible ».
- **chef-recherche** (au moins 1 000 « Miscontrol » par condition) et **chef-cto** (au moins 500 au total) donnent deux seuils sans aucune base. Il faut en retenir un seul, écrit comme un raisonnement.
- Aucun membre n'a vérifié ce qu'il affirme sur les données ouvertes (StatsBomb, Wyscout CC BY 4.0) ni sur les prix des fournisseurs (Wyscout, Opta). Moi non plus. Tout cela reste à vérifier.

CE QUE JE CONCÈDE :
- **chef-avocat-du-diable** a raison, et les faits du CEO le confirment : le contrôle du receveur ne pèse que 13 % des pertes (73 sur 543). Le gros du problème, ce sont les 321 passes coupées en route : c'est un problème de choix de passe et de défense, pas de contrôle. Corriger R59 ne ramènera pas les passes reçues de 64 % à 80 %. Il faut le dire à Raphaël pour qu'il n'en attende pas autant.
- **chef-recherche** a raison sur les définitions. Chez nous, un « raté » est un ballon qui part à 2 m. Chez les fournisseurs, c'est une perte de balle. Tant qu'on n'a pas aligné ces définitions, aucune comparaison ne vaut rien.
- **chef-cto** a raison sur deux points. Remplacer le raté au hasard par un ballon qui garde sa direction est un petit changement, sans dépendance, qui se corrige facilement. Et toucher au malus de −0,25 déplacera les buts.
- **chef-moneymaker** a raison de garder une exception : un paiement unique de moins de 50 €, avec usage commercial autorisé, se défend.

POSITION FINALE : modifiée, à cause du fait du CEO qui remplit ma propre condition. Les passes au sol touchées dans les 0,4 s sont tombées à 4,4 %, dans ma fourchette de 3 à 5 %. Les contrôles ratés après interception restent à 43 %, au-dessus de mon seuil de 30 %. R59 est donc vraiment en cause, en particulier le malus de −0,25. Comme je l'avais annoncé, je passe à C, puis A.

Une limite à mon propre seuil : les passes lobées touchées restent à 27,5 %. C'est un signal à part, à ne pas mélanger avec R59.

Il ne faut pas retoucher les valeurs actuelles sans source. Ce serait viser un chiffre.

VOTE : **C → (B gratuit + raté physique, en parallèle) → A.**
1. **C, tout de suite.** Chaque valeur de R59 est marquée « raisonnement, sans source » dans la spec. On ne change aucune valeur.
2. **En parallèle :**
   - la Recherche définit la mesure (perte au premier contact) et vérifie la licence et la couverture des données ouvertes ;
   - la technique écrit le script de comptage ;
   - le raté devient physique : le ballon garde une part de sa vitesse, dans sa direction.
3. **A.** On réécrit la formule cause par cause, quatre causes au plus. Pour chaque cause, le sens est sourcé par le coaching ; l'ampleur vient des données ouvertes, sinon elle est marquée « sans source ».
4. **Ce que Raphaël vérifie :** le banc d'essai de la même passe jouée 1 000 fois. Il contrôle que le taux de raté monte avec chaque cause, sans viser de total. Il lit aussi le tableau des données réelles contre le moteur, par condition.

B payant : rejeté, sauf un paiement unique de moins de 50 €.

Sujet à poser à part : la ventilation des 321 passes coupées en route. C'est là que se trouvent les pertes de balle.

Fichiers lus :
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/fiche.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-13-board-controles-sans-source/tour-1-assemble.md

Je ne me suis appuyé sur aucune mémoire utilisateur.

# chef-bon-sens : plan de vérification du socle (2026-12-10)

Mission : `memoire/missions/2026-12-10-socle.md`. Rendu au CEO, recopié mot pour mot.

PLAN DE VÉRIFICATION DU SOCLE. Aucun verdict à ce stade. J'ai lu la fiche, le LISEZMOI, le plan du CTO et le guide ; je n'ai lu ni le code ni les trois rapports en entier.

Ordre : le vérificateur d'abord, le testeur ensuite, parce que la fiche de test ne doit promettre que ce qui a été constaté.

## 1. CONSIGNE pour `qualite-verificateur`

```
Vérifie le socle (jeu/, commit 8f147d8) contre les huit critères de
memoire/missions/2026-12-10-socle.md. Tu constates, tu ne corriges pas. Relance tout, ne crois
aucun rapport. Toute modification se fait dans une copie, /tmp/socle ; le dépôt ne reçoit que ton
rapport. Vide jeu/sorties/ après usage. Garde-fou qui refuse : ne contourne pas, écris « non lancé ».
C1. ./simu verifier : 256 sur 256 ; retrouve les trois tests exigés. Puis fausse une empreinte de
    tests/references/ : échec attendu, test nommé, code de sortie non nul.
C2. match --graine 42 deux fois (2bc9.97be.63b1), puis 43 (autre).
C3. rejouer --graine 42 --sans-ouvrir, deux fois : « OUI ». Ouvre la page avec Playwright, hors
    réseau : bandeau, 11 ronds, 11 carrés, ballon ; Lecture déplace, Pause fige, vitesse ; aucune
    erreur, aucun « http ». Change une position dans le journal copié, refabrique : la page suit.
C4. lot --matchs 1000 ; ballon.hauteur_max 2→3 : ESSAI-6 seule passe ROUGE ; un seuil changé
    change le verdict.
C5. Lis Match.Contrat, Match.Factice : une porte, aucune règle de la spécification. Moteur avant
    résultat : aucun score ni issue tiré d'abord puis habillé ; Mesures ne lit que le journal.
C6. Trois affichages du rapport tech-outils comparés aux tiens.
C7. PackageReference de tous les .csproj ; la version figée accepte-t-elle 10.0.405 ?
C8. Les cinq erreurs : français, quoi faire, code non nul, aucune trace brute.
Noms : aucun club, joueur, compétition réels dans jeu/.
Rapport : qualite/rapports/2026-12-10-verification-socle.md ; par critère : commande, affichage,
CONSTATÉ, ÉCART ou NON VÉRIFIABLE. Mac, Safari, Windows : non vérifiables ici.
```

## 2. CONSIGNE pour `qualite-testeur`

```
Écris qualite/fiches-de-test/2026-12-10-socle.md, pour Raphaël, sur son Mac, sans coder. Lis
d'abord le rapport du vérificateur : n'annonce que ce qu'il a constaté. Une action par étape, puis
« Tu dois voir », mot pour mot, puis « Si autre chose ».
0. Récupérer le projet : partie 4 du guide operations/guides/01-installer-le-necessaire.md.
   Terminal : partie 5, puis cd jeu.
1. ./simu verifier → RÉSULTAT : TOUS LES TESTS PASSENT (256 sur 256).
2. ./simu match --graine 42 → Empreinte : 2bc9.97be.63b1
3. ./simu rejouer --graine 42 → Identique au journal enregistré : OUI ; la page : les six points
   du LISEZMOI.
4. ./simu lot --matchs 1000 → le tableau du LISEZMOI, 6 verts sur 6.
Préviens : première fois lente, internet pour l'étape 1, « permission denied » → sh simu.
Si autre chose : ne rien réparer, copier tout l'affichage, noter l'étape, donner au CEO. Une
empreinte différente n'est pas une erreur de sa part : c'est le renseignement attendu.
Fin : une case par étape, et trois notes : macOS, numéro du kit, durée du lot.
```

## 3. Les trois risques à regarder en premier

1. **Empreintes différentes entre le Mac et Linux.** Tout le rejeu à l'identique en dépend. Seul Raphaël peut le dire.
2. **Raphaël bloqué avant la première ligne.** Kit 10.0.405 refusé, `./simu` non exécutable, ou page de 7,4 Mo jamais ouverte dans Safari. Le garde-fou du board dit alors de corriger la chaîne, pas le moteur.
3. **Des tests qui ne savent pas échouer.** 256 verts ne prouvent rien tant qu'on n'a pas vu un rouge provoqué, d'où l'essai de casse en C1 et C4.

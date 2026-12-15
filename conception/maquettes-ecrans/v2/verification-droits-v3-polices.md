# Vérification des droits : maquettes v3 (polices et prix des Transferts)

Date : 2026-12-15. Je ne suis pas juriste : je repère et je documente, je ne rends pas d'avis juridique.

**Source de cette vérification : ma mémoire, sans recherche web.** Rien ci-dessous n'a été relu sur la page officielle. Tant que la page n'a pas été relue, les trois polices ne sont pas « confirmées » : elles ne doivent pas entrer au registre comme vérifiées.

## 1. Les trois polices

| Police | Auteurs (de mémoire) | Licence attendue | Usage commercial dans un jeu vendu | Intégration locale (fichiers livrés avec le jeu) |
|---|---|---|---|---|
| Barlow Condensed | Jeremy Tribby | SIL OFL 1.1 | Permis (la licence autorise l'usage, la copie et la redistribution, y compris dans un produit vendu) | Permis |
| Source Sans 3 | Paul D. Hunt / Adobe | SIL OFL 1.1 | Permis | Permis |
| Source Serif 4 | Frank Grießhammer / Adobe | SIL OFL 1.1 | Permis | Permis |

Les trois sont distribuées sur Google Fonts, qui publie ses familles sous OFL (ou Apache 2.0 / Ubuntu Font Licence pour d'autres). Ces trois-là sont, à ma connaissance, sous OFL 1.1.

### Obligations communes de l'OFL 1.1 (de mémoire)
- **Livrer le texte de la licence** avec les fichiers de police, et conserver la ligne de copyright de chaque police. Prévoir un fichier du type `licences/polices/OFL-<police>.txt` dans le jeu, plus une page « Crédits et licences ».
- **Ne pas vendre la police seule.** Elle peut être incluse dans un produit vendu, mais pas commercialisée comme un produit à part.
- **Nom réservé.** Si la police a un « Reserved Font Name », une version modifiée ne peut pas garder ce nom. Si on ne modifie rien (fichiers pris tels quels), aucun souci. Si on convertit ou sous-ensemble les fichiers (par exemple en WOFF2), cela peut compter comme une modification : à vérifier, ou garder le nom d'origine sur des fichiers non modifiés. Les familles Source d'Adobe ont eu un nom réservé dans leurs anciennes versions : à confirmer pour la version 3/4.
- Une œuvre dérivée reste sous OFL. Cela ne touche pas notre code ni nos données, seulement la police modifiée.
- Ne pas utiliser les noms des auteurs pour promouvoir le jeu sans leur accord.

## 2. À confirmer sur la page officielle
Pour chaque police, page Google Fonts, onglet « License », et fichier OFL.txt du dépôt GitHub de la police :
1. La licence est bien « SIL Open Font License 1.1 ».
2. La ligne de copyright exacte (à recopier dans le fichier de licence livré).
3. La présence ou non d'un « Reserved Font Name », et ce qu'il interdit si on convertit les fichiers.
4. Que les fichiers téléchargés (TTF/OTF, pas un lien vers les serveurs Google) sont ceux qu'on embarque. Le jeu étant solo et local, **aucun appel aux serveurs Google à l'exécution** : un lien distant poserait aussi un problème de vie privée et de jeu hors ligne.
5. Une fois fait : ajouter les trois lignes au registre `business/droits/registre-des-licences.md` (format du skill), avec la date de vérification.

Question à poser à un juriste (à ajouter dans `questions-pour-un-juriste.md` si Raphaël le valide) : la conversion de format des polices OFL pour l'embarquement est-elle une « modification » au sens de la clause du nom réservé ?

## 3. Le 1,4 M€ de l'écran Transferts

Je n'ai trouvé aucun fichier v3 dans le dépôt : j'ai relu la spécification v2 (`v2/ecrans-transferts-recrutement.md`, ligne 66). Elle dit que l'écran Transferts est « le seul écran où figure un prix, et uniquement le montant proposé ou demandé dans cet échange », avec l'exemple « offre Valbrune 1,4 M » (chiffres fictifs, unité fictive).

- La règle fixe « aucune valeur marchande affichée » interdit une estimation de ce que **vaut** le joueur (une valeur, un prix de référence, une cote). Une offre d'un club en négociation est un **montant d'échange**, pas une valeur du joueur. Tant que l'écran n'affiche aucune valeur du joueur à côté ou en repère, c'est conforme.
- Deux conditions à vérifier sur la maquette v3 : (a) le mot « valeur » n'apparaît pas à côté du 1,4 M€ ; (b) il n'y a ni « valeur estimée », ni jauge, ni comparaison « offre / valeur ».
- Remarque hors de ma spécialité : `v2/ecrans-navigation-club.md` ligne 131 montre « Droits télé [1,4 M€] ». C'est un revenu du club, pas un prix de joueur : pas d'objection. À confirmer par le responsable des maquettes si le même chiffre apparaît sur deux écrans (risque de confusion).
- Côté noms : « Valbrune » et « Lorvane » sont à passer au contrôle de nom fictif (recherche d'existence de clubs) avant la version finale. Je ne l'ai pas fait ici, faute de recherche web.

## 4. Verdict

**ORANGE.**
- Polices : orange, pas rouge. Les trois sont attendues sous OFL 1.1, donc utilisables dans un jeu vendu et livrables localement, mais ma mémoire ne suffit pas : on ne les considère comme vérifiées qu'après relecture de la page officielle et ajout au registre.
- Prix 1,4 M€ : vert, sous les deux conditions du point 3.
- Pour passer au vert : relire les trois pages, copier les textes OFL dans le projet, remplir le registre.

## À valider par Raphaël
- Accord pour que quelqu'un relise les trois pages officielles (recherche web) afin de passer au vert.
- Accord pour la page « Crédits et licences » dans le jeu.

## Comment vérifier (pour Raphaël)
Ouvrir la page Google Fonts de chaque police, onglet « License » : on doit lire « Open Font License ». Ouvrir la maquette Transferts v3 : le 1,4 M€ doit être présenté comme « offre » d'un club, sans mot « valeur » ni estimation du joueur.

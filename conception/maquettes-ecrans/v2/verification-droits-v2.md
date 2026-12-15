# Vérification des droits : maquettes v2 (/home/user/design-out/project/*.dc.html)

Je ne suis pas juriste : je repère, je ne rends pas d'avis. Référence : `../verification-droits-fm24.md`. Aucune recherche web.

## Verdict : ORANGE. OK en interne, à corriger avant toute diffusion publique.

## À changer avant diffusion publique

1. **Menus « Planificateur », « Centre de données », « Vision du club », « Centre de développement »** : présents à la ligne 18 des 11 fichiers (Actualites, Calendrier, Club, Effectif, Entrainement, Finances, Joueur, Messages, Recrutement, Tactique, Transferts). Ce sont des noms de modules propres à la série, que la règle FM24 demande d'écarter. À renommer (ex. libellés génériques ou à nous). Remplacer dans les 11 fichiers.
2. **Mention « FM », « Football Manager », « FM24 »** : aucune trouvée dans les .dc.html. OK.
3. **Noms de lieux et clubs, non vérifiés contre de vrais noms** (pas de recherche faite, c'est interdit ici) : Plaine-Haute, Mont-Clair, Cap-Rouge, Saint-Aubry, Lorvane, Haut-Val, Fontclair, Valbrune, Valdor (Club l.28). Mont-Clair, Cap-Rouge, Saint-Aubry et Fontclair ressemblent à des toponymes français réels (communes ou clubs amateurs possibles) : à vérifier en priorité. « Armorie » : absent des fichiers.
4. **Médias et sponsors** : « La Gazette du Sud » (Actualites l.22, 26), « Brasserie Sud-Vallée » (Finances l.34), « Pierre-Vallet » (Club l.22, 34) : noms génériques, risque d'homonymie réelle (titres de presse, brasseries, personnes). À vérifier. Si doute, changer.
5. **Noms de club à vérifier** : « US Valbrune » (Club, Joueur, Tactique, Actualites) est le club principal, donc le plus exposé.

## Polices et icônes

- **Inter** chargée depuis fonts.googleapis.com (toutes les pages) : licence OFL 1.1, vente permise. Pour le jeu livré, l'embarquer en local, pas de chargement distant. Vérifier la ligne au registre.
- **Georgia** (Actualites : titres de presse) : police système Microsoft, non libre à embarquer. Acceptable en maquette ; pour le jeu, la remplacer par une police OFL (ou une autre). À inscrire au registre.
- **Icônes** : je n'ai pas identifié leur source dans les fichiers (Lucide/ISC annoncé par la charte). À confirmer et à inscrire au registre.

## OK en interne

Disposition en zones, thème sombre, libellés génériques (Effectif, Tactique, Finances, Calendrier, Messages…), polices Inter. Les points 1, 3, 4 et 5 ne bloquent pas un usage purement interne.

## Règle

Dans le doute, on n'utilise pas : rien de la liste ci-dessus ne sort en public tant que Raphaël n'a pas validé les remplacements.

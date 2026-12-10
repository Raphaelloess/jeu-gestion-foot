# Mission : le guide d'installation

Lancée le 2026-12-10, après la validation de l'option A par Raphaël.

## La fiche

```
MISSION : écrire le guide qui permet à Raphaël d'installer sur son Mac ce qu'il faut pour lancer le
socle du prototype, sans savoir coder.

POURQUOI : le board du 2026-12-10 demande un guide d'installation avant tout code. Raphaël a validé
l'option A le 2026-12-10 : la simulation en C# sur .NET 10.

LIVRABLE : operations/guides/01-installer-le-necessaire.md, au format du skill guide-d-installation.

CRITÈRES D'ACCEPTATION :
  1. Le guide commence par faire vérifier la version de macOS et la puce du Mac (Apple ou Intel) : où
     cliquer, ce qu'on voit. Il dit quoi faire si macOS est plus ancien que ce que .NET 10 demande.
  2. L'installation du kit de développement .NET 10 depuis le site officiel de Microsoft : quelle page,
     quel fichier selon la puce, chaque écran de l'installateur. Chaque fait (adresse, nom du fichier,
     version, systèmes pris en charge) est lu sur la page officielle, avec le lien et la date. Ce qui
     n'a pas pu être lu est écrit « non vérifié ».
  3. La vérification : ouvrir l'application Terminal, taper `dotnet --version`, ce qu'on doit voir.
  4. Récupérer le dépôt privé du projet sur le Mac, puis le mettre à jour quand Claude a poussé du
     nouveau : la méthode la plus simple pour quelqu'un qui ne code pas, et comment ouvrir le Terminal
     dans ce dossier.
  5. Pour chaque étape : ce qu'on fait, ce qu'on voit si ça marche, quoi faire si on voit autre chose.
     Aucune commande sans une phrase qui dit ce qu'elle fait.
  6. Une section « Ce que ce guide ne couvre pas encore » : lancer le socle, qui n'existe pas. Les
     commandes du plan technique y sont rappelées comme « à venir, non testées ».
  7. Aucun coût, ou alors chiffré.

SOURCES : technique/plan-technique.md (sections Technologies retenues, Lancer et tester) ;
technique/decisions/2026-12-10-choix-des-technologies.md (sections 4 et 13) ; memoire/contexte-jeu.md.

CONTRAINTES : Raphaël ne code pas et travaille sur un Mac. Uniquement des installateurs officiels :
aucun script copié d'un site tiers, aucun gestionnaire de paquets à installer en plus. Aucune donnée
sur Raphaël ou le projet dans une recherche web. Le guide n'a pas été essayé sur un Mac : il le dit
en tête, et Raphaël sera le premier à le suivre.

HORS MISSION : installer Godot ; écrire le socle ; choisir un éditeur de code.
```

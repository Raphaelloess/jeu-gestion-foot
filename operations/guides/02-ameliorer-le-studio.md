# Fiche : améliorer le studio (ce qui demande tes mains)

Écrite par le CEO le 2026-12-10. Rien de cette fiche n'a été essayé sur ton Mac. Trois parties indépendantes : fais-les dans l'ordre que tu veux. Coche, puis renvoie la fiche remplie.

## Partie A : réglages du projet (cloud), 5 minutes

**Pourquoi** : la Qualité ne peut pas ouvrir les sites qu'elle doit vérifier, et chaque session réinstalle .NET à la main.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| A1 | Sur claude.ai, ouvre le projet « Jeu Gestion Foot », puis les Réglages du projet, rubrique Environnement cloud. Clique sur la roue dentée à côté de l'environnement choisi. | Une fenêtre « Modifier l'environnement » avec une rubrique Accès réseau. | [ ] | [ ] |
| A2 | Dans Accès réseau, choisis **Complet** (en anglais : Full). | « Complet » est sélectionné. | [ ] | [ ] |
| A3 | Dans le champ du script de démarrage (en anglais : Setup script), colle les deux lignes ci-dessous, puis enregistre. | La fenêtre se ferme sans erreur. | [ ] | [ ] |

```
apt-get update -qq
apt-get install -y -qq dotnet-sdk-10.0
```

Si tu préfères ne pas tout ouvrir : garde « Limité » et ajoute un par un les sites que la Qualité cite dans ses rapports. C'est plus sûr, mais il faudra en ajouter à chaque nouveau site.

## Partie B : la chaîne chef → sous-agents sur ton Mac, 10 minutes

**Pourquoi** : dans le cloud, un chef ne peut pas lancer ses sous-agents (essayé le 2026-12-10 à 18 h). Sur ton Mac, d'après la documentation, il le peut. Si c'est vrai, les chefs dirigent vraiment leur équipe.

**Avant** : attends que le CEO te dise que la modification « hook de recopie » est fusionnée, puis dans GitHub Desktop fais « Fetch origin », puis « Pull origin ». Cette partie vérifie aussi ce hook.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| B1 | Ouvre le Terminal, tape `python3 --version` puis Entrée. | Une ligne `Python 3.` suivie de chiffres. Si une fenêtre propose d'installer les « outils de développement en ligne de commande », accepte (gratuit, quelques minutes), puis recommence. | [ ] | [ ] |
| B2 | Ouvre l'application Claude, onglet **Code**. Choisis le dossier du projet (celui de GitHub Desktop, en général `Documents/GitHub/jeu-gestion-foot`). Si on te demande de faire confiance au dossier, réponds oui. | Une nouvelle conversation de code, sur ce dossier. | [ ] | [ ] |
| B3 | Colle ce message et envoie-le : « Lance l'agent chef-operations avec exactement cette consigne : Test technique. Ne lis aucun fichier. Dis si tu as l'outil Agent. Si oui, lance le sous-agent ops-archiviste avec la consigne « Réponds seulement : OK, reçu. » et rapporte sa réponse mot pour mot. » | Au bout d'une ou deux minutes, une réponse qui contient **« OK, reçu »**. | [ ] | [ ] |
| B4 | Dans GitHub Desktop, regarde la liste des fichiers modifiés. | Un dossier `memoire/seances/` au nom du jour qui finit par `-a-classer`, avec `ops-archiviste.md` et `chef-operations.md`. Leur texte est la réponse des agents. | [ ] | [ ] |
| B5 | Dans GitHub Desktop, clic droit sur ces fichiers, « Discard changes » (annuler les modifications). | La liste des fichiers modifiés est vide. | [ ] | [ ] |

Si B3 répond « je n'ai pas l'outil Agent » : coche Non, recopie la réponse ici. C'est une information utile, pas un échec.

## Partie C : voir où partent tes tokens, 5 minutes

**Pourquoi** : tu as atteint ta limite une fois aujourd'hui. Ces chiffres disent quels agents et quels skills consomment le plus.

| Étape | Ce que tu fais | Tu dois voir | Oui | Non |
|---|---|---|---|---|
| C1 | Dans la conversation de code de la partie B (ou une nouvelle, sur le même dossier), tape `/usage` puis Entrée. | Des barres d'usage (5 heures, semaine) et une liste de skills et d'agents avec un pourcentage. | [ ] | [ ] |
| C2 | Si l'écran le propose, passe à la vue sur 7 jours (touche `w` dans le Terminal, ou le bouton Semaine dans l'application). | Les pourcentages changent. | [ ] | [ ] |
| C3 | Fais une capture d'écran (Cmd + Maj + 4) et envoie-la au CEO. | — | [ ] | [ ] |
| C4 (facultatif) | Si tu utilises Claude Code dans le Terminal : tape `/statusline affiche le pourcentage utilisé de ma limite de 5 heures et de ma limite de la semaine`. | Une ligne en bas du Terminal avec deux pourcentages. | [ ] | [ ] |

## Ce qui s'est passé autrement

Écris ici, avec tes mots, tout ce qui ne ressemble pas à la colonne « Tu dois voir ».

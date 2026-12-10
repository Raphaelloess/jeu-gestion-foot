---
name: profil-personnalite
description: Construit le profil de pensée d'une personnalité publique à partir de ce qu'elle a dit et écrit publiquement, avec les sources, pour pouvoir la faire siéger au conseil de personnalités. À utiliser quand l'utilisateur tape /profil-personnalite ou demande d'ajouter quelqu'un au conseil.
argument-hint: [le nom de la personnalité]
---

# Construire le profil d'une personnalité

Un profil résume **comment une personnalité publique pense son métier**, d'après ce qu'elle a dit et écrit publiquement. Il sert à la faire « siéger » au conseil de personnalités (skill `conseil-de-personnalites`). Les profils vont dans `personnalites/<nom>.md`.

Personnalité demandée : $ARGUMENTS

Les profils les plus utiles pour ce jeu : des créateurs de jeux de gestion ou de simulation, des entraîneurs et des analystes tactiques, des recruteurs et directeurs sportifs, des indépendants qui ont réussi à vendre un jeu de niche.

## La méthode

1. **Rassemble les sources publiques** auxquelles tu as accès : page d'encyclopédie, entretiens, conférences, livres, articles, podcasts, vidéos avec transcription. Note pour chacune le lien et la date. Dis clairement ce que tu n'as pas pu consulter.
2. **Lis vraiment.** Un extrait de moteur de recherche n'est pas une source.
3. **Dégage les convictions par sujet :** ce qu'elle pense de la conception d'un jeu, de la tactique, du recrutement, de la vente, selon son métier.
4. **Classe chaque conviction :**
   - **Conviction forte :** retrouvée dans au moins trois sources distinctes.
   - **Conviction probable :** deux sources.
   - **Isolée :** une seule. À manier avec prudence.
5. **Relève sa façon de raisonner :** par où elle attaque un problème, ce qu'elle refuse par principe, ses exemples favoris.
6. **Relève ce qu'elle n'a jamais abordé :** sur ces sujets, le conseil devra dire « elle ne s'est pas exprimée là-dessus ».

## Le format

```
# <Nom>

QUI : métier, et pourquoi son regard compte pour ce jeu
PROFIL ÉTABLI LE : date
SOURCES CONSULTÉES : liste, avec lien et date
SOURCES NON CONSULTÉES : ce qui existe et qu'on n'a pas pu lire

## Convictions fortes
Par sujet. Chacune avec ses sources.

## Convictions probables

## Isolées

## Sa façon de raisonner

## Ce qu'elle refuserait

## Ce sur quoi elle ne s'est pas exprimée
```

## Les règles

- **Uniquement le professionnel et le public.** Rien sur la vie privée, la santé, la famille, les opinions sans rapport avec le métier.
- **Chaque conviction a sa source.** Sans source : on ne l'écrit pas.
- **Reformule.** Pas de longues citations : une idée résumée, et le lien.
- **C'est une reconstitution, pas la personne.** Le profil le dit en tête, et ne lui prête aucun avis sur notre jeu : elle ne le connaît pas.
- **Usage interne seulement.** Un profil ne se publie pas, et son nom ne sert jamais à promouvoir le jeu. Aucun vrai nom n'entre dans le jeu lui-même.

---
name: registre-des-risques
description: Méthode de l'équipe Production pour tenir le registre de ce qui peut faire échouer le projet, avec un signal d'alerte et une parade pour chaque risque.
---

# Tenir le registre des risques

Le registre vit dans `production/registre-des-risques.md`. Un risque utile a un signal qu'on peut observer et une parade qu'on peut appliquer.

## La méthode

1. **Pars des trois pièges du doc :** le moteur de match sans fin, la tentation de la base réelle, le mode sans chiffres mal réglé.
2. **Ajoute ceux du mode de travail :** un seul porteur de projet, qui ne lit pas le code ; un budget mensuel fixe ; du code écrit par une IA et vérifié par des tests.
3. **Pour chaque risque,** écris la fiche ci-dessous.
4. **Relis le registre** après chaque jalon : un risque s'est-il réalisé, a-t-il disparu, un nouveau est-il apparu ?

## Le format

```
## <Risque>
CE QUI PEUT ARRIVER : ...
POURQUOI C'EST GRAVE : ...
SIGNAL D'ALERTE : ce qu'on observera avant
PARADE : ce qu'on fait pour l'éviter
SI ÇA ARRIVE : ce qu'on fait alors
ÉTAT : sous surveillance / signal apparu / réalisé / écarté
```

## Les règles

- « Ça prendra longtemps » n'est pas un risque ici.
- Pas de risque sans signal ni parade.
- Un risque qui met en cause une décision de Raphaël se porte au board, il ne se règle pas dans le registre.

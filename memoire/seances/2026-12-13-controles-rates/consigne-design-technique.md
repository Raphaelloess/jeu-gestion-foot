# Consigne du CEO à `design-technique` : tâche 2.2g, le contrôle raté devient un geste (2026-12-13)

Plan du comité validé par Raphaël (`memoire/decisions/2026-12-13-controles-sans-source.md`) : partir du geste réel ; ampleurs tirées de données ouvertes ; « sans source » sinon ; aucun test sur un total, seulement sur le **sens** des effets.

**Taux réels mesurés** (fin de `recherche/statistiques/04-passes-controles-choix.md`, Wyscout 2017/18, 1 826 matchs ; perte au premier contact après une passe arrivée à un partenaire) : toutes 0,5 à 1,2 % ; passe simple 0,3 à 0,8 % ; passe haute 2,1 à 4,4 % ; longue 1,8 à 3,3 % ; en profondeur 2,1 à 5,2 % ; centre 6 à 8,8 % ; < 10 m 0,4 à 1,3 % ; 40 m et plus 1,2 à 2,5 %. Pression et vitesse du ballon : non mesurées (aucune source ouverte). StatsBomb : interdit (usage commercial).

**Défaut constaté** (match 42 avant 2.2e) : environ 8 % de réceptions ratées ; 43 % de reprises ratées après une interception (malus `controle.perte_interception` 0,25) ; un raté pose le ballon à 2 m au hasard.

Ce que tu écris (spec `specs/moteur-de-match/01-etapes-1-2.md`, R59 et voisines, « tâche 2.2g » ; `jeu/donnees/reglages/agents.json`) :
1. **Le raté physique** : le ballon garde une part de sa vitesse, dans sa direction (plus ou moins déviée), au lieu d'être posé à 2 m au hasard. Valeurs : sourcées ou « sans source ».
2. **R59 cause par cause, 4 causes au plus**, chacune visible à l'écran (Game Director) : par exemple hauteur du ballon (sol, aérien), vitesse au contact, pression, reprise d'un ballon venu d'un adversaire. Pour chaque cause, l'ampleur vient des taux Wyscout quand ils existent (hauteur, longueur comme indicateur de vitesse) ; le reste est « sans source », **À VALIDER PAR RAPHAËL**. Le malus de 0,25 est remplacé par ce qui se passe vraiment (un ballon contré arrive imprévu : temps de préparation, à toi de le formuler).
3. Aligne la définition : chez nous, compte comme raté seulement une perte au premier contact du receveur visé (pas une passe coupée en route).
4. Tests de sens (plus rapide, plus haut, plus pressé : plus de ratés ; ballon raté qui garde sa direction), un banc d'essai « la même passe jouée 1 000 fois » que Raphaël pourra lancer, les empreintes qui changent. Aucun test sur un total.
Le CEO lance tes programmes Python. **Écris ton rapport final mot pour mot dans `memoire/seances/2026-12-13-controles-rates/design-technique.md`**, puis rends-le au CEO : 15 lignes au plus.

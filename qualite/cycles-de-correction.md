# Compteur des cycles de correction

Tenu par `qualite-simulation` (plan technique, tâche 1.6). Une section par étape du moteur, une ligne par cycle. Règle des trois cycles : à l'étape 1, seuls les tests de sens comptent ; les six tests chiffrés comptent à partir de l'étape 2 (décision de Raphaël du 2026-12-10).

## Étape 1

| Cycle | Date | Code | Lot | Verts sur le total | Rouges | Anomalies | Durée | Progrès | Lien |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 2026-12-11 | 0bcb3f2 (réglages `5ebf.a5cb.0e29`, seuils `91ed.f046.fe3b`) | `./simu lot --matchs 1000`, 13 scénarios, graines 1 à 1 000 | **14 sur 14** | aucun | 0, attendu 0 | 108 min 5 s, 4 cœurs | Premier cycle : 14 sur 14 d'emblée (13 sur 14 à 100 matchs, SOU-C5b rouge par égalités ; à 1 000, 10 paquets sur 10, écarts de 0,20 à 0,44 centre par match) | `qualite/lots/2026-12-11-cycle-1-etape-1-tableau.txt`, `…-paquets.csv` |

Lancé par le CEO (consigne du CTO, `memoire/seances/2026-12-11-etape-1-tache-1-5b/chef-cto.md`), sans rien modifier. Aucun développeur à lancer. Les six lignes chiffrées, hors compte, restent loin du football (1 112 passes, 55 % réussies, 138 tirs par match) : c'est l'objet de l'étape 2 (défense, duels).
Note : le fichier des seuils a reçu une mention « dépassé » (texte seulement, aucune valeur) pendant le lot ; l'empreinte des seuils lue au départ est celle ci-dessus.

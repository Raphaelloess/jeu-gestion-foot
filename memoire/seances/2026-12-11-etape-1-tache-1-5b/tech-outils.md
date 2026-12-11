# tech-outils : tâche 1.5b, mesures et lot à deux scénarios (2026-12-11)

FAIT : 20 grandeurs, 12 scénarios, lot à 13 scénarios, dix paquets, `paquets.csv`, étape qui compte, estimation de durée, aide dans le LISEZMOI. Pas fait : lot de 1 000.

TESTS : 848 sur 848 (821 d'avant + 27 nouveaux). Six assertions d'anciens tests changées (13 scénarios). Empreintes 42 : agents `bfca.f943.0f09`, factice `2bc9.97be.63b1` ; lot factice identique (`c67e.842e.f72c`, fichier non touché). Contrôle indépendant `specs/equilibrage/mesures_de_controle.py` : 31 mesures, aucun écart (graine 3, bloc-large). `wilson.py` reproduit les marges de seuils.md.

TABLEAU `./simu lot --matchs 100` : 13 verts sur 14, 1 rouge ; contrôle CORRECT, anomalies 0. Six lignes à fourchette ROUGE, hors compte (ETA1 1109.83, ETA2 54.85, ETA3 137.99, ETA4 12.433, FRA1 66.55, FRA2 1.59). 13 lignes de sens VERT (10 paquets sur 10). Rouge : SOU-C5b, centres, 8 paquets sur 10 (0.57 contre 0.99 par match : six à dix centres par paquet, égalités).

DURÉES (Linux, 4 cœurs) : 10 matchs, 1 min 20 ; 100 matchs, 8 min 43 (34 min de calcul) ; 1 000 non lancé (plus de 20 min) : environ 87 min. Mac : non mesuré ; 336 min de calcul réparties sur les cœurs (8 cœurs de même vitesse : environ 42 min). L'estimation affichée au départ est trop haute (21 min pour 8 min 43), refaite au premier dixième.

PROPOSITION (non appliquée) : constat à 100 (9 min) ; option `--seulement SOU-C5b` jouant deux scénarios à 1 000 (environ 11 min) ; à valider : paquets plus gros pour les événements rares.

HORS MODULE : `Match.Contrat/Moteur.cs` (EtapeDuMoteur), `Match.Agents/MoteurAgents.cs` (1 ligne), 12 fichiers `donnees/scenarios/`, `LISEZMOI.md`, 2 scripts `specs/equilibrage/`.

NON ESSAYÉ : lot de 1 000, Mac, seuils factice à dix colonnes (laissé à huit, lu tel quel), lot de 11 à 99 matchs, intervalle de Wilson dans le tableau.

#!/bin/sh
# Lot 42. Usage, depuis la racine du dépôt : sh specs/moteur-de-match/calculs/journaux_du_lot_42.sh "<nom>" "<lots en plus de la configuration d'ensemble, séparés par des virgules, ou rien>" <fichier de sortie, chemin RELATIF à la racine du dépôt>
# Joue les graines 1 à 4 (./simu match, un par un : jamais deux ./simu en parallèle à froid) de la configuration d'ensemble + les lots donnés, avec les notes du porteur, puis lance
# sur les journaux les programmes de mesure : mesure_des_journaux_lot_41.py (passes, tiers, issues), passes_dans_la_zone_lot_38.py, series_dans_la_zone_lot_38.py,
# matrice_des_passes_lot_41.py, appel_du_receveur_lot_42.py (durée de possession avant la passe, receveur offert), attaquants_au_centre_lot_42.py (attaquants dans la surface au centre).
# Les journaux sont écrits dans jeu/sorties/matchs/match-N.* (sorties refabricables, écrasées à chaque lancement).
NOM="$1"; PLUS="$2"; SORTIE="$3"
RACINE=$(pwd)
L=$(tr -d '\n' < qualite/balayage/2026-12-23/candidate-ensemble.txt)
if [ -n "$PLUS" ]; then L="$L,$PLUS"; fi
C="$RACINE/specs/moteur-de-match/calculs"
( cd jeu && for g in 1 2 3 4; do ./simu match --graine $g --lots "$L" --notes-du-porteur 2>&1 | grep -m1 "^Empreinte" | sed "s/^/graine $g : /"; done ) > "$SORTIE.empreintes"
cd jeu/sorties/matchs || exit 1
{
  echo "##### $NOM"
  cat "$RACINE/$SORTIE.empreintes"
  python3 -I "$C/mesure_des_journaux_lot_41.py" match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
  python3 -I "$C/passes_dans_la_zone_lot_38.py" moteur match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
  python3 -I "$C/series_dans_la_zone_lot_38.py" moteur match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
  python3 -I "$C/matrice_des_passes_lot_41.py" moteur match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
  python3 -I "$C/appel_du_receveur_lot_42.py" match-1.decisions.jsonl match-2.decisions.jsonl match-3.decisions.jsonl match-4.decisions.jsonl
  python3 -I "$C/attaquants_au_centre_lot_42.py" match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
  python3 -I "$C/duree_des_prises_moteur_lot_41.py" match-1.journal.jsonl match-2.journal.jsonl match-3.journal.jsonl match-4.journal.jsonl
} > "$RACINE/$SORTIE"
rm -f "$RACINE/$SORTIE.empreintes"

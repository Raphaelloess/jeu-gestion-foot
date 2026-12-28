#!/bin/sh
# Lot 46. Usage, depuis la racine du dépôt :
#   sh specs/moteur-de-match/calculs/journaux_du_lot_46.sh <nom> "<lots en plus de la configuration d'ensemble, séparés par des virgules, ou rien>" <graine> [<graine> ...]
# Joue les graines données (./simu match, toutes en même temps : jamais deux ./simu en parallèle à FROID, donc lancer d'abord un ./simu match --graine 42 pour que le programme
# soit prêt) de la configuration d'ensemble (qualite/balayage/2026-12-23/candidate-ensemble.txt) + les lots donnés, puis copie les journaux dans /tmp/lot46-journaux/<nom>/
# (jeu/sorties/matchs/match-N.* est écrasé à chaque lancement) et y écrit « empreintes.txt » (une ligne par graine).
NOM="$1"; PLUS="$2"; shift; shift
RACINE=$(pwd)
L=$(tr -d '\n' < "$RACINE/qualite/balayage/2026-12-23/candidate-ensemble.txt")
if [ -n "$PLUS" ]; then L="$L,$PLUS"; fi
SORTIE="/tmp/lot46-journaux/$NOM"
mkdir -p "$SORTIE"
cd "$RACINE/jeu" || exit 1
for g in "$@"; do
  ( ./simu match --graine "$g" --lots "$L" 2>&1 | grep -m1 "^Empreinte" | sed "s/^/graine $g : /" >> "$SORTIE/empreintes.txt" ) &
done
wait
for g in "$@"; do cp "sorties/matchs/match-$g.journal.jsonl" "$SORTIE/"; done

"""Recopie mot pour mot le rapport d'un agent dans memoire/seances/.

Lancé tout seul par Claude Code (hooks déclarés dans .claude/settings.json), jamais à la main :
- quand un agent rend son rapport par l'outil SubagentHandback (événement PostToolUse) ;
- quand un agent s'arrête sans être passé par cet outil (événement SubagentStop).

Où il écrit : memoire/seances/<séance en cours>/<agent>.md, une section datée par intervention.
La séance en cours est le nom de dossier écrit sur la première ligne de memoire/seances/EN-COURS
(par exemple « 2026-12-11-etape-1-tache-1-3 »). Une deuxième ligne facultative (par exemple « Tour 2 »)
sert de titre à la section. Sans ce fichier : memoire/seances/AAAA-MM-JJ-a-classer/.

Seuls les agents du studio (une fiche dans .claude/agents/) sont recopiés.
Le script ne bloque jamais Claude : en cas de problème, il se tait et sort sans erreur.
"""
import datetime
import json
import os
import sys
import tempfile

RACINE = os.environ.get("CLAUDE_PROJECT_DIR") or os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MARQUES = os.path.join(tempfile.gettempdir(), "recopie-agents")


def seance_en_cours(maintenant):
    """Rend (dossier de la séance, titre de section ou chaîne vide)."""
    seances = os.path.join(RACINE, "memoire", "seances")
    try:
        with open(os.path.join(seances, "EN-COURS"), encoding="utf-8") as f:
            lignes = [l.strip() for l in f.read().splitlines()]
    except OSError:
        lignes = []
    nom = lignes[0] if lignes else ""
    titre = lignes[1] if len(lignes) > 1 else ""
    if not nom or "/" in nom or "\\" in nom or nom.startswith("."):
        nom = maintenant.strftime("%Y-%m-%d") + "-a-classer"
    return os.path.join(seances, nom), titre


def recopier(agent, texte, origine):
    maintenant = datetime.datetime.now()
    dossier, titre = seance_en_cours(maintenant)
    os.makedirs(dossier, exist_ok=True)
    chemin = os.path.join(dossier, agent + ".md")
    neuf = not os.path.exists(chemin)
    with open(chemin, "a", encoding="utf-8") as f:
        if neuf:
            f.write(f"# {agent}\n\nCe fichier ne contient que ce que cet agent a dit, mot pour mot. "
                    "Il est rempli automatiquement à chaque rapport.\n")
        titre = titre or "Intervention"
        f.write(f"\n## {titre} ({maintenant:%Y-%m-%d à %H:%M}, {origine})\n\n{texte.strip()}\n")


def main():
    donnees = json.load(sys.stdin)
    agent = donnees.get("agent_type") or ""
    ident = donnees.get("agent_id") or ""
    if not agent or not os.path.isfile(os.path.join(RACINE, ".claude", "agents", agent + ".md")):
        return
    evenement = donnees.get("hook_event_name")
    marque = os.path.join(MARQUES, ident) if ident else None
    if evenement == "PostToolUse" and donnees.get("tool_name") == "SubagentHandback":
        texte = (donnees.get("tool_input") or {}).get("message") or ""
        if texte.strip():
            recopier(agent, texte, "rapport")
            if marque:
                os.makedirs(MARQUES, exist_ok=True)
                open(marque, "w").close()
    elif evenement == "SubagentStop":
        if marque and os.path.exists(marque):
            os.remove(marque)  # rapport déjà recopié par SubagentHandback
            return
        texte = donnees.get("last_assistant_message") or ""
        if texte.strip():
            recopier(agent, texte, "dernier message")


if __name__ == "__main__":
    try:
        main()
    except Exception:
        pass
    sys.exit(0)

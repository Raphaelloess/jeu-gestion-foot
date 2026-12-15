#!/usr/bin/env python3
"""Tableau de bord du studio : un petit serveur local qui lit le dépôt (le second cerveau).

Lancement : ./tableau   (depuis la racine du dépôt). Rien à installer : python3 suffit.
Le serveur n'écoute que sur ton ordinateur (127.0.0.1). Aucune donnée ne sort, sauf quand
tu parles au chef de cabinet : la page lance alors `claude -p` sur ton Mac (ton forfait).
"""
import argparse, base64, datetime as dt, json, os, re, shutil, subprocess, sys, threading, time, uuid
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, "..", ".."))
DONNEES = os.path.join(RACINE, ".tableau")
CLAUDE = os.environ.get("TABLEAU_CLAUDE", "claude")
LOCK = threading.Lock()
JOBS = {}
REGLAGES = {"ecriture": False, "plafond": 5.0}

# --- équipes et bâtiments (indices de la page : 0 Stade ... 9 Zone supporters) ---
EQUIPES = [("Technique", 8), ("Qualité", 4), ("Conception", 6), ("Recherche football", 2), ("Business", 5),
           ("Marketing", 5), ("Art et audio", 7), ("Joueurs", 9), ("Production", 3), ("Opérations", 3)]
CHEFS = {"chef-cto": 8, "chef-bon-sens": 4, "chef-game-director": 6, "chef-recherche": 2, "chef-moneymaker": 5,
         "chef-cmo": 5, "chef-direction-artistique": 7, "chef-supporter": 9, "chef-production": 3, "chef-operations": 3}
PREFIXES = [("tech-moteur", 0), ("tech-affichage", 0), ("tech-", 8), ("qualite-testeur", 1), ("qualite-", 4),
            ("design-", 6), ("recherche-", 2), ("business-", 5), ("finance-", 5), ("marketing-", 5), ("art-", 7),
            ("joueur-", 9), ("prod-", 3), ("ops-", 3)]


def batiment(agent):
    if agent in CHEFS:
        return CHEFS[agent]
    for p, b in PREFIXES:
        if agent.startswith(p):
            return b
    return 3


def lire(chemin, defaut=""):
    try:
        with open(os.path.join(RACINE, chemin), encoding="utf-8") as f:
            return f.read()
    except OSError:
        return defaut


def sections(texte, niveau="##"):
    """Découpe un fichier markdown en {titre: corps} pour les titres du niveau donné."""
    res, titre, corps = {}, None, []
    for l in texte.splitlines():
        if l.startswith(niveau + " "):
            if titre is not None:
                res[titre] = "\n".join(corps)
            titre, corps = l[len(niveau) + 1:].strip(), []
        elif titre is not None:
            corps.append(l)
    if titre is not None:
        res[titre] = "\n".join(corps)
    return res


def nettoyer(s):
    return re.sub(r"[*`]", "", s).strip()


def cellules(l):
    return [c.strip() for c in l.strip().strip("|").split("|")]


# --- lecture du dépôt ---
def etapes():
    res = []
    for titre, corps in sections(lire("memoire/suivi-des-etapes.md")).items():
        m = re.match(r"(\d+)\.\s*(.*)", titre)
        if not m:
            continue
        taches = []
        for l in corps.splitlines():
            if l.startswith("| **"):
                c = cellules(l)
                etat = next((e for e in ("✅", "🔄", "⏳") if len(c) > 2 and e in c[2]), None)
                if etat:
                    taches.append({"nom": nettoyer(c[0]), "quoi": nettoyer(c[1]) if len(c) > 1 else "", "etat": etat})
        n = len(taches)
        pts = sum(1 if t["etat"] == "✅" else 0.5 if t["etat"] == "🔄" else 0 for t in taches)
        nom = re.sub(r"[✅🔄⏳].*$", "", m.group(2)).strip()
        if not n and int(m.group(1)) > 2:
            continue
        res.append({"n": int(m.group(1)), "titre": nom, "taches": taches, "total": n,
                    "faites": sum(t["etat"] == "✅" for t in taches),
                    "pct": round(100 * pts / n) if n else 0,
                    "termine": "✅" in titre and "🔄" not in titre})
    return res


def jalons():
    """Les étapes pas encore détaillées en tâches : moteur 3 à 7 (section 4), puis tout le reste du jeu (section 5)."""
    res = []
    for titre, corps in sections(lire("memoire/suivi-des-etapes.md")).items():
        m = re.match(r"(\d+)\.\s*(.*)", titre)
        if not m or int(m.group(1)) not in (4, 5):
            continue
        groupe = "Le moteur de match : étapes 3 à 7" if int(m.group(1)) == 4 else "Après le verdict : le reste du jeu"
        for l in corps.splitlines():
            if not l.startswith("|") or re.match(r"\|\s*[-:]+", l):
                continue
            c = cellules(l)
            if len(c) < 3:
                continue
            etat = next((e for e in ("✅", "🔄", "⏳") if e in c[-1]), None)
            if etat:
                nom = ("Étape " + c[0]) if re.fullmatch(r"\d+", c[0]) else c[0]
                res.append({"groupe": groupe, "nom": nom, "quoi": nettoyer(c[1]), "etat": etat})
    return res


def jeu_complet(et, jal):
    """Avancement du jeu entier : chaque étape ou jalon pèse pareil ; une étape non détaillée compte 0 tant qu'elle n'est pas commencée."""
    pcts = [e["pct"] for e in et if e["n"] <= 2] + [100 if j["etat"] == "✅" else 50 if j["etat"] == "🔄" else 0 for j in jal]
    return {"pct": round(sum(pcts) / len(pcts)) if pcts else 0, "elements": len(pcts),
            "faits": sum(1 for p in pcts if p >= 100)}


def date_nom(nom):
    m = re.match(r"(\d{4}-\d{2}-\d{2})", nom)
    return m.group(1) if m else ""


def fiches():
    """Une fiche est validée si elle a un titre « Résultat », si toutes ses lignes sont cochées ou si
    elle est citée dans memoire/questions-tranchees.md. Les anciennes fiches ont été validées par
    d'autres voies : on ne retient comme « à valider » que celles qui datent au plus tôt du jour de
    la dernière fiche validée (voir LISEZMOI)."""
    dossier = os.path.join(RACINE, "qualite", "fiches-de-test")
    res = []
    for nom in sorted(os.listdir(dossier)) if os.path.isdir(dossier) else []:
        if not nom.endswith(".md") or nom.startswith("_") or nom.lower().startswith("readme"):
            continue
        t = lire("qualite/fiches-de-test/" + nom)
        lignes = [l for l in t.splitlines() if re.search(r"\|\s*\[[ x]\]\s*\|\s*\[[ x]\]\s*\|\s*$", l)]
        cochees = [l for l in lignes if re.search(r"\[x\]", l, re.I)]
        resultat = bool(re.search(r"^## Résultat", t, re.M))
        valide = resultat or (bool(lignes) and len(cochees) == len(lignes))
        titre = (t.splitlines() or ["# " + nom])[0].lstrip("# ").strip()
        res.append({"nom": nom, "titre": titre, "date": date_nom(nom), "lignes": len(lignes),
                    "cochees": len(cochees), "valide": valide})
    tranchees = lire("memoire/questions-tranchees.md")
    for f in res:
        if f["nom"] in tranchees or f["nom"][:-3] in tranchees:
            f["valide"] = True
    pivot = max([f["date"] for f in res if f["valide"] and f["date"]] or [""])
    for f in res:
        f["attente"] = (not f["valide"]) and f["lignes"] > 0 and f["date"] >= pivot
    return res


def questions():
    s = sections(lire("memoire/questions-ouvertes.md")).get("À décider", "")
    res = []
    for l in s.splitlines():
        if l.startswith("|") and not re.match(r"\|\s*[-:]+", l) and not l.startswith("| Question |"):
            c = cellules(l)
            res.append({"q": nettoyer(c[0]), "date": c[1] if len(c) > 1 else "", "comment": nettoyer(c[2]) if len(c) > 2 else ""})
    return res


def priorites():
    s = sections(lire("memoire/priorites.md"))
    maintenant = next((v for k, v in s.items() if k.startswith("Maintenant")), "")
    attente = next((v for k, v in s.items() if k.startswith("En attente")), "")
    lignes = lambda x, n: [nettoyer(l)[:300] for l in x.splitlines() if l.strip() and not l.startswith("#")][:n]
    return {"maintenant": lignes(maintenant, 5), "attente": lignes(attente, 5)}


def journal():
    d = os.path.join(RACINE, "memoire", "journal")
    fs = sorted(f for f in os.listdir(d) if f.endswith(".md")) if os.path.isdir(d) else []
    if not fs:
        return {"date": "", "lignes": []}
    t = lire("memoire/journal/" + fs[-1])
    return {"date": fs[-1][:-3], "lignes": [nettoyer(l)[:240] for l in t.splitlines() if l.strip()][1:10]}


def indicateurs():
    d = os.path.join(RACINE, "qualite", "lots")
    fs = sorted(f for f in os.listdir(d) if f.endswith("-tableau.txt")) if os.path.isdir(d) else []
    if not fs:
        return None
    def lire_tableau(f):
        v = r = hc = 0
        mesures = {}
        for l in lire("qualite/lots/" + f).splitlines():
            m = re.match(r"(\S+)\s{2,}(\S+)\s{2,}(.+?)\s{2,}(.+?)\s{2,}(VERT|ROUGE)(.*)", l)
            if not m:
                continue
            if "hors compte" in m.group(6):
                hc += 1
            elif m.group(5) == "VERT":
                v += 1
            else:
                r += 1
            mesures[m.group(2)] = m.group(3)
        return {"verts": v, "rouges": r, "hors_compte": hc, "mesures": mesures, "fichier": f}
    cur = lire_tableau(fs[-1])
    prec = lire_tableau(fs[-2]) if len(fs) > 1 else None
    cur["tendance"] = None if not prec else (cur["verts"] > prec["verts"]) - (cur["verts"] < prec["verts"])
    return cur


def jours_depuis(d):
    try:
        return (dt.date.today() - dt.date.fromisoformat(d)).days
    except ValueError:
        return 0


_cache = {}
def en_cache(cle, dur, f):
    t = time.time()
    if cle in _cache and t - _cache[cle][0] < dur:
        return _cache[cle][1]
    v = f()
    _cache[cle] = (t, v)
    return v


def lancer(cmd, tmax=8):
    try:
        return subprocess.run(cmd, cwd=RACINE, capture_output=True, text=True, timeout=tmax).stdout
    except (OSError, subprocess.SubprocessError):
        return ""


def prs():
    if not shutil.which("gh"):
        return None
    def f():
        url = lancer(["git", "remote", "get-url", "origin"]).strip()
        m = re.search(r"github\.com[:/]([^/]+/[^/.]+)", url)
        if not m:
            return None
        try:
            d = json.loads(lancer(["gh", "api", f"repos/{m.group(1)}/pulls?state=open&per_page=10"]) or "[]")
        except ValueError:
            return None
        return [{"n": p["number"], "titre": p["title"], "url": p["html_url"], "brouillon": p.get("draft", False)} for p in d]
    return en_cache("prs", 60, f)


def activite():
    """Équipes qui travaillent : fichiers de séance modifiés depuis moins de 20 minutes + missions lancées d'ici."""
    live, maintenant = {}, time.time()
    d = os.path.join(RACINE, "memoire", "seances")
    if os.path.isdir(d):
        for sd in sorted(os.listdir(d))[-6:]:
            p = os.path.join(d, sd)
            if os.path.isdir(p):
                for f in os.listdir(p):
                    if f.endswith(".md") and maintenant - os.path.getmtime(os.path.join(p, f)) < 1200:
                        ag = f[:-3]
                        live.setdefault(batiment(ag), []).append({"agent": ag, "quoi": "séance « %s »" % sd})
    with LOCK:
        for j in JOBS.values():
            if j["etat"] == "en cours" and j.get("batiment") is not None:
                live.setdefault(j["batiment"], []).append({"agent": "", "quoi": j["titre"]})
    return live


def derniers():
    """Dernier rapport de séance par bâtiment (date du commit), pour prouver ce que chaque équipe a fait."""
    def f():
        out = lancer(["git", "log", "--since=5.days", "--name-only", "--pretty=format:@%cI", "--", "memoire/seances"], 15)
        best, date = {}, None
        for l in out.splitlines():
            if l.startswith("@"):
                date = l[1:]
                continue
            m = re.match(r"memoire/seances/([\w.\-]+)/([\w.\-]+)\.md$", l.strip())
            if m and date and not m.group(2).startswith("consigne"):
                b = batiment(m.group(2))
                if b not in best:
                    best[b] = {"agent": m.group(2), "seance": m.group(1), "quand": date, "chemin": l.strip()}
        return best
    return en_cache("derniers", 60, f)


def commits():
    out = en_cache("git", 30, lambda: lancer(["git", "log", "-8", "--pretty=%cs|%s"]))
    return [l.split("|", 1) for l in out.splitlines() if "|" in l]


def agents():
    d = os.path.join(RACINE, ".claude", "agents")
    res = []
    for f in sorted(os.listdir(d)) if os.path.isdir(d) else []:
        if f.endswith(".md"):
            n = f[:-3]
            res.append({"id": n, "b": batiment(n), "chef": n.startswith("chef-")})
    return res


# --- coûts, historique ---
def journal_couts():
    res = []
    try:
        with open(os.path.join(DONNEES, "couts.jsonl"), encoding="utf-8") as f:
            for l in f:
                try:
                    res.append(json.loads(l))
                except ValueError:
                    pass
    except OSError:
        pass
    return res


def couts(session):
    L = journal_couts()
    now = time.time()
    s = lambda xs: {"usd": round(sum(x.get("usd", 0) for x in xs), 4), "tokens": sum(x.get("tokens", 0) for x in xs), "n": len(xs)}
    return {"session": s([x for x in L if x.get("session") == session]), "jour": s([x for x in L if now - x["t"] < 86400]),
            "semaine": s([x for x in L if now - x["t"] < 7 * 86400]),
            "missions": s([x for x in L if x.get("kind") in ("mission", "board")])}


def etat_chat():
    try:
        with open(os.path.join(DONNEES, "chat.json"), encoding="utf-8") as f:
            return json.load(f)
    except (OSError, ValueError):
        return {"session": None, "messages": []}


def sauver_chat(c):
    os.makedirs(DONNEES, exist_ok=True)
    c["messages"] = c["messages"][-60:]
    with open(os.path.join(DONNEES, "chat.json"), "w", encoding="utf-8") as f:
        json.dump(c, f, ensure_ascii=False)


def etat():
    et, fi = etapes(), fiches()
    attente = [f for f in fi if f["attente"]]
    ind = indicateurs()
    chat = etat_chat()
    alertes = []
    if ind and ind["rouges"]:
        alertes.append({"niveau": "rouge", "texte": "%d test(s) rouge(s) au dernier lot (hors compte exclus)" % ind["rouges"]})
    for f in attente:
        if jours_depuis(f["date"]) > 2:
            alertes.append({"niveau": "orange", "texte": "Fiche en attente depuis %d jours : %s" % (jours_depuis(f["date"]), f["titre"][:60])})
    m = re.search(r"lot de 100 matchs en (\d+) min", lire("memoire/suivi-des-etapes.md") + lire("memoire/priorites.md"))
    if m and int(m.group(1)) >= 10:
        alertes.append({"niveau": "orange", "texte": "Lot de 100 matchs lent : %s min sur ton Mac" % m.group(1)})
    cour = next((e for e in et if not e["termine"]), et[-1] if et else None)
    qs = questions()
    pr = priorites()
    aujourdhui = [("Valider la fiche : " + f["titre"][:70]) for f in attente[:2]]
    if qs:
        aujourdhui.append("Trancher : " + qs[0]["q"][:90])
    if cour:
        proch = next((t for t in cour["taches"] if t["etat"] in ("🔄", "⏳")), None)
        if proch:
            aujourdhui.append("Suivre la tâche %s" % proch["nom"][:70])
    jobs = []
    with LOCK:
        jobs = [{k: v for k, v in j.items() if k != "proc"} for j in JOBS.values()]
    jal = jalons()
    return {"maintenant": dt.datetime.now().isoformat(timespec="seconds"), "etapes": et, "jalons": jal, "jeu": jeu_complet(et, jal), "courante": cour["n"] if cour else None,
            "fiches": fi, "attente": [f["nom"] for f in attente], "questions": qs, "priorites": pr, "journal": journal(),
            "prs": prs(), "indicateurs": ind, "couts": couts(chat.get("session")), "alertes": alertes[:6],
            "aujourdhui": aujourdhui[:3], "live": {str(k): v for k, v in activite().items()}, "agents": agents(),
            "commits": commits(), "derniers": {str(k): v for k, v in derniers().items()}, "equipes": [{"nom": n, "b": b} for n, b in EQUIPES], "chat": chat, "jobs": jobs,
            "config": {"ecriture": REGLAGES["ecriture"], "plafond": REGLAGES["plafond"], "claude": bool(shutil.which(CLAUDE)),
                       "gh": bool(shutil.which("gh"))}}


# --- actions ---
def nom_sur(nom):
    if not re.fullmatch(r"[\w.\-]+\.md", nom or ""):
        raise ValueError("nom de fiche invalide")
    return "qualite/fiches-de-test/" + nom


def texte_a_coller(lignes, pat, commentaire):
    """Le tableau de la fiche rempli, à coller dans la discussion avec le coordinateur."""
    out = ["Étape\tCe que tu fais\tTu dois voir\tOui\tNon"]
    for l in lignes:
        if pat.search(l):
            c = [x.strip() for x in l.strip().strip("|").split("|")]
            out.append("\t".join(c[:5]))
    if commentaire.strip():
        out += ["", commentaire.strip()]
    return "\n".join(out)


def valider(nom, reponses, commentaire):
    chemin = os.path.join(RACINE, nom_sur(nom))
    lignes = open(chemin, encoding="utf-8").read().split("\n")
    pat = re.compile(r"\|\s*\[[ x]\]\s*\|\s*\[[ x]\]\s*\|\s*$")
    idx = [i for i, l in enumerate(lignes) if pat.search(l)]
    oui = non = 0
    for r in reponses:
        i = idx[int(r["n"])]
        v = r["v"]
        lignes[i] = pat.sub("| [x] | [ ] |" if v == "oui" else "| [ ] | [x] |", lignes[i])
        oui += v == "oui"
        non += v == "non"
    now = dt.datetime.now().strftime("%Y-%m-%d, %H h %M")
    bloc = ["", "## Résultat (Raphaël, %s, depuis le tableau de bord)" % now, "",
            "%d ligne(s) sur %d cochée(s) Oui, %d Non." % (oui, len(idx), non)]
    if commentaire.strip():
        bloc += ["", "Remarque : « %s »" % commentaire.strip().replace("\n", " ")]
    with open(chemin, "w", encoding="utf-8") as f:
        f.write("\n".join(lignes).rstrip("\n") + "\n" + "\n".join(bloc) + "\n")
    _cache.clear()
    return {"oui": oui, "non": non, "texte": texte_a_coller(lignes, pat, commentaire)}


def inserer_ligne(chemin, section, ligne):
    t = lire(chemin).split("\n")
    debut = next((i for i, l in enumerate(t) if l.startswith("## " + section)), None)
    if debut is None:
        t += ["", "## " + section, "", ligne]
    else:
        fin = next((i for i in range(debut + 1, len(t)) if t[i].startswith("## ")), len(t))
        dernier = max([i for i in range(debut, fin) if t[i].startswith("|")] or [debut])
        t.insert(dernier + 1, ligne)
    with open(os.path.join(RACINE, chemin), "w", encoding="utf-8") as f:
        f.write("\n".join(t))


def noter(genre, texte):
    texte = " ".join(texte.split()).replace("|", "/")
    if not texte:
        raise ValueError("texte vide")
    jour = dt.date.today().isoformat()
    if genre == "decision":
        t = lire("memoire/questions-tranchees.md").rstrip("\n")
        with open(os.path.join(RACINE, "memoire/questions-tranchees.md"), "w", encoding="utf-8") as f:
            f.write(t + "\n| %s | %s | Raphaël | noté depuis le tableau de bord |\n" % (jour, texte))
    else:
        inserer_ligne("memoire/questions-ouvertes.md", "À décider", "| %s | %s | À trancher (noté depuis le tableau de bord) |" % (texte, jour))
    _cache.clear()


# --- discussion avec Claude Code ---
OUTILS_LECTURE = "Read,Grep,Glob"
OUTILS_ECRITURE = OUTILS_LECTURE + ",Edit,Write,Agent,Bash(git:*),Bash(python3:*),Bash(./simu:*),Bash(gh:*),Bash(ls:*)"


def traduire(msg):
    """Les commandes / ne marchent pas en mode `claude -p` : on les transforme en phrases."""
    m = re.match(r"/(mission|board|suivi)\b\s*(.*)", msg.strip(), re.S)
    if not m:
        return msg, "chat", None
    cmd, reste = m.groups()
    if cmd == "mission":
        return "Utilise le skill mission pour : " + (reste or "la prochaine tâche de memoire/priorites.md"), "mission", None
    if cmd == "board":
        return "Utilise le skill board (comité restreint sauf si je demande le board complet) pour : " + (reste or "la question la plus urgente de memoire/questions-ouvertes.md"), "board", None
    return ("Mets à jour le suivi des étapes (memoire/suivi-des-etapes.md) selon memoire/protocole-mise-a-jour.md, "
            "puis lance python3 outils/suivi-en-page.py."), "suivi", None


def tache(job_id, prompt, genre, session, titre, pieces, bat):
    cmd = [CLAUDE, "-p", prompt, "--output-format", "json"]
    ecr = REGLAGES["ecriture"] or genre != "chat"
    cmd += ["--allowedTools", OUTILS_ECRITURE if ecr else OUTILS_LECTURE]
    if genre == "chat":
        # Simple conversation en lecture seule : modèle léger, pas de liste de skills (≈ 55 skills relus à chaque
        # message), partie dynamique du prompt exclue pour que le cache serve d'un message à l'autre.
        # Mesuré avant : 0,87 $ et 220 k tokens pour une question simple.
        cmd += ["--model", os.environ.get("TABLEAU_MODELE", "sonnet"), "--disable-slash-commands",
                "--exclude-dynamic-system-prompt-sections"]
    if ecr:
        cmd += ["--permission-mode", "acceptEdits"]
    if session:
        cmd += ["--resume", session]
    j = JOBS[job_id]
    try:
        p = subprocess.run(cmd, cwd=RACINE, capture_output=True, text=True, timeout=3600)
        try:
            d = json.loads(p.stdout)
        except ValueError:
            d = {"result": (p.stdout or p.stderr or "Pas de réponse.").strip(), "is_error": True}
        u = d.get("usage") or {}
        tok = sum(int(u.get(k, 0) or 0) for k in ("input_tokens", "output_tokens", "cache_creation_input_tokens", "cache_read_input_tokens"))
        usd = float(d.get("total_cost_usd") or 0)
        sid = d.get("session_id") or session
        os.makedirs(DONNEES, exist_ok=True)
        with open(os.path.join(DONNEES, "couts.jsonl"), "a", encoding="utf-8") as f:
            f.write(json.dumps({"t": time.time(), "kind": genre, "usd": usd, "tokens": tok, "session": sid, "label": titre[:80]}, ensure_ascii=False) + "\n")
        rep = str(d.get("result") or "").strip() or "(réponse vide)"
        with LOCK:
            c = etat_chat()
            c["session"] = sid
            c["messages"].append({"r": "claude", "t": rep, "usd": usd, "tokens": tok})
            sauver_chat(c)
            j.update(etat="erreur" if d.get("is_error") else "fini", reponse=rep, usd=usd, tokens=tok)
    except Exception as e:  # noqa
        with LOCK:
            j.update(etat="erreur", reponse="Impossible de lancer Claude Code : %s" % e)
    j["fin"] = time.time()
    _cache.clear()


def repondre_local(msg):
    """Questions simples : réponse tirée des fichiers déjà lus par le tableau, sans lancer Claude (0 token).
    Un message qui commence par « ! » est toujours envoyé à Claude."""
    m = msg.lower()
    e = etat()
    c = next((x for x in e["etapes"] if x["n"] == e["courante"]), None)
    if re.search(r"o[uù] en (est|sommes|en est)|avancement|[ée]tat d'avancement|o[uù] on en est", m) and c:
        faites = [t for t in c["taches"] if t["etat"] == "✅"]
        en_cours = [t["nom"] for t in c["taches"] if t["etat"] == "🔄"]
        suite = [t["nom"] for t in c["taches"] if t["etat"] == "⏳"][:3]
        t = "Étape %d (%s) : %d %% , %d tâche(s) sur %d faites." % (c["n"], c["titre"], c["pct"], len(faites), c["total"])
        if en_cours:
            t += "\nEn cours : " + " ; ".join(en_cours[:4])
        if suite:
            t += "\nEnsuite : " + " ; ".join(suite)
        t += "\nLe jeu complet : %d %% (%d éléments, voir « Étapes »)." % (e["jeu"]["pct"], e["jeu"]["elements"])
        if e["attente"]:
            t += "\nÀ valider : %d fiche(s)." % len(e["attente"])
        return t
    if re.search(r"valider", m):
        f = [x["titre"] for x in e["fiches"] if x["attente"]]
        return ("À valider : " + " ; ".join(f)) if f else "Rien à valider pour le moment."
    if re.search(r"priorit", m):
        return "Maintenant : " + "\n".join(e["priorites"]["maintenant"][:4])
    if re.search(r"d[ée]cider|question|attend", m):
        q = e["questions"]
        return "\n".join("- " + x["q"] for x in q) if q else "Aucune question ouverte."
    return None


def discuter(msg, pieces):
    chat = etat_chat()
    if msg.startswith("!"):
        msg = msg[1:].lstrip()
    elif not pieces and not msg.startswith("/"):
        rep = repondre_local(msg)
        if rep:
            with LOCK:
                chat["messages"].append({"r": "moi", "t": msg})
                chat["messages"].append({"r": "claude", "t": rep, "usd": 0, "tokens": 0, "local": True})
                sauver_chat(chat)
            return None
    prompt, genre, _ = traduire(msg)
    cs = couts(chat.get("session"))["session"]
    if cs["usd"] >= REGLAGES["plafond"]:
        raise PermissionError("Plafond de la conversation atteint (%.2f $ sur %.2f $). Relève-le ou ouvre une nouvelle conversation." % (cs["usd"], REGLAGES["plafond"]))
    if genre != "chat" and not REGLAGES["ecriture"]:
        raise PermissionError("Active d'abord l'écriture (interrupteur « Écriture » en haut de la discussion) : une mission ou un board modifie le dépôt.")
    if not shutil.which(CLAUDE):
        raise FileNotFoundError("La commande `claude` est introuvable sur cet ordinateur. Utilise « Ouvrir le projet ».")
    if any(j["etat"] == "en cours" for j in JOBS.values()):
        raise PermissionError("Une réponse est déjà en cours : attends qu'elle finisse.")
    noms = []
    for p in pieces[:5]:
        nom = re.sub(r"[^\w.\-]", "_", p.get("nom", "piece"))[:60]
        os.makedirs(os.path.join(DONNEES, "pj"), exist_ok=True)
        chemin = os.path.join(DONNEES, "pj", "%d-%s" % (time.time(), nom))
        with open(chemin, "wb") as f:
            f.write(base64.b64decode(p["data"]))
        noms.append(os.path.relpath(chemin, RACINE))
    if noms:
        prompt += "\n\nPièces jointes à lire : " + ", ".join(noms)
    bat = None
    low = msg.lower()
    for nom, b in EQUIPES:
        if genre in ("mission", "board") and nom.lower().split()[0] in low:
            bat = b
    if genre in ("mission", "board") and bat is None:
        bat = 3
    jid = uuid.uuid4().hex[:8]
    titre = msg.strip()[:90]
    with LOCK:
        JOBS[jid] = {"id": jid, "etat": "en cours", "titre": titre, "genre": genre, "debut": time.time(), "batiment": bat}
        chat["messages"].append({"r": "moi", "t": msg, "pj": noms})
        sauver_chat(chat)
    threading.Thread(target=tache, args=(jid, prompt, genre, chat.get("session"), titre, noms, bat), daemon=True).start()
    return jid


# --- serveur web ---
class H(BaseHTTPRequestHandler):
    port = 8765

    def log_message(self, *a):
        pass

    def verifier_hote(self):
        h = (self.headers.get("Host") or "").lower()
        return h in ("127.0.0.1:%d" % self.port, "localhost:%d" % self.port)

    def rep(self, code, corps, type_="application/json; charset=utf-8"):
        b = corps if isinstance(corps, bytes) else json.dumps(corps, ensure_ascii=False).encode()
        self.send_response(code)
        self.send_header("Content-Type", type_)
        self.send_header("Content-Length", str(len(b)))
        self.send_header("Cache-Control", "no-store")
        self.end_headers()
        self.wfile.write(b)

    def do_GET(self):
        if not self.verifier_hote():
            return self.rep(403, {"erreur": "hôte refusé"})
        u = urlparse(self.path)
        q = parse_qs(u.query)
        try:
            if u.path == "/":
                return self.rep(200, open(os.path.join(ICI, "page.html"), "rb").read(), "text/html; charset=utf-8")
            if u.path == "/vestiaire.jpg":
                return self.rep(200, open(os.path.join(ICI, "vestiaire.jpg"), "rb").read(), "image/jpeg")
            if u.path == "/api/etat":
                return self.rep(200, etat())
            if u.path == "/api/fiche":
                t = lire(nom_sur(q.get("nom", [""])[0]))
                rows = [i for i, l in enumerate(t.split("\n")) if re.search(r"\|\s*\[[ x]\]\s*\|\s*\[[ x]\]\s*\|\s*$", l)]
                return self.rep(200, {"texte": t, "lignes": rows})
            if u.path == "/api/fichier":
                ch = q.get("chemin", [""])[0]
                if not re.fullmatch(r"memoire/seances/[\w.\-]+/[\w.\-]+\.md", ch):
                    raise ValueError("chemin refusé")
                return self.rep(200, {"texte": lire(ch)[:20000] or "(fichier vide ou absent sur ton Mac : fais Pull origin)"})
            if u.path == "/api/equipe":
                nom = re.sub(r"[^a-z\-]", "", q.get("nom", [""])[0])
                t = lire("memoire/equipes/%s.md" % nom)
                return self.rep(200, {"texte": t[-3500:] if t else "Pas encore de fil pour cette équipe."})
            if u.path == "/api/job":
                with LOCK:
                    j = JOBS.get(q.get("id", [""])[0])
                    return self.rep(200, {k: v for k, v in (j or {"etat": "inconnu"}).items()})
            return self.rep(404, {"erreur": "introuvable"})
        except (ValueError, OSError) as e:
            return self.rep(400, {"erreur": str(e)})

    def do_POST(self):
        if not self.verifier_hote() or self.headers.get("X-Tableau") != "1":
            return self.rep(403, {"erreur": "requête refusée"})
        o = self.headers.get("Origin")
        if o and o not in ("http://127.0.0.1:%d" % self.port, "http://localhost:%d" % self.port):
            return self.rep(403, {"erreur": "origine refusée"})
        try:
            n = int(self.headers.get("Content-Length") or 0)
            if n > 40_000_000:
                return self.rep(413, {"erreur": "trop gros"})
            d = json.loads(self.rfile.read(n) or b"{}")
            p = self.path
            if p == "/api/chat":
                j = discuter(str(d.get("message", "")).strip(), d.get("pieces") or [])
                return self.rep(200, {"job": j, "local": j is None})
            if p == "/api/valider":
                return self.rep(200, valider(d["fiche"], d.get("reponses") or [], str(d.get("commentaire", ""))))
            if p == "/api/note":
                noter(d.get("genre", "question"), str(d.get("texte", "")))
                return self.rep(200, {"ok": True})
            if p == "/api/reglages":
                if "ecriture" in d:
                    REGLAGES["ecriture"] = bool(d["ecriture"])
                if "plafond" in d:
                    REGLAGES["plafond"] = max(0.5, min(200.0, float(d["plafond"])))
                return self.rep(200, REGLAGES)
            if p == "/api/nouvelle":
                c = etat_chat()
                c["session"] = None
                c["messages"].append({"r": "info", "t": "Nouvelle conversation."})
                sauver_chat(c)
                return self.rep(200, {"ok": True})
            return self.rep(404, {"erreur": "introuvable"})
        except PermissionError as e:
            return self.rep(409, {"erreur": str(e)})
        except FileNotFoundError as e:
            return self.rep(424, {"erreur": str(e)})
        except (ValueError, KeyError, IndexError, OSError) as e:
            return self.rep(400, {"erreur": "requête invalide : %s" % e})


def main():
    a = argparse.ArgumentParser(description="Tableau de bord du studio")
    a.add_argument("--port", type=int, default=8765)
    a.add_argument("--ecriture", action="store_true", help="autorise d'emblée les missions et les boards")
    a.add_argument("--sans-navigateur", action="store_true")
    o = a.parse_args()
    REGLAGES["ecriture"] = o.ecriture
    H.port = o.port
    srv = ThreadingHTTPServer(("127.0.0.1", o.port), H)
    url = "http://127.0.0.1:%d/" % o.port
    print("Tableau de bord : %s  (Ctrl+C pour arrêter)" % url)
    if not o.sans_navigateur:
        for ouvrir in ("open", "xdg-open"):
            if shutil.which(ouvrir):
                subprocess.Popen([ouvrir, url], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
                break
    try:
        srv.serve_forever()
    except KeyboardInterrupt:
        print("\nArrêté.")


if __name__ == "__main__":
    main()

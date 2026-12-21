#!/usr/bin/env python3
"""Controle de specs/monde/01-generation-du-monde.md : applique les regles M1 a M30
avec les valeurs de depart et imprime les mesures. Usage :
  python3 -I specs/monde/calculs/generation_controle.py [graine] [chemin noms.json]
Defaut : graine 42, jeu/donnees/monde/noms.json. Code de sortie 1 si un invariant (T1..T14) echoue.
Les mesures marquees SIGNAL ne sont jamais des cibles : elles servent a reperer un defaut."""
import sys, json, math, hashlib, statistics as st

MASK = (1 << 64) - 1
def fnv(s):
    h = 0xCBF29CE484222325
    for b in s.encode(): h = ((h ^ b) * 0x100000001B3) & MASK
    return h
class Flux:  # M2 : un flux par systeme et par cle
    def __init__(s, graine, cle): s.s = (graine ^ fnv(cle)) & MASK
    def u(s):
        s.s = (s.s + 0x9E3779B97F4A7C15) & MASK; z = s.s
        z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & MASK
        z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & MASK
        return ((z ^ (z >> 31)) >> 11) / 2**53
    def z(s):  # Box-Muller, coupe a +-3 (meme constante que le moteur)
        a, b = 1 - s.u(), s.u()
        return max(-3.0, min(3.0, math.sqrt(-2 * math.log(a)) * math.cos(2 * math.pi * b)))
    def n(s, m, sd, lo=-1e9, hi=1e9): return max(lo, min(hi, m + sd * s.z()))
    def i(s, n): return int(s.u() * n) % n
    def pick(s, l): return l[s.i(len(l))]

# M3 : pays. id: (nom, culture, clubs par division, R1, ratio D1/D2, geants (n, facteur), p_expat, age, remplissage, affluence D1, taille_cm, talent, sal, montees, hab_ref)
PAYS = {
 "AUR": ("Aurelia", "latine", [20, 22, 20], 100, 9.0, (2, 8.0), 0.30, 26.2, 0.82, 29000, 0.0, 0.5, 0.62, 3, 220000),
 "CAR": ("Carrowmoor", "anglaise", [20, 22, 22, 22], 160, 8.0, (0, 1.0), 0.50, 26.5, 0.97, 38000, 0.0, 0.0, 0.65, 3, 250000),
 "HES": ("Hessmark", "germanique", [18, 18, 20], 130, 4.2, (1, 3.0), 0.35, 26.0, 0.96, 36000, 1.0, 0.5, 0.54, 2, 200000),
 "MER": ("Meridia", "iberique", [20, 22], 70, 11.0, (2, 9.0), 0.25, 26.5, 0.81, 29000, 0.0, 1.0, 0.60, 3, 220000),
 "SKA": ("Skarnholm", "nordique", [12, 12, 12], 15, 4.5, (0, 1.0), 0.20, 25.0, 0.90, 2500, 0.5, 0.0, 0.65, 2, 30000),
 "DRA": ("Dravinia", "slave", [16, 18, 18], 30, 7.0, (1, 4.0), 0.15, 25.6, 0.80, 9000, 0.0, 1.5, 0.70, 2, 150000),
}
BETA, F0, SIG_F = 4.0, 62.0, 1.0           # M9 : niveau du club = F0 + BETA ln(R/100) + bruit
ETA, KAPPA, SIG_R, SIG_S = 0.30, 0.25, 0.04, 0.25   # M14-M16
NSAIS, NJEUNES = 20, 6
SUB = ["G"]*3 + ["DC"]*4 + ["LAT"]*4 + ["MDEF"]*2 + ["MC"]*4 + ["MOFF"]*2 + ["AIL"]*3 + ["AC"]*3  # 25 joueurs
GRP = {"G": "G", "DC": "D", "LAT": "D", "MDEF": "M", "MC": "M", "MOFF": "M", "AIL": "A", "AC": "A"}
ATTR = ["vision", "qualite_decision", "sang_froid", "anticipation", "placement_defensif", "vitesse", "acceleration",
        "passe", "tir", "controle", "dribble", "tacle", "detente", "timing", "reflexes"]
OFF = {  # M24 : decalages par poste (sans source sauf vitesse/acceleration sans ecart de poste, fait 21)
 "G": [0, 2, 3, 4, 0, -18, -12, -15, -35, -12, -30, -30, 0, 2, 12],
 "D": [-6, 0, -2, 4, 8, 0, 0, -6, -14, -6, -12, 8, 4, 2, None],
 "M": [4, 2, 0, 0, -2, 0, 0, 6, -4, 4, 2, -2, -4, 0, None],
 "A": [0, 0, 2, -2, -16, 0, 0, -2, 8, 4, 6, -18, 0, 2, None]}
CLES = {"G": ["reflexes", "anticipation", "sang_froid", "qualite_decision", "detente", "timing"],
        "D": ["tacle", "placement_defensif", "anticipation", "detente", "vitesse", "qualite_decision"],
        "M": ["passe", "vision", "controle", "qualite_decision", "dribble", "timing"],
        "A": ["tir", "dribble", "vitesse", "acceleration", "controle", "sang_froid"]}
AGE_OFF = {"G": 0.8, "D": 0.3, "M": -0.3, "A": -0.7}
TAILLE = {"G": (188.85, 4.3), "D": (181.3, 6.0), "M": (179.1, 6.0), "A": (180.7, 6.0)}
EXPAT_X = {"G": 0.65, "D": 1.0, "M": 1.0, "A": 1.18}
K_DIV = [1.0, 1 / 1.24, 1 / 1.24 / 1.17, 1 / 1.24 / 1.17 / 1.06]
def moy_cle(g):
    return sum(OFF[g][ATTR.index(a)] for a in CLES[g]) / 6
def ratio_etape(r, n):  # M8 : D1->D2 plein, puis plus doux
    return r if n == 0 else r ** (0.6 if n == 1 else 0.4)

def monde(graine, noms):
    clubs, joueurs, hist, noms_clubs = [], [], {}, set()
    for pid, p in PAYS.items():
        nom, cult, divs, R1, ratio, (ng, G), pe, age, rem, aff, td, tal, sal, mont, hab = p
        f = Flux(graine, "pays:" + pid); N = sum(divs)
        M = [R1]
        for n in range(1, len(divs)): M.append(M[-1] / ratio_etape(ratio, n - 1))
        cl = []
        for k in range(N):
            zt = f.z(); cl.append({"pays": pid, "tv": math.exp(0.9 * zt), "u": 0.45 * zt, "key": 0.45 * zt + 0.6 * f.z()})
        cl.sort(key=lambda c: -c["key"])
        for c in cl[:ng]: c["u"] += math.log(G)
        k = 0
        for d, n in enumerate(divs):
            for c in cl[k:k + n]: c["div"] = d; c["lnR"] = math.log(M[d]) + c["u"] + 0.25 * f.z()
            k += n
        for c in cl: c["prest"] = 50 + 10 * (c["lnR"] - math.log(100)) / 2; c["pdiv"] = [0] * NSAIS; c["t"] = []
        champs, palm = [], []
        for s in range(NSAIS):
            ranks = {}
            for d in range(len(divs)):
                m = [c for c in cl if c["div"] == d]
                for c in m: c["sc"] = c["lnR"] + ETA * f.z()
                m.sort(key=lambda c: -c["sc"]); ranks[d] = m
                for r, c in enumerate(m):
                    base = [55, 30, 15, 5][d]; amp = [45, 25, 15, 10][d]
                    c["prest"] = 0.9 * c["prest"] + 0.1 * min(100, base + amp * (len(m) - 1 - r) / (len(m) - 1))
                    c["t"].append(d)
            champs.append(ranks[0][0]["id"] if "id" in ranks[0][0] else id(ranks[0][0]))
            coupe = max(cl, key=lambda c: c["lnR"] + 1.0 * f.z()); palm.append(id(coupe))
            for d in range(len(divs) - 1):  # M15 : montees/descentes
                for c in ranks[d][-mont:]: c["nd"] = d + 1
                for c in ranks[d + 1][:mont]: c["nd"] = d
            for c in cl:
                nd = c.pop("nd", c["div"]); c["div"] = nd
                c["lnR"] += KAPPA * (math.log(M[nd]) + c["u"] - c["lnR"]) + SIG_R * f.z()
        cl.sort(key=lambda c: (c["div"], -c["lnR"]))
        hist[pid] = {"champs": len(set(champs)), "cl": cl, "M": M}
        # identites, stades
        fn = Flux(graine, "noms-clubs:" + pid); cu = noms["cultures"][cult]
        cpt = {}
        for i, c in enumerate(cl):
            cpt[c["div"]] = cpt.get(c["div"], 0) + 1
            c["id"] = f"{pid}-D{c['div']+1}-{cpt[c['div']]:02d}"; c["R"] = math.exp(c["lnR"])
            while True:
                lieu = fn.pick(cu["racines_lieux"]) + fn.pick(cu["suffixes_lieux"]); lieu = lieu.capitalize()
                nm = fn.pick(cu["formes_club"]).replace("{L}", lieu).replace("{A}", str(1880 + fn.i(46)))
                if nm not in noms_clubs: noms_clubs.add(nm); break
            c["nom"] = nm
            c["F"] = F0 + BETA * math.log(c["R"] / 100) + SIG_F * f.z()
            c["aff"] = aff * (c["tv"]) ** 0.4 * K_DIV[min(c["div"], 3)] * (1 if c["div"] else 1)
            c["cap"] = max(3000 if pid != "SKA" else 1000, round(c["aff"] / rem, -2))
            c["hab"] = round(hab * c["tv"], -3); c["masse"] = sal * c["R"]
            clubs.append(c)
    # joueurs
    prem = {pid: [c for c in clubs if c["pays"] == pid] for pid in PAYS}
    noms_j = set(); expat = {}
    for c in clubs:
        pid = c["pays"]; p = PAYS[pid]; f = Flux(graine, "joueurs:" + c["id"]); cult = noms["cultures"]
        c["age_c"] = f.n(0, 1.5)
        slots = SUB + (["MC"] if c["div"] == 0 else [])
        slots += ["G"] + ["DC"] * 2 + ["MC"] * 2 + ["AC"]  # M21 : jeunes
        for j, sp in enumerate(slots):
            jeune = j >= len(slots) - NJEUNES; g = GRP[sp]; o = {}
            age = f.i(4) + 16 if jeune else int(max(18, min(39, round(f.n(p[7] + c["age_c"] + AGE_OFF[g], 4.3)))))
            V = f.u(); marge = max(0, 27 - age) * 1.8 * V
            if jeune: pl = f.n(c["F"] - 3 + p[11], 6, 20, 99); L = pl - marge
            else: L = f.n(c["F"], 5, 20, 95); pl = min(99, L + marge)
            a = {}
            for k2, nm_a in enumerate(ATTR):
                if OFF[g][k2] is None: continue
                a[nm_a] = int(max(1, min(99, round(L + OFF[g][k2] - moy_cle(g) + f.n(0, 4)))))
            m, sd = TAILLE[g]; tail = int(round(max(160, min(205, f.n(m + p[10], sd)))))
            gauche = f.u() < 0.26; amb = f.u() < 0.03
            pf = 100 if amb else int(max(10, min(90, round(f.n(50, 15)))))
            etr = f.u() < min(0.9, p[6] * EXPAT_X[g]); nat = pid
            if etr:
                w = {q: len(prem[q]) * (0.4 if PAYS[q][3] > p[3] else 1.0) for q in PAYS if q != pid}
                x = f.u() * sum(w.values());
                for q, wq in w.items():
                    x -= wq
                    if x <= 0: nat = q; break
            cu = cult[PAYS[nat][1]]
            for _ in range(60):
                nm_j = f.pick(cu["prenoms"]) + " " + (f.pick(cu["racines_noms"]) + f.pick(cu["suffixes_noms"])).capitalize()
                if nm_j not in noms_j: noms_j.add(nm_j); break
            joueurs.append({"club": c["id"], "nom": nm_j, "nat": nat, "poste": sp, "age": age, "L": L, "plafond": round(pl),
                            "jeune": jeune, "taille": tail, "pied": "gauche" if gauche else "droit", "pied_faible": pf,
                            "vp": round(f.n(1.0, 0.15, 0.6, 1.4), 2), "alea": round(f.n(1.5, 0.5, 0.5, 3.0), 2),
                            "fragilite": int(f.n(50, 15, 5, 95)), "pro": int(f.n(50, 15, 5, 95)), "amb": int(f.n(50, 15, 5, 95)), "attr": a})
    return clubs, joueurs, hist

def main():
    graine = int(sys.argv[1]) if len(sys.argv) > 1 else 42
    chemin = sys.argv[2] if len(sys.argv) > 2 else "jeu/donnees/monde/noms.json"
    noms = json.load(open(chemin)); ko = []
    def T(n, ok, txt):
        print(("OK  " if ok else "ECHEC ") + n + " " + txt)
        if not ok: ko.append(n)
    clubs, J, hist = monde(graine, noms)
    clubs2, J2, _ = monde(graine, noms)
    h = lambda cc, jj: hashlib.sha256(json.dumps([[c["nom"], round(c["lnR"], 9)] for c in cc] + [[j["nom"], j["attr"], j["plafond"]] for j in jj]).encode()).hexdigest()[:16]
    T("T1", h(clubs, J) == h(clubs2, J2), "determinisme, empreinte " + h(clubs, J))
    T("T1b", h(*monde(graine + 1, noms)[:2]) != h(clubs, J), "autre graine = autre monde")
    nc, nj = len(clubs), len(J)
    T("T2", 200 <= nc <= 400 and 8000 <= nj <= 15000, f"{nc} clubs, {nj} joueurs")
    T("T3", len({c["nom"] for c in clubs}) == nc and len({j["nom"] for j in J}) == nj, "noms de clubs et de joueurs uniques")
    T("T4", all(all(1 <= v <= 99 for v in j["attr"].values()) and 160 <= j["taille"] <= 205 for j in J), "attributs 1..99, taille 160..205")
    T("T5", all(j["plafond"] >= round(j["L"]) - 1 for j in J), "plafond >= niveau actuel")
    # effectifs
    ok = True
    for c in clubs:
        jj = [j for j in J if False]
    par = {}
    for j in J: par.setdefault(j["club"], []).append(j)
    T("T6", all(sum(1 for j in v if j["poste"] == "G" and not j["jeune"]) == 3 and 24 <= sum(1 for j in v if not j["jeune"]) <= 26 for v in par.values()), "3 gardiens et 25 (26 en D1) joueurs d'effectif par club")
    print("Par pays (clubs, joueurs, part etrangers, taille G, age moyen D1, D1 sur 10 ans, titres differents/20) :")
    for pid, p in PAYS.items():
        cc = hist[pid]["cl"]; jj = [j for j in J if j["club"].startswith(pid)]
        etr = sum(j["nat"] != pid for j in jj) / len(jj); tg = st.mean(j["taille"] for j in jj if j["poste"] == "G")
        ag = st.mean(j["age"] for j in jj if j["club"].startswith(pid + "-D1") and not j["jeune"])
        d1 = [c for c in cc if c["div"] == 0]; part1 = st.mean(sum(1 for x in c["t"][10:] if x == 0) / 10 for c in d1)
        rd = sorted([c["R"] for c in d1], reverse=True); top2 = sum(rd[:2]) / sum(rd)
        print(f"  {pid} {len(cc)} {len(jj)} etr={etr:.2f} tailleG={tg:.1f} age={ag:.1f} D1_10ans={part1:.2f} champions={hist[pid]['champs']} "
              f"R(D1 haut/bas)={rd[0]/rd[-1]:.1f} part2premiers={top2:.2f} R(D1/D2 med)={st.median(rd)/st.median([c['R'] for c in cc if c['div']==1]):.1f}")
    ages = [j["age"] for j in J if not j["jeune"]]; mc = {}
    for j in J:
        if not j["jeune"]: mc.setdefault(j["club"], []).append(j["age"])
    mm = [st.mean(v) for v in mc.values()]
    T("T7", 16 <= min(j["age"] for j in J) and max(j["age"] for j in J) <= 39 and 25 <= st.mean(ages) <= 27, f"age moyen effectif {st.mean(ages):.2f}, clubs de {min(mm):.1f} a {max(mm):.1f} ans")
    gg = [j["taille"] for j in J if j["poste"] == "G"]
    T("T8", 186 <= st.mean(gg) <= 191, f"taille moyenne des gardiens {st.mean(gg):.1f}")
    ga = sum(j["pied"] == "gauche" for j in J) / nj
    T("T9", 0.2 <= ga <= 0.28, f"gauchers {ga:.3f}")
    def m(div, att=None):
        v = [j["L"] for j in J if j["club"].split("-")[1] == "D%d" % div and not j["jeune"] and j["club"][:3] in ("AUR", "HES")]
        return st.mean(v)
    T("T10", m(1) > m(2) > m(3), f"niveau moyen D1 {m(1):.1f} > D2 {m(2):.1f} > D3 {m(3):.1f} (Aurelia, Hessmark)")
    cf = [(c["F"], st.mean(j["L"] for j in par[c["id"]] if not j["jeune"])) for c in clubs]
    mx = st.mean(x for x, _ in cf); my = st.mean(y for _, y in cf)
    r = sum((x - mx) * (y - my) for x, y in cf) / math.sqrt(sum((x - mx) ** 2 for x, _ in cf) * sum((y - my) ** 2 for _, y in cf))
    T("T11", r > 0.9, f"correlation niveau du club / niveau moyen de l'effectif {r:.3f}")
    ps = [c["F"] for c in clubs]; T("T12", all(15 <= x <= 90 for x in ps), f"niveau de club de {min(ps):.1f} a {max(ps):.1f}")
    T("T13", all(c["cap"] >= 1000 and c["R"] > 0 and 0 <= c["prest"] <= 100 for c in clubs), "capacites, richesses, prestiges dans les plages")
    # signaux
    jn = [j for j in J if j["jeune"]]; seuil = st.median([c["F"] for c in clubs if c["div"] == 0])
    print(f"SIGNAL jeunes avec plafond >= niveau median de D1 ({seuil:.1f}) : {sum(j['plafond'] >= seuil for j in jn)/len(jn):.2f} ; plafond - niveau, moyenne des moins de 21 ans : {st.mean(j['plafond']-j['L'] for j in J if j['age']<21):.1f}")
    for g in "GDMA":
        v = [j["age"] for j in J if GRP[j["poste"]] == g and not j["jeune"]]; print(f"SIGNAL age moyen poste {g} : {st.mean(v):.2f}")
    def vient_des_listes(j):
        cu = noms["cultures"][PAYS[j["nat"]][1]]; pre, nom = j["nom"].split(" ", 1)
        return pre in cu["prenoms"] and any(nom.lower().startswith(r.lower()) and nom.lower().endswith(s) for r in cu["racines_noms"] for s in cu["suffixes_noms"])
    T("T14", all(vient_des_listes(j) for j in J), "chaque nom de joueur sort des listes de noms.json (aucun nom hors liste)")
    sys.exit(1 if ko else 0)
main()

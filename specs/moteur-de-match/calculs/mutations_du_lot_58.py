"""Lot 58 : les mutations de LeLot58.cs et de ses trois points d'accroche (LeBallonJoue.cs, DuelsAuSol.cs, TirEtGardien.cs) (jeu/LISEZMOI.md, « Le lot 58 », « Mutations »).
Lancer : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_58.py [RACINE_DU_DEPOT]   (sans argument : le dossier courant ; jamais deux dotnet test en parallèle).
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 58 (dotnet test, hors le test des matchs entiers), puis RESTAURE le fichier et vérifie que son contenu est identique à celui d'avant.
« Failed! » = mutant tué ; « Passed! » = mutant SURVIVANT (à noter dans le LISEZMOI). Sortie gardée : qualite/balayage/2026-12-23/lot-58-mutations.txt."""
import hashlib, os, shutil, subprocess, sys, tempfile
RACINE = sys.argv[1] if len(sys.argv) > 1 else os.getcwd()
R = os.path.join(RACINE, "jeu") + "/"
P = R + "src/Match.Agents.Physique/"
L, B, D, T = P + "LeLot58.cs", P + "LeBallonJoue.cs", P + "DuelsAuSol.cs", P + "TirEtGardien.cs"
SAUVE = os.path.join(tempfile.gettempdir(), "lot58-orig-%d.cs" % os.getpid())
M = [
 ("M1 le corner ne vaut plus 1", L, "if (corner) return 1.0;", "if (corner) return 0.5;"),
 ("M2 un ballon au sol gêne aussi", L, "if (!(hauteur > hauteurRebond)) return 0.0;", "if (false) return 0.0;"),
 ("M3 la pression ne compte pas", L, "return v * Maths.Borner(pression, 0.0, 1.0);", "return v;"),
 ("M4 la vitesse ne compte pas", L, "return v * Maths.Borner(pression, 0.0, 1.0);", "return Maths.Borner(pression, 0.0, 1.0);"),
 ("M5 l'ajout oublie (1 - q)", L, "double ajout = (1.0 - chance.Q) * partMax * difficulte;", "double ajout = partMax * difficulte;"),
 ("M6 pas de plafond", L, "Q = PlusPetit(plafond, chance.Q + ajout)", "Q = chance.Q + ajout"),
 ("M7 la cause est toujours ballon_dur", L, "Cause = ajout > chance.Q ? CauseBallonDur : chance.Cause", "Cause = CauseBallonDur"),
 ("M8 la cause n'est jamais ballon_dur", L, "Cause = ajout > chance.Q ? CauseBallonDur : chance.Cause", "Cause = chance.Cause"),
 ("M9 R286 ignore son interrupteur", L, "Lot58.LeBallonViteEtHautNeSeControlePas ? AvecLeBallonDur(chance, difficulte, _controleDurPartMax) : chance;", "AvecLeBallonDur(chance, difficulte, _controleDurPartMax);"),
 ("M10 la durée comprend un pas de trop", L, "if (pasEcoules < 0 || pasEcoules >= duree || !(difficulte > 0.0)) return 0.0;", "if (pasEcoules < 0 || pasEcoules > duree || !(difficulte > 0.0)) return 0.0;"),
 ("M11 rien ne s'efface avec le temps", L, "return difficulte * (1.0 - (double)pasEcoules / duree);", "return difficulte;"),
 ("M12 la part « lobée » est oubliée", L, "if (lob > d) d = lob;", ""),
 ("M13 tout ballon vaut une passe lobée", L, "double lob = lobee ? _controleSuitePartLobee * Maths.Borner(pression, 0.0, 1.0) : 0.0;", "double lob = _controleSuitePartLobee * Maths.Borner(pression, 0.0, 1.0);"),
 ("M14 R287 ignore son interrupteur (note)", L, "if (!Lot58.LeGesteSuivantNEstPasParfait) return;\n        double d = difficulte;", "double d = difficulte;"),
 ("M15 R287 ignore son interrupteur (lecture)", L, "!Lot58.LeGesteSuivantNEstPasParfait || rang >= _difficulteDuControle.Length ? 0.0", "rang >= _difficulteDuControle.Length ? 0.0"),
 ("M16 le dribble oublie (1 - c)", L, "chance + (1.0 - chance) * partDribble * difficulte : chance;", "chance + partDribble * difficulte : chance;"),
 ("M17 le tir oublie le 1 +", L, "1.0 + partTir * difficulte : 1.0;", "partTir * difficulte : 1.0;"),
 ("M18 le duel n'applique pas R287", D, "u < ChanceDuDefenseurApresUnControleDifficile(etat, rangPorteur, estimation.ChanceDuDefenseur)", "u < estimation.ChanceDuDefenseur"),
 ("M19 le tir n'applique pas R287", T, "        e *= FacteurDErreurApresUnControleDifficile(etat, rang);\n", ""),
 ("M20 le contrôle ne note pas la difficulté", B, "if (!j.EstGardien && enMouvement) NoterLeControleDifficile(etat, rang, difficulteDuBallon, frappe is { Trajectoire: \"lobee\" }, pression);", ""),
 ("M21 le corner n'est pas reconnu", B, "bool corner = frappe is { Genre: \"centre\" } && frappe.Remise == SortesDeRemise.Corner;", "bool corner = false;"),
 ("M22 tout centre est un corner", B, "bool corner = frappe is { Genre: \"centre\" } && frappe.Remise == SortesDeRemise.Corner;", "bool corner = frappe is { Genre: \"centre\" };"),
 ("M23 R286 ne relève pas la chance", B, "chance = AvecLeBallonDurSiLaRegleJoue(chance, difficulteDuBallon);", ""),
 ("M28 R287 ignore son interrupteur (note ET lecture : les deux gardes d'un coup)", L, ["if (!Lot58.LeGesteSuivantNEstPasParfait) return;\n        double d = difficulte;", "!Lot58.LeGesteSuivantNEstPasParfait || rang >= _difficulteDuControle.Length ? 0.0"], ["double d = difficulte;", "rang >= _difficulteDuControle.Length ? 0.0"]),
 ("M24 vitesse_pleine égale à vitesse_min admise", L, "if (!(_controleDurVitessePleine > _controleDurVitesseMin))", "if (!(_controleDurVitessePleine >= _controleDurVitesseMin))"),
 ("M25 part_max à 1,1 admise", L, "if (!(_controleDurPartMax >= 0.0 && _controleDurPartMax <= 1.0))", "if (!(_controleDurPartMax >= 0.0))"),
 ("M26 part_dribble négative admise", L, "if (!(_controleSuitePartDribble >= 0.0 && _controleSuitePartDribble <= 1.0))", "if (!(_controleSuitePartDribble <= 1.0))"),
 ("M27 part_lobee à 1,1 admise", L, "if (!(_controleSuitePartLobee >= 0.0 && _controleSuitePartLobee <= 1.0))", "if (!(_controleSuitePartLobee >= 0.0))"),
]
FILTRE = "FullyQualifiedName~TestsDuLot58&FullyQualifiedName!~InterrupteurMatchs"
def empreinte(f):
    return hashlib.sha256(open(f, "rb").read()).hexdigest()
tue = survivants = 0
for nom, f, a, b in M:
    s = open(f, encoding="utf-8").read()
    avec = [(a, b)] if isinstance(a, str) else list(zip(a, b))
    for x, _ in avec:
        assert s.count(x) == 1, (nom, s.count(x))
    avant = empreinte(f)
    shutil.copy(f, SAUVE)
    t = s
    for x, y in avec:
        t = t.replace(x, y)
    open(f, "w", encoding="utf-8").write(t)
    try:
        r = subprocess.run(["dotnet", "test", "tests/Tests.csproj", "--filter", FILTRE], cwd=R, capture_output=True, text=True)
        fin = [l for l in r.stdout.splitlines() if l.startswith("Failed!") or l.startswith("Passed!") or "error CS" in l]
        verdict = fin[-1] if fin else r.stdout[-300:]
        if verdict.startswith("Passed!"): survivants += 1
        else: tue += 1
        print(nom, "->", verdict, flush=True)
    finally:
        shutil.copy(SAUVE, f)
    assert empreinte(f) == avant, "fichier non restauré : " + f
print("RÉSULTAT : %d mutants, %d tués, %d survivants" % (len(M), tue, survivants))
if os.path.exists(SAUVE):
    os.remove(SAUVE)

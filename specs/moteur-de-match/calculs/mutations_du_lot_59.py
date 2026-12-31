"""Lot 59 : les mutations de LeLot59.cs et de son accroche dans la chaîne de règles du porteur (NotesDuPorteur.cs) (jeu/LISEZMOI.md, « Le lot 59 », « Mutations »).
Lancer : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_59.py [RACINE_DU_DEPOT]   (sans argument : le dossier courant ; jamais deux dotnet test en parallèle).
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 59 (dotnet test, hors le test des matchs entiers), puis RESTAURE le fichier et vérifie que son contenu est identique à celui d'avant.
« Failed! » = mutant tué ; « Passed! » = mutant SURVIVANT (à noter dans le LISEZMOI). Sortie gardée : qualite/balayage/2026-12-23/lot-59-mutations.txt."""
import hashlib, os, shutil, subprocess, sys, tempfile
RACINE = sys.argv[1] if len(sys.argv) > 1 else os.getcwd()
R = os.path.join(RACINE, "jeu") + "/"
D = R + "src/Match.Agents.Decision/"
L, N = D + "LeLot59.cs", D + "NotesDuPorteur.cs"
SAUVE = os.path.join(tempfile.gettempdir(), "lot59-orig-%d.cs" % os.getpid())
M = [
 ("M1 R288 ignore son interrupteur", L, "if (!Lot59.LeBonusNeFaitPasGagnerLePari || retenue == null || details == null) return null;", "if (retenue == null || details == null) return null;"),
 ("M2 R289 ignore son interrupteur", L, "if (!Lot59.LaContreAttaqueSeConduit || retenue == null || details == null) return null;", "if (retenue == null || details == null) return null;"),
 ("M3 R288 retire un bonus nul", L, "if (!(bonus > 0.0)) return null;", ""),
 ("M4 R288 oublie le pari (la course seule)", L, "if (!(retenue.Reussite < _passeSurePari) && !LaCourseFermeLaLigne(s, retenue)) return null;", "if (!LaCourseFermeLaLigne(s, retenue)) return null;"),
 ("M5 R288 oublie la course (le pari seul)", L, "if (!(retenue.Reussite < _passeSurePari) && !LaCourseFermeLaLigne(s, retenue)) return null;", "if (!(retenue.Reussite < _passeSurePari)) return null;"),
 ("M6 R288 ne retire pas le bonus", L, "double sansBonus = retenue.Note - bonus;", "double sansBonus = retenue.Note;"),
 ("M7 R288 retient une option qui n'est pas sûre", L, "if (!EstUnGarder(o.Option) || !(o.Reussite >= _passeSurePari) || !(o.Note > sansBonus)) continue;", "if (!EstUnGarder(o.Option) || !(o.Note > sansBonus)) continue;"),
 ("M8 R288 retient une option sous la passe sans bonus", L, "if (!EstUnGarder(o.Option) || !(o.Reussite >= _passeSurePari) || !(o.Note > sansBonus)) continue;", "if (!EstUnGarder(o.Option) || !(o.Reussite >= _passeSurePari)) continue;"),
 ("M9 R288 retient une option qui n'est pas de garder", L, "if (!EstUnGarder(o.Option) || !(o.Reussite >= _passeSurePari) || !(o.Note > sansBonus)) continue;", "if (!(o.Reussite >= _passeSurePari) || !(o.Note > sansBonus)) continue;"),
 ("M10 R288 retient la moins bien notée", L, "if (garder == null || o.Note > garder.Note) garder = o;", "if (garder == null || o.Note < garder.Note) garder = o;"),
 ("M11 la course est comparée large", L, "return LaLigneDePasse.Fermeture(_ligne, prevue, lances) > auRepos;", "return LaLigneDePasse.Fermeture(_ligne, prevue, lances) >= auRepos;"),
 ("M12 les adversaires n'ont pas leur vitesse", L, "with { Vu = s.Sens * a.Vx, Vv = -s.Sens * a.Vy }", "with { Vu = 0.0, Vv = 0.0 }"),
 ("M13 les adversaires comptent les partenaires", L, "if (a.Equipe == s.Equipe.Nom) continue;", ""),
 ("M14 R289 compte la prise de sa propre équipe", L, "Rang(Autre(s.Equipe.Nom))]", "Rang(s.Equipe.Nom)]"),
 ("M15 la durée comprend un pas de trop", L, "s.Photo.Pas - prise > _transitionDuree", "s.Photo.Pas - prise > _transitionDuree + 1"),
 ("M16 le nombre d'adversaires est large", L, "return devant <= _transitionAdversairesMax;", "return devant <= _transitionAdversairesMax + 1;"),
 ("M17 le gardien compte comme adversaire devant", L, "if (!gardien && au > s.U) devant++;", "if (au > s.U) devant++;"),
 ("M18 les adversaires derrière comptent", L, "if (!gardien && au > s.U) devant++;", "if (!gardien) devant++;"),
 ("M19 R289 remplace aussi une conduite", L, "if (!passe && retenue.Option != OptionTemporisation) return null;", ""),
 ("M20 R289 remplace le centre de l'ailier", L, "if (passe && EstUnCentreDeLAilier(s, retenue.U, retenue.V)) return null;", ""),
 ("M21 R289 prend une conduite qui n'est pas sûre", L, "|| !(o.Reussite >= _passeSurePari)) continue;\n            if (!(details[i].Fermeture", ") continue;\n            if (!(details[i].Fermeture"),
 ("M22 R289 ne regarde pas la fermeture", L, "f <= _transitionFermetureMax", "f <= 1.0"),
 ("M23 R289 prend la conduite la moins bien notée", L, "if (meilleur < 0 || o.Note > options[meilleur].Note) meilleur = i;", "if (meilleur < 0 || o.Note < options[meilleur].Note) meilleur = i;"),
 ("M24 R289 accepte tout avantage", L, "return avantage <= 2.0 * bruit ? options[meilleur] : null;", "return options[meilleur];"),
 ("M25 R289 n'accepte aucun avantage", L, "return avantage <= 2.0 * bruit ? options[meilleur] : null;", "return avantage <= 0.0 ? options[meilleur] : null;"),
 ("M26 le bruit oublie la pression", L, " + _note.BruitPression * s.Pression * (1.0 - N(s, \"sang_froid\"))", ""),
 ("M27 le bruit oublie la qualité de décision", L, "_note.Bruit * (1.0 - N(s, \"qualite_decision\"))", "_note.Bruit"),
 ("M28 R288 n'est pas branchée", N, "EnRegle59(\"r288\", LeBonusNeFaitPasGagnerLePariChoisit(s, options, details, deborde ?? Meilleure(options))) ?? deborde;", "deborde;"),
 ("M29 R289 n'est pas branchée", N, "EnRegle59(\"r289\", LaContreAttaqueSeConduitChoisit(s, options, details, deborde ?? Meilleure(options))) ?? deborde;", "deborde;"),
 ("M30 la règle n'est pas notée", N, "RegleDuLot59 = _regleDuLot59 }", "}"),
 ("M31 duree négative admise", L, "if (!(_transitionDuree >= 0))", "if (false)"),
 ("M32 adversaires_max négatif admis", L, "if (!(_transitionAdversairesMax >= 0.0))", "if (false)"),
 ("M33 fermeture_max à 1,1 admise", L, "if (!(_transitionFermetureMax >= 0.0 && _transitionFermetureMax <= 1.0))", "if (!(_transitionFermetureMax >= 0.0))"),
 ("M34 fermeture_max négative admise", L, "if (!(_transitionFermetureMax >= 0.0 && _transitionFermetureMax <= 1.0))", "if (!(_transitionFermetureMax <= 1.0))"),
]
FILTRE = "FullyQualifiedName~TestsDuLot59&FullyQualifiedName!~InterrupteurMatchs"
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

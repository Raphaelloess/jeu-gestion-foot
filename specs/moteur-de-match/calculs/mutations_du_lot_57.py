"""Lot 57 : les mutations de LeLot57.cs et de TaclerEtDribbler.cs (jeu/LISEZMOI.md, « Le lot 57 », « Mutations »).
Lancer : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_57.py [RACINE_DU_DEPOT]   (sans argument : le dossier courant ; jamais deux dotnet en parallèle).
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 57 (dotnet test), puis RESTAURE le fichier. « Failed! » = mutant tué, « Passed! » = mutant survivant."""
import os, subprocess, shutil, sys, tempfile
RACINE = sys.argv[1] if len(sys.argv) > 1 else os.getcwd()
R = os.path.join(RACINE, "jeu") + "/"
L = R + "src/Match.Agents.Decision/LeLot57.cs"
T = R + "src/Match.Agents.Decision/TaclerEtDribbler.cs"
D = R + "src/Match.Agents.Decision/LeDefenseurDesigne.cs"
SAUVE = os.path.join(tempfile.gettempdir(), "lot57-orig-%d.cs" % os.getpid())
M = [
 ("M1 R284 sans la condition « devant »", L, "return (defenseur.X - porteur.X) * porteur.Vx + (defenseur.Y - porteur.Y) * porteur.Vy > 0.0;", "return true;"),
 ("M2 R284 sans la vitesse minimale", L, "if (!(Distance(0.0, 0.0, porteur.Vx, porteur.Vy) >= _axeVitesseMin)) return false;", "if (false) return false;"),
 ("M3 R284 ignore son interrupteur", L, "if (!Lot57.LeDefenseurDeDevantEngage) return false;", "if (false) return false;"),
 ("M4 R284 garde la base de R228", T, "(LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? _engageSeuil : BaseDuSeuilDeTacle)", "(LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? BaseDuSeuilDeTacle : BaseDuSeuilDeTacle)"),
 ("M5 R284 sans l'agressivité", T, "(LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? _engageSeuil : BaseDuSeuilDeTacle) - a * _duels.TaclePartAgressivite;", "(LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? _engageSeuil : BaseDuSeuilDeTacle) - (LePorteurAvanceSurLeDefenseur(defenseur, porteur) ? 0.0 : a * _duels.TaclePartAgressivite);"),
 ("M6 R285 sans la vitesse minimale", L, "if (!(vitesse >= _axeVitesseMin) || !(vitesse > 0.0)) return null;", "if (!(vitesse > 0.0)) return null;"),
 ("M7 R285 sans l'angle maximal", L, "if (!((porteur.Vx * gx + porteur.Vy * gy) / (vitesse * g) >= _trajectoireCosinusMax)) return null;", "if (false) return null;"),
 ("M8 R285 ignore son interrupteur", L, "if (!Lot57.LeDefenseurCadreSurLaTrajectoire) return null;", "if (false) return null;"),
 ("M9 R285 à la mauvaise distance", L, "return (porteur.X + _d.DistanceCadrage * porteur.Vx / vitesse, porteur.Y + _d.DistanceCadrage * porteur.Vy / vitesse);", "return (porteur.X + 0.5 * _d.DistanceCadrage * porteur.Vx / vitesse, porteur.Y + 0.5 * _d.DistanceCadrage * porteur.Vy / vitesse);"),
 ("M10 R285 derrière le porteur", L, "return (porteur.X + _d.DistanceCadrage * porteur.Vx / vitesse, porteur.Y + _d.DistanceCadrage * porteur.Vy / vitesse);", "return (porteur.X - _d.DistanceCadrage * porteur.Vx / vitesse, porteur.Y - _d.DistanceCadrage * porteur.Vy / vitesse);"),
 ("M11 R285 aussi pour la coupe de ligne", D, "if (option == DesignationDuDefenseur.Cadrage && !zone.EnZone && PointDeCadrageSurLaTrajectoire(photo, j, porteur)", "if (!zone.EnZone && PointDeCadrageSurLaTrajectoire(photo, j, porteur)"),
 ("M12 R285 aussi en zone de danger", D, "if (option == DesignationDuDefenseur.Cadrage && !zone.EnZone && PointDeCadrageSurLaTrajectoire(photo, j, porteur)", "if (option == DesignationDuDefenseur.Cadrage && PointDeCadrageSurLaTrajectoire(photo, j, porteur)"),
 ("M13 R285 sans la garde du but proche", L, "if (!(g > _d.DistanceCadrage)) return null;", "if (!(g > 0.0)) return null;"),
]
FILTRE = "FullyQualifiedName~TestsDuLot57&(FullyQualifiedName~R284|FullyQualifiedName~R285|FullyQualifiedName~ChaqueRegle|FullyQualifiedName~Cles)"
for nom, f, a, b in M:
    s = open(f, encoding="utf-8").read()
    assert s.count(a) == 1, (nom, s.count(a))
    shutil.copy(f, SAUVE)
    open(f, "w", encoding="utf-8").write(s.replace(a, b))
    try:
        r = subprocess.run(["dotnet", "test", "tests/Tests.csproj", "-c", "Release", "--filter", FILTRE], cwd=R, capture_output=True, text=True)
        fin = [l for l in r.stdout.splitlines() if l.startswith("Failed!") or l.startswith("Passed!") or "error" in l.lower()]
        print(nom, "->", fin[-1] if fin else r.stdout[-300:], flush=True)
    finally:
        shutil.copy(SAUVE, f)
if os.path.exists(SAUVE):
    os.remove(SAUVE)

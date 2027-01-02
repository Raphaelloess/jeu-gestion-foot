"""Lot 63 : les mutations de Physique/LeLot63.cs, Physique/SortieDuGardien.cs, Decision/LeLot63.cs et Decision/Lot15.cs (LISEZMOI du lot 63, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_63.py [M5 M9 ...] (sans argument : toutes).
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 63 (dotnet test, jamais deux en parallèle ; le test des empreintes de match, long, est exclu : il ne lit pas ces lignes), puis RESTAURE le fichier. Résultat de chaque ligne : « Passed! » (le mutant SURVIT : un test manque) ou « Failed! » (le mutant est tué).
"""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
P=R+"src/Match.Agents.Physique/LeLot63.cs"
S=R+"src/Match.Agents.Physique/SortieDuGardien.cs"
D=R+"src/Match.Agents.Decision/LeLot63.cs"
Q=R+"src/Match.Agents.Decision/Lot15.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot63-orig-%d.cs"%os.getpid())
M=[
('M1 la loi oublie la ligne de but',P,'ligne == LigneDeBut && sensDuGardien * x < 0.0','sensDuGardien * x < 0.0'),
('M2 la loi prend le but que le gardien attaque',P,'sensDuGardien * x < 0.0','sensDuGardien * x > 0.0'),
('M3 la loi admet le poteau',P,'Maths.Absolu(y) < DemiLargeurDuBut','Maths.Absolu(y) <= DemiLargeurDuBut'),
('M4 la loi admet la barre',P,'hauteur < HauteurDuBut;','hauteur <= HauteurDuBut;'),
('M5 la hauteur monte avec la gravite',P,'- gravite * instant * instant / 2.0','+ gravite * instant * instant / 2.0'),
('M6 R296 ignore son interrupteur',P,'if (!Lot63.LeGardienVaSurLeBallonQuiEntre) return null;','if (false) return null;'),
('M7 la hauteur est lue a la fin du vol',P,'sortie.Part * duree','duree'),
('M8 la hauteur est lue depuis le sol',P,'HauteurApres(ballon.Hauteur, ballon.Vz,','HauteurApres(0.0, ballon.Vz,'),
('M9 le sens du gardien est inverse',P,'SensDe(gardien.Equipe)) ? (sortie.X','-SensDe(gardien.Equipe)) ? (sortie.X'),
('M10 le ballon de son equipier est toujours ecarte',S,'if (laSienne && !(Lot63.LeGardienVaSurLeBallonQuiEntre && ballon.EnLAir)) continue;','if (laSienne) continue;'),
('M11 le ballon de son equipier au sol est juge aussi',S,'if (laSienne && !(Lot63.LeGardienVaSurLeBallonQuiEntre && ballon.EnLAir)) continue;','if (laSienne && !Lot63.LeGardienVaSurLeBallonQuiEntre) continue;'),
('M12 le ballon de son equipier qui retombe dans sa surface est pris par R138',S,'if (laSienne) continue;\n                if (DansSaSurface','if (DansSaSurface'),
('M13 le gardien freine au point d entree',S,'ModeleDuTir.MotifSortieDuGardien, SansFreinage: true);\n                    continue;','ModeleDuTir.MotifSortieDuGardien, SansFreinage: false);\n                    continue;'),
('M14 le gardien va au point d entree a demi-allure',S,'new Deplacement(ix, iy, 1.0,','new Deplacement(ix, iy, 0.5,'),
('M15 le gardien va au point de chute et non au point d entree',S,'new Deplacement(ix, iy, 1.0,','new Deplacement(chuteX, chuteY, 1.0,'),
('M16 les marqueurs sont pris dans l ordre inverse',D,'.OrderBy(p => Maths.Absolu(V(sens, p.Y))).ThenBy(p => p.Numero).ToList();','.OrderByDescending(p => Maths.Absolu(V(sens, p.Y))).ThenBy(p => p.Numero).ToList();'),
('M17 l egalite se departage sur le plus grand numero',D,'.OrderBy(p => Maths.Absolu(V(sens, p.Y))).ThenBy(p => p.Numero).ToList();','.OrderBy(p => Maths.Absolu(V(sens, p.Y))).ThenByDescending(p => p.Numero).ToList();'),
('M18 le gardien peut marquer',D,'j.Equipe == defense && !j.EstGardien && !places.Any','j.Equipe == defense && !places.Any'),
('M19 le mur peut marquer',D,'&& !places.Any(p => p.Equipe == defense && p.Numero == j.Numero)).ToList();',').ToList();'),
('M20 le marqueur se place sur l attaquant et non cote but',D,'points.Add(CoteBut(sens, a.X, a.Y));','points.Add((a.X, a.Y));'),
('M21 tous les marqueurs suivent le premier attaquant',D,'points[k].X, points[k].Y, null, null, hommes[k].Numero)','points[k].X, points[k].Y, null, null, hommes[0].Numero)'),
('M22 le marqueur est celui du dernier point',D,'points[k].X, points[k].Y, null, null, hommes[k].Numero)','points[points.Count - 1].X, points[points.Count - 1].Y, null, null, hommes[k].Numero)'),
('M23 R297 ignore son interrupteur',Q,'if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur) PlacerLesMarqueursDuCoupFranc','if (true) PlacerLesMarqueursDuCoupFranc'),
('M24 les marqueurs sont affectes aux points a l envers',D,'LesPlusViteRendus(libres, points);','LesPlusViteRendus(libres, Enumerable.Reverse(points).ToList());'),
('M25 R297 ne reporte plus les marqueurs sur le cercle',Q,'if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur && !frappee)','if (false)'),
('M26 R297 reporte aussi apres la frappe',Q,'if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur && !frappee)','if (Lot63.ChaqueAppelDuCoupFrancASonMarqueur)'),
('M27 le cercle est a 8 m',D,'return (bx + LoisDuJeu.DistanceATenir * ex, by + LoisDuJeu.DistanceATenir * ey);','return (bx + 8.0 * ex, by + 8.0 * ey);'),
('M28 le report prend aussi les points a 9,15 m ou plus',D,'if (d >= LoisDuJeu.DistanceATenir) return (x, y);','if (d >= 20.0) return (x, y);'),
('M29 le report pousse vers le ballon',D,'double ex = d > 1e-9 ? (x - bx) / d : sens, ey = d > 1e-9 ? (y - by) / d : 0.0;','double ex = d > 1e-9 ? (bx - x) / d : sens, ey = d > 1e-9 ? (by - y) / d : 0.0;'),
('M30 le report confondu pousse contre l attaque',D,'(x - bx) / d : sens, ey','(x - bx) / d : -sens, ey'),
('M31 le report confondu pousse en y',D,'(y - by) / d : 0.0;','(y - by) / d : 1.0;'),
('M32 le report du ballon se lit au point de remise et non a la photo',Q,'HorsDuRondDuBallon(photo.Ballon.X, photo.Ballon.Y, mx, my, sens)','HorsDuRondDuBallon(0.0, 0.0, mx, my, sens)'),
]
for nom,f,a,b in M:
    if len(sys.argv)>1 and nom.split()[0] not in sys.argv[1:]: continue
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot63&FullyQualifiedName!~InterrupteurMatchs"],cwd=R,capture_output=True,text=True,timeout=900)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

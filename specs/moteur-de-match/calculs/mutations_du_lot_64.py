"""Lot 64 : les mutations de Decision/LeLot64.cs, de Decision/Lot15.cs et de Physique/Lot15.cs (LISEZMOI du lot 64, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_64.py [M1 M2 ...]
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 64 (dotnet test, jamais deux en parallèle ; le test des empreintes de match, long, est exclu : il ne lit pas ces lignes), puis RESTAURE le fichier.
"""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
D=R+"src/Match.Agents.Decision/LeLot64.cs"
Q=R+"src/Match.Agents.Decision/Lot15.cs"
F=R+"src/Match.Agents.Physique/Lot15.cs"
G=R+"src/Match.Agents.Physique/LeLot64.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot64-orig-%d.cs"%os.getpid())
M=[
('M1 la regle ignore son interrupteur',D,'if (!Lot64.LesAppelsDuCoupFrancSeTiennentDerriereLeCercleDuMur) return profondeurDeLaLigne;','if (false) return profondeurDeLaLigne;'),
('M2 le cercle oublie le marqueur',D,'double rayon = LoisDuJeu.DistanceATenir + MarquageCoteBut;','double rayon = LoisDuJeu.DistanceATenir;'),
('M3 le cercle est trop large',D,'double rayon = LoisDuJeu.DistanceATenir + MarquageCoteBut;','double rayon = LoisDuJeu.DistanceATenir + 2.0 * MarquageCoteBut;'),
('M4 le point est cote ballon et non cote but',D,'double d = dBallon - Maths.Racine(rayon * rayon - dv * dv);','double d = dBallon + Maths.Racine(rayon * rayon - dv * dv);'),
('M5 la largeur est oubliee',D,'Maths.Racine(rayon * rayon - dv * dv)','rayon'),
('M6 le plancher est oublie',D,'return d < LoisDuJeu.SurfaceDeBut ? LoisDuJeu.SurfaceDeBut : d;','return d;'),
('M7 le plancher est un plafond',D,'return d < LoisDuJeu.SurfaceDeBut ? LoisDuJeu.SurfaceDeBut : d;','return d > LoisDuJeu.SurfaceDeBut ? LoisDuJeu.SurfaceDeBut : d;'),
('M8 la contrainte s applique aussi a 10,15 m de largeur',D,'if (Maths.Absolu(dv) >= rayon) return double.PositiveInfinity;','if (Maths.Absolu(dv) > rayon) return double.PositiveInfinity;'),
('M9 la contrainte s arrete plus tot',D,'if (Maths.Absolu(dv) >= rayon) return double.PositiveInfinity;','if (Maths.Absolu(dv) >= rayon - 1.0) return double.PositiveInfinity;'),
('M10 la ligne defensive est oubliee',D,'return d < profondeurDeLaLigne ? d : profondeurDeLaLigne;','return d;'),
('M11 le cercle est oublie',D,'return d < profondeurDeLaLigne ? d : profondeurDeLaLigne;','return profondeurDeLaLigne;'),
('M12 la plus grande des deux profondeurs',D,'return d < profondeurDeLaLigne ? d : profondeurDeLaLigne;','return d > profondeurDeLaLigne ? d : profondeurDeLaLigne;'),
('M13 le ballon est lu sans son sens',D,'double d = DepartDerriereLeCercle(_longueur - U(sens, bx), V(sens, by), v);','double d = DepartDerriereLeCercle(_longueur - U(1, bx), V(1, by), v);'),
('M14 la largeur du ballon est oubliee',D,'double d = DepartDerriereLeCercle(_longueur - U(sens, bx), V(sens, by), v);','double d = DepartDerriereLeCercle(_longueur - U(sens, bx), 0.0, v);'),
('M15 la pose du plan oublie la regle',Q,'Terrain(sens, ProfondeurDeDepartDeLAppel(sens, r.X, r.Y, v, d), v)','Terrain(sens, d, v)'),
('M16 le pas oublie la regle',Q,'X(sens, _longueur - ProfondeurDeDepartDeLAppel(sens, photo.Ballon.X, photo.Ballon.Y, V(sens, place.Y), profondeur))','X(sens, _longueur - profondeur)'),
('M17 le pas lit le ballon en (0 ; 0)',Q,'ProfondeurDeDepartDeLAppel(sens, photo.Ballon.X, photo.Ballon.Y, V(sens, place.Y), profondeur)','ProfondeurDeDepartDeLAppel(sens, 0.0, 0.0, V(sens, place.Y), profondeur)'),
('M18 le pas lit la largeur a zero',Q,'ProfondeurDeDepartDeLAppel(sens, photo.Ballon.X, photo.Ballon.Y, V(sens, place.Y), profondeur)','ProfondeurDeDepartDeLAppel(sens, photo.Ballon.X, photo.Ballon.Y, 0.0, profondeur)'),
('M19 la pose lit la largeur a zero',Q,'ProfondeurDeDepartDeLAppel(sens, r.X, r.Y, v, d)','ProfondeurDeDepartDeLAppel(sens, r.X, r.Y, 0.0, d)'),
('M20 R299 ignore son interrupteur',G,'regleAllumee && sorteDeRemise','true && sorteDeRemise'),
('M21 R299 attend aussi au corner',G,'regleAllumee && sorteDeRemise == SortesDeRemise.CoupFranc && distanceALaCible','regleAllumee && distanceALaCible'),
('M22 la tolerance du marqueur est triplee',G,'distanceALaCible > ToleranceDePlaceMobile;','distanceALaCible > 3.0 * ToleranceDePlaceMobile;'),
('M23 le marqueur retient la frappe quand il est a sa cible',G,'distanceALaCible > ToleranceDePlaceMobile;','distanceALaCible < ToleranceDePlaceMobile;'),
('M24 la tolerance est exclue',G,'distanceALaCible > ToleranceDePlaceMobile;','distanceALaCible >= ToleranceDePlaceMobile;'),
('M25 le marqueur est de nouveau exempte',F,'if (LeMarqueurRetientLaFrappe(','if (false && LeMarqueurRetientLaFrappe('),
('M26 le marqueur ne retient rien',F,'CibleY))) permise = false;','CibleY))) permise = true;'),
('M27 le marqueur doit etre a sa place exacte',F,'permise = false;\n                    continue;\n                }\n                if (place.Role == PlanDeRemise.RoleAppel && Decide','permise = false;\n                }\n                if (place.Role == PlanDeRemise.RoleAppel && Decide'),
]
for nom,f,a,b in M:
    if len(sys.argv)>1 and nom.split()[0] not in sys.argv[1:]: continue
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot64&FullyQualifiedName!~InterrupteurMatchs","--nologo"],cwd=R,capture_output=True,text=True,timeout=900)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

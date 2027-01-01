"""Lot 62 : les mutations de LeLot62.cs, LeDuelPrevu.cs et NotesDuPorteurEnFichier.cs (LISEZMOI du lot 62, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_62.py [M5 M9 ...] (sans argument : toutes).
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 62 (dotnet test, jamais deux en parallèle ; le test des empreintes de match, long, est exclu : il ne lit pas ces lignes), puis RESTAURE le fichier. Résultat de chaque ligne : « Passed! » (le mutant SURVIT : un test manque) ou « Failed! » (le mutant est tué).
"""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
L=R+"src/Match.Agents.Decision/LeLot62.cs"
D=R+"src/Match.Agents.Decision/LeDuelPrevu.cs"
N=R+"src/Commande/NotesDuPorteurEnFichier.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot62-orig-%d.cs"%os.getpid())
M=[
('M1 R294 ignore son interrupteur',L,'if (Lot62.LeDuelNeJugeQueLEngagement && (int)_p.Periode < fenetre) fenetre = (int)_p.Periode;','if ((int)_p.Periode < fenetre) fenetre = (int)_p.Periode;'),
('M2 R294 retient aussi le pas qui suit la periode',L,'fenetre = (int)_p.Periode;','fenetre = (int)_p.Periode + 1;'),
('M3 R294 ecarte le dernier pas de la periode',L,'fenetre = (int)_p.Periode;','fenetre = (int)_p.Periode - 1;'),
('M4 R294 lit 5 pas en dur (decision.periode non lu)',L,'fenetre = (int)_p.Periode;','fenetre = 5;'),
('M5 R295 ignore son interrupteur',L,'if (Lot62.LeDuelJugeLaDureeJusquaD)\n        {','if (true)\n        {'),
('M6 R295 retient un pas de trop',L,'if (jusquaD < fenetre) fenetre = jusquaD;','if (jusquaD + 1 < fenetre) fenetre = jusquaD + 1;'),
('M7 R295 ecarte le pas ou il arrive',L,'if (jusquaD < fenetre) fenetre = jusquaD;','if (jusquaD - 1 < fenetre) fenetre = jusquaD - 1;'),
('M8 les deux regles prennent la plus grande fenetre',L,'if (jusquaD < fenetre) fenetre = jusquaD;','if (jusquaD > fenetre) fenetre = jusquaD;'),
('M9 le pas jusqu a D est calcule en freinant',L,'PartAccelerationDeConduite, true, cibleX, cibleY, 1.0, true,','PartAccelerationDeConduite, true, cibleX, cibleY, 1.0, false,'),
('M10 le pas jusqu a D demande le double de la distance',L,'if (parcouru * (1.0 + PasDuJoueur.MargeDeCalcul) >= restait) return j;','if (parcouru * (1.0 + PasDuJoueur.MargeDeCalcul) >= restait * 2.0) return j;'),
('M11 le pas jusqu a D compte un pas de trop',L,'if (parcouru * (1.0 + PasDuJoueur.MargeDeCalcul) >= restait) return j;','if (parcouru * (1.0 + PasDuJoueur.MargeDeCalcul) >= restait) return j + 1;'),
('M12 le pas jusqu a D sans la part d acceleration de conduite',L,'_d.PartDemarrage, PartAccelerationDeConduite, true, cibleX, cibleY, 1.0, true,','_d.PartDemarrage, 1.0, true, cibleX, cibleY, 1.0, true,'),
('M13 le pas jusqu a D ignore la vitesse du porteur',L,'double x = porteur.X, y = porteur.Y, vx = porteur.Vx, vy = porteur.Vy;','double x = porteur.X, y = porteur.Y, vx = 0.0, vy = 0.0;'),
('M14 la fenetre sert aussi l attente',D,'if (conduite && Lot62.UneRegleAllumee)','if (Lot62.UneRegleAllumee)'),
('M15 le tacle hors fenetre est retenu quand meme',D,'if (tacle != null && !(j > fenetre && horsFenetre != null))','if (tacle != null)'),
('M16 le tacle ecarte n est pas garde pour les notes',D,'if (j > fenetre) horsFenetre = (j, pdef, pdef * (1.0 - pfaute));','if (j > fenetre) { }'),
('M17 le dernier tacle ecarte remplace le premier',D,'if (tacle != null && !(j > fenetre && horsFenetre != null))','if (tacle != null)\n                    horsFenetre = null;\n                if (tacle != null && !(j > fenetre && horsFenetre != null))'),
('M18 le tacle ecarte garde la perte du tacle retenu (perte 0)',D,'if (j > fenetre) horsFenetre = (j, pdef, pdef * (1.0 - pfaute));','if (j > fenetre) horsFenetre = (j, pdef, 0.0);'),
('M19 le tacle ecarte perd son pas',D,'if (j > fenetre) horsFenetre = (j, pdef, pdef * (1.0 - pfaute));','if (j > fenetre) horsFenetre = (fenetre, pdef, pdef * (1.0 - pfaute));'),
('M20 le tacle ecarte est oublie quand un corps arrete la conduite',D,'return AvecLeTacleHorsFenetre(new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = arretePar, ArretAuPas = j }, horsFenetre);','return new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = arretePar, ArretAuPas = j };'),
('M21 le tacle ecarte est oublie a la fin de la prevision',D,'return AvecLeTacleHorsFenetre(new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = chocPar, ArretAuPas = chocAuPas }, horsFenetre);','return new DuelPrevu(null, numeroDeD, null, 0.0) { ArretPar = chocPar, ArretAuPas = chocAuPas };'),
('M22 les notes n ecrivent pas le tacle ecarte',N,'if (duel.LongTacleAuPas is int longPas)','if (duel.LongTacleAuPas is int longPas && false)'),
('M23 les notes ecrivent toujours les champs long',N,'if (duel.LongTacleAuPas is int longPas)','int longPas = duel.LongTacleAuPas ?? 0;\n                    if (duel.CommeLeMoteur)'),
('M24 les notes confondent la perte et la chance',N,'.Append(",\\"long_perte\\":").Append(Nombre(duel.LongPerte, 4));','.Append(",\\"long_perte\\":").Append(Nombre(duel.LongPdef, 4));'),
]
for nom,f,a,b in M:
    if len(sys.argv)>1 and nom.split()[0] not in sys.argv[1:]: continue
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot62&FullyQualifiedName!~InterrupteurMatchs"],cwd=R,capture_output=True,text=True,timeout=900)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

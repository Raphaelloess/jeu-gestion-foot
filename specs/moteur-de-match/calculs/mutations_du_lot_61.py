"""Lot 61 : les mutations de LeLot61.cs, ValeurDuJeu.cs et NotesDuPorteur.cs (LISEZMOI du lot 61, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_61.py [M5 M9 ...] (sans argument : toutes)
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 61 (dotnet test, jamais deux en parallèle ; le test des empreintes de match, long, est exclu : il ne lit pas ces lignes), puis RESTAURE le fichier. Résultat de chaque ligne : « Failed » = mutant tué, « Passed » = mutant survivant.
"""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
L=R+"src/Match.Agents.Decision/LeLot61.cs"
V=R+"src/Match.Agents.Decision/ValeurDuJeu.cs"
N=R+"src/Match.Agents.Decision/NotesDuPorteur.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot61-orig-%d.cs"%os.getpid())
M=[
('M1 R292 ignore son interrupteur',L,'if (!Lot61.LePorteurQueRienNePresseAvance || retenue == null || retenue.Option != OptionTemporisation) return null;','if (retenue == null || retenue.Option != OptionTemporisation) return null;'),
("M2 R292 remplace toute option retenue, pas seulement l'attente",L,'if (!Lot61.LePorteurQueRienNePresseAvance || retenue == null || retenue.Option != OptionTemporisation) return null;','if (!Lot61.LePorteurQueRienNePresseAvance || retenue == null) return null;'),
('M3 R292 sans la protection du ballon',L,'if (LeBallonEstACouvrir(s) || UnCoequipierSOffre(s)) return null;','if (UnCoequipierSOffre(s)) return null;'),
("M4 R292 sans l'appel du coequipier",L,'if (LeBallonEstACouvrir(s) || UnCoequipierSOffre(s)) return null;','if (LeBallonEstACouvrir(s)) return null;'),
('M5 R292 sans le seuil de reussite',L,'if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;','if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile)) continue;'),
('M6 R292 prend la premiere conduite sure',L,'if (conduite == null || o.Note > conduite.Note) conduite = o;','if (conduite == null) conduite = o;'),
('M7 R292 prend la conduite la moins bien notee',L,'if (conduite == null || o.Note > conduite.Note) conduite = o;','if (conduite == null || o.Note < conduite.Note) conduite = o;'),
('M8 R292 accepte toute option sure, pas seulement une conduite',L,'if (!(o.Option is OptionConduiteBut or OptionConduiteDroite or OptionConduiteGauche or OptionConduiteAile) || !(o.Reussite >= _passeSurePari)) continue;','if (!(o.Reussite >= _passeSurePari)) continue;'),
('M9 le gardien adverse compte dans la protection',L,'if (!gardien && Distance(au, av, s.U, s.V) < _protectionRayon) return true;','if (Distance(au, av, s.U, s.V) < _protectionRayon) return true;'),
("M10 la distance de protection comptee a l'envers",L,'if (!gardien && Distance(au, av, s.U, s.V) < _protectionRayon) return true;','if (!gardien && Distance(au, av, s.U, s.V) > _protectionRayon) return true;'),
('M11 un coequipier derriere le porteur fait un appel',L,'if (j.EstGardien || !(ju > s.U)) continue;','if (j.EstGardien) continue;'),
("M12 le gardien de l'equipe fait un appel",L,'if (j.EstGardien || !(ju > s.U)) continue;','if (!(ju > s.U)) continue;'),
('M13 un coequipier trop loin fait un appel',L,'if (Distance(ju, jv, s.U, s.V) > _passeSureLongueurMax) continue;',''),
('M14 un coequipier lent fait un appel',L,'if (!(s.Sens * j.Vx >= _elanVitesseMin)) continue;',''),
("M15 la vitesse de l'appel sans le sens de l'attaque",L,'if (!(s.Sens * j.Vx >= _elanVitesseMin)) continue;','if (!(j.Vx >= _elanVitesseMin)) continue;'),
('M16 un coequipier marque fait un appel',L,'if (plusProche == null || plusProche.Value >= _occasionDemarqueMin) return true;','return true;'),
("M17 le marquage juge a l'envers",L,'if (plusProche == null || plusProche.Value >= _occasionDemarqueMin) return true;','if (plusProche == null || plusProche.Value < _occasionDemarqueMin) return true;'),
('M18 R293 ignore son interrupteur (toujours allumee)',L,'!Lot61.LAttenteSertAProteger || LeBallonEstACouvrir(s) || UnCoequipierSOffre(s);','LeBallonEstACouvrir(s) || UnCoequipierSOffre(s);'),
('M19 R293 ne retire jamais N*',V,'ValeurDuJeu.AttendLeDemarquage && LAttenteSeJustifie(s) &&','ValeurDuJeu.AttendLeDemarquage &&'),
('M20 R293 sans la protection (N* perdu contre un adversaire proche)',L,'!Lot61.LAttenteSertAProteger || LeBallonEstACouvrir(s) || UnCoequipierSOffre(s);','!Lot61.LAttenteSertAProteger || UnCoequipierSOffre(s);'),
("M21 R293 sans l'appel (N* perdu pour un coequipier qui s'offre)",L,'!Lot61.LAttenteSertAProteger || LeBallonEstACouvrir(s) || UnCoequipierSOffre(s);','!Lot61.LAttenteSertAProteger || LeBallonEstACouvrir(s);'),
("M22 la regle n'est pas inscrite dans les notes",L,'if (option != null) _regleDuLot61 = regle;',''),
('M23 protection.rayon fixe a 2 m (non lu)',L,'_protectionRayon = reglages.Demander("protection.rayon");','_protectionRayon = reglages.Demander("protection.rayon") * 0.0 + 2.0;'),
('M24 protection.rayon negatif accepte',L,'if (!(_protectionRayon >= 0.0))','if (!(_protectionRayon >= -5.0))'),
('M25 R292 agit aussi quand un tir de loin est decide',N,'deborde = tirDeRepli || tirDeLoin ? deborde : EnRegle61("r292"','deborde = EnRegle61("r292"'),
("M26 R292 ne retient pas la conduite d'aile",L,'OptionConduiteGauche or OptionConduiteAile)','OptionConduiteGauche)'),
]
for nom,f,a,b in M:
    if len(sys.argv)>1 and nom.split()[0] not in sys.argv[1:]: continue
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot61&FullyQualifiedName!~InterrupteurMatchs"],cwd=R,capture_output=True,text=True,timeout=900)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

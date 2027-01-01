"""Lot 60 : les mutations de LeLot60.cs et LeBallonJoue.cs (LISEZMOI du lot 60, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_60.py
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 60 (dotnet test, jamais deux en parallèle), puis RESTAURE le fichier. Résultat de chaque ligne : « Failed » = mutant tué, « Passed » = mutant survivant."""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
L=R+"src/Match.Agents.Physique/LeLot60.cs"
B=R+"src/Match.Agents.Physique/LeBallonJoue.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot60-orig-%d.cs"%os.getpid())
M=[
("M1 R290 sans l'exclusion du gardien",L,"if (!Lot60.LAttenteEnCourseNeSArretePas || porteur.EstGardien) return null;","if (!Lot60.LAttenteEnCourseNeSArretePas) return null;"),
("M2 R290 sans la vitesse minimale (le trot)",L,"if (!(w > 0.0 && w >= _attenteTrot * (1.0 - MargeDeCalcul) && maximale > 0.0)) return null;","if (!(w > 0.0 && maximale > 0.0)) return null;"),
("M3 R290 sans la protection du ballon",L,"if (UnAdversaireDeChampAMoinsDe(photo, vu, _attenteProtection)) return null;","if (false) return null;"),
("M4 R290 allure toujours 1",L,"double allure = _attenteTrot < maximale ? _attenteTrot / maximale : 1.0;","double allure = 1.0;"),
("M5 R290 avec freinage vers son cap",L,"allure, \"temporisation\", SansFreinage: true)","allure, \"temporisation\", SansFreinage: false)"),
("M6 R290 vise derriere lui",L,"vu.X + _conduiteDistance * porteur.Vx / w, vu.Y + _conduiteDistance * porteur.Vy / w","vu.X - _conduiteDistance * porteur.Vx / w, vu.Y - _conduiteDistance * porteur.Vy / w"),
("M7 R290 ignore son interrupteur",L,"if (!Lot60.LAttenteEnCourseNeSArretePas || porteur.EstGardien) return null;","if (porteur.EstGardien) return null;"),
("M8 R291 ignore son interrupteur",L,"Lot60.LePorteurLibreCourtAVitesseReelle && !UnAdversaireDeChampAMoinsDe(photo, vu, _courseLibreRayon);","!UnAdversaireDeChampAMoinsDe(photo, vu, _courseLibreRayon);"),
("M9 R291 toujours libre",L,"Lot60.LePorteurLibreCourtAVitesseReelle && !UnAdversaireDeChampAMoinsDe(photo, vu, _courseLibreRayon);","Lot60.LePorteurLibreCourtAVitesseReelle;"),
("M10 R291 le plafond ne monte jamais",L,"libre && _courseBallonPartVitesse > PartVitesseEnConduite ? _courseBallonPartVitesse : PartVitesseEnConduite;","PartVitesseEnConduite;"),
("M11 R291 le plafond baisse si le reglage est plus bas",L,"libre && _courseBallonPartVitesse > PartVitesseEnConduite ? _courseBallonPartVitesse : PartVitesseEnConduite;","libre ? _courseBallonPartVitesse : PartVitesseEnConduite;"),
("M12 R291 avec freinage vers D",B,"SansFreinage: ConduiteSansFreinage || libre)","SansFreinage: ConduiteSansFreinage)"),
("M13 un adversaire de la meme equipe compte",L,"if (autre.Equipe == vu.Equipe || autre.EstGardien) continue;","if (autre.EstGardien) continue;"),
("M14 le gardien adverse compte",L,"if (autre.Equipe == vu.Equipe || autre.EstGardien) continue;","if (autre.Equipe == vu.Equipe) continue;"),
("M15 R290 jamais appelee dans la temporisation",B,"LeControleSansFreiner(photo, porteur, vu) ?? LAttenteEnCourse(photo, porteur, vu) ?? new Deplacement","LeControleSansFreiner(photo, porteur, vu) ?? new Deplacement"),
("M17 R290 sans la marge de calcul (le trot atteint à un dernier chiffre près lâche le porteur)",L,"w >= _attenteTrot * (1.0 - MargeDeCalcul)","w >= _attenteTrot"),
("M18 R290 avec une marge de la moitié du trot",L,"w >= _attenteTrot * (1.0 - MargeDeCalcul)","w >= _attenteTrot * 0.5"),
("M16 distance de protection comptee a l'envers",L,"if (dx * dx + dy * dy < rayon * rayon) return true;","if (dx * dx + dy * dy > rayon * rayon) return true;"),
]
for nom,f,a,b in M:
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot60.R29|FullyQualifiedName~TestsDuLot60.Chaque|FullyQualifiedName~TestsDuLot60.Valeur"],cwd=R,capture_output=True,text=True)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

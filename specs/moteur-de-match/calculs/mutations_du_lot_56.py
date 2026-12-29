"""Lot 56 : les treize mutations de LeLot56.cs et LeBallonJoue.cs (README du lot 56, « Mutations »). Lancer depuis la racine du dépôt : python3 -I specs/moteur-de-match/calculs/mutations_du_lot_56.py
Chaque mutation remplace un texte exact, lance les tests ciblés du lot 56 (dotnet test, jamais deux en parallèle), puis RESTAURE le fichier. Résultat de chaque ligne : « Failed » = mutant tué, « Passed » = mutant survivant."""
import os, subprocess, shutil, sys, tempfile
R=os.path.join(os.getcwd(),"jeu")+"/"
L=R+"src/Match.Agents.Physique/LeLot56.cs"
B=R+"src/Match.Agents.Physique/LeBallonJoue.cs"
SAUVE=os.path.join(tempfile.gettempdir(),"lot56-orig-%d.cs"%os.getpid())
M=[
("M1 R282 sans la vitesse minimale",L,"if (!(w > 0.0 && w >= _receptionVitesseMin && maximale > 0.0)) return null;","if (!(w > 0.0 && maximale > 0.0)) return null;"),
("M2 R282 sans fenetre",L,"ecoules >= _receptionDelai) return null;","ecoules >= 1000) return null;"),
("M3 R282 avec freinage",L,"allure, \"temporisation\", SansFreinage: true)","allure, \"temporisation\", SansFreinage: false)"),
("M4 R283 a tout pas",L,"ecoules != _receptionDelai) return false;","ecoules < 0) return false;"),
("M5 R283 tourne du mauvais cote",L,"double s = sin >= 0.0 ? sinMax : -sinMax;","double s = sin >= 0.0 ? -sinMax : sinMax;"),
("M6 R283 sans perte de vitesse",L,"double part = 1.0 - (1.0 - partGardee) * (1.0 - cosTourne) / (1.0 - cosMax);","double part = 1.0;"),
("M7 R283 appelee meme en conduite deja commencee",B,"if (_conduite == null || !ReferenceEquals(_conduite.Porteur, porteur)) OrienterLaReprise(photo, porteur, dx, dy);","OrienterLaReprise(photo, porteur, dx, dy);"),
("M8 R283 sans la vitesse minimale",L,"if (!(w > 0.0 && w >= _receptionVitesseMin)) return false;","if (!(w > 0.0)) return false;"),
("M9 R282 ignore son interrupteur",L,"if (!Lot56.LeReceveurLanceGardeSaVitesse) return null;","if (false) return null;"),
("M10 R283 ignore son interrupteur",L,"if (!Lot56.LaReprisePartDejaVersLAvant) return false;","if (false) return false;"),
("M11 R282 allure toujours 1",L,"double allure = w < maximale ? w / maximale : 1.0;","double allure = 1.0;"),
("M12 R283 toujours l'angle maximal",L,"if (cos >= cosMax)","if (cos > 2.0)"),
("M13 R282 hors gardien retire",L,"!porteur.EstGardien && photo.Obtention is ObtentionVue obtention","photo.Obtention is ObtentionVue obtention"),
]
for nom,f,a,b in M:
    s=open(f,encoding="utf-8").read()
    assert s.count(a)==1,(nom,s.count(a))
    shutil.copy(f,SAUVE)
    open(f,"w",encoding="utf-8").write(s.replace(a,b))
    try:
        r=subprocess.run(["dotnet","test","tests/Tests.csproj","-c","Release","--filter","FullyQualifiedName~TestsDuLot56.R2|FullyQualifiedName~TestsDuLot56.Chaque|FullyQualifiedName~TestsDuLot56.Cles"],cwd=R,capture_output=True,text=True)
        out=r.stdout
        fin=[l for l in out.splitlines() if l.startswith("Failed!") or l.startswith("Passed!")]
        print(nom,"->",fin[-1] if fin else out[-300:],flush=True)
    finally:
        shutil.copy(SAUVE,f)
if os.path.exists(SAUVE): os.remove(SAUVE)

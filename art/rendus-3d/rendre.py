"""Rend toutes les images de lieux et les passe dans post.py. Usage : /tmp/bv/bin/python rendre.py [brouillon]  (long : ~5 min par image)
Sortie : ../../maquette/lieux/images/<lieu>__<moment>__<meteo>__<ambiance>.jpg"""
import subprocess, sys, os
B=os.path.dirname(os.path.abspath(__file__)); OUT=os.path.join(B,"..","..","maquette","lieux","images"); os.makedirs(OUT,exist_ok=True)
IMAGES=[("bureau","matin","couvert","defaite"),("bureau","matin","degage","neutre"),
 ("terrain","matin","couvert","neutre"),("terrain","apresmidi","degage","neutre"),("terrain","apresmidi","pluie","neutre"),
 ("vestiaire-casiers","matin","couvert","neutre"),("vestiaire-causerie","apresmidi","degage","neutre"),
 ("cellule","matin","couvert","neutre"),("banc","apresmidi","degage","neutre"),("banc","apresmidi","pluie","neutre")]
brouillon=["brouillon"] if "brouillon" in sys.argv else []
for lieu,mo,me,am in IMAGES:
    nom=f"{lieu}__{mo}__{me}__{am}"; png=f"/tmp/rend/f_{nom}.png"; jpg=os.path.join(OUT,nom+".jpg")
    if os.path.exists(jpg): continue
    script="bureau2.py" if lieu=="bureau" else "lieux.py"
    args=[sys.executable,os.path.join(B,"scenes",script)]+([lieu] if lieu!="bureau" else [])+[mo,me,am,png]+brouillon
    subprocess.run(args,check=True,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
    subprocess.run(["python3",os.path.join(B,"post.py"),png,jpg],check=True); print("ok",nom,flush=True)

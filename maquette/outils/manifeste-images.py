"""Écrit donnees/lieux-images.js : la liste des rendus présents dans lieux/images/ (évite les erreurs 404 en ouvrant en local)."""
import os, json
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
f=sorted(x for x in os.listdir(f"{R}/lieux/images") if x.endswith(".jpg")) if os.path.isdir(f"{R}/lieux/images") else []
open(f"{R}/donnees/lieux-images.js","w").write("/* Généré par outils/manifeste-images.py : rendus 3D précalculés disponibles. */\nJG.donnees.lieuxImages = "+json.dumps(f,indent=1)+";\n")
print(len(f),"images")

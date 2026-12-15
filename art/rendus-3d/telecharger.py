"""Télécharge les ressources Poly Haven (CC0) utilisées par les rendus et note leur source dans SOURCES.csv.
Usage : python3 telecharger.py   (réseau requis ; espacer les appels, l'API est limitée)"""
import json, os, time, urllib.request, csv
API="https://api.polyhaven.com"
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),"ressources")
TEX={"wood_table_worn":"bureau","brown_leather":"sous-main","beige_wall_001":"mur","brushed_concrete":"béton","grass_ground":"herbe","aerial_mud_1":"terre","metal_plate":"métal"}
HDR={"abandoned_waterworks":"ciel couvert","abandoned_pathway":"ciel dégagé"}
def get(u):
    with urllib.request.urlopen(urllib.request.Request(u,headers={"User-Agent":"maquette-rendus"}),timeout=60) as r: return r.read()
rows=[]
for n,usage in TEX.items():
    info=json.loads(get(f"{API}/info/{n}")); files=json.loads(get(f"{API}/files/{n}"))
    for m in ("Diffuse","Rough","nor_gl"):
        try: u=files[m]["1k"]["jpg"]["url"]
        except KeyError: continue
        p=os.path.join(D,f"{n}_{m}.jpg")
        if not os.path.exists(p): open(p,"wb").write(get(u)); time.sleep(1)
    rows.append((n,"texture",usage,", ".join(info.get("authors",{}).keys()),f"https://polyhaven.com/a/{n}","CC0"))
for n,usage in HDR.items():
    info=json.loads(get(f"{API}/info/{n}")); files=json.loads(get(f"{API}/files/{n}"))
    u=files["hdri"]["1k"]["hdr"]["url"]; p=os.path.join(D,f"{n}_1k.hdr")
    if not os.path.exists(p): open(p,"wb").write(get(u)); time.sleep(1)
    rows.append((n,"hdri",usage,", ".join(info.get("authors",{}).keys()),f"https://polyhaven.com/a/{n}","CC0"))
with open(os.path.join(os.path.dirname(D),"SOURCES.csv"),"w",newline="") as f:
    w=csv.writer(f); w.writerow(["ressource","type","usage","auteur","url","licence"]); w.writerows(rows)
print(len(rows),"ressources")

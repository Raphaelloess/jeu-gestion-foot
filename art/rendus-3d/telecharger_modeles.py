"""Télécharge des MODÈLES 3D Poly Haven (CC0) en glTF 1k, ajoute leur source à SOURCES.csv. Usage : python3 telecharger_modeles.py id1 id2 ..."""
import json, os, sys, time, urllib.request, csv
API="https://api.polyhaven.com"; B=os.path.dirname(os.path.abspath(__file__)); D=os.path.join(B,"ressources","modeles")
def get(u):
    with urllib.request.urlopen(urllib.request.Request(u,headers={"User-Agent":"maquette-rendus"}),timeout=90) as r: return r.read()
ids=sys.argv[1:]; rows=[]
for n in ids:
    try:
        info=json.loads(get(f"{API}/info/{n}")); f=json.loads(get(f"{API}/files/{n}"))["gltf"]["1k"]["gltf"]
    except Exception as e: print("échec",n,e); continue
    d=os.path.join(D,n); os.makedirs(d,exist_ok=True)
    open(os.path.join(d,f"{n}.gltf"),"wb").write(get(f["url"]))
    for rel,v in f.get("include",{}).items():
        p=os.path.join(d,rel); os.makedirs(os.path.dirname(p),exist_ok=True)
        if not os.path.exists(p): open(p,"wb").write(get(v["url"])); time.sleep(0.3)
    rows.append((n,"modèle","3D",", ".join(info.get("authors",{}).keys()),f"https://polyhaven.com/a/{n}","CC0")); print("ok",n)
p=os.path.join(B,"SOURCES.csv"); have=set(l.split(",")[0] for l in open(p)) if os.path.exists(p) else set()
with open(p,"a",newline="") as fh:
    w=csv.writer(fh); [w.writerow(r) for r in rows if r[0] not in have]

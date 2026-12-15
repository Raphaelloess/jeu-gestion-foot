"""Bureau du manager avec vrais modèles. Usage : python scenes/bureau2.py <moment> <meteo> <ambiance> <sortie.png> [brouillon]"""
import sys, os, math, random
sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from commun import *
moment,meteo,amb,sortie=sys.argv[1:5]; brouillon=len(sys.argv)>5
random.seed(7); reset()
froid=(0.86,0.93,1.0) if amb=="defaite" else (1,1,1)
ciel(CIEL[meteo],moment,rot_z=200,force={"couvert":0.9,"degage":1.1,"pluie":0.6}[meteo]*(0.8 if amb=="defaite" else 1),tint=froid)
mur=mat("mur","beige_wall_001",scale=0.5,tint=(0.62,0.66,0.62),bump=0.3)
bet=mat("sol","brushed_concrete",scale=0.6,tint=(0.7,0.72,0.7))
bois=mat("bois","wood_table_worn",scale=0.8,tint=(0.8,0.7,0.62))
cuir=mat("cuir","brown_leather",scale=1.2,tint=(0.32,0.5,0.34))   # sous-main vert foncé
carton=mat("carton",color=(0.62,0.48,0.27),rough=0.9,wear=0.4)
papier=mat("papier",color=(0.86,0.83,0.74),rough=0.9)
blanc=mat("faience",color=(0.78,0.76,0.7),rough=0.35,wear=0.5)
metal=mat("metal",color=(0.42,0.44,0.43),rough=0.55,metal=0.8,wear=0.6)
peint=mat("peint",color=(0.34,0.38,0.34),rough=0.6,wear=0.6)
tissu=mat("tissu",color=(0.16,0.17,0.2),rough=0.95)
# pièce : mur du fond percé d'une fenêtre, murs latéraux, sol
y=3.0
box("mur_bas",(1.05,y,0.45),(1.0,0.15,0.9),mur,bevel=0)             # sous la fenêtre
box("mur_haut",(1.05,y,2.275),(1.0,0.15,1.05),mur,bevel=0)             # au-dessus (2.0 à 2.8)
box("mur_g",(-1.025,y,1.4),(3.15,0.15,2.8),mur,bevel=0); box("mur_d",(2.075,y,1.4),(1.05,0.15,2.8),mur,bevel=0)
box("mur_lat_g",(-2.6,1.2,1.4),(0.15,4.2,2.8),mur,bevel=0); box("mur_lat_d",(2.6,1.2,1.4),(0.15,4.2,2.8),mur,bevel=0)
box("sol",(0,1.2,-0.05),(5.4,4.4,0.1),bet,bevel=0)
box("plafond",(0,1.2,2.9),(5.4,4.4,0.1),mur,bevel=0)
# cadre de fenêtre (x 0.55..1.55, z 0.9..2.0, mur à y=3.0), traverse, appui, lames de store dont une cassée
for nom,loc,sz in [("cg",(0.55,y-0.09,1.325),(0.06,0.06,0.85)),("cd",(1.55,y-0.09,1.325),(0.06,0.06,0.85)),("ch",(1.05,y-0.09,1.75),(1.06,0.06,0.06)),("cb",(1.05,y-0.09,0.9),(1.06,0.06,0.06)),("tr",(1.05,y-0.09,1.325),(0.04,0.05,0.85))]:
    box(nom,loc,sz,peint,bevel=0.004)
box("appui",(1.05,y-0.2,0.88),(1.2,0.22,0.04),peint,bevel=0.004)
for i in range(7):
    rot=(0,0,0) if i!=3 else (0,0,-9)
    box(f"lame{i}",(1.05,y-0.14,1.72-i*0.026),(1.0,0.04,0.012),blanc,rot=rot,bevel=0.001)
# radiateur et chaussettes qui sèchent
rad=mat("rad",color=(0.7,0.7,0.66),rough=0.5,wear=0.5)
for i in range(11): box(f"ail{i}",(0.62+i*0.075,y-0.2,0.42),(0.05,0.08,0.52),rad,bevel=0.004)
box("tuyau",(1.05,y-0.2,0.7),(0.9,0.04,0.04),rad,bevel=0.004)
box("chaussette1",(0.9,y-0.27,0.74),(0.1,0.025,0.2),mat("ch1",color=(0.75,0.74,0.7),rough=0.95),rot=(0,0,6)); box("chaussette2",(1.12,y-0.27,0.73),(0.1,0.025,0.22),mat("ch2",color=(0.55,0.2,0.2),rough=0.95),rot=(0,0,-4))

# ---- vrais modèles Poly Haven (CC0), voir SOURCES.csv ----
H=0.79
importer("metal_office_desk",(0.05,0.62,0),rot=(0,0,180))
importer("wooden_bookshelf_worn",(-1.75,y-0.38,0),rot=(0,0,180))
importer("desk_lamp_arm_01",(-0.62,0.98,H),rot=(0,0,-35),hauteur=0.5)
importer("stationery_supplies",(-0.3,0.78,H),rot=(0,0,25),hauteur=0.14)
importer("vintage_stapler",(0.36,0.86,H),rot=(0,0,-18))
importer("binder_notebook",(0.58,0.9,H+0.075),rot=(0,0,8),echelle=0.5)
importer("clipboard",(0.82,0.47,H),rot=(0,0,14))
importer("alarm_clock_01",(0.0,0.98,H),rot=(0,0,12))
importer("office_notepads",(0.12,0.46,H),rot=(0,0,-4),echelle=0.28)
importer("dirty_football",(-0.95,2.2,0),rot=(0,0,30))
importer("cardboard_box_01",(1.75,1.9,0),rot=(0,0,-20))
importer("wall_clock",(-0.1,y-0.1,1.28),rot=(0,0,0))

# lambris vert au bas du mur du fond + liteau, fanion grenat encadré (objets du club), plinthe
lamb=mat("lambris","beige_wall_001",scale=0.6,tint=(0.30,0.46,0.34),bump=0.3)
box("lambris",(-1.3,y-0.09,0.55),(2.5,0.05,1.1),lamb,bevel=0.003); box("liteau",(-1.3,y-0.075,1.12),(2.5,0.05,0.04),bois,bevel=0.003)
box("plinthe",(0,y-0.08,0.06),(5.2,0.03,0.12),bois,bevel=0.003)
import bmesh
me=bpy.data.meshes.new("fanion"); me.from_pydata([(0,0,0),(0.36,0,0.1),(0,0,0.22)],[],[(0,1,2)]); fo=bpy.data.objects.new("fanion",me); bpy.context.collection.objects.link(fo)
fo.location=(-1.0,y-0.09,1.55); fo.rotation_euler=(math.radians(0),0,0); fo.data.materials.append(mat("fanion",color=(0.45,0.07,0.1),rough=0.9,wear=0.4))
box("baton",(-0.84,y-0.09,1.66),(0.5,0.012,0.012),bois,rot=(0,-14,0),bevel=0.001)
# calendrier au mur, page à moitié arrachée
plane("cal",(-0.38,y-0.07,1.3),(0.32,0.45),papier,rot=(90,0,1.5)); box("cal_haut",(-0.38,y-0.075,1.54),(0.34,0.01,0.03),metal)
plane("cal_page",(-0.34,y-0.08,1.2),(0.22,0.25),mat("cal2",color=(0.8,0.78,0.68),rough=0.9),rot=(90,0,-6))
# manteau sur patère (à droite de la fenêtre)
box("patere",(2.1,y-0.1,1.55),(0.04,0.1,0.04),metal); sphere("manteau",(2.1,y-0.24,1.2),0.22,tissu,scale=(0.9,0.55,2.0))
box("manche",(2.28,y-0.28,1.05),(0.1,0.1,0.45),tissu,rot=(0,0,12))
# bureau : plateau, sous-main pelé, tâche d'encre, mug, dossiers, lampe, pot à crayons
box("sous_main",(-0.15,0.35,0.7945),(0.78,0.5,0.008),cuir,rot=(0,0,1.2),bevel=0.002)
box("coin_pele",(0.2,0.12,0.7965),(0.1,0.07,0.003),mat("pele",color=(0.2,0.14,0.1),rough=0.7),rot=(0,0,12),bevel=0)
cyl("dessous",(0.88,0.46,0.7965),0.052,0.004,carton)
cyl("mug",(0.88,0.46,0.846),0.043,0.092,blanc); cyl("cafe",(0.88,0.46,0.887),0.037,0.002,mat("cafe",color=(0.07,0.04,0.025),rough=0.15))
box("anse",(0.935,0.46,0.82),(0.012,0.05,0.05),blanc,rot=(0,0,0),bevel=0.004)
cyl("tache",(0.97,0.36,0.7945),0.07,0.0015,mat("tachecafe",color=(0.2,0.12,0.06),rough=0.4),seg=16)
for i,(dx,dy,rz,cc) in enumerate([(0,0,6,(0.66,0.5,0.28)),(0.02,0.01,-9,(0.6,0.46,0.26)),(-0.03,0.0,15,(0.7,0.55,0.32))]):
    box(f"dossier{i}",(0.62+dx,0.88+dy,0.803+0.03*i+0.013),(0.31,0.23,0.026),mat(f"dos{i}",color=cc,rough=0.9,wear=0.5),rot=(0,0,rz),bevel=0.002)
box("elastique",(0.62,0.88,0.89),(0.012,0.24,0.004),mat("elas",color=(0.1,0.1,0.1),rough=0.8),rot=(0,0,6),bevel=0)
for i in range(4): box(f"trombone{i}",(random.uniform(0.0,0.4),random.uniform(0.55,0.75),0.799),(0.03,0.008,0.002),metal,rot=(0,0,random.uniform(0,180)),bevel=0)
for i,(px,py,rz) in enumerate([(0.1,0.52,-4),(0.2,0.6,3),(-0.35,0.62,8)]):
    box(f"feuille{i}",(px,py,0.799+0.001*i),(0.21,0.297,0.001),papier,rot=(0,0,rz),bevel=0)
cyl("cable",(0.0,0.2,0.788),0.004,0.7,mat("cab",color=(0.04,0.04,0.04),rough=0.6),rot=(0,90,20),seg=8,bevel=0)
bpy.ops.object.light_add(type='AREA',location=(0,-1.2,2.4)); F=bpy.context.object; F.name="remplissage"; F.data.size=3; F.data.energy=90; F.rotation_euler=(math.radians(55),0,0)  # remplissage d'ambiance, -3 EV
camera((-0.05,-0.1,1.22),(0.05,1.9,0.52),focale=28,shift_y=0.03,fstop=4.0,focus=1.6)
w,h,sm=(1280,720,40) if brouillon else (2560,1440,64)
rendre(sortie,w,h,sm)

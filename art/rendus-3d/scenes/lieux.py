"""Lieux de décor (hors bureau) : terrain, vestiaire-casiers, vestiaire-causerie, cellule, banc.
Usage : python scenes/lieux.py <lieu> <moment> <meteo> <ambiance> <sortie.png> [brouillon]"""
import sys, os, math, random
sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from commun import *
lieu,moment,meteo,amb,sortie=sys.argv[1:6]; brouillon=len(sys.argv)>6
random.seed(11); reset()
R=random.uniform
GRENAT=(0.42,0.07,0.1); ORANGE=(0.62,0.3,0.12)
def tex_herbe(nom,tint,mouille=False): return mat(nom,"grass_ground",scale=0.35,tint=tint,bump=0.5)
def lumiere_ciel(rz=200,k=1.0): ciel(CIEL[meteo],moment,rot_z=rz,force={"couvert":0.9,"degage":1.1,"pluie":0.3}[meteo]*k,tint=(0.85,0.92,1.0) if meteo=="pluie" else (1,1,1))
def remplissage(e=60,pos=(0,-1,2.5)):
    bpy.ops.object.light_add(type='AREA',location=pos); F=bpy.context.object; F.data.size=4; F.data.energy=e; F.rotation_euler=(math.radians(60),0,0)
def plot(x,y,col,tip=False):
    m=mat(f"plot{x:.1f}",color=col,rough=0.7,wear=0.6)
    if tip: cone("plot",(x,y,0.05),0.11,0.03,0.24,m,rot=(80,0,R(0,360)))
    else: cone("plot",(x,y,0.12),0.11,0.03,0.24,m,rot=(R(-4,4),R(-4,4),0)); box("socle",(x,y,0.006),(0.24,0.24,0.012),m,bevel=0.002)
def but(x,y,larg=7.32,haut=2.44,prof=2.0):
    b=mat("poteau",color=(0.82,0.82,0.78),rough=0.5,wear=0.8)
    cyl("pg",(x-larg/2,y,haut/2),0.06,haut,b,seg=16); cyl("pd",(x+larg/2,y,haut/2),0.06,haut,b,seg=16); cyl("barre",(x,y,haut),0.06,larg,b,rot=(0,90,0),seg=16)
    net=mat("filet",color=(0.8,0.8,0.78),rough=0.9)
    for nm,lc,sz in [("fond",(x,y+prof,haut/2),(larg,0.01,haut)),("toit",(x,y+prof/2,haut),(larg,prof,0.01)),("gauche",(x-larg/2,y+prof/2,haut/2),(0.01,prof,haut)),("droite",(x+larg/2,y+prof/2,haut/2),(0.01,prof,haut))]:
        o=box("filet_"+nm,lc,sz,net,bevel=0)
        sub=o.modifiers.new("s","SUBSURF"); sub.levels=0
        bpy.context.view_layer.objects.active=o; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.subdivide(number_cuts=24 if nm!="gauche" and nm!="droite" else 12); bpy.ops.object.mode_set(mode='OBJECT')
        o.modifiers.remove(sub); w=o.modifiers.new("w","WIREFRAME"); w.thickness=0.006; w.use_replace=True
def drapeau(x,y):
    cyl("hampe",(x,y,0.8),0.012,1.6,mat("hampe",color=(0.85,0.75,0.15),rough=0.5),seg=12)
    me=bpy.data.meshes.new("dr"); me.from_pydata([(0,0,0),(0.35,0,-0.09),(0,0,-0.2)],[],[(0,1,2)]); o=bpy.data.objects.new("drapeau",me); bpy.context.collection.objects.link(o); o.location=(x,y,1.58); o.data.materials.append(mat("dr",color=GRENAT,rough=0.8))
    o.rotation_euler=(0,0,math.radians(-30))

def terrain():
    pluie=meteo=="pluie"
    lumiere_ciel(220)
    for i in range(14):
        c=(0.44,0.62,0.30) if i%2==0 else (0.36,0.54,0.26)
        if pluie: c=tuple(v*0.5 for v in c)
        box(f"bande{i}",(-21+i*3.0+1.5,16,-0.05),(3.0,40,0.1),tex_herbe(f"h{i}",c),bevel=0)
    terre=mat("terre","aerial_mud_1",scale=0.4,tint=(0.95,0.8,0.62) if not pluie else (0.5,0.42,0.36),bump=0.5)
    for (x,y,sx,sy) in [(5.5,14.0,7,3.2),(-2,5.5,3.2,1.6),(4,4.5,2,1.2)]:
        sphere("usure",(x,y,-0.04),1,terre,scale=(sx/2,sy/2,0.06))
    if pluie:
        for i in range(12):
            f=sphere("flaque",(R(-5,7),R(5,13),0.0),1,mat("eau",color=(0.12,0.14,0.15),rough=0.02,wear=0.0),scale=(R(0.3,0.9),R(0.2,0.5),0.004))
    # tracé : ligne de touche refaite à la va-vite
    chaux=mat("chaux",color=(0.8,0.8,0.74),rough=0.9,wear=0.7)
    box("ligne_but",(0,14.8,0.003),(40,0.12,0.004),chaux,bevel=0); box("touche",(-6.5,8,0.003),(0.12,26,0.004),chaux,rot=(0,0,1.5),bevel=0)
    box("ligne_coin",(-6.4,3.4,0.003),(0.1,1.3,0.004),chaux,rot=(0,0,20),bevel=0)
    but(5.0,14.8); drapeau(-6.2,21)
    # mur béton bas, grillage, tribune basse floue
    box("mur",(0,26,0.55),(40,0.4,1.1),mat("beton","brushed_concrete",scale=0.5,tint=(0.7,0.72,0.7)),bevel=0.01)
    for i in range(40): cyl("gr",(-19.5+i,25.7,1.9),0.015,1.6,mat("gr",color=(0.35,0.37,0.36),rough=0.5,metal=0.8),seg=6,bevel=0)
    for k in range(4): box(f"gradin{k}",(-6,32+k*1.3,0.4+k*0.8),(14,1.3,0.8),mat("gr2","brushed_concrete",scale=0.5,tint=(0.55,0.57,0.55)),bevel=0.005)
    # matériel
    plots=[(-1.8,3.0),(-0.9,4.4),(0.2,5.2),(1.4,4.2),(2.6,6.0),(-3.0,6.4),(0.9,7.5),(3.8,5.0)]
    for i,(x,y) in enumerate(plots): plot(x,y,[(0.1,0.34,0.15),ORANGE,(0.7,0.62,0.12)][i%3],tip=(i==3))
    importer("painted_wooden_bench",(-2.7,2.3,0),rot=(0,0,170),hauteur=0.9)
    for i,c in enumerate([ORANGE,(0.7,0.62,0.12),(0.82,0.82,0.78)]): box(f"chasuble{i}",(-2.75+0.12*i,2.3+0.05*i,0.47+0.025*i),(0.5,0.4,0.02),mat(f"cha{i}",color=c,rough=0.95),rot=(0,0,R(-25,25)),bevel=0.004)
    box("chasuble_sol",(-0.4,2.2,0.012),(0.5,0.4,0.015),mat("chs",color=ORANGE,rough=0.95),rot=(0,0,35),bevel=0.004)
    importer("plastic_crate_01",(-1.2,3.0,0),rot=(0,0,20),hauteur=0.26)
    for i in range(4): importer("dirty_football",(R(-1.9,-0.5),R(2.4,3.7),0.0),rot=(0,0,R(0,360)))
    importer("football",(1.5,3.0,0),rot=(0,0,40)); importer("rubber_boots",(-3.6,2.6,0),rot=(0,0,-15))
    importer("tool_cart",(7.5,10.5,0),rot=(0,0,200),hauteur=0.9)
    for i in range(3): importer("plastic_bottle_gallon",(-2.3+0.2*i,2.0,0.47),rot=(0,0,R(0,360)))
    camera((0.0,-0.8,1.6),(0.5,9.0,0.9),focale=28,shift_y=-0.02,fstop=4.0,focus=6.0)

def vestiaire_base(tubes=True):
    mur=mat("mur","beige_wall_001",scale=0.5,tint=(0.6,0.66,0.62))
    sol=mat("sol","brushed_concrete",scale=0.5,tint=(0.62,0.66,0.66))
    box("sol",(0,2,-0.05),(8,7,0.1),sol,bevel=0); box("plafond",(0,2,2.95),(8,7,0.1),mur,bevel=0)
    box("fond",(0,4.5,1.5),(8,0.15,3),mur,bevel=0); box("g",(-3.9,2,1.5),(0.15,7,3),mur,bevel=0); box("d",(3.9,2,1.5),(0.15,7,3),mur,bevel=0)
    if tubes:
        for x in (-1.4,1.4):
            box("tube",(x,2.2,2.88),(0.12,2.2,0.04),mat("tube",color=(0.8,0.9,0.8),rough=0.4,emit=(0.85,1.0,0.88),emit_k=9),bevel=0)
            lampe("neon",(x,2.2,2.8),watts=260,k=4300,size=1.6)
def casiers(x0,n,y=4.35,ouvert=7):
    tol=lambda i:mat(f"tol{i}",color=(0.18+R(-0.02,0.02),0.3+R(-0.03,0.03),0.27+R(-0.02,0.02)),rough=0.45,wear=0.8,metal=0.2)
    larg=0.42
    for i in range(n):
        x=x0+i*(larg+0.01); m=tol(i)
        box(f"corps{i}",(x,y,0.95),(larg,0.5,1.9),mat(f"cor{i}",color=(0.12,0.2,0.18),rough=0.6,wear=0.5),bevel=0.004)
        ang=95 if i==ouvert else (R(-1.5,1.5) if i!=ouvert-3 else 4.0)
        pv=(x-larg/2,y-0.26,0.95)
        d=box(f"porte{i}",(x,y-0.27,0.95),(larg-0.01,0.02,1.88),m,bevel=0.004)
        for j in range(5): box(f"fente{i}{j}",(x,y-0.285,1.6+j*0.04),(0.2,0.005,0.012),mat("noir",color=(0.02,0.02,0.02),rough=0.9),bevel=0)
        box(f"poignee{i}",(x+0.12,y-0.295,1.0),(0.03,0.025,0.1),mat("alu",color=(0.6,0.6,0.58),rough=0.3,metal=1),bevel=0.003)
        box(f"plaque{i}",(x,y-0.285,1.78),(0.14,0.004,0.05),mat(f"pl{i}",color=(0.85,0.82,0.7),rough=0.8),rot=(0,R(-3,3),0),bevel=0)
        if i%5==2: box(f"scotch{i}",(x+0.05,y-0.29,0.5),(0.15,0.004,0.04),mat("sc",color=(0.8,0.75,0.4),rough=0.5),rot=(0,R(-20,20),0),bevel=0)
        if i==ouvert:
            d.location.x-=larg/2; d.rotation_euler=(0,0,math.radians(-ang)); d.location.x+=0
            for k in range(3): box("cintre",(x,y-0.05,1.7),(0.36,0.01,0.01),mat("fil",color=(0.5,0.5,0.5),rough=0.4,metal=1),rot=(0,0,R(-15,15)),bevel=0)
def vestiaire_casiers():
    lumiere_ciel(200,0.6); vestiaire_base(); casiers(-3.0,16)
    importer("painted_wooden_bench",(-0.6,3.2,0),rot=(0,0,180),hauteur=0.55); importer("painted_wooden_bench",(1.7,3.4,0),rot=(0,0,176),hauteur=0.55)
    sac=mat("sac",color=(0.1,0.12,0.16),rough=0.85,wear=0.6)
    box("sac1",(-0.9,3.2,0.43),(0.62,0.28,0.3),sac,rot=(0,0,R(-8,8)),bevel=0.03); cyl("anse1",(-0.9,3.2,0.62),0.02,0.5,sac,rot=(0,90,0),seg=8); box("sac2",(1.9,3.35,0.41),(0.55,0.25,0.28),mat("sac2",color=(0.3,0.1,0.1),rough=0.85),rot=(0,0,12),bevel=0.03)
    for i in range(3): box(f"serviette{i}",(-0.2+0.5*i,3.25,0.28+(0.07+0.03*i)/2),(0.36,0.24,0.07+0.03*i),mat(f"ser{i}",color=(0.75,0.74,0.7),rough=0.95),rot=(0,0,R(-15,15)),bevel=0.025)
    for i in range(3): importer("rubber_boots",(R(-1.4,2.2),R(2.3,2.8),0),rot=(0,0,R(0,180)))
    for i in range(3): importer("plastic_bottle_gallon",(R(-1.3,2.0),3.25,0.28),rot=(0,0,R(0,360)))
    importer("football",(2.6,2.4,0),rot=(0,0,10))
    camera((-1.2,-0.4,1.45),(0.0,4.3,1.2),focale=35,shift_y=0.0,fstop=4.0,focus=4.5)
def vestiaire_causerie():
    lumiere_ciel(120,0.5); vestiaire_base(); casiers(-3.6,4,y=4.35,ouvert=-1)
    # tableau blanc magnétique
    alu=mat("alu",color=(0.62,0.62,0.6),rough=0.35,metal=1,wear=0.4)
    box("tableau",(0.2,4.38,1.55),(2.4,0.03,1.3),mat("laque",color=(0.8,0.8,0.74),rough=0.35,wear=0.7),bevel=0.004)
    for nm,lc,sz in [("h",(0.2,4.36,2.21),(2.46,0.05,0.04)),("b",(0.2,4.36,0.89),(2.46,0.05,0.04)),("g",(-1.03,4.36,1.55),(0.04,0.05,1.3)),("d",(1.43,4.36,1.55),(0.04,0.05,1.3))]: box("cadre_"+nm,lc,sz,alu,bevel=0.002)
    for i in range(9): cyl(f"aimant{i}",(R(-0.9,1.3),4.35,R(1.0,2.1)),0.018,0.01,mat(f"ai{i}",color=random.choice([GRENAT,(0.1,0.3,0.5),(0.8,0.7,0.1),(0.1,0.4,0.2)]),rough=0.5),rot=(90,0,0),seg=16,bevel=0)
    for i in range(5): box(f"trace{i}",(R(-0.8,1.1),4.355,R(1.1,2.0)),(R(0.2,0.5),0.001,0.012),mat("tr",color=(0.35,0.4,0.45),rough=0.8),rot=(0,R(-30,30),0),bevel=0)
    importer("painted_wooden_bench",(-1.8,3.0,0),rot=(0,0,180),hauteur=0.55); importer("painted_wooden_bench",(1.2,2.9,0),rot=(0,0,176),hauteur=0.55)
    for i in range(4): box(f"maillot{i}",(-2.2+0.5*i,3.0,0.3),(0.36,0.2,0.06),mat(f"mj{i}",color=GRENAT if i%2==0 else (0.82,0.8,0.72),rough=0.9),rot=(0,0,R(-25,25)),bevel=0.02)
    for i in range(3): importer("plastic_bottle_gallon",(R(-2.0,1.8),R(2.8,3.1),0.28),rot=(0,0,R(0,360)))
    importer("plastic_bottle_gallon",(0.9,2.2,0.0),rot=(90,0,40))
    importer("rubber_boots",(-0.5,1.8,0),rot=(0,0,50))
    # porte du tunnel ouverte vers le stade, contre-jour
    box("porte_tunnel",(2.9,4.38,1.1),(0.95,0.1,2.2),mat("jour",color=(1,1,1),rough=1,emit=(0.95,0.97,1.0),emit_k=3.0),bevel=0)
    camera((-0.6,-0.4,1.35),(0.4,4.2,1.25),focale=32,shift_y=0.0,fstop=4.0,focus=4.0)
def cellule():
    lumiere_ciel(150,0.8)
    mur=mat("mur","beige_wall_001",scale=0.5,tint=(0.62,0.62,0.56)); sol=mat("sol","wood_table_worn",scale=0.8,tint=(0.55,0.5,0.45))
    box("sol",(0,2,-0.05),(5.5,6,0.1),sol,bevel=0); box("fond",(0,4.5,1.4),(5.5,0.15,2.8),mur,bevel=0)
    box("g",(-2.75,2,1.4),(0.15,6,2.8),mur,bevel=0); box("d",(2.75,2,1.4),(0.15,6,2.8),mur,bevel=0)
    # plafond avec lanterneau (ouverture sur le ciel)
    for nm,lc,sz in [("p1",(0,0.5,2.85),(5.5,1.5,0.1)),("p2",(0,3.9,2.85),(5.5,1.2,0.1)),("p3",(-1.9,2.5,2.85),(1.7,3.0,0.1)),("p4",(1.9,2.5,2.85),(1.7,3.0,0.1))]: box(nm,lc,sz,mur,bevel=0)
    # mur de liège couvert de papiers
    liege=mat("liege",color=(0.5,0.36,0.22),rough=0.95,wear=0.5,bump=0.8)
    box("liege",(-1.0,4.4,1.45),(3.0,0.04,1.7),liege,bevel=0.004); box("cadre_l",(-1.0,4.38,2.31),(3.08,0.05,0.04),mat("bois","wood_table_worn",scale=0.8,tint=(0.7,0.62,0.55)),bevel=0.003)
    pts=[]
    for i in range(26):
        x=R(-2.35,0.3); z=R(0.8,2.2); w=R(0.12,0.21); h=R(0.14,0.3)
        box(f"p{i}",(x,4.37-0.0007*i,z),(w,0.002,h),mat(f"pa{i}",color=random.choice([(0.8,0.78,0.7),(0.74,0.72,0.62),(0.82,0.8,0.74),(0.6,0.62,0.6)]),rough=0.9),rot=(0,R(-12,12),0),bevel=0)
        sphere(f"pin{i}",(x,4.365,z+h/2-0.02),0.008,mat("pin",color=random.choice([(0.7,0.1,0.1),(0.1,0.3,0.6),(0.8,0.7,0.1)]),rough=0.4)); pts.append((x,z))
    for (a,b) in [(0,5),(5,11),(11,3),(3,19),(8,15)]:
        (x1,z1),(x2,z2)=pts[a],pts[b]; L=math.hypot(x2-x1,z2-z1)
        c=cyl("fil",((x1+x2)/2,4.36,(z1+z2)/2),0.002,L,mat("fil",color=(0.5,0.2,0.17),rough=0.95),rot=(0,math.degrees(math.atan2(x2-x1,z2-z1)),0),seg=6,bevel=0)
    # carte (feuille texturée de papier) sur le mur de droite
    box("carte",(1.5,4.4,1.5),(1.1,0.01,0.8),mat("carte",color=(0.62,0.6,0.5),rough=0.9,wear=0.7,bump=0.8),rot=(0,2,0),bevel=0)
    # bureau, chaise, lampe, classeurs, livres
    importer("WoodenTable_01",(1.0,3.0,0),rot=(0,0,180),hauteur=0.78)
    importer("desk_lamp_arm_01",(0.35,3.1,0.78),rot=(0,0,-30),hauteur=0.5)
    importer("binder_notebook",(1.0,2.85,0.8),rot=(0,0,10),echelle=0.5); importer("office_notepads",(1.5,2.95,0.8),rot=(0,0,-8),echelle=0.25)
    importer("clipboard",(1.25,3.1,0.8),rot=(0,0,20)); importer("vintage_radio_transceiver",(1.65,3.15,0.8),rot=(0,0,170),hauteur=0.3)
    importer("WoodenChair_01",(1.0,2.0,0),rot=(0,0,-20),hauteur=0.95)
    importer("wooden_bookshelf_worn",(2.3,4.1,0),rot=(0,0,180))
    importer("book_encyclopedia_set_01",(-1.2,3.7,0),rot=(0,0,0))
    importer("cardboard_box_01",(-2.1,2.8,0),rot=(0,0,30))
    importer("drawer_cabinet",(-2.3,4.0,0),rot=(0,0,180),hauteur=1.5)
    camera((0.9,-0.4,1.3),(-0.4,4.1,1.2),focale=35,shift_y=0.0,fstop=4.0,focus=4.5)
def banc():
    soir=moment=="soir"; lumiere_ciel(40)
    herb=lambda n,c:tex_herbe(n,c)
    for i in range(12): box(f"bande{i}",(-18+i*3.0+1.5,18,-0.05),(3.0,44,0.1),herb(f"b{i}",(0.42,0.6,0.28) if i%2==0 else (0.34,0.5,0.24)),bevel=0)
    terre=mat("terre","aerial_mud_1",scale=0.4,tint=(0.6,0.52,0.42)); sphere("boue",(0.5,2.8,-0.04),1,terre,scale=(4,1.5,0.06))
    box("touche",(0,5.2,0.003),(60,0.12,0.004),mat("chaux",color=(0.8,0.8,0.74),rough=0.9,wear=0.7),rot=(0,0,-1.5),bevel=0)
    # abri de banc : montants rouillés, toit, coque rayée
    rouille=mat("rouille","metal_plate",scale=0.8,tint=(0.55,0.4,0.3))
    for x in (-3.4,3.4): box("montant",(x,1.2,1.2),(0.08,0.08,2.4),rouille,bevel=0.003)
    box("toit",(0,0.8,2.4),(7.0,1.7,0.06),rouille,rot=(-6,0,0),bevel=0.003)
    importer("painted_wooden_bench",(-1.1,1.6,0),rot=(0,0,-10),hauteur=0.55)
    box("couverture",(-0.8,1.6,0.31),(0.5,0.4,0.05),mat("cv",color=(0.45,0.46,0.46),rough=0.95),rot=(0,0,10),bevel=0.02)
    cyl("tasse",(-1.5,1.55,0.33),0.04,0.09,mat("blanc",color=(0.78,0.76,0.7),rough=0.35,wear=0.5)); importer("plastic_bottle_gallon",(-0.6,1.7,0.28),rot=(0,0,40))
    box("sac",(-1.9,1.9,0.15),(0.6,0.3,0.3),mat("sac",color=(0.1,0.12,0.16),rough=0.85),rot=(0,0,-15),bevel=0.07)
    # gradins et panneaux, drapeau, projecteurs
    for k in range(4): box(f"gradin{k}",(0,14+k*1.6,0.5+k*0.9),(40,1.6,1.0),mat("gr","brushed_concrete",scale=0.5,tint=(0.55,0.57,0.55)),bevel=0.01)
    for i in range(30): box(f"siege{i}",(-14.5+i,14.5+(i%4)*1.6,1.15+(i%4)*0.9),(0.4,0.4,0.4),mat(f"s{i}",color=random.choice([(0.3,0.1,0.12),(0.14,0.2,0.3),(0.35,0.35,0.3)]),rough=0.6),bevel=0.01)
    for i in range(6): box(f"panneau{i}",(-12+i*5,10.5,0.45),(4.8,0.1,0.9),mat("tole",color=(0.35,0.4,0.38),rough=0.5,metal=0.5,wear=0.6),bevel=0.005)
    drapeau(-10,10); but(-3,14,larg=7.32)
    for x in (-14,14): cyl("pylone",(x,13,6),0.12,12,rouille,seg=12)
    camera((-0.1,-0.3,1.2),(1.2,10.0,0.7),focale=28,shift_y=0.0,fstop=5.6,focus=8.0)
{"terrain":terrain,"vestiaire-casiers":vestiaire_casiers,"vestiaire-causerie":vestiaire_causerie,"cellule":cellule,"banc":banc}[lieu]()
if lieu in ("vestiaire-casiers","vestiaire-causerie","cellule"): remplissage(70,(0,0.5,2.7))
w,h,sm=(960,540,32) if brouillon else (1920,1080,64)
rendre(sortie,w,h,sm)

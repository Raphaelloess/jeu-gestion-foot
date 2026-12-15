"""Éléments communs des scènes (matériaux, formes, caméra, ciel, rendu). Tourne dans Blender (module bpy).
Constantes globales de lumière : voir direction-rendus-3d.md §1.2. Ne jamais les redéfinir dans une scène."""
import bpy, math, os, random
from mathutils import Vector, Euler
RES=os.path.join(os.path.dirname(os.path.abspath(__file__)),"ressources")
# moment -> (hauteur soleil °, azimut °, température K, force) ; le soir n'a pas de soleil direct
SOLEIL={"matin":(8,125,5200,2.2),"apresmidi":(15,205,4300,3.0),"soir":None}
CIEL={"couvert":"abandoned_waterworks","degage":"abandoned_pathway","pluie":"abandoned_waterworks"}

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.device='CPU'
    s.render.film_transparent=False

def _img(nodes,name,noncolor=False):
    n=nodes.new('ShaderNodeTexImage'); n.image=bpy.data.images.load(os.path.join(RES,name),check_existing=True)
    n.projection='BOX'; n.projection_blend=0.25
    if noncolor: n.image.colorspace_settings.name='Non-Color'
    return n

def mat(name,tex=None,color=(0.5,0.5,0.5),rough=0.6,scale=1.0,tint=(1,1,1),bump=0.25,metal=0.0,emit=None,emit_k=0.0,wear=0.3):
    """Matériau avec texture Poly Haven en projection boîte (pas besoin de dépliage). 'wear' = variation de rugosité par bruit."""
    m=bpy.data.materials.new(name); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear()
    out=nt.nodes.new('ShaderNodeOutputMaterial'); bs=nt.nodes.new('ShaderNodeBsdfPrincipled')
    nt.links.new(bs.outputs[0],out.inputs[0])
    tc=nt.nodes.new('ShaderNodeTexCoord'); mp=nt.nodes.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value=(scale,scale,scale); nt.links.new(tc.outputs['Object'],mp.inputs[0])
    nz=nt.nodes.new('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value=9; nz.inputs['Detail'].default_value=8
    nt.links.new(tc.outputs['Object'],nz.inputs['Vector'])
    if tex:
        d=_img(nt.nodes,f"{tex}_Diffuse.jpg"); nt.links.new(mp.outputs[0],d.inputs[0])
        mix=nt.nodes.new('ShaderNodeMix'); mix.data_type='RGBA'; mix.blend_type='MULTIPLY'; mix.inputs[0].default_value=1
        nt.links.new(d.outputs[0],mix.inputs[6]); mix.inputs[7].default_value=(*tint,1)
        nt.links.new(mix.outputs[2],bs.inputs['Base Color'])
        if os.path.exists(os.path.join(RES,f"{tex}_Rough.jpg")):
            r=_img(nt.nodes,f"{tex}_Rough.jpg",True); nt.links.new(mp.outputs[0],r.inputs[0])
            nt.links.new(r.outputs[0],bs.inputs['Roughness'])
        else: bs.inputs['Roughness'].default_value=rough
    else:
        # couleur unie mais jamais uniforme : variation par bruit
        ramp=nt.nodes.new('ShaderNodeMix'); ramp.data_type='RGBA'; ramp.blend_type='MULTIPLY'
        ramp.inputs[0].default_value=0.22; nt.links.new(nz.outputs['Fac'],ramp.inputs[7]); ramp.inputs[6].default_value=(*color,1)
        nt.links.new(ramp.outputs[2],bs.inputs['Base Color'])
        rr=nt.nodes.new('ShaderNodeMapRange'); rr.inputs[3].default_value=max(rough-wear/2,0); rr.inputs[4].default_value=min(rough+wear/2,1)
        nt.links.new(nz.outputs['Fac'],rr.inputs[0]); nt.links.new(rr.outputs[0],bs.inputs['Roughness'])
    bp=nt.nodes.new('ShaderNodeBump'); bp.inputs['Strength'].default_value=bump; bp.inputs['Distance'].default_value=0.002
    nt.links.new(nz.outputs['Fac'],bp.inputs['Height']); nt.links.new(bp.outputs[0],bs.inputs['Normal'])
    bs.inputs['Metallic'].default_value=metal
    if emit:
        bs.inputs['Emission Color'].default_value=(*emit,1); bs.inputs['Emission Strength'].default_value=emit_k
    return m

def _fin(o,m,bevel=0.0025,smooth=True):
    if m: o.data.materials.append(m)
    if bevel:
        b=o.modifiers.new('bev','BEVEL'); b.width=bevel; b.segments=2; b.limit_method='ANGLE'
    if smooth: bpy.ops.object.shade_smooth() if False else None
    for p in o.data.polygons: p.use_smooth=smooth and o.type=='MESH' and bevel>0
    return o

def box(name,loc,size,m,rot=(0,0,0),bevel=0.0025):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc); o=bpy.context.object; o.name=name
    o.scale=size; o.rotation_euler=Euler([math.radians(a) for a in rot]); bpy.ops.object.transform_apply(scale=True)
    return _fin(o,m,bevel)
def cyl(name,loc,r,h,m,rot=(0,0,0),seg=48,bevel=0.0015):
    bpy.ops.mesh.primitive_cylinder_add(radius=r,depth=h,location=loc,vertices=seg); o=bpy.context.object; o.name=name
    o.rotation_euler=Euler([math.radians(a) for a in rot]); return _fin(o,m,bevel)
def sphere(name,loc,r,m,scale=(1,1,1)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r,location=loc,segments=48,ring_count=24); o=bpy.context.object; o.name=name
    o.scale=scale; return _fin(o,m,0)
def plane(name,loc,size,m,rot=(0,0,0)):
    bpy.ops.mesh.primitive_plane_add(size=1,location=loc); o=bpy.context.object; o.name=name; o.scale=(size[0],size[1],1)
    o.rotation_euler=Euler([math.radians(a) for a in rot]); bpy.ops.object.transform_apply(scale=True); return _fin(o,m,0,False)
def cone(name,loc,r1,r2,h,m,rot=(0,0,0)):
    bpy.ops.mesh.primitive_cone_add(radius1=r1,radius2=r2,depth=h,location=loc,vertices=40); o=bpy.context.object; o.name=name
    o.rotation_euler=Euler([math.radians(a) for a in rot]); return _fin(o,m,0.001)

def ciel(nom,moment,rot_z=0,force=1.0,tint=(1,1,1)):
    """Ciel HDRI Poly Haven + soleil global (jamais de lumière « de studio »)."""
    w=bpy.data.worlds.new("w"); bpy.context.scene.world=w; w.use_nodes=True; nt=w.node_tree; nt.nodes.clear()
    o=nt.nodes.new('ShaderNodeOutputWorld'); bg=nt.nodes.new('ShaderNodeBackground'); e=nt.nodes.new('ShaderNodeTexEnvironment')
    e.image=bpy.data.images.load(os.path.join(RES,f"{nom}_1k.hdr")); tc=nt.nodes.new('ShaderNodeTexCoord'); mp=nt.nodes.new('ShaderNodeMapping')
    mp.inputs['Rotation'].default_value=(0,0,math.radians(rot_z)); nt.links.new(tc.outputs['Generated'],mp.inputs[0]); nt.links.new(mp.outputs[0],e.inputs[0])
    tn=nt.nodes.new('ShaderNodeMix'); tn.data_type='RGBA'; tn.blend_type='MULTIPLY'; tn.inputs[0].default_value=1; tn.inputs[7].default_value=(*tint,1)
    nt.links.new(e.outputs[0],tn.inputs[6]); nt.links.new(tn.outputs[2],bg.inputs[0]); bg.inputs[1].default_value=force
    nt.links.new(bg.outputs[0],o.inputs[0])
    s=SOLEIL[moment]
    if s:
        bpy.ops.object.light_add(type='SUN'); L=bpy.context.object; L.data.energy=s[3]; L.data.angle=math.radians(2.5)
        L.data.color=kelvin(s[2]); L.rotation_euler=(math.radians(90-s[0]),0,math.radians(s[1]+180))
def kelvin(k):
    t=k/100.0
    r=255 if t<=66 else 329.7*((t-60)**-0.1332)
    g=99.47*math.log(t)-161.1 if t<=66 else 288.1*((t-60)**-0.0755)
    b=255 if t>=66 else (0 if t<=19 else 138.5*math.log(t-10)-305.0)
    return tuple(max(0,min(255,c))/255 for c in (r,g,b))
def lampe(nom,loc,watts=60,k=2700,size=0.12,rot=(0,0,0)):
    bpy.ops.object.light_add(type='AREA',location=loc); L=bpy.context.object; L.name=nom; L.data.energy=watts; L.data.size=size; L.data.color=kelvin(k)
    L.rotation_euler=Euler([math.radians(a) for a in rot]); return L
def camera(loc,cible,focale=35,shift_y=0.0,fstop=4.0,focus=None):
    bpy.ops.object.camera_add(location=loc); c=bpy.context.object; bpy.context.scene.camera=c
    d=Vector(cible)-Vector(loc); c.rotation_euler=d.to_track_quat('-Z','Y').to_euler()
    c.data.lens=focale; c.data.sensor_width=36; c.data.shift_y=shift_y
    c.data.dof.use_dof=True; c.data.dof.aperture_fstop=fstop
    c.data.dof.focus_distance=focus or d.length
    return c
def rendre(sortie,w=1280,h=720,samples=48,graine=1923):
    s=bpy.context.scene; r=s.render; r.resolution_x=w; r.resolution_y=h; r.resolution_percentage=100
    s.cycles.samples=samples; s.cycles.use_adaptive_sampling=True; s.cycles.adaptive_threshold=0.02
    s.cycles.max_bounces=6; s.cycles.diffuse_bounces=3; s.cycles.glossy_bounces=3; s.cycles.seed=graine
    s.cycles.use_denoising=True; s.cycles.denoiser='OPENIMAGEDENOISE'
    s.view_settings.view_transform='Standard'; s.view_settings.look='None'
    r.image_settings.file_format='PNG'; r.image_settings.color_depth='8'; r.filepath=sortie
    bpy.ops.render.render(write_still=True)

def importer(nom,loc=(0,0,0),rot=(0,0,0),echelle=1.0,hauteur=None):
    """Importe un modèle Poly Haven (glTF) sous un parent ; 'hauteur' (m) le met à l'échelle ; pose son point bas sur loc."""
    p=os.path.join(RES,"modeles",nom,f"{nom}.gltf"); avant=set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=p); neufs=[o for o in bpy.data.objects if o not in avant]
    par=bpy.data.objects.new(nom,None); bpy.context.collection.objects.link(par)
    for o in neufs:
        if o.parent is None or o.parent not in neufs: o.parent=par
    bpy.context.view_layer.update()
    pts=[o.matrix_world@Vector(c) for o in neufs if o.type=='MESH' for c in o.bound_box]
    h=max(p.z for p in pts)-min(p.z for p in pts)
    if hauteur: echelle=hauteur/h
    par.scale=(echelle,)*3; par.rotation_euler=Euler([math.radians(a) for a in rot])
    bpy.context.view_layer.update()
    pts=[o.matrix_world@Vector(c) for o in neufs if o.type=='MESH' for c in o.bound_box]
    mn=Vector((min(p.x for p in pts),min(p.y for p in pts),min(p.z for p in pts))); mx=Vector((max(p.x for p in pts),max(p.y for p in pts),max(p.z for p in pts)))
    par.location=Vector(loc)-Vector(((mn.x+mx.x)/2,(mn.y+mx.y)/2,mn.z))
    return par

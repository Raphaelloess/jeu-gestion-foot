import json, math, sys
J='/home/user/jeu-gestion-foot/jeu/sorties/situations/%s-1.journal.jsonl'
def load(n): return [json.loads(l) for l in open(J%n)]
V=23.0; DT=0.1
def vol(u0,v0,vv,vh,z1,z2,E=1.0):
    du=105-u0; dv=vv-v0
    ang=math.degrees(math.atan2(dv,du))-z1*4*E
    sol=math.hypot(du,vv-v0); el=math.degrees(math.atan2(vh,sol))+z2*3*E
    vb=v0+du*math.tan(math.radians(ang)); ground=du/math.cos(math.radians(ang))
    h=max(0,ground*math.tan(math.radians(el))); L=math.hypot(ground,ground*math.tan(math.radians(el)))
    return vb,h,L/V,ang,el,ground
cas={'s42':(0,0,1.0),'s42-arret':(.5,1.0,1.0),'s42-non-cadre':(.5,1.7,1.0),'s42-pression':(.5,1.0,1.5)}
for n,(z1,z2,E) in cas.items():
    vb,h,t,ang,el,g=vol(89,0,2.66,1.0,z1,z2,E)
    port=1.2+4*max(0,t-0.35)
    issue='cadre' if abs(vb)<3.66 and h<2.44 else 'non_cadre'
    if issue=='cadre': res='arret' if abs(vb-0)<=port else 'but'
    else: res='sortie_de_but'
    L=load(n); tir=[r for r in L if r['type']=='evenement' and r['genre']=='tir'][0]
    ev=[(r['genre'],r['issue']) for r in L if r['type']=='evenement' and r['pas']>=tir['pas_fin']-0 and r['genre'] in('arret','but','ballon_mort')]
    print(n,'mon franchit y=%.4f h=%.4f portee=%.4f ecart=%.4f issue=%s -> %s'%(-vb,h,port,abs(vb),issue,res))
    print('   journal franchit',tir['franchit'],tir['issue'],'pas_fin',tir['pas_fin'],ev[:2])
    # trajectoire pas a pas : position du ballon au pas k
    ok=True; maxe=0
    tr=[r for r in L if r['type']=='trame']
    for r in tr:
        k=r['pas']
        if 1<=k<=7:
            d=V*DT*k; 
            u=36.5+d*math.cos(math.radians(el))*math.cos(math.radians(ang)) if False else None
            # horizontal: sol = ground along heading ang ; elev defined on ground dist -> use el
            hz=d*math.cos(math.radians(el)); hh=d*math.sin(math.radians(el))
            # le point franchit etant a "ground" metres de hz
            ux=36.5+hz*math.cos(math.radians(ang)); vy=-(0+hz*math.sin(math.radians(ang)))
            e=max(abs(ux-r['ballon']['position'][0]),abs(vy-r['ballon']['position'][1]),abs(hh-r['ballon']['hauteur']))
            maxe=max(maxe,e)
    print('   ecart max trajectoire pas 1..7 vs ma ligne droite à 23 m/s : %.3f m'%maxe)

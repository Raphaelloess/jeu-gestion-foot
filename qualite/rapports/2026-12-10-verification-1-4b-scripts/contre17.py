import math, json
u0,v0=89.0,-6.0; vu,vv=105.0,2.66; h=1.0; V=23.0
du,dv=vu-u0,vv-v0; sol=math.hypot(du,dv); L=math.hypot(sol,h)
hx,hy=du/sol,dv/sol; cosE,sinE=sol/L,h/L
b4=(91.64,-4.57)
# pas a pas : segments [k-1,k] a 2.3 m/pas
first=None
for k in range(1,10):
    a=(k-1)*V*0.1; b=k*V*0.1
    # entree dans le cercle 0.5 (horizontal)
    # position horizontale s*cosE le long de (hx,hy) ; resoudre |P(s)-b4|=0.5
    fx,fy=u0-b4[0],v0-b4[1]
    dx,dy=hx*cosE,hy*cosE
    A=dx*dx+dy*dy; B=fx*dx+fy*dy; C=fx*fx+fy*fy-0.25
    D=B*B-A*C
    if D<0: print('jamais'); break
    s_in=(-B-math.sqrt(D))/A; s_out=(-B+math.sqrt(D))/A
    if k==1: print('cercle de 0.5 m traverse entre %.3f s et %.3f s (%.3f m et %.3f m de vol)'%(s_in/V,s_out/V,s_in,s_out))
    if s_out>=a and s_in<=b:
        s=max(s_in,a); hh=s*sinE
        print('premier contact pendant le pas',k,'a %.3f m de vol, hauteur %.3f m (<=2.6 : contre)'%(s,hh)); first=k; break
dist_au_tireur=math.hypot(b4[0]-u0,b4[1]-v0); print('distance B4-tireur %.4f'%dist_au_tireur)
# journal (repere y inverse)
L=[json.loads(l) for l in open('sorties/situations/s17-1.journal.jsonl')]
tir=[r for r in L if r['type']=='evenement' and r['genre']=='tir'][0]; print('journal : issue',tir['issue'],'pas_fin',tir['pas_fin'],tir['contre_par'])

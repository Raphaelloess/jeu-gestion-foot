import json, math, glob, sys
M=(1<<64)-1
def sm(st):
    st=(st+0x9E3779B97F4A7C15)&M; z=st
    z=((z^(z>>30))*0xBF58476D1CE4E5B9)&M; z=((z^(z>>27))*0x94D049BB133111EB)&M
    return st, z^(z>>31)
def fnv(b):
    h=14695981039346656037
    for o in b: h=((h^o)*1099511628211)&M
    return h
def rotl(x,k): return ((x<<k)|(x>>(64-k)))&M
class X:
    def __init__(s,graine,nom):
        st=graine; st,mel=sm(st); et=mel^fnv(nom.encode())
        v=[]
        for _ in range(4): et,z=sm(et); v.append(z)
        s.s=v
    def nxt(s):
        s0,s1,s2,s3=s.s
        r=(rotl((s1*5)&M,7)*9)&M; t=(s1<<17)&M
        s2^=s0; s3^=s1; s1^=s2; s0^=s3; s2^=t; s3=rotl(s3,45)
        s.s=[s0,s1,s2,s3]; return r
    def u(s): return (s.nxt()>>11)*(1.0/9007199254740992.0)
    def z(s):
        u1=1.0-s.u(); u2=s.u()
        return max(-3,min(3,math.sqrt(-2*math.log(u1))*math.cos(2*math.pi*u2)))
def issue(z1,z2):
    # S16: tireur (89,-6) v=-6 ; gardien v=-0.70 ; vise v=2.66,h=1
    u0,v0=89.0,-6.0; du=105-u0; dv=2.66-v0
    ang=math.degrees(math.atan2(dv,du))-z1*4
    el=math.degrees(math.atan2(1.0,math.hypot(du,dv)))+z2*3
    if abs(ang)>=90: return 'non_cadre'
    vb=v0+du*math.tan(math.radians(ang)); g=du/math.cos(math.radians(ang))
    h=max(0,g*math.tan(math.radians(el)))
    if not(abs(vb)<3.66 and h<2.44): return 'non_cadre'
    t=math.hypot(g,g*math.tan(math.radians(el)))/23.0
    port=1.2+4*max(0,t-0.35)
    return 'arret' if abs(vb-(-0.70))<=port else 'but'
mode=sys.argv[1]
if mode=='200':
    cnt={'arret':0,'but':0,'non_cadre':0}; cj={'arret':0,'but':0,'non_cadre':0}; mism=0
    for g in range(1,201):
        L=[json.loads(l) for l in open('/tmp/verif/s16/s16-%d.journal.jsonl'%g)]
        ev=[r for r in L if r['type']=='evenement']
        tir=[r for r in ev if r['genre']=='tir'][0]
        if tir['issue']=='non_cadre': j='non_cadre'
        else: j='arret' if any(r['genre']=='arret' for r in ev) else 'but'
        cj[j]+=1
        x=X(g,'physique'); z1=x.z(); z2=x.z(); m=issue(z1,z2); cnt[m]+=1
        if m!=j: mism+=1
        # compare franchit
    print('journal',cj,'mon calcul depuis flux physique',cnt,'desaccords',mism)
if mode=='grille':
    # probabilite exacte par integration (masse aux bornes +-3 incluse)
    from statistics import NormalDist
    N=NormalDist(); n=600
    pts=[]; 
    edges=[-3+6*i/n for i in range(n+1)]
    w=[N.cdf(edges[i+1])-N.cdf(edges[i]) for i in range(n)]
    w[0]+=N.cdf(-3); w[-1]+=1-N.cdf(3)
    mid=[(edges[i]+edges[i+1])/2 for i in range(n)]
    mid[0]=-3; mid[-1]=3
    p={'arret':0,'but':0,'non_cadre':0}
    for i,a in enumerate(mid):
        for j,b in enumerate(mid):
            p[issue(a,b)]+=w[i]*w[j]
    print(p)
    for k,v in p.items():
        m=200*v; s=math.sqrt(200*v*(1-v)); print(k,'attendu %.1f  IC95 [%.1f ; %.1f]'%(m,m-1.96*s,m+1.96*s))
if mode=='biais':
    N=int(sys.argv[2]); s1=s2=0; q1=q2=0; nc=0
    for g in range(1,N+1):
        x=X(g,'physique'); a=x.z(); b=x.z(); s1+=a; s2+=b; q1+=a*a; q2+=b*b
        if issue(a,b)=='non_cadre': nc+=1
    print(N,'moy z1 %.4f  moy z2 %.4f  (ecart type de la moyenne %.4f)  sd z1 %.3f sd z2 %.3f'%(s1/N,s2/N,1/math.sqrt(N),math.sqrt(q1/N-(s1/N)**2),math.sqrt(q2/N-(s2/N)**2)))
    print('non cadre: %d = %.2f %%'%(nc,100*nc/N))

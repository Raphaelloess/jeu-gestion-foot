import json,math,subprocess,os,shutil
from PIL import Image,ImageDraw,ImageFont
J='/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-1.journal.jsonl'
CAS=[(1,14905,14928,'A'),(2,26207,26242,'A'),(3,31248,31260,'A'),(4,16003,16008,'A')]
SG={14905:1,26207:-1,31248:-1,16003:1}
need=set()
for _,a,b,_e in CAS: need|=set(range(a-20,b+36))
tr={};pas={}
for l in open(J):
    d=json.loads(l)
    if d['type']=='trame' and d['pas'] in need: tr[d['pas']]=d
    elif d['type']=='evenement' and d['genre']=='passe' and d['pas'] in [c[1] for c in CAS]: pas[d['pas']]=d
S=16; X0,X1=4,53; W=int((X1-X0)*S); H=68*S+120
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',22); Fs=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',15)
def P(x,y,sg): return ((x*sg-X0)*S, 60+(34-y*sg)*S)   # attaque vers la droite
def img(n,t,p,sg,titre,pas0,pas1):
    im=Image.new('RGB',(W,H),(38,110,52)); g=ImageDraw.Draw(im)
    for i in range(0,12):  # bandes
        if i%2==0: g.rectangle([i*W/12,60,(i+1)*W/12,H-60],fill=(42,118,56))
    L=(255,255,255)
    def seg(a,b): g.line([P(*a,sg),P(*b,sg)],fill=L,width=3)
    seg((52.5,-34),(52.5,34)); seg((36,-20.16),(52.5,-20.16)); seg((36,20.16),(52.5,20.16)); seg((36,-20.16),(36,20.16))
    seg((47,-9.16),(52.5,-9.16)); seg((47,9.16),(52.5,9.16)); seg((47,-9.16),(47,9.16)); seg((52.5,-3.66),(52.5,3.66))
    seg((X0,-34),(52.5,-34)); seg((X0,34),(52.5,34))
    g.rectangle([0,0,W,60],fill=(20,20,30)); g.rectangle([0,H-60,W,H],fill=(20,20,30))
    g.text((12,14),titre,font=F,fill=(255,255,255))
    e=p['equipe']; o='B' if e=='A' else 'A'
    for eq,col in((e,(60,120,255)),(o,(235,60,60))):
        for j in t['joueurs'][eq]:
            x,y=P(*j['position'],sg); r=11
            ring=None
            if eq==e and j['numero']==p['joueur']: ring=(255,255,0)
            if eq==e and j['numero']==p['vise']: ring=(0,255,120)
            if ring: g.ellipse([x-r-5,y-r-5,x+r+5,y+r+5],outline=ring,width=4)
            g.ellipse([x-r,y-r,x+r,y+r],fill=col,outline=(0,0,0),width=2)
            nb=str(j['numero']); g.text((x,y),nb,font=Fs,fill=(255,255,255),anchor='mm')
    bx,by=P(*t['ballon']['position'],sg); g.ellipse([bx-6,by-6,bx+6,by+6],fill=(255,255,255),outline=(0,0,0),width=2)
    # défenseur le plus proche du receveur
    rv=[j for j in t['joueurs'][e] if j['numero']==p['vise']][0]['position']
    dd=sorted(((math.hypot(j['position'][0]-rv[0],j['position'][1]-rv[1]),j) for j in t['joueurs'][o][1:]),key=lambda z:z[0])
    for d,j in dd[:2]:
        g.line([P(*rv,sg),P(*j['position'],sg)],fill=(255,230,120),width=2)
        mx=(P(*rv,sg)[0]+P(*j['position'],sg)[0])/2; my=(P(*rv,sg)[1]+P(*j['position'],sg)[1])/2
        g.text((mx,my),f"{d:.1f} m",font=Fs,fill=(255,255,0),anchor='mm')
    sec=(t['pas']-pas0)/10
    g.text((12,H-45),f"Jaune = passeur (n°{p['joueur']}), vert = receveur (n°{p['vise']}). Bleu attaque vers la droite.",font=Fs,fill=(255,255,255))
    g.text((12,H-22),f"Distances en jaune : les 2 défenseurs les plus proches du receveur. t = {sec:+.1f} s",font=Fs,fill=(255,255,255))
    return im
os.makedirs('out',exist_ok=True)
for n,a,b,e in CAS:
    p=pas[a]; sg=SG[a]; d='fr%d'%n; shutil.rmtree(d,ignore_errors=True); os.makedirs(d)
    rv0=[j for j in tr[b]['joueurs'][p['equipe']] if j['numero']==p['vise']][0]['position']; d_=sorted(math.hypot(j['position'][0]-rv0[0],j['position'][1]-rv0[1]) for j in tr[b]['joueurs']['B' if p['equipe']=='A' else 'A'][1:])
    titre=f"Cas {n} : passe {p['joueur']}→{p['vise']}, défenseur à {d_[0]:.1f} m (2e à {d_[1]:.1f} m) à l'arrivée"
    k=0
    for s in range(a-20,b+36):
        for rep in range(2):  # ralenti x0,5
            img(n,tr[s],p,sg,titre,a,b).save(f'{d}/f{k:04d}.png'); k+=1
    img(n,tr[b],p,sg,titre,a,b).save(f'out/cas{n}-arrivee.png')
    subprocess.run(['ffmpeg','-y','-loglevel','error','-framerate','20','-i',f'{d}/f%04d.png','-c:v','libx264','-pix_fmt','yuv420p','-crf','26',f'out/cas{n}.mp4'],check=True)
    shutil.rmtree(d)
    print(n,titre)

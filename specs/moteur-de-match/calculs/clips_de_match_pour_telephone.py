import json,subprocess,os,shutil
from PIL import Image,ImageDraw,ImageFont
J='/home/user/jeu-gestion-foot/jeu/sorties/matchs/match-1.journal.jsonl'
CL=[(1,11373,'But de A (n°10) : action complète'),(2,25207,'But de B (n°10) : action complète'),(3,6690,'Tir non cadré de A (n°10) : action complète')]
need=set()
for _,p,_t in CL: need|=set(range(p-180,p+40))
tr={};ev=[]
for l in open(J):
    d=json.loads(l)
    if d['type']=='trame' and d['pas'] in need: tr[d['pas']]=d
    elif d['type']=='evenement' and d['genre'] in('tir','but','passe','centre','faute','corner','interception') : ev.append(d)
f='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'; F=ImageFont.truetype(f,22); Fs=ImageFont.truetype(f,14)
S=10; W=1050; H=680+100
def P(x,y): return ((x+52.5)*S, 50+(34-y)*S)
def frame(t,p0,titre,label):
    im=Image.new('RGB',(W,H),(38,110,52)); g=ImageDraw.Draw(im)
    for i in range(0,14):
        if i%2==0: g.rectangle([i*W/14,50,(i+1)*W/14,H-50],fill=(42,118,56))
    L=(255,255,255)
    def seg(a,b): g.line([P(*a),P(*b)],fill=L,width=2)
    seg((-52.5,-34),(52.5,-34));seg((-52.5,34),(52.5,34));seg((-52.5,-34),(-52.5,34));seg((52.5,-34),(52.5,34));seg((0,-34),(0,34))
    for sg in(-1,1):
        seg((sg*52.5,-20.16),(sg*36,-20.16));seg((sg*52.5,20.16),(sg*36,20.16));seg((sg*36,-20.16),(sg*36,20.16))
        seg((sg*52.5,-9.16),(sg*47,-9.16));seg((sg*52.5,9.16),(sg*47,9.16));seg((sg*47,-9.16),(sg*47,9.16))
    g.rectangle([0,0,W,50],fill=(20,20,30));g.rectangle([0,H-50,W,H],fill=(20,20,30))
    g.text((12,12),titre,font=F,fill=(255,255,255))
    for eq,col in(('A',(60,120,255)),('B',(235,60,60))):
        for j in t['joueurs'][eq]:
            x,y=P(*j['position']);r=9
            g.ellipse([x-r,y-r,x+r,y+r],fill=col,outline=(0,0,0),width=2)
            g.text((x,y),str(j['numero']),font=Fs,fill=(255,255,255),anchor='mm')
    bx,by=P(*t['ballon']['position']);g.ellipse([bx-6,by-6,bx+6,by+6],fill=(255,255,255),outline=(0,0,0),width=2)
    g.text((12,H-38),f"Équipe A en bleu, équipe B en rouge. Temps : {(t['pas']-p0)/10:+.1f} s autour du tir. {label}",font=Fs,fill=(255,255,255))
    return im
os.makedirs('out2',exist_ok=True)
for n,p,titre in CL:
    d=f'c{n}';shutil.rmtree(d,ignore_errors=True);os.makedirs(d);k=0
    for s in range(p-180,p+40):
        frame(tr[s],p,titre,'').save(f'{d}/f{k:04d}.png');k+=1
    subprocess.run(['ffmpeg','-y','-loglevel','error','-framerate','10','-i',f'{d}/f%04d.png','-c:v','libx264','-pix_fmt','yuv420p','-crf','26',f'out2/action{n}.mp4'],check=True)
    shutil.rmtree(d)

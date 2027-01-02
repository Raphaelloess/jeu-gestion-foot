# Vidéos des 10 actions (adapté de specs/moteur-de-match/calculs/clips_de_match_pour_telephone.py).
# Lancer : python3 -I clips.py <dossier des journaux> <tirage.json> <dossier temporaire> <dossier de sortie>
import json, subprocess, os, shutil, sys
from PIL import Image, ImageDraw, ImageFont
JD, TIR, TMP, OUT = sys.argv[1:5]
ACT = json.load(open(TIR))
NOM = {'tir':'tir','but':'but','corner':'corner','coup_franc':'coup franc / penalty','duel':'duel','perte_de_balle':'perte de balle','passe_cle':'passe-clé','arret':'arrêt du gardien'}
f = '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'; F = ImageFont.truetype(f, 24); Fs = ImageFont.truetype(f, 16)
S = 10; W = 1050; H = 780
def P(x, y): return ((x + 52.5) * S, 50 + (34 - y) * S)
def frame(t, titre, bas, acteur):
    im = Image.new('RGB', (W, H), (38, 110, 52)); g = ImageDraw.Draw(im)
    for i in range(0, 14):
        if i % 2 == 0: g.rectangle([i*W/14, 50, (i+1)*W/14, H-50], fill=(42, 118, 56))
    L = (255, 255, 255)
    def seg(a, b): g.line([P(*a), P(*b)], fill=L, width=2)
    seg((-52.5,-34),(52.5,-34)); seg((-52.5,34),(52.5,34)); seg((-52.5,-34),(-52.5,34)); seg((52.5,-34),(52.5,34)); seg((0,-34),(0,34))
    for sg in (-1, 1):
        seg((sg*52.5,-20.16),(sg*36,-20.16)); seg((sg*52.5,20.16),(sg*36,20.16)); seg((sg*36,-20.16),(sg*36,20.16))
        seg((sg*52.5,-9.16),(sg*47,-9.16)); seg((sg*52.5,9.16),(sg*47,9.16)); seg((sg*47,-9.16),(sg*47,9.16))
    g.rectangle([0,0,W,50], fill=(20,20,30)); g.rectangle([0,H-50,W,H], fill=(20,20,30))
    g.text((12,10), titre, font=F, fill=(255,255,255))
    for eq, col in (('A',(60,120,255)), ('B',(235,60,60))):
        for j in t['joueurs'][eq]:
            x, y = P(*j['position']); r = 11
            if acteur == (eq, j['numero']): g.ellipse([x-r-5,y-r-5,x+r+5,y+r+5], outline=(255,230,0), width=4)
            g.ellipse([x-r,y-r,x+r,y+r], fill=col, outline=(0,0,0), width=2)
            g.text((x,y), str(j['numero']), font=Fs, fill=(255,255,255), anchor='mm')
    bx, by = P(*t['ballon']['position']); g.ellipse([bx-7,by-7,bx+7,by+7], fill=(255,255,255), outline=(0,0,0), width=2)
    g.text((12,H-38), bas, font=Fs, fill=(255,255,255))
    return im
os.makedirs(OUT, exist_ok=True)
for a in ACT:
    p = a['pas']; lo, hi = max(0, p-150), p+150
    tr = {}
    for l in open(f"{JD}/match-{a['graine']}.journal.jsonl"):
        if not l.startswith('{"type":"trame"'): continue
        d = json.loads(l)
        if lo <= d['pas'] <= hi: tr[d['pas']] = d
        elif d['pas'] > hi: break
    m = p/600; mm = int(m); ss = int((m-mm)*60)
    titre = f"Action {a['action']} | graine {a['graine']} | min {mm}'{ss:02d} | équipe {a['equipe']} n°{a['joueur']} | {NOM[a['cat']]}"
    d = f"{TMP}/c{a['action']}"; shutil.rmtree(d, ignore_errors=True); os.makedirs(d); k = 0
    for s in range(lo, hi+1):
        if s not in tr: continue
        mt = s/600
        bas = f"Bleu = équipe A, rouge = équipe B, cercle jaune = joueur de l'action. Temps : {(s-p)/10:+.1f} s autour de l'événement (min {int(mt)}'{int((mt-int(mt))*60):02d})."
        frame(tr[s], titre, bas, (a['equipe'], a['joueur'])).save(f'{d}/f{k:04d}.png'); k += 1
    subprocess.run(['ffmpeg','-y','-loglevel','error','-framerate','10','-i',f'{d}/f%04d.png','-c:v','libx264','-pix_fmt','yuv420p','-crf','26',f"{OUT}/action{a['action']:02d}.mp4"], check=True)
    shutil.rmtree(d); print('ok', a['action'])

"""Post-traitement identique pour tous les rendus (direction-rendus-3d.md §1.3). Usage : python3 post.py entree.png sortie.jpg [largeur hauteur]"""
import sys, numpy as np
from PIL import Image
ENCRE=np.array([0x15,0x1D,0x25])/255; PAPIER=np.array([0xEF,0xE6,0xD2])/255
def post(src,dst,size=(1920,1080)):
    im=Image.open(src).convert("RGB").resize(size,Image.LANCZOS); a=np.asarray(im,dtype=np.float32)/255
    y=(a*[0.2126,0.7152,0.0722]).sum(2,keepdims=True)
    # courbe douce de contraste, fixe
    y=np.clip(y,0,1); y=y*y*(3-2*y)*0.5+y*0.5
    ramp=ENCRE+(PAPIER-ENCRE)*y
    g=a.mean(2,keepdims=True); des=g+(a-g)*0.45
    out=0.6*ramp+0.4*des
    h,w=y.shape[:2]; yy,xx=np.mgrid[0:h,0:w]
    th=np.deg2rad(15); u=(xx*np.cos(th)+yy*np.sin(th))*(2*np.pi/(6*w/1920)); v=(-xx*np.sin(th)+yy*np.cos(th))*(2*np.pi/(6*w/1920))
    trame=(np.cos(u)*np.cos(v))[...,None]            # points inclinés à 15°
    masque=np.clip((0.35-y)/0.35,0,1)                # ombres seulement
    out=out-masque*(0.5+0.5*trame)*0.12
    rng=np.random.default_rng(1923); out=out+rng.normal(0,0.012,out.shape).astype(np.float32)
    nx=(xx-w/2)/(w/2); ny=(yy-h/2)/(h/2); r=np.sqrt(nx**2*0.8+ny**2*1.0)
    out=out*(1-0.12*np.clip((r-0.6)/0.9,0,1)**2)[...,None]
    Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(dst,quality=88)
if __name__=="__main__":
    post(sys.argv[1],sys.argv[2],(int(sys.argv[3]),int(sys.argv[4])) if len(sys.argv)>4 else (1920,1080))

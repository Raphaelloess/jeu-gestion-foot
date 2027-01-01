#!/usr/bin/env python3
"""Lot 60 : la loi de course de R8 avec et sans ballon, comparée au sprint réel (aucun moteur touché) :
  python3 -I specs/moteur-de-match/calculs/lois_de_la_course_lot_60.py

Lance R8 (pas_r8 de conduite_avec_ballon_lot_60.py, copie de PasDuJoueur.Deplacer) sur une ligne droite, attributs 50 (7 m/s, 4 m/s2), départ arrêté, vers un point lointain :
 - sans ballon (plafond 7), avec ballon K14 (plafond 5,6 = 0,8 x 7), avec ballon R278 (plafond 6,58, part d'accélération 0,76) ;
 - les profils force-vitesse réels (F0 9,47 m/s2 et V0 8,48 m/s sans ballon ; 7,2 et 7,99 avec ballon : recherche/statistiques/12, J Hum Kinet 2026, PMC13551331) ;
 - le profil F-v équivalent au moteur sans ballon (F0, V0 ajustés sur T5 et T20 du moteur), puis avec les rapports réels 0,761 (F0) et 0,942 (V0).
Il affiche le temps pour 5, 10 et 20 m et la vitesse à 0,5, 1, 1,5 et 2 s. Les ratios réels viennent de la recherche citée ; les profils F-v par joueur de champ du moteur sont une lecture, pas une mesure (hypothèse L60-1 du LISEZMOI).
"""
import os
import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import conduite_avec_ballon_lot_60 as c  # noqa: E402
def sprint_r8(plafond,pacc,n=80):
    x=y=vx=vy=0.0; out=[]; d=[0.0]; v=[0.0]
    for i in range(n):
        x,y,vx,vy=c.pas_r8(x,y,vx,vy,(1000.0,0.0),plafond,pacc,True)
        d.append(x); v.append(vx)
    return d,v
def temps(d,dist):
    for i,x in enumerate(d):
        if x>=dist:
            a=d[i-1]; return (i-1+(dist-a)/(x-a))*0.1
def sprint_fv(F0,V0,n=80):
    x=v=0.0; d=[0.0]; vs=[0.0]
    for i in range(n):
        v+=max(0.0,F0*(1-v/V0))*0.1
        x+=v*0.1; d.append(x); vs.append(v)
    return d,vs
d,v=sprint_r8(7.0,1.0)   # sans ballon : plafond 7 (vitesse maximale de R7, attributs 50)
print("R8 sans ballon (plafond 7):",[round(temps(d,k),3) for k in (5,10,20)],"v(0,5 1 1,5 2 s):",[round(v[k],2) for k in (5,10,15,20)])
d,v=sprint_r8(5.6,1.0)
print("R8 K14 avec ballon (5,6):",[round(temps(d,k),3) for k in (5,10,20)],"v:",[round(v[k],2) for k in (5,10,15,20)])
d,v=sprint_r8(6.58,0.76)
print("R8 R278 avec ballon:",[round(temps(d,k),3) for k in (5,10,20)],"v:",[round(v[k],2) for k in (5,10,15,20)])
print("réel mesuré (sources citées plus haut), sans ballon / avec ballon : T5 1.253 / 1.451 s ; T20 3.291 / 3.638 s")
d,v=sprint_fv(9.47/ (8.48) *8.48/1.0,8.48) # F0 = 9.47 m/s2
print("réel sans ballon (FV 9.47/8.48):",[round(temps(d,k),3) for k in (5,10,20)],"v:",[round(v[k],2) for k in (5,10,15,20)])
d,v=sprint_fv(7.2,7.99)
print("réel avec ballon (FV 7.2/7.99):",[round(temps(d,k),3) for k in (5,10,20)],"v:",[round(v[k],2) for k in (5,10,15,20)])
# ajustement du profil FV pour retrouver T5 et T20 du moteur sans ballon (R8, plafond 7)
d0,v0=sprint_r8(7.0,1.0)
t5,t20=temps(d0,5),temps(d0,20)
best=None
for F0 in [x*0.1 for x in range(30,120)]:
    for V0 in [x*0.1 for x in range(60,130)]:
        d,v=sprint_fv(F0,V0)
        e=(temps(d,5)-t5)**2+(temps(d,20)-t20)**2
        if best is None or e<best[0]: best=(e,F0,V0)
print("profil FV équivalent au moteur sans ballon : F0 %.1f V0 %.1f (T5 %.3f T20 %.3f visés)"%(best[1],best[2],t5,t20))
F0,V0=best[1],best[2]
for nom,(f,vv) in {"sans ballon":(F0,V0),"avec ballon (F0 x0.761, V0 x0.942)":(F0*0.761,V0*0.942)}.items():
    d,v=sprint_fv(f,vv)
    print(" ",nom,[round(temps(d,k),3) for k in (5,10,20)],"v:",[round(v[k],2) for k in (5,10,15,20)])

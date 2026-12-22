"""Lot « jeu ouvert » (2026-12-22) : met en tableaux les rapports du programme de mesure gardés dans mesures_jeu_ouvert/
(une ligne ABLATION par rapport, et les parts avec leur intervalle à 95 % de Wilson, lues dans le bloc « MESURES LUES AU
JOURNAL »). Usage : python3 specs/moteur-de-match/calculs/tableau_jeu_ouvert.py. Des constats, jamais des cibles."""
import re,sys,os
R=os.path.join(os.path.dirname(os.path.abspath(__file__)), 'mesures_jeu_ouvert', '')
def lire(nom):
    p=R+nom+'.txt'
    if not os.path.exists(p): return None
    t=open(p,encoding='utf-8').read()
    m=[l for l in t.split('\n') if l.startswith('ABLATION;') and not l.startswith('ABLATION;scenario')]
    if not m: return None
    c=m[-1].split(';')
    d=dict(tirsA=c[4],tirsB=c[5],butsA=c[6],butsB=c[7],p1011=c[8],arr=c[9],av=c[10],centres=c[11],c15=c[12],c30=c[13],fA=c[14],fB=c[15],passes=c[16],p1011p=c[17],sec=c[18])
    def bloc(eq):
        i=t.rfind('  %s (' % eq); return t[i:t.find('ballons reçus', i)]
    for eq in 'AB':
        b=bloc(eq)
        def g(motif):
            x=re.search(motif+r'(?: :)? ([0-9.]+) % \[([0-9.]+) ; ([0-9.]+)\]', b); return (x.group(1), x.group(2), x.group(3)) if x else ('?','?','?')
        d['t1011'+eq]=g('tirs des numéros 10 et 11'); d['arr'+eq]=g("vers l.arrière"); d['c15'+eq]=g('de 15 m ou plus'); d['c30'+eq]=g('de 30 m ou plus')
        x=re.search(r'centres ([0-9.]+) par match', b); d['cen'+eq]=x.group(1) if x else '?'
    return d
def fr(x): return str(x).replace('.',',')
def iv(t): return '%s [%s ; %s]' % tuple(fr(v) for v in t)
def ligne(etiquette, nom):
    d=lire(nom)
    if d is None: return '| %s | (non mesuré) |' % etiquette
    return '| %s | %s / %s | %s / %s | %s | %s | %s / %s | %s | %s | %s / %s | %s | %s |' % (etiquette, fr(d['tirsA']), fr(d['tirsB']), fr(d['butsA']), fr(d['butsB']), iv(d['t1011A']), iv(d['arrA']), fr(d['cenA']), fr(d['cenB']), iv(d['c15A']), iv(d['c30A']), fr(d['fA']), fr(d['fB']), fr(d['passes']), d['sec'])
ENTETE='| Configuration | Tirs A / B | Buts A / B | Tirs des n° 10 et 11, A (%) | Passes vers l\'arrière, A (%) | Centres A / B | Conduites ≥ 15 m, A (%) | Conduites ≥ 30 m, A (%) | Fautes A / B | Passes (2 éq.) | Durée (s) |\n|---|---|---|---|---|---|---|---|---|---|---|'
def table(suffixe, lignes):
    print(ENTETE)
    for e,n in lignes: print(ligne(e, n+suffixe))
CUMUL=[('J0 (audit, sans R164)','J0'),('J1 = J0 + R180 à R184','J1'),('J2 = J1 + R174 à R176','J2'),('J3 = J2 + R177, R179','J3'),('J4 = J3 + R164 (`--avec-jeu-ouvert`)','J4')]
SEULES=[('J0 + R%d seule'%n,'J0+%d'%n) for n in (174,175,176,177,179,180,181,182,183,184)]+[('J4 sans R174','J4-174'),('J1 sans R181','J1-181'),('J1 sans R182','J1-182'),('J1 sans R183','J1-183'),('J1 sans R184','J1-184')]
if __name__=='__main__':
    for s,titre in (('-base','base, graines 1 à 10'),('-diff','differencie, graines 1 à 20')):
        print('\nCUMUL',titre); table(s,CUMUL); print('\nUNE A UNE',titre); table(s,SEULES)

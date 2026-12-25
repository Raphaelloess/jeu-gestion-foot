import json,subprocess,sys,collections,re
base=json.load(open('donnees/situations/banc-tir-essai.json'))
def run(dist,vise,vit,g):
    d=json.loads(json.dumps(base)); d['nom']='banc-tir-tmp'
    for j in d['joueurs']:
        if j['equipe']=='A': j['position']=[105-dist,0]; j['geste']['parametres']['vise_but']=vise; j['geste']['parametres']['vitesse']=vit
        else: j['position']=[103,0]
    json.dump(d,open('donnees/situations/banc-tir-tmp.json','w'))
    subprocess.run(['./simu','situation','banc-tir-tmp','--graine',str(g),'--sans-ouvrir'],capture_output=True)
    out=collections.Counter()
    for l in open('sorties/situations/banc-tir-tmp-%d.journal.jsonl'%g):
        if '"genre":"tir"' in l: t=json.loads(l)['issue']; out['tir_'+t]+=1
        if '"genre":"arret"' in l: out['arret']+=1
        if '"genre":"but"' in l: out['but']+=1
    return out
n=int(sys.argv[1])
for dist in (8,15,22,30):
  for nom,vise,vit in (('centre',[0,0.5],24),('coin',[-2.4,0.5],24)):
    c=collections.Counter()
    for g in range(1,n+1): c+=run(dist,[v for v in vise],vit,g)
    cad=c['tir_cadre']; print(dist,nom,dict(c),'buts/cadrés=%s'%(f"{c['but']/cad:.2f}" if cad else '-'),flush=True)

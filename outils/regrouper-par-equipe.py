"""Fabrique memoire/equipes/<equipe>.md à partir de memoire/seances/.

Un fichier par équipe : tout ce que ses agents ont dit, mot pour mot, séance après séance.
À lancer depuis n'importe où :  python3 outils/regrouper-par-equipe.py
Si le dossier partagé du projet claude.ai existe (/mnt/project-files/), les fichiers y sont aussi copiés.
"""
import os,re,glob,shutil
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))+'/'
PARTAGE='/mnt/project-files/'
S=R+'memoire/seances/'
EQ=[('conception','Conception','chef-game-director',['design']),('technique','Technique','chef-cto',['tech']),('qualite','Qualité','chef-bon-sens',['qualite']),
 ('production','Production','chef-production',['prod']),('recherche-football','Recherche football','chef-recherche',['recherche']),('art-et-audio','Art et Audio','chef-direction-artistique',['art']),
 ('marketing','Marketing','chef-cmo',['marketing']),('business','Business','chef-moneymaker',['finance','business']),('joueurs','Joueurs','chef-supporter',['joueur']),
 ('operations','Opérations','chef-operations',['ops']),('board-sans-equipe','Membres du board sans équipe',None,[])]
def team(agent):
    if agent in ('chef-vision-long-terme','chef-avocat-du-diable'): return 'board-sans-equipe'
    for slug,_,chef,pref in EQ:
        if agent==chef or agent.split('-')[0] in pref: return slug
    return None
out={e[0]:[] for e in EQ}
for d in sorted(glob.glob(S+'*/')):
    sess=os.path.basename(d.rstrip('/'))
    date,sujet=sess[:10],sess[11:].replace('-',' ')
    per={}
    for f in sorted(glob.glob(d+'*.md')):
        a=os.path.basename(f)[:-3]; t=team(a)
        if not t: continue
        s=open(f).read()
        m=re.match(r'# (.*)\n',s); titre=m.group(1) if m else a
        body=s[m.end():] if m else s
        # retire l'en-tête de présentation jusqu'au premier titre de niveau 2, s'il y en a un
        i=body.find('\n## ')
        if i!=-1: body=body[i+1:]
        body=re.sub(r'^(#+) ',lambda k:'#'+k.group(1)+' ' if len(k.group(1))>=2 else '### ',body.strip(),flags=re.M)
        if not m or '(`' not in titre: titre=f"{a}"
        per.setdefault(t,[]).append((0 if a.startswith('chef-') else 1,a,f"### {titre}\n\n{body}\n"))
    for t,items in per.items():
        out[t].append(f"## {date} : {sujet}\n\n"+'\n'.join(x[2] for x in sorted(items)))
os.makedirs(R+'memoire/equipes',exist_ok=True)
partage=os.path.isdir(PARTAGE)
if partage: os.makedirs(PARTAGE+'equipes/',exist_ok=True)
for slug,nom,chef,_ in EQ:
    tete=f"# {'Équipe '+nom if chef else nom}\n\n"+(f"Dirigée par `{chef}`. " if chef else "`chef-vision-long-terme` et `chef-avocat-du-diable`. ")+"Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.\n\n"
    txt=tete+('\n'.join(out[slug]) if out[slug] else "Aucune intervention pour l'instant.\n")
    open(f'{R}memoire/equipes/{slug}.md','w').write(txt)
    if partage: shutil.copy(f'{R}memoire/equipes/{slug}.md',f'{PARTAGE}equipes/{slug}.md')
    print(slug,len(out[slug]),'séance(s)',len(txt))

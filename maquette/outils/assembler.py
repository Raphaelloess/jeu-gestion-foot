"""Assemble la maquette en UN seul fichier HTML (polices en data:, CSS et JS en ligne) pour la publier ou l'envoyer.
Usage : python3 outils/assembler.py sortie.html
Limite : les images 3D (lieux/images/) ne sont pas incluses ; sans elles le décor reste noir."""
import re, sys, base64, os
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
h=open(f"{R}/index.html",encoding="utf-8").read()
def css(m):
    t=open(f"{R}/{m.group(1)}",encoding="utf-8").read()
    t=re.sub(r'url\("\.\./polices/([^"]+)"\)',lambda u:'url("data:font/woff2;base64,'+base64.b64encode(open(f"{R}/polices/{u.group(1)}","rb").read()).decode()+'")',t)
    return "<style>\n"+t+"\n</style>"
h=re.sub(r'<link rel="stylesheet" href="([^"]+)">',css,h)
h=re.sub(r'<script src="([^"]+)"></script>',lambda m:"<script>\n"+open(f"{R}/{m.group(1)}",encoding="utf-8").read().replace("</script","<\\/script")+"\n</script>",h)
h=h.replace("</title>", "</title>\n<meta name=\"claude:search\" content=\"Maquette cliquable v6 d'un jeu de gestion de football : menus sombres, décor 3D visible derrière des panneaux transparents, thème aux couleurs du club.\">", 1)
open(sys.argv[1],"w",encoding="utf-8").write(h); print(len(h)//1024,"Ko")

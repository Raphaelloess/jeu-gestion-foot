"""
Tâche 2.1e (2026-12-12, tech-moteur-physique) : preuve que chaque nouveau test de la variante 2.1e de R57
échoue quand on retire une partie de la règle.

Usage, depuis la racine du dépôt : python3 specs/moteur-de-match/calculs/bascules_2_1e.py <nom>
Noms : a_sans_choix_au_sol, b_point_par_la_formule, c_arret_sans_freinage, d_sans_declencheur, e_sans_plage,
f_temps_lance_par_la_formule, g_en_lair_formule_2_1d ; retouche du 2026-12-12 : h_elan_ignore (n_attente vaut 0 dès
que le joueur est dans le rayon, élan ignoré), i_point_sans_copie_freinee (un point n'est accepté que « là en
attaque »), j_sans_troisieme_cas (sans avance et pas « là en attaque » : il attaque), k_filet_premiere_version (le
filet rejoue la course sans freinage, première entrée, quel que soit le choix), l_attaque_premiere_entree (« là en
attaque » redevient la première entrée de la copie sans freinage dans le rayon de Q).

Le programme remplace UNE ligne du code (jeu/src/Match.Agents.Physique), lance les tests R57 et S2x de
TestsDuBallonJoue, affiche ceux qui échouent, puis remet le fichier tel qu'il était (même en cas d'erreur).
Il ne doit être lancé que sur un dépôt propre ; il s'arrête si la ligne à remplacer n'est pas trouvée.
"""
import os,sys,subprocess,shutil,tempfile
RACINE=os.path.abspath(os.path.join(os.path.dirname(__file__),'..','..','..'))
SAUVE=os.path.join(tempfile.gettempdir(),'bascules_2_1e_sauve.cs')
src=RACINE + '/jeu/src/Match.Agents.Physique/CourseAuBallon.cs'
src2=RACINE + '/jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs'
B={
 'a_sans_choix_au_sol':(src,"joueur.ChoixDeCourseAuBallon = ChoixDeCourseAuSol(la, attente, p.K, _margeAttente);","joueur.ChoixDeCourseAuBallon = JoueurSurLeTerrain.Attaque;"),
 'b_point_par_la_formule':(src,"if (!EstUnPointDAcces(la, attente)) continue;","if (Acces(i, x, y) > k * DureeDuPas + MargeDeCalcul) continue;"),
 'c_arret_sans_freinage':(src,'if (m.Rang >= 0) Envoyer(m.Rang, ballon.X, ballon.Y, "ballon_libre", sansFreinage: false);','if (m.Rang >= 0) Envoyer(m.Rang, ballon.X, ballon.Y, "ballon_libre", sansFreinage: true);'),
 'd_sans_declencheur':(src,"if (encoreLa)","if (true)"),
 'e_sans_plage':(src2,"if (!(_margeAttente >= 0.0 && _margeAttente <= 1.0))","if (false)"),
 'f_temps_lance_par_la_formule':(src,"        double d0 = Distance(vu.X, vu.Y, x, y);\n        if (d0 <= _controleRayon) return 0;","        double d0 = Distance(vu.X, vu.Y, x, y);\n        if (d0 <= _controleRayon) return 0;\n        { double t = DureeDeCourse(d0 - _controleRayon, AccelerationMaximale(vu), VitesseMaximale(vu)); long nf = (long)(t / DureeDuPas - 1e-9) + 1; return nf <= limite ? (int)nf : null; }"),
 'g_en_lair_formule_2_1d':(src,"joueur.ChoixDeCourseAuBallon = ChoixDeCourse(NAttente(etat, photo.Joueurs[i], chuteX, chuteY, pasDuVol), vol, _margeAttente);","joueur.ChoixDeCourseAuBallon = Acces(i, chuteX, chuteY) <= vol + MargeDeCalcul ? JoueurSurLeTerrain.Attend : JoueurSurLeTerrain.Attaque;"),
 # Retouche du 2026-12-12 (tests 12 à 15).
 'h_elan_ignore':(src,"        if (k < 0) return null;\n","        if (k < 0) return null;\n        if (Distance(vu.X, vu.Y, qx, qy) <= _controleRayon) return 0;\n"),
 'i_point_sans_copie_freinee':(src,"public static bool EstUnPointDAcces(bool laEnAttaque, int? nAttente) => laEnAttaque || nAttente != null;","public static bool EstUnPointDAcces(bool laEnAttaque, int? nAttente) => laEnAttaque;"),
 'j_sans_troisieme_cas':(src,"return laEnAttaque ? JoueurSurLeTerrain.Attaque : JoueurSurLeTerrain.Attend;","return JoueurSurLeTerrain.Attaque;"),
 'k_filet_premiere_version':(src,"if (encoreLa)","if (r < 1 || PasLance(etat, vu, garde.X, garde.Y, false, r) != null)"),
 'l_attaque_premiere_entree':(src,"        if (k < 1) return false;\n        var segment","        if (k < 1) return false;\n        if (true) return PasLance(etat, vu, qx, qy, false, k) != null;\n        var segment"),
}
nom=sys.argv[1]
f,a,b=B[nom]
s=open(f,encoding='utf-8').read()
assert s.count(a)==1,(nom,a)
shutil.copy(f,SAUVE)
open(f,'w',encoding='utf-8').write(s.replace(a,b))
try:
    r=subprocess.run(['dotnet','test','-c','Release','--filter','FullyQualifiedName~TestsDuBallonJoue.R57|FullyQualifiedName~TestsDuBallonJoue.S2'],cwd=RACINE + '/jeu/tests',capture_output=True,text=True,timeout=1200)
    out=r.stdout
    fails=[l.strip()[:110] for l in out.splitlines() if l.strip().startswith('Failed ') and 'Failed!' not in l]
    tot=[l for l in out.splitlines() if 'Passed!' in l or 'Failed!' in l]
    errs=[l for l in out.splitlines() if ' error ' in l][:3]
    print('==',nom); print('\n'.join(errs)); print('\n'.join(fails)); print('\n'.join(tot))
finally:
    shutil.copy(SAUVE,f)

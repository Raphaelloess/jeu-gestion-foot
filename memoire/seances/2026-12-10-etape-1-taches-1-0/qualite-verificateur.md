VERDICT : ACCEPTÉ, avec trois remarques mineures.

FAIT : tout relancé. verifier 370/370 ; graines 42, 7, 43 : empreintes attendues ; lot 1000 : 6 verts sur 6, seuils c67e.842e.f72c, tableau identique au LISEZMOI. agents.json : 183 valeurs, comparées par programme à la spécification (aucun écart de nom ni de valeur) ; dix relues à la main, unités conformes. nettoyer (copie /tmp) : ne vide que sorties/, liens symboliques retirés sans toucher leurs cibles. Valeur faussée dans loi-normale.json et valeur retirée d'agents.json : tests rouges. Messages (moteur inconnu ou non construit, situation) : français, exemple, code 1, sans trace. Aucun vrai nom dans donnees/.

ÉCARTS :
- `situation immobile` propose en exemple la commande qui vient d'échouer.
- Le test des 183 valeurs affiche un message brut (« Values differ »), sans consigne.
- Le nom réservé lève une InvalidOperationException non capturée par Application.cs : « ERREUR IMPRÉVUE » avec trace si un jour la commande l'atteint.

NON VÉRIFIÉ : départ refusé et nom réservé (inatteignables en commande, non déclenchés) ; avertissement 2 Go ; Mac et Windows ; intégrité de tests/references/ (pas de git, seulement via tests verts) ; unités des 173 autres valeurs.

FICHIERS : qualite/rapports/2026-12-10-verification-etape-1-taches-1-0.md. Copie /tmp supprimée, sorties/ vidé. Aucun commit.

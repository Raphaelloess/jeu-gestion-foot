# chef-cto, relecture de la tâche P14 (résumé du CEO, l'agent ne peut pas écrire)

## Relecture

Verdict : accepté avec retouches (fusionnable après la retouche 1). Relu sur les fichiers, sans rien lancer ; s'appuie sur la vérification des empreintes 42 et 18 par le CEO.
- `PasDeLaCopie` reprend `DeplacerLeJoueur` à l'identique (mêmes opérations, même ordre) ; raccourcis de portée exacts ; raccourci « resserré » exact tant que `deplacement.part_demarrage` ≥ 0 (contrôlé au chargement) ; racine carrée évitée exacte.
- Retouches : (1, bloquante) le test P14 ne couvre pas le raccourci resserré (`porteeBornee`, l. 585-598) : le sortir dans une fonction et le tester contre la lecture lente ; (2) renvoi croisé dans le commentaire de `DeplacerLeJoueur` vers `PasDeLaCopie` ; (3) `Ouverture` recopie `DistanceAuSegment` dans Placement.cs : test d'égalité ou renvoi croisé ; (4) écrire l'hypothèse « part_demarrage ≥ 0 » dans le commentaire de `GainDeVitesseParPas` ; (5, mineur) `LimitesDe(vu)` calculé deux fois, méthodes de référence publiques marquées « test seulement ».
- Risque : gain mesuré sur 4 cœurs du cloud ; à remesurer sur le Mac (`time ./simu lot --matchs 100`).

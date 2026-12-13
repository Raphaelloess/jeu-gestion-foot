# chef-cto, relecture de P12 et P11 (résumé du CEO, l'agent ne peut pas écrire)

## Relecture

Verdict : acceptés avec retouches, aucune bloquante (lecture du code seule).
- Le moment mesuré est le bon (pas d'avant la frappe) ; les « 146 / 9 » de `tirs_du_match.py` sont un artefact (défenseurs lus 3 à 7 pas plus tard).
- Même triangle en C# et dans la page (formule, poteaux ± 3,66 m, sens de la période, gardien exclu). Écart possible : le C# prend la dernière trame avant le tir, la page interpole à `pas - 1`.
- Retouches : R1 en-tête de `DefenseDesTirs.cs` (« même définition que le script », faux) ; R2 script `tirs_du_match.py` à corriger ou marquer périmé, et le diagnostic ; R3 le tampon de 16 trames exclut les tirs au vol long (biais sur les tirs lointains) ; R4 l'essai Playwright doit comparer la page aux chiffres de `./simu match` ; R5 légende « mesure prise au pas d'avant la frappe » quand le cône est figé.
- À savoir avant l'axe : `LePorteurDecide.cs` (ligne 325) pénalise déjà le tir par un terme de cône (`TirPerteCone`) ; si c'est l'occupation du cône, « 100 % ouverts » mêle défense absente et choix du tireur.

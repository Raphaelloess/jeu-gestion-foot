# tech-architecte : désignation au plan et reprises (rapport rendu, mot pour mot)

FAIT : les quatre points sont traités dans `/home/user/jeu-gestion-foot/technique/plan-technique.md`, section « L'étape 2 du moteur » seulement. Rien lancé dans `jeu/`, rien écrit dans `specs/`, aucun git.

1. **Désignation.** Ligne 2.2a : `Match.Agents (MoteurAgents.cs)` ajouté aux modules. Nouveau point 6 du « Détail ordonné de 2.2a » :
   - `Preparer` rend, à côté de l'annonce de phase, une annonce par équipe : les cinq champs de `DesignationVue` en numéros, ou « plus de désignation ».
   - La boucle construit un `DesignationDuDefenseur` et l'écrit dans `EtatDuMatch.DesignationDeA` ou `DesignationDeB`, aux deux appels de `Preparer`.
   - Entre deux pas, la seule mémoire est l'état, relu par la photo.
   - Deux commentaires de `EtatDuMatch.cs` sont à corriger par 2.2a.
2. **Ordre des lignes.** Le contrat était déjà au plan (« Le journal de match », « Le format »). J'ai ajouté un rappel dans l'étape 2, avec les garanties de la section 6.3 et l'ordre `duel`, `faute`, `ballon_mort`, `phase`.
3. **2.1b, 2.1c, 2.1d.** Trois lignes au tableau des tâches, trois au tableau des lectures, un paragraphe : ordre, ce qui peut changer ou non, ce que 2.1d attend.
4. **LISEZMOI.** Il annonce « 933 sur 933 » aux lignes 22 et 326, sans autre compte : rien de faux vu. Je n'ai pas lancé `./simu verifier`.

À VALIDER (CTO) :
- La remise à vide des désignations à l'ouverture d'une période est ma proposition, marquée comme telle.
- Si Raphaël répond A, j'ai écrit que 2.1d se réduit aux deux commentaires périmés.

CE QUI RESTE, hors section donc non touché :
- L'historique du plan n'a pas de ligne pour cette retouche.
- « À VALIDER PAR RAPHAËL », point 5, dit encore « dix tâches ».

COMMENT VÉRIFIER : lire les lignes 892 à 894, 927 à 940 et 949 à 954 du plan.

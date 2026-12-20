FAIT : le lot 2 est révisé en « sortir ou tenir », sur le retour de Raphaël et ses principes (fiche 09). R119 à R122 sont gardées, R120 est précisée (la passe la plus dangereuse d'abord, sinon l'intérieur si le porteur est sur un côté) et trois règles sont ajoutées. R123 : un défenseur de la ligne ne sort pas si le point de rencontre est à plus de 5 m devant elle au cran 3 (contre « trop tôt »). R124 : celui qui sort ralentit en approchant, sans lâcher un porteur qui file (contre « trop fort »). R125 : la ligne se resserre derrière un de ses membres qui sort, à 10 m au plus entre voisins ; les latéraux rentrent et peuvent couvrir.
Il y a sept interrupteurs. S71 à S75 sont gardées, S75 est récrite, et S76 (trop tôt ou tenu), S77 (cadrer sans se jeter) et S78 (les latéraux) sont ajoutées. Chaque scène a une variante où l'autre joueur bouge.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md (révisé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (renvoi sous R79 mis à jour)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (renvoi R119 à R125)

COMMENT VÉRIFIER : lire « En bref » (une ligne par morceau du retour), puis S76, S77 et S78 en section 6. Chacune oppose la règle allumée à la règle éteinte. Exemple : dans S76, le central reste dans la ligne et le milieu presse ; éteinte, il sort à 7 m devant ses partenaires. Une fois le lot codé, `./simu match --graine 42` et `--graine 18`, lot 2 éteint, doivent rendre `6adb.4c65.52ef` et `6902.564c.223a`.

À VALIDER PAR RAPHAËL (A à H gardés, I à M nouveaux) :
I. 5 m de profondeur au cran 3, qui varie avec effort_pressing (2,5 m au cran 1 et 7,5 m au cran 5).
J. S75 : avec 5 m, le central ne sort plus sur l'avant-centre qui décroche à 8 m. C'est un milieu qui sort, et B10 n'est plus fermé. Raphaël choisit à l'œil entre S75 et `s75-sans-profondeur`. La valeur n'est pas fixée sur cette seule scène.
K. Le moteur ne punit pas une approche rapide (pas d'orientation du corps, la feinte ne lit pas la vitesse) : R124 change seulement le temps d'arrivée.
L. R125 passe après R122 : le latéral lâche l'ailier près de la touche pour garder l'axe (lecture du principe collectif 1 et de A15).
M. La rotation vers l'intérieur n'est gardée que si le programme montre un effet sur le porteur (S72 `cote`).

CE QUI RESTE AVANT DE CODER :
- Rejouer les exemples 1 à 3 du diagnostic (section 8, point 2). Nouveau critère (iv) : à quelle profondeur le central va chercher le porteur.
- Remesurer le signal 3 avec la mesure de R115 (`qualite-realisme`) et relever la profondeur des sorties, lot 2 éteint.
- `calculs/declenchement_pression.py` (`design-technique`) doit confirmer les nombres faits à la main, en particulier S72 `cote`, S75 au pas 41, S76 `il-avance`, S77 et S78.
- Si le lot 1 est désormais allumé par défaut, relever ses empreintes.
- Les sept valeurs nouvelles sont sans source (points 11 à 15). Trois questions sont ajoutées pour `recherche-tactique` (vii à ix).
- Lots 3 et 4 : non spécifiés. La section 7 liste ce qui dépend de R123, R124 et R125.

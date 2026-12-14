# Consigne de tech-outils : mesures de la défense des tirs (2026-12-14)

Le CTO (`memoire/seances/2026-12-13-defense-de-l-axe/chef-cto.md`, ligne 9 (i)) et design-tactique (`memoire/seances/2026-12-14-retouche-de-l-axe/design-tactique.md`, tour 1, ligne 10, et tour 2, ligne 3 (2)) demandent d'ajouter au bloc « Défense des tirs » de `./simu match` et du lot (`jeu/src/Mesures/DefenseDesTirs.cs`, que tu as écrit) ce qui départage les causes, **sur les positions réelles**. Ce sont des signaux, jamais des cibles ; le moteur ne change pas (empreintes graine 42 `b26e.c395.8c36` et 18 `1387.191d.1fbc` inchangées).

Mesures :
1. Triangle **une seconde avant** le tir (en plus de celui du pas d'avant la frappe).
2. Au tir : nombre de joueurs de l'équipe qui défend en `cadrage`, `couverture`, `fermeture_axe`, `marquage`, et distance qui leur reste jusqu'à leur cible (moyenne).
3. Temps entre la réception du ballon par le tireur et sa frappe ; part des tirs pris juste après une passe reçue dans la zone de danger.
4. Part des tirs où le ballon est plus bas que la ligne défensive visée.
5. Pour chaque tir contré : équipe et motif du contreur, distance du contreur à la trajectoire au départ du tir.
6. Distance réelle du tireur au défenseur le plus proche une seconde avant sa réception ; nombre d'attaquants de la zone de danger dont le défenseur le plus proche est à plus de 8 m au moment du tir.
Affichage court et lisible par Raphaël (qui ne code pas) ; tests ; `./simu verifier` tout vert (1 249 avant). Ne commite pas, ne pousse pas.

Format du rapport (imposé) : 8 lignes au plus, numérotées : FAIT, FICHIERS, TESTS, EMPREINTES (inchangées ?), LE BLOC SUR LE MATCH 42 (recopié), CE QUE RAPHAËL PEUT VOIR. Écris ton rapport mot pour mot dans `memoire/seances/2026-12-14-retouche-de-l-axe/tech-outils.md`, sous un titre `# tech-outils : mesures de la défense des tirs (2026-12-14)` puis `## Tour 1`.

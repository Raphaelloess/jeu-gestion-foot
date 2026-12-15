/* CONFIG DES DÉCORS : quel rendu 3D précalculé sert quel écran.
   Le jeu cherche lieux/images/<lieu>__<moment>__<meteo>__<ambiance>.jpg (règle de conception/maquettes-ecrans/v5/direction-rendus-3d.md §4)
   et se replie sur l'image la plus proche du même lieu. Les décors dessinés en SVG de la v5 sont abandonnés. */
JG.donnees.lieux = {
  // Vocabulaire des fichiers image : moment (matin|apresmidi|soir), météo (degage|couvert|pluie), ambiance (neutre|victoire|defaite).
  nomImage: function (lieu, e) {
    var m = { "matin": "matin", "apres-midi": "apresmidi", "soir": "soir", "nuit": "soir" }[e.moment];
    var me = { degage: "degage", couvert: "couvert", pluie: "pluie", gel: "couvert" }[e.meteo];
    var dispo = JG.donnees.lieuxImages || [], ambs = [e.ambiance || "neutre", "neutre", "defaite", "victoire"];
    var momentsVoisins = { matin: ["matin", "apresmidi", "soir"], apresmidi: ["apresmidi", "matin", "soir"], soir: ["soir", "apresmidi", "matin"] }[m];
    var meteos = [me, "couvert", "degage", "pluie"], i, j, k, n;
    // Repli (direction-rendus-3d.md §3) : image exacte, même moment autre météo, moment voisin, n'importe quelle image du lieu.
    for (i = 0; i < momentsVoisins.length; i++) for (j = 0; j < meteos.length; j++) for (k = 0; k < ambs.length; k++) {
      n = lieu + "__" + momentsVoisins[i] + "__" + meteos[j] + "__" + ambs[k] + ".jpg";
      if (dispo.indexOf(n) >= 0) return "lieux/images/" + n;
    }
    for (i = 0; i < dispo.length; i++) if (dispo[i].indexOf(lieu + "__") === 0) return "lieux/images/" + dispo[i];
    return null;
  },
  // Une ligne par écran : quel décor 3D (les écrans sans rendu propre empruntent celui d'un lieu proche).
  decors: ["bureau", "terrain", "vestiaire-casiers", "vestiaire-causerie", "cellule", "banc"],
  ecranVersDecor: {
    messages: "bureau", actualites: "bureau", calendrier: "bureau", tactique: "bureau", transferts: "bureau", finances: "bureau", infos: "bureau",
    entrainement: "terrain", effectif: "vestiaire-casiers", causerie: "vestiaire-causerie", medical: "vestiaire-casiers",
    recrutement: "cellule", match: "banc", banc: "banc"
  }
};

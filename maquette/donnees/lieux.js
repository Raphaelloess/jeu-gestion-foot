/* CONFIG DES LIEUX : quel décor sert quel écran, et dans quel état.
   La couche LIEU est remplaçable sans toucher l'objet de travail ni le système :
   - mode "svg"    : le décor est fabriqué par lieux/<module>.js (dessin 2D, direction C) ;
   - mode "images" : le décor est l'image  lieux/<lieu>__<moment>__<meteo>__<ambiance>.jpg
                     (règle de nommage de direction-rendus-3d.md §4) ; si le fichier manque,
                     le module SVG sert de repli (jamais d'erreur).
   Les rendus 3D ont été testés et refusés par le CEO ; la clé `image` reste pour un remplacement futur. */
JG.donnees.lieux = {
  mode: "images",   // "images" : rendus 3D précalculés (lieux/images/), repli sur le décor SVG ; "svg" : dessins 2D seulement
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
  // Décors disponibles : module = nom dans JG.lieux ; sur le plan du club : noeud.
  decors: {
    "bureau":             { module: "bureau", noeud: "bureau" },
    "terrain":            { module: "terrain", noeud: "terrain" },
    "vestiaire-casiers":  { module: "vestiaire", variante: "casiers", noeud: "vestiaire" },
    "vestiaire-causerie": { module: "vestiaire", variante: "causerie", noeud: "vestiaire" },
    "cellule":            { module: "cellule", noeud: "cellule" },
    "banc":               { module: "banc", noeud: "stade" },
    "salle-video":        { module: "generique", variante: "salle-video", noeud: "salle-video" },
    "presidence":         { module: "generique", variante: "presidence", noeud: "presidence" },
    "infirmerie":         { module: "generique", variante: "infirmerie", noeud: "infirmerie" }
  },
  // Une ligne par écran : quel décor.
  ecranVersDecor: {
    messages: "bureau", actualites: "bureau", calendrier: "bureau",
    entrainement: "terrain", effectif: "vestiaire-casiers", causerie: "vestiaire-causerie",
    recrutement: "cellule", match: "banc", banc: "banc",
    tactique: "salle-video", transferts: "presidence", finances: "presidence", infos: "presidence", medical: "infirmerie"
  },
  // Plan du club (§1.1) : noeuds (x,y sur une grille 0-4 / 0-4), arêtes et type de transition.
  plan: {
    noeuds: {
      "cellule": { nom: "Cellule", x: 0, y: 0 }, "salle-video": { nom: "Salle vidéo", x: 2, y: 0 }, "presidence": { nom: "Présidence", x: 4, y: 0 },
      "bureau": { nom: "Bureau", x: 0, y: 1.6 }, "couloir": { nom: "Couloir", x: 2, y: 1.6 }, "infirmerie": { nom: "Infirmerie", x: 4, y: 1.6 },
      "vestiaire": { nom: "Vestiaire", x: 2, y: 2.8 }, "stade": { nom: "Stade", x: 4, y: 2.8 }, "terrain": { nom: "Terrain", x: 1, y: 4 }
    },
    aretes: [
      ["bureau", "couloir", "porte", 180], ["cellule", "couloir", "porte", 180], ["salle-video", "couloir", "porte", 180],
      ["presidence", "couloir", "porte", 180], ["infirmerie", "couloir", "porte", 180], ["vestiaire", "couloir", "porte", 180],
      ["bureau", "terrain", "sortir", 300], ["vestiaire", "terrain", "sortir", 260], ["vestiaire", "stade", "tunnel", 340]
    ],
    plafond: 380
  }
};

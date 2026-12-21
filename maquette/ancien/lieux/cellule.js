/* Décor : la cellule de recrutement. Mur de liège, carte punaisée de l'Armorie (épingles = clubs suivis), classeurs.
   Les épingles sont les seuls éléments du décor qui réagissent à la souris (infobulle native). */
JG.lieux.cellule = {
  fabriquer: function (e) {
    var C = JG.lieux.commun, tard = e.moment === "soir" || e.moment === "nuit", x = e.extras || {};
    var p1 = C.r(0, 0, 1920, 1032, "liege") + C.tr(0, 0, 1920, 1032, ".12", "tr-g") + C.r(0, 0, 1920, 50, "mur2") +
      // lanterneau
      C.r(780, 0, 360, 90, "cadre") + C.r(792, 0, 336, 80, "ciel") + C.tr(792, 0, 336, 80, ".2") + C.r(954, 0, 8, 80, "cadre") +
      (e.meteo === "pluie" ? C.pluie("clip-lan", 792, 0, 336, 80, 36, 13) : "") +
      // étagère de classeurs
      C.r(1480, 130, 420, 14, "bois");
    var cl = ["#7a3b2e", "#34404a", "#8a7b4f", "#4b5a45", "#5b3d3a", "#2f3a42", "#7e6a3d"];
    for (var i = 0; i < 12; i++) p1 += C.r(1494 + i * 33, 40 + (i % 3) * 6, 28, 90 - (i % 3) * 6, "classeur", 'style="fill:' + cl[i % cl.length] + '"') + C.r(1500 + i * 33, 60, 16, 24, "etiquette");
    p1 += C.r(1480, 330, 420, 14, "bois");
    for (var j = 0; j < 11; j++) p1 += C.r(1494 + j * 35, 240 + (j % 2) * 8, 30, 90 - (j % 2) * 8, "classeur", 'style="fill:' + cl[(j + 3) % cl.length] + '"');
    // Carte punaisée : cinq pays fictifs en papiers découpés, noms en capitales, épingles = clubs suivis (la mission de repérage colore l'épingle de la Dravie).
    var RD = JG.donnees.recrutement, mission = x.missionEnCours;
    var p2 = '<g transform="translate(70 70) rotate(-1.5) scale(.82)">' + C.r(0, 0, 780, 410, "papier") + C.tr(0, 0, 780, 410, ".1", "hach");
    RD.regions.forEach(function (r, i) { p2 += C.p(r.d, "pays pays" + i + (r.club ? " pays-club" : "")) + C.tr(60, 30, 690, 360, ".05", "tr-g").replace("<rect", "<rect style=\"pointer-events:none\""); });
    RD.regions.forEach(function (r) { p2 += '<text x="' + r.tx + '" y="' + r.ty + '" class="pays-nom">' + r.nom + '</text>'; });
    p2 += C.p("M60 30 L700 30", "pliure") + '<rect x="0" y="0" width="780" height="410" fill="none" class="cadre-carte"/>';
    RD.pins.forEach(function (p) {
      var actif = mission && p.region === "dravie";
      p2 += '<g transform="translate(' + p.x + ' ' + p.y + ')" class="epingle' + (actif ? " active" : "") + '" style="pointer-events:all"><title>' + p.nom + " : " + p.joueurs + (p.joueurs > 1 ? " joueurs suivis" : " joueur suivi") + (actif ? " (mission confiée)" : "") + '</title><circle r="16" fill="transparent"/><path d="M0 8 L0 24" class="aiguille"/><circle r="9" class="tete"/><circle r="3" cx="-3" cy="-3" class="reflet-t"/><text x="14" y="-8" class="pin-nom">' + p.nom + '</text></g>';
    });
    p2 += '</g>';
    // fil rouge de la carte (Rivasol) vers la photo de Velasco
    p2 += '<path d="M' + (240 * .82 + 70 + 4) + ' ' + (232 * .82 + 70) + ' C 500 120, 640 90, 800 120" class="fil-rouge"/>';
    // photos agrafées : silhouettes tramées, légende à la main
    var photos = [[780, 84, -4, "Velasco", 0], [915, 100, 3, "Hrabal", 1], [1050, 78, -2, "Benaïssa", 2], [1185, 96, 4, "Sangaré", 3]];
    photos.forEach(function (ph) {
      var v = ph[4], tete = [[55, 40, 15], [52, 42, 14], [58, 38, 16], [54, 41, 14]][v], ep = ["M18 84 C20 64 36 58 55 58 C74 58 90 64 92 84 Z", "M14 84 C18 68 30 60 52 60 C72 60 92 66 94 84 Z", "M20 84 C22 62 40 56 58 56 C78 56 92 66 90 84 Z", "M16 84 C20 66 34 60 54 60 C76 60 90 64 94 84 Z"][v];
      p2 += '<g transform="translate(' + ph[0] + ' ' + ph[1] + ') rotate(' + ph[2] + ')">' + C.r(0, 0, 112, 128, "papier") + C.r(8, 8, 96, 86, "photo-fond") +
        '<path d="' + ep + '" transform="translate(0 8)" class="photo-sil"/><circle cx="' + tete[0] + '" cy="' + (tete[1] + 8) + '" r="' + tete[2] + '" class="photo-sil"/>' + C.tr(8, 8, 96, 86, ".35", "hach") +
        '<text x="56" y="118" text-anchor="middle" class="legende">' + ph[3] + '</text>' +
        '<rect x="30" y="-3" width="22" height="6" class="agrafe"/><rect x="66" y="-3" width="22" height="6" class="agrafe"/></g>';
    });
    var p3 = C.r(0, 760, 1920, 272, "bois") + C.r(0, 760, 1920, 10, "bois2") + C.tr(0, 760, 1920, 40, ".22") +
      C.p("M1800 790 L1790 700 L1740 660", "fil") + C.p("M1704 648 L1770 624 L1790 668 L1730 690 Z", tard ? "lampe-on" : "lampe") +
      '<g transform="translate(1640 940) rotate(-12)">' + C.r(0, 0, 90, 62, "classeur", 'style="fill:#7a3b2e"') + C.r(10, 12, 70, 20, "etiquette") + '</g>' +
      '<g transform="translate(1330 905) rotate(6)">' + C.r(0, 0, 140, 90, "metal") + C.r(8, 8, 124, 40, "papier") + C.tr(8, 8, 124, 40, ".2", "hach") + '</g>';
    return C.couches(p1, p2, p3);
  }
};

/* Décor : le vestiaire. Variante « casiers » (écran Effectif) et « causerie » (écran Causerie, jour de match). */
JG.lieux.vestiaire = {
  fabriquer: function (e, variante) {
    if (variante === "causerie") return JG.lieux.vestiaire.causerie(e);
    var C = JG.lieux.commun, victoire = e.ambiance === "victoire", matin = e.moment === "matin", jm = variante === "causerie";
    var p1 = C.r(0, 0, 1920, 1032, "mur2") + C.tr(0, 0, 1920, 90, ".3");
    // rangée de casiers
    for (var i = 0; i < 17; i++) {
      var x = 20 + i * 113, h = 440 + (i % 3) * 6, vide = i === 4;
      p1 += C.r(x, 130, 104, h, vide ? "casier-vide" : "casier") + C.r(x + 8, 146, 88, 22, "casier2") + C.tr(x + 12, 150, 80, 14, ".55", "tr-c") +
        C.r(x + 36, 190, 32, 10, "metal") + (vide ? "" : C.r(x + 22, 250, 60, 80, "casier2") + C.tr(x + 22, 250, 60, 80, ".18"));
      if (!vide) p1 += C.r(x + 30, 205, 44, 16, "etiquette") + C.tr(x + 30, 205, 44, 16, ".35");
    }
    p1 += C.tr(0, 130, 1920, 90, ".18", "hach");
    if (jm) p1 += C.r(1560, 40, 300, 60, "ciel") + C.r(1560, 40, 300, 6, "cadre") + C.r(1560, 94, 300, 6, "cadre") + C.r(1706, 40, 8, 60, "cadre") + C.p("M1580 100 L1640 100 L1700 400 L1560 400 Z", "soleil-bas");
    p1 += C.r(0, 0, 1920, 36, "lampe-pl") ;
    var p2 = C.r(0, 700, 1920, 332, "carrelage") + C.tr(0, 700, 1920, 332, ".16", "hach") + C.r(0, 696, 1920, 8, "metal");
    for (var b = 0; b < 4; b++) p2 += C.r(60 + b * 470, 840, 400, 22, "bois") + C.r(80 + b * 470, 862, 12, 70, "metal") + C.r(370 + b * 470, 862, 12, 70, "metal");
    if (e.meteo === "pluie") p2 += '<path d="M200 980 q60 -14 120 0 M700 990 q70 -12 130 0 M1240 982 q60 -12 120 0" class="flaque"/>';
    // sacs et serviettes le matin ; vestiaire vide l'après-midi (entraînement)
    var p3 = "";
    if (matin || jm) p3 += C.r(120, 800, 90, 40, "sac") + C.r(580, 806, 70, 34, "sac") + C.r(1020, 800, 80, 40, "serviette") + C.r(1500, 810, 100, 30, "serviette");
    if (e.meteo === "pluie") p3 += '<g class="chaussures"><path d="M300 1000 l40 -14 l28 6 l-6 14 Z M1260 1002 l40 -14 l28 6 l-6 14 Z" class="boue"/></g>';
    if (jm || matin) {
      var pose = victoire ? "debout" : "penche";
      [[330, 880], [470, 880], [820, 880], [960, 880], [1300, 880], [1440, 880]].forEach(function (p, k) {
        p3 += C.sil(p[0], victoire ? 940 : p[1], victoire ? .95 : 1, { pose: victoire ? "debout" : "penche", classe: victoire ? "cause c" + (k % 3) : "", chas: null });
      });
      if (jm) p3 += C.p("M1700 560 L1740 548 L1744 700 L1706 704 Z", "grenat") + C.p("M1750 560 L1790 552 L1794 704 L1756 700 Z", "grenat");
    }
    return C.couches(p1, p2, p3);
  },
  /* Causerie : la partie basse du vestiaire reste visible sous la feuille et le tableau. Casiers ouverts avec maillots grenat et crampons,
     horloge, bancs de bois avec joueurs assis, sacs, serviettes, bouteilles, carrelage. Tout en aplats et en trame. */
  causerie: function (e) {
    var C = JG.lieux.commun, victoire = e.ambiance === "victoire", i;
    var p1 = C.r(0, 0, 1920, 1032, "mur2") + C.tr(0, 0, 1920, 100, ".3") + C.r(0, 0, 1920, 36, "lampe-pl");
    for (i = 0; i < 17; i++) {
      var x = 20 + i * 113, vide = i === 4, ouvert = i % 3 === 0 && !vide;
      p1 += C.r(x, 300, 104, 440, vide ? "casier-vide" : "casier") + C.r(x + 8, 316, 88, 22, "casier2") + C.tr(x + 12, 320, 80, 14, ".55", "tr-c") + C.r(x + 36, 360, 32, 10, "metal") + C.r(x + 30, 380, 44, 16, "etiquette");
      p1 += C.r(x + 14, 440, 76, 6, "casier-vide") + C.r(x + 14, 600, 76, 6, "casier-vide") + '<path d="M' + (x + 20) + ' 470 h64 M' + (x + 20) + ' 480 h64 M' + (x + 20) + ' 490 h64" class="aeration"/>';
      if (ouvert) p1 += '<path d="M' + (x + 104) + ' 300 L' + (x + 142) + ' 316 L' + (x + 142) + ' 724 L' + (x + 104) + ' 740 Z" class="porte-ouverte"/>' + C.r(x + 12, 400, 80, 330, "casier-vide") +
        '<path d="M' + (x + 22) + ' 410 L' + (x + 40) + ' 404 L' + (x + 52) + ' 416 L' + (x + 64) + ' 404 L' + (x + 82) + ' 410 L' + (x + 78) + ' 470 L' + (x + 26) + ' 470 Z" class="chas-manteau"/>' +
        '<path d="M' + (x + 24) + ' 700 l16 -24 l22 0 l8 14 l-6 14 Z" class="crampon"/>';
    }
    // horloge murale et tableau d'affichage
    p1 += '<circle cx="960" cy="150" r="52" class="horloge"/><path d="M960 150 L960 114 M960 150 L984 160" class="aiguilles"/>' + C.r(1180, 96, 220, 130, "cadre") + C.r(1190, 106, 200, 110, "papier") + C.tr(1190, 106, 200, 110, ".4", "hach");
    var p2 = C.r(0, 730, 1920, 302, "carrelage") + C.r(0, 726, 1920, 10, "metal");
    for (i = 0; i < 17; i++) p2 += '<path d="M' + (i * 120) + ' 736 L' + (i * 120 - 40) + ' 1032" class="joint-carrelage"/>';
    for (i = 0; i < 4; i++) p2 += '<path d="M0 ' + (790 + i * 70) + ' L1920 ' + (790 + i * 70) + '" class="joint-carrelage"/>';
    // deux bancs de bois, longs, avec pieds
    for (var b = 0; b < 2; b++) p2 += C.r(40 + b * 960, 880, 880, 26, "bois") + C.r(40 + b * 960, 906, 880, 8, "bois2") + C.r(90 + b * 960, 914, 14, 84, "metal") + C.r(450 + b * 960, 914, 14, 84, "metal") + C.r(820 + b * 960, 914, 14, 84, "metal");
    var p3 = '';
    // joueurs assis (maillot grenat) ou debout si victoire ; tailles et attitudes variées
    [[200, 892, 1.15, "assis"], [330, 894, 1.0, "penche"], [560, 892, 1.2, "assis"], [1000, 892, 1.05, "penche"], [1180, 894, 1.15, "assis"], [1420, 892, 1.0, "penche"], [1640, 892, 1.2, "assis"]].forEach(function (q, k) {
      p3 += C.sil(q[0], victoire ? 1000 : q[1], victoire ? 1.0 : q[2], { pose: victoire ? "debout" : q[3], classe: victoire ? "cause c" + (k % 3) : "", chas: "manteau" });
    });
    p3 += C.r(420, 836, 100, 46, "sac") + C.r(430, 830, 80, 8, "metal") + C.r(760, 846, 86, 34, "serviette") + C.r(1100, 838, 96, 42, "sac") + C.r(1330, 850, 90, 30, "serviette") +
      '<rect x="700" y="850" width="14" height="30" class="bouteille"/><rect x="1260" y="850" width="14" height="30" class="bouteille"/>' +
      '<path d="M260 1004 l34 -12 l24 5 l-6 14 Z M520 1010 l34 -12 l24 5 l-6 14 Z M880 1006 l34 -12 l24 5 l-6 14 Z M1500 1008 l34 -12 l24 5 l-6 14 Z" class="crampon"/>';
    if (e.meteo === "pluie") p3 += '<path d="M200 990 q60 -14 120 0 M1240 1000 q70 -12 130 0" class="flaque"/><g class="chaussures"><path d="M600 1000 l40 -14 l28 6 l-6 14 Z" class="boue"/></g>';
    return C.couches(p1, p2, p3);
  }
};

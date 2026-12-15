/* Décor : le banc de touche, stade (écran Banc). Gradins, pelouse, drapeau, silhouette de l'analyste. */
JG.lieux.banc = {
  fabriquer: function (e) {
    var C = JG.lieux.commun, r = JG.u.rng(31), gagne = e.ambiance === "victoire", pluie = e.meteo === "pluie";
    var p1 = C.r(0, 0, 1920, 1032, "ciel") + C.tr(0, 0, 1920, 200, pluie ? ".35" : ".14") +
      C.p("M0 330 L0 150 L300 120 L900 140 L1500 110 L1920 150 L1920 330 Z", "beton") + C.tr(0, 110, 1920, 220, ".4", "tr-g");
    for (var y = 0; y < 5; y++) p1 += C.r(0, 160 + y * 34, 1920, 5, "mur2");
    for (var i = 0; i < 260; i++) p1 += '<circle cx="' + Math.round(r() * 1900 + 10) + '" cy="' + Math.round(170 + r() * 150) + '" r="4" class="foule c' + (i % 3) + '"/>';
    p1 += C.r(0, 330, 1920, 702, "herbe");
    for (var b = 0; b < 6; b++) p1 += C.r(0, 340 + b * 120, 1920, 60, "herbe2");
    p1 += '<path d="M200 330 L200 40 M1700 330 L1700 20" class="mat"/>' + C.r(160, 30, 80, 24, "metal") + C.r(1660, 14, 80, 24, "metal");
    var p2 = '<path d="M0 560 L1920 548" class="craie"/>' + C.r(1780, 410, 4, 70, "blanc") + '<g class="drapeau" style="transform-origin:1782px 414px"><path d="M1782 410 L1830 422 L1782 438 Z" class="grenat"/></g>';
    var assis = !gagne;
    [[360, 0], [470, 1], [580, 2]].forEach(function (p) { p2 += C.sil(p[0], 560, 1.15, { pose: assis ? "penche" : "debout", chas: null, classe: gagne ? "cause c" + p[1] : "" }); });
    p2 += C.sil(1500, 580, 1.2, { chas: pluie ? "manteau" : null, pose: "assis" });
    if (pluie) p2 += C.p("M1470 480 C1480 450 1520 450 1530 480 Z", "capuche");
    var p3 = C.r(0, 940, 1920, 92, "bois") + C.r(0, 936, 1920, 8, "metal") + '<g transform="translate(1180 930)">' + C.r(0, -36, 34, 36, "mug") + C.r(0, -36, 34, 6, "mug2") + '</g>' +
      (pluie ? C.pluie("clip-b", 0, 0, 1920, 1032, 80, 17, "grosse") : "");
    if (e.meteo === "gel") p3 += C.souffle(380, 470) + C.souffle(1520, 490);
    return C.couches(p1, p2, p3);
  }
};

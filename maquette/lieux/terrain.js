/* Décor : le bord du terrain d'entraînement (écran Entraînement).
   La planchette n'occupe plus que la gauche : le terrain se voit à droite et en haut. On y lit des objets reconnaissables
   (but avec filet, plots de tailles et d'inclinaisons variées, pile de chasubles, sac de ballons, caisse de bouteilles)
   et des silhouettes qui ne sont ni alignées ni de même taille. Les chasubles viennent des groupes : le décor ne lit rien d'autre.
   Nuit : ciel noir bleuté, étoiles, lune, lampadaire et cône de lumière en aplat (pas de flou, pas de lueur) ; la pluie n'y ressemble pas. */
JG.lieux.terrain = {
  fabriquer: function (e) {
    var C = JG.lieux.commun, x = e.extras || {}, gr = x.groupes || [], nuit = e.moment === "nuit", soir = e.moment === "soir";
    var cone = function (px, py, s, rot) {
      return '<g transform="translate(' + px + ' ' + py + ') rotate(' + (rot || 0) + ') scale(' + s + ')"><path d="M-15 0 L-6 -38 L6 -38 L15 0 Z" class="plot"/><rect x="-18" y="-3" width="36" height="7" class="plot2"/><path d="M-9.5 -22 L9.5 -22 L7.6 -29 L-7.6 -29 Z" class="blanc"/></g>';
    };
    var bib = function (px, py, cls, rot) { return '<g transform="translate(' + px + ' ' + py + ') rotate(' + rot + ')"><path d="M-30 0 L-30 -10 L-20 -26 L-9 -26 L0 -14 L9 -26 L20 -26 L30 -10 L30 0 Z" class="' + cls + '"/><path d="M-9 -26 L0 -14 L9 -26" class="trait-fin"/></g>'; };
    /* Plan 1 : ciel, tribune, arbres, herbe en bandes, lignes du terrain. */
    var p1 = C.r(0, 0, 1920, 1032, "herbe") + C.r(0, 0, 1920, 112, nuit ? "ciel-nuit" : "ciel") + C.tr(0, 0, 1920, 100, e.meteo === "pluie" ? ".3" : ".12");
    if (nuit) {
      var r = JG.u.rng(31), k;
      for (k = 0; k < 46; k++) p1 += '<circle cx="' + (r() * 1900).toFixed(0) + '" cy="' + (6 + r() * 92).toFixed(0) + '" r="' + (1.4 + r() * 1.8).toFixed(1) + '" class="etoile"/>';
      p1 += '<circle cx="1210" cy="46" r="26" class="lune"/><circle cx="1222" cy="40" r="22" class="ciel-nuit"/>';
    }
    p1 += C.p("M0 140 L0 100 L260 88 L640 96 L1000 84 L1380 98 L1740 88 L1920 100 L1920 140 Z", "beton") + C.tr(0, 84, 1920, 58, ".45", "tr-g") +
      C.p("M0 146 L0 126 C100 108 190 116 270 128 C350 106 430 114 530 132 L530 146 Z M1260 146 C1330 118 1420 112 1500 130 C1560 112 1640 118 1720 134 L1720 146 Z", "arbre") +
      C.r(0, 140, 1920, 892, "herbe");
    var bandes = [[150, 40], [236, 56], [346, 76], [498, 104], [704, 136], [976, 56]];
    bandes.forEach(function (b) { p1 += C.r(0, b[0], 1920, b[1], "herbe2"); });
    p1 += C.tr(0, 140, 1920, 50, ".25") + '<ellipse cx="1480" cy="700" rx="330" ry="130" class="ligne"/><path d="M1480 570 L1480 830" class="ligne"/><path d="M0 940 L1920 940" class="ligne"/>';
    /* Plan 2 : but, plots, joueurs, objets posés. */
    var p2 = '<path d="M1590 330 L1590 222 L1880 222 L1880 330" class="poteau-trait"/><path d="M1590 330 L1560 312 L1560 232 L1590 222 M1880 330 L1904 312 L1904 232 L1880 222" class="poteau-trait fin"/>' +
      C.r(1594, 226, 282, 100, "filet") + C.tr(1594, 226, 282, 100, ".55", "tr-c") + C.r(1586, 218, 298, 8, "poteau");
    p2 += C.r(90, 150, 4, 34, "poteau") + C.r(90, 150, 60, 4, "poteau") + C.r(146, 150, 4, 34, "poteau") + C.tr(94, 154, 52, 30, ".35", "tr-c");
    p2 += C.p("M1850 160 L1852 96", "mat") + '<g class="drapeau" style="transform-origin:1852px 100px"><path d="M1852 96 L1892 106 L1852 120 Z" class="grenat"/></g>';
    // slalom de plots : tailles et inclinaisons différentes, un plot renversé
    p2 += cone(1196, 404, 1.15, 0) + cone(1268, 392, .95, 4) + cone(1336, 410, 1.1, -3) + cone(1410, 396, .8, 0) + cone(1470, 408, 1.0, 72) + cone(1536, 394, .9, -5);
    p2 += cone(420, 168, .5, 0) + cone(620, 172, .45, 5) + cone(900, 164, .5, 0);
    // petits haies et échelle de rythme
    p2 += C.r(1200, 600, 6, 28, "poteau") + C.r(1280, 600, 6, 28, "poteau") + C.r(1200, 600, 86, 5, "poteau") + C.p("M1330 622 L1420 622 M1330 608 L1420 608 M1340 604 L1340 626 M1360 604 L1360 626 M1380 604 L1380 626 M1400 604 L1400 626", "echelle");
    // silhouettes par groupe (chasuble de la couleur du groupe)
    var ch = { complet: "jaune", gardiens: "verte", allege: "blanche", soins: null };
    var n = function (id) { var g = gr.filter(function (z) { return z.id === id; })[0]; return g ? g.joueurs.length : 0; };
    var nJ = Math.min(n("complet"), 6), nV = Math.min(n("gardiens"), 2), nB = Math.min(n("allege"), 4), nS = Math.min(n("soins"), 1), a, px, py;
    for (a = 0; a < nJ; a++) {
      var ang = a / nJ * 6.283 + .4;
      px = 1330 + Math.cos(ang) * 112 + (a % 2) * 9; py = 520 + Math.sin(ang) * 46 + (a % 3) * 4;
      p2 += C.sil(px.toFixed(0), py.toFixed(0), (.95 + Math.sin(ang) * .06).toFixed(2), { classe: a % 2 ? "trot t" + (1 + a % 3) : "", pose: a === 2 ? "penche" : "debout", chas: ch.complet });
    }
    [[1655, 338, .78, "debout"], [1775, 346, .8, "penche"]].slice(0, nV).forEach(function (g) { p2 += C.sil(g[0], g[1], g[2], { pose: g[3], chas: ch.gardiens }); });
    [[1630, 478, .9, "trot t1"], [1712, 506, .86, "trot t2"], [1795, 482, .88, "trot t3"], [1865, 512, .84, "trot t1"]].slice(0, nB).forEach(function (g) { p2 += C.sil(g[0], g[1], g[2], { classe: g[3], chas: ch.allege }); });
    if (nS) p2 += C.sil(1250, 700, .9, { pose: "assis", chas: null });
    // fond : silhouettes lointaines
    [[240, 176, .3], [330, 182, .3], [470, 174, .28], [740, 180, .3], [1020, 176, .3], [1110, 184, .32]].forEach(function (f, i) { p2 += C.sil(f[0], f[1], f[2], { classe: "trot t" + (1 + i % 3), chas: i % 3 === 0 ? "jaune" : i % 3 === 1 ? "verte" : "blanche" }); });
    if (e.meteo === "gel") p2 += C.souffle(1330, 440) + C.souffle(1700, 300);
    if (x.assister) p2 += C.sil(1190, 566, 1.1, { chas: "manteau", classe: "manager" });
    // objets posés au bord : pile de chasubles, sac de ballons, caisse de bouteilles
    var p3 = bib(1186, 806, "chas-jaune", -4) + bib(1192, 794, "chas-verte", 3) + bib(1184, 782, "chas-blanche", -2) +
      '<g transform="translate(1214 920)">' + C.r(0, -50, 96, 50, "sac") + C.r(8, -44, 80, 10, "metal") + '<circle cx="28" cy="-56" r="14" class="balle"/><circle cx="58" cy="-60" r="14" class="balle"/><circle cx="82" cy="-54" r="13" class="balle"/></g>' +
      '<g transform="translate(1320 936)">' + C.r(0, -30, 90, 30, "caisse") + '<rect x="8" y="-60" width="10" height="30" class="bouteille"/><rect x="28" y="-60" width="10" height="30" class="bouteille"/><rect x="48" y="-60" width="10" height="30" class="bouteille"/><rect x="68" y="-60" width="10" height="30" class="bouteille"/></g>' +
      '<circle cx="1136" cy="1004" r="13" class="balle"/><path d="M1124 1004 l24 0 M1136 992 l0 24" class="ballon-trait"/>';
    // éclairage de nuit : lampadaire, cône de lumière et flaque de lumière, en aplats
    if (nuit) {
      p2 += C.r(1536, 120, 10, 470, "mat-nuit") + C.r(1500, 112, 82, 14, "mat-nuit") + C.r(1508, 126, 66, 8, "lampe-on");
      p3 += '<path d="M1508 134 L1574 134 L1760 700 L1330 700 Z" class="lumiere"/><ellipse cx="1545" cy="700" rx="215" ry="56" class="lumiere-sol"/>';
    } else if (soir) p3 += C.p("M0 560 L1920 460 L1920 620 L0 700 Z", "soleil-bas");
    if (e.meteo === "pluie") { p3 += C.pluie("clip-t", 0, 0, 1920, 1032, 90, 5, "grosse"); p2 += C.pluie("clip-t2", 0, 0, 1920, 1032, 60, 9, "fine"); p3 += '<path d="M1160 960 q60 -14 120 0 M1500 990 q70 -12 140 0 M1700 950 q50 -10 100 0" class="flaque"/>'; }
    return C.couches(p1, p2, p3);
  }
};

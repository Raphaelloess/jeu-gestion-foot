/* Décor : le bureau du manager (écran Messages). Fenêtre sur les terrains, mug, dossiers, lampe.
   Entrée : e = { moment, meteo, ambiance, anim }. Sortie : 3 plans SVG (parallaxe). */
JG.lieux.bureau = {
  fabriquer: function (e) {
    var C = JG.lieux.commun, tard = e.moment === "soir" || e.moment === "nuit";
    var fen = { x: 1470, y: 80, w: 400, h: 380 };
    var p1 = C.r(0, 0, 1920, 1032, "mur-c") + C.tr(0, 380, 1920, 270, ".13") + C.r(0, 636, 1920, 14, "mur-c2") +
      // deux cadres au mur (trame : presse), une fanfreluche du club
      C.r(1140, 120, 160, 120, "cadre") + C.r(1150, 130, 140, 100, "papier") + C.tr(1150, 130, 140, 100, ".5", "tr-g") +
      C.p("M1330 110 L1420 118 L1340 190 Z", "grenat") + C.p("M1330 110 L1345 112 L1340 190 Z", "or") +
      // fenêtre
      C.r(fen.x - 10, fen.y - 10, fen.w + 20, fen.h + 20, "cadre") + C.r(fen.x, fen.y, fen.w, fen.h, "ciel") +
      C.tr(fen.x, fen.y, fen.w, 170, e.meteo === "pluie" ? ".32" : ".14", "tr") +
      // tribune de béton, bandes de pelouse, but lointain
      C.p("M" + fen.x + " 300 L" + fen.x + " 250 L" + (fen.x + 120) + " 232 L" + (fen.x + 330) + " 236 L" + (fen.x + 400) + " 262 L" + (fen.x + 400) + " 300 Z", "beton") +
      C.tr(fen.x, 240, 400, 60, ".5", "tr-g") +
      C.r(fen.x, 300, 400, 160, "herbe") + C.r(fen.x, 330, 400, 34, "herbe2") + C.r(fen.x, 396, 400, 34, "herbe2") +
      C.r(fen.x + 40, 288, 70, 26, "blanc", 'fill-opacity=".8"') + C.r(fen.x + 44, 292, 62, 22, "ciel") +
      // drapeau de corner
      C.r(fen.x + 330, 316, 3, 62, "blanc") + '<g class="drapeau" style="transform-origin:' + (fen.x + 333) + 'px 320px"><path d="M' + (fen.x + 333) + ' 318 L' + (fen.x + 362) + ' 326 L' + (fen.x + 333) + ' 336 Z" class="grenat"/></g>' +
      C.sil(fen.x + 90, 392, .52, { classe: "trot t1", chas: "jaune" }) + C.sil(fen.x + 170, 400, .52, { classe: "trot t2", chas: "jaune" }) + C.sil(fen.x + 250, 388, .48, { classe: "trot t3", chas: "verte" }) +
      (e.meteo === "pluie" ? C.pluie("clip-fen", fen.x, fen.y, fen.w, fen.h, 70, 11) : "") +
      (e.meteo === "gel" ? C.tr(fen.x, fen.y, fen.w, fen.h, ".35", "tr-c") : "") +
      // traverses de la fenêtre
      C.r(fen.x + 196, fen.y, 8, fen.h, "cadre") + C.r(fen.x, fen.y + 180, fen.w, 8, "cadre") +
      (e.meteo === "pluie" ? '<g class="gouttes"><path d="M1560 170 l2 34 M1700 260 l2 40 M1810 150 l2 44" class="goutte"/></g>' : "");
    // Bureau en bois clair. Lampe articulée allumée en permanence (décor chaud) : base, deux bras, abat-jour conique, cône de lumière en aplat.
    var p2 = C.r(0, 650, 1920, 382, "bois-c") + C.r(0, 650, 1920, 10, "bois-c2") +
      '<path d="M0 730 C300 722 700 738 1100 728 S1700 734 1920 726 M0 840 C400 832 900 850 1300 838 S1800 842 1920 834 M0 950 C380 944 800 956 1200 948 S1750 954 1920 946" class="veine"/>' +
      C.tr(0, 650, 1920, 60, ".22") +
      '<path d="M1620 640 L1560 700 L1900 700 L1840 640 Z" class="lumiere-b"/>' +
      '<ellipse cx="1790" cy="704" rx="62" ry="14" class="metal"/><rect x="1768" y="690" width="44" height="14" class="metal"/>' +
      '<path d="M1790 694 L1752 586" class="bras"/><path d="M1752 586 L1680 560" class="bras"/><circle cx="1752" cy="586" r="9" class="joint"/><circle cx="1790" cy="694" r="9" class="joint"/>' +
      '<path d="M1632 548 L1722 520 L1750 600 L1672 626 Z" class="abatjour"/><path d="M1632 548 L1722 520 L1728 536 L1640 566 Z" class="abatjour2"/><path d="M1650 600 L1740 572 L1748 598 L1672 626 Z" class="ampoule"/>';
    var vapeur = (e.ambiance === "victoire" || e.meteo === "gel");
    // Tasse : corps, bande grenat, anse, surface du café, reflet vertical ; pile de dossiers étagés avec onglets et élastique.
    var p3 = '<g transform="translate(1570 868) rotate(-2)">' + C.r(-58, -96, 116, 100, "mug") + C.r(-58, -96, 116, 14, "mug2") + C.r(-58, -52, 116, 16, "grenat") + C.p("M58 -80 C104 -82 104 -18 58 -20", "mug-anse") +
      '<ellipse cx="0" cy="-92" rx="52" ry="9" class="cafe"/><rect x="-44" y="-76" width="9" height="62" class="reflet"/><rect x="-30" y="-70" width="4" height="40" class="reflet"/>' +
      (vapeur || true ? '<g class="vapeur"><path d="M-18 -108 C-30 -130 -6 -140 -18 -164"/><path d="M0 -108 C-12 -134 12 -142 0 -170"/><path d="M18 -108 C6 -130 30 -140 18 -160"/></g>' : "") + '</g>' +
      '<g transform="translate(1735 950) rotate(3)">' + C.r(-110, -30, 230, 30, "manille") + C.r(-96, -30, 56, 8, "onglet") + C.r(-104, -60, 220, 30, "manille2") + C.r(10, -60, 60, 8, "onglet2") + C.r(-98, -88, 226, 28, "manille") + C.r(-86, -112, 204, 24, "classeur") + C.r(-70, -134, 190, 22, "manille2") +
      '<path d="M-110 -16 L120 -16 M-104 -46 L116 -46" class="elastique"/>' + C.r(-30, -154, 120, 20, "papier") + C.tr(-30, -154, 120, 20, ".3", "hach") + '</g>' +
      '<g transform="translate(1450 930) rotate(-6)">' + C.r(0, 0, 110, 14, "manille2") + C.r(10, -26, 96, 26, "manille") + '</g>' +
      C.p("M1840 975 L1880 960 L1888 974 L1846 990 Z", "grenat");
    return C.couches(p1, p2, p3);
  }
};

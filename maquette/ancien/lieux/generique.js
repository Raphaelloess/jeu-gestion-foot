/* Décor de repli pour les lieux réservés sur le plan (salle vidéo, présidence, infirmerie) : mur, porte, trame. */
JG.lieux.generique = {
  fabriquer: function (e, variante) {
    var C = JG.lieux.commun, tard = e.moment === "soir" || e.moment === "nuit";
    var p1 = C.r(0, 0, 1920, 1032, "mur") + C.tr(0, 0, 1920, 1032, ".1", "tr-g") + C.r(0, 700, 1920, 332, "carrelage") + C.r(0, 696, 1920, 8, "metal");
    var p2 = C.r(1500, 180, 260, 520, "cadre") + C.r(1512, 192, 236, 508, "mur2") + C.r(1700, 430, 14, 36, "metal");
    if (variante === "salle-video") p2 += C.r(160, 200, 700, 380, "cadre") + C.r(176, 216, 668, 348, "ecran");
    if (variante === "infirmerie") p2 += C.r(200, 520, 520, 40, "metal") + C.r(220, 560, 480, 14, "mur2");
    if (variante === "presidence") p2 += C.r(220, 150, 140, 200, "cadre") + C.r(236, 166, 108, 168, "papier") + C.tr(236, 166, 108, 168, ".4", "tr-g");
    var p3 = C.p("M1760 900 L1750 800 L1700 760", "fil") + C.p("M1664 748 L1730 724 L1750 768 L1690 790 Z", tard ? "lampe-on" : "lampe");
    return C.couches(p1, p2, p3);
  }
};

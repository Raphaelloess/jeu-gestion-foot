/* Thème d'équipe (direction-menus.md §1.3) : à partir de la couleur principale P et de la secondaire S du club,
   calcule une seule fois les variables CSS --c-*. Aucune valeur de jeu ici : c'est de l'habillage.
   Le texte reste toujours clair sur fond sombre ; le script vérifie les contrastes et recule si besoin. */
(function () {
  var JG = window.JG;
  /* Pire cas du panneau : 70 % d'opacité (réglage minimal) sur un décor à 135/255 → #323438, un peu plus clair que le #1A1E24 de la note de direction. */
  var PANNEAU = "#323438", BASE = "#0B0E13", NEUTRE = "#12161C", GRIS_CLAIR = "#C9D1DC", TEXTE = "#EEF1F5", TEXTE2 = "#B4BCC8", TEXTE3 = "#A0A9B6";

  function hex2rgb(x) { x = x.replace("#", ""); return [parseInt(x.substr(0, 2), 16), parseInt(x.substr(2, 2), 16), parseInt(x.substr(4, 2), 16)]; }
  function rgb2hex(c) { return "#" + c.map(function (v) { v = Math.max(0, Math.min(255, Math.round(v))); return (v < 16 ? "0" : "") + v.toString(16); }).join("").toUpperCase(); }
  function lin(v) { v /= 255; return v <= .04045 ? v / 12.92 : Math.pow((v + .055) / 1.055, 2.4); }
  function delin(v) { return 255 * (v <= .0031308 ? 12.92 * v : 1.055 * Math.pow(v, 1 / 2.4) - .055); }
  function lum(c) { return .2126 * lin(c[0]) + .7152 * lin(c[1]) + .0722 * lin(c[2]); }
  function ratio(a, b) { var x = lum(hex2rgb(a)), y = lum(hex2rgb(b)), h = Math.max(x, y), l = Math.min(x, y); return (h + .05) / (l + .05); }
  function oklab(c) {
    var r = lin(c[0]), g = lin(c[1]), b = lin(c[2]);
    var l = Math.cbrt(.4122214708 * r + .5363325363 * g + .0514459929 * b), m = Math.cbrt(.2119034982 * r + .6806995451 * g + .1073969566 * b), s = Math.cbrt(.0883024619 * r + .2817188376 * g + .6299787005 * b);
    return [.2104542553 * l + .793617785 * m - .0040720468 * s, 1.9779984951 * l - 2.428592205 * m + .4505937099 * s, .0259040371 * l + .7827717662 * m - .808675766 * s];
  }
  function dehors(L) {
    var l_ = L[0] + .3963377774 * L[1] + .2158037573 * L[2], m_ = L[0] - .1055613458 * L[1] - .0638541728 * L[2], s_ = L[0] - .0894841775 * L[1] - 1.291485548 * L[2];
    var l = l_ * l_ * l_, m = m_ * m_ * m_, s = s_ * s_ * s_;
    return [4.0767416621 * l - 3.3077115913 * m + .2309699292 * s, -1.2684380046 * l + 2.6097574011 * m - .3413193965 * s, -.0041960863 * l - .7034186147 * m + 1.707614701 * s];
  }
  function dansGamut(v) { return v.every(function (x) { return x >= -.0005 && x <= 1.0005; }); }
  function depuisOklab(L) { return dehors(L).map(function (v) { return delin(Math.max(0, Math.min(1, v))); }); }
  /* Repasse en sRGB en réduisant la chroma tant que la couleur sort du gamut (teinte et luminosité conservées). */
  function depuisLch(L, C, h) {
    var k = 1, lab;
    for (var i = 0; i < 40; i++) { lab = [L, C * k * Math.cos(h), C * k * Math.sin(h)]; if (dansGamut(dehors(lab))) break; k *= .93; }
    return rgb2hex(depuisOklab(lab));
  }
  function lch(hex) { var o = oklab(hex2rgb(hex)); return { L: o[0], C: Math.hypot(o[1], o[2]), h: Math.atan2(o[2], o[1]) }; }
  function melange(P, pct, base) {
    var a = oklab(hex2rgb(P)), b = oklab(hex2rgb(base)), t = pct / 100;
    return rgb2hex(depuisOklab([b[0] + (a[0] - b[0]) * t, b[1] + (a[1] - b[1]) * t, b[2] + (a[2] - b[2]) * t]));
  }
  function distance(a, b) { var x = oklab(hex2rgb(a)), y = oklab(hex2rgb(b)); return Math.hypot(x[0] - y[0], x[1] - y[1], x[2] - y[2]); }
  function eclaircir(hex, plafondL, cibleRatio, fond) {
    var c = lch(hex), L = c.L, out = hex;
    while (L < plafondL && ratio(out, fond) < cibleRatio) { L += .02; out = depuisLch(L, c.C, c.h); }
    return out;
  }
  /* Mélange P à `pct` % dans la base sombre ; recule de 2 points tant que le texte posé dessus tombe sous 4,5:1. */
  function teinte(P, pct, textes) {
    for (var p = pct; p > 0; p -= 2) { var c = melange(P, p, BASE); if (textes.every(function (t) { return ratio(t, c) >= 4.5; })) return c; }
    return BASE;
  }
  function meilleurTexte(fond) { return ratio("#FFFFFF", fond) >= ratio(BASE, fond) ? "#FFFFFF" : BASE; }

  function calculer(P, S) {
    var neutreP = lch(P).C < .03, neutreS = lch(S).C < .03, proches = distance(P, S) < .12, r = {};
    var barre = neutreP ? NEUTRE : null;
    r.laterale = barre || teinte(P, 26, [TEXTE, TEXTE2]);
    r.haute = barre || teinte(P, 20, [TEXTE]);
    r.bandeau = barre || teinte(P, 38, [TEXTE]);
    // Règle B : accent
    var A;
    if (neutreP) A = neutreS ? GRIS_CLAIR : S;
    else if (ratio(P, PANNEAU) >= 4.5) A = P;
    else if (!proches && ratio(S, PANNEAU) >= 4.5) A = S;
    else A = eclaircir(P, .88, 4.5, PANNEAU);
    r.accent = A;
    // Règle E : P et S trop proches, S ignorée. Règle D : P neutre, l'accent est déjà S.
    var autre = A === P ? S : P;
    r.accent2 = neutreP || proches || A === autre || ratio(autre, PANNEAU) < 3 ? GRIS_CLAIR : autre;
    // Règle C : bouton Continuer
    var F;
    if (neutreP) F = A;
    else if (ratio(P, r.haute) >= 3) F = P;
    else { var cl = eclaircir(P, lch(P).L + .20, 3, r.haute); if (ratio(cl, r.haute) >= 3) F = cl; else if (!proches && ratio(S, r.haute) >= 3) F = S; else F = A; }
    r.bouton = F; r.boutonTexte = meilleurTexte(F);
    // Sélection et surbrillance (texte --texte posé dessus)
    // La sélection doit laisser lisibles le texte ET l'accent (signatures) : on recule de 2 points tant que l'un des deux échoue.
    for (var q = 22; q >= 2; q -= 2) { r.selection = melange(A, q, "#0E1116"); if (ratio(TEXTE, r.selection) >= 4.5 && ratio(A, r.selection) >= 4.5) break; }
    r.neutre = neutreP;
    return r;
  }
  function appliquer(r) {
    var s = document.documentElement.style, a = hex2rgb(r.accent);
    s.setProperty("--c-barre-laterale", r.laterale); s.setProperty("--c-barre-haute", r.haute); s.setProperty("--c-bandeau", r.bandeau);
    s.setProperty("--c-accent", r.accent); s.setProperty("--c-accent-2", r.accent2); s.setProperty("--c-accent-rgb", a.join(" "));
    s.setProperty("--c-selection", r.selection); s.setProperty("--c-surbrillance", "rgb(" + a.join(" ") + " / .12)");
    s.setProperty("--c-bouton", r.bouton); s.setProperty("--c-bouton-texte", r.boutonTexte);
  }

  JG.theme = {
    calculer: calculer, ratio: ratio,
    courant: null,
    choisir: function (id) {
      var c = JG.donnees.clubsEssai.filter(function (x) { return x.id === id; })[0] || JG.donnees.clubsEssai[0];
      var r = calculer(c.P, c.S); appliquer(r); JG.theme.courant = { club: c, calcul: r };
      document.documentElement.setAttribute("data-club", c.id);
      try { localStorage.setItem("jg-club", c.id); } catch (e) {}
      JG.bus.emettre("theme");
    },
    /* Transparence des panneaux : 70 à 95 %, défaut 82 % (décision B et C de Raphaël). */
    opacite: function (pct, sansMemoire) {
      pct = Math.max(70, Math.min(95, Math.round(pct)));
      document.documentElement.style.setProperty("--op", (pct / 100).toFixed(2)); JG.theme.pct = pct;
      if (!sansMemoire) { try { localStorage.setItem("jg-op", String(pct)); } catch (e) {} }
      JG.bus.emettre("opacite");
    },
    pct: 82,
    /* Rapport de contrôle : pire ratio de chaque paire texte/fond du cadre, pour un club. Sert à verifier.js. */
    controle: function (id) {
      var c = JG.donnees.clubsEssai.filter(function (x) { return x.id === id; })[0], r = calculer(c.P, c.S);
      return [
        ["texte sur barre latérale", Math.min(ratio(TEXTE, r.laterale), ratio(TEXTE2, r.laterale))], ["texte sur barre haute", ratio(TEXTE, r.haute)],
        ["texte sur bandeau", ratio(TEXTE, r.bandeau)], ["accent sur panneau", ratio(r.accent, PANNEAU)], ["accent sur barre latérale", ratio(r.accent, r.laterale)],
        ["texte sur sélection", ratio(TEXTE, r.selection)], ["accent sur sélection", ratio(r.accent, r.selection)], ["texte du bouton sur le bouton", ratio(r.boutonTexte, r.bouton)], ["bouton contre barre haute (non-texte, 3:1)", ratio(r.bouton, r.haute)],
        ["texte-3 sur panneau", ratio(TEXTE3, PANNEAU)]
      ];
    }
  };
})();

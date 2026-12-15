/* Aides communes des décors 2D : trame, silhouettes, pluie, souffle.
   Tout est en aplats et en points (direction C). Aucun dégradé, aucun flou, aucune lueur. */
(function () {
  var JG = window.JG, C = JG.lieux.commun = {};
  C.defs = function () {
    return '<defs>' +
      '<pattern id="tr" width="6" height="6" patternUnits="userSpaceOnUse" patternTransform="rotate(15)"><circle cx="3" cy="3" r="1.5" fill="#1F2A33"/></pattern>' +
      '<pattern id="tr-g" width="9" height="9" patternUnits="userSpaceOnUse" patternTransform="rotate(15)"><circle cx="4.5" cy="4.5" r="2.2" fill="#1F2A33"/></pattern>' +
      '<pattern id="tr-c" width="6" height="6" patternUnits="userSpaceOnUse" patternTransform="rotate(15)"><circle cx="3" cy="3" r="1.2" fill="#E9E1CF"/></pattern>' +
      '<pattern id="hach" width="9" height="9" patternUnits="userSpaceOnUse" patternTransform="rotate(-35)"><path d="M0 4.5 H9" stroke="#1F2A33" stroke-width="1.6"/></pattern>' +
      '</defs>';
  };
  C.svg = function (cls, contenu, defs) {
    return '<svg class="plan ' + cls + '" viewBox="0 0 1920 1032" preserveAspectRatio="xMidYMid slice" aria-hidden="true" focusable="false">' + (defs ? C.defs() : '') + contenu + '</svg>';
  };
  C.r = function (x, y, w, h, cls, extra) { return '<rect x="' + x + '" y="' + y + '" width="' + w + '" height="' + h + '" class="' + cls + '" ' + (extra || '') + '/>'; };
  C.tr = function (x, y, w, h, op, pat) { return '<rect x="' + x + '" y="' + y + '" width="' + w + '" height="' + h + '" fill="url(#' + (pat || 'tr') + ')" opacity="' + op + '"/>'; };
  C.p = function (d, cls, extra) { return '<path d="' + d + '" class="' + cls + '" ' + (extra || '') + '/>'; };

  /* Silhouette sans visage. o : chas (jaune|verte|blanche|cirée|manteau), pose (debout|assis|penche|trot), classe, anim */
  C.sil = function (x, y, s, o) {
    o = o || {}; var pose = o.pose || "debout", c = o.chas;
    var g = '<g transform="translate(' + x + ' ' + y + ') scale(' + s + ')"><g class="sil ' + (o.classe || '') + '" style="' + (o.style || '') + '">';
    if (pose === "assis" || pose === "penche") {
      var hx = pose === "penche" ? 10 : 0, hy = pose === "penche" ? -58 : -72;
      g += '<circle cx="' + hx + '" cy="' + hy + '" r="9" class="s-corps"/>' +
        '<path d="M-13 -60 L13 -60 L14 -28 L-14 -28 Z" class="s-corps"/><path d="M-14 -28 L26 -28 L26 -4 L17 -4 L17 -19 L-14 -19 Z" class="s-corps"/>';
      if (c) g += '<path d="M-13 -60 L13 -60 L14 -30 L-14 -30 Z" class="chas-' + c + '"/>';
    } else {
      g += '<circle cx="0" cy="-92" r="9" class="s-corps"/>' +
        '<path d="M-14 -80 L14 -80 L17 -44 L10 -44 L9 0 L2 0 L0 -34 L-2 0 L-9 0 L-10 -44 L-17 -44 Z" class="s-corps"/>';
      if (c) g += '<path d="M-14 -79 L14 -79 L15 -48 L-15 -48 Z" class="chas-' + c + '"/>';
    }
    return g + '</g></g>';
  };
  /* Traits de pluie : groupe haut de h+40, clippé par un parent statique ; la boucle translate de 40 px. */
  C.pluie = function (id, x, y, w, h, n, graine, cls) {
    var r = JG.u.rng(graine || 7), t = '<clipPath id="' + id + '"><rect x="' + x + '" y="' + y + '" width="' + w + '" height="' + h + '"/></clipPath><g clip-path="url(#' + id + ')"><g class="pluie ' + (cls || '') + '">';
    for (var i = 0; i < n; i++) {
      var px = x + r() * (w + 40), py = y - 40 + r() * (h + 40), l = 12 + r() * 12;
      t += '<path d="M' + px.toFixed(0) + ' ' + py.toFixed(0) + ' l-' + (l * .35).toFixed(0) + ' ' + l.toFixed(0) + '"/>';
    }
    return t + '</g></g>';
  };
  /* Souffle blanc (gel) : trois petits points clairs qui montent. */
  C.souffle = function (x, y) {
    return '<g class="souffle" transform="translate(' + x + ' ' + y + ')"><circle cx="0" cy="0" r="3"/><circle cx="8" cy="-6" r="2.4"/><circle cx="15" cy="-12" r="1.8"/></g>';
  };
  /* Fabrique le décor (couches 1 à 3) pour un module ; renvoie un tableau de 3 chaînes SVG. */
  C.couches = function (a, b, c) { return [C.svg("p1", a, true), C.svg("p2", b), C.svg("p3", c)]; };
})();

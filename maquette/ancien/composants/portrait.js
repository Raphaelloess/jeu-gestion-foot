/* Cadre de portrait sobre : silhouette en trame, sans traits de visage (À VALIDER : photos ou silhouettes).
   Variante de coiffure fixée par le hash de l'identifiant (jamais aléatoire à l'affichage). */
(function () {
  var JG = window.JG;
  var CHEVEUX = [
    '<path d="M22.4 25.6 C22 15 29 10.8 36 11 C43 11.2 49.6 15.6 49.2 25.4 C46 20.4 40 19.4 36 19.6 C31 19.4 25.6 20.6 22.4 25.6 Z" fill="#1F2A33"/>',
    '<path d="M23 22 C24.4 14.4 30 11.4 36.2 11.6 C42.4 11.8 47.6 14.6 49 22 C45 18.4 27.2 18.2 23 22 Z" fill="#1F2A33"/>',
    '<path d="M21.6 31 C20.4 14.4 28.4 10 36 10.2 C44 10.4 51.6 15 50.2 31 C49.6 24 47 19.6 36 19.8 C25.6 19.6 22.4 24 21.6 31 Z" fill="#1F2A33"/>',
    '<path d="M22.4 24 C20 18 24 11 30 11.4 C32 8.6 38 8.8 40.4 11.4 C46.6 10.4 51 17.6 49.4 24 C46 19 26.4 19.2 22.4 24 Z" fill="#1F2A33"/>'
  ];
  JG.portrait = function (id, opts) {
    opts = opts || {};
    var t = opts.taille || 64, v = JG.u.hash(id) % CHEVEUX.length, barbe = JG.u.hash(id + "b") % 3 === 0;
    var maillot = opts.club === false ? "#4A5560" : "#8E1B2E";
    return JG.u.html('<svg class="portrait" viewBox="0 0 72 86" width="' + t + '" height="' + Math.round(t * 86 / 72) + '" role="img" aria-label="Silhouette, portrait non disponible">' +
      '<rect x="1" y="1" width="70" height="84" fill="#E3D8BF" stroke="#4A5560" stroke-width="1.5"/>' +
      '<path d="M4 84 L5 66 C6 60 20 56 36 56 C52 56 66 60 67 66 L68 84 Z" fill="' + maillot + '"/>' +
      '<path d="M4 84 L5 66 C6 60 20 56 36 56 C52 56 66 60 67 66 L68 84 Z" fill="url(#trame-p)"/>' +
      '<path d="M28.6 56.6 L36 64 L43.4 56.6" fill="none" stroke="#E8C25A" stroke-width="2.2" stroke-linecap="round"/>' +
      '<path d="M30 48 L30.4 57 L42 57 L42.2 48 Z" fill="#B9A887"/>' +
      '<path d="M23 28.4 C22.4 40 28.4 50.4 36.2 50.6 C44 50.4 49.6 40.4 49 28 C49 22 43 19.4 36 19.4 C29 19.6 23 22.6 23 28.4 Z" fill="#CDBE9B"/>' +
            (barbe ? '<path d="M24 38 C25 49 30 52 36.2 52 C42.4 52 47 49 48.4 38 C46 43 41 45 36 45 C31 45 27 43 24 38 Z" fill="#1F2A33" opacity=".78"/>' : '') +
      CHEVEUX[v] + '</svg>');
  };
  /* Définitions SVG globales (trames) : insérées une fois dans le document. */
  JG.defsGlobales = function () {
    var d = JG.u.html('<svg width="0" height="0" style="position:absolute" aria-hidden="true"><defs>' +
      '<pattern id="trame-p" width="5" height="5" patternUnits="userSpaceOnUse" patternTransform="rotate(15)"><circle cx="2.5" cy="2.5" r="1.1" fill="#1F2A33"/></pattern>' +
      '</defs></svg>');
    document.body.appendChild(d);
  };
})();

/* Grain de papier : une petite tuile de bruit générée UNE fois par canvas (graine fixe),
   posée en multiply sur les feuilles et, plus fort, sur les décors. Aucune image tierce. */
(function () {
  var JG = window.JG;
  JG.grain = function () {
    var c = document.createElement("canvas"); c.width = c.height = 160;
    var x = c.getContext("2d"), im = x.createImageData(160, 160), r = JG.u.rng(20261215);
    for (var i = 0; i < im.data.length; i += 4) {
      var v = 232 + Math.floor(r() * 23), a = 255;
      im.data[i] = im.data[i + 1] = im.data[i + 2] = v; im.data[i + 3] = a;
    }
    x.putImageData(im, 0, 0);
    document.documentElement.style.setProperty("--grain", 'url("' + c.toDataURL("image/png") + '")');
  };
  /* Feuille de papier : objet de travail (surface unie). angle = classe t-0 … t-d. */
  JG.feuille = function (classe, angle) {
    return JG.u.h("section", { class: "feuille " + (classe || "") + " " + (angle || "t-0") });
  };
})();

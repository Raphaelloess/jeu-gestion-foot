/* Décor 3D plein écran : choisit l'image selon l'écran (donnees/lieux.js) et la fond en 120 ms.
   Il ne connaît ni les panneaux ni le cadre : il lit seulement l'écran et l'état du temps. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var racine = null, courant = null, decorCourant = null;

  function etatDecor() { var m = JG.temps.meteo(); return { moment: JG.temps.momentAttr(), meteo: m.etat, ambiance: JG.etat.resultat }; }
  function fabrique(decor) {
    var couche = h("div", { class: "lieu-couche", "data-decor": decor }), fichier = JG.donnees.lieux.nomImage(decor, etatDecor());
    if (fichier) couche.appendChild(h("img", { class: "lieu-img", alt: "", src: fichier }));
    return couche;
  }
  JG.lieu = {
    init: function (conteneur) {
      racine = conteneur; conteneur.appendChild(h("div", { class: "lieu-teinte" })); conteneur.appendChild(h("div", { class: "lieu-moment" }));
    },
    afficher: function (ecran, immediat) {
      var decor = JG.donnees.lieux.ecranVersDecor[ecran] || "bureau";
      decorCourant = decor; document.documentElement.setAttribute("data-decor", decor);
      var neuve = fabrique(decor), ancienne = courant;
      racine.insertBefore(neuve, racine.querySelector(".lieu-teinte")); courant = neuve;
      if (!ancienne) return;
      if (immediat || JG.u.reduit()) { racine.removeChild(ancienne); return; }
      neuve.classList.add("entre");
      requestAnimationFrame(function () { requestAnimationFrame(function () { neuve.classList.add("visible"); }); });
      setTimeout(function () { if (ancienne.parentNode) ancienne.parentNode.removeChild(ancienne); neuve.classList.remove("entre", "visible"); }, 160);
    },
    redessiner: function () { if (decorCourant) JG.lieu.afficher(JG.etat.ecran); },
    nom: function () { return decorCourant; }
  };
})();

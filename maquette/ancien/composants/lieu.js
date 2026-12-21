/* Gestionnaire de la couche LIEU : choisit le décor selon l'écran (config donnees/lieux.js),
   le fabrique (module SVG ou image), le fond-enchaîne, et fait la parallaxe discrète (3 plans).
   Il ne connaît ni les objets de travail ni le système : il lit seulement `ecran` et `etat`. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var racine = null, courant = null, decorCourant = null;

  function etatDecor() {
    var m = JG.temps.meteo();
    return { moment: JG.temps.momentAttr(), meteo: m.etat, ambiance: JG.etat.resultat, anim: !JG.u.reduit(), extras: JG.lieu.extras ? JG.lieu.extras() : {} };
  }
  function fabrique(decor) {
    var cfg = JG.donnees.lieux.decors[decor], e = etatDecor(), couche = h("div", { class: "lieu-couche", "data-decor": decor });
    var module = JG.lieux[cfg.module], plans = module.fabriquer(e, cfg.variante);
    plans.forEach(function (s) { couche.appendChild(JG.u.html(s)); });
    var fichier = JG.donnees.lieux.mode === "images" ? JG.donnees.lieux.nomImage(decor, e) : null;
    if (fichier) {
      // L'image remplace le dessin SVG une fois chargée ; le SVG reste en repli (aucune erreur levée).
      var img = h("img", { class: "lieu-img", alt: "", src: fichier }), pre = new Image();
      pre.onload = function () {
        JG.u.vider(couche); couche.appendChild(img);
        // Calque animé par-dessus l'image fixe (direction-rendus-3d.md §5) : pluie, désactivable comme tout le reste.
        if (e.meteo === "pluie") couche.appendChild(JG.u.html('<svg class="plan plan-pluie" viewBox="0 0 1920 1080" preserveAspectRatio="xMidYMid slice" aria-hidden="true">' + JG.lieux.commun.pluie("pl-img", 0, 56, 1920, 1024, 170, 5, "") + '</svg>'));
      };
      pre.src = fichier;
    }
    return couche;
  }
  JG.lieu = {
    extras: null,
    init: function (conteneur) {
      racine = conteneur;
      conteneur.appendChild(h("div", { class: "lieu-voile" })); conteneur.appendChild(h("div", { class: "lieu-teinte" })); conteneur.appendChild(h("div", { class: "lieu-moment" })); conteneur.appendChild(h("div", { class: "lieu-grain" }));
      document.addEventListener("mousemove", function (ev) {
        if (JG.u.reduit() || !courant) return;
        var dx = ev.clientX / innerWidth - .5, dy = ev.clientY / innerHeight - .5;
        var plans = courant.querySelectorAll(".plan"), f = [2, 4, 6];
        for (var i = 0; i < plans.length; i++) plans[i].style.transform = "translate(" + (-dx * f[i]).toFixed(1) + "px," + (-dy * f[i]).toFixed(1) + "px)";
      });
    },
    /* Affiche le décor de l'écran ; enchaîne en fondu si le décor ou l'ambiance change. */
    afficher: function (ecran, immediat) {
      var decor = JG.donnees.lieux.ecranVersDecor[ecran] || "salle-video";
      decorCourant = decor; document.documentElement.setAttribute("data-decor", decor);
      var neuve = fabrique(decor), ancienne = courant;
      var voile = racine.querySelector(".lieu-voile");
      racine.insertBefore(neuve, voile);
      courant = neuve;
      if (ancienne) {
        if (immediat || JG.u.reduit()) { racine.removeChild(ancienne); }
        else {
          neuve.classList.add("entre");
          requestAnimationFrame(function () { requestAnimationFrame(function () { neuve.classList.add("visible"); }); });
          setTimeout(function () { if (ancienne.parentNode) ancienne.parentNode.removeChild(ancienne); neuve.classList.remove("entre", "visible"); }, 450);
        }
      }
    },
    redessiner: function () { if (decorCourant) JG.lieu.afficher(JG.etat.ecran); },
    nom: function () { return decorCourant; }
  };
})();

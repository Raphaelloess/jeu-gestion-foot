/* Démarrage : thème d'équipe, décor 3D plein écran, cadre commun, puis l'écran Messages. */
(function () {
  var JG = window.JG, h = JG.u.h;
  document.addEventListener("DOMContentLoaded", function () {
    var club = "valbrune", op = 82;
    try { club = localStorage.getItem("jg-club") || club; op = +(localStorage.getItem("jg-op") || op); } catch (e) {}
    JG.theme.choisir(club); JG.theme.opacite(op, true);
    var app = document.getElementById("app");
    var lieu = h("div", { id: "lieu", "aria-hidden": "true" });
    app.appendChild(lieu);
    JG.systeme.monter(app);
    app.appendChild(h("div", { class: "toasts", "aria-live": "polite" }));
    JG.demo.monter(app); JG.fiche.monter(app); JG.clavier.monter();
    JG.lieu.init(lieu);
    var dernier = "";
    JG.bus.sur("etat", function () {
      JG.systeme.maj();
      var m = JG.temps.meteo(), sig = [JG.temps.momentAttr(), m.etat, JG.etat.resultat].join("|");
      if (dernier && sig !== dernier && JG.lieu.nom()) JG.lieu.redessiner();
      dernier = sig;
    });
    JG.bus.sur("theme", function () { if (JG.ecranCourant) JG.systeme.maj(); });
    JG.systeme.maj();
    JG.aller("messages");
    window.__pret = true;
  });
})();

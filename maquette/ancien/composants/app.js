/* Démarrage : assemble les trois couches (lieu / objet / système) et ouvre le bureau. */
(function () {
  var JG = window.JG, h = JG.u.h;
  document.addEventListener("DOMContentLoaded", function () {
    var anim = true;
    try { anim = localStorage.getItem("jg-anim") !== "off"; } catch (e) {}
    if (window.matchMedia && matchMedia("(prefers-reduced-motion: reduce)").matches) anim = false;
    JG.grain(); JG.defsGlobales();
    var app = document.getElementById("app");
    var lieu = h("div", { id: "lieu", "aria-hidden": "true" }), objet = h("main", { id: "objet" });
    app.appendChild(h("div", { id: "scene" }, lieu, objet));
    JG.systeme.monter(app);
    app.appendChild(h("div", { class: "toasts", "aria-live": "polite" }));
    JG.plan.monter(app); JG.demo.monter(app); JG.fiche.monter(app); JG.clavier.monter();
    JG.lieu.init(lieu);
    JG.reglerAnim(anim);
    var dernier = "";
    JG.bus.sur("etat", function () {
      JG.systeme.maj();
      var m = JG.temps.meteo(), sig = [JG.temps.momentAttr(), m.etat, JG.etat.resultat, JG.etat.anim].join("|");
      if (dernier && sig !== dernier && JG.lieu.nom()) JG.lieu.redessiner();
      dernier = sig;
    });
    JG.bus.sur("anim", function () { JG.lieu.redessiner(); });
    JG.systeme.maj();
    JG.aller("messages");
    JG.sceneInit = true;
    window.__pret = true;
  });
})();

/* Page « bientôt » : sobre, honnête. Les autres entrées du menu y mènent. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var NOMS = { aide: "Aide", reglages: "Réglages" };
  JG.pages.bientot = function (e) {
    var nom = JG.titreMenu[e.id] || NOMS[e.id] || "Cet écran";
    return h("div", { style: { display: "contents" } },
      h("div", { class: "entete" }, h("h1", { class: "titre" }, nom)),
      h("div", { class: "bientot" }, h("section", { class: "pan" },
        h("h2", { class: "pan-titre sans-filet" }, "Bientôt"),
        h("p", null, "Cet écran n'est pas encore maquetté. Pour l'instant, trois écrans sont prêts : la Vue d'ensemble, l'Effectif et la fiche d'un joueur."),
        h("a", { class: "btn", href: "#/accueil" }, JG.ic("accueil", 20), "Retour à la Vue d'ensemble"))));
  };
})();

/* Sections pas encore dessinées (Tactique, Centre médical, Calendrier, Transferts, Club, Finances) : même cadre,
   sous-onglets prévus déjà listés en grisé, un panneau honnête. Aucune donnée inventée. */
(function () {
  var JG = window.JG, h = JG.u.h;
  JG.ecrans.carton = {
    titre: "Pas encore dessiné",
    sousTitre: function () { return "Pas encore dessiné"; },
    monter: function (c, p) {
      var t = JG.cartons[p.id] || { mot: "Section", onglets: [], phrase: "" };
      this.titre = t.mot;
      var pan = JG.panneau({ id: "carton", titre: t.mot });
      pan.corps.appendChild(h("div", { class: "carton" }, h("p", { class: "carton-t" }, "Cet écran arrive plus tard."), h("p", null, t.phrase),
        h("div", { class: "carton-actions" }, h("button", { type: "button", class: "btn", on: { click: function () { JG.precedent() || JG.aller("messages"); } } }, "Retour"))));
      c.appendChild(h("div", { class: "carton-scene" }, pan));
      JG.systeme.sousOnglets(t.onglets.map(function (o, i) { return { id: o, mot: o, off: true }; }), null);
    }
  };
})();

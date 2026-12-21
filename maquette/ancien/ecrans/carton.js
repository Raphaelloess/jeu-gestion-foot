/* Lieux réservés sur le plan (Tactique, Actualités, Calendrier, Transferts, Finances, Infos club, Centre médical) :
   un carton honnête « pas encore dessiné ». Ne montre aucune donnée inventée. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var TEXTES = {
    tactique: ["Tactique", "Salle vidéo", "Tableau magnétique, aimants, feutre : la tactique se règle ici, reliée au moteur de match (ch. 6)."],
    actualites: ["Actualités", "Bureau", "La presse et les rumeurs du jour."], calendrier: ["Calendrier", "Bureau", "Les rencontres de la saison. La prochaine : samedi 19, AS Verchamp, à domicile."],
    transferts: ["Transferts", "Bureau de la présidence", "C'est ici que s'ouvre une négociation. Le seul prix visible du jeu y vit."], finances: ["Finances", "Bureau de la présidence", "Le budget du club, expliqué par la présidente."],
    infos: ["Infos club", "Bureau de la présidence", "Histoire, stade, installations."], medical: ["Centre médical", "Infirmerie", "Les blessures, une par une, avec le Dr Inès Ferrand."]
  };
  JG.ecrans.carton = {
    titre: "Pas encore dessiné",
    monter: function (c, p) {
      var t = TEXTES[p.id] || ["Lieu", "", ""];
      c.appendChild(h("div", { class: "carton-scene" }, h("section", { class: "feuille carton t-c", "aria-label": t[0] },
        JG.ruban("carton-ruban"), h("p", { class: "maj" }, t[1]), h("h1", { class: "titre-ecran" }, t[0]), h("p", null, t[2]),
        h("p", { class: "annotation" }, "Pas encore dessiné."),
        h("div", { class: "carton-actions" }, h("button", { type: "button", class: "btn", on: { click: function () { JG.aller("messages"); } } }, "Retourner au bureau"), h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.plan.basculer(true); } } }, "Voir le plan du club")))));
    }
  };
})();

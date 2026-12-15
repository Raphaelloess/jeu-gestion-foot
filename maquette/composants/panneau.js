/* Panneaux carrés et grille d'écran. Un écran construit ses panneaux une fois, puis chaque sous-onglet
   choisit lesquels s'affichent et sur combien de colonnes (grille de 12). Aucune règle de jeu ici. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var CHEVRON = '<svg viewBox="0 0 10 14" width="9" height="12" aria-hidden="true"><path d="M2 2 L8 7 L2 12" fill="none" stroke="currentColor" stroke-width="2"/></svg>';
  /* o = { id, titre, ouvrir (clic sur le titre), actions (éléments à droite du titre), classe, label } */
  JG.panneau = function (o) {
    var corps = h("div", { class: "pan-corps " + (o.classeCorps || "") });
    var titre = o.ouvrir
      ? h("button", { type: "button", class: "pan-titre-bt", on: { click: o.ouvrir }, title: "Ouvrir la vue détaillée" }, o.titre, JG.u.html(CHEVRON))
      : h("span", { class: "pan-titre-txt" }, o.titre, JG.u.html(CHEVRON));
    var tete = h("header", { class: "pan-tete" }, h("h2", { class: "pan-titre" }, titre), o.actions ? h("div", { class: "pan-actions" }, o.actions) : null);
    var el = h("section", { class: "pan " + (o.classe || ""), "data-pan": o.id, "aria-label": o.label || o.titre }, tete, corps);
    el.corps = corps; el.tete = tete; el.titreEl = titre.parentNode;
    return el;
  };
  /* vues = { "Nom du sous-onglet": { rangs: ["1fr", "220px"], p: [[idPanneau, colonnes, rang(0..)], …] } } */
  JG.grille = function (conteneur, panneaux, vues, courante) {
    var g = h("div", { class: "grille" });
    Object.keys(panneaux).forEach(function (id) { g.appendChild(panneaux[id]); });
    conteneur.appendChild(g);
    var api = {
      el: g, vue: courante,
      montrer: function (nom) {
        var v = vues[nom]; if (!v) return; api.vue = nom;
        g.style.gridTemplateRows = v.rangs.join(" ");
        Object.keys(panneaux).forEach(function (id) { panneaux[id].hidden = true; });
        v.p.forEach(function (x) { var el = panneaux[x[0]]; el.hidden = false; el.style.gridColumn = "span " + x[1]; el.style.gridRow = String((x[2] || 0) + 1); });
        JG.bus.emettre("grille", nom);
      }
    };
    api.montrer(courante);
    return api;
  };
  JG.vide = function (texte, bouton) { return h("div", { class: "vide" }, h("p", null, texte), bouton || null); };
})();

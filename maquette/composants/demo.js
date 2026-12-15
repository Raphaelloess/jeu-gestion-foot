/* Bouton d'ambiance de DÉMONSTRATION : petit, discret, hors de la couche système. À retirer du jeu final. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, panneau;
  function groupe(legende, cle, options, valeur, appliquer) {
    var rang = h("div", { class: "rang", role: "group", "aria-label": legende });
    options.forEach(function (o) {
      var b = h("button", { type: "button", "aria-pressed": String(valeur() === o[0]), on: { click: function () { appliquer(o[0]); rafraichir(); } } }, o[1]);
      rang.appendChild(b);
    });
    return h("fieldset", null, h("legend", null, legende), rang);
  }
  function rafraichir() { JG.demo.dessiner(); JG.bus.emettre("etat"); }
  JG.demo = {
    monter: function (racine) {
      var btn = h("button", { type: "button", "aria-expanded": "false", on: { click: function () { var o = panneau.hidden; panneau.hidden = !o; btn.setAttribute("aria-expanded", String(o)); if (o) JG.demo.dessiner(); } } }, "Ambiance ▾");
      panneau = h("div", { class: "demo-panneau", hidden: true });
      racine.appendChild(h("div", { class: "demo" }, panneau, btn));
      JG.demo.btn = btn;
    },
    dessiner: function () {
      var E = JG.etat; JG.u.vider(panneau);
      panneau.appendChild(groupe("Météo", "m", [[null, "Selon le jour"], ["degage", "Dégagé"], ["couvert", "Couvert"], ["pluie", "Pluie"], ["gel", "Gel"]], function () { return E.meteoForcee; }, function (v) { E.meteoForcee = v; }));
      panneau.appendChild(groupe("Dernière rencontre", "r", [["defaite", "Défaite 1–2"], ["victoire", "Victoire"]], function () { return E.resultat; }, function (v) { E.resultat = v; }));
      panneau.appendChild(groupe("Heure", "h", [[null, "Selon la journée"], ["soir", "Fin d'après-midi"], ["nuit", "Nuit"]], function () { return E.heureForcee; }, function (v) { E.heureForcee = v; }));
      panneau.appendChild(groupe("Animations du décor", "a", [[true, "Activées"], [false, "Désactivées"]], function () { return E.anim; }, function (v) { JG.reglerAnim(v); }));
      panneau.appendChild(groupe("Aller à", "j", [["mar", "Mardi 15"], ["sam", "Samedi 19"]], function () { return null; }, function (v) {
        if (v === "mar") { E.jour = D.calendrier.jourDepart; E.moment = "matin"; E.phase = "semaine"; JG.aller("messages"); }
        else { E.jour = 5; E.moment = "apres-midi"; E.phase = "vestiaire"; [1, 2].forEach(function (i) { var m = E.msgs[i]; if (!m.traite) { m.traite = true; m.lu = true; m.reponse = m.reponse || "Réponse donnée avant le week-end."; } }); JG.aller("causerie"); }
      }));
      panneau.appendChild(h("div", { class: "pied" }, "Réglages de démonstration."));
    }
  };
  JG.reglerAnim = function (on) {
    JG.etat.anim = !!on; document.documentElement.setAttribute("data-anim", on ? "on" : "off");
    try { localStorage.setItem("jg-anim", on ? "on" : "off"); } catch (e) {}
    JG.bus.emettre("anim");
  };
})();

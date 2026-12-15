/* Réglages d'affichage et de DÉMONSTRATION (à retirer ou à ranger dans Options dans le jeu final) :
   thème d'équipe (4 clubs d'essai), niveau d'information, saut de jour. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, panneau;
  function groupe(legende, options, valeur, appliquer) {
    var rang = h("div", { class: "rang", role: "group", "aria-label": legende });
    options.forEach(function (o) {
      rang.appendChild(h("button", { type: "button", "aria-pressed": String(valeur() === o[0]), "data-v": String(o[0]), on: { click: function () { appliquer(o[0]); JG.demo.dessiner(); JG.bus.emettre("etat"); } } }, o[1]));
    });
    return h("fieldset", null, h("legend", null, legende), rang);
  }
  JG.demo = {
    monter: function (racine) {
      panneau = h("div", { class: "demo-panneau", id: "demo-panneau", hidden: true, role: "dialog", "aria-label": "Réglages et démonstration" });
      racine.appendChild(panneau); JG.demo.panneau = panneau;
    },
    ouvert: function () { return !panneau.hidden; },
    basculer: function (o) {
      var ouvrir = typeof o === "boolean" ? o : panneau.hidden; panneau.hidden = !ouvrir;
      var b = document.querySelector(".menu-reglages"); if (b) b.setAttribute("aria-expanded", String(ouvrir));
      if (ouvrir) { JG.demo.dessiner(); var f = panneau.querySelector("button"); if (f) f.focus(); } else if (b) b.focus();
    },
    dessiner: function () {
      var E = JG.etat; JG.u.vider(panneau);
      panneau.appendChild(h("h2", { class: "demo-titre" }, "Réglages et démonstration", h("button", { type: "button", class: "btn", on: { click: function () { JG.demo.basculer(false); } } }, "Fermer (Échap)")));
      panneau.appendChild(groupe("Club d'essai (couleurs de l'équipe)", D.clubsEssai.map(function (c) { return [c.id, c.nom]; }), function () { return JG.theme.courant.club.id; }, function (v) { JG.theme.choisir(v); JG.systeme.maj(); }));
      panneau.appendChild(h("fieldset", null, h("legend", null, "Niveau d'information"), h("div", { class: "rang" }, JG.segment())));
      panneau.appendChild(groupe("Aller à", [["mar", "Mardi 15"], ["sam", "Samedi 19"]], function () { return null; }, function (v) {
        if (v === "mar") { E.jour = D.calendrier.jourDepart; E.moment = "matin"; E.phase = "semaine"; JG.aller("messages", { reinit: true }); }
        else { E.jour = 5; E.moment = "apres-midi"; E.phase = "vestiaire"; [1, 2].forEach(function (i) { var m = E.msgs[i]; if (!m.traite) { m.traite = true; m.lu = true; m.reponse = m.reponse || "Réponse donnée avant le week-end."; } }); JG.aller("causerie", { reinit: true }); }
      }));
    }
  };
})();

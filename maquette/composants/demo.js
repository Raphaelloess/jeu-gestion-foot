/* Réglages d'affichage et de DÉMONSTRATION (à retirer ou à ranger dans Options dans le jeu final) :
   thème d'équipe (4 clubs d'essai), transparence des panneaux, niveau d'information, ambiance du décor, saut de jour. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, panneau;
  function groupe(legende, options, valeur, appliquer) {
    var rang = h("div", { class: "rang", role: "group", "aria-label": legende });
    options.forEach(function (o) {
      rang.appendChild(h("button", { type: "button", "aria-pressed": String(valeur() === o[0]), "data-v": String(o[0]), on: { click: function () { appliquer(o[0]); JG.demo.dessiner(); JG.bus.emettre("etat"); } } }, o[1]));
    });
    return h("fieldset", null, h("legend", null, legende), rang);
  }
  function curseur() {
    var sortie = h("output", { class: "op-val", for: "op-curseur" }, JG.theme.pct + " %");
    var c = h("input", { type: "range", id: "op-curseur", min: "70", max: "95", step: "1", value: String(JG.theme.pct), "aria-label": "Transparence des panneaux, de 70 à 95 pour cent d'opacité",
      on: {
        input: function () { JG.theme.opacite(+c.value); sortie.textContent = c.value + " %"; },
        keydown: function (e) {
          var d = { PageUp: 5, PageDown: -5 }[e.key];
          if (d) { e.preventDefault(); c.value = String(Math.max(70, Math.min(95, +c.value + d))); c.dispatchEvent(new Event("input")); }
          else if (e.key === "Home") { e.preventDefault(); c.value = "70"; c.dispatchEvent(new Event("input")); }
          else if (e.key === "End") { e.preventDefault(); c.value = "95"; c.dispatchEvent(new Event("input")); }
        }
      } });
    return h("fieldset", { class: "op-bloc" }, h("legend", null, "Transparence des panneaux"),
      h("p", { class: "aide" }, "Plus la valeur est basse, plus le décor se voit. Flèches ±1, Page haut et Page bas ±5, Début et Fin = bornes. Touche V maintenue : on ne voit que le décor."),
      h("div", { class: "op-rang" }, h("span", null, "Décor"), c, h("span", null, "Opaque"), sortie),
      h("button", { type: "button", class: "btn", on: { click: function () { JG.theme.opacite(82); c.value = "82"; sortie.textContent = "82 %"; } } }, "Rétablir 82 %"));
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
      panneau.appendChild(curseur());
      panneau.appendChild(h("fieldset", null, h("legend", null, "Niveau d'information"), h("div", { class: "rang" }, JG.segment())));
      panneau.appendChild(groupe("Météo du décor", [[null, "Selon le jour"], ["degage", "Dégagé"], ["couvert", "Couvert"], ["pluie", "Pluie"], ["gel", "Gel"]], function () { return E.meteoForcee; }, function (v) { E.meteoForcee = v; }));
      panneau.appendChild(groupe("Dernière rencontre", [["defaite", "Défaite 1–2"], ["victoire", "Victoire"]], function () { return E.resultat; }, function (v) { E.resultat = v; }));
      panneau.appendChild(groupe("Heure du décor", [[null, "Selon la journée"], ["soir", "Fin d'après-midi"], ["nuit", "Nuit"]], function () { return E.heureForcee; }, function (v) { E.heureForcee = v; }));
      panneau.appendChild(groupe("Aller à", [["mar", "Mardi 15"], ["sam", "Samedi 19"]], function () { return null; }, function (v) {
        if (v === "mar") { E.jour = D.calendrier.jourDepart; E.moment = "matin"; E.phase = "semaine"; JG.aller("messages", { reinit: true }); }
        else { E.jour = 5; E.moment = "apres-midi"; E.phase = "vestiaire"; [1, 2].forEach(function (i) { var m = E.msgs[i]; if (!m.traite) { m.traite = true; m.lu = true; m.reponse = m.reponse || "Réponse donnée avant le week-end."; } }); JG.aller("causerie", { reinit: true }); }
      }));
    }
  };
  JG.bus.sur("etat", function () { if (panneau && !panneau.hidden) { /* le décor suit les réglages sans fermer le panneau */ JG.lieu.redessiner(); } });
})();

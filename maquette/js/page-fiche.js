/* Écran 04 : Fiche joueur. Panneaux complets pour Noé Valcourt ; pour les autres, l'identité et l'avis signé, le reste dit « non rédigé ». */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var ONGLETS = ["Résumé", "Rapports", "Parcours", "Stats", "Contrat", "Développement", "Historique"], onglet = "Résumé", filtreRap = "tous", actionsOuvert = false;

  var majActions = null;
  function ligne(ic, l, v) { return h("li", null, JG.ic(ic, 20), h("span", null, l), h("span", { class: "v" }, v)); }
  function pm(liste, plus) {
    return h("ul", { class: "pm" }, liste.map(function (x) { return h("li", null, h("span", { class: "ic " + (plus ? "plus" : "moins"), role: "img", "aria-label": plus ? "Point fort" : "À améliorer" }, JG.ic(plus ? "plus" : "moins", 14)), x.t, h("span", { class: "signe" }, "(" + x.s + ")")); }));
  }
  function bandeau(j, F, V) {
    var id = V && V.identite;
    var postes = F && F.aisance ? F.aisance.map(function (a) { return a.poste; }).filter(function (p) { return p !== j.poste; }) : [];
    return h("section", { class: "pan f-id", "aria-label": "Identité du joueur" },
      h("div", null, h("span", { class: "numero", "aria-hidden": "true" }, String(j.n)), h("div", { class: "ecusson-p" }, JG.ecusson("US Valbrune", 36)), JG.portrait(j.nom, "portrait portrait-f")),
      h("div", null, h("dl", null, h("dt", null, "Nationalité"), h("dd", { class: "nat-l" }, j.nat), h("dt", null, "Âge"), h("dd", { class: "nat-l" }, j.age + " ans"),
        h("dt", null, "Taille"), h("dd", null, (j.taille || "non mesuré dans cette maquette")), h("dt", null, "Pied"), h("dd", null, j.pied === "gauche" ? "Gaucher" : "Droitier"))),
      h("div", null, h("h3", null, "Sous contrat avec l'US Valbrune"), h("div", null, "Jusqu'en " + j.contrat.replace("prêté jusqu'en ", "")),
        h("dl", { style: { "margin-top": ".7rem" } }, h("dt", null, "Statut"), h("dd", null, h("span", { class: "chip" }, j.statut), " ", h("span", { class: "signe" }, "(M.V.)")), h("dt", null, "Groupe"), h("dd", null, h("span", { class: "chip" }, "Équipe première")))),
      h("div", null, h("h3", null, "Appréciation générale"), h("blockquote", null, V ? V.appreciation.texte : j.avis.texte), h("div", { class: "f-sig" }, "\u2014 " + (V ? V.appreciation.signe + ", " + V.appreciation.role.toLowerCase() : D.staff[D.staffParInitiales[j.avis.signe]].court))),
      h("div", null, h("h3", null, "Disponibilité"), V ? [V.disponibilite.lignes.map(function (l, i) { return h("div", { class: "dispo", style: { "margin-bottom": ".4rem" } }, h("span", { class: "coche-v " + (i ? "orange" : "") }, JG.ic(i ? "plus" : "coche", 14)), l + (i ? " (" + V.disponibilite.alerte + ")" : "")); }), h("div", { class: "signe" }, "\u2014 " + V.disponibilite.signe)] : JG.dispo(j)));
  }
  function profil(j, F) {
    var autres = F && F.aisance ? F.aisance.filter(function (a) { return a.poste !== j.poste; }) : [];
    return JG.pan("Profil de jeu", h("div", { class: "profil-corps" },
      JG.terrain(j.poste, autres.map(function (a) { return a.poste; }), "v"),
      h("div", null, h("h4", null, "Poste naturel"), h("ul", null, h("li", null, j.poste)), h("h4", null, "Autres postes"),
        autres.length ? h("ul", null, autres.map(function (a) { return h("li", null, a.poste + " (" + a.mot + ") ", h("span", { class: "signe" }, "(M.V.)")); })) : h("p", { class: "vide" }, "Non rédigé dans cette maquette."))), "f-profil");
  }
  function rapports(V) {
    var corps = h("div");
    var puces = h("div", { class: "filtres-rap", role: "group", "aria-label": "Filtrer les rapports" });
    var n = V ? { tous: V.rapports.length, tech: V.rapports.filter(function (r) { return r.cat === "tech"; }).length, med: V.rapports.filter(function (r) { return r.cat === "med"; }).length } : { tous: 0, tech: 0, med: 0 };
    function dessiner() {
      JG.u.vider(puces); JG.u.vider(corps);
      [["tous", "Tous"], ["tech", "Staff technique"], ["med", "Médical"]].forEach(function (f) {
        puces.appendChild(h("button", { class: "puce", "aria-pressed": filtreRap === f[0] ? "true" : "false", on: { click: function () { filtreRap = f[0]; dessiner(); } } }, f[1] + " (" + n[f[0]] + ")"));
      });
      if (!V) { corps.appendChild(h("p", { class: "vide" }, "Aucun rapport rédigé dans cette maquette pour ce joueur.")); return; }
      V.rapports.filter(function (r) { return filtreRap === "tous" || r.cat === filtreRap; }).forEach(function (r) { corps.appendChild(JG.citation(r)); });
    }
    dessiner();
    return JG.pan("Rapports du staff", corps, "f-rap", puces);
  }
  function points(V) {
    return h("div", { class: "f-pts" }, JG.pan("Points forts", V ? pm(V.forts, true) : h("p", { class: "vide" }, "Non rédigé.")), JG.pan("Points à améliorer", V ? pm(V.ameliorer, false) : h("p", { class: "vide" }, "Non rédigé.")));
  }
  function bas(j, F, V) {
    var non = function (t) { return h("p", { class: "vide" }, t || "Non rédigé dans cette maquette."); };
    var forme = V ? h("div", null, h("ul", { class: "lignes" }, ligne("maillot", "Forme", V.formeMot.t + " (" + V.formeMot.s + ")")),
      h("div", { class: "serie" }, h("span", null, "Série de l'équipe"), h("div", { class: "formes" }, D.club.serie.map(function (l) { return JG.pastilleForme(l, true); }))),
      h("ul", { class: "lignes", style: { "margin-top": ".5rem" } }, ligne("effectif", "Titularisations", V.utilisation.titularisations.replace(" titularisations", "")), ligne("horloge", "Minutes jouées", V.utilisation.minutes), ligne("ballon", "Buts / Passes décisives", V.utilisation.butsPasses), ligne("calendrier", "Dernier match", V.utilisation.dernier))) : non();
    var saison = V ? h("ul", { class: "lignes" }, h("li", { class: "txt2" }, V.saison.competition), ligne("maillot", "Matchs", String(V.saison.matchs)), ligne("ballon", "Buts", String(V.saison.buts)), ligne("passe", "Passes décisives", String(V.saison.passes)), ligne("horloge", "Minutes", V.saison.minutes)) : non();
    var parc = V ? h("ul", { class: "parc" }, V.parcours.map(function (p) { return h("li", null, h("span", { class: "point" }), JG.ecusson(p.club, 26), h("div", null, h("b", null, p.club), h("div", { class: "txt2" }, p.periode))); })) : non();
    var contrat = h("div", null, h("div", { class: "dispo", style: { "margin-bottom": ".7rem" } }, JG.ic("document", 28), h("div", null, V ? V.contrat.echeance : "Jusqu'en " + j.contrat.replace("prêté jusqu'en ", ""))));
    var ctx = V ? h("ul", { class: "ctx" }, V.contexte.map(function (c) { return h("li", null, h("span", { class: "l" }, c.l), h("span", { class: "v" }, c.v), h("span", { class: "signe" }, "(" + c.s + ")")); })) : non();
    return [JG.pan("Forme et utilisation", forme, "f-b1"), JG.pan("Statistiques de saison", saison, "f-b2", null), JG.pan("Parcours", parc, "f-b3"), JG.pan("Contrat", [contrat, h("p", { class: "txt2" }, "Clauses : non définies dans la maquette.")], "f-b4"), JG.pan("Contexte", ctx, "f-b5")];
  }

  JG.pages.joueur = function (e) {
    var j = D.joueur(e.id), F = D.fiches[j.id], V = F && F.v7, ordre = JG.postesTries(), i = ordre.indexOf(j.id);
    var racine = h("div", { style: { display: "contents" } });
    var aller = function (k) { location.hash = "#/joueur/" + ordre[(i + k + ordre.length) % ordre.length]; };
    var actions = h("div", { class: "menu-actions" });
    function menuActions() {
      JG.u.vider(actions);
      var b = h("button", { class: "btn", "aria-haspopup": "true", "aria-expanded": actionsOuvert ? "true" : "false", on: { click: function () { actionsOuvert = !actionsOuvert; menuActions(); } } }, "Actions", JG.ic("bas", 16));
      actions.appendChild(b);
      if (actionsOuvert) actions.appendChild(h("ul", { role: "menu" }, (V ? V.actions : ["Écrire à la présidente"]).map(function (a) { return h("li", null, h("button", { role: "menuitem", on: { click: function () { actionsOuvert = false; menuActions(); JG.toast("Maquette : l'action « " + a + " » n'est pas encore branchée."); } } }, a)); })));
    }
    majActions = menuActions;
    function dessiner() {
      JG.u.vider(racine);
      racine.appendChild(h("div", { class: "fiche-tete" }, h("div", null, h("h1", { class: "titre" }, j.n + ". " + j.nom), h("p", { class: "sous-titre" }, j.poste + ", US Valbrune")),
        h("div", { class: "fiche-nav" }, h("button", { class: "btn carre", "aria-label": "Joueur précédent", title: "Joueur précédent", on: { click: function () { aller(-1); } } }, JG.ic("chevg", 18)),
          h("button", { class: "btn carre", "aria-label": "Joueur suivant", title: "Joueur suivant", on: { click: function () { aller(1); } } }, JG.ic("chev", 18)), actions)));
      menuActions();
      racine.appendChild(JG.onglets(ONGLETS, onglet, function (n) { onglet = n; dessiner(); racine.querySelector('[aria-selected="true"]').focus(); }, "Sections de la fiche"));
      if (onglet !== "Résumé") { racine.appendChild(h("div", { class: "bientot" }, h("section", { class: "pan" }, h("h2", { class: "pan-titre sans-filet" }, onglet), h("p", null, "Cet onglet n'est pas encore maquetté.")))); return; }
      racine.appendChild(h("div", { class: "fiche" }, bandeau(j, F, V), profil(j, F), rapports(V), points(V), bas(j, F, V)));
    }
    onglet = "Résumé"; actionsOuvert = false; dessiner();
    return racine;
  };
  /* Échap : sortir du menu Actions, puis revenir à l'Effectif. Flèches gauche/droite d'un onglet gérées dans JG.onglets. */
  document.addEventListener("keydown", function (e) {
    if (e.key !== "Escape" || !/^#\/joueur\//.test(location.hash)) return;
    if (actionsOuvert) { actionsOuvert = false; if (majActions) majActions(); var b = document.querySelector(".menu-actions button"); if (b) b.focus(); return; }
    location.hash = "#/effectif";
  });
})();

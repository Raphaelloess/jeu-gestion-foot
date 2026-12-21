/* Cadre commun : barre haute, menu gauche, routage par adresse (#/accueil, #/effectif, #/joueur/valcourt, #/bientot/tactique).
   L'interface n'invente rien : tout vient de JG.donnees. */
(function () {
  var JG = window.JG, h = JG.u.h;

  JG.nonLus = function () { return JG.donnees.messages.filter(function (m) { return !m.lu; }); };
  JG.toast = function (texte) {
    var z = document.querySelector(".toasts"), t = h("div", { class: "toast", role: "status" }, texte); z.appendChild(t);
    setTimeout(function () { if (t.parentNode) t.parentNode.removeChild(t); }, 3500);
  };
  /* Pièces de page réutilisées */
  JG.pan = function (titre, contenu, classe, extra) {
    return h("section", { class: "pan " + (classe || "") }, titre ? h("h2", { class: "pan-titre" }, titre, extra) : null, contenu);
  };
  JG.onglets = function (liste, actif, auChoix, etiquette) {
    var barre = h("div", { class: "onglets", role: "tablist", "aria-label": etiquette });
    liste.forEach(function (nom) {
      var b = h("button", { role: "tab", "aria-selected": nom === actif ? "true" : "false", tabindex: nom === actif ? "0" : "-1", on: { click: function () { auChoix(nom); } } }, nom);
      barre.appendChild(b);
    });
    barre.addEventListener("keydown", function (e) {      // flèches gauche/droite entre onglets
      if (e.key !== "ArrowRight" && e.key !== "ArrowLeft") return;
      var i = liste.indexOf(actif) + (e.key === "ArrowRight" ? 1 : -1); if (i < 0 || i >= liste.length) return;
      e.preventDefault(); auChoix(liste[i], true);
    });
    return barre;
  };
  JG.pastilleForme = function (l, petit) { return h("span", { class: "forme " + l + (petit ? " petit" : ""), "aria-label": { V: "Victoire", N: "Nul", D: "Défaite" }[l] }, l); };
  JG.heure = function (s) { return s.replace(/\s*h\s*/, ":").replace(/[\u00a0\u202f]/g, ""); };

  var MENU = [
    [["accueil", "Vue d'ensemble", "accueil", "#/accueil"], ["boite", "Boîte de réception", "boite", "#/bientot/boite"], ["effectif", "Effectif", "effectif", "#/effectif"], ["dynamique", "Dynamique", "dynamique", "#/bientot/dynamique"], ["tactique", "Tactique", "tactique", "#/bientot/tactique"], ["entrainement", "Entraînement", "entrainement", "#/bientot/entrainement"], ["staff", "Staff", "staff", "#/bientot/staff"]],
    [["recrutement", "Recrutement", "recrutement", "#/bientot/recrutement"], ["transferts", "Transferts", "transferts", "#/bientot/transferts"]],
    [["calendrier", "Calendrier", "calendrier", "#/bientot/calendrier"], ["competitions", "Compétitions", "competitions", "#/bientot/competitions"], ["statistiques", "Statistiques", "stats", "#/bientot/statistiques"], ["club", "Club", "club", "#/bientot/club"]]
  ];
  JG.titreMenu = {}; MENU.forEach(function (g) { g.forEach(function (e) { JG.titreMenu[e[0]] = e[1]; }); });

  function barre() {
    var c = JG.donnees.club, cal = JG.donnees.calendrier, jour = cal.jours[cal.jourDepart], nl = JG.nonLus().length;
    var champ = h("input", { type: "search", placeholder: "Rechercher un joueur, un club, une compétition…", "aria-label": "Rechercher un joueur, un club, une compétition" });
    champ.addEventListener("keydown", function (e) {
      if (e.key !== "Enter") return; var q = champ.value.trim().toLowerCase(); if (!q) return;
      var j = JG.donnees.joueurs.filter(function (x) { return x.nom.toLowerCase().indexOf(q) >= 0; })[0];
      if (j) { champ.value = ""; location.hash = "#/joueur/" + j.id; } else JG.toast("Aucun joueur de l'effectif ne correspond. La recherche de clubs et de compétitions arrive bientôt.");
    });
    var ic = function (nom, lib, cible, badge) { return h("button", { class: "btn-ic", "aria-label": lib, title: lib, on: { click: function () { location.hash = cible; } } }, JG.ic(nom, 26), badge ? h("span", { class: "pastille" }, String(badge)) : null); };
    return [
      h("div", { class: "logo" }, JG.ecusson("US Valbrune", 40), h("div", null, h("div", { class: "logo-nom" }, c.nom), h("div", { class: "logo-saison" }, "Saison 2026/27"))),
      h("header", { class: "barre" },
        h("button", { class: "btn-ic", "aria-label": "Page précédente", title: "Page précédente", on: { click: function () { history.back(); } } }, JG.ic("gauche", 26)),
        h("button", { class: "btn-ic", "aria-label": "Page suivante", title: "Page suivante", on: { click: function () { history.forward(); } } }, JG.ic("droite", 26)),
        h("label", { class: "recherche" }, JG.ic("chercher", 22), champ),
        h("div", { class: "barre-vide" }),
        ic("boite", "Boîte de réception, " + nl + " non lus", "#/bientot/boite", nl), ic("staff", "Staff", "#/bientot/staff"), ic("aide", "Aide", "#/bientot/aide"), ic("reglages", "Réglages", "#/bientot/reglages"),
        h("div", { class: "sep-v" }),
        h("div", { class: "date" }, jour.barre, h("span", null, "Matin (09:00)")),
        h("button", { class: "continuer", on: { click: function () { JG.toast("Maquette : le temps n'avance pas, vous restez au mardi 15 décembre, matin."); } } }, "Continuer", JG.ic("chevrons", 18)))
    ];
  }
  function menu() {
    var nav = h("nav", { class: "menu", "aria-label": "Menu principal" });
    MENU.forEach(function (g) {
      var ul = h("ul");
      g.forEach(function (e) {
        var a = h("a", { href: e[3], "data-menu": e[0] }, JG.ic(e[2], 24), h("span", null, e[1]));
        if (e[0] === "boite") a.appendChild(h("span", { class: "compteur", "aria-label": JG.nonLus().length + " non lus" }, String(JG.nonLus().length)));
        ul.appendChild(h("li", null, a));
      });
      nav.appendChild(h("div", { class: "menu-groupe" }, ul));
    });
    nav.appendChild(JG.stade());
    return nav;
  }

  function entree(hash) {
    var p = (hash || "").replace(/^#\/?/, "").split("/");
    if (p[0] === "effectif") return { page: "effectif", menu: "effectif" };
    if (p[0] === "joueur" && JG.donnees.joueur(p[1])) return { page: "joueur", id: p[1], menu: "effectif" };
    if (p[0] === "bientot") return { page: "bientot", id: p[1] || "", menu: p[1] };
    return { page: "accueil", menu: "accueil" };
  }
  JG.rendre = function () {
    var e = entree(location.hash), zone = document.getElementById("contenu");
    JG.u.vider(zone); document.title = "US Valbrune";
    var fn = JG.pages[e.page]; zone.appendChild(fn(e));
    document.querySelectorAll(".menu a").forEach(function (a) { if (a.getAttribute("data-menu") === e.menu) a.setAttribute("aria-current", "page"); else a.removeAttribute("aria-current"); });
    zone.scrollTop = 0;
    var t = zone.querySelector("h1"); if (t) { t.setAttribute("tabindex", "-1"); document.title = t.textContent + " : US Valbrune"; if (JG.focusTitre) t.focus({ preventScroll: true }); }
  };
  JG.monter = function (app) {
    barre().forEach(function (x) { app.appendChild(x); });
    app.appendChild(menu());
    app.appendChild(h("main", { id: "contenu", class: "contenu" }));
    app.appendChild(h("div", { class: "toasts", "aria-live": "polite" }));
    window.addEventListener("hashchange", function () { JG.focusTitre = true; JG.rendre(); });
    JG.rendre();
    JG.focusTitre = true;
  };
})();

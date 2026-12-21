/* Écran 5 : Recrutement (la cellule). Liste de suivi triable + rapport signé de Paul Dessange.
   Seul endroit du jeu où un prix s'affiche : l'offre en négociation. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, RD = D.recrutement, E = function () { return JG.etat; };
  var racine, table, onglet = "Suivi", offreRetiree = false;
  var RANG = {}; D.niveauxConnaissance.forEach(function (n, i) { RANG[n.mot] = i; });

  function colonnes() {
    return [
      { cle: "nom", titre: "Nom", largeur: "20%", classe: "nom", rend: function (t) { return h("button", { type: "button", class: "lien-nom", tabindex: "-1", on: { click: function (ev) { ev.stopPropagation(); JG.fiche.ouvrir(t.id); } } }, t.nom); } },
      { cle: "nat", titre: "Nat.", largeur: "12%", masque: "col-etroit", classe: "gris" },
      { cle: "poste", titre: "Poste", largeur: "16%", classe: "multi" },
      { cle: "age", titre: "Âge", largeur: "5%", classe: "num" },
      { cle: "club", titre: "Club", largeur: "17%", classe: "multi" },
      { cle: "connaissance", titre: "Connaissance", largeur: "13%", tri: function (t) { return RANG[t.connaissance]; } },
      { cle: "avis", titre: "Avis de Paul Dessange", largeur: "17%", classe: "multi", rend: function (t) { return h("span", { class: "avis-pd" }, t.avis); } }
    ];
  }
  /* « e » qui saute : la machine à écrire a un défaut, le texte reste lisible. */
  function machine(t) {
    var i = t.indexOf("e", Math.floor(t.length / 2));
    if (i < 0) return t;
    return [t.slice(0, i), h("span", { class: "saute" }, "e"), t.slice(i + 1)];
  }
  function attributs(rap) {
    var m = E().niveau;
    return h("ul", { class: "rap-attrs" }, rap.attributs.map(function (a) {
      var v = m === "mots" ? a.mot : (a.fourch || "pas observé");
      return h("li", null, h("span", { class: "lib" }, a.lib), h("strong", null, v));
    }));
  }
  function rapport() {
    var id = E().selSuivi, t = RD.suivi.filter(function (x) { return x.id === id; })[0], r = RD.rapports[id];
    var tete = h("div", { class: "rp-tete" },
      h("div", { class: "rp-photo" }, JG.ruban("rp-agrafe"), JG.portrait(t.id, { taille: 78, club: false })),
      h("div", null, h("h2", { class: "rp-nom" }, t.nom), h("p", { class: "rp-id" }, t.nat + " · " + t.age + " ans · " + t.poste.toLowerCase() + " · " + t.club),
        h("p", { class: "rp-niveau" }, h("span", { class: "maj" }, "Niveau de connaissance "), h("strong", null, JG.u.cap(t.connaissance)), r ? " · Vu " + r.vues + " fois par Paul Dessange" : " · Vu une ou deux fois")));
    var f = h("section", { class: "feuille rap rap-tape t-b", "aria-label": "Rapport sur " + t.nom }, JG.ruban("rp-ruban"), JG.tache("rp-tache"), tete);
    if (!r) {
      f.appendChild(h("p", { class: "machine" }, "Rapport pas encore rédigé."));
      f.appendChild(h("p", { class: "machine" }, "Avis de Paul Dessange : " + t.avis + "."));
      f.appendChild(h("p", { class: "petit" }, "Paul Dessange n'a pas encore remis de rapport complet."));
      return f;
    }
    var corps = h("div", { class: "rp-corps" },
      h("p", { class: "rp-appr machine" }, machine(r.appreciation)),
      h("div", { class: "rp-deux" },
        h("div", null, h("h3", { class: "maj" }, "Trois forces"), h("ul", { class: "machine force" }, r.forces.map(function (x) { return h("li", null, x); }))),
        h("div", null, h("h3", { class: "maj" }, "Trois doutes"), h("ul", { class: "machine doute" }, r.doutes.map(function (x) { return h("li", null, x); })))),
      h("div", { class: "rp-deux" },
        h("div", null, h("h3", { class: "maj" }, "Comparaison avec l'effectif"), h("p", { class: "machine" }, r.comparaison)),
        h("div", null, h("h3", { class: "maj" }, "Recommandation"), h("p", { class: "machine" }, r.recommandation))),
      h("div", { class: "rp-attr" }, h("div", { class: "rp-attr-tete" }, h("h3", { class: "maj" }, "Ce que j'ai pu mesurer ", JG.signature("pd")), h("div", { class: "segment" }, "Affichage :", JG.segment())), attributs(r)),
      h("blockquote", { class: "rp-confiance" }, h("span", { class: "machine grand" }, "« " + r.confiance + " »"), h("span", { class: "sign-main" }, "Paul Dessange")));
    f.appendChild(corps);
    var n = r.negociation;
    if (n) {
      var bande = offreRetiree
        ? h("div", { class: "offre retiree" }, h("p", null, h("strong", null, "Offre retirée."), " Le " + n.club + " en est informé. Aucune négociation en cours."),
            h("button", { type: "button", class: "btn", on: { click: function () { offreRetiree = false; rendreRapport(); } } }, "Refaire une offre"))
        : h("div", { class: "offre" }, h("p", { class: "offre-t" }, h("span", { class: "maj" }, "Offre en négociation"), " Négociation ouverte avec le " + n.club + ". Demande du club : ", h("strong", { class: "prix" }, n.demande), ". Notre dernière offre : ", h("strong", { class: "prix" }, n.offre), ". " + n.reponse),
            h("div", { class: "offre-actions" },
              h("button", { type: "button", class: "btn btn-action", on: { click: function () { JG.toast("La négociation se poursuit dans Transferts, pas encore disponible."); } } }, "Ouvrir la négociation"),
              h("button", { type: "button", class: "btn", on: { click: function () { offreRetiree = true; JG.toast("Offre retirée."); rendreRapport(); } } }, "Retirer l'offre"),
              h("span", { class: "conseil" }, "« " + n.conseil.t + " » ", JG.signature(n.conseil.s, { complet: true }))));
      f.appendChild(bande);
    }
    return f;
  }
  function rendreRapport() { var a = racine.querySelector(".rap"), n = rapport(); a.parentNode.replaceChild(n, a); }

  function liste() {
    var e = E();
    var cont;
    if (onglet === "Suivi") {
      table = JG.tableau({ colonnes: colonnes(), lignes: RD.suivi, id: function (t) { return t.id; }, selection: e.selSuivi, label: "Liste de suivi, 16 joueurs", classe: "suivi-table",
        onSelect: function (id) { var chg = E().selSuivi !== id; E().selSuivi = id; if (chg) { var a = racine.querySelector(".rap"), n = rapport(); a.parentNode.replaceChild(n, a); if (!JG.u.reduit() && n.animate) n.animate([{ transform: "translateX(18px)", opacity: .4 }, { transform: "none", opacity: 1 }], { duration: 120 }); } },
        onOuvrir: function (id) { JG.fiche.ouvrir(id); } });
      cont = table.el;
    } else if (onglet === "Missions de repérage") {
      cont = h("div", { class: "missions" }, e.missions.length ? h("ul", null, e.missions.map(function (m) { return h("li", null, m); })) : h("p", { class: "petit" }, "Aucune mission confiée."));
    } else if (onglet === "Rapports") {
      cont = h("ul", { class: "missions" }, h("li", null, h("button", { type: "button", class: "btn-texte", on: { click: function () { E().selSuivi = "velasco"; onglet = "Suivi"; rendre(); } } }, "Velasco (CA Rivasol) : rapport après la quatrième vue"), " ", JG.signature("pd")),
        h("li", null, h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller("causerie"); } } }, RD.rapportAvantMatch), " ", JG.signature("pd")));
    } else cont = h("p", { class: "petit missions" }, "Recherche : pas encore disponible.");
    return cont;
  }
  function rendre() {
    var e = E(), c = racine.querySelector(".rc-liste-corps");
    JG.u.vider(c);
    c.appendChild(liste());
    c.appendChild(h("div", { class: "rc-mission" },
      h("p", null, h("span", { class: "maj" }, "Mission de repérage "), RD.mission.libelle + ", " + RD.mission.jours + " jours."),
      e.missionEnCours ? h("p", { class: "mission-en-cours" }, "Mission confiée : " + RD.mission.ligne + ". L'épingle de la carte est en couleur d'action.")
        : h("button", { type: "button", class: "btn", "data-act": "mission", on: { click: function () { E().missionEnCours = true; E().missions.unshift(RD.mission.ligne); JG.toast(RD.mission.depart); JG.lieu.redessiner(); rendre(); } } }, "Confier à Paul Dessange"),
      h("p", { class: "petit" }, h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller("causerie"); } } }, RD.rapportAvantMatch), " ", JG.signature("pd"))));
    var tabs = racine.querySelectorAll(".rc-onglets button");
    tabs.forEach(function (b) { b.setAttribute("aria-selected", String(b.textContent === onglet)); });
  }
  JG.ecrans.recrutement = {
    titre: "Recrutement",
    monter: function (c) {
      racine = c; onglet = "Suivi"; offreRetiree = false;
      var tabs = h("div", { class: "onglets rc-onglets", role: "tablist" }, ["Suivi", "Recherche", "Rapports", "Missions de repérage"].map(function (o) {
        return h("button", { type: "button", role: "tab", "aria-selected": String(o === onglet), on: { click: function () { onglet = o; rendre(); } } }, o); }));
      var gauche = h("section", { class: "feuille carreaux rc-liste t-a", "aria-label": "Liste de suivi" }, JG.ruban("rc-ruban"), h("h1", { class: "titre-ecran" }, "Recrutement"), tabs, h("div", { class: "rc-liste-corps" }));
      var droite = h("div", { class: "rc-droite" }, JG.u.html('<span></span>'));
      JG.u.vider(c); c.appendChild(h("div", { class: "rc-scene" }, gauche, rapport()));
      rendre();
    },
    extras: function () { return { missionEnCours: E().missionEnCours }; },
    jourChange: function () { }
  };
})();

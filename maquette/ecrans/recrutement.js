/* Écran 5 : Recrutement. Liste de suivi triable, rapport signé de Paul Dessange, recherche, contrat connu, négociation.
   Seul endroit du jeu où un prix s'affiche : l'offre en négociation. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, RD = D.recrutement, E = function () { return JG.etat; };
  var racine, table, pan = {}, grille, offreRetiree = false;
  var RANG = {}; D.niveauxConnaissance.forEach(function (n, i) { RANG[n.mot] = i; });
  var ONGLETS = ["Liste de suivi", "Rapports", "Recherche", "Négociations", "Prêts et contrats"];
  var VUES = {
    "Liste de suivi": { rangs: ["minmax(0, 1fr)", "minmax(230px, 36%)"], p: [["liste", 8, 0], ["rapport", 4, 0], ["recherche", 4, 1], ["negociation", 4, 1]] },
    "Rapports": { rangs: ["minmax(0, 1fr)"], p: [["rapports", 4, 0], ["rapport", 8, 0]] },
    "Recherche": { rangs: ["minmax(0, 1fr)"], p: [["recherche", 8, 0], ["liste", 4, 0]] },
    "Négociations": { rangs: ["minmax(0, 1fr)"], p: [["negociation", 6, 0], ["rapport", 6, 0]] },
    "Prêts et contrats": { rangs: ["minmax(0, 1fr)"], p: [["negociation", 5, 0], ["liste", 7, 0]] }
  };
  function suivi() { return RD.suivi.filter(function (x) { return x.id === E().selSuivi; })[0]; }

  function colonnes() {
    return [
      { cle: "nom", titre: "Nom", largeur: "190px", classe: "nom", rend: function (t) { return h("button", { type: "button", class: "lien-nom", tabindex: "-1", on: { click: function (ev) { ev.stopPropagation(); JG.fiche.ouvrir(t.id); } } }, t.nom); }, infobulle: function (t) { return t.nom; } },
      { cle: "poste", titre: "Poste", largeur: "170px" },
      { cle: "age", titre: "Âge", largeur: "58px", classe: "num" },
      { cle: "club", titre: "Club", largeur: "170px", masque: "etroit" },
      { cle: "connaissance", titre: "Connaissance", largeur: "150px", tri: function (t) { return RANG[t.connaissance]; } },
      { cle: "avis", titre: "Avis du recruteur", libre: true, rend: function (t) { return h("span", null, t.avis, " ", JG.signature("pd")); } }
    ];
  }
  function attributs(rap) {
    var m = E().niveau;
    return h("ul", { class: "rap-attrs" }, rap.attributs.map(function (a) { return h("li", null, h("span", { class: "lib" }, a.lib), h("strong", null, m === "mots" ? a.mot : (JG.u.fourchMots(a.fourch) || "pas observé"))); }));
  }
  function rendreRapport() {
    var t = suivi(), r = RD.rapports[t.id], c = pan.rapport.corps; JG.u.vider(c);
    c.appendChild(h("div", { class: "rp-tete" }, JG.portrait(t.id, { taille: 56 }),
      h("div", null, h("h3", { class: "rp-nom" }, t.nom), h("p", { class: "petit" }, t.nat + " · " + t.age + " ans · " + t.poste.toLowerCase() + " · " + t.club),
        h("p", null, h("span", { class: "maj" }, "Connaissance "), h("strong", null, JG.u.cap(t.connaissance)), r ? " · observé " + r.vues + " fois par Paul Dessange" : " · vu une ou deux fois"))));
    if (!r) {
      c.appendChild(h("p", null, "Pas encore observé en détail : Paul Dessange n'a pas remis de rapport complet. Avis court : " + t.avis + ". ", JG.signature("pd")));
      return;
    }
    c.appendChild(h("p", { class: "rp-appr" }, r.appreciation, " ", JG.signature("pd")));
    c.appendChild(h("div", { class: "rp-deux" },
      h("div", null, h("h3", { class: "maj" }, "Forces"), h("ul", { class: "liste-lignes" }, r.forces.map(function (x) { return h("li", null, x); }))),
      h("div", null, h("h3", { class: "maj" }, "Doutes"), h("ul", { class: "liste-lignes" }, r.doutes.map(function (x) { return h("li", null, x); })))));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Comparaison avec l'effectif")); c.appendChild(h("p", null, r.comparaison));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Recommandation")); c.appendChild(h("p", null, r.recommandation));
    c.appendChild(h("div", { class: "rp-attr-tete" }, h("h3", { class: "maj" }, "Ce que j'ai pu mesurer ", JG.signature("pd")), h("div", { class: "segment" }, "Affichage :", JG.segment())));
    c.appendChild(attributs(r));
    c.appendChild(h("p", { class: "rp-confiance" }, "« " + r.confiance + " » ", JG.signature("pd", { complet: true })));
  }
  /* Un seul panneau « Contrat et négociation » : ce qu'on sait du contrat, puis l'offre s'il y en a une (seul prix du jeu). */
  function rendreNegociation() {
    var t = suivi(), r = RD.rapports[t.id], n = r && r.negociation, c = pan.negociation.corps; JG.u.vider(c);
    c.appendChild(h("dl", { class: "rap-mots" },
      h("dt", null, "Joueur"), h("dd", null, h("strong", null, t.nom), ", " + t.poste.toLowerCase() + ", " + t.age + " ans"),
      h("dt", null, "Club actuel"), h("dd", null, t.club),
      h("dt", null, "Contrat"), h("dd", null, RD.contrats[t.id] || "inconnu tant qu'aucune offre n'est ouverte"),
      h("dt", null, "Avis du recruteur"), h("dd", null, t.avis, " ", JG.signature("pd")),
      h("dt", null, "Connaissance"), h("dd", null, JG.u.cap(t.connaissance) + (r ? ", " + r.vues + " vues" : ", rapport pas encore rédigé"))));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Négociation"));
    if (!n) { c.appendChild(h("p", { class: "petit" }, "Aucune négociation ouverte pour " + t.nom + ". Le prix n'apparaît qu'une fois une offre faite. Aucun salaire ni valeur affichés ici.")); return; }
    if (offreRetiree) {
      c.appendChild(h("p", null, h("strong", null, "Offre retirée."), " Le " + n.club + " en est informé. Aucune négociation en cours."));
      c.appendChild(h("button", { type: "button", class: "btn", on: { click: function () { offreRetiree = false; rendreNegociation(); } } }, "Refaire une offre")); return;
    }
    c.appendChild(h("p", null, "Négociation ouverte avec le " + n.club + "."));
    c.appendChild(h("dl", { class: "rap-mots" }, h("dt", null, "Demande du club"), h("dd", null, h("strong", { class: "prix" }, n.demande)), h("dt", null, "Notre dernière offre"), h("dd", null, h("strong", { class: "prix" }, n.offre))));
    c.appendChild(h("p", null, n.reponse));
    c.appendChild(h("p", null, "« " + n.conseil.t + " » ", JG.signature(n.conseil.s, { complet: true })));
    c.appendChild(h("div", { class: "rap-actions" },
      h("button", { type: "button", class: "btn btn-p", on: { click: function () { JG.toast("La négociation se poursuit dans Transferts, pas encore disponible."); } } }, "Ouvrir la négociation"),
      h("button", { type: "button", class: "btn", on: { click: function () { offreRetiree = true; JG.toast("Offre retirée."); rendreNegociation(); } } }, "Retirer l'offre")));
  }
  function rendreRecherche() {
    var e = E(), c = pan.recherche.corps; JG.u.vider(c);
    c.appendChild(h("p", { class: "petit" }, "Filtres de recherche (poste, âge, pays, contrat) : pas encore disponibles dans cette maquette."));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Mission de repérage"));
    c.appendChild(h("p", null, RD.mission.libelle + ", " + RD.mission.jours + " jours."));
    c.appendChild(e.missionEnCours ? h("p", null, JG.etiquette("Fait", "Mission confiée", "ok"), " " + RD.mission.ligne)
      : h("button", { type: "button", class: "btn", "data-act": "mission", on: { click: function () { E().missionEnCours = true; E().missions.unshift(RD.mission.ligne); JG.toast(RD.mission.depart); rendreRecherche(); } } }, "Confier à Paul Dessange"));
    if (e.missions.length) c.appendChild(h("ul", { class: "liste-lignes" }, e.missions.map(function (m) { return h("li", null, m); })));
  }
  function rendreRapports() {
    var c = pan.rapports.corps; JG.u.vider(c);
    c.appendChild(h("ul", { class: "liste-lignes" },
      RD.suivi.filter(function (t) { return RD.rapports[t.id]; }).map(function (t) { return h("li", null, h("button", { type: "button", class: "btn-texte", on: { click: function () { E().selSuivi = t.id; table.selectionner(t.id, false); rendreTout(); } } }, t.nom + " (" + t.club + ") : rapport après " + RD.rapports[t.id].vues + " vues"), " ", JG.signature("pd")); }),
      h("li", null, h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller("causerie"); } } }, RD.rapportAvantMatch), " ", JG.signature("pd"))));
  }
  function rendreTout() { rendreRapport(); rendreNegociation(); }

  JG.ecrans.recrutement = {
    titre: "Recrutement",
    sousTitre: function () { return "Liste de suivi, " + RD.suivi.length + " joueurs"; },
    monter: function (c, params) {
      racine = c; offreRetiree = false;
      pan.liste = JG.panneau({ id: "liste", titre: "Liste de suivi", classeCorps: "sans-marge", classe: "plein" });
      pan.rapport = JG.panneau({ id: "rapport", titre: "Rapport du recruteur" });
      pan.recherche = JG.panneau({ id: "recherche", titre: "Recherche" });
      pan.negociation = JG.panneau({ id: "negociation", titre: "Contrat et négociation" });
      pan.rapports = JG.panneau({ id: "rapports", titre: "Rapports reçus" });
      grille = JG.grille(c, pan, VUES, "Liste de suivi");
      table = JG.tableau({ colonnes: colonnes(), lignes: RD.suivi, id: function (t) { return t.id; }, selection: E().selSuivi, label: "Liste de suivi, 16 joueurs", classe: "suivi-table",
        onSelect: function (id) { E().selSuivi = id; rendreTout(); }, onOuvrir: function (id) { JG.fiche.ouvrir(id); } });
      pan.liste.corps.appendChild(table.el);
      rendreTout(); rendreRecherche(); rendreRapports();
      JG.systeme.sousOnglets(ONGLETS.map(function (o) { return { id: o, mot: o }; }), "Liste de suivi", function (id) { grille.montrer(id); });
    },
    jourChange: function () { }
  };
})();

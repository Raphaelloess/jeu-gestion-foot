/* Écran 3 : Effectif (le vestiaire, côté casiers). Tableau très dense + fiche rapide.
   Aucune note, aucune jauge : des mots et des avis signés. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, E = function () { return JG.etat; };
  var racine, table = null, filtres = { poste: "tous", etat: "tous" }, rapide;
  var GROUPES_POSTE = { tous: null, gardiens: ["Gardien"], defenseurs: ["Défenseur central", "Latéral droit", "Latéral gauche"], milieux: ["Milieu défensif", "Milieu central", "Milieu offensif"], attaquants: ["Ailier droit", "Ailier gauche", "Avant-centre"] };
  var GRAVITE = { "Blessé": 5, "À surveiller": 4, "Fatigué": 3, "Récidive possible": 2, "Frais": 0 };
  var triMemo = [{ cle: "poste", sens: "asc" }];

  /* Allégé : vient du groupe d'entraînement (une seule source) ou d'un repos demandé ici. */
  function allege(id) { return !!E().repos[id] || E().groupes.some(function (g) { return g.id === "allege" && g.joueurs.indexOf(id) >= 0; }); }
  var ROLE = { "Titulaire, capitaine": "Titulaire, capit.", "Titulaire, jeune à suivre": "Titulaire", "Remplaçant utile": "Remplaçant", "Blessé": "Absent" };
  function filtrer() {
    return D.joueurs.filter(function (j) {
      var g = GROUPES_POSTE[filtres.poste]; if (g && g.indexOf(j.poste) < 0) return false;
      if (filtres.etat === "dispo") return j.etiquettes.length === 0 && j.statut !== "Prêté";
      if (filtres.etat === "surveiller") return j.etiquettes.indexOf("À surveiller") >= 0 || j.etiquettes.indexOf("Fatigué") >= 0;
      if (filtres.etat === "blesses") return j.etiquettes.indexOf("Blessé") >= 0;
      return true;
    });
  }
  function colonnes() {
    return [
      { cle: "n", titre: "N°", largeur: "2.6rem", classe: "num" },
      { cle: "nom", titre: "Nom", largeur: "10.4rem", classe: "nom", rend: function (j) { return h("button", { type: "button", class: "lien-nom", tabindex: "-1", on: { click: function (ev) { ev.stopPropagation(); JG.fiche.ouvrir(j.id); } } }, j.nom); }, infobulle: function (j) { return j.nom; } },
      { cle: "nat", titre: "Nat.", largeur: "6.8rem", masque: "col-etroit", classe: "nat" },
      { cle: "poste", titre: "Poste", largeur: "8rem", classe: "multi", tri: function (j) { return D.ordrePostes.indexOf(j.poste); }, rend: function (j) { return j.poste; } },
      { cle: "age", titre: "Âge", largeur: "2.8rem", classe: "num" },
      { cle: "contrat", titre: "Contrat", largeur: "7.8rem", classe: "multi", tri: function (j) { return j.contratTri; }, infobulle: function (j) { return j.contrat; } },
      { cle: "forme", titre: "Forme", largeur: "5.6rem", classe: "gris multi" },
      /* Condition = l'état physique du moment (mot + signe d'alerte). Rôle = la place sportive : les deux ne se recoupent plus. */
      { cle: "condition", titre: "Condition", largeur: "9.9rem", classe: "multi", tri: function (j) { return (GRAVITE[j.condition.mot] || 0) + (allege(j.id) ? .5 : 0); },
        rend: function (j) {
          if (j.statut === "Prêté") return h("span", { class: "gris" }, "hors du club");
          var parts = [], icone = j.etiquettes[0];
          parts.push(icone ? JG.etiquette(icone, j.condition.mot) : h("span", null, j.condition.mot));
          if (allege(j.id)) parts.push(h("span", { class: "main allege" }, "allégé"));
          return h("span", { class: "statut" }, parts);
        }, infobulle: function (j) { return j.condition.mot + (j.condition.detail ? " : " + j.condition.detail : "") + " (" + j.condition.signe + ")" + (allege(j.id) ? ", séance allégée" : ""); } },
      { cle: "avis", titre: "Avis du staff", libre: true, tri: function (j) { return j.avis.texte; }, rend: function (j) { return h("span", { class: "avis-c" }, j.avis.texte + " ", JG.signature(j.avis.signe)); }, infobulle: function (j) { return j.avis.texte; } },
      { cle: "dernier", titre: "Dernier match", largeur: "5.4rem", masque: "col-etroit", tri: function (j) { return j.dernier.min; }, rend: function (j) { return j.dernier.texte; }, classe: "gris multi" },
      { cle: "statut", titre: "Rôle", largeur: "6.6rem", classe: "multi", tri: function (j) { return ROLE[j.statut] || j.statut; },
        rend: function (j) { return ROLE[j.statut] || j.statut; }, infobulle: function (j) { return j.statut; } }
    ];
  }
  /* Le bandeau se lit dans les mêmes données que le tableau : mêmes joueurs, mêmes mots. */
  function bandeau() {
    var fat = D.joueurs.filter(function (j) { return j.condition.mot === "Fatigué"; }), surv = D.joueurs.filter(function (j) { return j.etiquettes.indexOf("À surveiller") >= 0; });
    function liens(l) { var out = []; l.forEach(function (j, i) { if (i) out.push(i === l.length - 1 ? " et " : ", "); out.push(h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom.split(" ").slice(1).join(" "))); }); return out; }
    return h("p", { class: "eff-alerte" }, h("span", { class: "etiq" }, JG.u.html('<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.8 L12.6 12 L1.6 11.8 Z" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/></svg>'), "À surveiller"), " Cette semaine : ",
      liens(surv), " à surveiller ; ", liens(fat), " fatigués. ", JG.signature("if", { complet: true }));
  }
  /* Lecture selon le niveau d'information choisi (Mots ou Fourchettes) ; « non rédigé » quand le staff n'a rien écrit. */
  function enduranceTexte(f) {
    var a = f && f.attributs ? f.attributs.filter(function (x) { return x.lib === "Endurance"; })[0] : null;
    if (!a) return "pas encore rédigé";
    return (E().niveau === "fourchettes" && a.fourch ? a.fourch : a.mot) + (a.extra ? " (« " + a.extra + " »)" : "");
  }
  function rendreRapide(id) {
    var j = D.joueur(id || E().selEffectif), f = D.fiches[j.id];
    JG.u.vider(rapide);
    var aisance = f && f.aisance ? f.aisance[0].mot + " (" + f.aisance[0].poste.toLowerCase() + ")" : "non rédigée";
    var bloque = j.etiquettes.indexOf("Blessé") >= 0 || j.statut === "Prêté" || allege(j.id);
    rapide.appendChild(JG.ruban("rap-ruban"));
    rapide.appendChild(h("div", { class: "rap-tete" }, JG.portrait(j.id, { taille: 56 }), h("h2", { class: "rap-nom" }, j.nom)));
    rapide.appendChild(h("p", { class: "rap-id" }, j.poste + " · " + j.age + " ans · contrat " + j.contrat));
    rapide.appendChild(h("p", { class: "rap-avis" }, "« " + j.avis.texte + " » ", JG.signature(j.avis.signe, { complet: true })));
    rapide.appendChild(h("dl", { class: "rap-mots" },
      h("dt", null, "Forme"), h("dd", null, j.forme), h("dt", null, "Condition"), h("dd", null, j.condition.mot + (j.condition.detail ? ", " + j.condition.detail : "") + " ", JG.signature(j.condition.signe)),
      h("dt", null, "Aisance au poste"), h("dd", null, aisance),
      h("dt", null, "Endurance"), h("dd", null, enduranceTexte(f))));
    rapide.appendChild(h("div", { class: "rap-actions" },
      h("button", { type: "button", class: "btn btn-action", "data-act": "fiche", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, "Ouvrir la fiche"),
      h("button", { type: "button", class: "btn", "data-act": "repos", disabled: bloque, on: { click: function () { repos(j); } } }, allege(j.id) ? "Déjà allégé" : "Repos à la prochaine séance"),
      bloque && !allege(j.id) ? h("p", { class: "petit" }, j.statut === "Prêté" ? "Prêté : pas d'entraînement ici." : "Déjà aux soins.") : null));
  }
  function repos(j) {
    var e = E(); if (allege(j.id)) { JG.toast(j.nom.split(" ")[1] + " est déjà allégé."); return; }
    e.repos[j.id] = true;
    e.groupes.forEach(function (g) { g.joueurs = g.joueurs.filter(function (x) { return x !== j.id; }); });
    e.groupes.filter(function (g) { return g.id === "allege"; })[0].joueurs.push(j.id);
    JG.toast(j.nom.split(" ")[1] + " sera allégé à la séance " + (e.moment === "matin" ? "de l'après-midi." : "de demain."));
    table.maj(filtrer()); rendreRapide(j.id); table.selectionner(j.id, false);
  }
  JG.ecrans.effectif = {
    titre: "Effectif",
    monter: function (c) {
      racine = c; var e = E();
      var selP = h("select", { "aria-label": "Poste", on: { change: function (ev) { filtres.poste = ev.target.value; majTable(); } } },
        [["tous", "Poste : Tous"], ["gardiens", "Gardiens"], ["defenseurs", "Défenseurs"], ["milieux", "Milieux"], ["attaquants", "Attaquants"]].map(function (o) { return h("option", { value: o[0], selected: filtres.poste === o[0] }, o[1]); }));
      var selE = h("select", { "aria-label": "État", on: { change: function (ev) { filtres.etat = ev.target.value; majTable(); } } },
        [["tous", "État : Tous"], ["dispo", "Disponibles"], ["surveiller", "À surveiller"], ["blesses", "Blessés"]].map(function (o) { return h("option", { value: o[0], selected: filtres.etat === o[0] }, o[1]); }));
      table = JG.tableau({ colonnes: colonnes(), lignes: filtrer(), id: function (j) { return j.id; }, selection: e.selEffectif, triDefaut: [{ cle: "poste", sens: "asc" }], label: "Effectif de l'US Valbrune, 16 joueurs",
        classe: "eff-table",
        onSelect: function (id) { E().selEffectif = id; rendreRapide(id); },
        onOuvrir: function (id) { JG.fiche.ouvrir(id); },
        surTouche: function (ev) { return false; } });
      var cnt = h("span", { class: "eff-compte" });
      var feuille = h("section", { class: "feuille carreaux eff-feuille t-a", "aria-label": "Feuille d'effectif" },
        h("span", { class: "punaise p1", "aria-hidden": "true" }), h("span", { class: "punaise p2", "aria-hidden": "true" }), h("span", { class: "punaise p3", "aria-hidden": "true" }),
        h("div", { class: "eff-tete" }, h("h1", { class: "titre-ecran" }, "Effectif · ", cnt), h("div", { class: "eff-filtres" }, selP, selE), h("div", { class: "segment" }, "Affichage :", JG.segment())),
        bandeau(),
        h("div", { class: "eff-table-boite" }, table.el),
        h("div", { class: "postit eff-postit", "aria-hidden": "true" }, "Maury : 70' max ?"));
      rapide = h("aside", { class: "feuille eff-rapide t-b", "aria-label": "Fiche rapide" });
      JG.u.vider(c); c.appendChild(h("div", { class: "eff-scene" }, feuille, rapide));
      function majTable() { var l = filtrer(); table.maj(l); cnt.textContent = l.length === 16 ? "16 joueurs" : l.length + " sur 16 joueurs"; if (!l.some(function (j) { return j.id === table.selection(); }) && l[0]) { table.selectionner(l[0].id, false); } }
      cnt.textContent = "16 joueurs";
      this._off = JG.bus.sur("niveau", function () { if (rapide && rapide.isConnected) rendreRapide(E().selEffectif); });
      rendreRapide(e.selEffectif);
      var self = this; this._niv = null;
    },
    extras: function () { return {}; },
    jourChange: function () { /* le décor se redessine seul */ }
  };
})();

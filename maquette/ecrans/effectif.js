/* Écran 2 : Effectif. Tableau dense (le sous-onglet change les colonnes, pas la page), joueur choisi à droite,
   terrain, prochains matchs et absences en bas. Aucune note, aucune jauge : des mots et des avis signés. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, E = function () { return JG.etat; };
  var racine, table = null, pan = {}, grille, onglet = "ensemble", filtres = { poste: "tous", etat: "tous" };
  var GROUPES_POSTE = { tous: null, gardiens: ["Gardien"], defenseurs: ["Défenseur central", "Latéral droit", "Latéral gauche"], milieux: ["Milieu défensif", "Milieu central", "Milieu offensif"], attaquants: ["Ailier droit", "Ailier gauche", "Avant-centre"] };
  var GRAVITE = { "Blessé": 5, "À surveiller": 4, "Fatigué": 3, "Récidive possible": 2, "Frais": 0 };
  var ROLE = { "Titulaire, capitaine": "Titulaire, capit.", "Titulaire, jeune à suivre": "Titulaire", "Remplaçant utile": "Remplaçant", "Blessé": "Absent" };
  var ONGLETS = [["ensemble", "Vue d'ensemble"], ["poste", "Poste et rôle"], ["condition", "Condition"], ["contrats", "Contrats"], ["stats", "Statistiques de saison"], ["avis", "Avis du staff"]];
  var CARTE = { "Gardien": [50, 90], "Défenseur central": [50, 72], "Latéral droit": [86, 66], "Latéral gauche": [14, 66], "Milieu défensif": [50, 56], "Milieu central": [50, 44], "Milieu offensif": [50, 32], "Ailier droit": [86, 24], "Ailier gauche": [14, 24], "Avant-centre": [50, 12] };

  /* Disponibilité en mots, déduite des étiquettes du staff (aucune règle ici : on reformule la donnée). */
  function dispo(j) {
    if (j.statut === "Prêté") return "Prêté, hors du club";
    if (j.etiquettes.indexOf("Blessé") >= 0) return "Indisponible (blessé)";
    if (j.etiquettes.length) return "Disponible, " + j.etiquettes[0].toLowerCase();
    return "Disponible";
  }
  function allege(id) { return !!E().repos[id] || E().groupes.some(function (g) { return g.id === "allege" && g.joueurs.indexOf(id) >= 0; }); }
  function filtrer() {
    return D.joueurs.filter(function (j) {
      var g = GROUPES_POSTE[filtres.poste]; if (g && g.indexOf(j.poste) < 0) return false;
      if (filtres.etat === "dispo") return j.etiquettes.length === 0 && j.statut !== "Prêté";
      if (filtres.etat === "surveiller") return j.etiquettes.indexOf("À surveiller") >= 0 || j.etiquettes.indexOf("Fatigué") >= 0;
      if (filtres.etat === "blesses") return j.etiquettes.indexOf("Blessé") >= 0;
      return true;
    });
  }
  function tous() {
    var C = {
      n: { cle: "n", titre: "N°", largeur: "44px", classe: "num" },
      nom: { cle: "nom", titre: "Nom", largeur: "170px", classe: "nom", rend: function (j) { return h("button", { type: "button", class: "lien-nom", tabindex: "-1", on: { click: function (ev) { ev.stopPropagation(); JG.fiche.ouvrir(j.id); } } }, j.nom); }, infobulle: function (j) { return j.nom; } },
      nat: { cle: "nat", titre: "Nat.", largeur: "124px", classe: "gris" },
      pied: { cle: "pied", titre: "Pied", largeur: "76px", classe: "gris" },
      min: { cle: "min", titre: "Minutes", largeur: "92px", classe: "num", tri: function (j) { return j.dernier.min; }, rend: function (j) { return j.dernier.min > 0 ? j.dernier.min + " min" : "0 min"; }, infobulle: function (j) { return "Minutes jouées à Brétigne (dernier match)"; } },
      dispo: { cle: "dispo", titre: "Disponibilité", largeur: "168px", tri: function (j) { return dispo(j); }, rend: function (j) { return dispo(j); } },
      poste: { cle: "poste", titre: "Poste", largeur: "170px", tri: function (j) { return D.ordrePostes.indexOf(j.poste); }, rend: function (j) { return j.poste; } },
      age: { cle: "age", titre: "Âge", largeur: "60px", classe: "num" },
      contrat: { cle: "contrat", titre: "Contrat", largeur: "196px", tri: function (j) { return j.contratTri; }, infobulle: function (j) { return j.contrat; } },
      forme: { cle: "forme", titre: "Forme", largeur: "130px", classe: "gris" },
      condition: { cle: "condition", titre: "Condition", largeur: "250px", tri: function (j) { return (GRAVITE[j.condition.mot] || 0) + (allege(j.id) ? .5 : 0); },
        rend: function (j) {
          if (j.statut === "Prêté") return h("span", { class: "gris" }, "hors du club");
          var parts = [], icone = j.etiquettes[0];
          parts.push(icone ? JG.etiquette(icone, j.condition.mot) : h("span", null, j.condition.mot));
          parts.push(" ", JG.signature(j.condition.signe));
          if (allege(j.id)) parts.push(" ", h("span", { class: "gris" }, "allégé"));
          return h("span", null, parts);
        }, infobulle: function (j) { return j.condition.mot + (j.condition.detail ? " : " + j.condition.detail : "") + " (" + j.condition.signe + ")" + (allege(j.id) ? ", séance allégée" : ""); } },
      avis: { cle: "avis", titre: "Avis du staff", libre: true, tri: function (j) { return j.avis.texte; }, rend: function (j) { return h("span", null, j.avis.texte + " ", JG.signature(j.avis.signe)); }, infobulle: function (j) { return j.avis.texte; } },
      dernier: { cle: "dernier", titre: "Dernier match", largeur: "150px", tri: function (j) { return j.dernier.min; }, rend: function (j) { return j.dernier.texte; }, classe: "gris" },
      role: { cle: "statut", titre: "Rôle", largeur: "160px", tri: function (j) { return ROLE[j.statut] || j.statut; }, rend: function (j) { return ROLE[j.statut] || j.statut; }, infobulle: function (j) { return j.statut; } }
    };
    var jeux = { ensemble: ["n", "nom", "poste", "age", "condition", "avis"], poste: ["n", "nom", "poste", "pied", "role", "dernier"], condition: ["n", "nom", "poste", "forme", "condition", "dispo"],
      contrats: ["n", "nom", "nat", "age", "pied", "contrat"], stats: ["n", "nom", "poste", "dernier", "min", "role"], avis: ["n", "nom", "poste", "avis"] };
    return jeux[onglet].map(function (k) { return C[k]; });
  }
  function enduranceTexte(f) {
    var a = f && f.attributs ? f.attributs.filter(function (x) { return x.lib === "Endurance"; })[0] : null;
    if (!a) return "pas encore rédigé";
    return (E().niveau === "fourchettes" && a.fourch ? JG.u.fourchMots(a.fourch) : a.mot) + (a.extra ? " (« " + a.extra + " »)" : "");
  }
  function repos(j) {
    var e = E(); if (allege(j.id)) { JG.toast(j.nom.split(" ")[1] + " est déjà allégé."); return; }
    e.repos[j.id] = true;
    e.groupes.forEach(function (g) { g.joueurs = g.joueurs.filter(function (x) { return x !== j.id; }); });
    e.groupes.filter(function (g) { return g.id === "allege"; })[0].joueurs.push(j.id);
    JG.toast(j.nom.split(" ")[1] + " sera allégé à la séance " + (e.moment === "matin" ? "de l'après-midi." : "de demain."));
    table.maj(filtrer()); rendreChoisi(j.id); table.selectionner(j.id, false);
  }
  function rendreChoisi(id) {
    var j = D.joueur(id || E().selEffectif), f = D.fiches[j.id], c = pan.choisi.corps;
    JG.u.vider(c); c.classList.add("eff-rapide");
    var aisance = f && f.aisance ? f.aisance[0].mot + " (" + f.aisance[0].poste.toLowerCase() + ")" : "non rédigée";
    var bloque = j.etiquettes.indexOf("Blessé") >= 0 || j.statut === "Prêté" || allege(j.id);
    var pour = [{ t: j.avis.texte, s: j.avis.signe }].concat(f && f.pour ? f.pour.filter(function (x) { return x.t !== j.avis.texte; }).slice(0, 2) : []);
    c.appendChild(h("div", { class: "rap-tete" }, JG.portrait(j.id, { taille: 56 }), h("div", null, h("h3", { class: "rap-nom" }, j.nom), h("p", { class: "petit" }, j.poste + " · " + j.age + " ans · contrat " + j.contrat))));
    c.appendChild(h("dl", { class: "rap-mots" },
      h("dt", null, "Forme"), h("dd", null, j.forme), h("dt", null, "Condition"), h("dd", null, j.condition.mot + (j.condition.detail ? ", " + j.condition.detail : "") + " ", JG.signature(j.condition.signe)),
      h("dt", null, "Pied"), h("dd", null, j.pied), h("dt", null, "Aisance au poste"), h("dd", null, aisance), h("dt", null, "Endurance"), h("dd", null, enduranceTexte(f)), h("dt", null, "Dernier match"), h("dd", null, j.dernier.texte)));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Ce que dit le staff"));
    c.appendChild(h("ul", { class: "rap-avis" }, pour.map(function (x) { return h("li", null, "« " + x.t + " » ", JG.signature(x.s)); })));
    c.appendChild(h("div", { class: "rap-actions" },
      h("button", { type: "button", class: "btn btn-p", "data-act": "fiche", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, "Ouvrir la fiche"),
      h("button", { type: "button", class: "btn", "data-act": "repos", disabled: bloque, on: { click: function () { repos(j); } } }, allege(j.id) ? "Déjà allégé" : "Repos à la prochaine séance"),
      bloque && !allege(j.id) ? h("p", { class: "petit" }, j.statut === "Prêté" ? "Prêté : pas d'entraînement ici." : "Déjà aux soins.") : null));
    rendreTerrain(j);
  }
  /* Tout le groupe sur un terrain horizontal (but à gauche) : poste habituel de chacun, joueur choisi en plein. Les carrés ne portent pas de texte (14 px minimum) : la légende à droite nomme chaque ligne. */
  function rendreTerrain(j) {
    var c = pan.terrain.corps, jeu = D.joueurs.filter(function (x) { return x.statut !== "Prêté"; }), par = {}, svg = "";
    JG.u.vider(c);
    jeu.forEach(function (x) { (par[x.poste] = par[x.poste] || []).push(x); });
    jeu.forEach(function (x) {
      var g = par[x.poste], i = g.indexOf(x), k = g.length, p = CARTE[x.poste] || [50, 50];
      var lat = Math.max(8, Math.min(92, p[0] + (i - (k - 1) / 2) * 18));
      var X = 4 + (100 - p[1]) * .9, Y = lat * .56 + 3, sel = x.id === j.id, t = sel ? 5.6 : 4;
      svg += '<rect x="' + (X - t / 2) + '" y="' + (Y - t / 2) + '" width="' + t + '" height="' + t + '" fill="' + (sel ? "#EEF1F5" : x.etiquettes.indexOf("Blessé") >= 0 ? "none" : "#8D97A6") + '" stroke="' + (sel ? "#E9D8A6" : "#B4BCC8") + '" stroke-width="' + (sel ? 1 : .6) + '"/>';
    });
    var cadre = '<rect x="1" y="1" width="98" height="60" fill="none" stroke="#B4BCC8" stroke-width=".7"/><path d="M50 1 V61" stroke="#B4BCC8" stroke-width=".5"/><circle cx="50" cy="31" r="8" fill="none" stroke="#B4BCC8" stroke-width=".5"/><rect x="1" y="18" width="14" height="26" fill="none" stroke="#B4BCC8" stroke-width=".5"/><rect x="85" y="18" width="14" height="26" fill="none" stroke="#B4BCC8" stroke-width=".5"/>';
    c.appendChild(JG.u.html('<svg class="demi" viewBox="0 0 100 62" role="img" aria-label="Terrain : poste habituel des ' + jeu.length + ' joueurs au club, ' + j.nom + ' en blanc plein">' + cadre + svg + '</svg>'));
    var lignes = [["Gardiens", "gardiens"], ["Défense", "defenseurs"], ["Milieu", "milieux"], ["Attaque", "attaquants"]];
    c.appendChild(h("ul", { class: "legende-terrain" }, lignes.map(function (l) {
      var noms = jeu.filter(function (x) { return GROUPES_POSTE[l[1]].indexOf(x.poste) >= 0; }).map(function (x) { return x.n + " " + x.nom.split(" ").slice(1).join(" "); });
      return h("li", null, h("strong", null, l[0] + " "), noms.join(", "));
    })));
  }
  function rendreMatchs() {
    var c = pan.matchs.corps, r = D.calendrier.rencontres, i = r.map(function (x) { return !!x.prochain; }).indexOf(true);
    JG.u.vider(c);
    c.appendChild(h("ul", { class: "liste-lignes" }, r.slice(i, i + 2).map(function (x, k) { return h("li", null, h("strong", null, x.date), " : " + x.adv + ", " + (x.lieu === "dom." ? "à domicile" : "à l'extérieur") + (k === 0 ? " (prochain)" : "")); })));
    var bl = D.joueurs.filter(function (j) { return j.etiquettes.indexOf("Blessé") >= 0; }), pre = D.joueurs.filter(function (j) { return j.statut === "Prêté"; });
    c.appendChild(h("h3", { class: "maj rap-h" }, "Absences"));
    c.appendChild(h("ul", { class: "liste-lignes" },
      bl.map(function (j) { return h("li", null, JG.etiquette("Blessé"), " ", h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom), " : " + j.condition.detail + " ", JG.signature(j.condition.signe)); }),
      pre.map(function (j) { return h("li", null, h("span", { class: "etiq etiq-info" }, JG.u.html('<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.4 L12.6 7 L7 12.6 L1.4 7 Z" fill="currentColor"/></svg>'), "Prêté"), " ", h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom), " : " + j.contrat + "."); })));
  }
  function filtresEl() {
    var selP = h("select", { "aria-label": "Filtrer par poste", on: { change: function (ev) { filtres.poste = ev.target.value; majTable(); } } },
      [["tous", "Poste : tous"], ["gardiens", "Gardiens"], ["defenseurs", "Défenseurs"], ["milieux", "Milieux"], ["attaquants", "Attaquants"]].map(function (o) { return h("option", { value: o[0], selected: filtres.poste === o[0] }, o[1]); }));
    var selE = h("select", { "aria-label": "Filtrer par état", on: { change: function (ev) { filtres.etat = ev.target.value; majTable(); } } },
      [["tous", "État : tous"], ["dispo", "Disponibles"], ["surveiller", "À surveiller"], ["blesses", "Blessés"]].map(function (o) { return h("option", { value: o[0], selected: filtres.etat === o[0] }, o[1]); }));
    return [selP, selE];
  }
  function majTable() {
    var l = filtrer(); table.maj(l);
    if (!l.length) { /* le tableau garde ses en-têtes ; la ligne vide dit pourquoi et propose d'effacer le filtre */
      var tb = table.el.querySelector("tbody"), tr = h("tr", null, h("td", { colspan: String(tous().length), class: "libre" }, "Aucun joueur ne correspond. ", h("button", { type: "button", class: "btn-texte", on: { click: function () { filtres = { poste: "tous", etat: "tous" }; montrerTable(); } } }, "Effacer le filtre")));
      tb.appendChild(tr);
    } else if (!l.some(function (j) { return j.id === table.selection(); })) { table.selectionner(l[0].id, false); }
    cnt.textContent = l.length === 16 ? "16 joueurs" : l.length + " sur 16 joueurs";
  }
  var cnt;
  function montrerTable() {
    var e = E(); cnt = h("span", { class: "petit" });
    table = JG.tableau({ colonnes: tous(), lignes: filtrer(), id: function (j) { return j.id; }, selection: e.selEffectif, triDefaut: [{ cle: onglet === "avis" ? "avis" : (onglet === "contrats" ? "nom" : "poste"), sens: "asc" }], label: "Effectif de l'US Valbrune, 16 joueurs", classe: "eff-table",
      onSelect: function (id) { E().selEffectif = id; rendreChoisi(id); }, onOuvrir: function (id) { JG.fiche.ouvrir(id); } });
    var c = pan.eff.corps; JG.u.vider(c); c.appendChild(table.el);
    JG.u.vider(pan.eff.querySelector(".pan-actions")); var a = pan.eff.querySelector(".pan-actions"); a.appendChild(cnt); filtresEl().forEach(function (x) { a.appendChild(x); });
    if (onglet === "stats") c.appendChild(h("p", { class: "note-bas" }, "Les statistiques de saison ne sont pas encore rédigées dans cette maquette : seul le dernier match est connu."));
    cnt.textContent = "16 joueurs"; rendreChoisi(e.selEffectif);
  }
  JG.ecrans.effectif = {
    titre: "Effectif",
    sousTitre: function () { return D.club.nom + ", 16 joueurs"; },
    monter: function (c) {
      racine = c; onglet = "ensemble";
      pan.eff = JG.panneau({ id: "eff", titre: "Effectif", classeCorps: "sans-marge", classe: "plein", actions: h("span") });
      pan.choisi = JG.panneau({ id: "choisi", titre: "Joueur choisi", label: "Fiche rapide" });
      pan.terrain = JG.panneau({ id: "terrain", titre: "Le groupe sur le terrain" });
      pan.matchs = JG.panneau({ id: "matchs", titre: "Prochains matchs et absences" });
      grille = JG.grille(c, pan, { "u": { rangs: ["minmax(0, 1fr)", "minmax(190px, 27%)"], p: [["eff", 9, 0], ["choisi", 3, 0], ["terrain", 5, 1], ["matchs", 4, 1]] } }, "u");
      montrerTable(); rendreMatchs();
      JG.systeme.sousOnglets(ONGLETS.map(function (o) { return { id: o[0], mot: o[1] }; }), onglet, function (id) { onglet = id; montrerTable(); });
      this._off = JG.bus.sur("niveau", function () { if (pan.choisi && pan.choisi.isConnected) rendreChoisi(E().selEffectif); });
    },
    jourChange: function () { }
  };
})();

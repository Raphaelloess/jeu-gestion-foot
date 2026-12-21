/* Écran 03 : Effectif. Tableau trié par poste, fiche rapide du joueur sélectionné (Noé Valcourt au départ). */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var ONGLETS = ["Vue d'ensemble", "Équipe première", "Équipe réserve", "U19", "Prêts", "Rapports d'effectif"];
  var SOUS = ["Résumé", "Rapports", "Parcours", "Contrat", "Historique"];
  var etat = { onglet: "Vue d'ensemble", sel: "valcourt", tri: { col: "poste", sens: 1 }, f: { groupe: "", poste: "", statut: "", nat: "", contrat: "" }, sous: "Résumé" };
  JG.effectifSelection = function () { return etat.sel; };
  JG.postesTries = function () { return trier(D.joueurs.slice(), { col: "poste", sens: 1 }).map(function (j) { return j.id; }); };

  var COLS = [
    { id: "n", lib: "N°", tri: function (j) { return j.n; } }, { id: "nom", lib: "Joueur", tri: function (j) { return j.nom.split(" ").slice(1).join(" "); } },
    { id: "poste", lib: "Poste", tri: function (j) { return D.ordrePostes.indexOf(j.poste); } }, { id: "age", lib: "Âge", num: true, tri: function (j) { return j.age; } },
    { id: "nat", lib: "Nat." }, { id: "statut", lib: "Statut" }, { id: "cond", lib: "Condition (I.F.)" },
    { id: "contrat", lib: "Fin de contrat", tri: function (j) { return j.contratTri; } }, { id: "rem", lib: "Remarques (staff)" }
  ];
  function trier(l, t) {
    var c = COLS.filter(function (x) { return x.id === t.col; })[0], f = c.tri || function (j) { return j[t.col]; };
    return l.map(function (j, i) { return [j, i]; }).sort(function (a, b) { var x = f(a[0]), y = f(b[0]); return (x < y ? -1 : x > y ? 1 : a[1] - b[1]) * (x === y ? 1 : t.sens); }).map(function (p) { return p[0]; });
  }
  function an(j) { return (j.contrat.match(/20\d\d/) || [""])[0]; }
  function visibles() {
    var f = etat.f;
    return trier(D.joueurs.slice(), etat.tri).filter(function (j) {
      if (f.groupe === "alertes" && !j.etiquettes.length) return false;
      if (f.groupe === "fin" && !(j.contratTri === 202706 && j.statut !== "Prêté")) return false;
      return (!f.poste || j.poste === f.poste) && (!f.statut || j.statut.indexOf(f.statut) === 0) && (!f.nat || j.nat === f.nat) && (!f.contrat || an(j) === f.contrat);
    });
  }
  function posteCourt(p) { return JG.POSTE_COURT[p] || p; }
  function unique(l) { return l.filter(function (x, i) { return l.indexOf(x) === i; }); }

  function bandeau() {
    var J = D.joueurs, age = (J.reduce(function (s, j) { return s + j.age; }, 0) / J.length).toFixed(1).replace(".", ",");
    var fin = J.filter(function (j) { return j.contratTri === 202706 && j.statut !== "Prêté"; }), ind = J.filter(function (j) { return j.statut === "Blessé"; });
    var nom = function (j) { return j.nom.split(" ").slice(1).join(" "); };
    var b = function (l, v, classe) { return h("div", null, h("div", { class: "petit-l" }, l), h("div", { class: "val " + (classe || "") }, v)); };
    return h("section", { class: "pan bandeau", "aria-label": "Synthèse de l'effectif" },
      h("div", null, JG.ic("effectif", 44), h("div", null, h("div", { class: "grand" }, "Équipe première"), h("div", { class: "petit-l" }, J.length + " joueurs"))),
      b("Âge moyen", age + " ans"), b("Fin de contrat (≤ 1 an)", fin.length + " joueurs"), b("Indisponibles", ind.length + " joueur (" + ind.map(nom).join(", ") + ", blessé)", "alerte"));
  }
  function liste(nom, opts, cle, aff) {
    var s = h("select", { "aria-label": nom, on: { change: function (e) { etat.f[cle] = e.target.value; majTableau(); } } });
    s.appendChild(h("option", { value: "" }, nom));
    opts.forEach(function (o) { s.appendChild(h("option", { value: o[0] }, o[1])); });
    s.value = etat.f[cle];
    return h("div", { class: "sel-wrap" }, s, JG.ic("bas", 16));
  }
  function filtres() {
    var J = D.joueurs;
    return h("div", { class: "filtres" },
      liste("Tous les joueurs", [["alertes", "À surveiller, fatigués, blessés"], ["fin", "Fin de contrat dans l'année"]], "groupe"),
      liste("Poste", D.ordrePostes.map(function (p) { return [p, p]; }), "poste"),
      liste("Statut", ["Titulaire", "Remplaçant", "Blessé", "Prêté", "Jeune à suivre"].map(function (p) { return [p, p]; }), "statut"),
      liste("Nationalité", unique(J.map(function (j) { return j.nat; })).map(function (p) { return [p, p]; }), "nat"),
      liste("Contrat", unique(J.map(an)).sort().map(function (p) { return [p, "Jusqu'en " + p]; }), "contrat"),
      h("div", { class: "fin" }, h("button", { class: "btn carre", "aria-label": "Vue en liste (active)", "aria-pressed": "true", title: "Vue en liste" }, JG.ic("liste", 20)),
        h("button", { class: "btn carre", "aria-label": "Rechercher dans le tableau", title: "Rechercher", on: { click: function () { document.querySelector(".recherche input").focus(); } } }, JG.ic("chercher", 20))));
  }
  var corps, tableEl;
  function ligne(j) {
    var al = j.etiquettes[0], cl = al === "Blessé" ? "etat-blesse" : al === "Fatigué" ? "etat-fatigue" : "etat-surveiller";
    var cond = j.condition.court || j.condition.mot;
    var tr = h("tr", { "data-id": j.id, class: j.id === etat.sel ? "sel" : "", tabindex: j.id === etat.sel ? "0" : "-1", "aria-selected": j.id === etat.sel ? "true" : "false",
      on: { click: function () { choisir(j.id, true); }, dblclick: function () { location.hash = "#/joueur/" + j.id; } } },
      h("td", null, h("input", { type: "checkbox", class: "coche-ligne", "aria-label": "Cocher " + j.nom, on: { click: function (e) { e.stopPropagation(); } } })),
      h("td", { class: "nw num" }, String(j.n)), h("td", { class: "nom" }, j.nom), h("td", { class: "nw" }, posteCourt(j.poste)), h("td", { class: "num" }, String(j.age)),
      h("td", { class: "nw" }, j.nat), h("td", null, j.statut),
      h("td", null, h("span", { class: "cond" }, al ? h("span", { class: "pastille-etat " + cl, title: al }) : null, h("span", null, cond))),
      h("td", { class: "nw" }, j.contrat.replace("prêté jusqu'en", "prêté jusqu'en")), h("td", null, j.avis.texte + " ", h("span", { class: "signe" }, "(" + j.avis.signe + ")")));
    return tr;
  }
  function majTableau() {
    JG.u.vider(corps); var v = visibles();
    v.forEach(function (j) { corps.appendChild(ligne(j)); });
    if (!v.length) corps.appendChild(h("tr", null, h("td", { colspan: 10, class: "vide" }, "Aucun joueur ne correspond à ces filtres.")));
    if (v.length && !v.some(function (j) { return j.id === etat.sel; })) etat.sel = v[0].id, majDroite(), majTableau();
    document.querySelectorAll(".tab-joueurs th").forEach(function (t) { if (t.dataset.col) t.setAttribute("aria-sort", t.dataset.col === etat.tri.col ? (etat.tri.sens > 0 ? "ascending" : "descending") : "none"); });
  }
  function choisir(id, focus) {
    etat.sel = id; majTableau(); majDroite();
    if (focus) { var tr = corps.querySelector('[data-id="' + id + '"]'); if (tr) { tr.focus(); tr.scrollIntoView({ block: "nearest" }); } }
  }
  function tableau() {
    corps = h("tbody", { on: { keydown: function (e) {
      var v = visibles().map(function (j) { return j.id; }), i = v.indexOf(etat.sel);
      if (e.key === "ArrowDown" && i < v.length - 1) { e.preventDefault(); choisir(v[i + 1], true); }
      else if (e.key === "ArrowUp" && i > 0) { e.preventDefault(); choisir(v[i - 1], true); }
      else if (e.key === "Enter") { e.preventDefault(); location.hash = "#/joueur/" + etat.sel; }
    } } });
    var tr = h("tr", null, h("th", { scope: "col" }, h("span", { class: "sr" }, "Cocher")));
    COLS.forEach(function (c) {
      var th = h("th", { scope: "col", class: c.num ? "num" : "", "data-col": c.id });
      if (c.tri) th.appendChild(h("button", { class: "th-tri", on: { click: function () { etat.tri = { col: c.id, sens: etat.tri.col === c.id ? -etat.tri.sens : 1 }; majTableau(); } }, title: "Trier par " + c.lib }, c.lib, JG.ic("tri", 14)));
      else th.appendChild(document.createTextNode(c.lib));
      tr.appendChild(th);
    });
    tableEl = h("table", { class: "tab-joueurs", "aria-label": "Joueurs de l'équipe première" }, h("thead", null, tr), corps);
    return h("div", { class: "tab-defile" }, tableEl);
  }

  /* Colonne de droite : fiche rapide */
  var droite;
  function citation(r) {
    var s = D.staff[r.de];
    return h("div", { class: "citation" }, JG.portrait(s.nom, "portrait portrait-rond"), h("div", null,
      h("div", { class: "qui" }, h("b", null, s.court), h("span", { class: "fn" }, "\u2013 " + s.role)), h("p", null, "\u00ab " + r.texte + " \u00bb")), h("span", { class: "date" }, r.date));
  }
  JG.citation = citation;
  function majDroite() {
    var j = D.joueur(etat.sel), F = D.fiches[j.id], V = F && F.v7;
    JG.u.vider(droite);
    var autres = F && F.aisance ? F.aisance.map(function (a) { return a.poste; }).filter(function (p) { return p !== j.poste; }) : [];
    droite.appendChild(h("section", { class: "rap-bloc" },
      h("div", { class: "rap-tete" }, JG.portrait(j.nom, "portrait portrait-g"), h("div", { class: "ident" },
        h("h2", { class: "nom-j" }, j.n + ". " + j.nom), h("div", { class: "poste" }, j.poste), h("div", { class: "nat" }, j.nat + " \u00b7 " + j.age + " ans")), h("div", { class: "ecusson-d" }, JG.ecusson("US Valbrune", 42))),
      h("div", { class: "sous-onglets", role: "tablist", "aria-label": "Sections de la fiche rapide" }, SOUS.map(function (s) {
        return h("button", { role: "tab", "aria-selected": s === etat.sous ? "true" : "false", on: { click: function () { etat.sous = s; majDroite(); droite.querySelector('[aria-selected="true"]').focus(); } } }, s); })),
      etat.sous !== "Résumé" ? h("div", { class: "synthese vide" }, "Cet onglet n'est pas encore maquetté.") : [
        h("div", { class: "rap-corps" },
          h("div", { class: "mini" }, h("h3", null, "Postes"), JG.terrain(j.poste, autres, "h")),
          h("div", { class: "mini" }, h("h3", null, "Aisance aux postes"), F && F.aisance ? h("ul", { class: "aisance" }, F.aisance.map(function (a) { return h("li", null, h("span", null, a.poste), h("span", { class: "mot" }, a.mot)); }).concat([h("li", null, h("span", { class: "signe" }, "(M.V.)"))])) : h("p", { class: "vide" }, "Détail non rédigé dans cette maquette."))),
        h("div", { class: "synthese" }, h("h3", { class: "sec-t" }, "Synthèse des rapports"), V ? V.rapports.map(citation) : h("p", { class: "vide" }, "Aucun rapport rédigé dans cette maquette pour ce joueur.")),
      ],
      h("div", { class: "triple", style: { "border-top": "1px solid var(--sep)" } },
        h("div", null, h("h3", null, "Contrat"), h("div", null, j.contrat.indexOf("prêté") === 0 ? j.contrat : "Jusqu'en " + j.contrat)),
        h("div", null, h("h3", null, "Statut"), h("div", null, j.statut + " ", h("span", { class: "signe" }, "(M.V.)")), h("div", null, "Équipe première")),
        h("div", null, h("h3", null, "Disponibilité"), dispo(j)))));
  }
  function dispo(j) {
    var al = j.etiquettes[0], c = !al ? "" : al === "Blessé" ? "rouge" : "orange", txt = !al ? "Apte" : al === "Blessé" ? "Blessé" : "Apte, " + al.toLowerCase();
    return h("div", { class: "dispo" }, h("span", { class: "coche-v " + c }, JG.ic(al === "Blessé" ? "moins" : "coche", 14)), h("span", null, txt + " ", h("span", { class: "signe" }, "(" + j.condition.signe + ")")));
  }
  JG.dispo = dispo;

  JG.pages.effectif = function () {
    var racine = h("div", { style: { display: "contents" } });
    function dessiner() {
      JG.u.vider(racine);
      racine.appendChild(h("div", { class: "entete" }, h("h1", { class: "titre" }, "Effectif")));
      racine.appendChild(JG.onglets(ONGLETS, etat.onglet, function (n) { etat.onglet = n; dessiner(); racine.querySelector('[aria-selected="true"]').focus(); }, "Sections de l'effectif"));
      if (etat.onglet !== "Vue d'ensemble") {
        racine.appendChild(h("div", { class: "bientot" }, h("section", { class: "pan" }, h("h2", { class: "pan-titre sans-filet" }, etat.onglet),
          h("p", null, /réserve|U19/.test(etat.onglet) ? "Cet effectif n'est pas rédigé dans la maquette : l'écran reste vide." : "Cet onglet n'est pas encore maquetté."))));
        return;
      }
      droite = h("div", { class: "eff-d" });
      var tab = h("section", { class: "pan eff-tab" }, filtres(), tableau());
      racine.appendChild(h("div", { class: "eff" }, h("div", { class: "eff-g" }, bandeau(), tab), droite));
      majTableau(); majDroite();
    }
    dessiner();
    return racine;
  };
})();

/* Tactique : style à gauche, terrain avec le onze au centre, liste des joueurs à droite.
   Le onze vient de donnees/causerie-match.js, les mots de donnees/tactique.js. L'écran ne règle rien : il montre. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, T = D.tactique;
  var TERRAIN = '<svg viewBox="0 0 68 100" preserveAspectRatio="none" aria-hidden="true"><g fill="none" stroke="#5E8A72" stroke-width=".5"><rect x="1.5" y="1.5" width="65" height="97"/><path d="M1.5 50 H66.5"/><circle cx="34" cy="50" r="8"/><rect x="14" y="1.5" width="40" height="16"/><rect x="24" y="1.5" width="20" height="6"/><rect x="14" y="82.5" width="40" height="16"/><rect x="24" y="92.5" width="20" height="6"/></g></svg>';
  function etat(j) { return j.etiquettes.indexOf("Blessé") >= 0 ? "danger" : j.etiquettes.length ? "alerte" : ""; }
  function bloc(titre, mots) { var p = JG.panneau({ id: "b" + titre, titre: titre }); p.corps.appendChild(h("ul", { class: "consignes" }, mots.map(function (m) { return h("li", null, m); }))); return p; }

  function gauche() {
    var s = JG.panneau({ id: "style", titre: "Style" });
    s.corps.appendChild(h("p", { class: "mot-cle" }, T.style)); s.corps.appendChild(h("p", { class: "maj", style: { textAlign: "center" } }, "Mentalité")); s.corps.appendChild(h("p", { class: "mot-cle" }, T.mentalite));
    return h("div", { class: "tac-gauche" }, s, bloc("En possession", T.enPossession), bloc("En transition", T.enTransition), bloc("Sans le ballon", T.sansBallon));
  }
  function centre() {
    var p = JG.panneau({ id: "terrain", titre: "Formation", classe: "plein" }), pel = h("div", { class: "pelouse", role: "group", "aria-label": "Terrain : le onze de départ" });
    pel.appendChild(JG.u.html(TERRAIN));
    D.causerie.onze.forEach(function (o) {
      var j = D.joueur(o.id), top = 94 - o.x * 1.05, left = o.y, e = etat(j);
      pel.appendChild(h("button", { type: "button", class: "jet " + e, style: { top: top + "%", left: left + "%" }, "aria-label": j.nom + ", numéro " + j.n + ", " + T.roles[j.id] + ", " + j.condition.mot, on: { click: function () { JG.fiche.ouvrir(j.id); } } },
        h("span", { class: "jet-num" }, String(j.n)), h("span", { class: "jet-nom" }, j.nom.split(" ").slice(1).join(" ")), h("span", { class: "jet-etat" }, T.roles[j.id])));
    });
    p.corps.appendChild(h("p", { class: "formation-nom" }, T.formation)); p.corps.appendChild(pel);
    p.corps.style.display = "flex"; p.corps.style.flexDirection = "column"; pel.style.flex = "1"; pel.style.minHeight = "0";
    return p;
  }
  function droite() {
    var p = JG.panneau({ id: "liste", titre: "Sélection de l'équipe", classe: "plein", classeCorps: "sans-marge liste-tac" }), ids = T.ordreListe, banc = D.causerie.banc, absents = D.causerie.absents.map(function (a) { return a.id; });
    var lignes = [];
    ids.forEach(function (id, i) { lignes.push({ slot: String(i + 1), id: id }); });
    banc.forEach(function (id, i) { lignes.push({ slot: "R" + (i + 1), id: id }); });
    D.joueurs.forEach(function (j) { if (ids.indexOf(j.id) < 0 && banc.indexOf(j.id) < 0) lignes.push({ slot: "—", id: j.id }); });
    var tb = JG.tableau({ colonnes: [
      { cle: "slot", titre: "Place", largeur: "56px", tri: function () { return 0; }, rend: function (r) { return h("span", { class: "slot" }, r.slot); } },
      { cle: "role", titre: "Rôle", largeur: "168px", tri: function () { return 0; }, rend: function (r) { return T.roles[r.id] || D.joueur(r.id).poste; } },
      { cle: "nom", titre: "Joueur", largeur: "170px", tri: function () { return 0; }, rend: function (r) { var j = D.joueur(r.id); return h("button", { type: "button", class: "lien-nom", tabindex: "-1", on: { click: function (ev) { ev.stopPropagation(); JG.fiche.ouvrir(j.id); } } }, j.nom); } },
      { cle: "cond", titre: "Condition", largeur: "190px", tri: function () { return 0; }, rend: function (r) { var j = D.joueur(r.id); return j.etiquettes[0] ? JG.etiquette(j.etiquettes[0], j.condition.mot) : JG.u.cellule("bon", null) && h("span", { class: "etiq etiq-ok" }, JG.u.html('<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><rect x="2.5" y="2.5" width="9" height="9" fill="currentColor"/></svg>'), h("span", null, j.condition.mot)); } },
      { cle: "forme", titre: "Forme", classe: "gris etroit", masque: "etroit", tri: function () { return 0; }, rend: function (r) { return D.joueur(r.id).forme; } }
    ], lignes: lignes, id: function (r) { return r.id; }, label: "Joueurs de l'équipe : titulaires, remplaçants, autres", triDefaut: [], onOuvrir: function (id) { JG.fiche.ouvrir(id); }, selection: ids[0] });
    p.corps.appendChild(tb.el);
    p.corps.appendChild(h("p", { class: "note-bas" }, "Absents : " + absents.map(function (a) { return D.joueur(a).nom; }).join(", ") + ". " + T.surveille));
    return p;
  }
  JG.ecrans.tactique = {
    titre: "Tactique",
    sousTitre: function () { return T.formation + " · " + T.mentalite; },
    monter: function (c) {
      var g = h("div", { class: "tac" }, gauche(), centre(), droite()); c.appendChild(g);
      var o = ["Vue d'ensemble", "Joueurs", "Coups de pied arrêtés", "Capitaines", "Plans de match", "Instructions adverses"];
      JG.systeme.sousOnglets(o.map(function (x, i) { return { id: x, mot: x, off: i > 0 }; }), o[0], function () {});
    }
  };
})();

/* Écran 6 : Causerie d'avant-match (le vestiaire, jour de match).
   Tableau blanc magnétique (composition, lecture seule) + feuille de causerie sur chevalet.
   Les réactions sont des phrases signées : jamais de jauge de moral. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, CD = D.causerie, E = function () { return JG.etat; };
  var racine;

  function nomCourt(id) { return D.joueur(id).nom.split(" ").slice(1).join(" "); }
  function aimant(p) {
    var j = D.joueur(p.id);
    return h("button", { type: "button", class: "aimant", style: { left: p.x + "%", top: p.y + "%" }, title: j.nom + ", " + j.poste, "aria-label": j.nom + ", " + j.poste + ", numéro " + j.n + ". Ouvrir la fiche",
      on: { click: function () { JG.fiche.ouvrir(p.id); } } }, h("span", { class: "ai-rond" }, String(j.n)), h("span", { class: "ai-nom" }, nomCourt(p.id)));
  }
  function terrain() {
    var svg = JG.u.html('<svg class="tb-terrain" viewBox="0 0 100 64" preserveAspectRatio="none" aria-hidden="true"><rect x=".5" y=".5" width="99" height="63" fill="none" stroke="#1F2A33" stroke-width=".5"/><path d="M50 .5 V63.5" stroke="#1F2A33" stroke-width=".4" fill="none"/><circle cx="50" cy="32" r="7" fill="none" stroke="#1F2A33" stroke-width=".4"/><rect x=".5" y="18" width="14" height="28" fill="none" stroke="#1F2A33" stroke-width=".4"/><rect x="85.5" y="18" width="14" height="28" fill="none" stroke="#1F2A33" stroke-width=".4"/></svg>');
    return h("div", { class: "tb-pelouse" }, svg, CD.onze.map(aimant));
  }
  function reaction() {
    var c = E().causerie, r = null;
    if (!c.ton) return null;
    var cle = c.cible === "equipe" ? "equipe>" + c.ton : c.cible === "ligne" ? "ligne:" + c.ligne + ">" + c.ton : "joueur>" + c.ton;
    r = CD.reactions[cle] || CD.reactions["ton:" + c.ton];
    if (c.cible === "joueur") { var j = D.joueur(c.joueur); r = { t: j.nom.split(" ").slice(1).join(" ") + " écoute, sans rien dire. " + CD.reactions["ton:" + c.ton].t, s: "M.V." }; }
    return r;
  }
  function chevalet() {
    var c = E().causerie;
    var ton = CD.tons.filter(function (t) { return t.id === c.ton; })[0];
    var r = reaction();
    var cibleBloc = h("div", { class: "cs-cible" },
      ["equipe:Équipe", "ligne:Ligne", "joueur:Joueur"].map(function (o) { var k = o.split(":"); return h("label", { class: "cs-choix" }, h("input", { type: "radio", name: "cible", value: k[0], checked: c.cible === k[0], on: { change: function () { c.cible = k[0]; rendreChevalet(); } } }), k[1]); }));
    var sous = null;
    if (c.cible === "ligne") sous = h("div", { class: "cs-sous", role: "group", "aria-label": "Ligne" }, CD.lignes.map(function (l) { return h("label", { class: "cs-choix" }, h("input", { type: "radio", name: "ligne", value: l.id, checked: c.ligne === l.id, on: { change: function () { c.ligne = l.id; majReaction(); } } }), l.nom); }));
    if (c.cible === "joueur") sous = h("div", { class: "cs-sous" }, h("label", { for: "cs-joueur", class: "petit" }, "Joueur "), h("select", { id: "cs-joueur", on: { change: function (ev) { c.joueur = ev.target.value; majReaction(); } } }, D.joueurs.map(function (j) { return h("option", { value: j.id, selected: c.joueur === j.id }, j.nom); })));
    return [
      h("h2", { class: "titre-panneau" }, "Feuille de causerie"),
      h("div", { class: "cs-etape" }, h("span", { class: "cs-num" }, "1"), h("div", null, h("h3", { class: "cs-t" }, "Annonce au groupe"), h("label", { class: "cs-choix" }, h("input", { type: "checkbox", checked: c.annonce, on: { change: function (ev) { c.annonce = ev.target.checked; if (c.annonce) JG.toast("Composition annoncée au groupe."); } } }), "Annoncer la composition maintenant"))),
      h("div", { class: "cs-etape" }, h("span", { class: "cs-num" }, "2"), h("div", null, h("h3", { class: "cs-t" }, "Cible"), cibleBloc, sous)),
      h("div", { class: "cs-etape" }, h("span", { class: "cs-num" }, "3"), h("div", { class: "cs-tons" }, h("h3", { class: "cs-t" }, "Ton"),
        h("div", { role: "radiogroup", "aria-label": "Ton de la causerie" }, CD.tons.map(function (t) {
          return h("label", { class: "cs-ton" + (c.ton === t.id ? " sel" : "") }, h("input", { type: "radio", name: "ton", value: t.id, checked: c.ton === t.id, on: { change: function () { c.ton = t.id; rendreChevalet(); var b = racine.querySelector('input[name="ton"]:checked'); if (b) b.focus(); } } }), h("span", null, h("strong", null, t.nom), h("em", null, " : « " + t.exemple + " »")));
        })))),
      h("div", { class: "cs-reaction", "aria-live": "polite" },
        ton ? h("p", { class: "main cs-phrase" }, "« " + ton.exemple + " »") : h("p", { class: "petit" }, "Choisissez un ton : la réaction du vestiaire s'écrit ici, en mots, signée."),
        r ? h("p", { class: "cs-react" }, h("span", { class: "main" }, r.t + " "), JG.signature(r.s, { complet: true })) : null),
      h("div", { class: "cs-capitaine" }, h("label", { class: "cs-choix" }, h("input", { type: "checkbox", checked: c.capitaine, on: { change: function (ev) { c.capitaine = ev.target.checked; if (c.capitaine) JG.toast("Colombet dira un mot après vous."); } } }), CD.capitaine),
        h("p", { class: "petit" }, "Colombet l'a proposé dans son message de lundi.")),
      h("div", { class: "cs-pied" }, h("button", { type: "button", class: "btn btn-action", "data-act": "pelouse", on: { click: function () { E().phase = "banc"; JG.aller("banc"); } } }, "Aller sur la pelouse ", h("kbd", null, "Espace")))
    ];
  }
  function rendreChevalet() { var c = racine.querySelector(".chevalet"), foc = document.activeElement && document.activeElement.name; JG.u.vider(c); JG.u.ajouter(c, [JG.ruban("cs-ruban")]); JG.u.ajouter(c, chevalet()); if (foc) { var f = c.querySelector('input[name="' + foc + '"]:checked') || c.querySelector('input[name="' + foc + '"]'); if (f) f.focus(); } }
  function majReaction() { rendreChevalet(); }

  JG.ecrans.causerie = {
    titre: "Causerie",
    monter: function (cont) {
      racine = cont;
      var rap = h("section", { class: "tb-rapport" }, h("h3", { class: "maj" }, "Rapport d'avant-match"), h("p", { class: "tb-sign" }, JG.signature(CD.rapportAdversaire.signe, { complet: true })), h("ul", null, CD.rapportAdversaire.lignes.map(function (l) { return h("li", null, l); })));
      var banc = h("div", { class: "tb-banc" }, h("h3", { class: "maj" }, "Banc"), CD.banc.map(function (id, i) { var p = { id: id, x: 0, y: 0 }; var j = D.joueur(id);
          return h("button", { type: "button", class: "aimant fixe", "aria-label": j.nom + ", remplaçant. Ouvrir la fiche", on: { click: function () { JG.fiche.ouvrir(id); } } }, h("span", { class: "ai-rond" }, String(j.n)), h("span", { class: "ai-nom" }, nomCourt(id))); }),
        h("h3", { class: "maj" }, "Absents"), h("ul", { class: "tb-abs" }, CD.absents.map(function (a) { return h("li", null, nomCourt(a.id) + " (" + a.raison + ")"); })));
      var tableau = h("section", { class: "tableau-blanc t-a", "aria-label": "Tableau blanc : composition" },
        h("p", { class: "tb-barre-etat" }, CD.barre), h("div", { class: "tb-zone" }, terrain(), banc),
        h("span", { class: "tb-fantome", "aria-hidden": "true" }, "1–2"), rap,
        h("div", { class: "tb-actions" }, h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller("tactique"); } } }, "Modifier la composition"), h("span", { class: "petit" }, "Lecture seule : la composition se règle dans Tactique (salle vidéo).")));
      var chev = h("section", { class: "feuille chevalet t-b", "aria-label": "Feuille de causerie" }, JG.ruban("cs-ruban"));
      JG.u.vider(cont); cont.appendChild(h("div", { class: "cs-scene" }, tableau, chev));
      JG.u.ajouter(chev, chevalet());
    },
    extras: function () { return {}; },
    touche: function () { return false; }
  };
})();

/* Écran 6 : Avant-match (veille et jour J). Onze, rapport sur l'adversaire, causerie, banc, capitaine, réactions du staff.
   Les réactions sont des phrases signées : jamais de jauge de moral. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, CD = D.causerie, E = function () { return JG.etat; };
  var racine, pan = {}, grille;
  var ONGLETS = ["Composition", "Causerie", "Adversaire", "Consignes"];
  var VUES = {
    "Composition": { rangs: ["minmax(0, 1.3fr)", "minmax(0, 1fr)"], p: [["onze", 4, 0], ["adversaire", 4, 0], ["causerie", 4, 0], ["banc", 4, 1], ["capitaine", 4, 1], ["reactions", 4, 1]] },
    "Causerie": { rangs: ["minmax(0, 1fr)", "auto"], p: [["causerie", 7, 0], ["reactions", 5, 0], ["capitaine", 12, 1]] },
    "Adversaire": { rangs: ["minmax(0, 1fr)"], p: [["adversaire", 6, 0], ["onze", 6, 0]] },
    "Consignes": { rangs: ["minmax(0, 1fr)"], p: [["capitaine", 4, 0], ["reactions", 4, 0], ["causerie", 4, 0]] }
  };

  function nomCourt(id) { return D.joueur(id).nom.split(" ").slice(1).join(" "); }
  function aimant(p) {
    var j = D.joueur(p.id);
    return h("button", { type: "button", class: "aimant", style: { left: p.x + "%", top: p.y + "%" }, title: j.nom + ", " + j.poste, "aria-label": j.nom + ", " + j.poste + ", numéro " + j.n + ". Ouvrir la fiche",
      on: { click: function () { JG.fiche.ouvrir(p.id); } } }, h("span", { class: "ai-rond" }, String(j.n)), h("span", { class: "ai-nom" }, nomCourt(p.id)));
  }
  function rendreOnze() {
    var c = pan.onze.corps; JG.u.vider(c); c.classList.add("cq");
    var svg = JG.u.html('<svg class="tb-terrain" viewBox="0 0 100 64" preserveAspectRatio="none" aria-hidden="true"><rect x=".5" y=".5" width="99" height="63" fill="none" stroke="#B4BCC8" stroke-width=".4"/><path d="M50 .5 V63.5" stroke="#B4BCC8" stroke-width=".3" fill="none"/><circle cx="50" cy="32" r="7" fill="none" stroke="#B4BCC8" stroke-width=".3"/><rect x=".5" y="18" width="14" height="28" fill="none" stroke="#B4BCC8" stroke-width=".3"/><rect x="85.5" y="18" width="14" height="28" fill="none" stroke="#B4BCC8" stroke-width=".3"/></svg>');
    c.appendChild(h("p", { class: "petit" }, CD.barre));
    c.appendChild(h("div", { class: "tb-pelouse" }, svg, CD.onze.map(aimant)));
    c.appendChild(h("p", { class: "petit" }, "Lecture seule : la composition se règle dans ", h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller("tactique"); } } }, "Tactique"), "."));
  }
  function rendreAdversaire() {
    var c = pan.adversaire.corps, r = CD.rapportAdversaire; JG.u.vider(c);
    c.appendChild(h("ul", { class: "liste-lignes" }, r.lignes.map(function (l) { return h("li", null, l); })));
    c.appendChild(h("p", null, JG.signature(r.signe, { complet: true })));
  }
  function rendreBanc() {
    var c = pan.banc.corps; JG.u.vider(c);
    c.appendChild(h("ul", { class: "liste-lignes" }, CD.banc.map(function (id) { var j = D.joueur(id); return h("li", null, h("button", { type: "button", class: "lien-joueur", "aria-label": j.nom + ", remplaçant. Ouvrir la fiche", on: { click: function () { JG.fiche.ouvrir(id); } } }, j.n + " " + j.nom), " · " + j.poste + " · " + j.condition.mot.toLowerCase()); })));
    c.appendChild(h("h3", { class: "maj rap-h" }, "Absents"));
    c.appendChild(h("ul", { class: "liste-lignes" }, CD.absents.map(function (a) { return h("li", null, JG.etiquette(a.raison === "blessé" ? "Blessé" : "Prêté", null, a.raison === "blessé" ? "danger" : "info"), " " + D.joueur(a.id).nom); })));
  }
  function reaction() {
    var c = E().causerie, r = null;
    if (!c.ton) return null;
    var cle = c.cible === "equipe" ? "equipe>" + c.ton : c.cible === "ligne" ? "ligne:" + c.ligne + ">" + c.ton : "joueur>" + c.ton;
    r = CD.reactions[cle] || CD.reactions["ton:" + c.ton];
    if (c.cible === "joueur") { var j = D.joueur(c.joueur); r = { t: j.nom.split(" ").slice(1).join(" ") + " écoute, sans rien dire. " + CD.reactions["ton:" + c.ton].t, s: "M.V." }; }
    return r;
  }
  function rendreCauserie() {
    var c = E().causerie, corps = pan.causerie.corps, foc = document.activeElement && document.activeElement.name; JG.u.vider(corps);
    var cibleBloc = h("div", { class: "cs-ligne", role: "radiogroup", "aria-label": "Cible de la causerie" },
      ["equipe:Équipe", "ligne:Une ligne", "joueur:Un joueur"].map(function (o) { var k = o.split(":"); return h("label", { class: "cs-choix" }, h("input", { type: "radio", name: "cible", value: k[0], checked: c.cible === k[0], on: { change: function () { c.cible = k[0]; rendreCauserie(); rendreReactions(); } } }), k[1]); }));
    var sous = null;
    if (c.cible === "ligne") sous = h("div", { class: "cs-ligne", role: "radiogroup", "aria-label": "Ligne" }, CD.lignes.map(function (l) { return h("label", { class: "cs-choix" }, h("input", { type: "radio", name: "ligne", value: l.id, checked: c.ligne === l.id, on: { change: function () { c.ligne = l.id; rendreReactions(); } } }), l.nom); }));
    if (c.cible === "joueur") sous = h("div", { class: "cs-ligne" }, h("label", { for: "cs-joueur" }, "Joueur "), h("select", { id: "cs-joueur", on: { change: function (ev) { c.joueur = ev.target.value; rendreReactions(); } } }, D.joueurs.map(function (j) { return h("option", { value: j.id, selected: c.joueur === j.id }, j.nom); })));
    corps.appendChild(h("h3", { class: "maj" }, "Annonce au groupe"));
    corps.appendChild(h("label", { class: "cs-choix" }, h("input", { type: "checkbox", checked: c.annonce, on: { change: function (ev) { c.annonce = ev.target.checked; if (c.annonce) JG.toast("Composition annoncée au groupe."); } } }), "Annoncer la composition maintenant"));
    corps.appendChild(h("h3", { class: "maj rap-h" }, "Cible")); corps.appendChild(cibleBloc); if (sous) corps.appendChild(sous);
    corps.appendChild(h("h3", { class: "maj rap-h" }, "Ton"));
    corps.appendChild(h("div", { class: "cs-tons", role: "radiogroup", "aria-label": "Ton de la causerie" }, CD.tons.map(function (t) {
      return h("label", { class: "cs-ton" + (c.ton === t.id ? " sel" : "") }, h("input", { type: "radio", name: "ton", value: t.id, checked: c.ton === t.id, on: { change: function () { c.ton = t.id; rendreCauserie(); rendreReactions(); var b = corps.querySelector('input[name="ton"]:checked'); if (b) b.focus(); } } }), h("span", null, h("strong", null, t.nom), " : « " + t.exemple + " »"));
    })));
    corps.appendChild(h("div", { class: "cs-pied" }, h("button", { type: "button", class: "btn btn-p", "data-act": "pelouse", on: { click: function () { E().phase = "banc"; JG.aller("banc"); } } }, "Aller sur la pelouse", h("kbd", null, "Espace"))));
    if (foc) { var f = corps.querySelector('input[name="' + foc + '"]:checked') || corps.querySelector('input[name="' + foc + '"]'); if (f) f.focus(); }
  }
  function rendreReactions() {
    var ton = CD.tons.filter(function (t) { return t.id === E().causerie.ton; })[0], r = reaction(), c = pan.reactions.corps; JG.u.vider(c); c.setAttribute("aria-live", "polite");
    if (!ton) { c.appendChild(h("p", { class: "petit" }, "Choisissez un ton : la réaction du vestiaire s'écrit ici, en mots, signée.")); return; }
    c.appendChild(h("p", null, h("span", { class: "maj" }, "Vous dites "), "« " + ton.exemple + " »"));
    if (r) c.appendChild(h("p", { class: "cs-react" }, r.t + " ", JG.signature(r.s, { complet: true })));
  }
  function rendreCapitaine() {
    var c = E().causerie, corps = pan.capitaine.corps; JG.u.vider(corps);
    corps.appendChild(h("label", { class: "cs-choix" }, h("input", { type: "checkbox", checked: c.capitaine, on: { change: function (ev) { c.capitaine = ev.target.checked; if (c.capitaine) JG.toast("Colombet dira un mot après vous."); } } }), CD.capitaine));
    corps.appendChild(h("p", { class: "petit" }, "Colombet l'a proposé dans son message de lundi."));
  }

  JG.ecrans.causerie = {
    titre: "Causerie",
    sousTitre: function () { return "Avant-match, vestiaire"; },
    monter: function (cont) {
      racine = cont;
      pan.onze = JG.panneau({ id: "onze", titre: "Onze de départ", classe: "plein" });
      pan.adversaire = JG.panneau({ id: "adversaire", titre: "Rapport sur l'adversaire" });
      pan.causerie = JG.panneau({ id: "causerie", titre: "Causerie" });
      pan.banc = JG.panneau({ id: "banc", titre: "Banc et absents" });
      pan.capitaine = JG.panneau({ id: "capitaine", titre: "Capitaine" });
      pan.reactions = JG.panneau({ id: "reactions", titre: "Réactions du staff" });
      grille = JG.grille(cont, pan, VUES, "Composition");
      rendreOnze(); rendreAdversaire(); rendreBanc(); rendreCauserie(); rendreReactions(); rendreCapitaine();
      JG.systeme.sousOnglets(ONGLETS.map(function (o) { return { id: o, mot: o }; }), "Composition", function (id) { grille.montrer(id); });
    },
    touche: function () { return false; }
  };
})();

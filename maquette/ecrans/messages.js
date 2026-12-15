/* Écran 1 : Messages. Trois panneaux : liste (tri par colonne), message lu avec réponses en ligne, contexte.
   Lit tout dans donnees/messages.js ; ne décide d'aucune règle. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, E = function () { return JG.etat; };
  var racine, ouvrirRep = {}, grille, pan = {}, tri = { cle: "date", sens: "desc" };
  var STAFF = ["mv", "if", "pd", "ym", "tw"], JOUEURS = ["yc", "gt", "wh"];

  function expediteur(m) { return D.staff[m.de]; }
  function categorie(m, onglet) {
    if (onglet === "staff") return STAFF.indexOf(m.de) >= 0;
    if (onglet === "joueurs") return JOUEURS.indexOf(m.de) >= 0;
    if (onglet === "presse") return STAFF.indexOf(m.de) < 0 && JOUEURS.indexOf(m.de) < 0;
    return true;
  }
  /* Heure d'arrivée : le mardi passe après le lundi, puis l'heure ("08 h 12"). */
  function rang(m) { var t = /(\d+) h (\d+)/.exec(m.heure); return (m.jour === "Mar." ? 1 : 0) * 10000 + (+t[1]) * 60 + (+t[2]); }
  function liste() {
    var e = E(), o = e.onglet, base = D.messages.filter(function (m) { var s = e.msgs[m.id]; if (o === "archives") return s.archive; if (s.archive) return false; if (o === "decisions") return m.decision && !s.traite; return categorie(m, o); });
    var f = { date: function (m) { return rang(m); }, de: function (m) { return expediteur(m).nom; }, objet: function (m) { return m.objet; } }[tri.cle];
    base.sort(function (a, b) { var x = f(a), y = f(b), d = typeof x === "number" ? x - y : String(x).localeCompare(String(y), "fr"); return tri.sens === "asc" ? d : -d; });
    return base;
  }
  function courant() { var l = liste(), id = String(E().selectionMsg); return l.filter(function (m) { return String(m.id) === id; })[0] || l[0] || null; }

  /* Texte avec noms de joueurs cliquables : [[id|texte]] */
  function paragraphe(t) {
    var p = h("p", null), re = /\[\[([a-z]+)\|([^\]]+)\]\]/g, i = 0, m;
    while ((m = re.exec(t))) {
      if (m.index > i) p.appendChild(document.createTextNode(JG.u.typo(t.slice(i, m.index))));
      (function (id, txt) { p.appendChild(h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(id); } } }, txt)); })(m[1], m[2]);
      i = re.lastIndex;
    }
    if (i < t.length) p.appendChild(document.createTextNode(JG.u.typo(t.slice(i))));
    return p;
  }

  function entete(cle, titre, cls) {
    var actif = tri.cle === cle;
    return h("th", { scope: "col", class: cls || "", "aria-sort": actif ? (tri.sens === "asc" ? "ascending" : "descending") : null },
      h("button", { type: "button", title: "Trier par " + titre.toLowerCase(), on: { click: function () { tri = { cle: cle, sens: actif && tri.sens === "desc" ? "asc" : "desc" }; rendreListe(true); } } }, titre,
        actif ? JG.u.html(tri.sens === "asc" ? '<svg class="fl" viewBox="0 0 10 10" width="10" height="10" aria-hidden="true"><path d="M5 1.5 L9 8.5 L1 8.5 Z" fill="currentColor"/></svg>' : '<svg class="fl" viewBox="0 0 10 10" width="10" height="10" aria-hidden="true"><path d="M5 8.5 L9 1.5 L1 1.5 Z" fill="currentColor"/></svg>') : null));
  }
  function rendreListe(focus) {
    var corps = pan.liste.corps, m = courant(), sel = m ? String(m.id) : null, l = liste();
    JG.u.vider(corps);
    if (!l.length) { corps.appendChild(JG.vide(E().onglet === "archives" ? "Aucun message archivé." : "Aucun message dans cet onglet.")); majTitres(); return; }
    var tb = h("tbody", { role: "listbox", "aria-label": "Courrier", on: { keydown: function (ev) {
      if (ev.key === "ArrowDown" || ev.key === "ArrowUp") { ev.preventDefault(); naviguer(ev.key === "ArrowDown" ? 1 : -1); }
      else if (ev.key === "Home" || ev.key === "End") { ev.preventDefault(); choisir(l[ev.key === "Home" ? 0 : l.length - 1].id, true); }
      else if (ev.key === "Enter") { ev.preventDefault(); var b = pan.msg.querySelector("[data-rep], [data-act]"); if (b) b.focus(); }
    } } });
    l.forEach(function (x) {
      var s = E().msgs[x.id], p = expediteur(x), on = String(x.id) === sel;
      tb.appendChild(h("tr", { role: "option", id: "msg-" + x.id, "aria-selected": String(on), tabindex: on ? "0" : "-1", "data-id": x.id, class: !s.lu ? "nonlu" : "", on: { click: function () { choisir(x.id, true); } } },
        h("td", { title: p.nom + ", " + p.fonction }, !s.lu ? h("span", { class: "sr" }, "Non lu. ") : null, p.nom),
        h("td", { title: x.objet }, x.objet),
        h("td", { class: "ml-etat" }, x.decision && !s.traite ? JG.etiquette("Décision") : (x.decision ? JG.etiquette("Fait", "Fait", "ok") : null)),
        h("td", { class: "gris" }, x.jour + " " + x.heure)));
    });
    corps.appendChild(h("table", { class: "tableau msg-table", role: "presentation" },
      h("colgroup", null, h("col", { style: { width: "26%" } }), h("col"), h("col", { style: { width: "112px" } }), h("col", { style: { width: "128px" } })),
      h("thead", null, h("tr", null, entete("de", "Exp."), entete("objet", "Objet"), h("th", { scope: "col" }), entete("date", "Date"))), tb));
    if (focus) { var f = tb.querySelector('[aria-selected="true"]'); if (f) f.focus(); }
    majTitres();
  }
  function majTitres() {
    var n = JG.temps.decisions().length;
    JG.systeme.sousOnglets(ONGLETS.map(function (o) { return { id: o[0], mot: o[1], compteur: o[0] === "decisions" ? n : undefined }; }), E().onglet, changerOnglet);
  }
  var ONGLETS = [["tous", "Tous"], ["decisions", "Décisions"], ["staff", "Staff"], ["joueurs", "Joueurs et agents"], ["presse", "Presse et club"], ["archives", "Archivés"]];
  function changerOnglet(id) { E().onglet = id; var l = liste(); E().selectionMsg = l.length ? l[0].id : null; rendre(false); }

  function lettre(m) {
    var e = E();
    if (!m) return h("div", { class: "vide" }, h("p", null, "Aucun message à lire."));
    var s = e.msgs[m.id] || {}, p = expediteur(m), archive = s.archive;
    var corps = h("div", { class: "lt-corps" }, m.corps.map(paragraphe));
    if (m.signature) corps.appendChild(h("p", { class: "lt-sign" }, m.signature));
    if (s.reponse) corps.appendChild(h("p", { class: "lt-rep" }, h("span", { class: "maj" }, "Votre réponse "), "« " + s.reponse + " »"));
    if (s.effet) corps.appendChild(h("p", { class: "lt-effet" }, s.effet));
    var options = m.boutons ? m.boutons.map(function (b) { return { libelle: b.libelle, effet: b.effet, toast: b.toast }; }) : (m.reponses || []).map(function (r) { return { libelle: r }; });
    var ouvert = !archive && !s.traite && !s.reponse && (m.decision || ouvrirRep[m.id]), options_el = null;
    if (ouvert) {
      options_el = h("div", { class: "lt-options", role: "group", "aria-label": "Réponses possibles" }, h("p", { class: "maj" }, m.boutons ? "Votre décision" : "Répondre"),
        options.map(function (o, i) { return h("button", { type: "button", class: "btn" + (m.decision && i === 0 ? " btn-p" : ""), "data-rep": i, on: { click: function () { repondre(m, o); } } }, o.libelle); }),
        m.boutons ? h("p", { class: "petit" }, "Chaque choix dit ce que fera le staff.") : null);
    }
    var peutRepondre = !archive && !s.reponse && !ouvert;
    var actions = h("div", { class: "lt-actions" },
      peutRepondre ? h("button", { type: "button", class: "btn btn-p", "data-act": "repondre", on: { click: function () { ouvrirRep[m.id] = true; rendreMessage(); var b = pan.msg.querySelector("[data-rep]"); if (b) b.focus(); } } }, "Répondre", h("kbd", null, "R")) : null,
      !archive ? h("button", { type: "button", class: "btn", "data-act": "archiver", on: { click: function () { archiver(m); } } }, "Archiver", h("kbd", null, "A")) :
        h("button", { type: "button", class: "btn", on: { click: function () { E().msgs[m.id].archive = false; E().onglet = "tous"; E().selectionMsg = m.id; JG.bus.emettre("etat"); rendre(false); } } }, "Remettre dans la boîte"),
      m.lien ? h("button", { type: "button", class: "btn", "data-act": "dossier", on: { click: function () { dossier(m); } } }, "Dossier lié : " + m.lien.libelle, h("kbd", null, "D")) : null);
    return h("article", { class: "lettre", "aria-label": "Message : " + m.objet },
      h("div", { class: "lt-tete" }, h("p", null, h("span", { class: "maj" }, "De "), p.nom + ", " + p.fonction), h("p", null, h("span", { class: "maj" }, "À "), D.club.manager), h("p", { class: "petit" }, m.date)),
      h("h3", { class: "lt-objet" }, m.objet, m.decision ? [" ", s.traite ? JG.etiquette("Fait", "Fait", "ok") : JG.etiquette("Décision")] : null), corps, options_el, actions);
  }
  function rendreMessage() { var m = courant(); JG.u.vider(pan.msg.corps); pan.msg.corps.appendChild(lettre(m)); }
  /* Contexte : fiche rapide du joueur cité (ou prochain match), semaine, dernières réponses. */
  function rendreContexte() {
    var m = courant(), c = pan.ctx.corps, cl = D.club.prochain; JG.u.vider(c);
    var j = m && m.lien && m.lien.joueur && D.joueur(m.lien.joueur);
    if (j) c.appendChild(h("div", { class: "ctx-bloc" }, h("h3", { class: "maj" }, "Joueur cité"), h("p", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom), " · " + j.poste + " · " + j.age + " ans"),
      h("p", null, "« " + j.avis.texte + " » ", JG.signature(j.avis.signe)), h("p", null, j.condition.mot + (j.condition.detail ? ", " + j.condition.detail : ""), " ", JG.signature(j.condition.signe))));
    c.appendChild(h("div", { class: "ctx-bloc" }, h("h3", { class: "maj" }, "Prochain match"), h("p", null, cl.jour + ", " + cl.heure + " : " + cl.adversaire + ", " + cl.lieu + " (journée " + cl.journee + ")")));
    c.appendChild(h("div", { class: "ctx-bloc" }, h("h3", { class: "maj" }, "Cette semaine"), h("ul", null, D.calendrier.semaine.map(function (x) { return h("li", null, x); }))));
    var env = E().envoyes;
    c.appendChild(h("div", { class: "ctx-bloc" }, h("h3", { class: "maj" }, "Vos réponses"), env.length ? h("ul", null, env.slice(0, 4).map(function (x) { return h("li", null, h("strong", null, x.vers), " : " + x.texte + " ", h("span", { class: "petit" }, x.heure)); })) : h("p", { class: "petit" }, "Aucune réponse envoyée pour l'instant.")));
  }
  function rendre(focusListe) { rendreListe(focusListe); rendreMessage(); rendreContexte(); }

  function choisir(id, user, focus) {
    var e = E(); e.selectionMsg = id;
    var s = e.msgs[id]; if (user && s && !s.lu) { s.lu = true; JG.bus.emettre("etat"); }
    rendreListe(focus !== false); rendreMessage(); rendreContexte();
  }
  function repondre(m, o) {
    var s = E().msgs[m.id]; s.reponse = o.libelle; s.lu = true;
    if (o.effet) s.effet = o.effet;
    if (m.decision) s.traite = true;
    var p = expediteur(m);
    E().envoyes.unshift({ vers: p.nom, objet: m.objet, texte: o.libelle + (o.effet ? " — " + o.effet : ""), heure: "Mar. " + JG.temps.libelleMoment().toLowerCase() });
    JG.toast(o.toast || "Réponse envoyée.");
    JG.bus.emettre("etat");
    if (E().onglet === "decisions") { var l = liste(); if (!l.some(function (x) { return x.id === m.id; })) { /* la décision sort de l'onglet : on garde le message affiché */ E().onglet = "tous"; } }
    rendre(); var b = pan.msg.querySelector('[data-act="archiver"]'); if (b) b.focus();
  }
  function archiver(m) {
    var e = E(), s = e.msgs[m.id];
    if (m.decision && !s.traite) { JG.toast("Décision en attente : répondez avant d'archiver."); return; }
    s.archive = true; var restant = liste(); e.selectionMsg = restant.length ? restant[0].id : null;
    JG.toast("Message archivé."); JG.bus.emettre("etat"); rendre(true);
  }
  function dossier(m) {
    var L = m.lien, e = E();
    if (L.ecran === "fiche") { JG.fiche.ouvrir(L.joueur); return; }
    if (L.ecran === "effectif" && L.joueur) e.selEffectif = L.joueur;
    if (L.ecran === "recrutement" && L.cible) e.selSuivi = L.cible;
    JG.aller(L.ecran === "causerie" && e.phase === "banc" ? "causerie" : L.ecran, { reinit: true });
  }
  function naviguer(d) {
    var l = liste(), m = courant(); if (!l.length) return;
    var i = l.indexOf(m), n = Math.max(0, Math.min(l.length - 1, i + d));
    if (n !== i) choisir(l[n].id, true);
  }

  JG.ecrans.messages = {
    titre: "Messages",
    sousTitre: function () { var n = JG.temps.nonLus(); return "Boîte de messages, " + n + " non lu" + (n > 1 ? "s" : ""); },
    monter: function (conteneur) {
      racine = conteneur; ouvrirRep = {};
      pan.liste = JG.panneau({ id: "liste", titre: "Boîte de messages", classeCorps: "sans-marge" });
      pan.msg = JG.panneau({ id: "message", titre: "Message" });
      pan.ctx = JG.panneau({ id: "contexte", titre: "Contexte" });
      grille = JG.grille(conteneur, { liste: pan.liste, message: pan.msg, contexte: pan.ctx },
        { "Tous": { rangs: ["1fr"], p: [["liste", 5], ["message", 4], ["contexte", 3]] } }, "Tous");
      var e = E(); if (!liste().length && e.onglet !== "tous") e.onglet = "tous";
      rendre(false);
    },
    touche: function (ev) {
      var k = ev.key.toLowerCase();
      if (k === "j" || k === "k") { naviguer(k === "j" ? 1 : -1); return true; }
      var m = courant(); if (!m) return false;
      if (k === "r") { var b = pan.msg.querySelector('[data-act="repondre"]'); if (b) b.click(); else { var o = pan.msg.querySelector("[data-rep]"); if (o) o.focus(); } return true; }
      if (k === "a") { archiver(m); return true; }
      if (k === "d" && m.lien) { dossier(m); return true; }
      return false;
    }
  };
})();

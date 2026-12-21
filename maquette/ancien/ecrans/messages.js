/* Écran 1 : Messages (le bureau). Liste du courrier à gauche, lettre ouverte à droite.
   Lit tout dans donnees/messages.js ; ne décide d'aucune règle. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, E = function () { return JG.etat; };
  var racine, ouvrirRep = {}, ancienId = null;

  function expediteur(m) { var p = D.staff[m.de]; return p; }
  function liste() {
    var e = E(), onglet = e.onglet;
    if (onglet === "envoyes") return e.envoyes.map(function (x, i) { return { id: "e" + i, synth: true, de: x.vers, jour: "Mar.", heure: x.heure, objet: "Re : " + x.objet, lu: true, decision: false, envoye: x }; });
    return D.messages.filter(function (m) { var s = e.msgs[m.id]; return onglet === "archives" ? s.archive : !s.archive; }).sort(function (a, b) { return rang(b) - rang(a); });
  }
  /* Heure d'arrivée : le mardi passe après le lundi, puis l'heure ("08 h 12") ; la boîte se lit du plus récent au plus ancien. */
  function rang(m) { var t = /(\d+) h (\d+)/.exec(m.heure); return (m.jour === "Mar." ? 1 : 0) * 10000 + (+t[1]) * 60 + (+t[2]); }
  function cle(m) { return m.id; }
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

  function ligne(m, sel) {
    var s = E().msgs[m.id] || { lu: true }, p = m.synth ? { nom: m.de, fonction: "" } : expediteur(m), traite = s.traite;
    var li = h("li", { role: "option", id: "msg-" + m.id, "aria-selected": String(sel), tabindex: sel ? "0" : "-1", "data-id": m.id, class: "msg-ligne" + (!s.lu ? " nonlu" : "") + (sel ? " sel" : ""),
      on: { click: function () { choisir(m.id, true); } } },
      h("span", { class: "ml-pt", "aria-hidden": "true" }),
      h("span", { class: "ml-corps" },
        h("span", { class: "ml-de" }, p.nom + (p.fonction ? ", " + p.fonction : ""), !s.lu ? h("span", { class: "sr" }, " (non lu)") : null),
        h("span", { class: "ml-objet" }, m.objet)),
      h("span", { class: "ml-droite" }, m.decision && !traite ? h("span", { class: "etiq etiq-decision" }, "Décision") : (m.decision && traite ? h("span", { class: "ml-fait" }, "Fait") : null), h("span", { class: "ml-jour" }, m.jour + " " + m.heure)));
    return li;
  }

  function lettre(m) {
    var e = E(), s = e.msgs[m.id] || {};
    if (!m) return h("section", { class: "feuille pli msg-lettre t-b" }, h("p", { class: "petit" }, "Aucun message dans cet onglet."));
    if (m.synth) {
      var x = m.envoye;
      return h("section", { class: "feuille pli msg-lettre t-b", "aria-label": "Message envoyé" },
        h("div", { class: "lt-tete" }, h("p", null, h("span", { class: "maj" }, "De : "), "Étienne Carvalle"), h("p", null, h("span", { class: "maj" }, "À : "), m.de), h("p", { class: "petit" }, "Envoyé " + x.heure)),
        h("h2", { class: "lt-objet" }, m.objet), h("div", { class: "lt-corps" }, h("p", { class: "main-rep" }, x.texte)), h("div", { class: "lt-pied" }, h("p", { class: "petit" }, "Copie dans Envoyés.")));
    }
    var p = expediteur(m), archive = s.archive;
    var corps = h("div", { class: "lt-corps" }, m.corps.map(paragraphe));
    if (m.signature) corps.appendChild(h("p", { class: p.main ? "sign-main" : "sign-type" }, m.signature));
    if (s.reponse) corps.appendChild(h("p", { class: "reponse-main" }, "Votre réponse : « " + s.reponse + " »"));
    if (s.effet) corps.appendChild(h("p", { class: "effet" }, s.effet));
    var options = m.boutons ? m.boutons.map(function (b) { return { libelle: b.libelle, effet: b.effet, toast: b.toast }; }) : (m.reponses || []).map(function (r) { return { libelle: r }; });
    var panneau = null, ouvert = !archive && !s.traite && !s.reponse && (m.decision || ouvrirRep[m.id]);
    if (ouvert) {
      panneau = h("div", { class: "lt-options", role: "group", "aria-label": "Réponses possibles" }, h("span", { class: "maj" }, m.boutons ? "Votre décision" : "Répondre"),
        options.map(function (o, i) { return h("button", { type: "button", class: "btn" + (m.decision && i === 0 ? " btn-action" : ""), "data-rep": i, on: { click: function () { repondre(m, o); } } }, o.libelle); }),
        m.boutons ? h("p", { class: "petit" }, "Chaque choix dit ce que fera le staff.") : null);
    }
    var peutRepondre = !archive && !s.reponse && !ouvert;
    var actions = h("div", { class: "lt-actions" },
      peutRepondre ? h("button", { type: "button", class: "btn btn-action", "data-act": "repondre", on: { click: function () { ouvrirRep[m.id] = true; rendreLettre(); var b = racine.querySelector("[data-rep]"); if (b) b.focus(); } } }, "Répondre ", h("kbd", null, "R")) : null,
      !archive ? h("button", { type: "button", class: "btn", "data-act": "archiver", on: { click: function () { archiver(m); } } }, "Archiver ", h("kbd", null, "A")) :
        h("button", { type: "button", class: "btn", on: { click: function () { E().msgs[m.id].archive = false; E().onglet = "boite"; E().selectionMsg = m.id; JG.bus.emettre("etat"); rendre(); } } }, "Remettre dans la boîte"),
      m.lien ? h("button", { type: "button", class: "btn-texte", "data-act": "dossier", on: { click: function () { dossier(m); } } }, "Ouvrir le dossier lié : " + m.lien.libelle + " ", h("kbd", null, "D")) : null);
    var tamp = m.decision ? (s.traite ? JG.tampon("Fait", "t-fait") : JG.tampon("Décision", "t-decision")) : null;
    return h("section", { class: "feuille pli msg-lettre t-b", "aria-label": "Lettre : " + m.objet },
      m.tape ? JG.ruban("msg-ruban") : null, tamp, JG.tache("msg-tache"),
      m.postit ? h("div", { class: "postit msg-postit", "aria-hidden": "true" }, m.postit) : null,
      h("div", { class: "lt-tete" },
        h("p", null, h("span", { class: "maj" }, "De : "), p.nom + ", " + p.fonction), h("p", null, h("span", { class: "maj" }, "À : "), "Étienne Carvalle"), h("p", { class: "petit" }, m.date)),
      h("h2", { class: "lt-objet" }, m.objet), corps, h("div", { class: "lt-pied" }, panneau, actions));
  }

  function rendreLettre() {
    var m = courant(), anc = racine.querySelector(".msg-lettre");
    var neuve = lettre(m);
    if (anc) anc.parentNode.replaceChild(neuve, anc); else racine.querySelector(".msg-scene").appendChild(neuve);
    return neuve;
  }
  function rendreListe(focus) {
    var ul = racine.querySelector(".msg-liste"), m = courant(), sel = m ? String(m.id) : null;
    JG.u.vider(ul);
    var l = liste();
    if (!l.length) ul.appendChild(h("li", { class: "msg-vide" }, E().onglet === "envoyes" ? "Aucune réponse envoyée pour l'instant." : "Aucun message archivé."));
    l.forEach(function (x) { ul.appendChild(ligne(x, String(x.id) === sel)); });
    if (focus) { var f = ul.querySelector(".sel"); if (f) f.focus(); }
    var o = racine.querySelectorAll(".msg-onglets button");
    var nl = JG.temps.nonLus();
    o[0].textContent = "Boîte (" + nl + ")";
  }
  function rendre(focusListe) { rendreListe(focusListe); rendreLettre(); majOnglets(); }
  function majOnglets() {
    var o = racine.querySelectorAll(".msg-onglets button"), ids = ["boite", "envoyes", "archives"];
    o.forEach(function (b, i) { b.setAttribute("aria-selected", String(ids[i] === E().onglet)); });
  }

  function choisir(id, user, focus) {
    var e = E(); e.selectionMsg = id;
    var s = e.msgs[id]; if (user && s && !s.lu) { s.lu = true; JG.bus.emettre("etat"); }
    var anim = id !== ancienId; ancienId = id;
    rendreListe(focus !== false); var l = rendreLettre();
    if (anim && !JG.u.reduit() && l.animate) l.animate([{ transform: "translateX(20px)", opacity: .4 }, { transform: "none", opacity: 1 }], { duration: 120, easing: "ease-out" });
  }
  function repondre(m, o) {
    var s = E().msgs[m.id]; s.reponse = o.libelle; s.lu = true;
    if (o.effet) s.effet = o.effet;
    if (m.decision) s.traite = true;
    var p = expediteur(m);
    E().envoyes.unshift({ vers: p.nom, objet: m.objet, texte: o.libelle + (o.effet ? " — " + o.effet : ""), heure: "Mar. " + JG.temps.libelleMoment().toLowerCase() });
    JG.toast(o.toast || "Réponse envoyée.");
    JG.bus.emettre("etat");
    rendre(); var b = racine.querySelector('[data-act="archiver"]'); if (b) b.focus();
  }
  function archiver(m) {
    var e = E(), s = e.msgs[m.id];
    if (m.decision && !s.traite) { JG.toast("Décision en attente : répondez avant d'archiver."); return; }
    var l = racine.querySelector(".msg-lettre"), fin = function () {
      s.archive = true; var restant = liste(); var i = restant.findIndex ? 0 : 0;
      e.selectionMsg = restant.length ? restant[0].id : null; ancienId = null;
      JG.toast("Message archivé."); JG.bus.emettre("etat"); rendre(true);
    };
    if (l && l.animate && !JG.u.reduit()) { var a = l.animate([{ transform: "none", opacity: 1 }, { transform: "translateX(40%) scaleX(.6)", opacity: 0 }], { duration: 160, easing: "ease-in" }); a.onfinish = fin; } else fin();
  }
  function dossier(m) {
    var L = m.lien, e = E();
    if (L.ecran === "fiche") { JG.fiche.ouvrir(L.joueur); return; }
    if (L.ecran === "effectif" && L.joueur) e.selEffectif = L.joueur;
    if (L.ecran === "recrutement" && L.cible) e.selSuivi = L.cible;
    JG.aller(L.ecran === "causerie" && e.phase === "banc" ? "causerie" : L.ecran);
  }

  JG.ecrans.messages = {
    titre: "Messages",
    monter: function (conteneur) {
      racine = conteneur; ancienId = null;
      var e = E();
      var tabs = h("div", { class: "onglets msg-onglets", role: "tablist" },
        [["boite", "Boîte (" + JG.temps.nonLus() + ")"], ["envoyes", "Envoyés"], ["archives", "Archives"]].map(function (o) {
          return h("button", { type: "button", role: "tab", "aria-selected": String(e.onglet === o[0]), on: { click: function () { E().onglet = o[0]; var l = liste(); E().selectionMsg = l.length ? l[0].id : null; rendre(); } } }, o[1]);
        }));
      var ul = h("ul", { class: "msg-liste", role: "listbox", "aria-label": "Courrier", on: { keydown: function (ev) {
        if (ev.key === "ArrowDown" || ev.key === "ArrowUp") { ev.preventDefault(); naviguer(ev.key === "ArrowDown" ? 1 : -1); }
        else if (ev.key === "Enter") { ev.preventDefault(); var b = racine.querySelector(".lt-actions button, .lt-options button"); if (b) b.focus(); }
      } } });
      var semaine = h("div", { class: "msg-semaine" }, h("h3", { class: "maj" }, "Cette semaine"), h("ul", null, D.calendrier.semaine.map(function (x) { return h("li", null, x); })));
      var registre = h("section", { class: "feuille lignes msg-registre t-a", "aria-label": "Boîte de messages" }, JG.ruban("reg-ruban"), tabs, ul, semaine);
      JG.u.vider(conteneur);
      conteneur.appendChild(h("div", { class: "msg-scene" }, registre));
      rendre(false);
    },
    extras: function () { return {}; },
    touche: function (ev) {
      var k = ev.key.toLowerCase();
      if (k === "j" || k === "k") { naviguer(k === "j" ? 1 : -1); return true; }
      var m = courant(); if (!m) return false;
      if (k === "r") { var b = racine.querySelector('[data-act="repondre"]'); if (b) b.click(); else { var o = racine.querySelector("[data-rep]"); if (o) o.focus(); } return true; }
      if (k === "a" && !m.synth) { archiver(m); return true; }
      if (k === "d" && m.lien) { dossier(m); return true; }
      return false;
    }
  };
  function naviguer(d) {
    var l = liste(), m = courant(); if (!l.length) return;
    var i = l.indexOf(m), n = Math.max(0, Math.min(l.length - 1, i + d));
    if (n !== i) choisir(l[n].id, true);
  }
})();

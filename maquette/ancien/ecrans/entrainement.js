/* Écran 2 : Entraînement (bord du terrain). Planchette à pince + feuille volante du staff.
   Toutes les séances et tous les groupes viennent de donnees/entrainement.js (copiés dans l'état). */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, ED = D.entrainement, E = function () { return JG.etat; };
  var racine, onglet = "Semaine", selJoueur = null, editeur = null, focusSlot = null;
  var JOURS = ["lun14", "mar15", "mer16", "jeu17", "ven18", "sam19", "dim20"];
  var THEME = {}; ED.themes.forEach(function (t) { THEME[t.id] = t; });

  function nomCourt(id) { var j = D.joueur(id); return j.nom.split(" ").slice(1).join(" "); }
  function seanceTexte(s) { if (!s) return ""; if (s.match) return "MATCH"; return s.libelle || THEME[s.theme].nom; }
  function modifiable(ji, creneau) {
    var e = E(); if (ji === 5) return false;
    if (ji < e.jour) return false;
    if (ji === e.jour && creneau === 0 && e.moment === "apres-midi") return false;
    return true;
  }
  function oppositions(sauf) {
    var n = 0, S = E().seances;
    JOURS.forEach(function (j, ji) { S[j].forEach(function (s, c) { if (s && s.theme === "opposition" && !(sauf && sauf[0] === ji && sauf[1] === c)) n++; }); });
    return n;
  }

  function tableSemaine() {
    var e = E(), S = e.seances, cal = D.calendrier.jours;
    var poids = JOURS.map(function (j, i) { return i < e.jour ? 1.05 : i === e.jour ? 1.4 : i === 5 ? 1.45 : (i === 4 || i === 6) ? 1.05 : 1.1; });
    var tot = poids.reduce(function (a, b) { return a + b; }, 0);
    var t = h("table", { class: "sem", role: "grid", "aria-label": "Semaine d'entraînement" });
    var cg = h("colgroup", null, h("col", { style: { width: "3.2rem" } }), poids.map(function (p) { return h("col", { style: { width: (p / tot * 100).toFixed(1) + "%" } }); }));
    t.appendChild(cg);
    var th = h("tr", null, h("td", { class: "sem-coin" }));
    JOURS.forEach(function (j, i) {
      var c = cal[i], cls = "sem-jour" + (i < e.jour ? " passe" : "") + (i === e.jour ? " auj" : "") + (i === 5 ? " match" : "");
      th.appendChild(h("th", { scope: "col", class: cls, "aria-current": i === e.jour ? "date" : null }, h("span", { class: "sj-nom" }, c.court), i === e.jour ? h("span", { class: "sj-etiq" }, "Aujourd'hui") : (i === 4 ? h("span", { class: "sj-etiq" }, "Veille") : null)));
    });
    t.appendChild(h("thead", null, th));
    var tb = h("tbody");
    ["Matin", "Après-midi"].forEach(function (nomC, c) {
      var tr = h("tr", null, h("th", { scope: "row", class: "sem-creneau" }, nomC === "Matin" ? "Matin" : "Après-midi"));
      JOURS.forEach(function (j, ji) {
        var s = S[j][c], cls = "sem-cell" + (ji < e.jour ? " passe" : "") + (ji === e.jour ? " auj" : "") + (ji === 5 ? " match" : "");
        var actuel = ji === e.jour && ((c === 0) === (e.moment === "matin"));
        if (ji === 5 && c === 1) return;       // la case du match couvre les deux créneaux
        var td = h("td", { class: cls, rowspan: ji === 5 ? "2" : null });
        if (s && s.match) {
          td.appendChild(h("div", { class: "sem-match" }, h("span", { class: "sm-ecu" }, JG.ecusson(22)), h("span", null, h("strong", null, "MATCH"), h("br"), "AS Verchamp · 15 h · dom.")));
        } else if (s) {
          var texte = seanceTexte(s), ancien = s.ancien;
          var b = h("button", { type: "button", class: "sem-slot" + (s.recrit ? " recrit" : "") + (actuel ? " courant" : ""), "data-j": ji, "data-c": c, "aria-current": actuel ? "true" : null, disabled: !modifiable(ji, c),
            "aria-label": cal[ji].long.split(" 2026")[0] + ", " + nomC.toLowerCase() + " : " + texte + (s.int ? ", " + s.int : "") + (modifiable(ji, c) ? ". Modifier" : ". Non modifiable"),
            on: { click: function (ev) { ouvrirEditeur(ji, c, ev.currentTarget); } } },
            ancien ? h("span", { class: "efface", "aria-hidden": "true" }, ancien) : null,
            h("span", { class: "sl-nom" }, texte), s.int ? h("span", { class: "sl-int" }, s.int) : null);
          td.appendChild(b);
        } else td.appendChild(h("span", { class: "petit" }, "—"));
        tr.appendChild(td);
      });
      tb.appendChild(tr);
    });
    t.appendChild(tb);
    t.addEventListener("keydown", function (ev) {
      var b = ev.target.closest && ev.target.closest(".sem-slot"); if (!b) return;
      var ji = +b.getAttribute("data-j"), c = +b.getAttribute("data-c"), d = { ArrowRight: [1, 0], ArrowLeft: [-1, 0], ArrowDown: [0, 1], ArrowUp: [0, -1] }[ev.key];
      if (!d) return; ev.preventDefault();
      var nj = ji, nc = c;
      for (var k = 0; k < 8; k++) { nj += d[0]; nc += d[1]; if (nc < 0 || nc > 1 || nj < 0 || nj > 6) break; var n = t.querySelector('.sem-slot[data-j="' + nj + '"][data-c="' + nc + '"]:not([disabled])'); if (n) { n.focus(); break; } if (d[1]) nj -= d[0]; }
    });
    return t;
  }

  /* Petite feuille d'édition d'un créneau */
  function ouvrirEditeur(ji, c, btn) {
    fermerEditeur();
    var e = E(), s = e.seances[JOURS[ji]][c], choix = { theme: s.theme, int: s.int || "normale", famille: s.famille || ED.familleConseillee.nom };
    var zone = h("div", { class: "editeur-themes", role: "radiogroup", "aria-label": "Thème" });
    var zoneI = h("div", { class: "editeur-int", role: "radiogroup", "aria-label": "Intensité" });
    var fam = h("div", { class: "editeur-fam" });
    function maj() {
      JG.u.vider(zone); ED.themes.forEach(function (t) { zone.appendChild(h("button", { type: "button", role: "radio", "aria-checked": String(choix.theme === t.id), class: "chip", on: { click: function () { choix.theme = t.id; maj(); } } }, t.nom)); });
      JG.u.vider(zoneI); var sans = THEME[choix.theme].sansIntensite;
      ED.intensites.forEach(function (i) { zoneI.appendChild(h("button", { type: "button", role: "radio", "aria-checked": String(!sans && choix.int === i), disabled: sans, class: "chip", on: { click: function () { choix.int = i; maj(); } } }, i)); });
      JG.u.vider(fam);
      if (THEME[choix.theme].tactique) {
        fam.appendChild(h("label", { class: "petit", for: "ed-fam" }, "Famille d'exercices"));
        var sel = h("select", { id: "ed-fam", on: { change: function (ev) { choix.famille = ev.target.value; } } }, ED.familles.map(function (f) { return h("option", { value: f, selected: choix.famille === f }, f); }));
        fam.appendChild(sel);
        fam.appendChild(h("p", { class: "petit" }, "Famille conseillée : " + ED.familleConseillee.nom + " ", JG.signature(ED.familleConseillee.signe)));
      }
    }
    maj();
    var ed = h("div", { class: "editeur feuille t-d", role: "dialog", "aria-label": "Modifier la séance" },
      JG.ruban("ed-ruban"), h("h3", { class: "titre-panneau" }, "Séance : " + D.calendrier.jours[ji].court + ", " + (c === 0 ? "matin" : "après-midi")),
      h("p", { class: "maj" }, "Thème"), zone, h("p", { class: "maj" }, "Intensité"), zoneI, fam,
      h("div", { class: "editeur-actions" },
        h("button", { type: "button", class: "btn btn-action", on: { click: function () { valider(ji, c, choix); } } }, "Valider"),
        h("button", { type: "button", class: "btn", on: { click: function () { fermerEditeur(true); } } }, "Annuler")));
    racine.appendChild(ed);
    editeur = { el: ed, btn: btn };
    var r = btn.getBoundingClientRect(), W = window.innerWidth, H = window.innerHeight, w = ed.offsetWidth, hh = ed.offsetHeight;
    var left = Math.max(12, Math.min(W - w - 12, r.left)), top = r.top - hh - 8; if (top < 56) top = Math.min(H - hh - 12, r.bottom + 8);
    ed.style.left = left + "px"; ed.style.top = top + "px";
    ed.querySelector('[aria-checked="true"]').focus();
    ed.addEventListener("keydown", function (ev) { if (ev.key === "Escape") { ev.stopPropagation(); fermerEditeur(true); } });
  }
  function fermerEditeur(rendre) { if (editeur) { var b = editeur.btn; editeur.el.parentNode && editeur.el.parentNode.removeChild(editeur.el); editeur = null; if (rendre && b && document.body.contains(b)) b.focus(); } }
  function valider(ji, c, choix) {
    var e = E(), s = e.seances[JOURS[ji]][c], th = THEME[choix.theme];
    if (choix.theme === "opposition" && oppositions([ji, c]) >= 1) { JG.toast("Une seule opposition par semaine."); return; }
    var ancienTexte = seanceTexte(s) + (s.int ? ", " + s.int : "");
    var nouvelleInt = th.sansIntensite ? undefined : choix.int;
    s.ancien = ancienTexte; s.recrit = true; s.theme = choix.theme; s.int = nouvelleInt; delete s.libelle; if (th.tactique) s.famille = choix.famille;
    fermerEditeur(false);
    focusSlot = [ji, c];
    JG.toast("Séance modifiée.");
    var k = JOURS[ji] + "-" + (c === 0 ? "matin" : "pm") + ">" + (nouvelleInt || "");
    JG.toastSigne(ED.retoursSeance[k] || ED.retoursSeance.defaut);
    rendre(); JG.lieu.redessiner();
  }

  function groupesBandeau() {
    var e = E(), cur = e.jour <= 5 ? D.calendrier.jours[e.jour] : null, s = cur && e.seances[cur.id] ? e.seances[cur.id][e.moment === "matin" ? 0 : 1] : null;
    var titre = s && s.match ? "Jour de match : pas de séance." : s ? seanceTexte(s) + (s.int ? ", " + s.int : "") : "Aucune séance.";
    var mal = h("div", { class: "groupes" });
    e.groupes.concat([{ id: "absents", nom: ED.absents[0].nom, joueurs: ED.absents[0].joueurs, chasuble: "—", fixe: true }]).forEach(function (g) {
      var ch = g.chasuble;
      mal.appendChild(h("div", { class: "groupe g-" + g.id, role: "group", "aria-label": g.nom },
        h("h4", { class: "g-titre" }, h("span", { class: "chas chas-" + (ch === "aucune" || ch === "—" ? "aucune" : ch), "aria-hidden": "true" }), g.nom, h("span", { class: "g-n" }, " " + g.joueurs.length + (ch !== "—" ? " · chasuble " + (ch === "aucune" ? "aucune" : ch) : ""))),
        h("ul", null, g.joueurs.map(function (id) {
          var sel = selJoueur === id;
          return h("li", null, h("button", { type: "button", class: "nomj" + (sel ? " sel" : ""), "aria-pressed": String(sel), "data-id": id, title: "Clic : sélectionner ; double-clic ou clic droit : fiche",
            on: { click: function () { selJoueur = sel ? null : id; majGroupes(); var b = racine.querySelector('.nomj[data-id="' + id + '"]'); if (b) b.focus(); }, dblclick: function () { JG.fiche.ouvrir(id); }, contextmenu: function (ev) { ev.preventDefault(); JG.fiche.ouvrir(id); } } }, nomCourt(id)));
        }))));
    });
    var barre = h("div", { class: "g-barre" });
    if (selJoueur) {
      var j = D.joueur(selJoueur);
      barre.appendChild(h("span", null, h("strong", null, j.nom), " : déplacer vers "));
      e.groupes.forEach(function (g) { barre.appendChild(h("button", { type: "button", class: "chip", on: { click: function () { deplacer(selJoueur, g.id); } } }, g.nom + " ", h("kbd", null, g.touche))); });
      barre.appendChild(h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.fiche.ouvrir(selJoueur); } } }, "Ouvrir la fiche"));
    } else barre.appendChild(h("span", { class: "petit" }, "Cliquez un nom, puis une touche : C complet, G gardiens, A allégé, S soins. Double-clic : fiche."));
    return h("section", { class: "bandeau-seance", "aria-label": "Séance du moment" },
      h("div", { class: "bs-tete" }, h("h3", { class: "titre-panneau" }, "Séance du moment"), h("p", { class: "bs-titre" }, D.calendrier.jours[Math.min(e.jour, 7)].court + ", " + (e.moment === "matin" ? "matin" : "après-midi") + " : " + titre)), mal, barre);
  }
  function deplacer(id, gid) {
    var e = E(), g0 = e.groupes.filter(function (g) { return g.joueurs.indexOf(id) >= 0; })[0];
    if (g0 && g0.id === gid) { JG.toast(D.joueur(id).nom + " est déjà dans ce groupe."); return; }
    e.groupes.forEach(function (g) { g.joueurs = g.joueurs.filter(function (x) { return x !== id; }); });
    e.groupes.filter(function (g) { return g.id === gid; })[0].joueurs.push(id);
    if (gid === "allege") e.repos[id] = true; else delete e.repos[id];
    var rep = ED.reponsesGroupe[id + ">" + gid] || ED.reponsesGroupe[gid];
    selJoueur = id; JG.toastSigne(rep);
    majGroupes(); JG.lieu.redessiner();
    var b = racine.querySelector('.nomj[data-id="' + id + '"]'); if (b) b.focus();
  }
  function majGroupes() { var anc = racine.querySelector(".bandeau-seance"); if (anc) anc.parentNode.replaceChild(groupesBandeau(), anc); }

  function axes() {
    var S = E().seances, tr = h("ul", { class: "axes" });
    ED.axes.forEach(function (a) {
      var sans = ED.axesSansCreneau.indexOf(a.id) >= 0;
      tr.appendChild(h("li", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(a.id); } } }, D.joueur(a.id).nom.split(" ").slice(1).join(" ")), " : " + a.libelle + " ", JG.signature(a.source),
        sans ? h("span", { class: "sans-creneau" }, " Aucun créneau ne le travaille cette semaine.") : null));
    });
    return tr;
  }
  function corps() {
    var e = E();
    if (onglet === "Semaine") {
      return h("div", { class: "pl-corps" }, tableSemaine(), groupesBandeau(),
        h("section", { class: "pl-axes" }, h("h3", { class: "titre-panneau" }, "Axes individuels"), axes()),
        h("div", { class: "pl-deleg" },
          h("p", null, e.delegation ? "Marc Valiot prépare les séances ; vous validez. " : "Vous préparez les séances vous-même. ", h("button", { type: "button", class: "btn-texte", "data-act": "deleguer", on: { click: function () { E().delegation = !E().delegation; JG.toast(E().delegation ? "Marc Valiot prépare les séances." : "Vous préparez les séances vous-même."); rendre(); } } }, "Changer")),
          h("label", { class: "interrupteur" }, h("input", { type: "checkbox", checked: e.assister, on: { change: function (ev) { E().assister = ev.target.checked; if (ev.target.checked) JG.toast("« Votre présence se verra. » — Marc Valiot"); JG.lieu.redessiner(); } } }), " Assister aux séances")));
    }
    if (onglet === "Individuel") return h("div", { class: "pl-corps" }, h("h3", { class: "titre-panneau" }, "Axes individuels"), axes(), h("p", { class: "petit" }, "Un axe par joueur : un créneau doit le travailler, sinon la planchette le dit."));
    if (onglet === "Charge") {
      var lignes = JOURS.slice(0, 5).map(function (j, i) { return h("tr", null, h("th", { scope: "row" }, D.calendrier.jours[i].court), E().seances[j].map(function (s) { return h("td", null, s ? seanceTexte(s) + (s.int ? ", " + s.int : "") : "—"); })); });
      return h("div", { class: "pl-corps" }, h("h3", { class: "titre-panneau" }, "Charge de la semaine"), h("p", null, ED.retours[0].t + " ", JG.signature("mv")), h("table", { class: "charge" }, h("thead", null, h("tr", null, h("th"), h("th", null, "Matin"), h("th", null, "Après-midi"))), h("tbody", null, lignes)));
    }
    return h("div", { class: "pl-corps" }, h("h3", { class: "titre-panneau" }, "Gardiens"), h("p", null, "Les gardiens travaillent à part : groupe Gardiens, chasuble verte."), h("ul", { class: "axes" }, ["barral", "escarpit"].map(function (id) { return h("li", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(id); } } }, D.joueur(id).nom), " : " + D.joueur(id).avis.texte + " ", JG.signature(D.joueur(id).avis.signe)); })));
  }
  function rendre() {
    var e = E(), c = racine.querySelector(".pl-contenu");
    var tabs = h("div", { class: "onglets pl-onglets", role: "tablist" }, ["Semaine", "Individuel", "Charge", "Gardiens"].map(function (o) {
      return h("button", { type: "button", role: "tab", "aria-selected": String(o === onglet), on: { click: function () { onglet = o; rendre(); } } }, o); }));
    var modeles = h("div", { class: "pl-modeles" }, h("label", { for: "modele", class: "petit" }, "Modèle de semaine "), h("select", { id: "modele", on: { change: function (ev) { E().modele = +ev.target.selectedIndex; rendre(); } } }, ED.modeles.map(function (m, i) { return h("option", { value: i, selected: e.modele === i }, m); })));
    JG.u.vider(c);
    c.appendChild(h("div", { class: "pl-tete" }, h("h1", { class: "titre-ecran" }, "Entraînement"), tabs, modeles));
    if (e.modele === 1) c.appendChild(h("p", { class: "pl-note" }, ED.noteDeuxMatchs + " Aperçu seulement : la semaine affichée reste celle d'un match."));
    c.appendChild(corps());
    if (focusSlot) { var b = c.querySelector('.sem-slot[data-j="' + focusSlot[0] + '"][data-c="' + focusSlot[1] + '"]'); if (b) b.focus(); focusSlot = null; }
  }

  JG.ecrans.entrainement = {
    titre: "Entraînement",
    monter: function (c) {
      racine = c; editeur = null; selJoueur = null;
      var retours = h("aside", { class: "feuille volante t-d", "aria-label": "Retour du staff" }, JG.ruban("vol-ruban"), JG.ruban("vol-ruban2"), h("h2", { class: "titre-panneau" }, "Retour du staff"),
        ED.retours.map(function (r) { return h("div", { class: "note" }, h("p", { class: "maj" }, r.rub), h("p", { class: "note-t" }, "« " + r.t + " »"), h("p", { class: "note-s" }, JG.signature(r.s, { complet: true }))); }),
        h("p", { class: "annotation vol-annot" }, ED.annotation));
      var planchette = h("section", { class: "feuille planchette t-c", "aria-label": "Planchette d'entraînement" }, h("span", { class: "pince", "aria-hidden": "true" }), h("span", { class: "ficelle", "aria-hidden": "true" }), h("div", { class: "pl-contenu" }));
      JG.u.vider(c); c.appendChild(h("div", { class: "ent-scene" }, planchette, retours));
      rendre();
    },
    extras: function () { return { groupes: E().groupes, assister: E().assister }; },
    jourChange: function () { rendre(); },
    echap: function () { if (editeur) { fermerEditeur(true); return true; } if (selJoueur) { selJoueur = null; majGroupes(); return true; } return false; },
    demonter: function () { fermerEditeur(false); },
    touche: function (ev) {
      var k = ev.key.toUpperCase(), g = E().groupes.filter(function (x) { return x.touche === k; })[0];
      if (selJoueur && g && onglet === "Semaine") { deplacer(selJoueur, g.id); return true; }
      return false;
    }
  };
})();

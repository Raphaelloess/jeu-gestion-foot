/* Cadre commun (structure-menus.md §1) : menu vertical à gauche, barre supérieure (précédent, suivant, recherche,
   identité de l'écran, date, Continuer), rangée de sous-onglets. Identique sur tous les écrans, aux couleurs du club. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var els = {}, tabsCb = null, tabsListe = [], tabsActif = null;

  function boutonMenu(x) {
    return h("li", null, h("button", { type: "button", class: "menu-lien", "data-nav": x.id, "aria-keyshortcuts": x.touche || null, title: x.mot + (x.touche ? " (touche " + x.touche + ")" : ""),
      on: { click: function () { if (!actif(x)) { JG.toast("Le match n'est accessible que la veille et le jour du match."); return; } if (JG.etat.ecran !== x.id && !(x.id === "match" && /causerie|banc/.test(JG.etat.ecran))) JG.aller(x.id); } } },
      h("span", { class: "menu-mot" }, x.mot), x.id === "messages" ? h("span", { class: "menu-compteur" }) : null, x.touche ? h("kbd", null, x.touche) : null));
  }
  function actif(x) { return !x.seulementMatch || JG.temps.estJourMatch() || JG.temps.veille() || /causerie|banc/.test(JG.etat.ecran); }

  function recherche() {
    var champ = h("input", { type: "search", class: "rech-champ", placeholder: "Rechercher un joueur", "aria-label": "Recherche : joueur ou joueur suivi (Ctrl+K)", autocomplete: "off", role: "combobox", "aria-expanded": "false", "aria-controls": "rech-liste",
      on: { input: function () { liste(); }, keydown: function (e) {
        var items = els.rechListe.querySelectorAll("button");
        if (e.key === "ArrowDown") { e.preventDefault(); if (items[0]) items[0].focus(); }
        else if (e.key === "Enter") { e.preventDefault(); if (items[0]) items[0].click(); }
        else if (e.key === "Escape") { champ.value = ""; liste(); champ.blur(); e.stopPropagation(); }
      } } });
    els.rech = champ;
    els.rechListe = h("ul", { class: "rech-liste", id: "rech-liste", role: "listbox", hidden: true, on: { keydown: function (e) {
      var items = Array.prototype.slice.call(els.rechListe.querySelectorAll("button")), i = items.indexOf(document.activeElement);
      if (e.key === "ArrowDown" && i < items.length - 1) { items[i + 1].focus(); e.preventDefault(); }
      else if (e.key === "ArrowUp") { (i > 0 ? items[i - 1] : champ).focus(); e.preventDefault(); }
      else if (e.key === "Escape") { champ.value = ""; liste(); champ.focus(); e.stopPropagation(); }
    } } });
    function liste() {
      var q = champ.value.trim().toLowerCase(); JG.u.vider(els.rechListe);
      var res = q.length < 2 ? [] : D.joueurs.map(function (j) { return { id: j.id, nom: j.nom, sous: j.poste + " · US Valbrune" }; })
        .concat(D.recrutement.suivi.map(function (t) { return { id: t.id, nom: t.nom, sous: t.poste + " · " + t.club }; }))
        .filter(function (x) { return x.nom.toLowerCase().indexOf(q) >= 0; }).slice(0, 8);
      res.forEach(function (x) { els.rechListe.appendChild(h("li", { role: "option" }, h("button", { type: "button", on: { click: function () { champ.value = ""; liste(); champ.blur(); document.activeElement.blur(); JG.fiche.ouvrir(x.id); } } }, h("strong", null, x.nom), " ", h("span", null, x.sous)))); });
      if (q.length >= 2 && !res.length) els.rechListe.appendChild(h("li", { class: "rech-aucun" }, "Aucun joueur ne correspond."));
      els.rechListe.hidden = q.length < 2; champ.setAttribute("aria-expanded", String(q.length >= 2));
    }
    return h("div", { class: "rech" }, JG.u.html('<svg viewBox="0 0 20 20" width="18" height="18" aria-hidden="true"><circle cx="8.5" cy="8.5" r="5.5" fill="none" stroke="currentColor" stroke-width="1.8"/><path d="M12.6 12.6 L17.5 17.5" stroke="currentColor" stroke-width="1.8"/></svg>'), champ, els.rechListe);
  }

  JG.systeme = {
    monter: function (racine) {
      var groupes = JG.menu.map(function (g) {
        return h("div", { class: "menu-groupe", role: "group", "aria-label": g.titre }, h("ul", null, g.entrees.map(boutonMenu)));
      });
      els.reglages = h("button", { type: "button", class: "menu-reglages", "aria-expanded": "false", "aria-controls": "demo-panneau", on: { click: function () { JG.demo.basculer(); } } }, "Réglages et démonstration");
      els.menu = h("aside", { class: "menu", "aria-label": "Menu principal" },
        h("div", { class: "menu-club" }, JG.ecusson(30), h("span", { class: "menu-club-nom" })), h("nav", { "aria-label": "Sections du jeu" }, groupes), els.reglages);
      els.prec = h("button", { type: "button", class: "bt-nav", "aria-label": "Écran précédent (Alt+←)", title: "Précédent (Alt+←)", on: { click: function () { JG.precedent(); } } }, JG.u.html('<svg viewBox="0 0 16 16" width="16" height="16" aria-hidden="true"><path d="M10.5 2.5 L5 8 L10.5 13.5" fill="none" stroke="currentColor" stroke-width="2"/></svg>'));
      els.suiv = h("button", { type: "button", class: "bt-nav", "aria-label": "Écran suivant (Alt+→)", title: "Suivant (Alt+→)", on: { click: function () { JG.suivant(); } } }, JG.u.html('<svg viewBox="0 0 16 16" width="16" height="16" aria-hidden="true"><path d="M5.5 2.5 L11 8 L5.5 13.5" fill="none" stroke="currentColor" stroke-width="2"/></svg>'));
      els.titre = h("h1", { class: "id-titre" }); els.sous = h("p", { class: "id-sous" });
      els.jour = h("span", { class: "date-jour" }); els.heure = h("span", { class: "date-heure" });
      els.cont = h("button", { type: "button", class: "continuer", "aria-keyshortcuts": "Space", on: { click: function () { JG.avancer(); } } }, h("span", { class: "cont-mot" }), JG.u.html('<svg viewBox="0 0 22 12" width="22" height="12" aria-hidden="true"><path d="M1 5 H14 V1 L21 6 L14 11 V7 H1 Z" fill="currentColor"/></svg>'));
      els.barre = h("header", { class: "barre-haute", role: "banner" }, h("div", { class: "bt-grp" }, els.prec, els.suiv), recherche(),
        h("div", { class: "identite" }, els.titre, els.sous), h("div", { class: "date", title: D.calendrier.infobulleMatch }, els.jour, els.heure), els.cont);
      els.onglets = h("div", { class: "sous-onglets", role: "tablist", "aria-label": "Sous-onglets de l'écran", on: { keydown: function (e) {
        var b = Array.prototype.slice.call(els.onglets.querySelectorAll("button:not([disabled])")), i = b.indexOf(document.activeElement);
        if (i < 0) return; var n = e.key === "ArrowRight" ? i + 1 : e.key === "ArrowLeft" ? i - 1 : e.key === "Home" ? 0 : e.key === "End" ? b.length - 1 : null;
        if (n === null) return; e.preventDefault(); b[(n + b.length) % b.length].focus(); b[(n + b.length) % b.length].click();
      } } });
      els.objet = h("main", { id: "objet", tabindex: "-1" });
      racine.appendChild(h("div", { id: "cadre" }, els.menu, h("div", { class: "cadre-droite" }, els.barre, els.onglets, els.objet)));
      document.addEventListener("click", function (e) { if (!els.rech.parentNode.contains(e.target)) { els.rechListe.hidden = true; } });
    },
    focusRecherche: function () { els.rech.focus(); els.rech.select(); },
    /* Chaque écran déclare ses sous-onglets ; `cb(id)` est appelé quand on en choisit un. liste = [{id, mot, compteur, off}] */
    sousOnglets: function (liste, actifId, cb) {
      tabsListe = liste || []; tabsActif = actifId; tabsCb = cb || null; JG.systeme.dessinerOnglets();
    },
    dessinerOnglets: function () {
      JG.u.vider(els.onglets); els.onglets.hidden = !tabsListe.length;
      tabsListe.forEach(function (o, i) {
        var sel = o.id === tabsActif;
        els.onglets.appendChild(h("button", { type: "button", role: "tab", class: "sous-onglet", "aria-selected": String(sel), tabindex: sel ? "0" : "-1", disabled: o.off, "data-onglet": o.id, "aria-keyshortcuts": "Alt+" + (i + 1), title: o.off ? "Pas encore dessiné" : "Alt+" + (i + 1),
          on: { click: function () { tabsActif = o.id; JG.systeme.dessinerOnglets(); if (tabsCb) tabsCb(o.id); } } }, o.mot + (o.compteur !== undefined && o.compteur !== null ? " (" + o.compteur + ")" : "")));
      });
    },
    ongletSuivant: function (d) {
      var ok = tabsListe.filter(function (o) { return !o.off; }); if (ok.length < 2) return false;
      var i = ok.map(function (o) { return o.id; }).indexOf(tabsActif), n = ok[(i + d + ok.length) % ok.length];
      tabsActif = n.id; JG.systeme.dessinerOnglets(); if (tabsCb) tabsCb(n.id); return true;
    },
    ongletNumero: function (k) {
      var o = tabsListe[k]; if (!o || o.off) return false; tabsActif = o.id; JG.systeme.dessinerOnglets(); if (tabsCb) tabsCb(o.id); return true;
    },
    onglet: function () { return tabsActif; },
    maj: function () {
      var E = JG.etat, t = JG.temps, nl = t.nonLus(), ec = JG.ecranCourant;
      var actifId = /^(causerie|banc)$/.test(E.ecran) ? "match" : E.ecran;
      Array.prototype.forEach.call(els.menu.querySelectorAll("[data-nav]"), function (b) {
        var id = b.getAttribute("data-nav"), x = JG.entrees.filter(function (e) { return e.id === id; })[0];
        if (id === actifId) b.setAttribute("aria-current", "page"); else b.removeAttribute("aria-current");
        var on = actif(x); b.setAttribute("aria-disabled", String(!on)); if (id === "match") b.title = on ? "Match (touche 6)" : "Disponible la veille et le jour du match";
      });
      var c = els.menu.querySelector(".menu-compteur"); JG.u.vider(c);
      if (nl > 0) c.appendChild(h("span", { class: "pastille-info", "aria-label": nl + " messages non lus" }, String(nl)));
      els.menu.querySelector(".menu-club-nom").textContent = JG.theme.courant.club.nom;
      var ecus = els.menu.querySelector(".ecusson"); if (ecus) ecus.parentNode.replaceChild(JG.ecusson(30), ecus);
      els.titre.textContent = JG.u.typo(ec && ec.titre ? ec.titre : "");
      els.sous.textContent = JG.u.typo(ec && ec.sousTitre ? ec.sousTitre() : "");
      els.jour.textContent = JG.u.typo(t.jourCourant().barre);
      var m = t.meteo();
      els.heure.textContent = JG.u.typo((E.moment === "matin" ? "10:00" : "15:00") + " · " + m.mot.toLowerCase() + " " + (m.temp < 0 ? "−" + Math.abs(m.temp) : m.temp) + "°");
      var lib = t.libelleContinuer(), bloque = /^Décider/.test(lib);
      els.cont.querySelector(".cont-mot").textContent = JG.u.typo(lib);
      // Tant qu'une décision attend, Continuer n'avance pas : il amène à la décision et le dit.
      els.cont.setAttribute("aria-disabled", String(bloque));
      els.cont.setAttribute("aria-label", lib + (bloque ? " : une décision attend votre réponse avant d'avancer" : ""));
      els.prec.disabled = JG.nav.i <= 0; els.suiv.disabled = JG.nav.i >= JG.nav.pile.length - 1;
      var r = document.documentElement;
      r.setAttribute("data-moment", t.momentAttr()); r.setAttribute("data-meteo", m.etat); r.setAttribute("data-resultat", E.resultat);
    }
  };

  /* « Continuer » : avance la journée, ouvre la décision qui bloque, ou fait suivre le jour de match. */
  JG.avancer = function () {
    var E = JG.etat, t = JG.temps;
    if (E.ecran === "banc") { JG.ecrans.banc.continuer(); return; }
    if (E.ecran === "causerie") { E.phase = "banc"; JG.aller("banc"); return; }
    var dec = t.decisions();
    if (dec.length) {
      E.selectionMsg = dec[0].id; E.onglet = "decisions";
      JG.aller("messages", { reinit: true });
      JG.toast("Une décision attend votre réponse avant d'avancer.");
      return;
    }
    if (t.estJourMatch() && E.moment === "apres-midi") { E.phase = "vestiaire"; JG.aller("causerie"); return; }
    if (E.moment === "matin") { E.moment = "apres-midi"; }
    else if (E.jour < D.calendrier.jours.length - 1) { E.jour++; E.moment = "matin"; }
    else { JG.toast("Fin de la période couverte : pas de jour suivant pour l'instant."); return; }
    var m = t.meteo(), j = t.jourCourant();
    JG.toast(j.long.replace(" 2026", "") + ", " + t.libelleMoment().toLowerCase() + " : " + m.mot + " " + m.temp + "°.");
    JG.bus.emettre("etat");
    if (JG.ecranCourant && JG.ecranCourant.jourChange) JG.ecranCourant.jourChange();
  };
})();

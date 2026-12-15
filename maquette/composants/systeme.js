/* Couche SYSTÈME : barre de 48 px identique partout (navigation par lieux, date, moment, météo, messages non lus, Continuer).
   Seule partie franchement « interface ». Ne reçoit jamais la teinte d'ambiance. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var els = {};

  function boutonNav(x) {
    var b = h("button", { type: "button", "data-nav": x.id, "aria-keyshortcuts": x.touche, title: x.mot + " — " + x.lieu + (x.touche ? " (touche " + x.touche + ")" : ""),
        on: { click: function () { if (JG.etat.ecran !== x.id && !(x.id === "match" && /causerie|banc/.test(JG.etat.ecran))) JG.aller(x.id); } } },
      h("span", { class: "mot" }, x.mot, x.id === "messages" ? h("span", { class: "sys-compteur" }) : null, x.touche ? h("kbd", null, x.touche) : null),
      h("span", { class: "lieu" }, x.lieu));
    return h("li", null, b);
  }

  JG.systeme = {
    monter: function (racine) {
      els.nav = h("ul", { class: "sys-nav" }, JG.entrees.map(boutonNav));
      var plusBtn = h("button", { type: "button", "aria-haspopup": "true", "aria-expanded": "false", class: "sys-plus-btn", on: { click: function () { JG.systeme.menuPlus(); } } },
        h("span", { class: "mot" }, "Plus ▾"), h("span", { class: "lieu" }, "Autres lieux"));
      els.menu = h("div", { class: "sys-menu", hidden: true, role: "menu" }, JG.entreesPlus.map(function (x) {
        return h("button", { type: "button", role: "menuitem", on: { click: function () { JG.systeme.menuPlus(false); JG.aller(x.id); } } }, x.mot + " ", h("small", null, "· " + x.lieu));
      }));
      els.plus = h("li", { class: "sys-plus" }, plusBtn, els.menu); els.plusBtn = plusBtn;
      els.nav.appendChild(els.plus);
      els.ecusson = h("button", { type: "button", class: "sys-ecusson", title: "Plan du club (touche P)", "aria-label": "Plan du club", on: { click: function () { JG.plan.basculer(); } } }, JG.ecusson(26));
      els.jour = h("span", { class: "jour" }); els.m1 = h("span", null, "Matin"); els.m2 = h("span", null, "Après-midi");
      els.meteo = h("span", { class: "sys-meteo" });
      els.cont = h("button", { type: "button", class: "sys-continuer", "aria-keyshortcuts": "Space", on: { click: function () { JG.avancer(); } } });
      els.date = h("div", { class: "sys-date", title: D.calendrier.infobulleMatch }, els.jour, h("span", { class: "sys-moments", "aria-label": "Moment de la journée" }, els.m1, els.m2));
      var droite = h("div", { class: "sys-droite" }, els.date, els.meteo, els.cont);
      var barre = h("header", { class: "systeme", role: "banner" }, els.ecusson, h("nav", { "aria-label": "Lieux du club", style: { display: "flex" } }, els.nav), droite);
      racine.appendChild(barre);
      document.addEventListener("click", function (e) { if (!els.plus.contains(e.target)) JG.systeme.menuPlus(false); });
    },
    menuPlus: function (ouvrir) {
      var o = typeof ouvrir === "boolean" ? ouvrir : els.menu.hidden;
      els.menu.hidden = !o; els.plusBtn.setAttribute("aria-expanded", String(o));
      if (o) els.menu.querySelector("button").focus();
    },
    maj: function () {
      var E = JG.etat, t = JG.temps, nl = t.nonLus();
      // lieu actif ; l'entrée du lieu où l'on est n'est pas cliquable de plus
      var actifId = /^(causerie|banc)$/.test(E.ecran) ? "match" : E.ecran;
      Array.prototype.forEach.call(els.nav.querySelectorAll("[data-nav]"), function (b) {
        var id = b.getAttribute("data-nav"), actif = id === actifId;
        if (actif) b.setAttribute("aria-current", "page"); else b.removeAttribute("aria-current");
        if (id === "match") b.parentNode.hidden = !(t.estJourMatch() || t.veille() || /causerie|banc/.test(E.ecran));
      });
      els.plusBtn.removeAttribute("aria-current");
      if (JG.entreesPlus.some(function (x) { return x.id === E.ecran; })) els.plusBtn.setAttribute("aria-current", "page");
      var c = els.nav.querySelector(".sys-compteur"); JG.u.vider(c);
      if (nl > 0) { c.appendChild(h("span", { class: "sys-disque", "aria-label": nl + " messages non lus" }, String(nl))); }
      else c.appendChild(h("span", { class: "sys-zero" }, "(0)"));
      els.jour.textContent = JG.u.typo(t.jourCourant().barre);
      els.m1.removeAttribute("aria-current"); els.m2.removeAttribute("aria-current");
      (E.moment === "matin" ? els.m1 : els.m2).setAttribute("aria-current", "true");
      var m = t.meteo(); JG.u.vider(els.meteo);
      els.meteo.appendChild(JG.iconeMeteo(m.etat)); els.meteo.appendChild(document.createTextNode(JG.u.typo(m.mot + " " + (m.temp < 0 ? "−" + Math.abs(m.temp) : m.temp) + "°")));
      var lib = t.libelleContinuer(); els.cont.textContent = JG.u.typo(lib);
      // Tant qu'une décision attend, Continuer n'avance pas : il est grisé et ne fait qu'amener à la décision.
      els.cont.setAttribute("aria-disabled", String(/^Décider/.test(lib)));
      els.cont.setAttribute("aria-label", lib + (/^Décider/.test(lib) ? " : une décision attend votre réponse avant d'avancer" : ""));
      // attributs d'ambiance sur <html> : ne touchent que le décor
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
      E.selectionMsg = dec[0].id; E.onglet = "boite";
      JG.aller("messages");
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

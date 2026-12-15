/* Outils communs : création d'éléments, typographie française, bus d'événements.
   Aucun framework : scripts classiques, espace de noms global JG (marche en file://). */
(function () {
  var JG = window.JG = window.JG || {};
  JG.donnees = JG.donnees || {}; JG.ecrans = JG.ecrans || {}; JG.u = {};

  /* Typographie : espaces insécables avant : ; ? ! », après «, séparateur de milliers, devant €. */
  JG.u.typo = function (s) {
    return String(s)
      .replace(/«\s/g, "« ").replace(/\s»/g, " »")
      .replace(/ ([;?!])/g, " $1").replace(/ :/g, " :")
      .replace(/(\d) (?=\d{3}(?!\d))/g, "$1 ").replace(/ €/g, " €");
  };

  /* h("div", {class:"x", on:{click:f}, "aria-label":"…"}, enfants…) */
  JG.u.h = function (tag, attrs) {
    var el = document.createElement(tag);
    if (attrs) for (var k in attrs) {
      var v = attrs[k];
      if (v === null || v === undefined || v === false) continue;
      if (k === "class") el.className = v;
      else if (k === "on") for (var ev in v) el.addEventListener(ev, v[ev]);
      else if (k === "style" && typeof v === "object") for (var p in v) el.style.setProperty(p, v[p]);
      else if (k === "html") el.innerHTML = v;
      else if (v === true) el.setAttribute(k, "");
      else el.setAttribute(k, v);
    }
    for (var i = 2; i < arguments.length; i++) JG.u.ajouter(el, arguments[i]);
    return el;
  };
  JG.u.ajouter = function (el, c) {
    if (c === null || c === undefined || c === false) return;
    if (Array.isArray(c)) { c.forEach(function (x) { JG.u.ajouter(el, x); }); return; }
    if (c.nodeType) { el.appendChild(c); return; }
    el.appendChild(document.createTextNode(JG.u.typo(c)));
  };
  JG.u.html = function (str) { var t = document.createElement("template"); t.innerHTML = str.trim(); return t.content.firstChild; };
  JG.u.vider = function (el) { while (el.firstChild) el.removeChild(el.firstChild); return el; };
  /* Fourchette en mots : la donnée garde « entre 12 et 15 », l'écran n'affiche jamais le chiffre (aucune vérité affichée). */
  JG.u.fourchMots = function (f) {
    if (!f) return null;
    var n = String(f).match(/\d+/g); if (!n) return f;
    var mot = function (x) { x = +x; return x < 6 ? "faible" : x < 9 ? "limité" : x < 12 ? "correct" : x < 15 ? "bon" : x < 18 ? "très bon" : "excellent"; };
    var a = mot(n[0]), b = mot(n[n.length - 1]);
    return a === b ? "plutôt " + a : "entre " + a + " et " + b;
  };
  /* Cellule colorée d'un mot de niveau (remplace le chiffre 1 à 20) : la couleur suit le mot, jamais un nombre. */
  var NIV = { "faible": 1, "limité": 2, "correct": 3, "bon": 4, "très bon": 5, "excellent": 6 };
  JG.u.niveau = function (mot) {
    var m = String(mot || "").toLowerCase().match(/(très bon|excellent|faible|limité|correct|bon)/g);
    return m ? NIV[m[m.length - 1]] : 0;
  };
  JG.u.cellule = function (mot, fraicheur) {
    var n = JG.u.niveau(mot), c = h("span", { class: "cel cel-" + (n || 3) }, JG.u.cap(String(mot)));
    return fraicheur ? h("span", null, c, h("span", { class: "cel-fraicheur" }, fraicheur)) : c;
  };
  var h = JG.u.h;
  JG.u.cap = function (s) { return s.charAt(0).toUpperCase() + s.slice(1); };
  JG.u.reduit = function () {
    return document.documentElement.getAttribute("data-anim") === "off" || (window.matchMedia && matchMedia("(prefers-reduced-motion: reduce)").matches);
  };
  /* Générateur pseudo-aléatoire à graine : les tirages ne changent pas d'un affichage à l'autre. */
  JG.u.rng = function (graine) { var s = graine >>> 0 || 1; return function () { s = (s * 1664525 + 1013904223) >>> 0; return s / 4294967296; }; };
  JG.u.hash = function (str) { var h = 7; for (var i = 0; i < str.length; i++) h = (h * 31 + str.charCodeAt(i)) >>> 0; return h; };

  /* Bus d'événements minimal. */
  var ecouteurs = {};
  JG.bus = {
    sur: function (nom, f) { (ecouteurs[nom] = ecouteurs[nom] || []).push(f); },
    emettre: function (nom, d) { (ecouteurs[nom] || []).slice().forEach(function (f) { f(d); }); }
  };

  /* Erreurs : tout est consigné pour la vérification par script. */
  window.addEventListener("error", function (e) { (window.__erreurs = window.__erreurs || []).push(String(e.message)); });
})();

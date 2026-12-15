/* Signature (jamais d'avis sans nom), pastilles d'état (forme + mot + couleur, jamais la couleur seule),
   notifications, silhouette de joueur et écusson générique. */
(function () {
  var JG = window.JG, h = JG.u.h;
  /* Signature par initiales, infobulle avec le nom complet. cle = "mv" ou "M.V." */
  JG.signature = function (cle, opts) {
    opts = opts || {};
    var D = JG.donnees, k = D.staff[cle] ? cle : D.staffParInitiales[cle], p = D.staff[k];
    if (!p) return h("span", { class: "signe" }, cle);
    if (opts.complet) return h("span", { class: "signe signe-complet" }, "— " + p.nom + ", " + p.fonction);
    return h("abbr", { class: "signe", title: p.nom + ", " + p.fonction, tabindex: opts.focus ? 0 : null }, p.initiales);
  };
  JG.avis = function (texte, cle, opts) { return h("span", { class: "avis" }, texte + " ", JG.signature(cle, opts)); };

  /* Formes des états : carré (ok), triangle (alerte), croix dans carré (danger), losange (info). */
  var FORMES = {
    ok: '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><rect x="2.5" y="2.5" width="9" height="9" fill="currentColor"/></svg>',
    alerte: '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.6 L13 12.4 L1 12.4 Z" fill="currentColor"/></svg>',
    danger: '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><rect x="1.5" y="1.5" width="11" height="11" fill="none" stroke="currentColor" stroke-width="1.5"/><path d="M4.6 4.6 L9.4 9.4 M9.4 4.6 L4.6 9.4" stroke="currentColor" stroke-width="1.6"/></svg>',
    info: '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.4 L12.6 7 L7 12.6 L1.4 7 Z" fill="currentColor"/></svg>'
  };
  var GENRE = { "Blessé": "danger", "Suspendu": "danger", "À surveiller": "alerte", "Fatigué": "alerte", "Récidive possible": "alerte", "Décision": "info", "Nouveau": "info", "Apte": "ok", "Frais": "ok", "Fait": "ok" };
  JG.etiquette = function (mot, libelle, genre) {
    var g = genre || GENRE[mot] || "info";
    return h("span", { class: "etiq etiq-" + g }, JG.u.html(FORMES[g]), h("span", null, libelle || mot));
  };

  JG.toast = function (texte, cle) {
    var zone = document.querySelector(".toasts");
    var t = h("div", { class: "toast", role: "status" }, texte, cle ? [" ", h("em", null, "— " + (JG.donnees.staff[cle] ? JG.donnees.staff[cle].nom : cle))] : null);
    zone.appendChild(t);
    while (zone.children.length > 3) zone.removeChild(zone.firstChild);
    setTimeout(function () { if (t.parentNode) t.parentNode.removeChild(t); }, 4000);
  };
  JG.toastSigne = function (rep) { JG.toast("« " + rep.t + " »", JG.donnees.staffParInitiales[rep.s] || rep.s); };

  /* Pas de photo dans la maquette : un bloc neutre avec les initiales. Jamais un visage inventé. */
  JG.portrait = function (id, opts) {
    opts = opts || {}; var t = opts.taille || 64, D = JG.donnees, j = D.joueur(id), s = D.recrutement.suivi.filter(function (x) { return x.id === id; })[0];
    var nom = (j || s || { nom: id }).nom, ini = nom.split(" ").map(function (x) { return x.charAt(0); }).join("").slice(0, 2);
    return h("span", { class: "portrait", role: "img", "aria-label": "Portrait non disponible", style: { width: t + "px", height: Math.round(t * 1.2) + "px", "font-size": Math.round(t / 3) + "px" } }, ini);
  };
  /* Écusson générique aux couleurs du thème (pas de vrai écusson). */
  JG.ecusson = function (taille) {
    var t = taille || 30, ini = (JG.theme && JG.theme.courant ? JG.theme.courant.club.nom : "US").replace(/^(US|FC|AS|Stade|Olympique) /, "").charAt(0);
    return JG.u.html('<svg class="ecusson" viewBox="0 0 32 36" width="' + t + '" height="' + Math.round(t * 1.12) + '" aria-hidden="true" focusable="false"><path d="M3 3 L29 3 L29 19 C29 26 22 30.5 16 33 C10 30.5 3 26 3 19 Z" fill="var(--c-bandeau)" stroke="var(--c-accent)" stroke-width="2"/><text x="16" y="22" text-anchor="middle" font-size="16" font-weight="700" fill="var(--texte)" font-family="Inter, sans-serif">' + ini + '</text></svg>');
  };
  /* Rien d'autre à dessiner : on garde seulement ces trois noms pour les écrans qui les appellent encore. */
  JG.grain = function () {}; JG.defsGlobales = function () {};
})();

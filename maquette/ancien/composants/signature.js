/* Signature (jamais d'avis sans nom) et étiquette d'alerte (jamais de couleur seule : forme + mot). */
(function () {
  var JG = window.JG, h = JG.u.h;
  /* Signature par initiales, infobulle avec le nom complet. cle = "mv" ou "M.V." */
  JG.signature = function (cle, opts) {
    opts = opts || {};
    var D = JG.donnees, k = D.staff[cle] ? cle : D.staffParInitiales[cle], p = D.staff[k];
    if (!p) return h("span", { class: "signe" }, cle);
    if (opts.complet) return h("span", { class: "signe signe-main" }, "— " + p.nom + ", " + p.fonction);
    return h("abbr", { class: "signe", title: p.nom + ", " + p.fonction, tabindex: opts.focus ? 0 : null }, p.initiales);
  };
  /* Avis signé : « texte » — M.V. */
  JG.avis = function (texte, cle, opts) {
    return h("span", { class: "avis" }, texte + " ", JG.signature(cle, opts));
  };
  var FORMES = {
    "Blessé": '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.4 L13 12.4 L1.2 12.2 Z" fill="currentColor"/></svg>',
    "À surveiller": '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><path d="M7 1.8 L12.6 12 L1.6 11.8 Z" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"/></svg>',
    "Fatigué": '<svg viewBox="0 0 14 14" width="14" height="14" aria-hidden="true"><rect x="2.2" y="2.4" width="9.4" height="9.2" fill="currentColor"/></svg>',
    "Décision": '', "allégé": ''
  };
  JG.etiquette = function (mot, libelle) {
    var f = FORMES[mot];
    var el = h("span", { class: "etiq etiq-" + mot.toLowerCase().replace(/[^a-z]/g, "") });
    if (f) el.appendChild(JG.u.html(f));
    el.appendChild(document.createTextNode(libelle || mot));
    return el;
  };
  JG.tampon = function (texte, classe) { return h("span", { class: "tampon " + (classe || ""), "aria-hidden": "true" }, texte); };
  JG.ruban = function (classe) { return h("span", { class: "ruban " + (classe || ""), "aria-hidden": "true" }); };
  JG.tache = function (classe) {
    return JG.u.html('<svg class="tache ' + (classe || "") + '" viewBox="0 0 120 110" aria-hidden="true"><path d="M26 54 C22 28 52 10 78 18 C104 26 112 58 96 80 C80 100 40 100 28 76 C24 68 26 60 26 54 Z" fill="#6B4A2B" fill-opacity=".08" stroke="#6B4A2B" stroke-opacity=".32" stroke-width="3"/><path d="M34 56 C32 36 54 24 74 30 C94 36 100 58 88 74 C76 88 46 88 38 72" fill="none" stroke="#6B4A2B" stroke-opacity=".22" stroke-width="2"/></svg>');
  };
  JG.toast = function (texte, cle) {
    var zone = document.querySelector(".toasts");
    var t = h("div", { class: "toast", role: "status" }, texte, cle ? [" ", h("em", null, "— " + (JG.donnees.staff[cle] ? JG.donnees.staff[cle].nom : cle))] : null);
    zone.appendChild(t);
    while (zone.children.length > 3) zone.removeChild(zone.firstChild);
    setTimeout(function () { if (t.parentNode) t.parentNode.removeChild(t); }, 4000);
  };
  /* Toast avec phrase signée « Phrase. — Marc Valiot » (signature en toutes lettres). */
  JG.toastSigne = function (rep) { JG.toast("« " + rep.t + " »", JG.donnees.staffParInitiales[rep.s] || rep.s); };
})();

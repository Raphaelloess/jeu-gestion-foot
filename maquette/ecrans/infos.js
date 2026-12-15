/* Infos du club : identité, faits en mots, stade, classement, histoire, joueurs importants. Aucune étoile, aucune réputation chiffrée. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, C = D.club;
  var STADE = '<svg class="stade-svg" viewBox="0 0 200 110" role="img" aria-label="Schéma du stade : tribunes autour de la pelouse"><rect x="4" y="4" width="192" height="102" fill="#262C36"/><rect x="26" y="22" width="148" height="66" fill="#1D3B2C" stroke="#5E8A72"/><path d="M100 22 V88" stroke="#5E8A72"/><circle cx="100" cy="55" r="12" fill="none" stroke="#5E8A72"/><rect x="26" y="38" width="20" height="34" fill="none" stroke="#5E8A72"/><rect x="154" y="38" width="20" height="34" fill="none" stroke="#5E8A72"/><g fill="#3A4452"><rect x="26" y="8" width="148" height="10"/><rect x="26" y="92" width="148" height="10"/><rect x="8" y="22" width="14" height="66"/><rect x="178" y="22" width="14" height="66"/></g></svg>';
  function dl(paires) { return h("dl", { class: "faits" }, paires.map(function (x) { return h("div", null, h("dt", null, x[0]), h("dd", null, x[1])); })); }
  function haut() {
    var id = JG.panneau({ id: "ecu", titre: "Club" }); id.corps.classList.add("grand-ecusson"); id.corps.appendChild(JG.ecusson(110));
    var faits = JG.panneau({ id: "faits", titre: "Profil" });
    faits.corps.appendChild(dl([["Pays", C.pays], ["Division", C.division], ["Couleurs", C.couleurs], ["Classement", "3e sur 9 affichés"], ["Forme récente", "Trois défaites sur cinq"], ["Stade", C.stade],
      ["Présidente", C.presidente], ["Entraîneur", C.manager], ["Statut du club", "Semi-professionnel, formateur"], ["Installations", "Correctes"], ["Formation des jeunes", "Bonne"], ["Pelouse", "À surveiller"]]));
    var m = JG.panneau({ id: "maillots", titre: "Tenues" });
    var maillot = function (fond, bord, lib) { return h("figure", { style: { textAlign: "center" } }, JG.u.html('<svg viewBox="0 0 60 60" width="84" height="84" role="img" aria-label="Tenue ' + lib + '"><path d="M18 6 L24 4 C27 9 33 9 36 4 L42 6 L56 16 L50 26 L44 22 V56 H16 V22 L10 26 L4 16 Z" fill="' + fond + '" stroke="' + bord + '" stroke-width="2"/></svg>'), h("figcaption", { class: "petit" }, lib)); };
    m.corps.appendChild(h("div", { class: "maillots" }, maillot("#7B1E3A", "#E9D8A6", "Domicile"), maillot("#E9D8A6", "#7B1E3A", "Extérieur"), maillot("#2B3340", "#B4BCC8", "Troisième")));
    return h("div", { class: "club-haut" }, id, faits, m);
  }
  function bas() {
    var st = JG.panneau({ id: "stade", titre: "Stade" }); st.corps.appendChild(JG.u.html(STADE)); st.corps.appendChild(h("p", { class: "mot-cle" }, C.stade));
    st.corps.appendChild(h("div", { class: "stade-faits" }, h("div", null, h("span", { class: "maj" }, "Capacité"), h("strong", null, C.capacite)), h("div", null, h("span", { class: "maj" }, "Surface"), h("strong", null, "Naturelle")), h("div", null, h("span", { class: "maj" }, "Pelouse"), h("strong", null, C.pelouse.mot))));
    var hi = JG.panneau({ id: "histoire", titre: "Histoire" }); hi.corps.appendChild(h("p", null, C.histoire));
    var jx = JG.panneau({ id: "cles", titre: "Joueurs importants" }), cap = D.joueur("colombet"), jeune = D.joueur("roquelaure"), esp = D.joueur("pradier");
    var ligne = function (role, j) { return h("li", null, h("div", null, h("span", { class: "cap" }, role), h("p", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom)), h("p", { class: "petit" }, j.poste + " · " + j.age + " ans")), JG.signature(j.avis.signe)); };
    jx.corps.appendChild(h("ul", { class: "liste-zebre", style: { display: "block" } }, ligne("Capitaine", cap), ligne("Jeune à suivre", jeune), ligne("Espoir", esp)));
    return h("div", { class: "club-bas" }, st, hi, jx);
  }
  JG.ecrans.infos = {
    titre: "Infos du club",
    sousTitre: function () { return C.nom + " · " + C.division; },
    monter: function (c) {
      c.appendChild(h("div", { style: { height: "100%", minHeight: "0", overflow: "auto" } }, haut(), bas()));
      var o = ["Profil", "Général", "Actualités", "Installations", "Affiliés", "Historique"];
      JG.systeme.sousOnglets(o.map(function (x, i) { return { id: x, mot: x, off: i > 0 }; }), o[0], function () {});
    }
  };
})();

/* Accueil : prochain match, nouvelles de l'équipe, classement, forme, santé, messages récents.
   Tout est lu dans donnees/ ; aucune règle, aucun chiffre de niveau. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  function ecuAdv(ini) {
    return JG.u.html('<svg class="ecu-adv" viewBox="0 0 32 36" aria-hidden="true"><path d="M3 3 L29 3 L29 19 C29 26 22 30.5 16 33 C10 30.5 3 26 3 19 Z" fill="#3A4452" stroke="#C9D1DC" stroke-width="2"/><text x="16" y="22" text-anchor="middle" font-size="16" font-weight="700" fill="#EEF1F5" font-family="Inter, sans-serif">' + ini + '</text></svg>');
  }
  function lien(texte, ecran, params) { return h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.aller(ecran, params); } } }, texte); }
  function bandeauMatch() {
    var cl = D.club.prochain, m = JG.temps.meteo();
    var p = JG.panneau({ id: "prochain", titre: "Prochain match" }); p.classList.add("bandeau");
    p.corps.classList.add("sans-marge");
    p.corps.appendChild(h("div", { class: "match-pro" },
      h("div", null, JG.ecusson(56), h("p", null, D.club.nom)),
      h("div", { class: "mp-centre" }, h("span", { class: "cap" }, cl.jour + ", " + cl.heure), h("p", { class: "mp-nom" }, D.club.nom + " – " + cl.adversaire),
        h("p", { class: "petit" }, "Division 2, journée " + cl.journee + " · " + cl.lieu), h("p", null, D.club.stade + " · " + m.mot.toLowerCase() + ", " + m.temp + "°"),
        h("p", { class: "petit" }, "Entraîneur : " + D.club.manager)),
      h("div", null, ecuAdv("V"), h("p", null, cl.adversaire))));
    return p;
  }
  function nouvelles() {
    var p = JG.panneau({ id: "nouvelles", titre: "Nouvelles de l'équipe" }), bl = D.joueurs.filter(function (j) { return j.etiquettes.length || j.statut === "Prêté"; });
    p.corps.appendChild(h("ul", { class: "nouv" }, bl.slice(0, 5).map(function (j) {
      var mot = j.statut === "Prêté" ? "Prêté" : j.etiquettes[0];
      return h("li", null, h("span", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { JG.fiche.ouvrir(j.id); } } }, j.nom), " : " + (j.condition.detail || j.condition.mot.toLowerCase())), JG.etiquette(mot));
    })));
    return p;
  }
  function matchs() {
    var p = JG.panneau({ id: "rencontres", titre: "Rencontres", ouvrir: function () { JG.aller("calendrier"); } }), r = D.calendrier.rencontres, i = r.map(function (x) { return !!x.prochain; }).indexOf(true);
    p.corps.appendChild(h("ul", { class: "rencs" }, r.slice(i, i + 6).map(function (x) { return h("li", null, h("span", { class: "petit" }, x.date.replace(/^\S+ /, "")), h("span", { class: "petit" }, x.lieu === "dom." ? "D" : "E"), h("span", null, x.adv.replace(/ \(.*/, "")), h("span", { class: "petit" }, x.res)); })));
    return p;
  }
  function classement() {
    var p = JG.panneau({ id: "classement", titre: "Classement", classeCorps: "sans-marge mini-class", ouvrir: function () { JG.aller("competitions"); } }), c = D.club.classement;
    p.classList.add("plein");
    var t = h("table", { class: "tableau", "aria-label": "Classement de Division 2 (extrait)" }, h("thead", null, h("tr", null, h("th", { scope: "col", style: { width: "44px" } }, h("span", { class: "maj", style: { padding: "0 6px" } }, "Pos")), h("th", { scope: "col" }, h("span", { class: "maj", style: { padding: "0 6px" } }, "Équipe")), h("th", { scope: "col", class: "num", style: { width: "56px" } }, h("span", { class: "maj", style: { padding: "0 6px" } }, "Pts")))),
      h("tbody", null, c.map(function (x, i) { return h("tr", { class: (x[0] === D.club.nom ? "nous " : "") + (i < 2 ? "haut" : i >= c.length - 2 ? "bas" : "") }, h("td", null, String(i + 1)), h("td", null, x[0]), h("td", { class: "num" }, String(x[1]))); })));
    p.corps.appendChild(t); p.corps.appendChild(h("p", { class: "note-bas" }, "Extrait : les 9 premiers de Division 2."));
    return p;
  }
  function forme() {
    var p = JG.panneau({ id: "forme", titre: "Forme de l'équipe" }), res = D.calendrier.rencontres.slice(0, 5);
    p.corps.appendChild(h("div", { class: "blocs" },
      h("p", { class: "petit" }, "Cinq derniers matchs, du plus ancien au plus récent."),
      h("ul", { class: "frise" }, D.club.serie.map(function (r, i) { return h("li", { title: res[i].date + " " + res[i].adv + " " + res[i].res }, h("span", { class: "pastille-res r" + r }, r), h("span", { class: "frise-m" }, res[i].adv.split(" ")[0])); })),
      h("p", null, "Trois défaites en cinq matchs, dont les deux derniers.")));
    return p;
  }
  function sante() {
    var p = JG.panneau({ id: "sante", titre: "Santé de l'effectif", ouvrir: function () { JG.aller("medical"); } }), J = D.joueurs;
    var n = function (mot) { return J.filter(function (j) { return j.etiquettes.indexOf(mot) >= 0; }).length; };
    p.corps.appendChild(h("div", { class: "blocs" }, h("div", { class: "bloc-stat" }, h("div", null, h("span", { class: "maj" }, "Blessés"), h("strong", null, String(n("Blessé")))), h("div", null, h("span", { class: "maj" }, "À surveiller"), h("strong", null, String(n("À surveiller") + n("Fatigué"))))),
      h("p", { class: "petit" }, "Fatigués ou à ménager : "), h("ul", { class: "liste-zebre" }, J.filter(function (j) { return j.etiquettes.indexOf("Fatigué") >= 0 || j.etiquettes.indexOf("À surveiller") >= 0; }).map(function (j) { return h("li", null, h("span", null, j.nom), JG.signature(j.condition.signe)); }))));
    return p;
  }
  function messages() {
    var p = JG.panneau({ id: "recents", titre: "Boîte de réception", classeCorps: "sans-marge", ouvrir: function () { JG.aller("messages"); } });
    p.corps.appendChild(h("div", null, D.messages.slice(0, 7).map(function (m) {
      var s = JG.etat.msgs[m.id];
      return h("div", { class: "msg-ligne" + (s.lu ? "" : " nonlu") }, h("button", { type: "button", class: "msg-obj", on: { click: function () { JG.etat.selectionMsg = m.id; JG.aller("messages", { reinit: true }); } } }, m.objet), h("span", { class: "petit" }, m.jour));
    })));
    return p;
  }
  function entrainement() {
    var p = JG.panneau({ id: "entr", titre: "Entraînement", ouvrir: function () { JG.aller("entrainement"); } }), j = JG.temps.jourCourant(), s = JG.etat.seances[j.id] || [], T = D.entrainement.themes;
    var nom = function (x) { var t = T.filter(function (y) { return y.id === x.theme; })[0]; return x.libelle || (t ? t.nom : "—"); };
    p.corps.appendChild(h("div", { class: "blocs" }, h("p", { class: "cap" }, j.long.replace(/ 2026$/, "")),
      h("ul", { class: "liste-zebre" }, s.map(function (x, i) { return h("li", null, h("span", null, i ? "Après-midi" : "Matin"), h("strong", null, x && x.match ? "Match" : x ? nom(x) + (x.int ? ", " + x.int : "") : (j.match ? "Jour de match" : "Pas de séance"))); })),
      h("p", { class: "petit" }, "Conseil du staff : travailler les " + D.entrainement.familleConseillee.nom + " ", JG.signature(D.entrainement.familleConseillee.signe))));
    return p;
  }
  JG.ecrans.accueil = {
    titre: "Accueil",
    sousTitre: function () { return D.club.manager + " · " + D.club.nom; },
    monter: function (c) {
      var g = h("div", { class: "acc" });
      g.appendChild(h("div", { class: "acc-haut" }, bandeauMatch(), nouvelles(), matchs()));
      g.appendChild(h("div", { class: "acc-bas" }, classement(), h("div", { class: "grille-v", style: { display: "grid", gap: "8px", gridTemplateRows: "auto minmax(0,1fr)", minHeight: "0" } }, forme(), sante()), messages(), entrainement()));
      c.appendChild(g);
      JG.systeme.sousOnglets([{ id: "accueil", mot: "Accueil" }, { id: "profil", mot: "Mon profil", off: true }, { id: "objectifs", mot: "Objectifs", off: true }, { id: "relations", mot: "Relations", off: true }, { id: "carnet", mot: "Carnet", off: true }], "accueil", function () {});
    },
    jourChange: function () { JG.aller("accueil", { reinit: true }); }
  };
})();

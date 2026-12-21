/* Écran 01 : Vue d'ensemble. Contenu : conception/maquettes-ecrans/v7/contenu-3-ecrans.md. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var ONGLETS = ["Accueil", "Mon profil", "Mon contrat", "Promesses", "Relations", "Historique"], actif = "Accueil";
  var MOIS = { "janv.": "01", "déc.": "12", "nov.": "11", "févr.": "02" };

  function prochainMatch() {
    var c = D.club, p = c.prochain, cal = D.calendrier, j = cal.jours.filter(function (x) { return x.id === p.jourId; })[0];
    var m = D.meteo.jours[p.jourId], mot = function (e) { return D.meteo.etats[e].mot.toLowerCase(); };
    var meteo = JG.u.cap(mot(m[0][0])) + " le matin, " + mot(m[1][0]) + " l'après-midi, " + m[1][1] + " °C";
    var info = function (ic, t) { return h("span", null, JG.ic(ic, 22), t); };
    return h("section", { class: "pan a-match", "aria-label": "Prochain match" },
      h("div", { class: "lbl" }, "Prochain match"), h("div", { class: "lbl-sub" }, c.division + ", " + p.journee + "e journée"),
      h("div", { class: "affiche" },
        h("div", { class: "equipe" }, JG.ecusson(c.nom, 88), h("div", { class: "equipe-nom" }, c.nom)),
        h("div", { class: "vs" }, "VS"),
        h("div", { class: "equipe ext" }, JG.ecusson(p.adversaire, 88), h("div", { class: "equipe-nom" }, p.adversaire))),
      h("div", { class: "infos-match" }, info("stade", c.stade + " (à domicile)"), h("i"), info("calendrier", j.barre.replace(/^(\S+) (\d+ \S+) (\d+)$/, "$1 $2 $3")), h("i"), info("horloge", p.heure24), h("i"), info("nuage", meteo)));
  }
  /* « Sam. 26 déc. » -> « 26/12 » : lecture du calendrier, aucune date recopiée. */
  function ddmm(s) { var m = s.match(/(\d+) (\S+)$/); return m[1].replace(/^(\d)$/, "0$1") + "/" + MOIS[m[2]]; }
  function prochains() {
    var r = D.calendrier.rencontres.filter(function (x) { return /h$/.test(x.res); }).slice(0, 5);
    var corps = h("tbody");
    r.forEach(function (x, i) {
      var adv = x.adv.replace(/ \(journée \d+\)/, "");
      corps.appendChild(h("tr", { class: i === 0 ? "sel" : "" }, h("td", null, ddmm(x.date)), h("td", { class: "centre" }, x.lieu === "dom." ? "D" : "E"),
        h("td", null, h("span", { class: "club-cell" }, JG.ecusson(adv, 22), "vs " + adv)), h("td", { class: "num" }, "D2")));
    });
    var t = h("table", null, h("thead", { class: "sr" }, h("tr", null, h("th", null, "Date"), h("th", null, "Domicile ou extérieur"), h("th", null, "Adversaire"), h("th", null, "Compétition"))), corps);
    return JG.pan("Prochains matchs", t, "a-proch", h("a", { class: "lien-ic a-droite", href: "#/bientot/calendrier", "aria-label": "Ouvrir le calendrier" }, JG.ic("chev", 22)));
  }
  function classement() {
    var c = D.club, corps = h("tbody");
    c.tableau.forEach(function (r, i) {
      var moi = r[0] === c.nom, d = r[5] > 0 ? "+" + r[5] : r[5] < 0 ? "\u2212" + (-r[5]) : "0";
      corps.appendChild(h("tr", { class: moi ? "sel" : "" }, h("td", null, String(i + 1)), h("td", null, h("span", { class: "club-cell" }, JG.ecusson(r[0], 22), moi ? h("b", null, r[0]) : r[0])),
        h("td", { class: "num" }, String(r[1])), h("td", { class: "num" }, String(r[2])), h("td", { class: "num" }, String(r[3])), h("td", { class: "num" }, String(r[4])), h("td", { class: "num" }, d), h("td", { class: "num" }, h("b", null, String(r[6])))));
    });
    var th = function (t, n) { return h("th", { class: n ? "num" : "", scope: "col" }, t); };
    var t = h("table", { "aria-label": "Classement " + c.division }, h("thead", null, h("tr", null, th("#"), th("Club"), th("J", 1), th("G", 1), th("N", 1), th("P", 1), th("Diff", 1), th("Pts", 1))), corps);
    return JG.pan("Classement", t, "a-clas", h("small", null, "\u2014 " + c.division));
  }
  function boite() {
    var ul = h("ul", { class: "msgs" });
    JG.nonLus().slice().sort(function (a, b) { return JG.heure(b.heure).localeCompare(JG.heure(a.heure)); }).forEach(function (m) {
      var s = D.staff[m.de];
      ul.appendChild(h("li", null, h("button", { class: "msg", on: { click: function () { location.hash = "#/bientot/boite"; } }, "aria-label": "Message non lu de " + s.court + " : " + m.objet },
        h("span", { class: "nonlu", title: "Non lu" }), h("span", { class: "corps" }, h("b", null, s.court), h("span", { class: "txt2" }, " \u2013 " + (s.role === "agent de R. Chauvet" ? s.role : s.role)), h("span", { class: "objet" }, m.objet)),
        h("span", { class: "h" }, JG.heure(m.heure)))));
    });
    return JG.pan("Boîte de réception", ul, "a-boite", h("small", null, "(" + JG.nonLus().length + ")"));
  }
  function situation() {
    var ul = h("ul", { class: "situ" });
    D.club.situation.forEach(function (l) { ul.appendChild(h("li", null, JG.ic(l.icone, 22), h("span", null, h("b", null, l.sujet), h("span", { class: "mot" }, l.mot), h("span", { class: "signe" }, "(" + l.signe + ")")))); });
    return JG.pan("Situation du club", ul);
  }
  function objectifs() {
    var ul = h("ul", { class: "objectifs" });
    D.club.objectifs.forEach(function (o) { ul.appendChild(h("li", null, h("span", { class: "case" + (o.atteint ? " coche" : ""), role: "img", "aria-label": o.atteint ? "Atteint" : "Pas encore atteint" }, o.atteint ? JG.ic("coche", 14) : null), o.texte)); });
    return JG.pan("Objectifs du conseil", ul);
  }
  function formePan() {
    var c = D.club, f = h("div", { class: "formes", role: "list" }), cal = D.calendrier.rencontres.slice(0, 5);
    c.serie.forEach(function (l, i) {
      var r = cal[i], sc = r.res.replace(/^\S+ /, "");
      var p = JG.pastilleForme(l); p.setAttribute("role", "img"); p.setAttribute("aria-label", { V: "Victoire", N: "Nul", D: "Défaite" }[l] + " " + sc + " contre " + r.adv + (r.lieu === "ext." ? " (extérieur)" : " (domicile)"));
      f.appendChild(h("div", { class: "forme-col", role: "listitem", title: r.date + " : " + r.adv + " " + r.res }, p, h("span", { class: "score" }, sc)));
    });
    return JG.pan("Forme", f, "", h("small", null, "(5 derniers matchs)"));
  }
  function cles() {
    var J = D.joueurs, age = (J.reduce(function (s, j) { return s + j.age; }, 0) / J.length).toFixed(1).replace(".", ",");
    var ind = J.filter(function (j) { return j.etiquettes.indexOf("Blessé") >= 0 || j.statut === "Blessé"; });
    var bm = 0, be = 0; D.calendrier.rencontres.slice(0, 5).forEach(function (r) { var m = r.res.match(/(\d+)\u2013(\d+)/); bm += +m[1]; be += +m[2]; });
    var l = function (ic, nom, v) { return h("div", { class: "l" }, JG.ic(ic, 20), h("span", { class: "l-nom" }, nom), h("span", { class: "v" }, v)); };
    return JG.pan("Informations clés", h("div", { class: "cles" },
      h("div", null, l("effectif", "Effectif", J.length + " joueurs"), l("staff", "Âge moyen", age + " ans"), l("plus", "Blessés / indisponibles", ind.length + " (" + ind.map(function (j) { return j.nom.split(" ").slice(1).join(" "); }).join(", ") + ")")),
      h("div", null, l("tactique", "Tactique principale", D.club.tactique || "À définir"), l("ballon", "Buts marqués (5 derniers matchs)", String(bm)), l("club", "Buts encaissés (5 derniers matchs)", String(be)))));
  }
  function contenuAutre(nom) { return h("div", { class: "bientot" }, h("section", { class: "pan" }, h("h2", { class: "pan-titre sans-filet" }, nom), h("p", null, "Cet onglet n'est pas encore maquetté."))); }

  JG.pages.accueil = function () {
    var racine = h("div", { style: { display: "contents" } });
    function dessiner(garderFocus) {
      JG.u.vider(racine);
      racine.appendChild(h("div", { class: "entete" }, h("h1", { class: "titre" }, "Vue d'ensemble")));
      racine.appendChild(JG.onglets(ONGLETS, actif, function (n, focus) { actif = n; dessiner(); var b = racine.querySelector('[aria-selected="true"]'); if (focus || true) b.focus(); }, "Sections de la vue d'ensemble"));
      if (actif !== "Accueil") { racine.appendChild(contenuAutre(actif)); return; }
      racine.appendChild(h("div", { class: "accueil" }, prochainMatch(), prochains(), classement(), boite(), h("div", { class: "a-droite" }, situation(), objectifs()), h("div", { class: "a-bas" }, formePan(), cles())));
    }
    actif = "Accueil"; dessiner();
    return racine;
  };
})();

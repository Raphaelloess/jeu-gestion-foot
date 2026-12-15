/* Navigation par lieux : géographie du club (donnees/lieux.js), transitions < 400 ms qui ne bloquent jamais. */
(function () {
  var JG = window.JG, D = JG.donnees, h = JG.u.h;
  JG.entrees = [
    { id: "messages", mot: "Messages", lieu: "Bureau", touche: "1" }, { id: "effectif", mot: "Effectif", lieu: "Vestiaire", touche: "2" },
    { id: "tactique", mot: "Tactique", lieu: "Salle vidéo", touche: "3" }, { id: "entrainement", mot: "Entraînement", lieu: "Terrain", touche: "4" },
    { id: "recrutement", mot: "Recrutement", lieu: "Cellule", touche: "5" }, { id: "match", mot: "Match", lieu: "Stade", touche: "6", seulementMatch: true }
  ];
  JG.entreesPlus = [
    { id: "actualites", mot: "Actualités", lieu: "Bureau" }, { id: "calendrier", mot: "Calendrier", lieu: "Bureau" },
    { id: "transferts", mot: "Transferts", lieu: "Présidence" }, { id: "finances", mot: "Finances", lieu: "Présidence" },
    { id: "infos", mot: "Infos club", lieu: "Présidence" }, { id: "medical", mot: "Centre médical", lieu: "Infirmerie" }
  ];
  var cartons = {};
  JG.entreesPlus.concat([{ id: "tactique", mot: "Tactique", lieu: "Salle vidéo" }]).forEach(function (x) { cartons[x.id] = x; });

  function noeudDe(ecran) { var d = D.lieux.ecranVersDecor[ecran]; return d ? D.lieux.decors[d].noeud : "bureau"; }
  /* Plus court chemin sur le plan (BFS) : renvoie la liste des arêtes [a, b, type, durée]. */
  function chemin(de, vers) {
    if (de === vers) return [];
    var A = D.lieux.plan.aretes, vus = {}, file = [[de, []]]; vus[de] = 1;
    while (file.length) {
      var cur = file.shift();
      for (var i = 0; i < A.length; i++) {
        var a = A[i], suiv = a[0] === cur[0] ? a[1] : a[1] === cur[0] ? a[0] : null;
        if (!suiv || vus[suiv]) continue;
        var p = cur[1].concat([{ de: cur[0], vers: suiv, type: a[2], ms: a[3] }]);
        if (suiv === vers) return p;
        vus[suiv] = 1; file.push([suiv, p]);
      }
    }
    return [];
  }
  JG.nav = { chemin: chemin, noeudDe: noeudDe, animation: null, historique: [] };

  /* Départ de l'animation selon le type de porte : on voit d'où l'on arrive. */
  function depart(seg) {
    var N = D.lieux.plan.noeuds, a = N[seg.de], b = N[seg.vers], dx = b.x - a.x, dy = b.y - a.y;
    if (seg.type === "sortir") return { t: "translateY(" + (dy > 0 ? 60 : -60) + "px)", o: .3 };
    if (seg.type === "tunnel") return { t: "scale(" + (dx > 0 ? 1.05 : .96) + ")", o: .2 };
    return { t: "translateX(" + (dx >= 0 ? 40 : -40) + "px)", o: .3 };
  }
  function jouerTransition(de, vers) {
    var scene = document.getElementById("scene");
    if (JG.nav.animation) { try { JG.nav.animation.finish(); } catch (e) {} JG.nav.animation = null; }
    if (JG.u.reduit() || !scene.animate) return;
    var segs = chemin(noeudDe(de), noeudDe(vers)), duree, frames;
    if (!segs.length) { duree = 120; frames = [{ opacity: .6 }, { opacity: 1 }]; }
    else {
      duree = Math.min(segs.reduce(function (s, x) { return s + x.ms; }, 0), D.lieux.plan.plafond);
      if (segs.length > 2) duree = D.lieux.plan.plafond;
      frames = [];
      segs.forEach(function (s, i) { var d = depart(s); frames.push({ offset: i / segs.length, transform: d.t, opacity: d.o }); });
      frames.push({ offset: 1, transform: "none", opacity: 1 });
    }
    JG.nav.animation = scene.animate(frames, { duration: duree, easing: "ease-out" });
    JG.nav.animation.onfinish = function () { JG.nav.animation = null; };
    JG.nav.dernierDuree = duree;
  }
  JG.nav.dureeAttendue = function (de, vers) {
    var segs = chemin(noeudDe(de), noeudDe(vers)); if (!segs.length) return 120;
    return segs.length > 2 ? D.lieux.plan.plafond : Math.min(segs.reduce(function (s, x) { return s + x.ms; }, 0), D.lieux.plan.plafond);
  };

  /* Monte un écran : retire l'ancien, appelle monter(), met à jour décor et système. */
  JG.aller = function (ecran, params) {
    var E = JG.etat;
    if (ecran === "match") ecran = E.phase === "banc" ? "banc" : "causerie";
    if (!JG.ecrans[ecran] && !cartons[ecran]) ecran = "carton";
    var cible = JG.ecrans[ecran] ? ecran : "carton";
    var cartonId = !JG.ecrans[ecran] ? ecran : null;
    if (JG.fiche && JG.fiche.ouverte()) JG.fiche.fermer(true);
    if (cartonId) params = { id: cartonId };
    var de = E.ecran, vers = cartonId || cible;
    var racine = document.getElementById("objet");
    if (JG.ecranCourant && JG.ecranCourant.demonter) JG.ecranCourant.demonter();
    JG.u.vider(racine);
    if (de !== vers || !JG.ecranCourant) JG.nav.historique.push(de);
    E.precedent = de; E.ecran = vers; E.cartonId = cartonId;
    JG.ecranCourant = JG.ecrans[cible];
    var ancienDecor = JG.lieu.nom();
    JG.lieu.extras = function () { return JG.ecranCourant.extras ? JG.ecranCourant.extras() : {}; };
    JG.ecranCourant.monter(racine, params || {});
    JG.lieu.afficher(vers === "carton" ? cartonId : vers, true);
    if (JG.sceneInit) jouerTransition(de, vers);
    JG.bus.emettre("etat");
    document.getElementById("scene").setAttribute("data-ecran", vers);
    document.title = (JG.ecranCourant.titre || "Maquette") + " — US Valbrune";
  };
  JG.retour = function () {
    var p = JG.nav.historique.pop();
    if (p && p !== JG.etat.ecran) JG.aller(p);
  };
})();

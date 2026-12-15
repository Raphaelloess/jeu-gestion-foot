/* Navigation par menus (v6) : un menu vertical, des écrans, un historique précédent / suivant.
   Plus de déplacement dans le club : le décor 3D change avec l'écran, c'est tout. */
(function () {
  var JG = window.JG;
  /* Le menu : trois blocs, comme dans la direction visuelle (jeu au quotidien / club / suivi). `touche` = raccourci 1 à 6. */
  JG.menu = [
    { titre: "Jour de match", entrees: [{ id: "match", mot: "Match", touche: "6", seulementMatch: true }] },
    { titre: "Au quotidien", entrees: [
      { id: "messages", mot: "Messages", touche: "1" }, { id: "effectif", mot: "Effectif", touche: "2" }, { id: "tactique", mot: "Tactique", touche: "3" },
      { id: "entrainement", mot: "Entraînement", touche: "4" }, { id: "medical", mot: "Centre médical" }, { id: "calendrier", mot: "Calendrier" }] },
    { titre: "Club", entrees: [
      { id: "recrutement", mot: "Recrutement", touche: "5" }, { id: "transferts", mot: "Transferts" }, { id: "infos", mot: "Club" }, { id: "finances", mot: "Finances" }] }
  ];
  JG.entrees = []; JG.menu.forEach(function (g) { g.entrees.forEach(function (x) { JG.entrees.push(x); }); });
  /* Écrans pas encore dessinés : même cadre, sous-onglets déjà annoncés (structure-menus.md §3.7). */
  JG.cartons = {
    tactique: { mot: "Tactique", onglets: ["Vue d'ensemble", "Joueurs", "Coups de pied arrêtés", "Capitaines", "Plans de match", "Instructions adverses"], phrase: "La tactique se règle ici, reliée au moteur de match." },
    medical: { mot: "Centre médical", onglets: ["Blessures", "Charge", "Retours"], phrase: "Les blessures, une par une, avec le Dr Inès Ferrand." },
    calendrier: { mot: "Calendrier", onglets: ["Saison", "Semaine", "Résultats"], phrase: "Les rencontres de la saison. La prochaine : samedi 19, AS Verchamp, à domicile." },
    transferts: { mot: "Transferts", onglets: ["Offres", "Négociations", "Historique"], phrase: "C'est ici que s'ouvre une négociation. Le seul prix visible du jeu y vit." },
    infos: { mot: "Club", onglets: ["Infos", "Staff", "Installations", "Histoire"], phrase: "Histoire, stade, staff, installations." },
    finances: { mot: "Finances", onglets: ["Résumé", "Revenus", "Dépenses", "Offre en cours"], phrase: "Le budget du club, expliqué par la présidente." },
    actualites: { mot: "Actualités", onglets: ["Presse", "Rumeurs"], phrase: "La presse et les rumeurs du jour." }
  };
  JG.nav = { pile: [], i: -1 };

  function monter(ecran, params) {
    var E = JG.etat;
    if (ecran === "match") ecran = E.phase === "banc" ? "banc" : "causerie";
    var carton = !JG.ecrans[ecran] ? ecran : null;
    var cible = carton ? "carton" : ecran;
    if (JG.fiche && JG.fiche.ouverte()) JG.fiche.fermer(true);
    var racine = document.getElementById("objet");
    if (JG.ecranCourant && JG.ecranCourant.demonter) JG.ecranCourant.demonter();
    JG.u.vider(racine); JG.systeme.sousOnglets([], null);
    E.precedent = E.ecran; E.ecran = carton || cible; E.cartonId = carton;
    JG.ecranCourant = JG.ecrans[cible];
    JG.ecranCourant.monter(racine, carton ? { id: carton } : (params || {}));
    JG.lieu.afficher(E.ecran, true);
    JG.bus.emettre("etat");
    document.title = (JG.ecranCourant.titre || "Maquette") + " — " + JG.theme.courant.club.nom;
  }
  JG.aller = function (ecran, params) {
    var cle = ecran === "match" ? (JG.etat.phase === "banc" ? "banc" : "causerie") : ecran;
    if (cle === JG.etat.ecran && JG.ecranCourant && !params) return;
    JG.nav.pile = JG.nav.pile.slice(0, JG.nav.i + 1); JG.nav.pile.push({ e: cle, p: params }); JG.nav.i = JG.nav.pile.length - 1;
    monter(cle, params); JG.systeme.maj();
  };
  JG.precedent = function () { if (JG.nav.i > 0) { JG.nav.i--; var x = JG.nav.pile[JG.nav.i]; monter(x.e, x.p); JG.systeme.maj(); return true; } return false; };
  JG.suivant = function () { if (JG.nav.i < JG.nav.pile.length - 1) { JG.nav.i++; var x = JG.nav.pile[JG.nav.i]; monter(x.e, x.p); JG.systeme.maj(); return true; } return false; };
  JG.retour = JG.precedent;
})();

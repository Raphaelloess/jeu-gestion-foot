/* Navigation par menus (v6) : un menu vertical, des écrans, un historique précédent / suivant.
   Écrans plats, sans décor. */
(function () {
  var JG = window.JG;
  /* La barre latérale : 18 entrées + « Match » (jour de match). `touche` = raccourci 1 à 8. `ico` = dessin maison (composants/icones.js). */
  JG.menu = [
    { titre: "Principal", entrees: [
      { id: "accueil", mot: "Accueil", touche: "1", ico: "accueil" }, { id: "messages", mot: "Boîte de réception", touche: "2", ico: "boite" },
      { id: "effectif", mot: "Effectif", touche: "3", ico: "effectif" }, { id: "planificateur", mot: "Planificateur", ico: "plan" },
      { id: "dynamique", mot: "Dynamique", ico: "dyn" }, { id: "tactique", mot: "Tactique", touche: "4", ico: "tactique" },
      { id: "donnees", mot: "Centre de données", ico: "donnees" }, { id: "staff", mot: "Staff", ico: "staff" },
      { id: "entrainement", mot: "Entraînement", touche: "5", ico: "entrainement" }, { id: "medical", mot: "Centre médical", ico: "medical" }] },
    { titre: "Saison", entrees: [
      { id: "calendrier", mot: "Calendrier", ico: "calendrier" }, { id: "competitions", mot: "Compétitions", ico: "coupe" },
      { id: "recrutement", mot: "Recrutement", touche: "6", ico: "loupe" }, { id: "transferts", mot: "Transferts", ico: "transferts" }] },
    { titre: "Club", entrees: [
      { id: "infos", mot: "Infos du club", touche: "7", ico: "ecusson" }, { id: "vision", mot: "Vision du club", ico: "vision" },
      { id: "finances", mot: "Finances", ico: "finances" }, { id: "developpement", mot: "Centre de développement", ico: "pousse" },
      { id: "match", mot: "Match", touche: "8", ico: "match", seulementMatch: true }] }
  ];
  JG.entrees = []; JG.menu.forEach(function (g) { g.entrees.forEach(function (x) { JG.entrees.push(x); }); });
  /* Sections pas encore dessinées : même cadre, sous-onglets déjà annoncés. Honnêtes : aucune donnée inventée. */
  JG.cartons = {
    planificateur: { mot: "Planificateur", onglets: ["Effectif", "Prêts", "Contrats"], phrase: "La projection de l'effectif sur plusieurs saisons." },
    dynamique: { mot: "Dynamique", onglets: ["Vestiaire", "Hiérarchie", "Satisfaction"], phrase: "L'ambiance du vestiaire, en mots." },
    donnees: { mot: "Centre de données", onglets: ["Vue d'ensemble", "Équipe", "Joueurs", "Adversaires"], phrase: "Les analyses de l'équipe et des adversaires." },
    staff: { mot: "Staff", onglets: ["Équipe", "Tâches", "Recherche d'un membre"], phrase: "Le staff et ses avis signés." },
    medical: { mot: "Centre médical", onglets: ["Blessures", "Charge", "Retours"], phrase: "Les blessures, une par une, avec le Dr Inès Ferrand." },
    calendrier: { mot: "Calendrier", onglets: ["Saison", "Semaine", "Résultats"], phrase: "Les rencontres de la saison. La prochaine : samedi 19, AS Verchamp, à domicile." },
    competitions: { mot: "Compétitions", onglets: ["Classement", "Résultats", "Statistiques"], phrase: "La Division 2, le classement complet et les résultats." },
    transferts: { mot: "Transferts", onglets: ["Offres", "Négociations", "Historique"], phrase: "C'est ici que s'ouvre une négociation. Le seul prix visible du jeu y vit." },
    vision: { mot: "Vision du club", onglets: ["Objectifs", "Attentes", "Confiance"], phrase: "Ce que la présidente attend, dit en mots." },
    finances: { mot: "Finances", onglets: ["Résumé", "Revenus", "Dépenses", "Offre en cours"], phrase: "Le budget du club, expliqué par la présidente." },
    developpement: { mot: "Centre de développement", onglets: ["Jeunes", "Réserve", "Prêts"], phrase: "Les jeunes du club et leur progression." }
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

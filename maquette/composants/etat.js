/* État du jeu de démonstration + temps (jour, moment, météo). Aucune règle de jeu :
   seulement ce qu'il faut pour que les écrans partagent les mêmes faits. */
(function () {
  var JG = window.JG, D = JG.donnees;
  function clone(o) { return JSON.parse(JSON.stringify(o)); }
  JG.u.clone = clone;

  JG.etat = {
    ecran: "messages", precedent: null,
    jour: D.calendrier.jourDepart, moment: "matin",             // index dans calendrier.jours ; "matin" | "apres-midi"
    meteoForcee: null, heureForcee: null, resultat: "defaite",   // réglages de démonstration
    anim: true, niveau: "mots", tailleTexte: 1,
    phase: "semaine",                                             // "semaine" | "vestiaire" | "banc" (jour de match)
    msgs: {}, selectionMsg: 1, onglet: "boite", envoyes: [],
    seances: clone(D.entrainement.semaine), groupes: clone(D.entrainement.groupes),
    repos: {}, assister: false, delegation: true, modele: 0,
    missions: [], missionEnCours: false,
    selEffectif: "valcourt", selSuivi: "velasco",
    causerie: { annonce: false, cible: "equipe", ligne: "defense", joueur: "colombet", ton: null, capitaine: false, reaction: null },
    compositionDeleguee: null
  };
  D.messages.forEach(function (m) { JG.etat.msgs[m.id] = { lu: m.lu, archive: false, traite: false, reponse: null, effet: null }; });

  JG.temps = {
    jourCourant: function () { return D.calendrier.jours[JG.etat.jour]; },
    estJourMatch: function () { return !!JG.temps.jourCourant().match; },
    veille: function () { return JG.etat.jour === 4; },
    meteo: function () {
      var j = JG.temps.jourCourant(), e = JG.etat;
      var ligne = D.meteo.jours[j.id] || D.meteo.jours.mar15;
      var m = ligne[e.moment === "matin" ? 0 : 1], etat = m[0], t = m[1];
      if (e.meteoForcee) etat = e.meteoForcee;
      return { etat: etat, mot: D.meteo.etats[etat].mot, temp: t };
    },
    momentAttr: function () { return JG.etat.heureForcee || JG.etat.moment; },
    libelleMoment: function () { return JG.etat.moment === "matin" ? "Matin" : "Après-midi"; },
    nonLus: function () { var n = 0; D.messages.forEach(function (m) { var s = JG.etat.msgs[m.id]; if (!s.lu && !s.archive) n++; }); return n; },
    decisions: function () { return D.messages.filter(function (m) { return m.decision && !JG.etat.msgs[m.id].traite; }); },
    /* Ce que dit le bouton Continuer (couche système, §2.5). */
    libelleContinuer: function () {
      var e = JG.etat, d = JG.temps.decisions();
      if (e.ecran === "banc") return JG.ecrans.banc.libelle();
      if (e.ecran === "causerie") return "Aller sur la pelouse";
      if (d.length) return "Décider (" + d.length + ")";
      if (JG.temps.estJourMatch() && e.moment === "apres-midi") return "Aller au vestiaire";
      return "Continuer";
    },
    nomFinSemaine: function () { return JG.etat.jour >= D.calendrier.jours.length - 1; }
  };
})();

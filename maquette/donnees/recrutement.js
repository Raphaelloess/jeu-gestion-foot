/* Recrutement : liste de suivi, rapport signé, négociation (seul prix du jeu). */
JG.donnees.recrutement = {
  suivi: [
    { id: "velasco", nom: "Tiago Velasco", nat: "Castelmarais", poste: "Ailier droit", age: 24, club: "CA Rivasol", connaissance: "suivi", avis: "à recruter" },
    { id: "sangare", nom: "Idriss Sangaré", nat: "Mandalien", poste: "Ailier droit", age: 21, club: "Étoile de Maravel", connaissance: "aperçu", avis: "à revoir" },
    { id: "hrabal", nom: "Matej Hrabal", nat: "Dravien", poste: "Défenseur central", age: 27, club: "FK Vlatna", connaissance: "connu", avis: "à recruter" },
    { id: "fjellberg", nom: "Anders Fjellberg", nat: "Norvaldais", poste: "Milieu défensif", age: 29, club: "Hjelmsund IF", connaissance: "signalé", avis: "pas assez vu" },
    { id: "delmotte", nom: "Oscar Delmotte", nat: "Armoricain", poste: "Milieu central", age: 19, club: "Cap-Rouge", connaissance: "aperçu", avis: "à revoir" },
    { id: "quintero", nom: "Rafael Quintero", nat: "Castelmarais", poste: "Avant-centre", age: 26, club: "sans club", connaissance: "suivi", avis: "essai possible" },
    { id: "doumbia", nom: "Lamine Doumbia", nat: "Mandalien", poste: "Latéral droit", age: 22, club: "US Kéryan", connaissance: "signalé", avis: "pas assez vu" },
    { id: "zelenko", nom: "Piotr Zelenko", nat: "Dravien", poste: "Ailier gauche", age: 20, club: "FK Orlava", connaissance: "aperçu", avis: "à revoir" },
    { id: "marchal", nom: "Théo Marchal", nat: "Armoricain", poste: "Latéral gauche", age: 23, club: "AS Kerdrin", connaissance: "suivi", avis: "à revoir" },
    { id: "hervieu", nom: "Basile Hervieu", nat: "Armoricain", poste: "Gardien", age: 25, club: "Cap-Rouge", connaissance: "aperçu", avis: "pas assez vu" },
    { id: "hjalmarsen", nom: "Eirik Hjalmarsen", nat: "Norvaldais", poste: "Gardien", age: 25, club: "Nordvik BK", connaissance: "signalé", avis: "pas assez vu" },
    { id: "lindqvist", nom: "Mads Lindqvist", nat: "Norvaldais", poste: "Milieu central", age: 22, club: "Hjelmsund IF", connaissance: "signalé", avis: "pas assez vu" },
    { id: "sedlar", nom: "Radek Sedlar", nat: "Dravien", poste: "Milieu offensif", age: 25, club: "FK Brodno", connaissance: "aperçu", avis: "à revoir" },
    { id: "benaissa", nom: "Yacine Benaïssa", nat: "Mandalien", poste: "Avant-centre", age: 24, club: "Union Tazrane", connaissance: "connu", avis: "à recruter" },
    { id: "mendarte", nom: "Joaquín Mendarte", nat: "Castelmarais", poste: "Latéral gauche", age: 28, club: "CD Montalba", connaissance: "suivi", avis: "à revoir" },
    { id: "ferrandi", nom: "Emilio Ferrandi", nat: "Castelmarais", poste: "Gardien", age: 30, club: "sans club", connaissance: "aperçu", avis: "pas assez vu" }
  ],
  signataire: "pd",
  // Contrat des joueurs d'autres clubs : seul Velasco a une négociation ouverte, donc un contrat « connu » du côté du vendeur.
  contrats: { velasco: "en cours au CA Rivasol ; durée non communiquée par son agent" },
  rapports: {
    velasco: {
      vues: 4,
      appreciation: "Bon dans les duels, il se sacrifie pour l'équipe.",
      forces: ["Duels gagnés", "Centre des deux pieds", "Redouble d'efforts quand l'équipe est menée"],
      doutes: ["Tient-il 90 minutes à notre rythme ?", "Réaction quand on le siffle chez lui", "Jeu de tête : pas observé"],
      comparaison: "Plus direct que Belmont, moins fin que Chauvet.",
      recommandation: "À recruter pour remplacer Saint-Aubry sur la durée de son absence.",
      confiance: "Je suis à moitié sûr de mon coup.",
      attributs: [
        { lib: "Duels", fourch: "entre 12 et 15", mot: "bon à très bon" }, { lib: "Centre", fourch: "entre 11 et 14", mot: "correct à bon" },
        { lib: "Endurance", fourch: "entre 9 et 14", mot: "à confirmer" }, { lib: "Jeu de tête", fourch: null, mot: "pas observé" }
      ],
      negociation: {
        club: "CA Rivasol", demande: "1 460 000 €", offre: "1 180 000 €", reponse: "Réponse attendue avant vendredi 18 déc., 12 h.",
        conseil: { t: "Le budget permet un renfort, pas deux.", s: "em" }
      }
    }
  },
  mission: { libelle: "Repérage en Dravie, ailiers", jours: 5, enCours: false, depart: "Mission confiée : Paul Dessange part mardi 22 décembre.", ligne: "Repérage Dravie, ailiers, 5 jours, départ mardi 22 décembre" },
  // Carte punaisée : 5 pays fictifs. Coordonnées dans le repère de la carte (760 x 400). `joueurs` = nombre de joueurs suivis dans ce club.
  regions: [
    { id: "norvald", nom: "NORVALD", d: "M60 30 L700 30 L722 118 L520 140 L345 130 L90 135 Z", tx: 215, ty: 62 },
    { id: "castelmare", nom: "CASTELMARE", d: "M90 135 L345 130 L350 215 L345 390 L200 392 L70 340 L52 230 Z", tx: 110, ty: 190 },
    { id: "armorie", nom: "ARMORIE", d: "M345 130 L520 140 L500 220 L500 260 L480 390 L345 390 L350 215 Z", tx: 360, ty: 172, club: true },
    { id: "dravie", nom: "DRAVIE", d: "M520 140 L722 118 L736 235 L500 260 L500 220 Z", tx: 535, ty: 176 },
    { id: "mandalie", nom: "MANDALIE", d: "M500 260 L736 235 L744 352 L650 392 L480 392 Z", tx: 506, ty: 282 }
  ],
  pins: [
    { id: "rivasol", nom: "CA Rivasol", region: "castelmare", joueurs: 1, x: 240, y: 232 }, { id: "montalba", nom: "CD Montalba", region: "castelmare", joueurs: 1, x: 150, y: 310 },
    { id: "caprouge", nom: "Cap-Rouge", region: "armorie", joueurs: 2, x: 405, y: 310 }, { id: "kerdrin", nom: "AS Kerdrin", region: "armorie", joueurs: 1, x: 425, y: 222 },
    { id: "vlatna", nom: "FK Vlatna", region: "dravie", joueurs: 1, x: 610, y: 200 }, { id: "orlava", nom: "FK Orlava", region: "dravie", joueurs: 1, x: 675, y: 160 }, { id: "brodno", nom: "FK Brodno", region: "dravie", joueurs: 1, x: 585, y: 240 },
    { id: "maravel", nom: "Étoile de Maravel", region: "mandalie", joueurs: 1, x: 585, y: 335 }, { id: "keryan", nom: "US Kéryan", region: "mandalie", joueurs: 1, x: 665, y: 360 }, { id: "tazrane", nom: "Union Tazrane", region: "mandalie", joueurs: 1, x: 640, y: 290 },
    { id: "hjelmsund", nom: "Hjelmsund IF", region: "norvald", joueurs: 2, x: 480, y: 88 }, { id: "nordvik", nom: "Nordvik BK", region: "norvald", joueurs: 1, x: 300, y: 92 }
  ],
  rapportAvantMatch: "Rapport d'avant-match AS Verchamp"
};

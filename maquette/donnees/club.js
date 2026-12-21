/* Données du club : UNE source. Aucun affichage ne recopie ces textes. */
window.JG = window.JG || {};
JG.donnees = JG.donnees || {};
JG.donnees.club = {
  nom: "US Valbrune", division: "Division 2", pays: "Armorie",
  couleurs: "grenat et or", stade: "Stade Marc-Aurel", capacite: "11 800 places",
  pelouse: { mot: "à surveiller", signe: "M.V." },
  histoire: "Fondé en 1923 par les ouvriers de la fonderie de Valbrune, le club a connu deux saisons en première division, il y a vingt-sept ans, puis une longue traversée de la Division 2. Descendu en 2019, remonté en 2022 et resté dans la première moitié du tableau depuis, il vit sur sa réputation de club qui forme ses jeunes.",
  manager: "Étienne Carvalle", presidente: "Élodie Marchetaux",
  serie: ["V", "N", "V", "D", "D"],   // du plus ancien (14 nov.) au plus récent (12 déc.), comme la frise de la fiche
  prochain: { adversaire: "AS Verchamp", journee: 17, lieu: "à domicile", jour: "Samedi 19", heure: "15 h", jourId: "sam19", heure24: "15:00" },
  /* Classement complet de la Division 2 (16 journées jouées) : club, J, G, N, P, différence de buts, points.
     [À VALIDER PAR RAPHAËL] : J, G, N, P et Diff sont proposés, cohérents avec les points (3 par victoire, 1 par nul)
     et avec la série V N V D D. Les points restent ceux d'avant. */
  tableau: [
    ["Plaine-Haute", 16, 10, 6, 0, 14, 36], ["Mont-Clair", 16, 10, 4, 2, 11, 34], ["US Valbrune", 16, 9, 5, 2, 7, 32],
    ["Cap-Rouge", 16, 8, 6, 2, 5, 30], ["AS Verchamp", 16, 8, 4, 4, 3, 28], ["Brétigne", 16, 7, 6, 3, 1, 27],
    ["Lorvane", 16, 7, 5, 4, 0, 26], ["Haut-Val", 16, 6, 6, 4, -3, 24], ["Fontclair", 16, 6, 4, 6, -6, 22]
  ],
  /* Panneau « Situation du club » : mots seulement, chaque ligne signée. [À VALIDER PAR RAPHAËL] : proposé. */
  situation: [
    { sujet: "Billetterie", mot: "Sous pression après deux défaites", signe: "E.M.", icone: "stats" },
    { sujet: "Mercato", mot: "Un ailier droit recherché", signe: "P.D.", icone: "transferts" },
    { sujet: "Pelouse", mot: "À surveiller", signe: "M.V.", icone: "stade" },
    { sujet: "Infirmerie", mot: "1 blessé", signe: "I.F.", icone: "plus" },
    { sujet: "Centre de formation", mot: "Réputé, deux jeunes à suivre", signe: "M.V.", icone: "effectif" }
  ],
  /* Objectifs du conseil : aucun n'est acquis. [À VALIDER PAR RAPHAËL] : proposé, absent du doc. */
  objectifs: [
    { texte: "Terminer dans la première moitié du tableau", atteint: false },
    { texte: "Faire progresser les jeunes du centre de formation", atteint: false }
  ],
  tactique: null   // [À VALIDER PAR RAPHAËL] : aucune formation dans les données

};
// Ancien format (nom, points) gardé pour l'ancienne maquette : dérivé du tableau, jamais recopié.
JG.donnees.club.classement = JG.donnees.club.tableau.map(function (r) { return [r[0], r[6]]; });

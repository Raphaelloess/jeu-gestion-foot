/* LES 16 JOUEURS : source unique pour tous les écrans.
   Aucun salaire, aucune note, aucune valeur marchande (règles du jeu).
   `etiquettes` : seules les exceptions (Blessé, Fatigué, À surveiller).
   `dernier` : minutes à Brétigne (fait, pas une note). */
(function () {
  var J = [
    { id: "barral", n: 1, nom: "Lucien Barral", nat: "Armoricain", poste: "Gardien", age: 31, pied: "droit", contrat: "juin 2028", contratTri: 202806,
      forme: "régulier", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Rassure sa défense, relance courte soignée.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "escarpit", n: 16, nom: "Nils Eskildsen", nat: "Norvaldais", poste: "Gardien", age: 20, pied: "droit", contrat: "juin 2027", contratTri: 202706,
      forme: "en progrès", condition: { mot: "Frais", signe: "I.F." }, statut: "Remplaçant", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Réflexes francs, pas encore prêt pour un match à enjeu.", signe: "M.V." }, dernier: { texte: "banc", min: 0 } },
    { id: "colombet", n: 4, nom: "Yanis Colombet", nat: "Armoricain", poste: "Défenseur central", age: 28, pied: "droit", contrat: "juin 2029", contratTri: 202906,
      forme: "régulier", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire, capitaine", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Capitaine naturel, parle à tout le monde.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "maury", n: 5, nom: "Gilbert Maury", nat: "Armoricain", poste: "Défenseur central", age: 33, pied: "droit", contrat: "juin 2027", contratTri: 202706,
      forme: "en baisse", condition: { mot: "Fatigué", signe: "I.F." }, statut: "Titulaire", etiquettes: ["Fatigué"], connaissance: "Intime",
      avis: { texte: "Lit bien le jeu, mais les jambes ne suivent plus après 70 minutes.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "delvaux", n: 2, nom: "Hugo Delvaux", nat: "Armoricain", poste: "Latéral droit", age: 24, pied: "droit", contrat: "juin 2028", contratTri: 202806,
      forme: "régulier", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Fiable, monte moins qu'avant.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "roquelaure", n: 3, nom: "Mathis Roquelaure", nat: "Armoricain", poste: "Latéral gauche", age: 19, pied: "gauche", contrat: "juin 2030", contratTri: 203006,
      forme: "en progrès", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire, jeune à suivre", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Très vif, oublie parfois de revenir.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "tavernier", n: 6, nom: "Luka Tavernier", nat: "Armoricain", poste: "Milieu défensif", age: 27, pied: "droit", contrat: "juin 2028", contratTri: 202806,
      forme: "régulier", condition: { mot: "Fatigué", signe: "I.F." }, statut: "Titulaire", etiquettes: ["Fatigué"], connaissance: "Intime",
      avis: { texte: "Bon bloqueur, peut dépanner dans l'axe de la défense.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "orsini", n: 8, nom: "Baptiste Orsini", nat: "Castelmarais", poste: "Milieu central", age: 25, pied: "droit", contrat: "juin 2029", contratTri: 202906,
      forme: "en jambes", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Passe sans trembler, tient mieux le ballon que le duel.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "valcourt", n: 14, nom: "Noé Valcourt", nat: "Armoricain", poste: "Milieu central", age: 30, pied: "droit", taille: "1,81 m, 76 kg (mesuré)", contrat: "juin 2027", contratTri: 202706,
      forme: "irrégulier", condition: { mot: "À surveiller", detail: "charge", court: "À surveiller, charge", signe: "I.F." }, statut: "Remplaçant utile", etiquettes: ["À surveiller"], connaissance: "Intime",
      avis: { texte: "A mal repris, à ménager samedi.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "chauvet", n: 10, nom: "Rémi Chauvet", nat: "Armoricain", poste: "Milieu offensif", age: 22, pied: "droit", contrat: "juin 2030", contratTri: 203006,
      forme: "en jambes", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Voit le jeu avant les autres, souffre quand on le presse fort.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "saintaubry", n: 7, nom: "Léo Saint-Aubry", nat: "Armoricain", poste: "Ailier droit", age: 26, pied: "droit", contrat: "juin 2028", contratTri: 202806,
      forme: "—", condition: { mot: "Blessé", detail: "entorse de cheville, retour dans 3 à 5 semaines", court: "Blessé, retour dans 3 à 5 semaines", signe: "I.F." }, statut: "Blessé", etiquettes: ["Blessé"], connaissance: "Intime",
      avis: { texte: "Absent, reprise légère dans deux semaines environ.", signe: "I.F." }, dernier: { texte: "absent", min: -1 } },
    { id: "belmont", n: 11, nom: "Karim Belmont", nat: "Armoricain", poste: "Ailier gauche", age: 23, pied: "gauche", contrat: "juin 2029", contratTri: 202906,
      forme: "régulier", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Court beaucoup, se décide trop tard devant le but.", signe: "M.V." }, dernier: { texte: "71'", min: 71 } },
    { id: "rivoire", n: 9, nom: "Anselme Rivoire", nat: "Armoricain", poste: "Avant-centre", age: 29, pied: "droit", contrat: "juin 2028", contratTri: 202806,
      forme: "régulier", condition: { mot: "Frais", signe: "I.F." }, statut: "Titulaire", etiquettes: [], connaissance: "Intime",
      avis: { texte: "Gagne ses duels aériens, se perd quand le bloc remonte.", signe: "M.V." }, dernier: { texte: "90'", min: 90 } },
    { id: "pradier", n: 19, nom: "Jules Pradier", nat: "Armoricain", poste: "Avant-centre", age: 18, pied: "droit", contrat: "juin 2031", contratTri: 203106,
      forme: "en progrès net", condition: { mot: "Frais", signe: "I.F." }, statut: "Jeune à suivre", etiquettes: [], connaissance: "Connu",
      avis: { texte: "Progresse vite, manque de minutes pour confirmer.", signe: "M.V." }, dernier: { texte: "19'", min: 19 } },
    { id: "aubanel", n: 15, nom: "Matteo Aubanel", nat: "Armoricain", poste: "Défenseur central", age: 21, pied: "droit", contrat: "prêté jusqu'en juin 2027", contratTri: 202706,
      forme: "en progrès", condition: { mot: "Frais", signe: "I.F." }, statut: "Prêté", etiquettes: [], connaissance: "Connu",
      avis: { texte: "Prêté, de bonnes nouvelles de son entraîneur.", signe: "M.V." }, dernier: { texte: "prêt", min: -2 } },
    { id: "lemoine", n: 17, nom: "Gaspard Lemoine", nat: "Armoricain", poste: "Milieu central", age: 34, pied: "droit", contrat: "juin 2027 (derniers mois)", contratTri: 202706,
      forme: "en baisse", condition: { mot: "Récidive possible", signe: "I.F." }, statut: "Remplaçant", etiquettes: ["À surveiller"], connaissance: "Intime",
      avis: { texte: "Expérimenté, le mollet revient régulièrement.", signe: "I.F." }, dernier: { texte: "non utilisé", min: 0 } }
  ];
  JG.donnees.joueurs = J;
  JG.donnees.joueur = function (id) { for (var i = 0; i < J.length; i++) if (J[i].id === id) return J[i]; return null; };

  /* Ordre des postes (tri par défaut) et des niveaux de connaissance (ch. 11). */
  JG.donnees.ordrePostes = ["Gardien", "Défenseur central", "Latéral droit", "Latéral gauche", "Milieu défensif", "Milieu central", "Milieu offensif", "Ailier droit", "Ailier gauche", "Avant-centre"];
  JG.donnees.niveauxConnaissance = [
    { mot: "inconnu", def: "Aucune information fiable." },
    { mot: "signalé", def: "Son nom est remonté, rien de plus." },
    { mot: "aperçu", def: "Une vue, une impression." },
    { mot: "suivi", def: "Plusieurs vues, un avis en construction." },
    { mot: "connu", def: "Un avis solide, des zones d'ombre." },
    { mot: "intime", def: "Travaillé au quotidien, peu de surprises." }
  ];

  /* Fiches détaillées : 5 joueurs. Les autres : « Détail non rédigé dans cette maquette ». */
  var F = JG.donnees.fiches = {};
  var A = function (col, lib, mot, f, extra) { return { col: col, lib: lib, mot: mot, fourch: f, extra: extra }; };
  F.valcourt = {
    pour: [{ t: "Lit les temps de passe, rassure la défense.", s: "M.V." }, { t: "Se replace sans qu'on le lui demande.", s: "M.V." }],
    contre: [{ t: "Il fléchit après l'heure de jeu.", s: "M.V." }, { t: "Cinq matchs en quatre semaines : les jambes en paient le prix.", s: "I.F." }],
    statutLong: { t: "Titulaire régulier, ménagé samedi", s: "M.V." },
    attributs: [
      A("Technique", "Passe", "bon", "entre 12 et 14"), A("Technique", "Contrôle", "bon", "entre 11 et 13"),
      A("Technique", "Frappe de loin", "correct", "entre 10 et 12"), A("Technique", "Jeu de tête", "limité", "entre 8 et 10"),
      A("Technique", "Coups de pied arrêtés", "correct", "entre 9 et 11"),
      A("Mental", "Vision", "bon", "entre 12 et 14"), A("Mental", "Décision", "bon", "entre 12 et 14"),
      A("Mental", "Sang-froid", "très bon", "entre 13 et 15"), A("Mental", "Placement défensif", "bon", "entre 12 et 14"),
      A("Mental", "Leadership", "correct", "entre 10 et 12"), A("Mental", "Intelligence tactique", "bon", "entre 12 et 14"),
      A("Physique", "Endurance", "correct", "entre 9 et 11", "fléchit après 60 minutes"), A("Physique", "Vitesse", "correct", "entre 10 et 12"),
      A("Physique", "Force", "correct", "entre 10 et 12"), A("Physique", "Récupération", "limité", "entre 8 et 10")
    ],
    signes: { Technique: "M.V.", Mental: "M.V.", Physique: "I.F." },
    aisance: [{ poste: "Milieu central", mot: "à l'aise" }, { poste: "Milieu défensif", mot: "correct" }, { poste: "Milieu offensif", mot: "gêné" }],
    formeFaits: "17 titularisations, 2 entrées, 1 absence. 1 540 minutes. 2 buts, 3 passes décisives.",
    cinq: ["V", "N", "V", "D", "D"],                // du plus ancien au plus récent : 14 nov. → 12 déc.
    sante: { t: "Aucune blessure. Charge cumulée élevée.", s: "I.F." },
    annotation: "Cinq matchs en quatre semaines. Le ménager ?"
  };
  F.chauvet = {
    pour: [{ t: "Voit le jeu avant les autres, bonne qualité de passe.", s: "M.V." }, { t: "Se replace bien quand l'équipe perd le ballon.", s: "M.V." }, { t: "Récupère vite.", s: "I.F." }],
    contre: [{ t: "Souffre dans les duels quand on le presse fort.", s: "M.V." }, { t: "Reste muet quand le match s'enlise, peu leader.", s: "M.V." }],
    statutLong: { t: "Titulaire, relais du jeu entre les lignes", s: "M.V." },
    attributs: [
      A("Technique", "Passe", "très bon"), A("Technique", "Contrôle", "bon"), A("Technique", "Dribble", "bon"), A("Technique", "Frappe de loin", "correct"), A("Technique", "Jeu de tête", "limité"),
      A("Mental", "Vision", "très bon"), A("Mental", "Décision", "bon"), A("Mental", "Sang-froid", "correct"), A("Mental", "Placement défensif", "correct"), A("Mental", "Leadership", "faible"),
      A("Physique", "Endurance", "bon"), A("Physique", "Vitesse", "bon"), A("Physique", "Force", "limité"), A("Physique", "Récupération", "bon")
    ],
    signes: { Technique: "M.V.", Mental: "M.V.", Physique: "I.F." },
    aisance: [{ poste: "Milieu offensif (axe)", mot: "à l'aise" }, { poste: "Ailes", mot: "correct" }, { poste: "Défense", mot: "gêné" }],
    pasDeFourchettes: true,
    sante: { t: "Aucune blessure. Récupère vite.", s: "I.F." }
  };
  F.pradier = {
    pour: [{ t: "Marque en réserve, vif dans les petits espaces.", s: "M.V." }],
    contre: [{ t: "Joue une demi-heure par quinzaine : il stagne faute de matchs.", s: "M.V." }],
    statutLong: { t: "Jeune à suivre, peu de minutes", s: "M.V." },
    aucunDetail: true, sante: { t: "Aucune blessure.", s: "I.F." }
  };
  F.maury = {
    pour: [{ t: "Lit bien le jeu, parle à sa ligne.", s: "M.V." }],
    contre: [{ t: "Les jambes ne suivent plus après 70 minutes.", s: "M.V." }, { t: "Raideur des ischio-jambiers, apte, 90 minutes déconseillées.", s: "I.F." }],
    statutLong: { t: "Titulaire, à ménager sur la durée", s: "M.V." },
    aucunDetail: true, sante: { t: "Raideur des ischio-jambiers. Apte. 90 minutes déconseillées samedi.", s: "I.F." }
  };
  F.saintaubry = {
    pour: [], contre: [],
    statutLong: { t: "Blessé, absent plusieurs semaines", s: "I.F." },
    aucunDetail: true,
    sante: { t: "Entorse de la cheville droite, lésion modérée. Retour dans 3 à 5 semaines (diagnostic assez précis). Risque de récidive : moyen.", s: "I.F." }
  };
})();

/* Fiche de Noé Valcourt pour les écrans de référence (v7) : rapports, points, contexte.
   Tout est un fait compté ou un jugement signé : ni note, ni potentiel, ni jauge. */
JG.donnees.fiches.valcourt.v7 = {
  identite: { taille: "1,81 m, 76 kg (mesuré)", pied: "Droitier", club: "US Valbrune", sousContrat: "Jusqu'en juin 2027", groupe: "Équipe première" },
  appreciation: { texte: "Milieu central qui lit les temps de passe et rassure la défense. A mal repris : cinq matchs en quatre semaines, il fléchit après l'heure de jeu. À ménager samedi.", signe: "M. Valiot", role: "Adjoint" },
  disponibilite: { lignes: ["Aucune blessure", "Charge cumulée élevée"], alerte: "À surveiller", signe: "Dr I. Ferrand" },
  rapports: [
    { cat: "tech", de: "mv", date: "15 déc. 2026", texte: "Il fléchit après l'heure de jeu depuis trois semaines. Je le mettrais sur le banc samedi et je le garderais pour la seconde période." },
    { cat: "med", de: "if", date: "15 déc. 2026", texte: "Pas de blessure. Charge cumulée élevée. Séance allégée recommandée mercredi." },
    { cat: "tech", de: "ym", date: "14 déc. 2026", texte: "Nous avons perdu la plupart de nos ballons dans notre propre tiers, surtout sur la relance de Maury vers Valcourt. Un seul match : à lire avec prudence." }
  ],
  forts: [
    { t: "Lit les temps de passe", s: "M.V." }, { t: "Se replace sans qu'on le lui demande", s: "M.V." },
    { t: "Sang-froid très bon", s: "M.V." }, { t: "Vision et décision bonnes", s: "M.V." }
  ],
  ameliorer: [
    { t: "Fléchit après l'heure de jeu", s: "M.V." }, { t: "Jeu de tête limité", s: "M.V." }, { t: "Récupération limitée", s: "I.F." }
  ],
  formeMot: { t: "Irrégulière", s: "M.V." },
  utilisation: { titularisations: "17 titularisations, 2 entrées, 1 absence", minutes: "1 540", butsPasses: "2 / 3", dernier: "Brétigne, 90'" },
  saison: { competition: "Division 2", matchs: 19, buts: 2, passes: 3, minutes: "1 540" },
  parcours: [{ club: "US Valbrune", periode: "2026/27, en cours" }],   // [À VALIDER] : clubs précédents absents des données
  contrat: { echeance: "Juin 2027, dans six mois" },                   // [À VALIDER] : clauses non définies
  contexte: [
    { l: "Connaissance du joueur", v: "Intime", s: "niveau (ch. 11)" },
    { l: "Leadership", v: "Correct", s: "M.V." },
    { l: "Charge", v: "Élevée, 5 matchs en 4 semaines", s: "I.F." },
    { l: "Samedi", v: "À ménager, banc suggéré", s: "M.V." },
    { l: "Décision attendue", v: "Réponse à la présidente avant jeudi 18 h", s: "E.M." }
  ],
  actions: ["Déléguer la composition (M. Valiot)", "Écrire à la présidente", "Ouvrir le point médical"]   // [À VALIDER]
};

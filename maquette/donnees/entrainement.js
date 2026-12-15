/* Séances de la semaine, groupes, axes, retours du staff. */
JG.donnees.entrainement = {
  themes: [
    { id: "physique", nom: "Physique", tactique: false }, { id: "technique", nom: "Technique", tactique: false },
    { id: "plan", nom: "Plan de jeu principal", tactique: true }, { id: "rechange", nom: "Plan de rechange", tactique: true },
    { id: "cpa", nom: "Coups de pied arrêtés", tactique: true }, { id: "opposition", nom: "Opposition", tactique: true },
    { id: "recup", nom: "Récupération", tactique: false }, { id: "repos", nom: "Repos", tactique: false, sansIntensite: true }
  ],
  intensites: ["légère", "normale", "forte"],
  familles: ["structure", "phases de consignes", "pressing", "liens", "circuits", "groupes de rotation", "coups de pied arrêtés"],
  familleConseillee: { nom: "circuits", signe: "M.V." },
  // Une ligne par jour : [matin, après-midi]. `libelle` remplace le nom du thème tant que la séance n'est pas modifiée.
  semaine: {
    lun14: [{ theme: "recup", int: "légère" }, { theme: "repos" }],
    mar15: [{ theme: "physique", int: "normale" }, { theme: "technique", int: "normale" }],
    mer16: [{ theme: "plan", int: "forte" }, { theme: "rechange", int: "normale" }],
    jeu17: [{ theme: "opposition", int: "forte", libelle: "Opposition interne 11 contre 11" }, { theme: "cpa", int: "légère" }],
    ven18: [{ theme: "plan", int: "normale", libelle: "Préparation de l'adversaire (Verchamp)" }, { theme: "repos" }],
    sam19: [{ match: true }, null],
    dim20: [{ theme: "recup", int: "légère" }, { theme: "repos" }]
  },
  groupes: [
    { id: "complet", nom: "Groupe complet", chasuble: "jaune", touche: "C", joueurs: ["colombet", "delvaux", "roquelaure", "tavernier", "orsini", "chauvet", "belmont", "rivoire", "pradier"] },
    { id: "gardiens", nom: "Gardiens", chasuble: "verte", touche: "G", joueurs: ["barral", "escarpit"] },
    { id: "allege", nom: "Allégé", chasuble: "blanche", touche: "A", joueurs: ["maury", "valcourt", "lemoine"] },
    { id: "soins", nom: "Soins", chasuble: "aucune", touche: "S", joueurs: ["saintaubry"] }
  ],
  absents: [{ id: "aubanel", nom: "Absent (prêt)", joueurs: ["aubanel"] }],
  // Phrases signées quand on déplace un joueur (clé : joueur>groupe, sinon groupe).
  reponsesGroupe: {
    "valcourt>allege": { t: "Il souffle, c'est bien.", s: "M.V." },
    "barral>allege": { t: "Ça ne le dérange pas, mais je préférais l'entraîner avec Eskildsen.", s: "M.V." },
    "valcourt>complet": { t: "Vous le voulez à fond ? Il va le payer samedi.", s: "M.V." },
    "allege": { t: "Noté, je l'ajuste à la séance.", s: "M.V." },
    "soins": { t: "Seulement si le Dr Ferrand le valide.", s: "I.F." },
    "complet": { t: "Il suivra le groupe, je le surveille.", s: "M.V." },
    "gardiens": { t: "Les gardiens travaillent à part, c'est prévu.", s: "M.V." }
  },
  retoursSeance: {
    "mer16-matin>normale": { t: "Bien, ça ménage l'axe et les milieux.", s: "M.V." },
    "mer16-matin>forte": { t: "Forte à quatre jours du match : je veux bien, mais pas plus.", s: "M.V." },
    "defaut": { t: "Séance réécrite, je préviens le groupe.", s: "M.V." }
  },
  axes: [
    { id: "chauvet", libelle: "rôle de relayeur offensif", source: "M.V." },
    { id: "pradier", libelle: "jeu de tête", source: "M.V." },
    { id: "roquelaure", libelle: "placement sans ballon", source: "M.V." },
    { id: "saintaubry", libelle: "programme de reprise", source: "I.F." }
  ],
  // Axes qu'aucun créneau ne travaille : l'écran l'écrit (ch. 9).
  axesSansCreneau: ["roquelaure"],
  retours: [
    { rub: "Charge", t: "La semaine est lourde. Si on garde ce rythme, les blessures musculaires vont arriver.", s: "mv" },
    { rub: "Santé", t: "Maury et Valcourt ont besoin de repos. Saint-Aubry reprend l'entraînement léger dans deux semaines environ.", s: "if" },
    { rub: "Progression", t: "Le pressing s'installe, mais Pradier manque de minutes pour progresser.", s: "mv" }
  ],
  annotation: "Pradier : plus de jeu de tête !",
  modeles: ["Semaine à un match", "Semaine à deux matchs", "Mes modèles"],
  noteDeuxMatchs: "Semaine à deux matchs : presque aucun créneau de travail nouveau."
};

/* Causerie d'avant-match et banc. Le moteur produit le résultat : ici, scène fictive. */
JG.donnees.causerie = {
  barre: "Samedi 19 déc., 14 h 10 · AS Verchamp · à domicile · Dégagé, 7°",
  onze: [
    { id: "barral", x: 7, y: 50 },
    { id: "delvaux", x: 24, y: 84 }, { id: "colombet", x: 24, y: 62 }, { id: "maury", x: 24, y: 38 }, { id: "roquelaure", x: 24, y: 16 },
    { id: "chauvet", x: 46, y: 84, note: "droite" }, { id: "tavernier", x: 46, y: 62 }, { id: "orsini", x: 46, y: 38 }, { id: "belmont", x: 46, y: 16 },
    { id: "rivoire", x: 70, y: 62 }, { id: "pradier", x: 70, y: 38 }
  ],
  banc: ["escarpit", "valcourt", "lemoine"],
  absents: [{ id: "saintaubry", raison: "blessé" }, { id: "aubanel", raison: "prêté" }],
  rapportAdversaire: {
    lignes: ["Verchamp attend bas et sort vite sur son ailier gauche, Bastien Lacaze.", "Il reçoit souvent seul dans le dos du latéral droit.", "Je ne l'ai vu que deux fois : confiance moyenne."],
    signe: "pd"
  },
  tons: [
    { id: "calme", nom: "Calme", exemple: "Vous connaissez le plan. Restez simples." },
    { id: "exigeant", nom: "Exigeant", exemple: "Samedi, je veux voir qui a envie de ce match." },
    { id: "encourageant", nom: "Encourageant", exemple: "Vous valez mieux que les deux derniers résultats." },
    { id: "sec", nom: "Sec", exemple: "Deux défaites. Ça suffit." },
    { id: "detendu", nom: "Détendu", exemple: "On joue à domicile, devant nos gens. Amusez-vous." }
  ],
  lignes: [{ id: "defense", nom: "Défense" }, { id: "milieu", nom: "Milieu" }, { id: "attaque", nom: "Attaque" }],
  reactions: {
    "equipe>calme": { t: "Colombet hoche la tête. Chauvet fixe ses lacets.", s: "M.V." },
    "ligne:defense>sec": { t: "Delvaux serre la mâchoire, Maury ne dit rien.", s: "M.V." },
    "equipe>exigeant": { t: "Le vestiaire se tait. Rivoire regarde ses crampons.", s: "M.V." },
    "equipe>encourageant": { t: "Orsini sourit, Belmont se redresse sur le banc.", s: "M.V." },
    "equipe>sec": { t: "Silence. Tavernier jette sa serviette sur le banc.", s: "M.V." },
    "equipe>detendu": { t: "Quelques sourires. Colombet lâche une plaisanterie.", s: "M.V." },
    "ton:calme": { t: "Personne ne bouge. Ça rassure plutôt les anciens.", s: "M.V." },
    "ton:exigeant": { t: "Le regard des plus jeunes se durcit.", s: "M.V." },
    "ton:encourageant": { t: "Quelques têtes se relèvent.", s: "M.V." },
    "ton:sec": { t: "Personne ne répond. Je ne suis pas sûr que ça passe.", s: "M.V." },
    "ton:detendu": { t: "L'ambiance se desserre, un peu trop peut-être.", s: "M.V." }
  },
  capitaine: "Laisser parler Yanis Colombet",
  banc2: {
    adversaire: "AS Verchamp",
    // Joueurs adverses : noms de démonstration seulement (fictifs).
    // Lacaze (ailier gauche de Verchamp, n° 11) joue du côté de notre couloir droit : il est à l'index 8 pour apparaître en bas du terrain.
    adverses: ["Dorian Weiss", "Ugo Perrin", "Samir Odile", "Kévin Landry", "Mattéo Lorge", "Yann Delorme", "Hervé Camus", "Tobias Reiner", "Bastien Lacaze", "Rodrigue Salin", "Évrard Marcq"],
    lacaze: "adv8",
    alerte: { minute: 34, t: "Verchamp reçoit seul dans notre couloir droit (3 fois).", s: "ym", bouton: "Ouvrir le réglage", reglage: "Serrer le couloir droit" },
    trop_tot: "Échantillon trop mince pour conclure.",
    consignes: ["Remonter le bloc", "Serrer le couloir droit", "Jouer plus simple", "Presser plus haut", "Garder le ballon"],
    delaiConsigne: "Le message arrive dans quelques secondes.",
    remplacants: [
      { id: "escarpit", etat: "prêt" }, { id: "valcourt", etat: "s'échauffe" }, { id: "lemoine", etat: "pas prêt" }
    ],
    synthese: ["Nous perdons trop de ballons dans notre tiers.", "Lacaze est seul trois fois.", "Chauvet s'éteint à droite."],
    actionsMiTemps: [
      { id: "discours", nom: "Discours", reponse: { t: "Le vestiaire écoute, Colombet relaie.", s: "M.V." } },
      { id: "tactique", nom: "Ajustement tactique", reponse: { t: "Je propose de resserrer le couloir droit et de jouer plus simple.", s: "M.V." } },
      { id: "individuel", nom: "Entretien individuel", reponse: { t: "Chauvet hoche la tête : il a compris, il le dit à sa façon.", s: "M.V." } },
      { id: "soins", nom: "Soins", reponse: { t: "Maury passe aux mains du docteur : il tiendra, mais pas 90 minutes.", s: "I.F." } }
    ],
    // Fil du match : courtes phrases datées, ajoutées à mesure que le temps passe (texte fictif, aucun moteur).
    fil: [
      { m: 3, t: "Coup d'envoi. Verchamp se replie en bloc bas." },
      { m: 9, t: "Rivoire de la tête sur un corner, au-dessus." },
      { m: 16, t: "Chauvet récupère haut, Orsini ne suit pas." },
      { m: 22, t: "Verchamp renvoie long, Colombet domine le duel." },
      { m: 29, t: "Lacaze file à droite de notre défense, Delvaux revient trop tard." },
      { m: 34, t: "Lacaze seul pour la troisième fois dans notre couloir droit." },
      { m: 43, t: "Belmont frappe de loin, le gardien repousse." },
      { m: 52, t: "Reprise. Valbrune presse un peu plus haut." },
      { m: 61, t: "Maury grimace après un appui, le docteur surveille." },
      { m: 70, t: "Pradier lance un appel en profondeur, hors-jeu." },
      { m: 78, t: "Chauvet tente sa chance de loin, juste à côté." },
      { m: 86, t: "Verchamp gagne du temps sur chaque touche." }
    ],
    // Score fictif de démonstration : AUCUN moteur.
    butDemo: { minute: 41, equipe: "ext" }
  }
};

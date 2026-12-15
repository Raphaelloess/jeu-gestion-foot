/* Les 10 messages de la boîte. Écrits comme de vrais mails.
   Marque [[id|texte]] = nom de joueur cliquable (fiche). Aucune règle ici. */
JG.donnees.messages = [
  { id: 1, de: "em", jour: "Mar.", heure: "08 h 12", date: "Mardi 15 déc. 2026, 8 h 12", objet: "Samedi, Verchamp : j'attends votre position", lu: false, decision: true,
    corps: [
      "Étienne,",
      "Je ne vais pas tourner autour : deux défaites de suite, dont une à domicile devant 6 400 personnes, ça se paie à la billetterie dès ce week-end. Les abonnés m'écrivent, et le conseil d'administration m'a demandé hier, très poliment, si nous tenions la trajectoire.",
      "Je vous demande trois choses avant jeudi 18 h. Un : me dire si [[valcourt|Valcourt]] jouera samedi, parce qu'on me dit qu'il est cuit. Deux : me confirmer que le dossier de l'ailier avance, Rivasol veut une réponse avant vendredi midi. Trois : une victoire contre Verchamp. Ce n'est pas une option, c'est ce qui me permet de défendre votre travail jeudi soir.",
      "Je reste disponible."
    ],
    signature: "Élodie Marchetaux, présidente", tape: true,
    reponses: ["Valcourt est à ménager, je vous le dis maintenant", "Je décide samedi matin, après la séance", "Je préfère qu'on en parle de vive voix jeudi"],
    lien: { ecran: "effectif", joueur: "valcourt", libelle: "Effectif, fiche Valcourt" } },
  { id: 2, de: "mv", jour: "Mar.", heure: "07 h 40", date: "Mardi 15 déc. 2026, 7 h 40", objet: "Valcourt : je le ménagerais samedi", lu: false, decision: true,
    corps: [
      "Patron,",
      "[[valcourt|Valcourt]] a mal repris hier : cinq matchs en quatre semaines, ça se voit aux courses de la fin de séance. Il fléchit après l'heure de jeu depuis trois semaines, vous l'avez vu comme moi à Brétigne. Je le mettrais sur le banc samedi et je le garderais pour la seconde période. [[orsini|Orsini]] peut tenir le milieu.",
      "[[maury|Maury]] me préoccupe aussi, mais derrière on n'a personne : [[aubanel|Aubanel]] est prêté et [[tavernier|Tavernier]] n'a pas le jeu de tête d'un axial. À vous de voir.",
      "Si vous voulez, je prépare la composition et je vous la soumets demain matin. Sinon, dites-moi et je range ma feuille.",
      "M.V.",
      "P.S. J'ai mis une croix au crayon à côté du nom de Valcourt."
    ],
    signature: null, postit: "Valcourt ? M.V.",
    boutons: [
      { libelle: "Déléguer la composition", effet: "Marc Valiot préparera la composition et vous la soumettra demain matin.", toast: "Marc Valiot préparera la composition." },
      { libelle: "Je décide moi-même", effet: "Rien n'est préparé.", toast: "Composition : vous décidez vous-même." }
    ],
    lien: { ecran: "fiche", joueur: "valcourt", libelle: "Fiche Valcourt" } },
  { id: 3, de: "if", jour: "Mar.", heure: "07 h 55", date: "Mardi 15 déc. 2026, 7 h 55", objet: "Point médical du mardi 15 décembre", lu: false, decision: false,
    corps: [
      "Étienne,",
      "Point médical, sans commentaire.",
      "[[saintaubry|Saint-Aubry]] : entorse de la cheville droite, lésion modérée. Course légère dans deux semaines environ. Retour à la compétition : 3 à 5 semaines. Risque de récidive à la reprise : moyen.",
      "[[maury|Maury]] : raideur des ischio-jambiers, fatigue accumulée. Apte. Je déconseille 90 minutes samedi.",
      "[[valcourt|Valcourt]] : pas de blessure. Charge cumulée élevée. Séance allégée recommandée mercredi.",
      "[[lemoine|Lemoine]] : douleur au mollet gauche, la même qu'en octobre. Surveillée.",
      "[[tavernier|Tavernier]] : fatigué, apte.",
      "Les autres sont aptes."
    ],
    signature: "Dr I. Ferrand", reponses: ["Bien noté, merci", "Je passe vous voir à l'infirmerie"],
    lien: { ecran: "effectif", libelle: "Effectif" } },
  { id: 4, de: "gt", jour: "Mar.", heure: "09 h 03", date: "Mardi 15 déc. 2026, 9 h 03", objet: "Rémi, et un petit mot entre amis", lu: false, decision: false,
    corps: [
      "Cher Étienne,",
      "Permettez-moi d'abord de vous dire à quel point Rémi vous est reconnaissant : jamais il n'avait été aussi bien dirigé, il me le répète à chaque appel. Voilà pourquoi je me permets, en toute amitié, de vous écrire.",
      "Vous avez sûrement entendu les échos : deux clubs de première division s'intéressent à lui, discrètement, comme il se doit. [[chauvet|Rémi]] ne veut pas partir, cela va sans dire. Mais un garçon de 22 ans qui progresse ainsi, il serait naturel que son contrat dise un peu mieux ce qu'il représente pour vous. Je pense à quelque chose de simple, de propre, qui rassurerait tout le monde, la présidente la première.",
      "Je suis à Valbrune jeudi. Un café ? Je connais un endroit.",
      "Bien à vous, très cordialement,"
    ],
    signature: "Gianni Tessaro", reponses: ["Proposer un rendez-vous jeudi", "Répondre qu'on en parlera en janvier", "Déléguer à Marc Valiot"],
    lien: { ecran: "fiche", joueur: "chauvet", libelle: "Fiche Chauvet" } },
  { id: 5, de: "pd", jour: "Mar.", heure: "08 h 30", date: "Mardi 15 déc. 2026, 8 h 30", objet: "Velasco (CA Rivasol) : mon rapport après la quatrième vue", lu: false, decision: false,
    corps: [
      "Patron,",
      "J'ai vu Velasco dimanche à Rivasol, et trois fois avant. Quatre vues en tout. Ce que je peux dire : bon dans les duels, il redouble d'efforts quand son équipe est menée, il centre des deux pieds. Ce que je ne sais pas encore : s'il tient 90 minutes à notre rythme, et comment il réagit quand on le siffle. Je suis à moitié sûr de mon coup.",
      "Pour un ailier droit, avec [[saintaubry|Saint-Aubry]] absent, c'est le profil qui nous manque. Rivasol a fini par répondre : ils demandent 1 460 000 €. J'ai mis le dossier en lien."
    ],
    signature: "Paul Dessange", reponses: ["Poursuivre la négociation", "Attendre une cinquième vue"],
    lien: { ecran: "recrutement", cible: "velasco", libelle: "Recrutement, rapport Velasco" } },
  { id: 6, de: "yc", jour: "Lun.", heure: "18 h 20", date: "Lundi 14 déc. 2026, 18 h 20", objet: "Le groupe", lu: true, decision: false,
    corps: [
      "Coach,",
      "Je vous écris plutôt que d'en parler devant tout le monde. Après Brétigne, le bus est resté très silencieux, ce n'est pas bon signe. Les anciens pensent qu'on joue trop long. Les jeunes se demandent pourquoi [[pradier|Pradier]] n'a eu que dix-neuf minutes. Je ne dis pas que c'est juste, je dis ce que j'entends.",
      "Si vous voulez, je peux dire un mot à l'équipe avant samedi. Dites-moi.",
      "Yanis"
    ],
    signature: null, reponses: ["Oui, dites un mot avant samedi", "Merci, je m'en charge moi-même"],
    lien: { ecran: "causerie", libelle: "Causerie (samedi)" } },
  { id: 7, de: "ym", jour: "Lun.", heure: "21 h 05", date: "Lundi 14 déc. 2026, 21 h 05", objet: "Synthèse Brétigne : trois constats", lu: true, decision: false,
    corps: [
      "Synthèse de Brétigne, trois constats.",
      "1. Nous avons perdu la plupart de nos ballons dans notre propre tiers, surtout sur la relance de [[maury|Maury]] vers [[valcourt|Valcourt]].",
      "2. L'ailier gauche de Brétigne s'est trouvé seul trois fois dans le dos de [[delvaux|Delvaux]] avant l'heure de jeu.",
      "3. Nos centres ont rapporté peu : nous n'étions que trois dans la surface quand le ballon arrivait.",
      "Un seul match : à lire avec prudence."
    ],
    signature: "Y. Morin, analyste", reponses: ["Bien reçu, on en reparle mercredi"],
    lien: { ecran: "effectif", libelle: "Effectif" } },
  { id: 8, de: "wh", jour: "Lun.", heure: "14 h 20", date: "Lundi 14 déc. 2026, 14 h 20", objet: "Jules Pradier : une date", lu: true, decision: false,
    corps: [
      "Monsieur Carvalle,",
      "[[pradier|Jules]] a 18 ans, il marque en réserve, et il ne joue qu'une demi-heure par quinzaine. Je ne demande pas de promesse, je demande une date. À défaut, deux clubs de D2 sont prêts à le prendre en prêt dès janvier, et je ne vous cache pas que la famille y réfléchit. Réponse avant Noël."
    ],
    signature: "W. Haverkamp", reponses: ["Lui donner du temps de jeu samedi", "Proposer un prêt à son agent", "Ne pas répondre"],
    lien: { ecran: "fiche", joueur: "pradier", libelle: "Fiche Pradier" } },
  { id: 9, de: "tw", jour: "Lun.", heure: "17 h 10", date: "Lundi 14 déc. 2026, 17 h 10", objet: "Charge de la semaine", lu: true, decision: false,
    corps: [
      "Étienne,",
      "À Brétigne, le groupe a couru plus que sur les trois matchs précédents. La charge de la semaine est déjà lourde. Je propose de ramener la séance de mercredi matin de forte à normale pour tout le monde, et de garder forte pour les attaquants seuls. Je vous laisse décider.",
      "T. Wrona"
    ],
    signature: null, reponses: ["D'accord, normale pour tous sauf les attaquants", "Je garde la séance telle quelle"],
    lien: { ecran: "entrainement", libelle: "Entraînement" } },
  { id: 10, de: "cr", jour: "Lun.", heure: "11 h 30", date: "Lundi 14 déc. 2026, 11 h 30", objet: "Un entretien jeudi ?", lu: true, decision: false,
    corps: [
      "Monsieur Carvalle,",
      "Après deux défaites, mes lecteurs aimeraient vous entendre. Quinze minutes jeudi à 17 h, au centre d'entraînement. Je vous poserai deux questions : l'absence de Saint-Aubry et la recherche d'un ailier. Je tiendrai compte de ce que vous direz, et seulement de cela."
    ],
    signature: "Camille Rouvier, La Gazette du Sud", reponses: ["Accepter jeudi", "Déléguer à Marc Valiot (presse)", "Refuser poliment"],
    lien: { ecran: "calendrier", libelle: "Calendrier" } }
];

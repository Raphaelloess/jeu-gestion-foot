// La visionneuse d'un match. Elle lit le journal rangé dans la page et le dessine.
// Elle ne simule rien : entre deux pas, elle trace la position intermédiaire, en ligne droite, et c'est tout.
// Aucune bibliothèque, aucune adresse : tout ce qu'il lui faut est dans cette page.
(function () {
  "use strict";

  // Les tailles du dessin. Ce ne sont pas des réglages du jeu : rien ici ne change un match.
  var DESSIN = {
    vitesses: [1, 2, 4, 8, 16, 32, 64],
    saut_des_fleches_en_secondes: 5,
    duree_de_la_marque_en_secondes: 2,
    // Le cône du tir est tracé pendant cette durée avant le tir, puis au tir (outil de diagnostic, aucun réglage du match).
    duree_du_cone_en_secondes: 1,
    // Part de la plus grande dimension du terrain : les pastilles gardent la même taille à l'écran
    // sur un terrain réduit.
    part_du_rayon_des_pastilles: 0.0105,
    part_du_trait: 1 / 700,
    // Les tracés des Lois du jeu, en centimètres. Ils ne sont dessinés que si le terrain est assez
    // grand pour les contenir : sur un terrain réduit, on ne voit que le bord, la ligne médiane et le rond.
    surface_profondeur: 1650, surface_largeur: 4032,
    surface_de_but_profondeur: 550, surface_de_but_largeur: 1832,
    point_de_reparation: 1100, rond_central: 915, but_largeur: 732,
    // Les abords et le filet (R91, R92, R96), en centimètres. Le journal n'écrit PAS ces deux valeurs
    // (ni dans l'en-tête ni ailleurs) : elles recopient les réglages « hors_terrain.marge » (6 m) et
    // « hors_terrain.profondeur_filet » (2 m) du fichier des réglages du moteur (dossier donnees/reglages). Si l'équilibrage les change,
    // il faut les changer ici aussi, tant que le moteur ne les écrit pas dans l'en-tête.
    abords_hors_terrain: 600, profondeur_du_filet: 200,
    // Un peu d'air au-delà de la limite des abords, pour que le ballon arrêté sur la limite reste entier.
    air_autour_des_abords: 100,
    // Le moteur saute d'une période à l'autre en un pas (R96) : la page tient la lecture sur le panneau.
    pause_du_panneau_en_millisecondes: 3000
  };
  var COULEURS = {
    lignes: "#ffffff",
    A: { fond: "#0d47a1", bord: "#ffffff", texte: "#ffffff", mot: "ronds bleus" },
    B: { fond: "#ffb300", bord: "#1b1b1b", texte: "#1b1b1b", mot: "carrés jaunes" },
    ballon: "#ffffff", bord_du_ballon: "#000000", marque: "#ff1744"
  };

  try {
    demarrer();
  } catch (e) {
    window.montrerLErreur(e && e.message ? e.message : String(e));
  }

  function demarrer() {
    function element(id) {
      var e = document.getElementById(id);
      if (!e) { throw new Error("l'élément « " + id + " » manque dans la page."); }
      return e;
    }

    // ------------------------------------------------------------------ l'en-tête
    var entete = JSON.parse(element("donnees-entete").textContent);
    var pasParSeconde = Number(entete.pas_par_seconde);
    if (!(pasParSeconde > 0)) { throw new Error("l'en-tête ne donne pas le nombre de pas par seconde."); }
    if (!entete.terrain) { throw new Error("l'en-tête ne donne pas les dimensions du terrain."); }
    var longueur = Math.round(Number(entete.terrain.longueur) * 100);
    var largeur = Math.round(Number(entete.terrain.largeur) * 100);
    if (!(longueur > 0 && largeur > 0)) { throw new Error("l'en-tête ne donne pas les dimensions du terrain."); }
    if (!entete.equipes || !entete.equipes.A || !entete.equipes.B) { throw new Error("l'en-tête ne donne pas les deux équipes."); }

    function lireEquipe(cle) {
      var e = entete.equipes[cle];
      var numeros = [];
      for (var i = 0; i < e.joueurs.length; i++) { numeros.push(e.joueurs[i].numero); }
      return { cle: cle, nom: String(e.nom), numeros: numeros };
    }
    var equipes = [lireEquipe("A"), lireEquipe("B")];
    var nombreDeJoueurs = equipes[0].numeros.length + equipes[1].numeros.length;

    // ------------------------------------------------------------------ les positions
    // Une ligne par trame : le pas sur quatre octets, puis, en centimètres entiers, le ballon (x, y,
    // hauteur) et chaque joueur (x, y) dans l'ordre de l'en-tête, équipe A puis équipe B.
    var blocDesTrames = element("donnees-trames");
    var octetsParValeur = Number(blocDesTrames.getAttribute("data-octets-par-valeur"));
    var valeurAbsente = Number(blocDesTrames.getAttribute("data-valeur-absente"));
    if (octetsParValeur !== 2 && octetsParValeur !== 4) { throw new Error("la page ne dit pas comment les positions sont rangées."); }
    var parTrame = 3 + 2 * nombreDeJoueurs;
    var lignes = blocDesTrames.textContent.split("\n");
    var textes = [];
    var i;
    for (i = 0; i < lignes.length; i++) { if (lignes[i].length > 0) { textes.push(lignes[i]); } }
    lignes = null;
    var nombreDeTrames = textes.length;
    var valeurs = octetsParValeur === 2 ? new Int16Array(nombreDeTrames * parTrame) : new Int32Array(nombreDeTrames * parTrame);
    var pasDesTrames = new Int32Array(nombreDeTrames);
    var dejaTriees = true;
    for (i = 0; i < nombreDeTrames; i++) {
      var brut = window.atob(textes[i]);
      if (brut.length !== 4 + parTrame * octetsParValeur) {
        throw new Error("la trame numéro " + (i + 1) + " n'a pas la longueur attendue (" + brut.length + " octets au lieu de " + (4 + parTrame * octetsParValeur) + ").");
      }
      pasDesTrames[i] = brut.charCodeAt(0) | (brut.charCodeAt(1) << 8) | (brut.charCodeAt(2) << 16) | (brut.charCodeAt(3) << 24);
      if (i > 0 && pasDesTrames[i] < pasDesTrames[i - 1]) { dejaTriees = false; }
      var depart = i * parTrame;
      var o = 4;
      var k;
      if (octetsParValeur === 2) {
        // Le tableau d'entiers sur deux octets remet lui-même le signe.
        for (k = 0; k < parTrame; k++, o += 2) { valeurs[depart + k] = brut.charCodeAt(o) | (brut.charCodeAt(o + 1) << 8); }
      } else {
        for (k = 0; k < parTrame; k++, o += 4) {
          valeurs[depart + k] = brut.charCodeAt(o) | (brut.charCodeAt(o + 1) << 8) | (brut.charCodeAt(o + 2) << 16) | (brut.charCodeAt(o + 3) << 24);
        }
      }
    }
    textes = null;

    // Les ajouts que certains moteurs font aux trames (état du ballon, porteur, motif et geste de chaque joueur), rangés comme
    // les positions : une ligne par trame. Un bloc vide veut dire que le journal n'en porte aucun.
    // Codes : 0 = le journal n'a pas ce champ, 1 = le champ vaut null, 2 et plus = un texte de la table.
    var lignesDeDetails = [];
    var brutsDeDetails = element("donnees-details").textContent.split("\n");
    for (i = 0; i < brutsDeDetails.length; i++) { if (brutsDeDetails[i].length > 0) { lignesDeDetails.push(brutsDeDetails[i]); } }
    brutsDeDetails = null;
    var textesDeDetails = [];
    var parDetail = 3 + 2 * nombreDeJoueurs;
    var details = null;
    if (lignesDeDetails.length > 0) {
      textesDeDetails = JSON.parse(lignesDeDetails[0]);
      if (lignesDeDetails.length - 1 !== nombreDeTrames) { throw new Error("les détails des trames ne sont pas aussi nombreux que les trames."); }
      details = new Uint8Array(nombreDeTrames * parDetail);
      for (i = 1; i < lignesDeDetails.length; i++) {
        var brutD = window.atob(lignesDeDetails[i]);
        if (brutD.length !== parDetail) { throw new Error("la ligne de détails numéro " + i + " n'a pas la longueur attendue."); }
        for (var kd = 0; kd < parDetail; kd++) { details[(i - 1) * parDetail + kd] = brutD.charCodeAt(kd); }
      }
    }
    lignesDeDetails = null;
    // undefined : le journal n'a pas ce champ ; null : il vaut null ; sinon le texte.
    function texteDuCode(code) { return code === 0 ? undefined : (code === 1 ? null : textesDeDetails[code - 2]); }
    function detailDe(trameRangee, k) { return details === null ? undefined : texteDuCode(details[trameRangee * parDetail + k]); }

    // La page ne suppose pas que les trames arrivent dans l'ordre des pas : elle les range elle-même.
    var ordre = null;
    if (!dejaTriees) {
      ordre = [];
      for (i = 0; i < nombreDeTrames; i++) { ordre.push(i); }
      ordre.sort(function (a, b) { return (pasDesTrames[a] - pasDesTrames[b]) || (a - b); });
    }
    function rang(j) { return ordre ? ordre[j] : j; }
    function pasDeLaTrame(j) { return pasDesTrames[rang(j)]; }

    // L'horloge de jeu effectif : les pas où le ballon est « tenu » ou « libre » (pas « mort », pas « absent »).
    // Elle ne se calcule que si le journal donne l'état du ballon.
    function ballonEnJeu(j) { var etat = detailDe(rang(j), 0); return etat === "tenu" || etat === "libre"; }
    var jeuEffectif = null;
    if (details !== null && nombreDeTrames > 0) {
      var etatDonne = false;
      for (i = 0; i < nombreDeTrames; i++) { if (typeof detailDe(rang(i), 0) === "string") { etatDonne = true; break; } }
      if (etatDonne) {
        jeuEffectif = new Float64Array(nombreDeTrames);
        for (i = 1; i < nombreDeTrames; i++) {
          jeuEffectif[i] = jeuEffectif[i - 1] + (ballonEnJeu(i) ? pasDeLaTrame(i) - pasDeLaTrame(i - 1) : 0);
        }
      }
    }

    // ------------------------------------------------------------------ les événements
    // La page trie elle-même les événements par pas : le journal ne les écrit pas toujours dans l'ordre.
    // Elle ne lit que les champs communs (pas, genre, joueur, equipe, position, issue) et ignore les autres.
    var evenements = [];
    var lignesDEvenements = element("donnees-evenements").textContent.split("\n");
    for (i = 0; i < lignesDEvenements.length; i++) {
      if (lignesDEvenements[i].length === 0) { continue; }
      var ev = JSON.parse(lignesDEvenements[i]);
      if (typeof ev.pas !== "number") { throw new Error("l'événement numéro " + (evenements.length + 1) + " n'a pas de pas."); }
      ev.rang_dans_le_journal = evenements.length;
      evenements.push(ev);
    }
    lignesDEvenements = null;
    evenements.sort(function (a, b) { return (a.pas - b.pas) || (a.rang_dans_le_journal - b.rang_dans_le_journal); });

    // Les phases annoncées par le journal, et le sens d'attaque de chaque « debut_de_periode » qui en porte un
    // (les équipes changent de côté à la mi-temps : le sens se lit à chaque période, jamais une fois pour toutes).
    var phases = [];
    var periodes = [];
    for (i = 0; i < evenements.length; i++) {
      if (evenements[i].genre === "phase") { phases.push(evenements[i]); }
      if (evenements[i].genre === "debut_de_periode" && evenements[i].sens && typeof evenements[i].sens.A === "number") {
        periodes.push({ pas: evenements[i].pas, sens: evenements[i].sens.A });
      }
    }
    // Le sens d'attaque de l'équipe A au pas donné : celui de la dernière période commencée ;
    // avant la première, celui de la première ; null si le journal n'en donne aucun.
    function sensAu(pas) {
      if (periodes.length === 0) { return null; }
      var sens = periodes[0].sens;
      for (var k = 0; k < periodes.length; k++) { if (periodes[k].pas <= pas) { sens = periodes[k].sens; } else { break; } }
      return sens;
    }

    var dernierPas = 0;
    if (nombreDeTrames > 0) { dernierPas = pasDeLaTrame(nombreDeTrames - 1); }
    if (evenements.length > 0 && evenements[evenements.length - 1].pas > dernierPas) { dernierPas = evenements[evenements.length - 1].pas; }

    // ------------------------------------------------------------------ le terrain
    var svg = element("terrain");
    var espace = svg.namespaceURI;
    function forme(nom, attributs, parent) {
      var e = document.createElementNS(espace, nom);
      for (var cle in attributs) {
        if (Object.prototype.hasOwnProperty.call(attributs, cle)) { e.setAttribute(cle, String(attributs[cle])); }
      }
      (parent || svg).appendChild(e);
      return e;
    }

    var grand = Math.max(longueur, largeur);
    var marge = DESSIN.abords_hors_terrain + DESSIN.air_autour_des_abords;
    var trait = grand * DESSIN.part_du_trait;
    var demiLongueur = longueur / 2;
    var demiLargeur = largeur / 2;
    svg.setAttribute("viewBox", [-demiLongueur - marge, -demiLargeur - marge, longueur + 2 * marge, largeur + 2 * marge].join(" "));

    // Les abords : la zone où le ballon sorti et le joueur qui va le chercher peuvent aller (limite de R91).
    var abords = DESSIN.abords_hors_terrain;
    forme("rect", { x: -demiLongueur - abords, y: -demiLargeur - abords, width: longueur + 2 * abords, height: largeur + 2 * abords,
      fill: "#1b5e20", stroke: "#a5d6a7", "stroke-width": trait, "stroke-dasharray": trait * 6 + " " + trait * 4, id: "abords" });
    var lignesDuTerrain = forme("g", { id: "lignes", fill: "none", stroke: COULEURS.lignes, "stroke-width": trait });
    forme("rect", { x: -demiLongueur, y: -demiLargeur, width: longueur, height: largeur }, lignesDuTerrain);
    forme("line", { x1: 0, y1: -demiLargeur, x2: 0, y2: demiLargeur }, lignesDuTerrain);
    forme("circle", { cx: 0, cy: 0, r: Math.min(DESSIN.rond_central, largeur / 4) }, lignesDuTerrain);
    forme("circle", { cx: 0, cy: 0, r: trait * 1.5, fill: COULEURS.lignes }, lignesDuTerrain);
    var assezGrand = largeur >= DESSIN.surface_largeur * 1.2 && longueur >= DESSIN.surface_profondeur * 4;
    if (assezGrand) {
      for (var cote = -1; cote <= 1; cote += 2) {
        var ligneDeBut = cote * demiLongueur;
        forme("rect", { x: Math.min(ligneDeBut, ligneDeBut - cote * DESSIN.surface_profondeur), y: -DESSIN.surface_largeur / 2,
          width: DESSIN.surface_profondeur, height: DESSIN.surface_largeur }, lignesDuTerrain);
        forme("rect", { x: Math.min(ligneDeBut, ligneDeBut - cote * DESSIN.surface_de_but_profondeur), y: -DESSIN.surface_de_but_largeur / 2,
          width: DESSIN.surface_de_but_profondeur, height: DESSIN.surface_de_but_largeur }, lignesDuTerrain);
        forme("circle", { cx: ligneDeBut - cote * DESSIN.point_de_reparation, cy: 0, r: trait * 1.5, fill: COULEURS.lignes }, lignesDuTerrain);
        // Le filet : profond de 2 m derrière la ligne, large entre les poteaux, quadrillé pour se distinguer des abords.
        var xFilet = Math.min(ligneDeBut, ligneDeBut + cote * DESSIN.profondeur_du_filet);
        forme("rect", { x: xFilet, y: -DESSIN.but_largeur / 2, width: DESSIN.profondeur_du_filet, height: DESSIN.but_largeur,
          fill: "#ffffff", "fill-opacity": 0.18, "class": "filet" }, lignesDuTerrain);
        for (var maille = 50; maille < DESSIN.profondeur_du_filet; maille += 50) {
          forme("line", { x1: xFilet + maille, y1: -DESSIN.but_largeur / 2, x2: xFilet + maille, y2: DESSIN.but_largeur / 2, "stroke-opacity": 0.5 }, lignesDuTerrain);
        }
        for (var maille2 = -DESSIN.but_largeur / 2 + 61; maille2 < DESSIN.but_largeur / 2; maille2 += 61) {
          forme("line", { x1: xFilet, y1: maille2, x2: xFilet + DESSIN.profondeur_du_filet, y2: maille2, "stroke-opacity": 0.5 }, lignesDuTerrain);
        }
      }
    }

    // ------------------------------------------------------------------ les pastilles et le ballon
    var rayon = grand * DESSIN.part_du_rayon_des_pastilles;
    var situation = entete.situation || null;
    var affichage = situation && situation.affichage ? situation.affichage : {};
    // Hors situation, la hauteur du ballon reste affichée comme sur la page du socle ; une situation décide.
    var montrerLaHauteur = !situation || affichage.hauteur_du_ballon === true;

    // Les calques : un groupe par calque, caché tant que la case n'est pas cochée, sous les pastilles.
    // Un calque n'existe que si l'en-tête porte de quoi le dessiner.
    var zonesDuJournal = entete.zones && entete.zones.x && entete.zones.y ? entete.zones : null;
    var carteDuJournal = entete.carte_de_valeur || null;
    var lignesDefensives = [];
    for (var qe = 0; qe < equipes.length; qe++) {
      var enteteDeLEquipe = entete.equipes[equipes[qe].cle];
      if (enteteDeLEquipe.ligne_defensive && enteteDeLEquipe.ligne_defensive.length > 0) {
        lignesDefensives.push({ cle: equipes[qe].cle, nom: equipes[qe].nom, membres: enteteDeLEquipe.ligne_defensive,
          meneur: typeof enteteDeLEquipe.meneur_ligne === "number" ? enteteDeLEquipe.meneur_ligne : null, trace: null });
      }
    }
    var calqueDeLaValeur = forme("g", { id: "calque-valeur", display: "none" });
    var calqueDesZones = forme("g", { id: "calque-zones", display: "none", fill: "none", "stroke-width": trait * 1.5 });
    var calqueDeLaLigne = forme("g", { id: "calque-ligne", display: "none", fill: "none" });
    var valeurVisible = false;
    // Le cône du tir : le triangle tireur-poteaux, en pointillé. Deux tracés superposés (un noir plus épais sous un blanc)
    // pour qu'il se lise sur le vert du terrain quel que soit le thème clair ou sombre de la page.
    var calqueDuCone = forme("g", { id: "calque-cone", display: "none", fill: "none" });
    var pointilleDuCone = trait * 10 + " " + trait * 7;
    var coneHalo = forme("polygon", { points: "", fill: "none", stroke: "#000000", "stroke-width": trait * 5,
      "stroke-dasharray": pointilleDuCone, display: "none" }, calqueDuCone);
    var coneTrace = forme("polygon", { points: "", fill: "#ffffff", "fill-opacity": 0.14, stroke: "#ffffff", "stroke-width": trait * 2.5,
      "stroke-dasharray": pointilleDuCone, display: "none" }, calqueDuCone);
    var coneVisible = false;
    var sensDeLaValeurDessinee;   // undefined tant que rien n'est dessiné
    var ligneDefensiveVisible = false;
    if (zonesDuJournal) {
      var xs = zonesDuJournal.x;
      var ys = zonesDuJournal.y;
      var kz;
      for (kz = 0; kz < xs.length; kz++) {
        forme("line", { x1: Math.round(xs[kz] * 100), y1: -demiLargeur, x2: Math.round(xs[kz] * 100), y2: demiLargeur, stroke: "#ffeb3b" }, calqueDesZones);
      }
      for (kz = 0; kz < ys.length; kz++) {
        forme("line", { x1: -demiLongueur, y1: Math.round(ys[kz] * 100), x2: demiLongueur, y2: Math.round(ys[kz] * 100), stroke: "#ffeb3b" }, calqueDesZones);
      }
      if (typeof zonesDuJournal.limite_relance === "number") {
        var relance = Math.round(zonesDuJournal.limite_relance * 100);
        var pointille = { y1: -demiLargeur, y2: demiLargeur, stroke: "#ff9100", "stroke-dasharray": trait * 8 + " " + trait * 6 };
        forme("line", { x1: -demiLongueur + relance, x2: -demiLongueur + relance, y1: pointille.y1, y2: pointille.y2, stroke: pointille.stroke, "stroke-dasharray": pointille["stroke-dasharray"] }, calqueDesZones);
        forme("line", { x1: demiLongueur - relance, x2: demiLongueur - relance, y1: pointille.y1, y2: pointille.y2, stroke: pointille.stroke, "stroke-dasharray": pointille["stroke-dasharray"] }, calqueDesZones);
      }
    }
    for (var ql = 0; ql < lignesDefensives.length; ql++) {
      lignesDefensives[ql].trace = forme("polyline", { points: "", stroke: "#ff9100", "stroke-width": trait * 3 }, calqueDeLaLigne);
    }
    // La carte de valeur de R34, recopiée telle quelle : max × (1 − d / portée)², jamais sous le plancher.
    // d est la distance au centre du but adverse de l'équipe A ; sans sens d'attaque dans le journal,
    // on montre la valeur autour des deux buts.
    function dessinerLaValeur(sensDAttaque) {
      while (calqueDeLaValeur.firstChild) { calqueDeLaValeur.removeChild(calqueDeLaValeur.firstChild); }
      sensDeLaValeurDessinee = sensDAttaque;
      var maxi = Number(carteDuJournal.max);
      var portee = Number(carteDuJournal.portee) * 100;
      var plancher = Number(carteDuJournal.plancher);
      var colonnes = 42;
      var rangees = 28;
      var largeurDeCase = longueur / colonnes;
      var hauteurDeCase = largeur / rangees;
      for (var cy = 0; cy < rangees; cy++) {
        for (var cx = 0; cx < colonnes; cx++) {
          var px = -demiLongueur + (cx + 0.5) * largeurDeCase;
          var py = -demiLargeur + (cy + 0.5) * hauteurDeCase;
          var d;
          if (sensDAttaque === null) {
            d = Math.min(Math.hypot(px - demiLongueur, py), Math.hypot(px + demiLongueur, py));
          } else {
            d = Math.hypot(px - sensDAttaque * demiLongueur, py);
          }
          var reste = portee > 0 ? Math.max(0, 1 - d / portee) : 0;
          var v = Math.max(plancher, maxi * reste * reste);
          var opacite = maxi > 0 ? Math.min(Math.max(v / maxi, 0), 1) * 0.7 : 0;
          forme("rect", { x: -demiLongueur + cx * largeurDeCase, y: -demiLargeur + cy * hauteurDeCase,
            width: largeurDeCase + 1, height: hauteurDeCase + 1, fill: "#000000", "fill-opacity": opacite.toFixed(3) }, calqueDeLaValeur);
        }
      }
    }
    var marque = forme("circle", { id: "marque", cx: 0, cy: 0, r: rayon * 1.8, fill: "none", stroke: COULEURS.marque, "stroke-width": trait * 2, display: "none" });
    var pastilles = [];
    var cles = [];
    var anneaux = [];
    var positionsAffichees = [];
    var designee = -1;
    function auClicSurUnePastille(indice) { return function () { designee = designee === indice ? -1 : indice; dessiner(); }; }
    if (nombreDeTrames > 0) {
      for (var e = 0; e < equipes.length; e++) {
        var couleurs = COULEURS[equipes[e].cle];
        for (var j = 0; j < equipes[e].numeros.length; j++) {
          var g = forme("g", { "class": "joueur equipe-" + equipes[e].cle.toLowerCase(), "data-numero": equipes[e].numeros[j] });
          // L'équipe A en ronds, l'équipe B en carrés : la forme distingue les équipes autant que la couleur.
          if (equipes[e].cle === "A") {
            forme("circle", { cx: 0, cy: 0, r: rayon, fill: couleurs.fond, stroke: couleurs.bord, "stroke-width": trait }, g);
          } else {
            forme("rect", { x: -rayon, y: -rayon, width: 2 * rayon, height: 2 * rayon, fill: couleurs.fond, stroke: couleurs.bord, "stroke-width": trait }, g);
          }
          var cleDeLaPastille = equipes[e].cle + equipes[e].numeros[j];
          var anneauDeLaLigne = forme("circle", { cx: 0, cy: 0, r: rayon * 1.3, fill: "none", stroke: "#ff9100", "stroke-width": trait * 3, display: "none" }, g);
          var anneauDuMeneur = forme("circle", { cx: 0, cy: 0, r: rayon * 1.6, fill: "none", stroke: "#ff9100", "stroke-width": trait * 3, display: "none" }, g);
          // Contour épais d'un défenseur dans le cône : noir dessous, blanc dessus, bien plus large que le trait des pastilles.
          var anneauDuConeNoir = forme("circle", { cx: 0, cy: 0, r: rayon * 1.45, fill: "none", stroke: "#000000", "stroke-width": trait * 8, display: "none" }, g);
          var anneauDuConeBlanc = forme("circle", { cx: 0, cy: 0, r: rayon * 1.45, fill: "none", stroke: "#ffffff", "stroke-width": trait * 4, display: "none" }, g);
          var anneauDeLaDesignation = forme("circle", { cx: 0, cy: 0, r: rayon * 1.95, fill: "none", stroke: "#00e5ff", "stroke-width": trait * 3.5, display: "none" }, g);
          g.setAttribute("style", "cursor: pointer");
          g.setAttribute("data-cle", cleDeLaPastille);
          var numero = forme("text", { x: 0, y: 0, dy: "0.35em", "text-anchor": "middle", "font-size": rayon * 1.25, "font-weight": "bold",
            "font-family": "-apple-system, Helvetica, Arial, sans-serif", fill: couleurs.texte }, g);
          numero.textContent = String(equipes[e].numeros[j]);
          pastilles.push(g);
          cles.push(cleDeLaPastille);
          anneaux.push({ ligne: anneauDeLaLigne, meneur: anneauDuMeneur, designation: anneauDeLaDesignation, cone: [anneauDuConeNoir, anneauDuConeBlanc] });
          g.addEventListener("click", auClicSurUnePastille(pastilles.length - 1));
        }
      }
    }
    if (affichage.pastille && affichage.pastille.equipe) {
      designee = cles.indexOf(String(affichage.pastille.equipe) + affichage.pastille.numero);
    }
    var ballon = null;
    var rondDuBallon = null;
    var rayonDuBallon = rayon * 0.55;
    if (nombreDeTrames > 0) {
      ballon = forme("g", { id: "ballon" });
      rondDuBallon = forme("circle", { cx: 0, cy: 0, r: rayonDuBallon, fill: COULEURS.ballon, stroke: COULEURS.bord_du_ballon, "stroke-width": trait }, ballon);
    }

    // Le panneau « Mi-temps » / « Fin du match » (R96), posé au-dessus de tout, caché hors de ces moments.
    var panneau = forme("g", { id: "panneau", display: "none" });
    forme("rect", { x: -grand * 0.2, y: -grand * 0.05, width: grand * 0.4, height: grand * 0.1, fill: "#000000", "fill-opacity": 0.75, stroke: "#ffffff", "stroke-width": trait }, panneau);
    var texteDuPanneau = forme("text", { x: 0, y: 0, dy: "0.35em", "text-anchor": "middle", "font-size": grand * 0.04, "font-weight": "bold",
      "font-family": "-apple-system, Helvetica, Arial, sans-serif", fill: "#ffffff" }, panneau);
    // Fins de période lues dans le journal : le pas, et le pas du début de la période suivante s'il y en a une.
    var pausesDuJeu = [];
    for (i = 0; i < evenements.length; i++) {
      if (evenements[i].genre === "fin_de_periode") { pausesDuJeu.push({ fin: evenements[i].pas, reprise: null }); }
      if (evenements[i].genre === "debut_de_periode" && pausesDuJeu.length > 0 && pausesDuJeu[pausesDuJeu.length - 1].reprise === null
          && evenements[i].pas >= pausesDuJeu[pausesDuJeu.length - 1].fin) {
        pausesDuJeu[pausesDuJeu.length - 1].reprise = evenements[i].pas;
      }
    }
    // Ce que le panneau dit au pas donné : null, « Mi-temps » ou « Fin du match ».
    function panneauAu(pas) {
      for (var k = 0; k < pausesDuJeu.length; k++) {
        var pause = pausesDuJeu[k];
        if (pas >= pause.fin && (pause.reprise === null || pas < pause.reprise)) {
          return pause.reprise === null ? "Fin du match" : "Mi-temps";
        }
      }
      return null;
    }

    // ------------------------------------------------------------------ les textes fixes
    function enMetres(cm) { return (cm / 100).toFixed(2).replace(".", ","); }
    function deuxChiffres(nombre) { return nombre < 10 ? "0" + nombre : String(nombre); }
    function horlogeDe(pas) {
      var secondes = Math.floor(pas / pasParSeconde);
      return deuxChiffres(Math.floor(secondes / 60)) + ":" + deuxChiffres(secondes % 60);
    }
    function pluriel(nombre, mot) { return nombre + " " + mot + (nombre > 1 ? "s" : ""); }

    // La ligne de présentation se déduit du journal ouvert : la fabrique de la page a compté les joueurs
    // vus dans au moins une trame (l'en-tête, lui, porte la feuille d'équipe entière) et noté si le ballon
    // est « absent » à toutes les trames. Elle ne s'écrit jamais d'après un nombre supposé.
    var ligneDePresentation = element("legende");
    function joueursPresentes(attribut) {
      var nombre = Number(ligneDePresentation.getAttribute(attribut));
      if (ligneDePresentation.getAttribute(attribut) === null || !(nombre >= 0)) { throw new Error("la page ne dit pas combien de joueurs le journal montre."); }
      return nombre;
    }
    function presentationDeLEquipe(equipe, nombre, mot) {
      return nombre === 0 ? equipe.nom + " : aucun joueur. " : equipe.nom + " : " + pluriel(nombre, "joueur") + ", " + mot + ". ";
    }
    ligneDePresentation.textContent =
      presentationDeLEquipe(equipes[0], joueursPresentes("data-joueurs-a"), COULEURS.A.mot) +
      presentationDeLEquipe(equipes[1], joueursPresentes("data-joueurs-b"), COULEURS.B.mot) +
      (ligneDePresentation.getAttribute("data-ballon") === "absent" ? "" : "Ballon : rond blanc. ") +
      "Terrain : " + enMetres(longueur) + " m sur " + enMetres(largeur) + " m. " +
      pasParSeconde + " pas par seconde. " + pluriel(nombreDeTrames, "trame") + " dans le journal.";

    if (nombreDeTrames === 0) {
      var avis = element("avis");
      avis.textContent = "Ce journal ne contient aucune position (match écrit sans positions, ou moteur qui n'en fournit pas) : " +
        "il n'y a ni joueurs ni ballon à dessiner. Seuls les événements sont montrés.";
      avis.hidden = false;
    }

    // ------------------------------------------------------------------ la liste des événements
    var liste = element("evenements");
    var lignesDeLaListe = [];
    function nomDeLEquipe(cle) {
      for (var q = 0; q < equipes.length; q++) { if (equipes[q].cle === cle) { return equipes[q].nom; } }
      return String(cle);
    }
    function libelle(evenement) {
      if (evenement.genre === "anomalie_technique") {
        // Une action refusée par le moteur : on la lit en clair, avec l'action et la raison que le journal donne.
        var phrase = horlogeDe(evenement.pas) + "  ANOMALIE TECHNIQUE";
        if (evenement.equipe !== null && evenement.equipe !== undefined) { phrase += " · " + nomDeLEquipe(evenement.equipe); }
        if (evenement.joueur !== null && evenement.joueur !== undefined) { phrase += " n° " + evenement.joueur; }
        phrase += " : action";
        if (evenement.action !== null && evenement.action !== undefined) { phrase += " « " + evenement.action + " »"; }
        phrase += evenement.issue === "refusee" ? " refusée" : (evenement.issue ? " (issue " + evenement.issue + ")" : "");
        if (evenement.raison !== null && evenement.raison !== undefined) { phrase += ", raison : " + evenement.raison; }
        return phrase;
      }
      var texte = horlogeDe(evenement.pas) + "  " + String(evenement.genre);
      if (evenement.equipe !== null && evenement.equipe !== undefined) { texte += " · " + nomDeLEquipe(evenement.equipe); }
      if (evenement.joueur !== null && evenement.joueur !== undefined) { texte += " n° " + evenement.joueur; }
      if (evenement.issue !== null && evenement.issue !== undefined) { texte += " → " + evenement.issue; }
      // Une passe dit à qui elle était destinée (champ « vise »), même quand un autre la touche.
      if (evenement.genre === "passe" && typeof evenement.vise === "number") {
        texte += " (du " + evenement.joueur + " vers le " + evenement.vise + ")";
      }
      return texte;
    }
    function auClic(pas) { return function () { allerA(pas); }; }
    for (i = 0; i < evenements.length; i++) {
      var li = document.createElement("li");
      li.textContent = libelle(evenements[i]);
      if (evenements[i].genre === "anomalie_technique") { li.setAttribute("data-anomalie", "1"); }
      li.addEventListener("click", auClic(evenements[i].pas));
      liste.appendChild(li);
      lignesDeLaListe.push(li);
    }
    element("nombre-evenements").textContent = "(" + evenements.length + ")";

    // ------------------------------------------------------------------ l'état de la lecture
    var temps = 0;            // en pas, avec une partie décimale entre deux pas
    var enLecture = false;
    var vitesse = 1;
    var enGlissement = false; // vrai tant que la barre est tenue à la souris
    var evenementCourant = -1;

    var horloge = element("horloge");
    var horlogeDetail = element("horloge-detail");
    var lectureDuBallon = element("lecture-ballon");
    var barre = element("barre");
    barre.max = String(dernierPas);

    var lectureDuJeu = element("lecture-jeu");
    var lectureDeLaPhase = element("lecture-phase");
    var lectureDesLignes = element("lecture-lignes");
    var lectureDeLaPastille = element("lecture-pastille");

    // La ligne « ligne défensive et meneur » : ce que l'en-tête en dit, sans rien en déduire.
    if (lignesDefensives.length > 0) {
      var phrasesDesLignes = [];
      for (i = 0; i < lignesDefensives.length; i++) {
        var ld = lignesDefensives[i];
        phrasesDesLignes.push("Ligne défensive " + ld.nom + " : n° " + ld.membres.join(", ") + (ld.meneur !== null ? " ; meneur : n° " + ld.meneur : "") + ".");
      }
      lectureDesLignes.textContent = phrasesDesLignes.join(" ");
      lectureDesLignes.hidden = false;
    }

    // Ce que la situation dit montrer : sa pastille désignée et la hauteur du ballon.
    if (situation) {
      var zoneDeLaSituation = element("situation");
      var texteDeLaSituation = "Situation « " + situation.nom + " » (fichier d'empreinte " + situation.empreinte + "). Pastille désignée : ";
      if (affichage.pastille && affichage.pastille.equipe) {
        texteDeLaSituation += nomDeLEquipe(affichage.pastille.equipe) + " n° " + affichage.pastille.numero;
      } else {
        texteDeLaSituation += "aucune";
      }
      texteDeLaSituation += ". Hauteur du ballon : " + (montrerLaHauteur ? "affichée" : "non affichée") + ".";
      zoneDeLaSituation.textContent = texteDeLaSituation;
      zoneDeLaSituation.hidden = false;
    }

    // La pastille désignée : sa position affichée, son motif et son geste. Un champ que le journal n'a pas
    // n'est pas montré ; un champ à null est montré « aucun » (un joueur figé n'a pas de motif).
    function lireLaPastille(trameLue) {
      if (pastilles.length === 0) { return; }
      if (designee < 0) {
        // Sur la page du socle (moteur d'essai, ni situation ni ajouts), cette ligne n'apparaît qu'après un clic.
        if (details === null && !situation) { lectureDeLaPastille.hidden = true; return; }
        lectureDeLaPastille.textContent = "Aucune pastille désignée : clique sur une pastille pour lire sa position et son motif.";
        lectureDeLaPastille.hidden = false;
        return;
      }
      var phrase = "Pastille désignée : " + nomDeLEquipe(cles[designee].charAt(0)) + " n° " + cles[designee].substring(1) + ". ";
      var position = positionsAffichees[designee];
      if (position === null || position === undefined) {
        phrase += "Elle n'est pas dans cette trame.";
      } else {
        phrase += "Position affichée : (" + enMetres(position[0]) + " ; " + enMetres(position[1]) + ") m.";
        var motif = detailDe(trameLue, 3 + 2 * designee);
        var geste = detailDe(trameLue, 4 + 2 * designee);
        if (motif !== undefined) { phrase += " Motif : " + (motif === null ? "aucun" : motif) + "."; }
        if (geste !== undefined) { phrase += " Geste : " + (geste === null ? "aucun" : geste) + "."; }
      }
      lectureDeLaPastille.textContent = phrase;
      lectureDeLaPastille.hidden = false;
    }

    // Les anneaux et le trait de la ligne défensive, tant que sa case est cochée.
    function dessinerLesLignes() {
      for (var q = 0; q < pastilles.length; q++) {
        anneaux[q].ligne.setAttribute("display", "none");
        anneaux[q].meneur.setAttribute("display", "none");
      }
      if (!ligneDefensiveVisible) { return; }
      for (var l = 0; l < lignesDefensives.length; l++) {
        var points = [];
        for (var m = 0; m < lignesDefensives[l].membres.length; m++) {
          var indice = cles.indexOf(lignesDefensives[l].cle + lignesDefensives[l].membres[m]);
          if (indice < 0) { continue; }
          anneaux[indice].ligne.setAttribute("display", "inline");
          if (lignesDefensives[l].membres[m] === lignesDefensives[l].meneur) { anneaux[indice].meneur.setAttribute("display", "inline"); }
          if (positionsAffichees[indice]) { points.push(positionsAffichees[indice]); }
        }
        points.sort(function (a, b) { return a[1] - b[1]; });
        var texte = [];
        for (var n = 0; n < points.length; n++) { texte.push(points[n][0].toFixed(1) + "," + points[n][1].toFixed(1)); }
        lignesDefensives[l].trace.setAttribute("points", texte.join(" "));
      }
    }

    // ------------------------------------------------------------------ le cône du tir (outil de diagnostic)
    // Les tirs sont lus dans les événements « tir » du journal (joueur, équipe, position, pas). Le but visé est le but
    // adverse selon le sens d'attaque de la période, les poteaux sont à ± la demi-largeur du but. Rien n'est simulé.
    var tirs = [];
    for (i = 0; i < evenements.length; i++) {
      var tirLu = evenements[i];
      if (tirLu.genre === "tir" && (tirLu.equipe === "A" || tirLu.equipe === "B") && typeof tirLu.joueur === "number"
          && tirLu.position && tirLu.position.length === 2) { tirs.push(tirLu); }
    }
    // Les positions de tous les joueurs au temps donné (centimètres), comme le dessin : moyenne des deux pas voisins.
    function positionsAu(t) {
      var b = 0;
      var h = nombreDeTrames - 1;
      if (t <= pasDeLaTrame(0)) { h = 0; }
      else if (t >= pasDeLaTrame(h)) { b = h; }
      else { while (h - b > 1) { var mi = (b + h) >> 1; if (pasDeLaTrame(mi) <= t) { b = mi; } else { h = mi; } } }
      var pa = pasDeLaTrame(b);
      var pb = pasDeLaTrame(h);
      var pt = pb > pa ? (t - pa) / (pb - pa) : 0;
      var da = rang(b) * parTrame;
      var db = rang(h) * parTrame;
      var resultat = [];
      for (var q = 0; q < pastilles.length; q++) {
        var xa = valeurs[da + 3 + 2 * q];
        var ya = valeurs[da + 4 + 2 * q];
        var xb = valeurs[db + 3 + 2 * q];
        var yb = valeurs[db + 4 + 2 * q];
        if (xa === valeurAbsente || ya === valeurAbsente) { resultat.push(null); }
        else if (xb === valeurAbsente || yb === valeurAbsente) { resultat.push([xa, ya]); }
        else { resultat.push([xa + (xb - xa) * pt, ya + (yb - ya) * pt]); }
      }
      return resultat;
    }
    function dansLeTriangle(p, a, b, c) {
      function signe(p1, p2, p3) { return (p1[0] - p3[0]) * (p2[1] - p3[1]) - (p2[0] - p3[0]) * (p1[1] - p3[1]); }
      var d1 = signe(p, a, b);
      var d2 = signe(p, b, c);
      var d3 = signe(p, c, a);
      return !((d1 < 0 || d2 < 0 || d3 < 0) && (d1 > 0 || d2 > 0 || d3 > 0));
    }
    // Le tir dont le cône est montré au temps donné : le premier tir à venir dans la seconde qui suit, ou celui qui part à ce pas.
    // Le cône est celui de l'état du pas d'avant le tir (comme la mesure « tirs ouverts ») : il se fige à ce pas-là.
    function coneAu(t) {
      if (!coneVisible || nombreDeTrames === 0) { return null; }
      for (var q = 0; q < tirs.length; q++) {
        var tir = tirs[q];
        if (tir.pas < t) { continue; }
        if (tir.pas - DESSIN.duree_du_cone_en_secondes * pasParSeconde > t) { break; }
        var sensA = sensAu(tir.pas);
        if (sensA === null) { return { tir: tir, sansSens: true }; }
        var sensDuTireur = tir.equipe === "A" ? sensA : -sensA;
        var xBut = sensDuTireur * demiLongueur;
        var adversaire = tir.equipe === "A" ? "B" : "A";
        var gardien = entete.equipes[adversaire].gardien;
        var gardienConnu = typeof gardien === "number";
        var figee = t >= tir.pas - 1;
        var positions = positionsAu(figee ? tir.pas - 1 : t);
        var indiceDuTireur = cles.indexOf(tir.equipe + tir.joueur);
        var depart = figee || indiceDuTireur < 0 || !positions[indiceDuTireur]
          ? [tir.position[0] * 100, tir.position[1] * 100] : positions[indiceDuTireur];
        var poteauHaut = [xBut, -DESSIN.but_largeur / 2];
        var poteauBas = [xBut, DESSIN.but_largeur / 2];
        var dedans = [];
        for (var p = 0; p < pastilles.length; p++) {
          if (cles[p].charAt(0) !== adversaire || !positions[p]) { continue; }
          if (gardienConnu && Number(cles[p].substring(1)) === gardien) { continue; }
          if (dansLeTriangle(positions[p], depart, poteauHaut, poteauBas)) { dedans.push(p); }
        }
        return { tir: tir, sansSens: false, points: [depart, poteauHaut, poteauBas], dedans: dedans, gardienConnu: gardienConnu, figee: figee };
      }
      return null;
    }
    function dessinerLeCone() {
      var q;
      for (q = 0; q < anneaux.length; q++) {
        anneaux[q].cone[0].setAttribute("display", "none");
        anneaux[q].cone[1].setAttribute("display", "none");
      }
      coneHalo.setAttribute("display", "none");
      coneTrace.setAttribute("display", "none");
      var cone = coneAu(temps);
      if (cone !== null && !cone.sansSens) {
        var texte = [];
        for (q = 0; q < 3; q++) { texte.push(cone.points[q][0].toFixed(1) + "," + cone.points[q][1].toFixed(1)); }
        coneHalo.setAttribute("points", texte.join(" "));
        coneTrace.setAttribute("points", texte.join(" "));
        coneHalo.setAttribute("display", "inline");
        coneTrace.setAttribute("display", "inline");
        for (q = 0; q < cone.dedans.length; q++) {
          anneaux[cone.dedans[q]].cone[0].setAttribute("display", "inline");
          anneaux[cone.dedans[q]].cone[1].setAttribute("display", "inline");
        }
      }
      if (coneVisible) { rafraichirLesLegendes(); }
    }
    function legendeDuCone() {
      var texte = "Cône du tir : triangle en pointillé entre le tireur et les deux poteaux, tracé une seconde avant chaque tir puis au tir ; " +
        "contour épais noir et blanc = défenseur de champ adverse dans le triangle (le gardien n'est pas compté).";
      var cone = coneAu(temps);
      if (cone === null) { return texte; }
      var tireur = nomDeLEquipe(cone.tir.equipe) + " n° " + cone.tir.joueur;
      if (cone.sansSens) { return texte + " Tir de " + tireur + " : le journal ne donne pas le sens d'attaque, le cône ne peut pas être tracé."; }
      var n = cone.dedans.length;
      return texte + " Tir de " + tireur + (cone.tir.issue ? " (" + cone.tir.issue + ")" : "") + " : " +
        (n === 0 ? "aucun défenseur de champ dans le triangle" : pluriel(n, "défenseur") + " de champ dans le triangle") + "." +
        (cone.figee ? " Cône figé : mesure prise au pas d'avant la frappe." : "") +
        (cone.gardienConnu ? "" : " Le journal ne nomme pas le gardien adverse : tous les adversaires sont comptés.");
    }

    // La phase annoncée la plus récente : les événements « phase » du journal, rien de calculé.
    function lireLaPhase() {
      if (phases.length === 0) { return; }
      var dernier = -1;
      for (var q = 0; q < phases.length; q++) { if (phases[q].pas <= temps) { dernier = q; } else { break; } }
      var texte;
      if (dernier < 0) {
        texte = "Phase : pas encore annoncée.";
      } else {
        var ph = phases[dernier];
        var nom = String(ph.issue).replace(/_/g, " ").replace("attaque placee", "attaque placée").replace("phase arretee", "phase arrêtée");
        if (ph.equipe === "A" || ph.equipe === "B") {
          texte = "Phase : " + nomDeLEquipe(ph.equipe) + " en " + nom + ", " + nomDeLEquipe(ph.equipe === "A" ? "B" : "A") + " en bloc défensif.";
        } else {
          texte = "Phase : " + nom + ".";
        }
      }
      lectureDeLaPhase.textContent = texte;
      lectureDeLaPhase.hidden = false;
    }

    // La valeur d'une trame à l'autre : la moyenne pondérée des deux pas voisins, rien de plus.
    function dessiner() {
      if (nombreDeTrames > 0) {
        // Pendant la mi-temps, les positions restent celles de la fin de période : pas de glissement vers la suivante.
        var tempsDuDessin = temps;
        for (var kp = 0; kp < pausesDuJeu.length; kp++) {
          if (pausesDuJeu[kp].reprise !== null && temps >= pausesDuJeu[kp].fin && temps < pausesDuJeu[kp].reprise) { tempsDuDessin = pausesDuJeu[kp].fin; }
        }
        var bas = 0;
        var haut = nombreDeTrames - 1;
        if (tempsDuDessin <= pasDeLaTrame(0)) {
          haut = 0;
        } else if (tempsDuDessin >= pasDeLaTrame(haut)) {
          bas = haut;
        } else {
          while (haut - bas > 1) {
            var milieu = (bas + haut) >> 1;
            if (pasDeLaTrame(milieu) <= tempsDuDessin) { bas = milieu; } else { haut = milieu; }
          }
        }
        var pasAvant = pasDeLaTrame(bas);
        var pasApres = pasDeLaTrame(haut);
        var part = pasApres > pasAvant ? (tempsDuDessin - pasAvant) / (pasApres - pasAvant) : 0;
        var avant = rang(bas) * parTrame;
        var apres = rang(haut) * parTrame;
        var entre = function (k) {
          var a = valeurs[avant + k];
          var b = valeurs[apres + k];
          if (a === valeurAbsente) { return null; }
          if (b === valeurAbsente) { return a; }
          return a + (b - a) * part;
        };
        var x = entre(0);
        var y = entre(1);
        var hauteur = entre(2);
        // Les ajouts du journal sont lus sur la trame qui vient d'être passée : pas de valeur « entre deux ».
        var trameLue = rang(bas);
        var etatDuBallon = detailDe(trameLue, 0);
        var ballonAbsent = etatDuBallon === "absent";
        if (ballonAbsent) {
          ballon.setAttribute("display", "none");
        } else {
          ballon.removeAttribute("display");
          ballon.setAttribute("transform", "translate(" + x.toFixed(1) + " " + y.toFixed(1) + ")");
          // Le ballon grossit un peu quand il monte : c'est le seul signe de sa hauteur sur le dessin.
          rondDuBallon.setAttribute("r", (rayonDuBallon * (1 + Math.min(Math.max(hauteur, 0), 1000) / 1000)).toFixed(1));
        }
        var morceaux = [];
        if (typeof etatDuBallon === "string") { morceaux.push("état " + etatDuBallon); }
        var codeDeLEquipe = details === null ? 0 : details[trameLue * parDetail + 1];
        if (codeDeLEquipe === 1) {
          morceaux.push("porteur : aucun");
        } else if (codeDeLEquipe === 2 || codeDeLEquipe === 3) {
          morceaux.push("porteur " + nomDeLEquipe(codeDeLEquipe === 2 ? "A" : "B") + " n° " + details[trameLue * parDetail + 2]);
        }
        if (montrerLaHauteur && !ballonAbsent) { morceaux.push("hauteur " + enMetres(hauteur) + " m"); }
        lectureDuBallon.textContent = morceaux.length > 0 ? "Ballon : " + morceaux.join(", ") + "." : "";
        lectureDuBallon.hidden = morceaux.length === 0;

        if (jeuEffectif !== null) {
          var enJeu = 0;
          if (temps >= pasApres) { enJeu = jeuEffectif[haut]; }
          else if (temps > pasAvant) { enJeu = jeuEffectif[bas] + (ballonEnJeu(haut) ? temps - pasAvant : 0); }
          else { enJeu = jeuEffectif[bas]; }
          lectureDuJeu.textContent = "Jeu effectif : " + horlogeDe(enJeu) + " (le ballon est « tenu » ou « libre » ; l'horloge s'arrête quand il est « mort »).";
          lectureDuJeu.hidden = false;
        }

        for (var p = 0; p < pastilles.length; p++) {
          var px = entre(3 + 2 * p);
          var py = entre(4 + 2 * p);
          if (px === null || py === null) {
            pastilles[p].setAttribute("display", "none");
            positionsAffichees[p] = null;
          } else {
            pastilles[p].removeAttribute("display");
            pastilles[p].setAttribute("transform", "translate(" + px.toFixed(1) + " " + py.toFixed(1) + ")");
            positionsAffichees[p] = [px, py];
          }
          anneaux[p].designation.setAttribute("display", p === designee ? "inline" : "none");
        }
        dessinerLesLignes();
        lireLaPastille(trameLue);
        dessinerLeCone();
      }
      // La valeur du terrain suit le sens de la période en cours : redessinée seulement quand il change.
      if (valeurVisible && sensAu(temps) !== sensDeLaValeurDessinee) {
        dessinerLaValeur(sensAu(temps));
        rafraichirLesLegendes();
      }

      var motDuPanneau = panneauAu(temps);
      if (motDuPanneau === null) { panneau.setAttribute("display", "none"); }
      else { texteDuPanneau.textContent = motDuPanneau; panneau.removeAttribute("display"); }

      lireLaPhase();
      horloge.textContent = horlogeDe(temps);
      horlogeDetail.textContent = "sur " + horlogeDe(dernierPas) + " · pas " + Math.floor(temps) + " sur " + dernierPas;
      if (!enGlissement) { barre.value = String(Math.floor(temps)); }

      // Le dernier événement dont le pas est atteint.
      var courant = -1;
      var debut = 0;
      var fin = evenements.length - 1;
      while (debut <= fin) {
        var m = (debut + fin) >> 1;
        if (evenements[m].pas <= temps) { courant = m; debut = m + 1; } else { fin = m - 1; }
      }
      if (courant !== evenementCourant) {
        if (evenementCourant >= 0) { lignesDeLaListe[evenementCourant].className = ""; }
        if (courant >= 0) {
          lignesDeLaListe[courant].className = "courant";
          liste.scrollTop = Math.max(0, lignesDeLaListe[courant].offsetTop - liste.clientHeight / 2);
        }
        evenementCourant = courant;
      }
      var montrerLaMarque = false;
      if (courant >= 0) {
        var position = evenements[courant].position;
        if (position && position.length === 2 && temps - evenements[courant].pas <= DESSIN.duree_de_la_marque_en_secondes * pasParSeconde) {
          marque.setAttribute("cx", (position[0] * 100).toFixed(1));
          marque.setAttribute("cy", (position[1] * 100).toFixed(1));
          montrerLaMarque = true;
        }
      }
      if (montrerLaMarque) { marque.removeAttribute("display"); } else { marque.setAttribute("display", "none"); }
    }

    // ------------------------------------------------------------------ les commandes
    var boutonLecture = element("bouton-lecture");
    var boutonPause = element("bouton-pause");
    var boutonsDeVitesse = [];
    function mettreLesBoutonsAJour() {
      boutonLecture.className = enLecture ? "actif" : "";
      boutonPause.className = enLecture ? "" : "actif";
      for (var b = 0; b < boutonsDeVitesse.length; b++) {
        boutonsDeVitesse[b].className = DESSIN.vitesses[b] === vitesse ? "actif" : "";
      }
    }
    function allerA(pas) {
      temps = Math.min(Math.max(pas, 0), dernierPas);
      dessiner();
    }
    function lire() {
      if (temps >= dernierPas) { temps = 0; }
      enLecture = true;
      mettreLesBoutonsAJour();
      dessiner();
    }
    function mettreEnPause() {
      enLecture = false;
      mettreLesBoutonsAJour();
    }
    boutonLecture.addEventListener("click", lire);
    boutonPause.addEventListener("click", mettreEnPause);
    element("bouton-debut").addEventListener("click", function () { allerA(0); });

    function choisirLaVitesse(valeur) { return function () { vitesse = valeur; mettreLesBoutonsAJour(); }; }
    var zoneDesVitesses = element("vitesses");
    for (i = 0; i < DESSIN.vitesses.length; i++) {
      var bouton = document.createElement("button");
      bouton.type = "button";
      bouton.textContent = "×" + DESSIN.vitesses[i];
      bouton.setAttribute("data-vitesse", String(DESSIN.vitesses[i]));
      bouton.addEventListener("click", choisirLaVitesse(DESSIN.vitesses[i]));
      zoneDesVitesses.appendChild(bouton);
      zoneDesVitesses.appendChild(document.createTextNode(" "));
      boutonsDeVitesse.push(bouton);
    }

    function tenir() { enGlissement = true; }
    function lacher() { enGlissement = false; }
    barre.addEventListener("mousedown", tenir);
    barre.addEventListener("touchstart", tenir);
    barre.addEventListener("mouseup", lacher);
    barre.addEventListener("touchend", lacher);
    barre.addEventListener("change", lacher);
    barre.addEventListener("input", function () { allerA(Number(barre.value)); });

    document.addEventListener("keydown", function (evenement) {
      var cible = evenement.target && evenement.target.tagName;
      if (cible === "BUTTON" || cible === "INPUT") { return; }
      if (evenement.key === " " || evenement.key === "Spacebar") {
        evenement.preventDefault();
        if (enLecture) { mettreEnPause(); } else { lire(); }
      } else if (evenement.key === "ArrowRight" || evenement.key === "Right") {
        evenement.preventDefault();
        allerA(temps + DESSIN.saut_des_fleches_en_secondes * pasParSeconde);
      } else if (evenement.key === "ArrowLeft" || evenement.key === "Left") {
        evenement.preventDefault();
        allerA(temps - DESSIN.saut_des_fleches_en_secondes * pasParSeconde);
      }
    });

    // ------------------------------------------------------------------ la boucle d'affichage
    var instantPrecedent = null;
    var tenuJusqua = 0;   // instant jusqu'où la lecture reste sur le panneau de mi-temps
    function boucle(instant) {
      if (enLecture && !enGlissement && instantPrecedent !== null && instant >= tenuJusqua) {
        // Un onglet laissé de côté ne fait pas sauter le match au retour.
        var ecoule = Math.min(instant - instantPrecedent, 250);
        var avance = temps + ecoule / 1000 * pasParSeconde * vitesse;
        // La lecture s'arrête sur la mi-temps le temps de lire le panneau, quelle que soit la vitesse.
        for (var kb = 0; kb < pausesDuJeu.length; kb++) {
          if (pausesDuJeu[kb].reprise !== null && temps < pausesDuJeu[kb].fin && avance >= pausesDuJeu[kb].fin) {
            avance = pausesDuJeu[kb].fin;
            tenuJusqua = instant + DESSIN.pause_du_panneau_en_millisecondes;
          }
        }
        temps = avance;
        if (temps >= dernierPas) {
          temps = dernierPas;
          enLecture = false;
          mettreLesBoutonsAJour();
        }
        dessiner();
      }
      instantPrecedent = instant;
      window.requestAnimationFrame(boucle);
    }

    // Les cases des calques : seulement celles dont l'en-tête fournit les données.
    var zoneDesCalques = element("calques");
    var legendeDesCalques = element("legende-calques");
    var legendes = {};
    // Une légende est un texte, ou une fonction qui le donne (la légende de la valeur change avec la période).
    function rafraichirLesLegendes() {
      var textes = [];
      for (var cle in legendes) {
        if (Object.prototype.hasOwnProperty.call(legendes, cle) && legendes[cle]) {
          textes.push(typeof legendes[cle] === "function" ? legendes[cle]() : legendes[cle]);
        }
      }
      legendeDesCalques.textContent = textes.join(" ");
      legendeDesCalques.hidden = textes.length === 0;
    }
    function ajouterUnCalque(nom, groupe, legende, auChangement) {
      var etiquette = document.createElement("label");
      var case_ = document.createElement("input");
      case_.type = "checkbox";
      case_.setAttribute("data-calque", nom);
      case_.addEventListener("change", function () {
        if (auChangement) { auChangement(case_.checked); }
        if (groupe) { groupe.setAttribute("display", case_.checked ? "inline" : "none"); }
        legendes[nom] = case_.checked ? legende : null;
        rafraichirLesLegendes();
        dessiner();
      });
      etiquette.appendChild(case_);
      etiquette.appendChild(document.createTextNode(" " + nom));
      if (zoneDesCalques.childNodes.length === 0) { zoneDesCalques.appendChild(document.createTextNode("Calques : ")); }
      zoneDesCalques.appendChild(etiquette);
      zoneDesCalques.hidden = false;
    }
    if (nombreDeTrames > 0) {
      if (zonesDuJournal) {
        ajouterUnCalque("Zones", calqueDesZones, "Zones : traits jaunes = limites des quatre hauteurs et des cinq couloirs ; traits orange pointillés = limite de relance de chaque côté.");
      }
      if (lignesDefensives.length > 0) {
        ajouterUnCalque("Ligne défensive", calqueDeLaLigne, "Ligne défensive : anneau orange autour de chaque membre, double anneau pour le meneur, trait orange entre les membres.",
          function (visible) { ligneDefensiveVisible = visible; });
      }
      if (tirs.length > 0) {
        ajouterUnCalque("Cône du tir", calqueDuCone, legendeDuCone, function (visible) { coneVisible = visible; });
      }
      if (carteDuJournal) {
        ajouterUnCalque("Valeur du terrain", calqueDeLaValeur,
          function () {
            var sens = sensAu(temps);
            return "Valeur du terrain : plus c'est foncé, plus la valeur est haute (" + (sens === null
              ? "le journal ne donne pas de sens d'attaque : la valeur est montrée autour des deux buts"
              : "période en cours : but adverse de l'équipe A à " + (sens > 0 ? "droite" : "gauche")) + ").";
          },
          function (visible) { valeurVisible = visible; if (visible && sensAu(temps) !== sensDeLaValeurDessinee) { dessinerLaValeur(sensAu(temps)); } });
      }
    }

    // L'outil « choisir les cas » ouvre la page à un pas donné (cinq secondes avant l'événement) : le pas est écrit dans la page.
    if (typeof window.PAS_INITIAL === "number") { temps = Math.min(Math.max(window.PAS_INITIAL, 0), dernierPas); }
    mettreLesBoutonsAJour();
    dessiner();
    window.requestAnimationFrame(boucle);
  }
})();

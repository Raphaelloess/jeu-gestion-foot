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
    // Part de la plus grande dimension du terrain : les pastilles gardent la même taille à l'écran
    // sur un terrain réduit.
    part_du_rayon_des_pastilles: 0.0105,
    part_de_la_marge: 0.03,
    part_du_trait: 1 / 700,
    // Les tracés des Lois du jeu, en centimètres. Ils ne sont dessinés que si le terrain est assez
    // grand pour les contenir : sur un terrain réduit, on ne voit que le bord, la ligne médiane et le rond.
    surface_profondeur: 1650, surface_largeur: 4032,
    surface_de_but_profondeur: 550, surface_de_but_largeur: 1832,
    point_de_reparation: 1100, rond_central: 915, but_largeur: 732, but_profondeur: 200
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

    // La page ne suppose pas que les trames arrivent dans l'ordre des pas : elle les range elle-même.
    var ordre = null;
    if (!dejaTriees) {
      ordre = [];
      for (i = 0; i < nombreDeTrames; i++) { ordre.push(i); }
      ordre.sort(function (a, b) { return (pasDesTrames[a] - pasDesTrames[b]) || (a - b); });
    }
    function rang(j) { return ordre ? ordre[j] : j; }
    function pasDeLaTrame(j) { return pasDesTrames[rang(j)]; }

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
    var marge = Math.round(grand * DESSIN.part_de_la_marge);
    var trait = grand * DESSIN.part_du_trait;
    var demiLongueur = longueur / 2;
    var demiLargeur = largeur / 2;
    svg.setAttribute("viewBox", [-demiLongueur - marge, -demiLargeur - marge, longueur + 2 * marge, largeur + 2 * marge].join(" "));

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
        forme("rect", { x: Math.min(ligneDeBut, ligneDeBut + cote * DESSIN.but_profondeur), y: -DESSIN.but_largeur / 2,
          width: DESSIN.but_profondeur, height: DESSIN.but_largeur }, lignesDuTerrain);
      }
    }

    // ------------------------------------------------------------------ les pastilles et le ballon
    var rayon = grand * DESSIN.part_du_rayon_des_pastilles;
    var marque = forme("circle", { id: "marque", cx: 0, cy: 0, r: rayon * 1.8, fill: "none", stroke: COULEURS.marque, "stroke-width": trait * 2, display: "none" });
    var pastilles = [];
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
          var numero = forme("text", { x: 0, y: 0, dy: "0.35em", "text-anchor": "middle", "font-size": rayon * 1.25, "font-weight": "bold",
            "font-family": "-apple-system, Helvetica, Arial, sans-serif", fill: couleurs.texte }, g);
          numero.textContent = String(equipes[e].numeros[j]);
          pastilles.push(g);
        }
      }
    }
    var ballon = null;
    var rondDuBallon = null;
    var rayonDuBallon = rayon * 0.55;
    if (nombreDeTrames > 0) {
      ballon = forme("g", { id: "ballon" });
      rondDuBallon = forme("circle", { cx: 0, cy: 0, r: rayonDuBallon, fill: COULEURS.ballon, stroke: COULEURS.bord_du_ballon, "stroke-width": trait }, ballon);
    }

    // ------------------------------------------------------------------ les textes fixes
    function enMetres(cm) { return (cm / 100).toFixed(2).replace(".", ","); }
    function deuxChiffres(nombre) { return nombre < 10 ? "0" + nombre : String(nombre); }
    function horlogeDe(pas) {
      var secondes = Math.floor(pas / pasParSeconde);
      return deuxChiffres(Math.floor(secondes / 60)) + ":" + deuxChiffres(secondes % 60);
    }
    function pluriel(nombre, mot) { return nombre + " " + mot + (nombre > 1 ? "s" : ""); }

    element("legende").textContent =
      equipes[0].nom + " : " + pluriel(equipes[0].numeros.length, "joueur") + ", " + COULEURS.A.mot + ". " +
      equipes[1].nom + " : " + pluriel(equipes[1].numeros.length, "joueur") + ", " + COULEURS.B.mot + ". " +
      "Ballon : rond blanc. Terrain : " + enMetres(longueur) + " m sur " + enMetres(largeur) + " m. " +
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
      var texte = horlogeDe(evenement.pas) + "  " + String(evenement.genre);
      if (evenement.equipe !== null && evenement.equipe !== undefined) { texte += " · " + nomDeLEquipe(evenement.equipe); }
      if (evenement.joueur !== null && evenement.joueur !== undefined) { texte += " n° " + evenement.joueur; }
      if (evenement.issue !== null && evenement.issue !== undefined) { texte += " → " + evenement.issue; }
      return texte;
    }
    function auClic(pas) { return function () { allerA(pas); }; }
    for (i = 0; i < evenements.length; i++) {
      var li = document.createElement("li");
      li.textContent = libelle(evenements[i]);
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

    // La valeur d'une trame à l'autre : la moyenne pondérée des deux pas voisins, rien de plus.
    function dessiner() {
      if (nombreDeTrames > 0) {
        var bas = 0;
        var haut = nombreDeTrames - 1;
        if (temps <= pasDeLaTrame(0)) {
          haut = 0;
        } else if (temps >= pasDeLaTrame(haut)) {
          bas = haut;
        } else {
          while (haut - bas > 1) {
            var milieu = (bas + haut) >> 1;
            if (pasDeLaTrame(milieu) <= temps) { bas = milieu; } else { haut = milieu; }
          }
        }
        var pasAvant = pasDeLaTrame(bas);
        var pasApres = pasDeLaTrame(haut);
        var part = pasApres > pasAvant ? (temps - pasAvant) / (pasApres - pasAvant) : 0;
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
        ballon.setAttribute("transform", "translate(" + x.toFixed(1) + " " + y.toFixed(1) + ")");
        // Le ballon grossit un peu quand il monte : c'est le seul signe de sa hauteur sur le dessin.
        rondDuBallon.setAttribute("r", (rayonDuBallon * (1 + Math.min(Math.max(hauteur, 0), 1000) / 1000)).toFixed(1));
        lectureDuBallon.textContent = "Ballon : hauteur " + enMetres(hauteur) + " m.";
        for (var p = 0; p < pastilles.length; p++) {
          var px = entre(3 + 2 * p);
          var py = entre(4 + 2 * p);
          if (px === null || py === null) {
            pastilles[p].setAttribute("display", "none");
          } else {
            pastilles[p].removeAttribute("display");
            pastilles[p].setAttribute("transform", "translate(" + px.toFixed(1) + " " + py.toFixed(1) + ")");
          }
        }
      }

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
    function boucle(instant) {
      if (enLecture && !enGlissement && instantPrecedent !== null) {
        // Un onglet laissé de côté ne fait pas sauter le match au retour.
        var ecoule = Math.min(instant - instantPrecedent, 250);
        temps += ecoule / 1000 * pasParSeconde * vitesse;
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

    mettreLesBoutonsAJour();
    dessiner();
    window.requestAnimationFrame(boucle);
  }
})();

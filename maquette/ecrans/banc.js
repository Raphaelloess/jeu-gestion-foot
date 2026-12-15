/* Écran 7 : Banc (jour J). Panneaux : joueurs en jeu, match 2D vu de dessus (PETIT SCRIPT DE DÉMONSTRATION), remplaçants, consignes.
   Aucune logique de vrai moteur : les points suivent leur poste, le ballon passe de l'un à l'autre au hasard (graine fixe),
   le temps avance, le but de la 41e est écrit d'avance. « Le moteur produit le résultat » : ici, rien n'est produit. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, CD = D.causerie, B2 = CD.banc2, E = function () { return JG.etat; };
  var racine, cv, ctx, raf = null, tip, S = null, dernierT = 0, rect = null, pan = {}, grille = null, ongletBanc = "Banc";

  function couleur(v, repli) { return getComputedStyle(document.documentElement).getPropertyValue(v).trim() || repli; }
  function etatBanc() {
    var e = E(); if (!e.banc) e.banc = { mode: "match1", minute: 0, score: [0, 0], vitesse: 1, pause: JG.u.reduit(), realiste: false, consignes: [], subSel: null, entrees: {}, actions: [], bloc: 0, log: [{ m: 0, t: "Les équipes sont en place." }], fini: false, alerteReglee: false, retours: {} };
    return e.banc;
  }
  function creerSim() {
    var r = JG.u.rng(2026), home = CD.onze.map(function (p) {
      var j = D.joueur(p.id);
      return { id: p.id, nom: j.nom, n: j.n, equipe: "dom", bx: .05 + p.x / 100 * .86, by: .1 + p.y / 100 * .8, x: .5, y: .5, ph: r() * 6.28, ph2: r() * 6.28 };
    });
    var away = CD.onze.map(function (p, i) {
      return { id: "adv" + i, nom: B2.adverses[i], n: [1, 2, 4, 5, 3, 7, 6, 8, 11, 9, 10][i], equipe: "ext", bx: 1 - (.05 + p.x / 100 * .86), by: .1 + (100 - p.y) / 100 * .8, x: .5, y: .5, ph: r() * 6.28, ph2: r() * 6.28 };
    });
    home.concat(away).forEach(function (p) { p.x = p.bx; p.y = p.by; });
    return { r: r, home: home, away: away, tous: home.concat(away), balle: { x: .5, y: .5, de: null, vers: null, t: 1, dur: 1, tire: false }, detenteur: 9, gt: 0 };
  }
  function choisirDestinataire() {
    var s = S, a = s.tous[s.detenteur], meme = s.r() < .78, pool = s.tous.filter(function (p, i) { return i !== s.detenteur && (p.equipe === a.equipe) === meme; });
    pool.sort(function (p, q) { return Math.hypot(p.x - a.x, p.y - a.y) - Math.hypot(q.x - a.x, q.y - a.y); });
    return s.tous.indexOf(pool[Math.floor(s.r() * Math.min(4, pool.length))]);
  }
  function majSim(dt) {
    var b = etatBanc(), s = S, vit = b.vitesse;
    if (!b.pause && b.mode !== "mitemps" && !b.fini) {
      s.gt += dt * vit / 2;                                 // 2 s réelles par minute de match à ×1 : 3 minutes pour 90
      var avant = b.minute; b.minute = Math.min(90, (b.mode === "match2" ? 45 : 0) + (s.gt));
      if (b.mode === "match1" && b.minute >= 45) { b.minute = 45; passerMiTemps(); }
      if (b.mode === "match2" && b.minute >= 90) { b.minute = 90; b.fini = true; JG.toast("Coup de sifflet final."); JG.systeme.maj(); }
      if (Math.floor(avant) !== Math.floor(b.minute)) minuteChange(Math.floor(b.minute));
    }
    var ba = s.balle, ball = ba;
    if (!b.pause && b.mode !== "mitemps" && !b.fini) {
      ba.t += dt * vit / ba.dur;
      if (ba.t >= 1) {
        if (ba.tire) { ba.tire = false; s.detenteur = 9; ba.de = { x: .5, y: .5 }; ba.vers = { x: .5, y: .5 }; ba.x = .5; ba.y = .5; ba.dur = 1.2; ba.t = 0; }
        else { s.detenteur = ba.versIdx != null ? ba.versIdx : s.detenteur; var nx = choisirDestinataire(); ba.de = { x: s.tous[s.detenteur].x, y: s.tous[s.detenteur].y }; ba.versIdx = nx; ba.vers = s.tous[nx]; ba.dur = .8 + s.r() * .9; ba.t = 0; }
      } else if (ba.de && ba.vers) { ba.x = ba.de.x + (ba.vers.x - ba.de.x) * ba.t; ba.y = ba.de.y + (ba.vers.y - ba.de.y) * ba.t; }
    }
    s.tous.forEach(function (p) {
      var t = s.gt * 3;
      var tx = p.bx + (ball.x - p.bx) * (p.id === "barral" || p.id === "adv0" ? .04 : .16) + Math.sin(t + p.ph) * .012 + (p.equipe === "dom" && p.id !== "barral" ? b.bloc : 0);
      var ty = p.by + (ball.y - p.by) * .1 + Math.cos(t * .8 + p.ph2) * .016;
      var k = Math.min(1, dt * 3); p.x += (tx - p.x) * k; p.y += (ty - p.y) * k;
    });
    dessiner();
  }
  function minuteChange(m) {
    var b = etatBanc();
    if (b.mode === "match1" && m === B2.butDemo.minute && b.score[1] === 0) {
      b.score[1] = 1; S.balle.de = { x: S.balle.x, y: S.balle.y }; S.balle.vers = { x: .02, y: .5 }; S.balle.versIdx = null; S.balle.t = 0; S.balle.dur = .6; S.balle.tire = true;
      JG.toast("41' : but de l'AS Verchamp.");
    }
    B2.fil.forEach(function (ev) { if (ev.m === m) b.log.push(ev); });
    if (b.mode === "match1" && m === B2.butDemo.minute) b.log.push({ m: m, t: "But de l'AS Verchamp, signé Lacaze." });
    majEntete(); majAlerte(); majRemplacants(); majFil(); verifierEntrees(m);
  }
  function passerMiTemps() { var b = etatBanc(); b.mode = "mitemps"; b.actions = []; rendre(); JG.systeme.maj(); }

  /* Dessin du terrain (canvas) : aplats, lignes, pions. */
  function dessiner() {
    if (!ctx) return;
    var W = cv.width, H = cv.height, d = W / 105;
    ctx.fillStyle = "#223428"; ctx.fillRect(0, 0, W, H);
    for (var i = 0; i < 10; i++) { if (i % 2) { ctx.fillStyle = "#26392c"; ctx.fillRect(W / 10 * i, 0, W / 10, H); } }
    ctx.strokeStyle = "#8fa896"; ctx.lineWidth = Math.max(1.5, d * .35);
    ctx.strokeRect(d, d, W - 2 * d, H - 2 * d); ctx.beginPath(); ctx.moveTo(W / 2, d); ctx.lineTo(W / 2, H - d); ctx.stroke();
    ctx.beginPath(); ctx.arc(W / 2, H / 2, 9.15 * d, 0, 7); ctx.stroke();
    ctx.strokeRect(d, H / 2 - 20 * d, 16.5 * d, 40 * d); ctx.strokeRect(W - 17.5 * d, H / 2 - 20 * d, 16.5 * d, 40 * d);
    ctx.strokeRect(d, H / 2 - 9 * d, 5.5 * d, 18 * d); ctx.strokeRect(W - 6.5 * d, H / 2 - 9 * d, 5.5 * d, 18 * d);
    var b = etatBanc(), sel = b.subSel && b.subSel.cible, rr = Math.max(11, W / 52);
    ctx.font = "700 " + Math.max(14, Math.round(rr * .95)) + "px Inter, sans-serif"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
    S.tous.forEach(function (p) { p.px = p.x * (W - 4 * d) + 2 * d; p.py = p.y * (H - 4 * d) + 2 * d; p.pr = rr; });
    var alerteActive = b.minute >= B2.alerte.minute || b.mode !== "match1";
    if (alerteActive) dessinerAlerte(W, H, d, rr, b);
    S.tous.forEach(function (p) {
      var x = p.px, y = p.py;
      ctx.beginPath(); ctx.arc(x, y, rr, 0, 7);
      ctx.fillStyle = p.equipe === "dom" ? couleur("--c-bandeau", "#361422") : "#D8DDE5"; ctx.fill();
      ctx.lineWidth = 2; ctx.strokeStyle = p.equipe === "dom" ? couleur("--c-accent", "#E9D8A6") : "#0B0E13"; ctx.stroke();
      if (sel === p.id) { ctx.beginPath(); ctx.arc(x, y, rr + 5, 0, 7); ctx.lineWidth = 3; ctx.strokeStyle = "#FFFFFF"; ctx.stroke(); }
      ctx.fillStyle = p.equipe === "dom" ? "#FFFFFF" : "#0B0E13"; ctx.fillText(String(p.n), x, y + 1);
    });
    // Noms : nom de famille sous chaque pastille, contour sombre pour rester lisible sur l'herbe.
    var fl = Math.max(14, Math.round(rr * .8));
    ctx.font = "600 " + fl + "px Inter, sans-serif"; ctx.lineJoin = "round";
    S.tous.forEach(function (p) {
      var nom = p.nom.split(" ").slice(1).join(" "), ty = p.py + rr + fl * .8;
      ctx.lineWidth = 4; ctx.strokeStyle = "rgba(20,28,22,.9)"; ctx.strokeText(nom, p.px, ty);
      ctx.fillStyle = p.equipe === "dom" ? "#F4EFE0" : "#CFE0D2"; ctx.fillText(nom, p.px, ty);
    });
    // Ballon : posé au bord de la pastille la plus proche, jamais par-dessus son numéro.
    var bx = S.balle.x * (W - 4 * d) + 2 * d, by = S.balle.y * (H - 4 * d) + 2 * d, br = rr * .42, proche = null, pd = 1e9;
    S.tous.forEach(function (p) { var dd = Math.hypot(p.px - bx, p.py - by); if (dd < rr * 1.5 && dd < pd) { pd = dd; proche = p; } });
    if (proche) { var ax = bx - proche.px, ay = by - proche.py, n = Math.hypot(ax, ay) || 1; if (n < .5) { ax = 1; ay = -.4; n = Math.hypot(ax, ay); } bx = proche.px + ax / n * (rr + br * .6); by = proche.py + ay / n * (rr + br * .6); if (ay / n > .5) { bx = proche.px + rr + br * .6; by = proche.py - br * .4; } }
    ctx.beginPath(); ctx.arc(bx, by, br, 0, 7); ctx.fillStyle = "#F4EFE0"; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "#12171C"; ctx.stroke();
  }
  /* Alerte pointée sur le terrain, à la craie : zone du couloir droit (côté bas, nous attaquons vers la droite),
     anneau autour de Lacaze, flèche de l'un à l'autre. */
  function dessinerAlerte(W, H, d, rr, b) {
    var x0 = 2 * d + .1 * (W - 4 * d), x1 = 2 * d + .62 * (W - 4 * d), y0 = 2 * d + .755 * (H - 4 * d), y1 = H - 2.4 * d;
    var lac = S.tous.filter(function (p) { return p.id === B2.lacaze; })[0], reglee = b.alerteReglee;
    ctx.save(); ctx.setLineDash([12, 9]); ctx.lineWidth = 3.5; ctx.lineCap = "round"; ctx.strokeStyle = reglee ? "#9CD0A4" : "#F7EBC8";
    ctx.beginPath(); var r = Math.min(24, (y1 - y0) / 3);
    ctx.moveTo(x0 + r, y0); ctx.lineTo(x1 - r, y0); ctx.quadraticCurveTo(x1, y0, x1, y0 + r); ctx.lineTo(x1, y1 - r); ctx.quadraticCurveTo(x1, y1, x1 - r, y1); ctx.lineTo(x0 + r, y1); ctx.quadraticCurveTo(x0, y1, x0, y1 - r); ctx.lineTo(x0, y0 + r); ctx.quadraticCurveTo(x0, y0, x0 + r, y0); ctx.stroke();
    ctx.setLineDash([]);
    if (lac) {
      ctx.beginPath(); ctx.setLineDash([6, 6]); ctx.arc(lac.px, lac.py, rr + 9, 0, 7); ctx.stroke(); ctx.setLineDash([]);
      var fx = x0 + 70, fy = y0 + 20, ang = Math.atan2(lac.py - fy, lac.px - fx), ex = lac.px - Math.cos(ang) * (rr + 14), ey = lac.py - Math.sin(ang) * (rr + 14);
      if (Math.hypot(ex - fx, ey - fy) > 40) {
        ctx.beginPath(); ctx.moveTo(fx + 90, fy); ctx.quadraticCurveTo((fx + ex) / 2 + 30, fy - 24, ex, ey); ctx.stroke();
        var a2 = Math.atan2(ey - (fy - 12), ex - (fx + (ex - fx) / 2)); ctx.beginPath(); ctx.moveTo(ex, ey); ctx.lineTo(ex - 14 * Math.cos(a2 - .5), ey - 14 * Math.sin(a2 - .5)); ctx.moveTo(ex, ey); ctx.lineTo(ex - 14 * Math.cos(a2 + .5), ey - 14 * Math.sin(a2 + .5)); ctx.stroke();
      }
    }
    ctx.font = "700 " + Math.max(14, Math.round(rr * .85)) + "px Inter, sans-serif"; ctx.textAlign = "left"; ctx.textBaseline = "top"; ctx.fillStyle = reglee ? "#9CD0A4" : "#F7EBC8";
    ctx.lineWidth = 4; ctx.strokeStyle = "rgba(20,28,22,.9)"; ctx.lineJoin = "round"; ctx.strokeText(reglee ? "couloir droit : consigne criée" : "couloir droit : Lacaze reçoit seul", x0 + 12, y0 + 6); ctx.fillText(reglee ? "couloir droit : consigne criée" : "couloir droit : Lacaze reçoit seul", x0 + 12, y0 + 6);
    ctx.restore(); ctx.textAlign = "center"; ctx.textBaseline = "middle";
  }
  function redim() {
    if (!cv || !cv.parentNode || !cv.parentNode.offsetParent) return;
    var r = cv.parentNode.getBoundingClientRect(), dpr = Math.min(2, window.devicePixelRatio || 1);
    var w = Math.max(200, Math.floor(Math.min(r.width - 4, (r.height - 4) * 105 / 68))), hh = Math.floor(w * 68 / 105);
    cv.style.width = w + "px"; cv.style.height = hh + "px"; cv.width = Math.floor(w * dpr); cv.height = Math.floor(hh * dpr); dessiner();
  }
  function boucle(t) {
    raf = requestAnimationFrame(boucle);
    var dt = Math.min(.1, (t - (dernierT || t)) / 1000); dernierT = t;
    if (document.hidden) return;
    majSim(dt);
    if (!JG.ecranCourant || JG.ecranCourant !== JG.ecrans.banc) { cancelAnimationFrame(raf); raf = null; }
  }

  /* --- interface de la tablette --- */
  function nomCourt(id) { var j = D.joueur(id); return j ? j.nom.split(" ").slice(1).join(" ") : id; }
  function minuteTexte(b) { return Math.floor(b.minute) + "'"; }
  function majEntete() {
    var b = etatBanc(), e = racine.querySelector(".tb-score"); if (!e) return;
    e.textContent = JG.u.typo(minuteTexte(b) + " · Valbrune " + b.score[0] + " – " + b.score[1] + " AS Verchamp");
  }
  function majAlerte() {
    var b = etatBanc(), z = racine.querySelector(".tb-alerte"); if (!z) return;
    var a = B2.alerte, actif = b.minute >= a.minute || b.mode !== "match1";
    JG.u.vider(z); 
    if (!actif) { z.appendChild(h("p", { class: "tb-p" }, B2.trop_tot + " ", JG.signature(a.s, { complet: true }))); return; }
    z.appendChild(h("p", { class: "tb-p tb-p-alerte" }, JG.etiquette("À surveiller", "Alerte"), " " + a.t + " ", JG.signature(a.s, { complet: true })));
    if (b.alerteReglee) z.appendChild(h("p", { class: "tb-p petit-c" }, "Consigne criée : " + a.reglage + "."));
    else if (b.reglage) {
      z.appendChild(h("div", { class: "tb-feuille" }, h("p", { class: "tb-p" }, "Réglage proposé : ", h("strong", null, a.reglage)), h("div", { class: "tb-rang" },
        h("button", { type: "button", class: "btn btn-p", on: { click: function () { b.reglage = false; b.alerteReglee = true; crier(a.reglage); majAlerte(); } } }, "Valider"),
        h("button", { type: "button", class: "btn", on: { click: function () { b.reglage = false; majAlerte(); } } }, "Annuler"))));
    } else z.appendChild(h("button", { type: "button", class: "btn", "data-act": "reglage", on: { click: function () { b.reglage = true; majAlerte(); var v = z.querySelector(".tb-primaire"); if (v) v.focus(); } } }, a.bouton));
  }
  /* Fil du match : 8 lignes au plus, heure + phrase, la plus récente en haut. */
  function majFil() {
    var z = racine.querySelector(".tb-fil"); if (!z) return; var b = etatBanc(); JG.u.vider(z);
    
    var l = b.log.slice(-8).reverse();
    z.appendChild(h("ul", { class: "tb-fil-liste" }, l.map(function (x) { return h("li", null, h("span", { class: "tb-fil-m" }, x.m + "'"), " " + x.t); })));
  }
  function crier(txt) {
    var b = etatBanc(); b.consignes.unshift({ t: txt, etat: "en route", id: Date.now() });
    if (/Remonter|Presser/.test(txt)) b.bloc = .05; if (/Garder|simple/.test(txt)) b.bloc = 0; if (/couloir/.test(txt)) b.bloc = Math.max(b.bloc, .02);
    JG.toast(B2.delaiConsigne, "mv"); majConsignes();
    setTimeout(function () { var x = b.consignes.filter(function (c) { return c.t === txt && c.etat === "en route"; })[0]; if (x) { x.etat = "transmise"; if (racine && racine.isConnected) majConsignes(); } }, 4000);
  }
  function majConsignes() {
    var z = racine.querySelector(".tb-consignes-log"); if (!z) return; var b = etatBanc(); JG.u.vider(z);
    b.consignes.slice(0, 3).forEach(function (c) { z.appendChild(h("li", null, c.t + " : " + c.etat)); });
  }
  function majRemplacants() {
    var z = racine.querySelector(".tb-subs"); if (!z) return; var b = etatBanc(); JG.u.vider(z);
    
    B2.remplacants.forEach(function (r) {
      var ent = b.entrees[r.id], sel = b.subSel && b.subSel.sub === r.id;
      var etat = ent ? (ent.fait ? "est entré à la " + ent.minute + "'" : "entre dans quelques minutes") : (r.etat === "s'échauffe" ? nomCourt(r.id) + " s'échauffe" : r.etat === "pas prêt" ? nomCourt(r.id) + " pas prêt" : "prêt");
      z.appendChild(h("div", { class: "tb-sub" }, h("button", { type: "button", class: "btn tb-nom" + (sel ? " sel" : ""), "aria-pressed": String(sel), disabled: !!ent, "data-sub": r.id,
        on: { click: function () { b.subSel = sel ? null : { sub: r.id, cible: null }; majRemplacants(); dessiner(); } } }, nomCourt(r.id)), h("span", { class: "tb-etat" }, etat),
        h("button", { type: "button", class: "btn-texte", on: { click: function () { JG.fiche.ouvrir(r.id); } } }, "fiche")));
    });
    if (b.subSel) {
      var s = b.subSel;
      z.appendChild(h("div", { class: "tb-feuille" },
        h("p", { class: "tb-p" }, h("strong", null, nomCourt(s.sub)), " entre à la place de :"),
        h("select", { "aria-label": "Joueur remplacé", on: { change: function (ev) { s.cible = ev.target.value || null; dessiner(); } } }, [h("option", { value: "" }, "Choisir un joueur…")].concat(S.home.filter(function (p) { return !!D.joueur(p.id); }).map(function (p) { return h("option", { value: p.id, selected: s.cible === p.id }, p.nom); }))),
        h("button", { type: "button", class: "btn btn-p", on: { click: function () { remplacer(); } } }, "Faire entrer")));
    }
  }
  function remplacer() {
    var b = etatBanc(), s = b.subSel; if (!s || !s.cible) { JG.toast("Choisissez le joueur remplacé, ou cliquez son pion."); return; }
    var r = B2.remplacants.filter(function (x) { return x.id === s.sub; })[0], delai = r.etat === "prêt" ? 1 : r.etat === "s'échauffe" ? 3 : 8;
    b.entrees[s.sub] = { cible: s.cible, quand: b.minute + delai, fait: false };
    JG.toast(nomCourt(s.sub) + (delai > 3 ? " n'est pas prêt : il entrera après un délai plus long." : " entre dans quelques minutes."), "mv");
    b.subSel = null; majRemplacants(); dessiner();
  }
  function verifierEntrees(m) {
    var b = etatBanc(), chg = false;
    Object.keys(b.entrees).forEach(function (id) {
      var e = b.entrees[id]; if (e.fait || b.minute < e.quand) return;
      var p = S.home.filter(function (x) { return x.id === e.cible; })[0]; if (!p) return;
      var j = D.joueur(id); p.id = id; p.nom = j.nom; p.n = j.n; e.fait = true; e.minute = Math.floor(b.minute); chg = true;
      JG.toast(j.nom + " est entré.");
    });
    if (chg) { majRemplacants(); majJoueurs(); }
  }
  function majJoueurs() {
    var z = pan.joueurs && pan.joueurs.corps; if (!z) return; JG.u.vider(z);
    z.appendChild(h("ul", { class: "liste-lignes tb-surterrain" }, S.home.map(function (p) { var j = D.joueur(p.id); return h("li", null, h("button", { type: "button", class: "lien-joueur", on: { click: function () { if (j) JG.fiche.ouvrir(p.id); } } }, (j ? j.n + " " : "") + p.nom), j ? " · " + j.condition.mot.toLowerCase() : ""); })));
  }
  function modeMatch() {
    var b = etatBanc();
    var cadreVitesse = h("div", { class: "tb-vitesse", role: "group", "aria-label": "Vitesse" },
      h("button", { type: "button", class: "btn", "aria-pressed": String(b.pause), disabled: b.realiste, "aria-label": "Pause", "data-v": "pause", on: { click: function () { b.pause = !b.pause; majVitesse(); } } }, "II"),
      [1, 2, 4].map(function (v) { return h("button", { type: "button", class: "btn", "aria-pressed": String(!b.pause && b.vitesse === v), "data-v": v, on: { click: function () { b.vitesse = v; b.pause = false; majVitesse(); JG.toast("×" + v); } } }, "×" + v); }));
    var realiste = h("label", { class: "tb-realiste" }, h("input", { type: "checkbox", checked: b.realiste, on: { change: function (ev) { b.realiste = ev.target.checked; if (b.realiste) { b.pause = false; JG.toast("Mode réaliste : pause interdite."); } majVitesse(); } } }), "Mode réaliste : pause interdite");
    tip = h("div", { class: "tb-tip", hidden: true });
    cv = h("canvas", { class: "tb-canvas", role: "img", "aria-label": "Match vu de dessus : points aux couleurs du club contre points clairs. Score affiché au-dessus." });
    var boite = h("div", { class: "tb-pelouse-boite" }, cv, tip, h("div", { class: "tb-pause", hidden: !b.pause }, "Pause"));
    pan.match.corps.appendChild(h("div", { class: "tb-barre" }, h("p", { class: "tb-score" }), cadreVitesse, realiste));
    pan.match.corps.appendChild(boite);
    majJoueurs();
    pan.consignes.corps.appendChild(h("div", { class: "tb-consignes" }, h("div", { class: "tb-rang cons" }, B2.consignes.map(function (c) { return h("button", { type: "button", class: "btn", on: { click: function () { crier(c); } } }, c); })), h("ul", { class: "tb-consignes-log liste-lignes" })));
    pan.alerte.corps.classList.add("tb-alerte"); pan.fil.corps.classList.add("tb-fil"); pan.subs.corps.classList.add("tb-subs");
    pan.adv.corps.appendChild(h("ul", { class: "liste-lignes" }, B2.adverses.map(function (n, i) { return h("li", null, n); })));
    pan.adv.corps.appendChild(h("p", { class: "petit" }, "AS Verchamp : le rapport d'avant-match est dans l'écran Causerie."));
    pan.stats.corps.appendChild(JG.vide("Statistiques de match : pas encore dessinées. Le moteur n'existe pas encore, ce match est un script de démonstration."));
  }
  function majVitesse() {
    var b = etatBanc(); racine.querySelectorAll(".tb-vitesse button").forEach(function (x) { var v = x.getAttribute("data-v"); x.setAttribute("aria-pressed", String(v === "pause" ? b.pause : (!b.pause && String(b.vitesse) === v))); if (v === "pause") x.disabled = b.realiste; });
    var p = racine.querySelector(".tb-pause"); if (p) p.hidden = !b.pause;
  }
  function modeMiTemps() {
    var b = etatBanc();
    var actions = h("div", { class: "tb-actions4" }, B2.actionsMiTemps.map(function (a) {
      var pris = b.actions.indexOf(a.id) >= 0, bloque = !pris && b.actions.length >= 2;
      return h("div", { class: "tb-act" + (pris ? " pris" : "") },
        h("button", { type: "button", class: "btn", "aria-pressed": String(pris), disabled: bloque || pris, on: { click: function () { choisirAction(a); } } }, a.nom),
        bloque ? h("span", { class: "petit" }, " Plus de temps.") : null,
        pris ? h("p", null, a.id === "individuel" && !b.retours.individuel ? formIndividuel() : "« " + (b.retours[a.id] || a.reponse.t) + " »", " ", a.id === "individuel" && !b.retours.individuel ? null : JG.signature(a.reponse.s, { complet: true })) : null);
    }));
    pan.mt.corps.appendChild(h("p", { class: "tb-score" }));
    pan.mt.corps.appendChild(h("h3", { class: "maj" }, "Synthèse de l'analyste ", JG.signature("ym", { complet: true })));
    pan.mt.corps.appendChild(h("ol", { class: "tb-synth" }, B2.synthese.map(function (x) { return h("li", null, x); })));
    pan.mt.corps.appendChild(h("h3", { class: "maj rap-h" }, "Première période"));
    pan.mt.corps.appendChild(h("ul", { class: "tb-fil-liste liste-lignes" }, b.log.slice(-8).map(function (x) { return h("li", null, h("span", { class: "tb-fil-m" }, x.m + "'"), " " + x.t); })));
    pan.actions4.corps.appendChild(h("p", { class: "petit" }, "Quatre actions, deux au choix. Mi-temps : 12 minutes, la vitesse est à l'arrêt."));
    pan.actions4.corps.appendChild(actions);
    pan.actions4.corps.appendChild(h("div", { class: "cs-pied" }, h("button", { type: "button", class: "btn btn-p", "data-act": "reprendre", on: { click: function () { JG.ecrans.banc.continuer(); } } }, "Reprendre")));
    pan.subs.corps.classList.add("tb-subs");
  }
  function formIndividuel() {
    var b = etatBanc(), j = "chauvet", t = "calme";
    return h("span", { class: "tb-form" }, h("select", { "aria-label": "Joueur", on: { change: function (ev) { j = ev.target.value; } } }, ["chauvet", "valcourt", "maury", "pradier", "belmont", "orsini"].map(function (id) { return h("option", { value: id }, D.joueur(id).nom); })),
      h("select", { "aria-label": "Ton", on: { change: function (ev) { t = ev.target.value; } } }, [["calme", "Calme"], ["exigeant", "Exigeant"], ["encourageant", "Encourageant"]].map(function (o) { return h("option", { value: o[0] }, o[1]); })),
      h("button", { type: "button", class: "btn btn-p", on: { click: function () { b.retours.individuel = nomCourt(j) + " : ton " + t + ". Il hoche la tête, il a compris, à sa façon."; rendre(); } } }, "Valider"));
  }
  function choisirAction(a) { var b = etatBanc(); if (b.actions.length >= 2) return; b.actions.push(a.id); if (a.id === "soins") b.retours.soins = null; rendre(); }

  var VUES_MATCH = {
    "Banc": { rangs: ["minmax(0, 1fr)", "minmax(170px, 28%)"], p: [["joueurs", 2, 0], ["match", 7, 0], ["subs", 3, 0], ["alerte", 5, 1], ["consignes", 4, 1], ["fil", 3, 1]] },
    "Consignes": { rangs: ["minmax(0, 1fr)"], p: [["consignes", 4, 0], ["alerte", 4, 0], ["fil", 4, 0]] },
    "Remplacements": { rangs: ["minmax(0, 1fr)"], p: [["subs", 6, 0], ["joueurs", 3, 0], ["match", 3, 0]] },
    "Adversaire": { rangs: ["minmax(0, 1fr)"], p: [["adv", 4, 0], ["match", 8, 0]] },
    "Statistiques": { rangs: ["minmax(0, 1fr)"], p: [["stats", 6, 0], ["fil", 6, 0]] }
  };
  var VUES_MT = { "Mi-temps": { rangs: ["minmax(0, 1fr)"], p: [["mt", 5, 0], ["actions4", 4, 0], ["subs", 3, 0]] } };
  function rendre() {
    var b = etatBanc(); JG.u.vider(racine); pan = {}; var mt = b.mode === "mitemps";
    if (mt) { pan.mt = JG.panneau({ id: "mt", titre: "Mi-temps · " + b.score[0] + " – " + b.score[1] }); pan.actions4 = JG.panneau({ id: "actions4", titre: "Actions de mi-temps" }); pan.subs = JG.panneau({ id: "subs", titre: "Remplaçants" }); }
    else {
      pan.joueurs = JG.panneau({ id: "joueurs", titre: "Joueurs en jeu" }); pan.match = JG.panneau({ id: "match", titre: "Match", classeCorps: "tb-centre", classe: "plein" }); pan.subs = JG.panneau({ id: "subs", titre: "Remplaçants" });
      pan.alerte = JG.panneau({ id: "alerte", titre: "Suggestions du staff" }); pan.consignes = JG.panneau({ id: "consignes", titre: "Consignes criées" }); pan.fil = JG.panneau({ id: "fil", titre: "Fil du match" });
      pan.adv = JG.panneau({ id: "adv", titre: "Adversaire : AS Verchamp" }); pan.stats = JG.panneau({ id: "stats", titre: "Statistiques" });
    }
    grille = JG.grille(racine, pan, mt ? VUES_MT : VUES_MATCH, mt ? "Mi-temps" : (VUES_MATCH[ongletBanc] ? ongletBanc : "Banc"));
    if (mt) modeMiTemps(); else modeMatch();
    var noms = mt ? ["Mi-temps"] : ["Banc", "Consignes", "Remplacements", "Adversaire", "Statistiques"];
    JG.systeme.sousOnglets(noms.map(function (o) { return { id: o, mot: o }; }), grille.vue, function (id) { ongletBanc = id; grille.montrer(id); setTimeout(redim, 0); });
    majEntete(); majAlerte(); majRemplacants(); majConsignes(); majFil();
    if (b.mode !== "mitemps") {
      ctx = cv.getContext("2d"); setTimeout(redim, 0);
      cv.addEventListener("mousemove", function (ev) {
        var r = cv.getBoundingClientRect(), k = cv.width / r.width, x = (ev.clientX - r.left) * k, y = (ev.clientY - r.top) * k, p = quel(x, y);
        if (p) { tip.hidden = false; tip.textContent = p.nom + (p.equipe === "dom" ? "" : " (AS Verchamp)"); tip.style.left = (ev.clientX - r.left + 12) + "px"; tip.style.top = (ev.clientY - r.top - 8) + "px"; cv.style.cursor = "pointer"; } else { tip.hidden = true; cv.style.cursor = "default"; }
      });
      cv.addEventListener("mouseleave", function () { tip.hidden = true; });
      cv.addEventListener("click", function (ev) {
        var r = cv.getBoundingClientRect(), k = cv.width / r.width, p = quel((ev.clientX - r.left) * k, (ev.clientY - r.top) * k); if (!p) return;
        var b2 = etatBanc();
        if (p.equipe === "ext") { JG.toast(p.nom + " : joueur de l'AS Verchamp, adversaire du jour."); return; }
        if (b2.subSel) { b2.subSel.cible = p.id; majRemplacants(); dessiner(); return; }
        JG.fiche.ouvrir(p.id);
      });
    } else { ctx = null; cv = null; }
  }
  function quel(x, y) { var best = null, bd = 1e9; S.tous.forEach(function (p) { var d = Math.hypot((p.px || 0) - x, (p.py || 0) - y); if (d < (p.pr || 14) * 1.3 && d < bd) { bd = d; best = p; } }); return best; }

  JG.ecrans.banc = {
    titre: "Banc",
    sousTitre: function () { var b = etatBanc(); return b.mode === "mitemps" ? "Mi-temps" : "Match en cours"; },
    monter: function (c) {
      racine = c; if (!S) S = creerSim(); etatBanc(); dernierT = 0;
      var b = etatBanc(); if (JG.u.reduit() && !b.pausePris) { b.pause = true; b.pausePris = true; }
      rendre();
      if (raf) cancelAnimationFrame(raf); raf = requestAnimationFrame(boucle);
      window.addEventListener("resize", redim);
    },
    demonter: function () { if (raf) cancelAnimationFrame(raf); raf = null; window.removeEventListener("resize", redim); },
    extras: function () { return {}; },
    libelle: function () { var b = etatBanc(); if (b.mode === "mitemps") return "Reprendre"; if (b.fini) return "Revoir le match"; return b.mode === "match1" ? "Mi-temps" : "Fin du match"; },
    continuer: function () {
      var b = etatBanc();
      if (b.mode === "mitemps") { b.mode = "match2"; S.gt = 0; b.minute = 45; b.pause = false; JG.toast("Reprise de la seconde période."); rendre(); JG.systeme.maj(); }
      else if (b.fini) { E().banc = null; S = creerSim(); rendre(); JG.systeme.maj(); }
      else if (b.mode === "match1") { b.minute = 45; passerMiTemps(); }
      else { b.minute = 89.9; S.gt = 44.9; }
    },
    touche: function (ev) { return false; },
    echap: function () { return false; }
  };
})();

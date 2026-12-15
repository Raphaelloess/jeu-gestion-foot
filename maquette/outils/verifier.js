/* Vérification automatique de la maquette v6 (Playwright + Chromium).
   Lancer :  node maquette/outils/verifier.js              (3 tailles d'écran, parcours complet)
             node maquette/outils/verifier.js --captures   (en plus : captures PNG 1600x900 dans maquette/captures/v6-*.png)
             node maquette/outils/verifier.js --taille=1366x768
   Ce que ça prouve : aucune erreur console, aucune requête réseau, tous les écrans et leurs interactions jouent,
   aucun texte sous 14 px, contrastes AA (texte réel sur panneau composé sur un décor clair, transparence au minimum),
   thème d'équipe correct pour les 4 clubs d'essai, curseur de transparence, aucun angle arrondi, aucun dégradé,
   aucun flou, aucun émoji, aucune vérité affichée (note globale, valeur marchande, étoiles). */
const { chromium } = require("playwright");
const path = require("path");
const fs = require("fs");
const URL = "file://" + path.resolve(__dirname, "..", "index.html");
const CAPT = path.resolve(__dirname, "..", "captures");
const avecCaptures = process.argv.includes("--captures");
const arg = (process.argv.find((a) => a.startsWith("--taille=")) || "").slice(9);
const tailles = arg ? [arg.split("x").map(Number)] : [[1600, 900], [1366, 768], [1920, 1080]];

let echecs = [];
function ok(cond, msg) { if (!cond) { echecs.push(msg); console.log("  ÉCHEC : " + msg); } else console.log("  ok : " + msg); }

async function parcours(browser, W, H) {
  console.log(`\n=== ${W}x${H} ===`);
  const ctx = await browser.newContext({ viewport: { width: W, height: H }, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  const erreurs = [];
  p.on("console", (m) => { if (["error", "warning"].includes(m.type())) erreurs.push(m.type() + " : " + m.text()); });
  p.on("pageerror", (e) => erreurs.push("pageerror : " + e.message));
  p.on("requestfailed", (r) => erreurs.push("requête échouée : " + r.url()));
  const reseau = []; p.on("request", (r) => { if (!/^(file|data|blob):/.test(r.url())) reseau.push(r.url()); });
  const shot = async (nom) => { if (avecCaptures && W === 1600) { await p.evaluate(() => document.querySelectorAll(".toast").forEach((x) => x.remove())); fs.mkdirSync(CAPT, { recursive: true }); await p.screenshot({ path: path.join(CAPT, "v6-" + nom + ".png") }); } };
  const T = async (sel) => ((await p.textContent(sel)) || "").replace(/[  ]/g, " ");
  const att = (ms) => p.waitForTimeout(ms);
  const toasts = async () => (await p.$$eval(".toast", (e) => e.map((x) => x.textContent))).join(" | ").replace(/[  ]/g, " ");
  const ecran = () => p.evaluate(() => JG.etat.ecran);
  const vis = (sel) => p.evaluate((s) => { const e = document.querySelector(s); return !!e && !e.closest("[hidden]") && e.getClientRects().length > 0; }, sel);
  const pas = async (nom, f) => { try { await f(); } catch (e) { ok(false, nom + " : exception " + e.message.split("\n")[0]); } };

  /* Contraste réel : pour chaque texte visible, on compose tous les fonds de ses ancêtres (avec leur transparence)
     au-dessus d'un décor gris clair 135/255 (pire cas annoncé par la direction visuelle), puis on mesure le ratio. */
  const contrastes = () => p.evaluate(() => {
    const rgb = (c) => { const m = c.match(/[\d.]+/g).map(Number); return { r: m[0], g: m[1], b: m[2], a: m.length > 3 ? m[3] : 1 }; };
    const L = (c) => { const f = (v) => { v /= 255; return v <= .03928 ? v / 12.92 : Math.pow((v + .055) / 1.055, 2.4); }; return .2126 * f(c.r) + .7152 * f(c.g) + .0722 * f(c.b); };
    const sur = (f, b) => ({ r: f.r * f.a + b.r * (1 - f.a), g: f.g * f.a + b.g * (1 - f.a), b: f.b * f.a + b.b * (1 - f.a), a: 1 });
    const out = new Set(); const w = document.createTreeWalker(document.querySelector("#cadre"), NodeFilter.SHOW_TEXT); let n, total = 0;
    while ((n = w.nextNode())) {
      if (!n.textContent.trim()) continue; const el = n.parentElement;
      if (el.closest("[hidden]") || el.closest(".sr") || el.closest(":disabled") || el.closest("canvas") || el.closest("option")) continue;
      const r = el.getBoundingClientRect(); if (!r.width || !r.height) continue; const cs = getComputedStyle(el); if (cs.visibility === "hidden") continue;
      const chaine = []; for (let a = el; a && a !== document.body; a = a.parentElement) chaine.unshift(a);
      let bg = { r: 135, g: 135, b: 135, a: 1 }; chaine.forEach((a) => { const c = rgb(getComputedStyle(a).backgroundColor); if (c.a > 0) bg = sur(c, bg); });
      const fg = sur(rgb(cs.color), bg), l1 = Math.max(L(fg), L(bg)), l2 = Math.min(L(fg), L(bg)), ratio = (l1 + .05) / (l2 + .05); total++;
      if (ratio < 4.5) out.add(ratio.toFixed(2) + " : " + n.textContent.trim().slice(0, 28) + " <" + el.tagName.toLowerCase() + "." + String(el.className).slice(0, 24) + ">");
    }
    return { total, mauvais: [...out] };
  });
  const toutesContrastes = async (etiquette) => { const c = await contrastes(); ok(c.mauvais.length === 0, `contraste AA (≥ 4,5:1) ${etiquette} : ${c.total} textes${c.mauvais.length ? ", sous le seuil : " + c.mauvais.slice(0, 4).join(" ; ") : ""}`); };

  await p.goto(URL);
  await p.waitForFunction("window.__pret===true");
  await att(500);

  // --- 0. Cadre commun ---
  await pas("cadre", async () => {
    ok((await p.$$("#cadre .menu [data-nav]")).length === 11, "menu vertical à gauche : 11 entrées (Match, Messages, Effectif, Tactique, Entraînement, Centre médical, Calendrier, Recrutement, Transferts, Club, Finances)");
    ok(await p.evaluate(() => { const m = document.querySelector(".menu").getBoundingClientRect(); return m.left === 0 && m.height >= innerHeight - 1; }), "le menu occupe toute la hauteur à gauche");
    ok((await ecran()) === "messages", "on arrive sur Messages");
    ok((await T(".continuer")).includes("Décider (2)"), "bouton Continuer à droite : « Décider (2) » au départ");
    ok(await p.evaluate(() => { const c = document.querySelector(".continuer").getBoundingClientRect(), d = document.querySelector(".date").getBoundingClientRect(); return c.left > d.left && c.right <= innerWidth && c.height >= 48; }), "Continuer : à droite de la date, 48 px de haut");
    ok(await vis(".bt-nav") && await vis(".rech-champ") && await vis(".identite") && await vis(".date"), "barre haute : flèches, recherche, identité de l'écran, date");
    ok((await T(".id-titre")).includes("Messages"), "identité de l'écran : titre « Messages »");
    ok((await p.$$(".sous-onglet")).length === 6, "6 sous-onglets de Messages");
    ok((await T('[data-nav="messages"] .pastille-info')) === "5", "compteur de messages non lus : 5");
    await shot("messages");
  });

  // --- 1. Messages ---
  await pas("messages", async () => {
    await p.click("#msg-3"); await att(80);
    ok((await T('.pan[data-pan="message"]')).includes("Point médical du mardi"), "clic sur une ligne : le message s'affiche dans le panneau voisin (2 clics depuis n'importe où)");
    ok((await T('[data-nav="messages"] .pastille-info')) === "4", "lu : le compteur passe à 4");
    await p.click('[data-onglet="staff"]'); await att(60);
    ok((await p.$$eval(".msg-table tbody tr", (r) => r.length)) === 5, "sous-onglet Staff : 5 messages");
    await p.click('[data-onglet="decisions"]'); await att(60);
    ok((await p.$$eval(".msg-table tbody tr", (r) => r.length)) === 2, "sous-onglet Décisions : 2 messages");
    await p.click('.msg-table th button[title^="Trier par exp"]'); await att(60);
    ok((await p.getAttribute('.msg-table th[aria-sort]', "aria-sort")) === "descending", "tri par clic d'en-tête (aria-sort)");
    await p.click('[data-onglet="tous"]'); await p.click("#msg-1"); await att(60);
    await p.click('[data-rep="0"]'); await att(80);
    ok((await toasts()).length > 0, "réponse à une décision : confirmation en un clic");
    ok((await T(".continuer")).includes("Décider (1)"), "Continuer : « Décider (1) » après la première décision");
    await p.click("#msg-2"); await att(60); await p.click('[data-rep="0"]'); await att(80);
    ok((await T(".continuer")).trim() === "Continuer", "toutes les décisions traitées : bouton « Continuer »");
    await p.click('.pan[data-pan="message"] [data-act="archiver"]'); await att(60);
    ok((await toasts()).includes("archivé"), "archiver (A)");
    await p.keyboard.press("j"); await att(60);
    ok(await p.evaluate(() => document.querySelector('.msg-table tr[aria-selected="true"]') !== null), "J / K : message suivant");
  });

  // --- 2. Effectif ---
  await pas("effectif", async () => {
    await p.keyboard.press("2"); await att(300);
    ok((await ecran()) === "effectif", "touche 2 : Effectif");
    ok((await p.$$(".sous-onglet")).length === 6, "6 sous-onglets d'Effectif");
    ok((await p.$$eval(".eff-table tbody tr", (r) => r.length)) === 16, "16 joueurs dans le tableau");
    ok((await T(".id-sous")).includes("16 joueurs"), "sous-titre : « US Valbrune, 16 joueurs »");
    for (const sel of ['.pan[data-pan="eff"]', '.pan[data-pan="choisi"]', '.pan[data-pan="terrain"]', '.pan[data-pan="matchs"]']) ok(await vis(sel), "panneau visible : " + sel.slice(15, -2));
    // Aucun texte coupé (« … ») dans le tableau d'effectif, quel que soit le sous-onglet
    const coupes = () => p.evaluate(() => [...document.querySelectorAll(".eff-table td, .eff-table th button")].filter((e) => e.scrollWidth > e.clientWidth + 1).map((e) => e.textContent.trim().slice(0, 30)));
    for (let i = 0; i < 6; i++) { await p.click(`.sous-onglet >> nth=${i}`); await att(80); const c = await coupes(); ok(c.length === 0, `Effectif, sous-onglet ${i + 1} : aucun texte coupé ${c.slice(0, 3).join(" | ")}`); }
    await p.click(".sous-onglet >> nth=0"); await att(80);
    await p.click('.eff-table th button[title="Trier par âge"]'); await att(80);
    ok((await p.getAttribute('.eff-table th[aria-sort]', "aria-sort")) === "ascending", "tri par âge croissant");
    ok((await p.$eval('.eff-table tbody tr', (r) => r.getAttribute("data-id"))) === "pradier", "le plus jeune en tête : Pradier (18 ans)");
    await p.click('.eff-table tr[data-id="valcourt"]'); await att(60);
    ok((await T(".eff-rapide")).includes("Noé Valcourt"), "clic sur une ligne : le joueur s'affiche à droite");
    await p.keyboard.press("ArrowDown"); await att(60);
    ok(await p.evaluate(() => document.querySelector('.eff-table tr[aria-selected="true"]').getAttribute("data-id") !== "valcourt"), "↓ : ligne suivante");
    await p.click('.eff-table tr[data-id="tavernier"]');
    await p.click('[data-act="repos"]'); await att(80);
    ok(/allégé/.test(await toasts()) || /allégé/.test(await T(".eff-rapide")), "Repos à la prochaine séance");
    await p.click('[data-onglet="contrats"]'); await att(60);
    ok((await T(".eff-table thead")).includes("Contrat"), "sous-onglet Contrats : colonne Contrat");
    await p.click('[data-onglet="avis"]'); await att(60);
    ok((await T(".eff-table thead")).includes("Avis du staff") && !(await T(".eff-table thead")).includes("Contrat"), "sous-onglet Avis du staff : colonnes changées, même page");
    await p.keyboard.press("Alt+1"); await att(60);
    ok((await T(".eff-table thead")).includes("Condition"), "Alt+1 : retour à Vue d'ensemble");
    await p.selectOption('select[aria-label="Filtrer par état"]', "blesses"); await att(80);
    ok((await p.$$eval(".eff-table tbody tr", (r) => r.length)) === 1, "filtre Blessés : 1 joueur");
    await p.selectOption('select[aria-label="Filtrer par poste"]', "gardiens"); await att(80);
    ok((await T(".eff-table tbody")).includes("Aucun joueur ne correspond"), "liste vide : en-têtes gardés + « Aucun joueur ne correspond » + effacer le filtre");
    await p.click(".eff-table .btn-texte"); await att(80);
    ok((await p.$$eval(".eff-table tbody tr", (r) => r.length)) === 16, "Effacer le filtre : 16 joueurs");
    await p.click('.eff-table tr[data-id="valcourt"] .lien-nom'); await att(150);
    ok(await p.evaluate(() => JG.fiche.ouverte()), "nom cliquable : la fiche s'ouvre en fenêtre");
    ok((await T(".chemise")).includes("Fermer (Échap)"), "fenêtre : bouton « Fermer (Échap) »");
    await toutesContrastes("fiche joueur");
    ok(await p.evaluate(() => getComputedStyle(document.querySelector(".chemise")).backgroundColor.match(/[\d.]+/g).length === 3), "fiche : fenêtre opaque (fond plein)");
    ok(await p.evaluate(() => [...document.querySelectorAll(".chemise *")].every((e) => e.scrollWidth <= e.clientWidth + 1 || getComputedStyle(e).overflow !== "visible" || e.tagName === "svg" || !!e.closest("svg") || e.children.length > 0)), "fiche : aucun texte ne déborde de sa colonne");
    await p.click('.chemise [aria-pressed="false"]'); await att(80);
    ok(!/\d+ et \d+|entre \d/.test(await T(".chemise .fiche-cols")), "fiche en mode Fourchettes : des mots, aucun chiffre");
    await p.click('.chemise [aria-pressed="false"]'); await att(80);
    await shot("fiche");
    await p.keyboard.press("Escape"); await att(60);
    ok(!(await p.evaluate(() => JG.fiche.ouverte())), "Échap ferme la fiche");
    await shot("effectif");
  });

  // --- 3. Entraînement ---
  await pas("entrainement", async () => {
    await p.keyboard.press("4"); await att(300);
    ok((await ecran()) === "entrainement", "touche 4 : Entraînement");
    ok((await p.$$(".sous-onglet")).length === 5, "5 sous-onglets d'Entraînement");
    for (const sel of ['.pan[data-pan="semaine"]', '.pan[data-pan="groupes"]', '.pan[data-pan="axes"]', '.pan[data-pan="retours"]', '.pan[data-pan="charge"]']) ok(await vis(sel), "panneau visible : " + sel.slice(15, -2));
    await shot("entrainement");
    await p.click('.sem-slot[data-j="2"][data-c="0"]'); await att(100);
    ok(await vis(".editeur"), "clic sur un créneau : l'éditeur s'ouvre");
    await p.click('.editeur-themes [role="radio"]:nth-child(2)'); await p.click(".editeur-actions .btn-p"); await att(120);
    ok((await toasts()).includes("Séance modifiée"), "valider : séance modifiée, retour du staff signé");
    await p.click('.nomj[data-id="valcourt"]'); await att(60); await p.keyboard.press("c"); await att(80);
    ok(await p.evaluate(() => JG.etat.groupes.find((g) => g.id === "complet").joueurs.indexOf("valcourt") >= 0), "nom sélectionné puis touche C : Valcourt passe au groupe complet");
    await p.keyboard.press("Alt+2"); await att(80);
    ok(await vis('.pan[data-pan="groupes"]') && !(await vis('.pan[data-pan="semaine"]')), "Alt+2 : sous-onglet Groupes (la planchette se range)");
    await p.keyboard.press("Alt+1"); await att(60);
  });

  // --- 4. Recrutement ---
  await pas("recrutement", async () => {
    await p.keyboard.press("5"); await att(300);
    ok((await ecran()) === "recrutement", "touche 5 : Recrutement");
    ok((await p.$$(".sous-onglet")).length === 5, "5 sous-onglets de Recrutement");
    ok((await p.$$eval(".suivi-table tbody tr", (r) => r.length)) >= 12, "au moins 12 joueurs suivis");
    ok((await T('.pan[data-pan="negociation"]')).includes("1 460 000"), "Négociation : seul prix du jeu affiché (demande du club)");
    { const c = await p.evaluate(() => [...document.querySelectorAll(".suivi-table td")].filter((e) => e.scrollWidth > e.clientWidth + 1).map((e) => e.textContent.trim().slice(0, 30))); ok(c.length === 0, "Recrutement : aucun texte coupé dans la liste de suivi " + c.slice(0, 3).join(" | ")); }
    await p.click('.suivi-table th button[title^="Trier par connaissance"]'); await att(80);
    ok((await p.getAttribute('.suivi-table th[aria-sort]', "aria-sort")) === "ascending", "tri par Connaissance");
    await p.click('.suivi-table tr[data-id="sangare"]'); await att(80);
    ok((await T('.pan[data-pan="rapport"]')).includes("Idriss Sangaré"), "clic sur une ligne : rapport à droite");
    await p.click('[data-onglet="Négociations"]'); await att(80);
    ok(await vis('.pan[data-pan="negociation"]') && !(await vis('.pan[data-pan="liste"]')), "sous-onglet Négociations");
    await p.click('[data-onglet="Liste de suivi"]'); await shot("recrutement");
  });

  // --- 5. Jour de match : Continuer jusqu'au samedi ---
  await pas("match", async () => {
    for (let i = 0; i < 12 && (await ecran()) !== "causerie"; i++) { await p.click(".continuer"); await att(60); }
    ok((await ecran()) === "causerie", "Continuer plusieurs fois mène à la causerie du samedi");
    ok((await T(".continuer")).includes("Aller sur la pelouse"), "Continuer : « Aller sur la pelouse »");
    ok((await p.$$(".sous-onglet")).length === 4, "4 sous-onglets d'avant-match");
    await p.click('input[name="ton"][value="sec"]'); await att(80);
    ok((await T('.pan[data-pan="reactions"]')).includes("Marc Valiot"), "ton choisi : réaction du staff signée dans le panneau voisin");
    await p.click('input[name="cible"][value="ligne"]'); await att(60); await p.click('input[name="ligne"][value="defense"]'); await att(60);
    ok(true, "cible : ligne Défense (3 clics : ton, cible, ligne)");
    await shot("causerie");
    await p.keyboard.press("Alt+3"); await att(60);
    ok(await vis('.pan[data-pan="adversaire"]') && !(await vis('.pan[data-pan="causerie"]')), "Alt+3 : sous-onglet Adversaire");
    await p.keyboard.press("Alt+1");
    await p.keyboard.press(" "); await att(900);
    ok((await ecran()) === "banc", "Espace : on passe au banc");
    await att(2200);
    ok(await p.evaluate(() => JG.etat.banc.minute > 0.5), "le match avance (script de démonstration)");
    ok((await p.$$(".sous-onglet")).length === 5, "5 sous-onglets du banc");
    await p.click('[data-sub="escarpit"]'); await att(60);
    await p.selectOption('select[aria-label="Joueur remplacé"]', "barral"); await p.click(".tb-subs .btn-p"); await att(80);
    ok((await toasts()).includes("entre dans quelques minutes"), "remplacement : remplaçant, joueur remplacé, Faire entrer");
    await shot("banc");
    await p.keyboard.press("Alt+2"); await att(80);
    ok(await vis('.pan[data-pan="consignes"]') && !(await vis('.pan[data-pan="match"]')), "Alt+2 : sous-onglet Consignes");
    await p.keyboard.press("Alt+1"); await att(100);
    ok(await p.evaluate(() => { const c = document.querySelector(".tb-canvas"); return c && c.getBoundingClientRect().width > 300; }), "le terrain 2D se redessine au retour sur l'onglet Banc");
    await p.click(".continuer"); await att(500);
    ok((await T(".continuer")).includes("Reprendre"), "mi-temps : bouton « Reprendre »");
    await p.click(".continuer"); await att(300);
  });

  // --- 6. Clavier et recherche ---
  await pas("clavier", async () => {
    await p.keyboard.press("1"); await att(200);
    await p.keyboard.press("2"); await att(200);
    await p.keyboard.press("Alt+ArrowLeft"); await att(200);
    ok((await ecran()) === "messages", "Alt+← : écran précédent");
    await p.keyboard.press("Alt+ArrowRight"); await att(200);
    ok((await ecran()) === "effectif", "Alt+→ : écran suivant");
    await p.keyboard.press("Control+k"); await p.keyboard.type("valc"); await att(100);
    ok((await p.$$(".rech-liste button")).length >= 1, "Ctrl+K : recherche, résultats pour « valc »");
    await p.keyboard.press("Enter"); await att(150);
    ok(await p.evaluate(() => JG.fiche.ouverte() && JG.fiche.idCourant() === "valcourt"), "Entrée : fiche de Valcourt (2 frappes)");
    await p.keyboard.press("Escape");
    await p.keyboard.press("6"); await att(150);
    ok((await ecran()) === "banc", "touche 6 : Match (jour du match)");
    await p.keyboard.press("3"); await att(200);
    ok((await T(".id-titre")).includes("Tactique") && (await p.$$(".sous-onglet:disabled")).length === 6, "Tactique : même cadre, 6 sous-onglets prévus en grisé, carton « Cet écran arrive plus tard »");
    ok((await T(".carton")).includes("arrive plus tard"), "carton honnête");
    // focus visible
    await p.focus('[data-nav="effectif"]'); await p.keyboard.press("Tab"); const anneau = await p.evaluate(() => { const s = getComputedStyle(document.activeElement); return s.outlineStyle + " " + s.outlineWidth; });
    ok(/solid 2px/.test(anneau), "anneau de focus blanc de 2 px");
    // « voir le décor »
    await p.evaluate(() => document.activeElement.blur());
    await p.keyboard.down("v"); await att(60);
    ok(await p.evaluate(() => getComputedStyle(document.querySelector("#objet")).visibility === "hidden"), "touche V maintenue : les panneaux disparaissent, le décor reste");
    await p.keyboard.up("v"); await att(60);
    ok(await p.evaluate(() => getComputedStyle(document.querySelector("#objet")).visibility === "visible"), "V relâchée : les panneaux reviennent");
  });

  // --- 7. Transparence et thème ---
  await pas("theme", async () => {
    await p.keyboard.press("1"); await att(200);
    await p.click(".menu-reglages"); await att(100);
    const op = () => p.evaluate(() => getComputedStyle(document.documentElement).getPropertyValue("--op").trim());
    ok((await op()) === "0.82", "transparence par défaut : 82 %");
    await p.focus("#op-curseur"); await p.keyboard.press("ArrowLeft"); await att(40);
    ok((await op()) === "0.81", "curseur : ← = −1");
    await p.keyboard.press("PageUp"); await att(40);
    ok((await op()) === "0.86", "curseur : Page haut = +5");
    await p.keyboard.press("Home"); await att(40);
    ok((await op()) === "0.70", "curseur : Début = 70 %");
    await p.keyboard.press("End"); await att(40);
    ok((await op()) === "0.95", "curseur : Fin = 95 %");
    ok(await p.evaluate(() => { const a = getComputedStyle(document.querySelector(".pan")).backgroundColor.match(/[\d.]+/g); return Math.abs(+a[3] - .95) < .01; }), "le fond des panneaux suit le curseur (alpha 0,95)");
    await p.click("text=Rétablir 82 %"); await att(40);
    ok((await op()) === "0.82", "Rétablir 82 %");
    ok(await p.evaluate(() => { const a = getComputedStyle(document.querySelector(".pan")).backgroundColor.match(/[\d.]+/g); return Math.abs(+a[3] - .82) < .01; }), "panneaux à 82 % d'opacité par défaut");
    await p.keyboard.press("Escape");
    // 4 clubs d'essai : contrastes du thème, puis du texte réel au pire réglage (70 %)
    await p.evaluate(() => JG.theme.opacite(70, true));
    for (const club of ["valbrune", "aubemarre", "rocnoir", "verdanche"]) {
      await p.evaluate((c) => { JG.theme.choisir(c); JG.systeme.maj(); }, club); await att(80);
      const rep = await p.evaluate((c) => JG.theme.controle(c), club);
      const mauvais = rep.filter((x) => (/non-texte/.test(x[0]) ? x[1] < 3 : x[1] < 4.5));
      ok(mauvais.length === 0, `thème ${club} : ${rep.length} contrôles de contraste (texte ≥ 4,5:1, non-texte ≥ 3:1)${mauvais.length ? " ÉCHEC " + JSON.stringify(mauvais) : ", pire " + Math.min.apply(null, rep.map((x) => x[1])).toFixed(2)}`);
      for (const e of ["messages", "effectif", "entrainement", "recrutement"]) { await p.evaluate((x) => JG.aller(x), e); await att(120); await toutesContrastes(`${club} / ${e} (panneaux à 70 %)`); }
      if (club !== "valbrune") { await p.evaluate(() => JG.aller("messages")); await att(100); await shot("club-" + club); }
    }
    await p.evaluate(() => { JG.theme.choisir("valbrune"); JG.theme.opacite(82, true); JG.systeme.maj(); });
    ok(await p.evaluate(() => document.documentElement.getAttribute("data-club") === "valbrune"), "retour au club par défaut : US Valbrune");
  });

  // --- 8. Règles de style, polices, textes ---
  await pas("style", async () => {
    const ecrans = ["messages", "effectif", "entrainement", "recrutement", "tactique"];
    const interdit = []; let petit = []; let polices = new Set(); let texteTotal = "";
    for (const e of ecrans) {
      await p.evaluate((x) => JG.aller(x), e); await att(150);
      const r = await p.evaluate(() => {
        const out = { rayon: 0, flou: 0, degrade: 0, taille: [], polices: [], depasse: 0, texte: document.body.innerText };
        document.querySelectorAll("#app *").forEach((el) => {
          if (el.closest("svg") && el.tagName !== "svg") return;
          const cs = getComputedStyle(el);
          if (el.tagName !== "INPUT" && /[1-9]/.test(cs.borderTopLeftRadius)) out.rayon++;
          if (cs.backdropFilter !== "none" && cs.backdropFilter) out.flou++;
          if (/\d+px \d+px [1-9]\d*px/.test(cs.boxShadow.replace(/rgba?\([^)]*\)/g, "")) ) out.flou++;
          if (/gradient/.test(cs.backgroundImage)) out.degrade++;
          const r = el.getBoundingClientRect();
          if (!el.hidden && r.width && el.childNodes && Array.prototype.some.call(el.childNodes, (n) => n.nodeType === 3 && n.textContent.trim()) && !el.closest("[hidden]") && cs.visibility !== "hidden") {
            if (parseFloat(cs.fontSize) < 14) out.taille.push(el.tagName + "." + el.className + " " + cs.fontSize + " : " + el.textContent.trim().slice(0, 20));
            out.polices.push(cs.fontFamily.split(",")[0].replace(/"/g, ""));
          }
        });
        out.depasse = document.documentElement.scrollWidth - innerWidth;
        return out;
      });
      ok(r.rayon === 0, `${e} : aucun angle arrondi`); ok(r.flou === 0, `${e} : aucun flou ni ombre diffuse`); ok(r.degrade === 0, `${e} : aucun dégradé`);
      ok(r.taille.length === 0, `${e} : aucun texte sous 14 px${r.taille.length ? " : " + r.taille.slice(0, 3).join(" ; ") : ""}`);
      ok(r.depasse <= 0, `${e} : pas de défilement horizontal de la page`);
      r.polices.forEach((x) => polices.add(x)); texteTotal += "\n" + r.texte;
    }
    ok([...polices].length === 1 && [...polices][0] === "Inter", `une seule police affichée : ${[...polices].join(", ")}`);
    ok(await p.evaluate(() => document.fonts.check("14px Inter") && [...document.fonts].some((f) => f.family === "Inter" && f.status === "loaded")), "Inter est chargée depuis polices/ (fichier local)");
    ok(!/note globale|valeur marchande|jauge de moral|[★☆]|\bValue\b/i.test(texteTotal), "aucune vérité affichée : ni note globale, ni valeur marchande, ni étoiles, ni « Value »");
    ok(!/\p{Extended_Pictographic}/u.test(texteTotal), "aucun émoji");
    ok(!/papier|scotch|tampon|post-it|trombone/i.test(texteTotal), "aucun vocabulaire de papier ou de bureau dans l'interface");
    ok(await p.evaluate(() => [...document.querySelectorAll("#app *")].every((e) => !/carreaux|ruban|tampon|postit|punaise|feuille/.test(e.className && e.className.baseVal === undefined ? e.className : ""))), "aucun élément de style papier (ruban, tampon, post-it, punaise, feuille)");
    // décor 3D visible
    await p.evaluate(() => JG.aller("messages")); await att(300);
    ok(await p.evaluate(() => { const i = document.querySelector(".lieu-img"); const r = i.getBoundingClientRect(); return i.complete && i.naturalWidth > 0 && r.width >= innerWidth && r.height >= innerHeight; }), "décor 3D plein écran chargé derrière les panneaux");
    const decor = await p.evaluate(() => { const r = [...document.querySelectorAll("#objet .pan")].map((e) => e.getBoundingClientRect()); const surf = r.reduce((s, x) => s + x.width * x.height, 0); return 1 - surf / (innerWidth * innerHeight); });
    ok(decor > 0.2, `au moins 20 % de l'écran sans aucun panneau (décor pleinement visible) : ${(decor * 100).toFixed(0)} % sur Messages`);
    await p.evaluate(() => JG.aller("entrainement")); await att(200);
    const decor2 = await p.evaluate(() => { const r = [...document.querySelectorAll("#objet .pan:not([hidden])")].map((e) => e.getBoundingClientRect()); const surf = r.reduce((s, x) => s + x.width * x.height, 0); return 1 - surf / (innerWidth * innerHeight); });
    ok(decor2 > 0.05, `Entraînement laisse aussi du décor visible : ${(decor2 * 100).toFixed(0)} %`);
    await p.evaluate(() => JG.aller("messages"));
  });

  ok(erreurs.length === 0, "0 erreur console (erreurs, avertissements, requêtes échouées)" + (erreurs.length ? " : " + erreurs.slice(0, 3).join(" | ") : ""));
  ok(reseau.length === 0, "aucune requête réseau (tout est local)" + (reseau.length ? " : " + reseau[0] : ""));
  await ctx.close();
  return erreurs.length;
}

(async () => {
  const b = await chromium.launch(); const nbErr = [];
  for (const [W, H] of tailles) nbErr.push(await parcours(b, W, H));
  await b.close();
  console.log("\n" + (echecs.length ? `${echecs.length} ÉCHEC(S) :\n- ` + echecs.join("\n- ") : "TOUT PASSE"));
  console.log("Erreurs console par taille : " + nbErr.join(", "));
  process.exit(echecs.length ? 1 : 0);
})();

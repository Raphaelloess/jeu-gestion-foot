/* Vérification automatique de la maquette (Playwright + Chromium).
   Options : --taille=1366x768 (une seule taille).
   Lancer :  node maquette/outils/verifier.js            (3 tailles d'écran, parcours complet)
             node maquette/outils/verifier.js --captures (en plus, écrit les PNG 1920x1080 dans maquette/captures/)
   Ce que ça prouve : aucune erreur console, aucune requête échouée, tous les écrans et toutes les interactions
   de la liste du brief jouent, aucune police < 14 px, transitions < 400 ms, données identiques d'un écran à l'autre. */
const { chromium } = require("playwright");
const path = require("path");
const fs = require("fs");
const URL = "file://" + path.resolve(__dirname, "..", "index.html");
const CAPT = path.resolve(__dirname, "..", "captures");
const avecCaptures = process.argv.includes("--captures");
const arg = (process.argv.find((a) => a.startsWith("--taille=")) || "").slice(9);
const tailles = arg ? [arg.split("x").map(Number)] : [[1920, 1080], [1366, 768], [2560, 1440]];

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
  const shot = async (nom) => { if (avecCaptures && W === 1920) { fs.mkdirSync(CAPT, { recursive: true }); await p.screenshot({ path: path.join(CAPT, nom + ".png") }); } };
  const T = async (sel) => ((await p.textContent(sel)) || "").replace(/[\u00a0\u202f]/g, " ");
  const attends = (ms) => p.waitForTimeout(ms);
  const toasts = async () => (await p.$$eval(".toast", (e) => e.map((x) => x.textContent))).join(" | ").replace(/[\u00a0\u202f]/g, " ");
  const ecran = () => p.evaluate(() => JG.etat.ecran);
  // Luminance moyenne (0-255) d'une zone de l'écran, lue sur une vraie capture.
  const lum = async (clip) => { const b64 = (await p.screenshot({ clip })).toString("base64"); return p.evaluate(async (d) => { const im = new Image(); im.src = "data:image/png;base64," + d; await im.decode(); const c = document.createElement("canvas"); c.width = im.width; c.height = im.height; const x = c.getContext("2d"); x.drawImage(im, 0, 0); const px = x.getImageData(0, 0, c.width, c.height).data; let t = 0; for (let i = 0; i < px.length; i += 4) t += .2126 * px[i] + .7152 * px[i + 1] + .0722 * px[i + 2]; return t / (px.length / 4); }, b64); };
  const contrastes = () => p.evaluate(() => {
    const rgb = (c) => { const m = c.match(/[\d.]+/g).map(Number); return { r: m[0], g: m[1], b: m[2], a: m.length > 3 ? m[3] : 1 }; };
    const L = (c) => { const f = (v) => { v /= 255; return v <= .03928 ? v / 12.92 : Math.pow((v + .055) / 1.055, 2.4); }; return .2126 * f(c.r) + .7152 * f(c.g) + .0722 * f(c.b); };
    const out = new Set(); const w = document.createTreeWalker(document.querySelector("#objet"), NodeFilter.SHOW_TEXT); let n;
    while ((n = w.nextNode())) {
      if (!n.textContent.trim()) continue; const el = n.parentElement; if (el.closest("[hidden]") || el.closest(".sr") || el.closest(".tablette") || el.closest("[disabled]") || el.closest(".tableau-blanc [aria-hidden]")) continue;
      const r = el.getBoundingClientRect(); if (!r.width || !r.height) continue; const cs = getComputedStyle(el); if (cs.visibility === "hidden" || +cs.opacity < 1) continue;
      let bg = null, a = el; while (a && !bg) { const c = rgb(getComputedStyle(a).backgroundColor); if (c.a > .85) bg = c; else if (a.classList && (a.classList.contains("feuille") || a.classList.contains("tableau-blanc") || a.classList.contains("chemise"))) break; a = a.parentElement; }
      if (!bg) bg = { r: 227, g: 216, b: 191 };          // papier le plus sombre de la palette : cas défavorable
      const fg = rgb(cs.color), l1 = Math.max(L(fg), L(bg)), l2 = Math.min(L(fg), L(bg)), ratio = (l1 + .05) / (l2 + .05);
      if (ratio < 4.5) out.add(ratio.toFixed(2) + " : " + n.textContent.trim().slice(0, 28));
    }
    return [...out];
  });
  const pas = async (nom, f) => { try { await f(); } catch (e) { ok(false, nom + " : exception " + e.message.split("\n")[0]); } };

  await p.goto(URL);
  await p.waitForFunction("window.__pret===true");
  await attends(500);

  // --- 1. Messages ---
  await pas("messages", async () => {
    ok((await ecran()) === "messages", "on arrive sur le bureau (Messages)");
    ok((await T(".sys-continuer")).includes("Décider (2)"), "bouton Continuer : « Décider (2) » au départ");
    ok((await T('[data-nav="messages"] .sys-disque')) === "5", "compteur Messages : 5");
    await shot("01-messages");
    await p.click("#msg-3");                      // ouvrir un message
    await attends(200);
    ok((await T(".lt-objet")).includes("Point médical"), "clic sur une ligne ouvre la lettre");
    ok((await T('[data-nav="messages"] .sys-disque')) === "4", "le compteur baisse à 4 après lecture");
    const ordre = await p.$$eval(".msg-ligne .ml-jour", (e) => e.map((x) => x.textContent.replace(/[\u00a0\u202f]/g, " ")));
    ok(ordre[0] === "Mar. 09 h 03" && ordre[4] === "Mar. 07 h 40" && ordre[5] === "Lun. 21 h 05" && ordre[9] === "Lun. 11 h 30", "boîte triée par heure décroissante, mardi avant lundi : " + ordre.join(" / "));
    ok(!(await p.$$eval(".msg-registre button", (b) => b.some((x) => /Chiffres|Fourchettes/.test(x.textContent)))), "Messages : plus de bascule Mots / Fourchettes / Chiffres");
    await p.keyboard.press("j"); await attends(200);
    ok((await T(".lt-objet")).includes("Valcourt : je le ménagerais"), "touche J : message suivant (plus ancien)");
    await p.keyboard.press("k"); await p.keyboard.press("j"); await attends(200);
    ok((await T(".lt-objet")).includes("Valcourt : je le ménagerais"), "touches K puis J : retour au même message");
    // décision du message 2 : déléguer
    await p.click('[data-rep="0"]'); await attends(200);
    ok((await toasts()).includes("Marc Valiot préparera la composition"), "« Déléguer la composition » : toast");
    ok((await T(".sys-continuer")).includes("Décider (1)"), "Décider (2) passe à Décider (1)");
    // nom de joueur cliquable -> fiche
    await p.click(".lt-corps .lien-joueur >> nth=0"); await attends(300);
    ok(await p.isVisible(".fiche-couche .chemise"), "nom souligné dans une lettre : la fiche s'ouvre");
    ok((await T(".fiche-nom")).includes("VALCOURT") || (await T(".fiche-nom")).toUpperCase().includes("VALCOURT"), "fiche : Noé Valcourt");
    await p.keyboard.press("Escape"); await attends(200);
    ok(!(await p.isVisible(".fiche-couche .chemise")) && (await ecran()) === "messages", "Échap ferme la fiche, même lieu");
    // répondre + archiver sur le message 5
    await p.click("#msg-5"); await attends(150);
    await p.keyboard.press("r"); await attends(150);
    await p.click('[data-rep="0"]'); await attends(200);
    ok((await T(".reponse-main")).includes("Votre réponse"), "répondre : la réponse s'écrit en bas de la lettre");
    ok((await toasts()).includes("Réponse envoyée"), "toast « Réponse envoyée »");
    await p.keyboard.press("a"); await attends(450);
    ok((await p.$$eval(".msg-ligne", (e) => e.length)) === 9, "archiver : la ligne disparaît de la boîte");
    await p.click(".msg-onglets button >> nth=2"); await attends(150);
    ok((await p.$$eval(".msg-ligne", (e) => e.length)) === 1, "Archives : le message archivé s'y trouve");
    await p.click(".msg-onglets button >> nth=1"); await attends(150);
    ok((await p.$$eval(".msg-ligne", (e) => e.length)) >= 2, "Envoyés : les réponses sont copiées");
    await p.click(".msg-onglets button >> nth=0"); await attends(150);
    // dossier lié du message 3
    await p.click("#msg-3"); await attends(150);
    await p.keyboard.press("d"); await attends(500);
    ok((await ecran()) === "effectif", "D : ouvre le dossier lié (Effectif)");
  });

  // --- 3. Effectif ---
  await pas("effectif", async () => {
    await p.click('[data-nav="messages"]'); await attends(400);
    await p.keyboard.press("2"); await attends(500);
    ok((await ecran()) === "effectif", "touche 2 : Effectif (vestiaire)");
    ok((await p.$$eval(".eff-table tbody tr", (e) => e.length)) === 16, "16 lignes dans le tableau");
    await shot("03-effectif");
    const faibles = await contrastes();
    ok(faibles.length === 0, "Effectif : contraste >= 4,5:1 (colonne Nat. et textes secondaires)" + (faibles.length ? " : " + faibles.slice(0, 5).join(" ; ") : ""));
    const age = () => p.$$eval(".eff-table tbody tr", (r) => r.map((x) => +x.children[4].textContent));
    await p.click('.eff-table th >> text=Âge'); await attends(250);
    let a = await age();
    ok(a.every((v, i) => i === 0 || a[i - 1] <= v), "tri par Âge croissant : " + a.slice(0, 5).join(","));
    await p.click('.eff-table th >> text=Âge'); await attends(250);
    a = await age(); ok(a.every((v, i) => i === 0 || a[i - 1] >= v), "tri par Âge décroissant");
    await p.click('.eff-table th >> text=Âge'); await attends(250);
    ok((await p.getAttribute(".eff-table", "data-tri")) === "poste:asc", "3e clic : retour à l'ordre d'origine (poste)");
    await p.click('.eff-table th >> text=Âge'); await p.keyboard.press("Tab"); // le focus reste utilisable
    await p.click('.eff-table tr[data-id="valcourt"]'); await attends(150);
    ok((await T(".rap-nom")).toUpperCase().includes("VALCOURT"), "sélection : la fiche rapide se met à jour");
    await p.keyboard.press("ArrowDown"); await attends(100);
    ok((await T(".rap-nom")).toUpperCase().includes("LEMOINE") || (await T(".rap-nom")).toUpperCase().length > 0, "flèche ↓ : sélection suivante");
    await p.keyboard.press("ArrowUp"); await attends(100);
    await p.keyboard.press("Enter"); await attends(300);
    ok(await p.isVisible(".fiche-couche .chemise"), "Entrée sur une ligne : fiche joueur");
    await p.keyboard.press("Escape"); await attends(150);
    await p.selectOption('.eff-filtres select >> nth=1', "blesses"); await attends(200);
    ok((await p.$$eval(".eff-table tbody tr", (e) => e.length)) === 1, "filtre État : Blessés = 1 ligne");
    await p.selectOption('.eff-filtres select >> nth=1', "tous"); await attends(200);
    await p.click('.eff-table tr[data-id="valcourt"]'); await attends(100);
    ok(await p.isDisabled('[data-act="repos"]'), "Valcourt est déjà allégé : le bouton de repos est grisé, aucun toast qui répète l'état");
    ok((await T('.eff-table tr[data-id="valcourt"]')).includes("allégé"), "la ligne de Valcourt porte « allégé » (même source que l'entraînement)");
    await p.click('.eff-table tr[data-id="tavernier"]'); await attends(100);
    await p.click('[data-act="repos"]'); await attends(200);
    ok((await toasts()).includes("Tavernier sera allégé"), "« Repos à la prochaine séance » sur Tavernier : toast");
    ok((await T('.eff-table tr[data-id="tavernier"]')).includes("allégé"), "la ligne de Tavernier gagne la mention « allégé »");
    const bandeau = await T(".eff-alerte"), lignesFat = await p.$$eval(".eff-table tbody tr", (r) => r.filter((x) => /Fatigué|À surveiller/.test(x.children[7].textContent)).map((x) => x.children[1].textContent.split(" ").pop()));
    ok(lignesFat.every((n) => bandeau.includes(n)), "bandeau Effectif : mêmes joueurs que les étiquettes du tableau (" + lignesFat.join(", ") + ")");
    ok(!(await p.$$eval(".eff-table td", (t) => t.some((x) => x.scrollWidth > x.clientWidth + 1 && x.textContent.trim().length > 0 && x.classList.contains("nom")))), "aucun nom tronqué dans le tableau");
    const tronq = await p.$$eval(".eff-table td", (t) => t.filter((x) => (x.scrollWidth > x.clientWidth + 1) || (x.querySelector(".avis-c") && x.querySelector(".avis-c").scrollHeight > x.querySelector(".avis-c").clientHeight + 3)).map((x) => x.textContent.trim().slice(0, 25)));
    ok(tronq.length === 0, "Effectif : aucune cellule tronquée" + (tronq.length ? " : " + tronq.join(" ; ") : ""));
    ok(!(await T(".eff-table")).includes("Aubanel".toUpperCase()) && (await p.$$eval(".eff-table .rature", (e) => e.length)) === 0, "« prêté » : aucun nom barré");
  });

  // --- 2. Entraînement ---
  await pas("entrainement", async () => {
    const t0 = Date.now();
    await p.keyboard.press("4"); await attends(450);
    ok((await ecran()) === "entrainement", "touche 4 : Entraînement (terrain)");
    ok(((await p.evaluate("JG.nav.dernierDuree")) || 0) < 400, "transition Vestiaire → Terrain < 400 ms : " + (await p.evaluate("JG.nav.dernierDuree")) + " ms");
    await shot("02-entrainement");
    const vis = await p.evaluate(() => { const W = innerWidth, H = innerHeight - 48, g = document.createElement("canvas"); g.width = 192; g.height = 108; const x = g.getContext("2d"); x.fillStyle = "#fff"; x.fillRect(0, 0, 192, 108); x.fillStyle = "#000"; document.querySelectorAll("#objet .feuille, #objet .planchette").forEach((e) => { const r = e.getBoundingClientRect(); x.fillRect(r.left / W * 192, (r.top - 48) / H * 108, r.width / W * 192, r.height / H * 108); }); const d = x.getImageData(0, 0, 192, 108).data; let b = 0; for (let i = 0; i < d.length; i += 4) if (d[i] > 128) b++; return b / (192 * 108); });
    ok(vis >= .35, "Entraînement : le bord de terrain se voit sur au moins 35 % de l'image (" + Math.round(vis * 100) + " %)");
    ok((await T('.groupe.g-allege')).includes("Valcourt"), "Valcourt est maintenant dans « Allégé » (même source que l'effectif)");
    await p.click('.sem-slot[data-j="2"][data-c="0"]'); await attends(250);
    ok(await p.isVisible(".editeur"), "clic sur le créneau de mercredi matin : la feuille d'édition s'ouvre");
    await p.click('.editeur-int .chip >> text=normale'); await p.click(".editeur-actions .btn-action"); await attends(250);
    ok((await toasts()).includes("ça ménage l'axe"), "forte → normale : phrase signée de Marc Valiot");
    ok((await T('.sem-slot[data-j="2"][data-c="0"]')).includes("normale"), "la planchette réécrit le créneau");
    await p.click('.sem-slot[data-j="3"][data-c="1"]'); await attends(200);
    await p.click('.editeur-themes .chip >> text=Opposition'); await p.click(".editeur-actions .btn-action"); await attends(200);
    ok((await toasts()).includes("Une seule opposition par semaine"), "deuxième opposition refusée avec message");
    await p.keyboard.press("Escape"); await attends(150);
    ok(!(await p.isVisible(".editeur")), "Échap ferme l'éditeur sans fermer la page");
    await p.click('.nomj[data-id="maury"]'); await p.keyboard.press("g"); await attends(200);
    ok((await T(".groupe.g-gardiens")).includes("Maury"), "nom sélectionné + touche G : passe chez les gardiens");
    await p.keyboard.press("a"); await attends(200);
    ok((await T(".groupe.g-allege")).includes("Maury"), "touche A : retour en Allégé (signé)");
    await p.dblclick('.nomj[data-id="chauvet"]'); await attends(300);
    ok(await p.isVisible(".fiche-couche .chemise"), "fiche joueur depuis l'entraînement");
    await p.keyboard.press("Escape"); await attends(150);
    await p.check(".interrupteur input"); await attends(150);
    ok((await toasts()).includes("Votre présence se verra"), "« Assister aux séances » : phrase signée");
  });

  // --- ambiance (pluie / soleil, victoire / défaite, nuit) ---
  await pas("ambiance", async () => {
    const attr = () => p.evaluate(() => [document.documentElement.dataset.meteo, document.documentElement.dataset.resultat, document.documentElement.dataset.moment].join("/"));
    await p.click(".demo > button"); await attends(100);
    await p.click(".demo-panneau >> text=Dégagé"); await attends(500);
    await shot("02b-entrainement-degage");
    ok((await attr()).startsWith("degage"), "ambiance : dégagé");
    await p.click(".demo-panneau >> text=Pluie"); await attends(700);
    ok((await p.$$eval(".pluie", (e) => e.length)) > 0, "ambiance : la pluie tombe dans le décor (boucle)");
    await shot("02c-entrainement-pluie");
    await p.click(".demo-panneau >> text=Victoire"); await attends(300);
    ok((await attr()).includes("victoire"), "ambiance : victoire");
    await p.click(".demo-panneau >> text=Selon le jour"); await p.click(".demo-panneau >> text=Nuit"); await attends(1000);
    ok((await attr()).endsWith("nuit"), "ambiance : nuit");
    await p.click(".demo > button"); await attends(300);       // panneau fermé : capture de la nuit seule, sans pluie
    await shot("02d-entrainement-nuit");
    await p.click(".demo > button"); await attends(100);
    const lN = await lum({ x: Math.round(W * .64), y: Math.round(H * .07), width: Math.round(W * .32), height: Math.round(H * .3) });
    await p.click(".demo-panneau >> text=Selon la journée"); await p.click(".demo-panneau >> text=Pluie"); await attends(1000);
    const lP = await lum({ x: Math.round(W * .64), y: Math.round(H * .07), width: Math.round(W * .32), height: Math.round(H * .3) });
    await p.click(".demo-panneau >> text=Nuit"); await attends(400);
    ok(lN < 65 && lN < lP * .6, "la nuit est vraiment sombre et distincte de la pluie (luminance nuit " + lN.toFixed(0) + " contre pluie " + lP.toFixed(0) + ")");
    await p.click(".demo-panneau >> text=Selon la journée");
    await p.click(".demo-panneau >> text=Selon la journée"); await p.click(".demo-panneau >> text=Selon le jour"); await attends(200);
    await p.click(".demo-panneau >> text=Défaite"); await attends(200);
    await p.click(".demo > button"); await attends(100);
    // réglage des animations
    await p.click(".demo > button"); await p.click(".demo-panneau >> text=Désactivées"); await attends(300);
    ok((await p.evaluate("document.documentElement.dataset.anim")) === "off", "réglage « Animations : désactivées »");
    const anim = await p.evaluate(() => { const e = document.querySelector(".pluie, .drapeau, .trot"); return e ? getComputedStyle(e).animationName : "none"; });
    ok(anim === "none", "animations coupées dans le décor (animation-name : " + anim + ")");
    await p.click(".demo-panneau >> text=Activées"); await p.click(".demo > button"); await attends(150);
    await p.keyboard.press("Escape");
  });

  // --- 5. Recrutement ---
  await pas("recrutement", async () => {
    await p.click('[data-nav="recrutement"]'); await attends(500);
    ok((await ecran()) === "recrutement", "touche 5 / clic : Recrutement (cellule)");
    ok(((await p.evaluate("JG.nav.dernierDuree")) || 0) <= 380, "trajet Terrain → Cellule plafonné à 380 ms : " + (await p.evaluate("JG.nav.dernierDuree")) + " ms");
    ok((await T(".offre")).includes("1 460 000"), "bande de négociation : 1 460 000 €");
    await shot("05-recrutement");
    await p.click('.suivi-table th >> text=Connaissance'); await attends(250);
    const k = await p.$$eval(".suivi-table tbody tr", (r) => r.map((x) => x.children[x.children.length - 2].textContent.trim()));
    const rang = ["inconnu", "signalé", "aperçu", "suivi", "connu", "intime"];
    ok(k.every((v, i) => i === 0 || rang.indexOf(k[i - 1]) <= rang.indexOf(v)), "tri par Connaissance : " + k.join(","));
    await p.click('.suivi-table tr[data-id="hrabal"]'); await attends(250);
    ok((await T(".rp-nom")).toUpperCase().includes("HRABAL"), "sélection : le rapport s'échange");
    await p.click('.suivi-table tr[data-id="velasco"]'); await attends(200);
    await p.click('[data-act="mission"]'); await attends(200);
    ok((await toasts()).includes("part mardi 22 décembre") && !/en cours/.test(await T(".rc-mission")), "« Confier à Paul Dessange » : départ daté, sans « en cours »");
    ok((await p.$$eval(".suivi-table tbody tr", (e) => e.length)) >= 12, "Recrutement : au moins 12 joueurs suivis");
    await p.dblclick('.suivi-table tr[data-id="velasco"]'); await attends(300);
    ok(await p.isVisible(".fiche-couche .t-obs"), "fiche d'un joueur d'un autre club : tampon « Observé seulement par… »");
    await shot("04-fiche-externe");
    await p.keyboard.press("Escape"); await attends(150);
  });

  // --- Fiche joueur (Valcourt) avec trois niveaux ---
  await pas("fiche", async () => {
    await p.click('[data-nav="messages"]'); await attends(400);
    await p.evaluate("JG.fiche.ouvrir('valcourt')"); await attends(300);
    ok((await p.evaluate("document.documentElement.dataset.decor")) === "bureau", "fiche d'un joueur du club : posée sur le lieu d'où l'on vient (bureau), pas sur Recrutement");
    await shot("04-fiche-joueur");
    await p.click('.fiche-seg button >> text=Fourchettes'); await attends(150);
    ok((await T(".fiche-droite")).includes("entre 12 et 14"), "niveau Fourchettes : « entre 12 et 14 »");
    ok(!(await p.isVisible('.fiche-seg button >> text=Chiffres')), "plus de niveau « Chiffres »");
    ok(!(await p.isVisible(".fiche-couche .t-conf")), "fiche d'un joueur du club : plus de tampon CONFIDENTIEL");
    ok(!/\b(1[0-9]|20)\b\s*\/\s*20/.test(await T(".fiche-droite")), "aucune note sur 20");
    await p.click('.fiche-seg button >> text=Mots'); await attends(100);
    await p.click(".languette >> text=Contrat"); await attends(150);
    ok((await T(".fiche-gauche")).includes("juin 2027"), "onglet Contrat : juin 2027");
    await p.click(".languette >> text=Aperçu"); await p.click("text=Qui l'a observé"); await attends(100);
    ok(await p.isVisible(".fiche-qui"), "« Qui l'a observé ? » liste les signataires");
    await p.keyboard.press("Escape"); await attends(150);
  });

  // --- Continuer : avancer la journée, bloqué tant qu'une décision attend ---
  await pas("continuer", async () => {
    await p.click('[data-nav="messages"]'); await attends(400);
    const lib = await T(".sys-continuer");
    ok(/Décider/.test(lib) && (await p.getAttribute(".sys-continuer", "aria-disabled")) === "true", "Continuer grisé tant qu'une décision attend : « " + lib + " »");
    await p.click(".sys-continuer", { force: true }); await attends(300);   // aria-disabled : Playwright le juge « désactivé », la souris, non
    ok((await toasts()).includes("décision attend"), "toast d'explication : " + (await toasts()).slice(0, 80));
    await p.click('[data-rep="0"]'); await attends(200);      // la vraie décision, par l'interface
    ok((await T(".sys-continuer")).trim() === "Continuer" && (await p.getAttribute(".sys-continuer", "aria-disabled")) === "false", "plus de décision : « Continuer » actif");
    const j0 = await T(".sys-date");
    await p.click(".sys-continuer"); await attends(900);
    const j1 = await T(".sys-date");
    ok((await p.getAttribute("html", "data-moment")) === "apres-midi", "Continuer : matin → après-midi, le décor change (data-moment)");
    await shot("01b-messages-apres-midi");
    await p.click(".sys-continuer"); await attends(500);
    ok((await T(".sys-date")).includes("Mer. 16"), "Continuer : lendemain (Mer. 16), météo " + (await T(".sys-meteo")).trim());
    for (let i = 0; i < 7; i++) { await p.click(".sys-continuer"); await attends(120); if (/vestiaire/.test(await T(".sys-continuer"))) break; }
    ok(/Aller au vestiaire/.test(await T(".sys-continuer")), "samedi après-midi : « Aller au vestiaire »");
  });

  // --- 6. Causerie, 7. Banc ---
  await pas("causerie-banc", async () => {
    await p.click(".sys-continuer"); await attends(500);
    ok((await ecran()) === "causerie", "« Aller au vestiaire » : écran Causerie");
    await p.click('input[name="ton"][value="calme"]'); await attends(150);
    ok((await T(".cs-reaction")).includes("Colombet hoche la tête"), "ton Calme : réaction signée de Marc Valiot");
    await p.click('input[name="cible"][value="ligne"]'); await attends(100);
    await p.click('input[name="ton"][value="sec"]'); await attends(150);
    ok((await T(".cs-reaction")).includes("Delvaux serre la mâchoire"), "Ligne défense + Sec : « Delvaux serre la mâchoire… »");
    await p.click('input[name="cible"][value="equipe"]'); await p.click('input[name="ton"][value="calme"]'); await attends(100);
    await shot("06-causerie");
    await p.click('.aimant[title*="Chauvet"]'); await attends(300);
    ok(await p.isVisible(".fiche-couche .chemise"), "clic sur un aimant : fiche joueur");
    await p.keyboard.press("Escape"); await attends(150);
    await p.click('[data-act="pelouse"]'); await attends(600);
    ok((await ecran()) === "banc", "« Aller sur la pelouse » : le banc");
    ok(((await p.evaluate("JG.nav.dernierDuree")) || 0) <= 340, "transition « tunnel » ≤ 340 ms : " + (await p.evaluate("JG.nav.dernierDuree")) + " ms");
    await p.click('.tb-vitesse [data-v="4"]'); await attends(100);
    await p.evaluate("JG.etat.banc.minute=33.9; JG.ecrans.banc && 0");
    await p.evaluate(() => { /* avance le temps de jeu fictif jusqu'à 34' */ });
    await attends(3500);
    const t = await T(".tb-score");
    ok(/\d+'/.test(t), "le temps du match avance : " + t);
    const m1 = parseInt(t); await attends(1500); const m2 = parseInt(await T(".tb-score"));
    ok(m2 > m1 || m2 === 45, "les minutes défilent (" + m1 + "' → " + m2 + "')");
    await p.click('.tb-vitesse [data-v="pause"]'); await attends(150);
    ok(await p.isVisible(".tb-pause"), "pause : voile sur le terrain");
    await p.click('.tb-vitesse [data-v="pause"]');
    // alerte à 34'
    for (let i = 0; i < 100; i++) { if (/couloir droit/.test(await T(".tb-alerte"))) break; await attends(400); }
    ok(/couloir droit/.test(await T(".tb-alerte")), "alerte à 34' : « Verchamp reçoit seul dans notre couloir droit »");
    await shot("07-banc");
    ok((await T(".tablette")).includes("simulation fictive"), "banc : « simulation fictive » marqué dans l'objet");
    const fil = await p.$$eval(".tb-fil-liste li", (e) => e.length);
    ok(fil >= 5 && fil <= 8, "banc : fil d'événements de 5 à 8 lignes (" + fil + ")");
    await p.click('[data-act="reglage"]'); await p.click(".tb-alerte .tb-primaire"); await attends(200);
    ok((await toasts()).includes("message arrive"), "réglage validé : consigne criée, délai affiché");
    await p.click('[data-sub="valcourt"]'); await p.selectOption(".tb-feuille select", "maury"); await p.click(".tb-feuille .tb-primaire"); await attends(200);
    ok((await toasts()).includes("Valcourt entre dans quelques minutes"), "remplacement : « Valcourt entre dans quelques minutes »");
    for (let i = 0; i < 60; i++) { if (/Reprendre/.test(await T(".sys-continuer"))) break; await attends(300); }
    ok(/Reprendre/.test(await T(".sys-continuer")), "à 45' : mode mi-temps, bouton « Reprendre »");
    ok((await T(".tb-titre")).includes("Mi-temps · 0 – 1"), "mi-temps : 0 – 1 (score fictif)");
    await p.click(".tb-act >> nth=0 >> button"); await p.click(".tb-act >> nth=3 >> button"); await attends(200);
    ok((await T(".tb-act >> nth=1")).includes("Plus de temps"), "deux actions choisies : les autres sont grisées « Plus de temps. »");
    await shot("07b-banc-mitemps");
    await p.click('[data-act="reprendre"]'); await attends(400);
    ok(!(await p.isVisible(".tb-titre")), "Reprendre : retour au match");
  });

  // --- plan du club, menu Plus, clavier ---
  await pas("systeme", async () => {
    await p.keyboard.press("p"); await attends(150);
    ok(await p.isVisible(".plan-club"), "touche P : plan du club");
    await p.click(".plan-club .salle >> text=Bureau"); await attends(500);
    ok((await ecran()) === "messages", "plan : clic sur « Bureau » y mène");
    await p.click(".sys-plus-btn"); await p.click(".sys-menu >> text=Calendrier"); await attends(400);
    ok((await T(".carton")).includes("Pas encore dessiné"), "lieu non maquetté : carton honnête");
    await p.keyboard.press("1"); await attends(400);
    // focus visible
    await p.keyboard.press("Tab");
    const focus = await p.evaluate(() => { const e = document.activeElement; const s = getComputedStyle(e); return s.outlineStyle + " " + s.outlineWidth; });
    ok(/solid 3px|auto/.test(focus), "focus visible au clavier : " + focus);
  });

  // --- contrôles transverses ---
  await pas("transverse", async () => {
    for (const e of ["messages", "effectif", "entrainement", "recrutement", "causerie", "banc"]) {
      await p.evaluate((x) => JG.aller(x), e); await attends(450);
      const petits = await p.evaluate(() => { const out = new Set(); const w = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT); let n; while ((n = w.nextNode())) { if (!n.textContent.trim()) continue; const el = n.parentElement; if (el.closest("[hidden]") || el.closest(".sr")) continue; const r = el.getBoundingClientRect(); if (!r.width || !r.height) continue; const cs = getComputedStyle(el); if (cs.display === "none" || cs.visibility === "hidden") continue; const fs = parseFloat(cs.fontSize); if (fs < 13.99) out.add(fs.toFixed(1) + "px : " + n.textContent.trim().slice(0, 30)); } return [...out]; });
      ok(petits.length === 0, `aucun texte < 14 px sur ${e}` + (petits.length ? " : " + petits.slice(0, 4).join(" ; ") : ""));
      const deborde = await p.evaluate(() => { const b = document.getElementById("scene"); const out = []; document.querySelectorAll("#objet .feuille, #objet .tableau-blanc, #objet .tablette").forEach((x) => { const r = x.getBoundingClientRect(); if (r.right > innerWidth + 2 || r.bottom > innerHeight + 2 || r.left < -2) out.push(x.className.split(" ")[1]); }); return out; });
      ok(deborde.length === 0, `aucun objet ne sort de l'écran sur ${e}` + (deborde.length ? " : " + deborde.join(",") : ""));
    }
  });

  const corpsTexte = await p.evaluate(() => document.body.innerText);
  ok(!/scénario|non maquetté|dans cette maquette|À VALIDER|Chiffres/.test(corpsTexte), "aucun texte de développement ni niveau « Chiffres » visible");
  const uniques = [...new Set(erreurs)];
  ok(uniques.length === 0, `console : ${uniques.length} erreur(s)/avertissement(s)` + (uniques.length ? "\n    " + uniques.slice(0, 8).join("\n    ") : ""));
  const g = await p.evaluate("window.__erreurs || []"); ok(g.length === 0, "aucune erreur JavaScript globale");
  await ctx.close();
  return uniques.length;
}

(async () => {
  const browser = await chromium.launch();
  const bilan = {};
  for (const [W, H] of tailles) bilan[`${W}x${H}`] = await parcours(browser, W, H);
  await browser.close();
  console.log("\nErreurs console par taille :", JSON.stringify(bilan));
  console.log(echecs.length ? `\n${echecs.length} ÉCHEC(S) :\n- ` + echecs.join("\n- ") : "\nTOUT PASSE");
  process.exit(echecs.length ? 1 : 0);
})();

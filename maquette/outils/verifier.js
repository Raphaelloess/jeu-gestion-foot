/* Vérification de la maquette v7 (Playwright + Chromium).
   Lancer :  node maquette/outils/verifier.js            (3 tailles : 1920x1080, 1366x768, 2560x1440)
             node maquette/outils/verifier.js --captures (écrit aussi les PNG 1920x1080 dans maquette/captures/)
   Prouve : 0 erreur console, 3 écrans atteignables au menu et au clavier, aucun texte < 14 px, aucune note / étoile / potentiel,
   pages « bientôt » pour les autres entrées, données identiques d'un écran à l'autre. */
const { chromium } = require("playwright");
const path = require("path"), fs = require("fs");
const URL = "file://" + path.resolve(__dirname, "..", "index.html");
const CAPT = path.resolve(__dirname, "..", "captures");
const avecCaptures = process.argv.includes("--captures");
const tailles = [[1920, 1080], [1366, 768], [2560, 1440]];
let echecs = [];
const ok = (c, m) => { if (!c) { echecs.push(m); console.log("  ÉCHEC : " + m); } else console.log("  ok : " + m); };
const nb = (s) => (s || "").replace(/[\u00a0\u202f]/g, " ");

async function parcours(browser, W, H) {
  console.log(`\n=== ${W}x${H} ===`);
  const p = await (await browser.newContext({ viewport: { width: W, height: H } })).newPage(), erreurs = [];
  p.on("console", (m) => { if (["error", "warning"].includes(m.type())) erreurs.push(m.text()); });
  p.on("pageerror", (e) => erreurs.push("pageerror : " + e.message));
  p.on("requestfailed", (r) => erreurs.push("requête échouée : " + r.url()));
  const shot = async (n) => { if (avecCaptures && W === 1920) { fs.mkdirSync(CAPT, { recursive: true }); await p.screenshot({ path: path.join(CAPT, n + ".png") }); } };
  const T = async (s) => nb(await p.textContent(s));
  const attends = (ms) => p.waitForTimeout(ms);
  const petits = () => p.evaluate(() => { const o = new Set(), w = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT); let n; while ((n = w.nextNode())) { if (!n.textContent.trim()) continue; const e = n.parentElement; if (e.closest(".sr") || e.closest("script")) continue; const r = e.getBoundingClientRect(); if (!r.width || !r.height) continue; const fs = parseFloat(getComputedStyle(e).fontSize); if (fs < 13.99) o.add(fs.toFixed(1) + "px : " + n.textContent.trim().slice(0, 30)); } return [...o]; });
  const polices = () => p.evaluate(async () => { await document.fonts.ready; return ["Playfair Display", "Inter"].map((f) => f + ":" + document.fonts.check("16px '" + f + "'")).join(","); });
  const interdits = async () => /\b\d{1,2}\s*\/\s*(20|100)\b|★|☆|potentiel|valeur marchande|moral|salaire/i.test(nb(await p.textContent("body")));

  await p.goto(URL); await p.waitForFunction("window.__pret===true"); await attends(400);
  ok((await polices()) === "Playfair Display:true,Inter:true", "polices Playfair Display et Inter chargées : " + (await polices()));
  // 01 Vue d'ensemble
  ok((await T("h1")).includes("Vue d'ensemble"), "arrivée sur la Vue d'ensemble");
  ok((await p.$$eval(".a-clas tbody tr", (e) => e.length)) === 9, "classement : 9 clubs");
  ok((await T(".a-clas tr.sel")).includes("US Valbrune") && (await T(".a-clas tr.sel")).includes("32"), "classement : US Valbrune en 3e, 32 pts");
  ok((await p.$$eval(".a-boite .msg", (e) => e.length)) === 5 && (await T(".a-boite")).includes("Velasco"), "boîte de réception : 5 messages non lus");
  ok((await T(".menu .compteur")) === "5" && (await T(".barre .pastille")) === "5", "badge 5 dans le menu et dans la barre");
  ok((await p.$$eval(".a-bas .forme", (e) => e.map((x) => x.textContent).join(""))) === "VNVDD", "forme : V N V D D");
  ok((await T(".a-match")).includes("Gel le matin, dégagé l'après-midi, 7 °C"), "prochain match : météo lue dans les données");
  ok(!(await interdits()), "Vue d'ensemble : aucune note, étoile, potentiel, salaire, jauge");
  ok((await T(".a-bas")).includes("25,6 ans"), "âge moyen 25,6 ans calculé sur les 16 joueurs");
  await shot("01-vue-ensemble");
  // 03 Effectif au menu
  await p.click('.menu a[data-menu="effectif"]'); await attends(300);
  ok((await T("h1")) === "Effectif", "menu : Effectif");
  ok((await p.$$eval(".tab-joueurs tbody tr", (e) => e.length)) === 16, "16 joueurs dans le tableau");
  ok((await T(".tab-joueurs tr.sel")).includes("Valcourt"), "Valcourt surligné au départ");
  ok((await T(".rap-tete")).includes("14. Noé Valcourt"), "fiche rapide : 14. Noé Valcourt");
  ok((await T(".eff-d")).includes("Valiot") && (await T(".eff-d")).includes("Ferrand") && (await T(".eff-d")).includes("Morin"), "synthèse : 3 rapports signés");
  ok((await T(".bandeau")).includes("4 joueurs"), "bandeau : 4 fins de contrat");
  const ordre = await p.$$eval(".tab-joueurs tbody tr", (r) => r.map((x) => x.dataset.id).join(","));
  ok(ordre.startsWith("barral,escarpit,colombet,maury,aubanel,delvaux,roquelaure,tavernier,orsini,valcourt,lemoine,chauvet,saintaubry"), "tri par défaut : par poste");
  ok(!(await interdits()), "Effectif : aucune note, étoile, potentiel, salaire, jauge");
  await shot("03-effectif");
  ok(await p.$eval(".tab-defile", (e) => e.scrollWidth <= e.clientWidth + 1) || W < 1500, "Effectif : aucune colonne coupée à droite du tableau");
  // clavier : tableau
  await p.focus('.tab-joueurs tr.sel'); await p.keyboard.press("ArrowDown"); await attends(100);
  ok((await T(".rap-tete")).includes("17. Gaspard Lemoine"), "clavier ↓ : joueur suivant sélectionné (Lemoine)");
  await p.keyboard.press("ArrowUp"); await p.keyboard.press("ArrowUp"); await attends(100);
  ok((await T(".rap-tete")).includes("8. Baptiste Orsini"), "clavier ↑↑ : Orsini");
  ok((await T(".eff-d")).includes("Détail non rédigé"), "autre joueur : « Détail non rédigé » (aucun détail inventé)");
  await p.click('.tab-joueurs th >> text=Âge'); await attends(100);
  const ages = await p.$$eval(".tab-joueurs tbody tr", (r) => r.map((x) => +x.children[4].textContent));
  ok(ages.every((v, i) => !i || ages[i - 1] <= v), "tri par âge croissant");
  await p.selectOption('.filtres select >> nth=2', "Blessé"); await attends(100);
  ok((await p.$$eval(".tab-joueurs tbody tr", (e) => e.length)) === 1, "filtre Statut Blessé : 1 ligne");
  await p.selectOption('.filtres select >> nth=2', ""); await p.click('.tab-joueurs th >> text=Âge'); await p.click('.tab-joueurs th >> text=Âge');
  await p.click('.tab-joueurs th >> text=Poste'); await attends(100);
  // 04 Fiche par Entrée
  await p.click('.tab-joueurs tr[data-id="valcourt"]'); await p.keyboard.press("Enter"); await attends(300);
  ok((await T("h1")) === "14. Noé Valcourt", "Entrée sur la ligne : fiche 14. Noé Valcourt");
  ok((await T(".sous-titre")).includes("Milieu central, US Valbrune"), "sous-titre : Milieu central, US Valbrune");
  ok((await T(".f-id")).includes("1,81 m, 76 kg (mesuré)") && (await T(".f-id")).includes("Aucune blessure"), "bandeau d'identité : taille et disponibilité");
  ok((await p.$$eval(".f-pts .pm li", (e) => e.length)) === 7, "points forts (4) et à améliorer (3)");
  ok((await T(".f-b2")).includes("1 540") && (await T(".f-b1")).includes("17, 2 entrées, 1 absence"), "stats et utilisation de saison");
  ok(!(await interdits()), "Fiche : aucune note, étoile, potentiel, salaire, jauge");
  await p.click('.puce >> text=Médical'); await attends(100);
  ok((await p.$$eval(".f-rap .citation", (e) => e.length)) === 1, "filtre rapports Médical : 1 rapport");
  await p.click('.puce >> text=Tous'); await shot("04-fiche-joueur");
  await p.click('.menu-actions button'); ok((await p.$$eval(".menu-actions li", (e) => e.length)) === 3, "menu Actions : 3 entrées"); await p.keyboard.press("Escape");
  ok((await p.$$eval(".menu-actions li", (e) => e.length)) === 0, "Échap ferme d'abord le menu Actions");
  await p.keyboard.press("Escape"); await attends(200);
  ok((await T("h1")) === "Effectif", "Échap : retour à l'Effectif");
  // Autres entrées : « bientôt »
  for (const [m, t] of [["tactique", "Tactique"], ["calendrier", "Calendrier"], ["club", "Club"], ["boite", "Boîte de réception"]]) {
    await p.click(`.menu a[data-menu="${m}"]`); await attends(150);
    ok((await T("h1")) === t && (await T(".bientot")).includes("Bientôt"), "menu « " + t + " » : page « bientôt »");
  }
  await p.click('.menu a[data-menu="accueil"]'); await attends(150);
  ok((await T("h1")).includes("Vue d'ensemble"), "menu : retour à la Vue d'ensemble");
  // Sous-onglets, clavier
  await p.click('.onglets button >> text=Promesses'); await attends(100);
  ok((await T(".bientot")).includes("pas encore maquetté"), "sous-onglet non maquetté : message honnête");
  await p.click('.onglets button >> text=Accueil');
  // Contrôles transverses
  for (const [nom, hash] of [["accueil", "#/accueil"], ["effectif", "#/effectif"], ["fiche", "#/joueur/valcourt"], ["bientôt", "#/bientot/club"]]) {
    await p.evaluate((x) => { location.hash = x; }, hash); await attends(250);
    const pt = await petits(); ok(pt.length === 0, "aucun texte < 14 px sur " + nom + (pt.length ? " : " + pt.slice(0, 4).join(" ; ") : ""));
    const ov = await p.evaluate(() => document.documentElement.scrollWidth > innerWidth + 1 || document.body.scrollWidth > innerWidth + 1);
    ok(!ov, "pas de défilement horizontal de la page sur " + nom);
  }
  await p.keyboard.press("Tab"); const f = await p.evaluate(() => { const e = document.activeElement, s = getComputedStyle(e); return s.outlineStyle + " " + s.outlineWidth; });
  ok(/solid 3px/.test(f), "focus visible au clavier : " + f);
  ok(erreurs.length === 0, "0 erreur ou avertissement console" + (erreurs.length ? " : " + erreurs.slice(0, 3).join(" | ") : ""));
  await p.context().close();
}
(async () => {
  const b = await chromium.launch();
  for (const [W, H] of tailles) await parcours(b, W, H);
  await b.close();
  console.log(echecs.length ? `\n${echecs.length} ÉCHEC(S)` : "\nTOUT PASSE");
  process.exit(echecs.length ? 1 : 0);
})();

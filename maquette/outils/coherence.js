/* Cohérence des données : un joueur a les mêmes nom / poste / âge / contrat / avis sur tous les écrans.
   Lancer : node maquette/outils/coherence.js */
const { chromium } = require("playwright");
const path = require("path"), fs = require("fs");
const URL = "file://" + path.resolve(__dirname, "..", "index.html");
const n = (s) => (s || "").replace(/[  ]/g, " ").replace(/\s+/g, " ").trim();
(async () => {
  const b = await chromium.launch(), p = await b.newPage({ viewport: { width: 1920, height: 1080 } });
  await p.goto(URL); await p.waitForFunction("window.__pret===true");
  const J = await p.evaluate("JG.donnees.joueurs"); let faux = 0, tot = 0;
  const ok = (c, m) => { tot++; if (!c) { faux++; console.log("ÉCART : " + m); } };
  await p.evaluate("JG.aller('effectif')"); await p.waitForTimeout(500);
  for (const j of J) {
    const row = n(await p.textContent(`.eff-table tr[data-id="${j.id}"]`));
    ok(row.includes(j.nom), `${j.id} : nom dans Effectif`); ok(row.includes(j.poste), `${j.id} : poste dans Effectif`);
    ok(row.includes(String(j.age)), `${j.id} : âge dans Effectif`);
    ok(row.includes(n(j.avis.texte).slice(0, 25)) && row.includes(j.avis.signe), `${j.id} : avis signé dans Effectif`);
    await p.click(`.eff-table tr[data-id="${j.id}"]`);
    const rap = n(await p.textContent(".eff-rapide"));
    ok(rap.includes(j.nom) && rap.includes(j.poste) && rap.includes(j.age + " ans") && rap.includes(n(j.contrat)) && rap.includes(n(j.avis.texte)), `${j.id} : fiche rapide`);
    await p.evaluate((id) => JG.fiche.ouvrir(id), j.id); await p.waitForTimeout(80);
    const f = n(await p.textContent(".fiche-gauche"));
    ok(f.includes(j.nom) && f.includes(j.age + " ans") && f.includes(j.poste.toLowerCase()), `${j.id} : fiche (nom, âge, poste)`);
    ok(f.includes(n(j.contrat).replace("prêté jusqu'en ", "").replace(" (derniers mois)", "")), `${j.id} : fiche (contrat)`);
    ok(f.toLowerCase().includes(j.connaissance.toLowerCase()), `${j.id} : fiche (connaissance ${j.connaissance})`);
    await p.keyboard.press("Escape");
  }
  // sous-onglet Contrats : le contrat est lu dans la même source
  await p.click('[data-onglet="contrats"]'); await p.waitForTimeout(100);
  for (const j of J) { const row = n(await p.textContent(`.eff-table tr[data-id="${j.id}"]`)); ok(row.includes(n(j.contrat).slice(0, 12)), `${j.id} : contrat dans Effectif (sous-onglet Contrats)`); }
  // causerie / banc : mêmes noms et numéros
  await p.evaluate("JG.aller('causerie')"); await p.waitForTimeout(400);
  const cs = n(await p.textContent('.pan[data-pan="onze"]')) + " " + n(await p.textContent('.pan[data-pan="banc"]'));
  const onze = await p.evaluate("JG.donnees.causerie.onze.map(o=>o.id).concat(JG.donnees.causerie.banc)");
  for (const id of onze) { const j = J.find((x) => x.id === id); ok(cs.includes(j.nom.split(" ").slice(1).join(" ")), `${id} : présent sur le terrain ou au banc`); ok(await p.$(`.aimant[aria-label*="numéro ${j.n}"], button[aria-label*="${j.nom}"]`) !== null, `${id} : numéro ${j.n} cohérent`); }
  await p.evaluate("JG.etat.phase='banc'; JG.aller('banc')"); await p.waitForTimeout(400);
  const bc = n(await p.textContent("#objet"));
  for (const id of ["escarpit", "valcourt", "lemoine"]) ok(bc.includes(J.find((x) => x.id === id).nom.split(" ")[1]), `${id} : remplaçant affiché au banc`);
  // entraînement : groupes
  await p.evaluate("JG.aller('entrainement')"); await p.waitForTimeout(400);
  const ent = n(await p.textContent('.pan[data-pan="groupes"]')); let c = 0;
  for (const j of J) { ok(ent.includes(j.nom.split(" ").slice(1).join(" ")), `${j.id} : présent dans un groupe d'entraînement`); c++; }
  // messages : noms cités
  // une seule source : aucun joueur recopié hors donnees/
  const src = ["composants", "ecrans"].flatMap((d) => fs.readdirSync(path.resolve(__dirname, "..", d)).map((f) => path.resolve(__dirname, "..", d, f)));
  const motifs = J.flatMap((j) => [j.contrat, j.avis.texte]); let recopies = 0;
  for (const f of src) { const t = fs.readFileSync(f, "utf8"); for (const m of motifs) if (t.includes(m)) { recopies++; console.log("RECOPIE : " + m + " dans " + f); } }
  ok(recopies === 0, "aucun contrat ni avis recopié dans l'affichage (une seule source : donnees/joueurs.js)");
  console.log(`\n${tot} contrôles, ${faux} écart(s).`); await b.close(); process.exit(faux ? 1 : 0);
})();

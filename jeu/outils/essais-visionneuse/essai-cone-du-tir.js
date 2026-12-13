// Essai de la visionneuse : le calque « Cône du tir » (P11). Lancer depuis jeu/ :
//   ./simu rejouer --graine 42 --sans-ouvrir
//   node outils/essais-visionneuse/essai-cone-du-tir.js [dossier-des-captures]
// Attendu : pour chaque tir, le nombre de défenseurs de champ que la page annonce et entoure est le même que celui
// recalculé ici, à part, depuis le fichier du journal (état du pas d'avant le tir, gardien exclu). Calque coupé par
// défaut, aucune erreur dans la page. Graine 42 par défaut ; une autre graine en second argument.
const { chromium } = require('playwright');
const path = require('path');
const racine = path.resolve(__dirname, '..', '..');
const captures = process.argv[2] || null;
const graine = process.argv[3] || '42';
const fs = require('fs');
const { execFileSync } = require('child_process');
let echecs = 0;
function verifier(ok, texte) { console.log((ok ? 'OK    ' : 'ECHEC ') + texte); if (!ok) echecs++; }

(async () => {
  const navigateur = await chromium.launch();
  const page = await navigateur.newPage({ viewport: { width: 1200, height: 900 }, deviceScaleFactor: 2 });
  const erreurs = [];
  page.on('pageerror', e => erreurs.push(String(e)));
  page.on('console', m => { if (m.type() === 'error') erreurs.push(m.text()); });
  await page.goto('file://' + path.join(racine, 'sorties/matchs/match-' + graine + '.html'));
  const aller = pas => page.evaluate(p => { const b = document.getElementById('barre'); b.value = String(p); b.dispatchEvent(new Event('input')); }, pas);
  const tirs = await page.evaluate(() => document.getElementById('donnees-evenements').textContent.split('\n').filter(l => l).map(JSON.parse).filter(e => e.genre === 'tir'));
  // Le même calcul, refait à part depuis le fichier du journal.
  const lignes = fs.readFileSync(path.join(racine, 'sorties/matchs/match-' + graine + '.journal.jsonl'), 'utf8').split('\n').filter(l => l).map(JSON.parse);
  const trames = {}; const sensDe = []; const gardiens = {};
  for (const o of lignes) {
    if (o.type === 'entete') { gardiens.A = o.equipes.A.gardien; gardiens.B = o.equipes.B.gardien; }
    if (o.type === 'trame') trames[o.pas] = o;
    if (o.type === 'evenement' && o.genre === 'debut_de_periode') sensDe.push({ pas: o.pas, sens: o.sens });
  }
  const dans = (p, a, b, c) => { const s = (p1, p2, p3) => (p1[0] - p3[0]) * (p2[1] - p3[1]) - (p2[0] - p3[0]) * (p1[1] - p3[1]);
    const d1 = s(p, a, b), d2 = s(p, b, c), d3 = s(p, c, a); return !((d1 < 0 || d2 < 0 || d3 < 0) && (d1 > 0 || d2 > 0 || d3 > 0)); };
  function attendu(t) {
    let sens = sensDe[0].sens; for (const d of sensDe) if (d.pas <= t.pas) sens = d.sens;
    const bx = sens[t.equipe] * 52.5; const adv = t.equipe === 'A' ? 'B' : 'A';
    return trames[t.pas - 1].joueurs[adv].filter(j => j.numero !== gardiens[adv] && dans(j.position, t.position, [bx, -3.66], [bx, 3.66])).length;
  }
  // Le journal a-t-il une trame à chaque pas ? (sinon « pas - 1 » de la page et « dernière trame avant le tir » du C# peuvent différer)
  const pasTrames = Object.keys(trames).map(Number).sort((a, b) => a - b);
  const manquantes = []; for (let i = 1; i < pasTrames.length; i++) if (pasTrames[i] !== pasTrames[i - 1] + 1) manquantes.push(pasTrames[i - 1] + '->' + pasTrames[i]);
  console.log('INFO  trames : ' + pasTrames.length + ' (pas ' + pasTrames[0] + ' à ' + pasTrames[pasTrames.length - 1] + '), ' + (manquantes.length === 0 ? 'une à chaque pas' : manquantes.length + ' trou(s), ex. ' + manquantes.slice(0, 3).join(' ; ')));
  verifier(tirs.every(t => trames[t.pas - 1] !== undefined), 'chaque tir a une trame au pas d\'avant (pas - 1)');
  verifier(tirs.length > 0, 'le journal a ' + tirs.length + ' tirs');

  const case_ = page.locator('input[data-calque="Cône du tir"]');
  verifier(await case_.count() === 1, 'la case « Cône du tir » existe');
  verifier(!(await case_.isChecked()), 'la case est décochée par défaut');
  const etat = () => page.evaluate(() => ({
    groupe: document.getElementById('calque-cone').getAttribute('display'),
    anneaux: [...document.querySelectorAll('#terrain g.joueur circle[stroke-width]')].filter(c => c.getAttribute('stroke') === '#ffffff' && c.getAttribute('display') === 'inline' && c.getAttribute('r') && c.getAttribute('data-x') === null && Number(c.getAttribute('stroke-width')) > 0 && c.previousElementSibling && c.previousElementSibling.getAttribute('stroke') === '#000000' && c.previousElementSibling.getAttribute('display') === 'inline').length,
    triangle: [...document.querySelectorAll('#calque-cone polygon')].filter(p => p.getAttribute('display') === 'inline').length,
    legende: document.getElementById('legende-calques').textContent,
  }));
  await aller(tirs[0].pas);
  let e = await etat();
  verifier(e.groupe === 'none' && e.triangle === 0 && e.anneaux === 0, 'calque coupé : rien de tracé même au pas d\'un tir');

  await case_.check();
  const compte = {};
  for (const t of tirs) {
    await aller(t.pas);
    e = await etat();
    const m = e.legende.match(/: (aucun|\d+) défenseurs? de champ dans le triangle/);
    const n = m ? (m[1] === 'aucun' ? 0 : Number(m[1])) : -1;
    if (e.triangle !== 2) verifier(false, 'pas ' + t.pas + ' : triangle non tracé');
    if (e.anneaux !== n) verifier(false, 'pas ' + t.pas + ' : ' + e.anneaux + ' contours épais pour ' + n + ' annoncé(s)');
    if (n !== attendu(t)) verifier(false, 'pas ' + t.pas + ' : la page annonce ' + n + ', le journal en donne ' + attendu(t));
    compte[n] = (compte[n] || 0) + 1;
  }
  console.log('Répartition lue dans la page : ' + JSON.stringify(compte));
  verifier(Object.values(compte).reduce((a, b) => a + b, 0) === tirs.length, 'chaque tir a été lu et comparé au journal');

  // Le total de la page contre le bloc « Défense des tirs » de ./simu match (même graine, journal identique, rejoué par le C#).
  const sortie = execFileSync(path.join(racine, 'simu'), ['match', '--graine', graine], { cwd: racine, encoding: 'utf8' });
  const bloc = sortie.match(/sur (\d+) tirs : 0 : (\d+) ; 1 : (\d+) ; 2 : (\d+) ; 3 et plus : (\d+)/);
  verifier(bloc !== null, 'le bloc « Défense des tirs » est dans la sortie de ./simu match');
  if (bloc) {
    const c = bloc.slice(1).map(Number); const page_ = [0, 1, 2, 3].map(k => Object.entries(compte).filter(([n]) => (k === 3 ? Number(n) >= 3 : Number(n) === k)).reduce((a, [, v]) => a + v, 0));
    console.log('INFO  simu match : ' + c[0] + ' tirs, répartition ' + c.slice(1).join(' / ') + ' ; page : ' + page_.join(' / '));
    verifier(c[0] === tirs.length, 'total de tirs : la page (' + tirs.length + ') = simu match (' + c[0] + ')');
    verifier(page_.every((v, k) => v === c[k + 1]), 'répartition 0 / 1 / 2 / 3 et plus : la page = simu match');
  }

  // Légende : le cône figé dit de quel pas vient la mesure.
  await aller(tirs[0].pas); e = await etat();
  verifier(e.legende.includes('mesure prise au pas d\'avant la frappe'), 'cône figé : la légende dit « mesure prise au pas d\'avant la frappe »');
  await aller(tirs[0].pas - 10); e = await etat();
  verifier(!e.legende.includes('mesure prise au pas d\'avant'), 'cône pas encore figé : la légende ne le dit pas');

  // Une seconde avant le tir : tracé ; deux secondes avant : rien.
  const t = tirs[0];
  await aller(t.pas - 10); e = await etat(); verifier(e.triangle === 2, 'une seconde avant le tir : le triangle est tracé');
  await aller(t.pas - 11); e = await etat(); verifier(e.triangle === 0, 'une seconde et un pas avant : rien');
  await aller(t.pas + 1); e = await etat(); verifier(e.triangle === 0, 'un pas après le tir : rien (si aucun autre tir proche)');

  // Le tir à un défenseur : captures.
  let un = null;
  for (const x of tirs) { await aller(x.pas); const s = await etat(); if (s.anneaux === 1) { un = x; break; } }
  if (un && captures) {
    await aller(un.pas);
    await page.screenshot({ path: path.join(captures, 'cone-un-defenseur.png') });
    await page.locator('#terrain').screenshot({ path: path.join(captures, 'cone-terrain.png') });
  }
  await case_.uncheck();
  e = await etat();
  verifier(e.triangle === 0 && e.anneaux === 0, 'case décochée : tout disparaît');
  verifier(erreurs.length === 0, 'aucune erreur dans la page ' + JSON.stringify(erreurs));
  await navigateur.close();
  console.log(echecs === 0 ? 'TOUT EST BON' : echecs + ' ÉCHEC(S)');
  process.exit(echecs === 0 ? 0 : 1);
})();

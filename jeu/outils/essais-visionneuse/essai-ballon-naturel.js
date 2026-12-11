// Essai de la visionneuse (ballon naturel, R91 à R96). Lancer depuis jeu/ :
//   ./simu rejouer --graine 42 --sans-ouvrir ; ./simu situation s24 --graine 1 --sans-ouvrir
//   node outils/essais-visionneuse/essai-ballon-naturel.js
const { chromium } = require('playwright');
const path = require('path');
const racine = path.resolve(__dirname, '..', '..');
const CAPTURES = '/mnt/project-files/captures/';
let echecs = 0;
function verifier(ok, texte) { console.log((ok ? 'OK    ' : 'ECHEC ') + texte); if (!ok) echecs++; }

(async () => {
  const navigateur = await chromium.launch();
  async function ouvrir(fichier) {
    const page = await navigateur.newPage({ viewport: { width: 1200, height: 900 }, deviceScaleFactor: 2 });
    const erreurs = [];
    page.on('pageerror', e => erreurs.push(String(e)));
    page.on('console', m => { if (m.type() === 'error') erreurs.push(m.text()); });
    await page.goto('file://' + path.join(racine, fichier));
    return { page, erreurs };
  }
  // Va au pas donné en cliquant la barre via ses événements.
  async function aller(page, pas) {
    await page.evaluate(p => { const b = document.getElementById('barre'); b.value = String(p); b.dispatchEvent(new Event('input')); }, pas);
  }
  // Le ballon est-il dans le cadre visible du dessin ?
  async function ballonVisible(page) {
    return page.evaluate(() => {
      const b = document.getElementById('ballon'), s = document.getElementById('terrain');
      if (b.getAttribute('display') === 'none') return null;
      const r = b.getBoundingClientRect(), c = s.getBoundingClientRect();
      return { dedans: r.left >= c.left && r.right <= c.right && r.top >= c.top && r.bottom <= c.bottom,
               horsTerrain: (() => { const t = b.getAttribute('transform').match(/translate\(([-\d.]+) ([-\d.]+)\)/); return { x: +t[1], y: +t[2] }; })() };
    });
  }

  // --- S24 : touche, ballon porté par le tireur
  {
    const { page, erreurs } = await ouvrir('sorties/situations/s24-1.html');
    const evs = await page.evaluate(() => document.getElementById('donnees-evenements').textContent.split('\n').filter(l => l).map(JSON.parse));
    const mort = evs.find(e => e.genre === 'ballon_mort' && e.issue === 'touche');
    const remise = evs.find(e => e.genre === 'remise_en_jeu');
    verifier(!!mort && !!remise, 'S24 : ballon_mort touche et remise_en_jeu dans le journal');
    let meilleur = null;
    for (let pas = mort.pas; pas <= remise.pas; pas++) {
      await aller(page, pas);
      const v = await ballonVisible(page);
      verifier(v !== null && v.dedans, 'S24 pas ' + pas + ' : ballon visible dans le cadre') || 0;
      if (!meilleur || Math.abs(v.horsTerrain.y) > Math.abs(meilleur.y)) meilleur = { pas, y: v.horsTerrain.y };
      if (!v.dedans) break;
    }
    verifier(Math.abs(meilleur.y) > 3400, 'S24 : le ballon va à ' + (Math.abs(meilleur.y) / 100 - 34).toFixed(2).replace('.', ',') + ' m hors de la ligne de touche (plus loin que 0 m)');
    // Pour la capture : un pas où le ballon est hors de la ligne de touche, tout près du 6 qui le porte.
    let portage = null;
    for (let pas = mort.pas; pas <= remise.pas && !portage; pas++) {
      await aller(page, pas);
      const r = await page.evaluate(() => {
        const t = e => { const m = e.getAttribute('transform').match(/translate\(([-\d.]+) ([-\d.]+)\)/); return { x: +m[1], y: +m[2] }; };
        const b = t(document.getElementById('ballon')), j = t(document.querySelector('[data-cle="B6"]'));
        return { b, d: Math.hypot(b.x - j.x, b.y - j.y) };
      });
      if (Math.abs(r.b.y) > 3500 && r.d < 120) portage = pas;
    }
    verifier(portage !== null, 'S24 : un pas où le 6 porte le ballon hors de la ligne de touche (pas ' + portage + ')');
    await aller(page, portage);
    await page.screenshot({ path: CAPTURES + 'ballon-naturel-touche-s24.png' });
    verifier(erreurs.length === 0, 'S24 : aucune erreur (' + erreurs.length + ')');
    await page.close();
  }

  // --- Match 42 : mi-temps et fin
  {
    const { page, erreurs } = await ouvrir('sorties/matchs/match-42.html');
    const evs = await page.evaluate(() => document.getElementById('donnees-evenements').textContent.split('\n').filter(l => l).map(JSON.parse));
    const fins = evs.filter(e => e.genre === 'fin_de_periode');
    const texte = () => page.evaluate(() => { const g = document.getElementById('panneau'); return g.getAttribute('display') === 'none' ? null : g.textContent; });
    await aller(page, fins[0].pas - 1);
    verifier(await texte() === null, 'avant la mi-temps : pas de panneau');
    await aller(page, fins[0].pas);
    verifier(await texte() === 'Mi-temps', 'panneau « Mi-temps » à la fin de la première période');
    await page.screenshot({ path: CAPTURES + 'ballon-naturel-mi-temps.png' });
    await aller(page, fins[0].pas + 1);
    verifier(await texte() === null, 'seconde période commencée : panneau disparu');
    await aller(page, fins[1].pas);
    verifier(await texte() === 'Fin du match', 'panneau « Fin du match » au dernier pas');
    // Lecture réelle : elle s'arrête sur la mi-temps.
    await aller(page, fins[0].pas - 20);
    await page.click('#bouton-lecture');
    await page.click('[data-vitesse="4"]');
    await page.waitForFunction(() => { const g = document.getElementById('panneau'); return g.getAttribute('display') !== 'none'; }, null, { timeout: 8000 });
    await page.waitForTimeout(1500);
    verifier(await texte() === 'Mi-temps', 'la lecture reste sur le panneau (1,5 s plus tard)');
    // Le ballon reste visible sur tous les pas de sortie (échantillon)
    let sorties = 0, perdus = 0;
    for (const e of evs.filter(e => e.genre === 'ballon_mort' && e.issue !== 'fin_de_periode').slice(0, 25)) {
      for (const d of [0, 5, 10, 20, 30]) {
        await aller(page, e.pas + d);
        const v = await ballonVisible(page);
        sorties++;
        if (v !== null && !v.dedans) perdus++;
      }
    }
    verifier(perdus === 0, 'match 42 : ballon toujours dans le cadre sur ' + sorties + ' pas échantillonnés après un ballon mort');
    verifier(erreurs.length === 0, 'match 42 : aucune erreur (' + erreurs.length + ')');
    await page.close();
  }
  await navigateur.close();
  console.log(echecs === 0 ? 'TOUT PASSE' : echecs + ' ÉCHEC(S)');
  process.exit(echecs === 0 ? 0 : 1);
})();

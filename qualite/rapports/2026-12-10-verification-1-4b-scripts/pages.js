const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch();
  for (const n of ['s42','s17','s27']) {
    const p = await b.newPage({ viewport: { width: 1400, height: 1000 } });
    const errs = [];
    p.on('pageerror', e => errs.push('pageerror: ' + e.message));
    p.on('console', m => { if (m.type() === 'error') errs.push('console: ' + m.text()); });
    await p.goto('file:///home/user/jeu-gestion-foot/jeu/sorties/situations/' + n + '-1.html');
    await p.waitForTimeout(500);
    const info = async () => ({
      erreur: await p.evaluate(() => { const e = document.getElementById('erreur'); return e ? (e.offsetParent !== null ? e.innerText : '(masqué)') : '(absent)'; }),
      bandeau: await p.innerText('#bandeau'),
      evenements: (await p.innerText('#evenements')).split('\n').filter(x => x.trim()).slice(0, 14),
      ballon: await p.innerText('#lecture-ballon'),
      horloge: await p.innerText('#horloge'),
    });
    const i0 = await info();
    await p.screenshot({ path: '/tmp/verif/' + n + '-0.png' });
    // cliquer sur la ligne tir puis lecture
    const lignes = await p.$$('#evenements li, #evenements tr, #evenements button, #evenements div');
    let cliq = null;
    for (const l of lignes) { const t = await l.innerText(); if (/^\s*[\d:]*.*\btir\b/i.test(t) && t.length < 200) { cliq = t.replace(/\n/g,' | '); await l.click(); break; } }
    await p.click('#bouton-lecture');
    const hs = [];
    for (let k = 0; k < 6; k++) { await p.waitForTimeout(250); hs.push((await p.innerText('#lecture-ballon')) + ' @' + (await p.innerText('#horloge'))); }
    await p.screenshot({ path: '/tmp/verif/' + n + '-1.png' });
    // nombre de traits/marques de tir dessines
    const svg = await p.evaluate(() => { const t = document.getElementById('terrain'); return t ? t.tagName + ' ' + t.innerHTML.length : null; });
    console.log('=== ' + n, JSON.stringify({ erreurs: errs, clic: cliq, avant: i0, lecture: hs, svg }, null, 1));
    await p.close();
  }
  await b.close();
})();

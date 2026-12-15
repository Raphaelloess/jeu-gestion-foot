/* Clavier : tout est utilisable sans souris. Touches documentées dans LISEZMOI.md (structure-menus.md §6). */
(function () {
  var JG = window.JG;
  JG.clavier = {
    monter: function () {
      document.addEventListener("keyup", function (e) { if (e.key === "v" || e.key === "V") document.documentElement.classList.remove("voir-decor"); });
      window.addEventListener("blur", function () { document.documentElement.classList.remove("voir-decor"); });
      document.addEventListener("keydown", function (e) {
        if (e.defaultPrevented) return;
        var t = e.target, tag = t.tagName, champ = /^(INPUT|TEXTAREA|SELECT)$/.test(tag) || t.isContentEditable;
        if (e.key === "Escape") {
          if (JG.fiche.ouverte()) { JG.fiche.fermer(); e.preventDefault(); return; }
          if (JG.demo.ouvert()) { JG.demo.basculer(false); e.preventDefault(); return; }
          if (JG.ecranCourant && JG.ecranCourant.echap && JG.ecranCourant.echap()) { e.preventDefault(); return; }
          JG.precedent(); e.preventDefault(); return;
        }
        if ((e.ctrlKey || e.metaKey) && (e.key === "k" || e.key === "K" || e.key === "f" || e.key === "F")) { JG.systeme.focusRecherche(); e.preventDefault(); return; }
        if (e.altKey && e.key === "ArrowLeft") { JG.precedent(); e.preventDefault(); return; }
        if (e.altKey && e.key === "ArrowRight") { JG.suivant(); e.preventDefault(); return; }
        if (e.altKey && /^[1-9]$/.test(e.key)) { if (JG.systeme.ongletNumero(Number(e.key) - 1)) e.preventDefault(); return; }
        if (e.ctrlKey && e.key === "Tab") { if (JG.systeme.ongletSuivant(e.shiftKey ? -1 : 1)) e.preventDefault(); return; }
        if (champ || e.ctrlKey || e.metaKey || e.altKey) return;
        if (JG.fiche.ouverte()) return;
        if ((e.key === "v" || e.key === "V") && !e.repeat) { document.documentElement.classList.add("voir-decor"); return; }
        if (/^[1-6]$/.test(e.key)) {
          var x = JG.entrees.filter(function (y) { return y.touche === e.key; })[0];
          if (x && !(x.seulementMatch && !(JG.temps.estJourMatch() || JG.temps.veille()))) { if (JG.etat.ecran !== x.id) JG.aller(x.id); e.preventDefault(); }
          return;
        }
        if (e.key === " " && !/^(BUTTON|A|SUMMARY)$/.test(tag)) { JG.avancer(); e.preventDefault(); return; }
        if (JG.ecranCourant && JG.ecranCourant.touche && JG.ecranCourant.touche(e)) e.preventDefault();
      });
    }
  };
})();

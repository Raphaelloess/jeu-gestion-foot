/* Clavier : tout est utilisable sans souris. Touches documentées dans LISEZMOI.md et dans la spec (§2.6). */
(function () {
  var JG = window.JG;
  JG.clavier = {
    monter: function () {
      document.addEventListener("keydown", function (e) {
        if (e.defaultPrevented) return;
        var t = e.target, tag = t.tagName, champ = /^(INPUT|TEXTAREA|SELECT)$/.test(tag) || t.isContentEditable;
        if (e.key === "Escape") {
          if (JG.fiche.ouverte()) { JG.fiche.fermer(); e.preventDefault(); return; }
          if (JG.plan.ouvert()) { JG.plan.basculer(false); e.preventDefault(); return; }
          var menu = document.querySelector(".sys-menu"); if (menu && !menu.hidden) { JG.systeme.menuPlus(false); e.preventDefault(); return; }
          var dp = document.querySelector(".demo-panneau"); if (dp && !dp.hidden) { dp.hidden = true; JG.demo.btn.focus(); e.preventDefault(); return; }
          if (JG.ecranCourant && JG.ecranCourant.echap && JG.ecranCourant.echap()) { e.preventDefault(); return; }
          JG.retour(); e.preventDefault(); return;
        }
        if (e.altKey && (e.key === "a" || e.key === "A")) { JG.reglerAnim(!JG.etat.anim); JG.toast("Animations du décor : " + (JG.etat.anim ? "activées" : "désactivées") + "."); e.preventDefault(); return; }
        if (champ || e.ctrlKey || e.metaKey || e.altKey) return;
        if (JG.fiche.ouverte()) { if (JG.fiche.touche(e)) e.preventDefault(); return; }
        if (e.key === "p" || e.key === "P") { JG.plan.basculer(); e.preventDefault(); return; }
        if (/^[1-6]$/.test(e.key)) {
          var x = JG.entrees[Number(e.key) - 1];
          if (x && !(x.seulementMatch && !(JG.temps.estJourMatch() || JG.temps.veille()))) { if (JG.etat.ecran !== x.id) JG.aller(x.id); e.preventDefault(); }
          return;
        }
        if (e.key === " " && !/^(BUTTON|A|SUMMARY)$/.test(tag)) { JG.avancer(); e.preventDefault(); return; }
        if (JG.ecranCourant && JG.ecranCourant.touche && JG.ecranCourant.touche(e)) e.preventDefault();
      });
    }
  };
})();

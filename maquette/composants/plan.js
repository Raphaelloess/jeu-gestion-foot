/* Plan du club (touche P ou clic sur l'écusson) : les lieux, « vous êtes ici », clic pour s'y rendre. */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees, boite = null;
  var ECRAN_PAR_NOEUD = { bureau: "messages", terrain: "entrainement", vestiaire: "effectif", cellule: "recrutement", stade: "match", "salle-video": "tactique", presidence: "finances", infirmerie: "medical" };
  var NS = "http://www.w3.org/2000/svg";
  function s(tag, a, txt) { var e = document.createElementNS(NS, tag); for (var k in a) e.setAttribute(k, a[k]); if (txt) e.textContent = txt; return e; }
  JG.plan = {
    monter: function (racine) {
      boite = h("div", { class: "plan-club", hidden: true, role: "dialog", "aria-label": "Plan du club" }, h("h2", null, "Plan du club"));
      racine.appendChild(boite);
    },
    ouvert: function () { return boite && !boite.hidden; },
    basculer: function (o) {
      var ouvrir = typeof o === "boolean" ? o : boite.hidden;
      if (!ouvrir) { boite.hidden = true; return; }
      boite.hidden = false; JG.plan.dessiner();
      var b = boite.querySelector("[tabindex]"); if (b) b.focus();
    },
    dessiner: function () {
      Array.prototype.slice.call(boite.children, 1).forEach(function (x) { boite.removeChild(x); });
      var N = D.lieux.plan.noeuds, ici = JG.nav.noeudDe(JG.etat.ecran), W = 360, H = 250, ux = 80, uy = 52;
      var svg = s("svg", { viewBox: "0 0 " + W + " " + H, role: "group" });
      D.lieux.plan.aretes.forEach(function (a) { var p = N[a[0]], q = N[a[1]]; svg.appendChild(s("path", { class: "lien", d: "M" + (p.x * ux + 40) + " " + (p.y * uy + 28) + " L" + (q.x * ux + 40) + " " + (q.y * uy + 28) })); });
      Object.keys(N).forEach(function (id) {
        var n = N[id], cx = n.x * ux + 40, cy = n.y * uy + 28, cible = ECRAN_PAR_NOEUD[id], vide = ["salle-video", "presidence", "infirmerie", "couloir"].indexOf(id) >= 0;
        var g = s("g", { class: "salle" + (id === ici ? " ici" : "") + (vide ? " vide" : ""), tabindex: id === "couloir" ? "-1" : "0", role: "button", "aria-label": n.nom + (id === ici ? ", vous êtes ici" : "") });
        g.appendChild(s("rect", { x: cx - 36, y: cy - 17, width: 72, height: 34, rx: 2 })); g.appendChild(s("text", { x: cx, y: cy + 5, "text-anchor": "middle" }, n.nom));
        if (id !== "couloir") {
          var go = function () { JG.plan.basculer(false); if (cible) JG.aller(cible === "match" ? "match" : cible); };
          g.addEventListener("click", go); g.addEventListener("keydown", function (e) { if (e.key === "Enter" || e.key === " ") { e.preventDefault(); go(); } });
        }
        svg.appendChild(g);
      });
      boite.appendChild(svg);
      boite.appendChild(h("p", null, "Vous êtes ici : " + N[ici].nom + ". Pointillés : lieux réservés, pas encore dessinés. Échap pour fermer."));
    }
  };
})();

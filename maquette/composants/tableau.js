/* Tableau dense, triable au clic ET au clavier (Entrée sur l'en-tête), flèches ↑↓ dans les lignes.
   Tri : croissant, puis décroissant, puis ordre d'origine ; Maj + clic = tri secondaire. */
(function () {
  var JG = window.JG, h = JG.u.h;
  var FL = { asc: '<svg class="fl" viewBox="0 0 10 10" width="10" height="10" aria-hidden="true"><path d="M5 1.5 L9 8.5 L1 8.5 Z" fill="currentColor"/></svg>',
             desc: '<svg class="fl" viewBox="0 0 10 10" width="10" height="10" aria-hidden="true"><path d="M5 8.5 L9 1.5 L1 1.5 Z" fill="currentColor"/></svg>' };

  JG.tableau = function (o) {
    var tri = (o.triDefaut || []).slice(), sel = o.selection, lignes = o.lignes.slice(), t = {};
    var table = h("table", { class: "tableau " + (o.classe || ""), role: "grid", "aria-label": o.label, "aria-rowcount": lignes.length + 1 });
    var thead = h("thead"), tbody = h("tbody"); table.appendChild(thead); table.appendChild(tbody);

    function valeur(c, r) { var f = c.tri || function (x) { return x[c.cle]; }; return f(r); }
    function comparer(a, b) {
      for (var i = 0; i < tri.length; i++) {
        var c = o.colonnes.filter(function (x) { return x.cle === tri[i].cle; })[0]; if (!c) continue; var va = valeur(c, a.r), vb = valeur(c, b.r), d;
        if (typeof va === "number" && typeof vb === "number") d = va - vb; else d = String(va).localeCompare(String(vb), "fr");
        if (d) return tri[i].sens === "asc" ? d : -d;
      }
      return a.i - b.i;
    }
    function ordonnees() { return lignes.map(function (r, i) { return { r: r, i: i }; }).sort(comparer).map(function (x) { return x.r; }); }

    function entete() {
      JG.u.vider(thead);
      var tr = h("tr");
      o.colonnes.forEach(function (c) {
        var pos = tri.map(function (x) { return x.cle; }).indexOf(c.cle), sens = pos >= 0 ? tri[pos].sens : null;
        var b = h("button", { type: "button", title: "Trier par " + c.titre.toLowerCase(), on: { click: function (ev) { cliquer(c.cle, ev.shiftKey); } } }, c.titre,
          sens ? JG.u.html(FL[sens]) : null, sens && tri.length > 1 ? h("span", { class: "fl" }, String(pos + 1)) : null);
        var th = h("th", { scope: "col", class: (c.masque || "") + (c.libre ? " libre" : ""), style: c.largeur ? { width: c.largeur } : null, "aria-sort": sens ? (sens === "asc" ? "ascending" : "descending") : null }, b);
        tr.appendChild(th);
      });
      thead.appendChild(tr);
    }
    function cliquer(cle, secondaire) {
      var pos = tri.map(function (x) { return x.cle; }).indexOf(cle), cur = pos >= 0 ? tri[pos].sens : null;
      var next = cur === null ? "asc" : cur === "asc" ? "desc" : null;
      if (!secondaire) tri = next ? [{ cle: cle, sens: next }] : (o.triDefaut || []).slice();
      else { if (pos >= 0) tri.splice(pos, 1); if (next) tri.push({ cle: cle, sens: next }); }
      t.tri = tri; rendre(true, document.activeElement && document.activeElement.closest && document.activeElement.closest("th") ? cle : null);
      if (o.onTri) o.onTri(tri);
    }
    function rendre(animer, refocusCle) {
      var avaitFocus = table.contains(document.activeElement) && document.activeElement.closest("tbody");
      entete(); JG.u.vider(tbody);
      var rows = ordonnees();
      if (!sel && rows[0]) sel = o.id(rows[0]);
      rows.forEach(function (r, idx) {
        var id = o.id(r), s = id === sel;
        var tr = h("tr", { tabindex: s ? "0" : "-1", "aria-selected": String(s), "data-id": id, "aria-rowindex": idx + 2, class: o.classeLigne ? o.classeLigne(r) : null,
          on: { click: function () { selectionner(id, true); }, dblclick: function () { if (o.onOuvrir) o.onOuvrir(id, r); } } });
        o.colonnes.forEach(function (c) {
          var v = c.rend ? c.rend(r) : r[c.cle];
          tr.appendChild(h("td", { class: (c.classe || "") + " " + (c.masque || "") + (c.libre ? " libre" : ""), title: c.infobulle ? c.infobulle(r) : null }, v));
        });
        tbody.appendChild(tr);
      });
      if (avaitFocus) { var f = tbody.querySelector('tr[aria-selected="true"]'); if (f) f.focus(); }
      if (refocusCle) { var bt = thead.querySelectorAll("th"); o.colonnes.forEach(function (c, i) { if (c.cle === refocusCle) bt[i].querySelector("button").focus(); }); }
      table.setAttribute("data-tri", tri.map(function (x) { return x.cle + ":" + x.sens; }).join(","));
    }
    function selectionner(id, user) {
      sel = id; var rows = tbody.querySelectorAll("tr");
      rows.forEach(function (r) { var s = r.getAttribute("data-id") === id; r.setAttribute("aria-selected", String(s)); r.tabIndex = s ? 0 : -1; });
      var r = tbody.querySelector('tr[data-id="' + id + '"]'); if (r && user) r.focus();
      if (o.onSelect) o.onSelect(id, lignes.filter(function (x) { return o.id(x) === id; })[0]);
    }
    tbody.addEventListener("keydown", function (ev) {
      var rows = Array.prototype.slice.call(tbody.querySelectorAll("tr")), i = rows.indexOf(ev.target.closest("tr"));
      if (i < 0) return;
      var n = null;
      if (ev.key === "ArrowDown") n = Math.min(rows.length - 1, i + 1); else if (ev.key === "ArrowUp") n = Math.max(0, i - 1);
      else if (ev.key === "Home") n = 0; else if (ev.key === "End") n = rows.length - 1;
      if (n !== null) { ev.preventDefault(); selectionner(rows[n].getAttribute("data-id"), true); }
      else if (ev.key === "Enter") { ev.preventDefault(); if (o.onOuvrir) o.onOuvrir(rows[i].getAttribute("data-id")); }
      else if (o.surTouche && o.surTouche(ev, rows[i].getAttribute("data-id"))) ev.preventDefault();
    });
    t.el = table; t.maj = function (l) { lignes = l.slice(); rendre(); }; t.selectionner = selectionner; t.rendre = rendre; t.tri = tri;
    t.selection = function () { return sel; };
    rendre();
    return t;
  };
})();

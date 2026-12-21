/* Icônes et dessins : TOUT est dessiné pour ce projet (traits simples 24×24, aucune bibliothèque, aucun emoji).
   Écusson, portraits et silhouette de stade : formes vectorielles plates, fictives. */
(function () {
  var JG = window.JG, NS = "http://www.w3.org/2000/svg";
  var D = {
    accueil: "M3 11l9-8 9 8M5 10v10h5v-6h4v6h5V10", boite: "M3 6h18v12H3zM3 7l9 7 9-7",
    effectif: "M9 11a3 3 0 100-6 3 3 0 000 6zM3 20c0-3.3 2.7-6 6-6s6 2.7 6 6M16 11a2.5 2.5 0 100-5M17 14c2.5.3 4 2.4 4 5",
    dynamique: "M4 12a8 8 0 0113.5-5.8L20 8M20 4v4h-4M20 12a8 8 0 01-13.5 5.8L4 16M4 20v-4h4",
    tactique: "M4 4h16v16H4zM8 8l4 4M12 8l-4 4M15 16a1.5 1.5 0 100-3 1.5 1.5 0 000 3z",
    entrainement: "M12 3l6 17H6zM8.5 13h7M10 8h4M3 20h18",
    staff: "M12 12a4 4 0 100-8 4 4 0 000 8zM4 21c0-4.4 3.6-7 8-7s8 2.6 8 7",
    recrutement: "M10.5 18a7.5 7.5 0 100-15 7.5 7.5 0 000 15zM16 16l5 5",
    transferts: "M4 8h15M15 4l4 4-4 4M20 16H5M9 12l-4 4 4 4",
    calendrier: "M4 6h16v14H4zM4 10h16M8 3v5M16 3v5M8 14h2M12 14h2M16 14h.01",
    competitions: "M7 4h10v5a5 5 0 01-10 0zM7 6H4v1a3 3 0 003 3M17 6h3v1a3 3 0 01-3 3M12 14v4M8 21h8M9 18h6",
    stats: "M5 20V11M12 20V4M19 20v-6", club: "M12 3l8 3v6c0 4.5-3.2 8-8 9-4.8-1-8-4.5-8-9V6z",
    aide: "M12 21a9 9 0 100-18 9 9 0 000 18zM9.5 9.5a2.5 2.5 0 114 2c-1 .7-1.5 1.2-1.5 2.5M12 17h.01",
    reglages: "M12 15a3 3 0 100-6 3 3 0 000 6zM12 2v3M12 19v3M2 12h3M19 12h3M5 5l2 2M17 17l2 2M5 19l2-2M17 7l2-2",
    gauche: "M19 12H5M11 6l-6 6 6 6", droite: "M5 12h14M13 6l6 6-6 6", bas: "M6 9l6 6 6-6", chev: "M9 6l6 6-6 6", chevg: "M15 6l-6 6 6 6",
    chevrons: "M6 6l6 6-6 6M13 6l6 6-6 6", liste: "M8 6h13M8 12h13M8 18h13M3 6h.01M3 12h.01M3 18h.01",
    stade: "M3 14c0-3 4-5 9-5s9 2 9 5-4 5-9 5-9-2-9-5zM8 14h8", horloge: "M12 21a9 9 0 100-18 9 9 0 000 18zM12 7v5l3 2",
    nuage: "M7 18a4 4 0 010-8 5 5 0 019.6 1A3.5 3.5 0 0117 18z", coche: "M5 12l5 5 9-10", plus: "M12 5v14M5 12h14", moins: "M5 12h14",
    maillot: "M8 4l-5 3 2 4 3-1v10h8V10l3 1 2-4-5-3a4 4 0 01-8 0z", ballon: "M12 21a9 9 0 100-18 9 9 0 000 18zM12 9l3 2-1 4h-4l-1-4z",
    passe: "M4 12h15M14 7l5 5-5 5", document: "M6 3h9l4 4v14H6zM9 12h7M9 16h7M9 8h3", sablier: "M7 3h10M7 21h10M8 3c0 5 8 5 8 9s-8 4-8 9",
    tri: "M8 10l4-4 4 4M8 14l4 4 4-4", chercher: "M10.5 18a7.5 7.5 0 100-15 7.5 7.5 0 000 15zM16 16l5 5"
  };
  var pleins = { };
  JG.ic = function (nom, t) {
    var s = document.createElementNS(NS, "svg"); t = t || 24;
    s.setAttribute("viewBox", "0 0 24 24"); s.setAttribute("width", t); s.setAttribute("height", t);
    s.setAttribute("fill", "none"); s.setAttribute("stroke", "currentColor"); s.setAttribute("stroke-width", "1.8");
    s.setAttribute("stroke-linecap", "round"); s.setAttribute("stroke-linejoin", "round"); s.setAttribute("aria-hidden", "true");
    var p = document.createElementNS(NS, "path"); p.setAttribute("d", D[nom] || D.club); s.appendChild(p);
    return s;
  };
  function svg(html, w, h, attrs) { var e = JG.u.html('<svg xmlns="' + NS + '" viewBox="0 0 ' + w + " " + h + '" ' + (attrs || "") + ">" + html + "</svg>"); return e; }
  var uid = 0;

  /* Écusson : bouclier en deux couleurs, un motif par club (graine = nom, donc stable). */
  var PAL = [["#8B1E2D", "#E3B33C"], ["#E8E4E0", "#1D3557"], ["#2F6B4F", "#EDE7E5"], ["#C79A2C", "#1B1214"], ["#1D4E89", "#EDE7E5"], ["#B5442A", "#EDE7E5"], ["#5C3A6B", "#E3B33C"], ["#3B5B6E", "#E8E4E0"], ["#7A2230", "#C9C4C0"]];
  JG.ecusson = function (nom, t) {
    var id = "ec" + (++uid), n = JG.u.hash(nom), c = (nom === "US Valbrune") ? PAL[0] : PAL[1 + (n % (PAL.length - 1))], motif = n % 4, f = "";
    if (motif === 0) f = '<rect x="22" y="4" width="12" height="52" fill="' + c[1] + '"/>';
    else if (motif === 1) f = '<path d="M0 26h56v10H0z" fill="' + c[1] + '"/>';
    else if (motif === 2) f = '<path d="M28 8l18 20H10z" fill="' + c[1] + '"/><rect x="24" y="34" width="8" height="16" fill="' + c[1] + '"/>';
    else f = '<circle cx="28" cy="26" r="11" fill="' + c[1] + '"/>';
    if (nom === "US Valbrune") f = '<path d="M28 8v38M28 18l-10-8M28 18l10-8M28 28l-12-6M28 28l12-6M28 38l-14-6M28 38l14-6" stroke="' + c[1] + '" stroke-width="3" fill="none" stroke-linecap="round"/>';
    var e = svg('<defs><clipPath id="' + id + '"><path d="M28 2l24 7v20c0 14-10 24-24 29C14 53 4 43 4 29V9z"/></clipPath></defs><path d="M28 2l24 7v20c0 14-10 24-24 29C14 53 4 43 4 29V9z" fill="' + c[0] + '"/><g clip-path="url(#' + id + ')">' + f + '</g><path d="M28 2l24 7v20c0 14-10 24-24 29C14 53 4 43 4 29V9z" fill="none" stroke="' + (nom === "US Valbrune" ? "#E3B33C" : "#E8E4E0") + '" stroke-width="2.5"/>', 56, 60, 'role="img" aria-label="Écusson ' + nom + '"');
    e.setAttribute("width", t); e.setAttribute("height", Math.round(t * 60 / 56)); e.setAttribute("class", "ecusson"); return e;
  };

  /* Portrait sobre : silhouette neutre sur fond bordeaux (aucune photo, aucun visage réel). */
  JG.portrait = function (graine, classe) {
    var n = JG.u.hash(graine), teintes = ["#3A1A20", "#2B1A24", "#33211A", "#241C22"], fond = teintes[n % 4], peau = ["#6E5249", "#8A6A5A", "#5A4640", "#7C5F52"][(n >>> 2) % 4], cheveux = ["#1A1210", "#2C2018", "#3A3028", "#15110F"][(n >>> 4) % 4];
    var e = svg('<rect width="100" height="120" fill="' + fond + '"/><path d="M8 120c0-26 18-38 42-38s42 12 42 38z" fill="#2A2E36"/><path d="M40 78h20v10c0 4-4 7-10 7s-10-3-10-7z" fill="' + peau + '"/><ellipse cx="50" cy="52" rx="19" ry="24" fill="' + peau + '"/><path d="M31 48c0-18 8-26 19-26s19 8 19 26c-4-8-10-12-19-12s-15 4-19 12z" fill="' + cheveux + '"/>', 100, 120, 'preserveAspectRatio="xMidYMid slice" aria-hidden="true"');
    e.setAttribute("class", classe || "portrait"); return e;
  };

  /* Silhouette de stade nocturne, bas du menu : formes plates bordeaux, fondu vers le noir. */
  JG.stade = function () {
    return svg('<defs><linearGradient id="fs" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5A1520" stop-opacity=".0"/><stop offset=".5" stop-color="#5A1520" stop-opacity=".45"/><stop offset="1" stop-color="#2A0A10" stop-opacity=".8"/></linearGradient></defs>' +
      '<path d="M0 110L20 84L180 70L180 120L0 120z" fill="url(#fs)"/><path d="M20 84L180 70L180 76L24 92z" fill="#8E2433" opacity=".35"/>' +
      '<rect x="40" y="30" width="3" height="62" fill="#6B1C28" opacity=".7"/><rect x="34" y="26" width="15" height="7" fill="#8E2433" opacity=".5"/>' +
      '<rect x="150" y="38" width="3" height="40" fill="#6B1C28" opacity=".6"/><rect x="144" y="34" width="15" height="6" fill="#8E2433" opacity=".45"/>' +
      '<path d="M60 90h110v30H60z" fill="#1A0C10" opacity=".8"/>', 180, 120, 'class="menu-stade" preserveAspectRatio="xMidYMax slice" aria-hidden="true"');
  };

  /* Mini-terrain : points des postes. principal = jaune cerclé, autres = verts. orientation "h" (Effectif) ou "v" (Fiche). */
  var POS = { "Gardien": [.07, .5], "Défenseur central": [.22, .5], "Latéral droit": [.28, .88], "Latéral gauche": [.28, .12], "Milieu défensif": [.4, .5], "Milieu central": [.52, .5], "Milieu offensif": [.66, .5], "Ailier droit": [.72, .88], "Ailier gauche": [.72, .12], "Avant-centre": [.85, .5] };
  JG.terrain = function (principal, autres, o) {
    var v = o === "v", W = v ? 200 : 260, H = v ? 260 : 150, s = "#8A7E80", g = '<rect x="2" y="2" width="' + (W - 4) + '" height="' + (H - 4) + '" fill="none" stroke="' + s + '" stroke-width="1.5"/>';
    if (v) g += '<path d="M2 130h196" stroke="' + s + '"/><circle cx="100" cy="130" r="24" fill="none" stroke="' + s + '"/><rect x="50" y="2" width="100" height="40" fill="none" stroke="' + s + '"/><rect x="50" y="218" width="100" height="40" fill="none" stroke="' + s + '"/><rect x="76" y="2" width="48" height="16" fill="none" stroke="' + s + '"/><rect x="76" y="242" width="48" height="16" fill="none" stroke="' + s + '"/>';
    else g += '<path d="M130 2v146" stroke="' + s + '"/><circle cx="130" cy="75" r="22" fill="none" stroke="' + s + '"/><rect x="2" y="30" width="40" height="90" fill="none" stroke="' + s + '"/><rect x="218" y="30" width="40" height="90" fill="none" stroke="' + s + '"/><rect x="2" y="54" width="16" height="42" fill="none" stroke="' + s + '"/><rect x="242" y="54" width="16" height="42" fill="none" stroke="' + s + '"/>';
    function pt(p, col, r, cer) { var q = POS[p]; if (!q) return ""; var x = v ? q[1] * W : q[0] * W, y = v ? (1 - q[0]) * H : q[1] * H; return (cer ? '<circle cx="' + x + '" cy="' + y + '" r="' + (r + 6) + '" fill="none" stroke="' + col + '" stroke-width="2"/>' : "") + '<circle cx="' + x + '" cy="' + y + '" r="' + r + '" fill="' + col + '"/>'; }
    (autres || []).forEach(function (p) { g += pt(p, "#5DAA3A", 7); });
    g += pt(principal, "#E3B33C", 8, true);
    var e = svg(g, W, H, 'class="terrain" role="img" aria-label="Postes occupés : ' + [principal].concat(autres || []).join(", ") + '"'); return e;
  };
  JG.POSTE_COURT = { "Défenseur central": "Déf. central" };
})();

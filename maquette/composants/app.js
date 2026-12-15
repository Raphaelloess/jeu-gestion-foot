/* Démarrage : thème d'équipe, cadre commun (barre latérale, barre haute, sous-onglets), puis l'écran Accueil.
   Fonds plats : aucune image, aucun décor. */
(function () {
  var JG = window.JG, h = JG.u.h;
  document.addEventListener("DOMContentLoaded", function () {
    var club = "valbrune";
    try { club = localStorage.getItem("jg-club") || club; } catch (e) {}
    JG.theme.choisir(club);
    var app = document.getElementById("app");
    JG.systeme.monter(app);
    app.appendChild(h("div", { class: "toasts", "aria-live": "polite" }));
    JG.demo.monter(app); JG.fiche.monter(app); JG.clavier.monter();
    JG.bus.sur("etat", function () { JG.systeme.maj(); });
    JG.bus.sur("theme", function () { if (JG.ecranCourant) JG.systeme.maj(); });
    JG.systeme.maj();
    JG.aller("accueil");
    window.__pret = true;
  });
})();

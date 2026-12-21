/* Fiche joueur : la chemise cartonnée se pose sur le lieu courant (aucun changement de lieu).
   Deux pages, cinq languettes. Tout vient de donnees/joueurs.js (ou de recrutement.js pour un joueur d'un autre club). */
(function () {
  var JG = window.JG, h = JG.u.h, D = JG.donnees;
  var couche = null, etatF = { id: null, onglet: "Aperçu", retour: null, ouvrirQui: false };
  var ONGLETS = ["Aperçu", "Contrat", "Développement", "Rapports", "Historique"];

  function dossier(id) {
    var j = D.joueur(id);
    if (j) return { club: true, j: j, f: D.fiches[id] || null, nom: j.nom };
    var t = D.recrutement.suivi.filter(function (x) { return x.id === id; })[0];
    if (t) return { club: false, t: t, rap: D.recrutement.rapports[id] || null, nom: t.nom };
    return null;
  }
  function contratExterne(t) { return D.recrutement.contrats[t.id] || "inconnu tant qu'aucune offre n'est ouverte"; }
  function ligneSign(x) { return h("li", null, h("span", { class: "rapport" }, x.t + " "), JG.signature(x.s)); }
  function mode() { return JG.etat.niveau; }
  function valeurAttr(a, f) {
    var m = mode();
    if (m === "mots" || f.pasDeFourchettes) return a.mot;
    return a.fourch || a.mot + " (non saisi)";
  }

  /* Page gauche, onglet Aperçu */
  function apercuGauche(d) {
    var nom = d.nom, nivMot = d.club ? d.j.connaissance.toLowerCase() : d.t.connaissance;
    var niveau = h("div", { class: "fiche-niveau" }, h("span", { class: "maj" }, "Niveau de connaissance"), " ",
      h("strong", { class: "niv", tabindex: "0", title: D.niveauxConnaissance.map(function (n) { return n.mot + " : " + n.def; }).join("\n") }, JG.u.cap(nivMot)), " ",
      h("button", { class: "btn-texte", type: "button", on: { click: function () { etatF.ouvrirQui = !etatF.ouvrirQui; rendre(); } } }, "Qui l'a observé ?"));
    var qui = null;
    if (etatF.ouvrirQui) {
      var lignes = [];
      if (d.club) {
        var sig = {}; ((d.f && d.f.pour) || []).concat((d.f && d.f.contre) || []).forEach(function (x) { sig[x.s] = 1; }); sig[d.j.avis.signe] = 1;
        lignes = Object.keys(sig).map(function (s) { var p = D.staff[D.staffParInitiales[s]]; return p.nom + ", " + p.fonction; });
        qui = h("div", { class: "fiche-qui" }, h("strong", null, "Suivi chaque semaine par :"), h("ul", null, lignes.map(function (l) { return h("li", null, l); })));
      } else {
        qui = h("div", { class: "fiche-qui" }, h("strong", null, "Observé par :"), h("ul", null, h("li", null, "Paul Dessange, recruteur : " + (d.rap ? d.rap.vues : 1) + (d.rap && d.rap.vues > 1 ? " vues" : " vue"))));
      }
    }
    var pour = [], contre = [];
    if (d.club && d.f) { pour = d.f.pour; contre = d.f.contre; }
    else if (d.club) { pour = [{ t: d.j.avis.texte, s: d.j.avis.signe }]; }
    else if (d.rap) { pour = d.rap.forces.map(function (t) { return { t: t, s: "P.D." }; }); contre = d.rap.doutes.map(function (t) { return { t: t, s: "P.D." }; }); }
    else pour = [{ t: "Avis court : " + d.t.avis + ".", s: "P.D." }];
    var resume = h("div", { class: "fiche-resume" },
      h("h3", { class: "titre-panneau" }, "Résumé du staff"),
      pour.length ? h("div", { class: "pc pour" }, h("span", { class: "pc-mot" }, "Pour"), h("ul", null, pour.map(ligneSign))) : null,
      contre.length ? h("div", { class: "pc contre" }, h("span", { class: "pc-mot" }, "Contre"), h("ul", null, contre.map(ligneSign))) : null,
      (d.club && !d.f) || (!d.club && !d.rap) ? h("p", { class: "petit" }, "Résumé détaillé pas encore rédigé.") : null);
    var statut = d.club ? h("p", { class: "fiche-statut" }, h("span", { class: "maj" }, "Statut"), " ",
        d.f && d.f.statutLong ? JG.avis(d.f.statutLong.t, d.f.statutLong.s) : d.j.statut + ".",
        " Pas sur le marché. Contrat jusqu'en " + d.j.contrat.replace("prêté jusqu'en ", "").replace(" (derniers mois)", " (derniers mois)") + ".")
      : h("p", { class: "fiche-statut" }, h("span", { class: "maj" }, "Statut"), " " + d.t.avis + ". Contrat : " + contratExterne(d.t) + ".");
    var ligneId = d.club ? [d.j.nat, d.j.age + " ans", d.j.poste.toLowerCase(), "pied " + d.j.pied].concat(d.j.taille ? [d.j.taille] : []) : [d.t.nat, d.t.age + " ans", d.t.poste.toLowerCase(), d.t.club];
    return h("div", { class: "fiche-gauche" },
      h("div", { class: "fiche-tete" },
        h("div", { class: "fiche-photo" }, JG.ruban("t-tape-p"), JG.portrait(d.club ? d.j.id : d.t.id, { taille: 96, club: d.club })),
        h("div", null, h("h2", { class: "fiche-nom" }, nom), h("p", { class: "fiche-id" }, ligneId.join(" · ")))),
      niveau, qui, resume, statut,
      d.club && d.f && d.f.annotation ? h("p", { class: "annotation fiche-annot" }, d.f.annotation + " M.V.") : null,
      !d.club ? JG.tampon("Observé seulement par Paul Dessange", "t-obs") : null);
  }

  function colonnes(d) {
    var f = d.f;
    if (!d.club) {
      var r = d.rap;
      if (!r) return [h("p", { class: "petit aucun" }, "Détail pas encore rédigé.")];
      return [h("div", { class: "fiche-col" }, h("h3", { class: "maj" }, "Observé (P.D.)"), h("ul", { class: "attrs" }, r.attributs.map(function (a) {
        var v = mode() === "mots" ? a.mot : (a.fourch || "pas observé");
        return h("li", null, h("span", { class: "lib" }, a.lib), h("span", { class: "val" }, v));
      })))];
    }
    if (!f || f.aucunDetail) return [h("p", { class: "petit aucun" }, "Détail pas encore rédigé.")];
    var cols = ["Technique", "Mental", "Physique"], out = [];
    cols.forEach(function (c) {
      var rows = f.attributs.filter(function (a) { return a.col === c; });
      out.push(h("div", { class: "fiche-col" }, h("h3", { class: "maj" }, c),
        h("ul", { class: "attrs" }, rows.map(function (a) {
          var tip = "d'après " + D.staff[D.staffParInitiales[f.signes[c]]].nom + (d.j.connaissance === "Intime" ? ", intime depuis 2 ans" : "");
          return h("li", { title: tip }, h("span", { class: "lib" }, a.lib), h("span", { class: "val" }, valeurAttr(a, f)), a.extra && mode() === "mots" ? h("span", { class: "extra" }, "(« " + a.extra + " »)") : null);
        })),
        h("p", { class: "pied-col" }, JG.signature(f.signes[c], { complet: true }))));
    });
    return out;
  }

  function apercuDroite(d) {
    var j = d.club ? d.j : null, f = d.f;
    var info = h("div", { class: "segment fiche-seg" }, "Affichage :", JG.segment());
    var note = f && f.pasDeFourchettes && mode() !== "mots" ? h("p", { class: "petit" }, "Fourchettes non saisies pour ce joueur dans cette maquette : les mots restent affichés.") : null;
    var pos = f && f.aisance ? h("div", { class: "fiche-pos" }, h("h3", { class: "maj" }, "Positions"), h("ul", null, f.aisance.map(function (a) { return h("li", null, h("span", null, a.poste), h("strong", null, a.mot)); })), h("p", { class: "pied-col" }, JG.signature("mv", { complet: true }))) : null;
    var frise = null;
    if (f && f.cinq) {
      var res = D.calendrier.rencontres.slice(0, 5);
      frise = h("div", { class: "fiche-forme" }, h("h3", { class: "maj" }, "Forme : cinq derniers matchs, du plus ancien au plus récent"),
        h("ol", { class: "frise" }, f.cinq.map(function (r, i) { return h("li", { title: res[i].date + " " + res[i].adv + ", " + res[i].res + ", 90 minutes" }, h("span", { class: "frise-r r" + r }, r), h("span", { class: "frise-m" }, "90'")); })),
        h("p", { class: "petit" }, f.formeFaits));
    }
    var sante = d.club && f && f.sante ? h("p", { class: "fiche-sante" }, h("span", { class: "maj" }, "Santé"), " ", JG.avis(f.sante.t, f.sante.s)) : null;
    var actions = d.club ? h("div", { class: "fiche-actions" },
        h("button", { type: "button", class: "btn", on: { click: function () { JG.toast("Dialogue avec le joueur : pas encore disponible."); } } }, "Parler au joueur"),
        h("button", { type: "button", class: "btn", on: { click: function () { JG.toast("Contrat : la négociation se fait dans Transferts, pas encore disponible."); } } }, "Ouvrir la négociation de contrat"),
        h("button", { type: "button", class: "btn", on: { click: function () { JG.toast("Prêt : pas encore disponible."); } } }, "Proposer un prêt"))
      : h("div", { class: "fiche-actions" }, h("button", { type: "button", class: "btn", on: { click: function () { JG.fiche.fermer(); if (JG.etat.ecran !== "recrutement") { JG.etat.selSuivi = d.t.id; JG.aller("recrutement"); } } } }, "Voir le rapport de recrutement"));
    var cols = colonnes(d);
    return h("div", { class: "fiche-droite" }, info, h("div", { class: "fiche-cols" + (cols.length === 1 ? " seul" : "") }, cols), note, h("div", { class: "fiche-bas" }, pos, frise), sante, actions);
  }

  function pageSimple(titre, contenu) { return h("div", { class: "fiche-gauche" }, h("h2", { class: "fiche-nom petit-nom" }, titre), contenu); }
  function autreOnglet(d) {
    var j = d.club ? d.j : null, nom = d.nom;
    if (etatF.onglet === "Contrat") {
      return [pageSimple("Contrat", h("div", null,
        d.club ? h("p", null, "Contrat : " + (j.contrat.indexOf("prêté") === 0 ? j.contrat + "." : "jusqu'en " + j.contrat + ".")) : h("p", null, "Contrat : " + contratExterne(d.t) + "."),
        h("p", null, d.club ? "Pas sur le marché." : "Joueur d'un autre club."), h("p", { class: "petit" }, "Aucun salaire affiché ici."))),
        h("div", { class: "fiche-droite" }, h("p", null, "Les offres et prix vivent dans Transferts et Recrutement."), h("div", { class: "fiche-actions" }, h("button", { type: "button", class: "btn", on: { click: function () { JG.toast("Négociation de contrat : pas encore disponible."); } } }, "Ouvrir la négociation de contrat")))];
    }
    if (etatF.onglet === "Développement") {
      var axes = D.entrainement.axes.filter(function (a) { return a.id === (j && j.id); });
      return [pageSimple("Développement", h("div", null, axes.length ? axes.map(function (a) { return h("p", null, "Axe individuel : " + a.libelle + " ", JG.signature(a.source)); }) : h("p", null, "Aucun axe individuel fixé."),
        d.club ? h("p", null, "Forme : " + j.forme + ".") : null)),
        h("div", { class: "fiche-droite" }, h("p", null, "Groupe d'entraînement : " + (d.club ? groupeDe(j.id) : "hors du club") + "."), h("p", { class: "petit" }, "Le détail de progression n'est pas encore rédigé."))];
    }
    if (etatF.onglet === "Rapports") {
      var lignes = d.club ? [{ t: j.avis.texte, s: j.avis.signe }].concat(d.f ? d.f.pour.concat(d.f.contre) : []) : [{ t: d.t.avis + ".", s: "P.D." }].concat(d.rap ? [{ t: d.rap.appreciation, s: "P.D." }, { t: d.rap.recommandation, s: "P.D." }] : []);
      return [pageSimple("Rapports", h("ul", { class: "liste-avis" }, lignes.map(ligneSign))), h("div", { class: "fiche-droite" }, h("p", { class: "petit" }, "Chaque avis porte la signature de son auteur."))];
    }
    var f = d.f, res = D.calendrier.rencontres.slice(0, 5);
    return [pageSimple("Historique", h("div", null, d.club ? h("p", null, "Dernier match (Brétigne) : " + (j.dernier.min > 0 ? j.dernier.texte : j.dernier.texte) + ".") : h("p", null, "Joueur d'un autre club : historique non suivi."), f && f.formeFaits ? h("p", null, f.formeFaits) : h("p", { class: "petit" }, "Détail pas encore rédigé."))),
      h("div", { class: "fiche-droite" }, f && f.cinq ? h("ol", { class: "frise" }, f.cinq.map(function (r, i) { return h("li", null, h("span", { class: "frise-r r" + r }, r), h("span", { class: "frise-m" }, res[i].adv)); })) : null)];
  }
  function groupeDe(id) {
    var g = JG.etat.groupes.filter(function (x) { return x.joueurs.indexOf(id) >= 0; })[0];
    return g ? g.nom.toLowerCase() : (id === "aubanel" ? "prêté, absent" : "aucun");
  }

  function rendre() {
    var d = dossier(etatF.id); if (!d) return;
    var tabs = h("div", { class: "languettes", role: "tablist", "aria-label": "Onglets de la fiche" }, ONGLETS.map(function (o, i) {
      return h("button", { type: "button", role: "tab", "aria-selected": String(o === etatF.onglet), class: "languette l" + i, on: { click: function () { etatF.onglet = o; rendre(); couche.querySelector('[aria-selected="true"]').focus(); } } }, o);
    }));
    var pages = etatF.onglet === "Aperçu" ? [apercuGauche(d), apercuDroite(d)] : autreOnglet(d);
    var ch = couche.querySelector(".chemise");
    JG.u.vider(ch);
    ch.appendChild(tabs);
    ch.appendChild(h("div", { class: "pages" }, h("div", { class: "page page-g" }, pages[0]), h("div", { class: "page page-d" }, pages[1])));
    ch.appendChild(h("button", { type: "button", class: "btn fiche-retour", on: { click: function () { JG.fiche.fermer(); } } }, "Retour ", h("kbd", null, "Échap")));
    ch.setAttribute("aria-label", "Fiche de " + d.nom);
  }
  /* Bascule Mots · Fourchettes (global). Pas de niveau « Chiffres » : aucune note sur 20 affichée nulle part. */
  JG.segment = function () {
    var g = h("span", { class: "groupe", role: "group", "aria-label": "Niveau d'information" });
    [["mots", "Mots"], ["fourchettes", "Fourchettes"]].forEach(function (o) {
      g.appendChild(h("button", { type: "button", "aria-pressed": String(JG.etat.niveau === o[0]), on: { click: function () { JG.etat.niveau = o[0]; JG.bus.emettre("niveau"); } } }, o[1]));
    });
    return g;
  };

  JG.fiche = {
    monter: function (racine) {
      couche = h("div", { class: "fiche-couche", hidden: true, role: "dialog", "aria-modal": "true" }, h("div", { class: "fiche-scrim", on: { click: function () { JG.fiche.fermer(); } } }), h("div", { class: "chemise" }));
      couche.addEventListener("keydown", function (e) {
        if (e.key !== "Tab") return;
        var f = Array.prototype.slice.call(couche.querySelectorAll("button, [tabindex='0']")).filter(function (x) { return !x.disabled && x.offsetParent !== null; });
        if (!f.length) return;
        var i = f.indexOf(document.activeElement);
        if (e.shiftKey && i <= 0) { f[f.length - 1].focus(); e.preventDefault(); } else if (!e.shiftKey && i === f.length - 1) { f[0].focus(); e.preventDefault(); }
      });
      racine.appendChild(couche);
      JG.bus.sur("niveau", function () { if (JG.fiche.ouverte()) rendre(); });
    },
    ouverte: function () { return couche && !couche.hidden; },
    ouvrir: function (id) {
      if (!dossier(id)) return;
      etatF.id = id; etatF.onglet = "Aperçu"; etatF.ouvrirQui = false; etatF.retour = document.activeElement;
      couche.hidden = false; document.getElementById("app").classList.add("fiche-ouverte");
      rendre();
      var ch = couche.querySelector(".chemise");
      if (!JG.u.reduit() && ch.animate) ch.animate([{ transform: "translateY(24px)", opacity: 0 }, { transform: "none", opacity: 1 }], { duration: 160, easing: "ease-out" });
      var t = couche.querySelector('[aria-selected="true"]'); if (t) t.focus();
    },
    fermer: function (silencieux) {
      if (!couche || couche.hidden) return;
      couche.hidden = true; document.getElementById("app").classList.remove("fiche-ouverte");
      if (!silencieux && etatF.retour && document.body.contains(etatF.retour)) etatF.retour.focus();
    },
    touche: function (e) { return false; },
    idCourant: function () { return etatF.id; }
  };
})();

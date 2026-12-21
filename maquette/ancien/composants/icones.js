/* Icônes tracées à la main pour le projet (grille 24, trait 2, angles décalés à l'œil).
   Création du projet, aucune copie d'un jeu d'icônes. Toujours accompagnées d'un mot. */
(function () {
  var JG = window.JG;
  var P = {
    enveloppe: '<path d="M3.2 6.1 L20.7 5.6 L21.1 18.2 L2.9 18.4 Z"/><path d="M3.6 6.8 L12.1 13 L20.4 6.3"/>',
    terrain: '<path d="M2.8 5.4 L21.2 5.1 L21.4 18.6 L3 18.9 Z"/><path d="M12 5.2 L12.2 18.8"/><circle cx="12.1" cy="12" r="2.6"/>',
    tableau: '<path d="M3 4.6 L21 4.2 L21.3 16.2 L3.2 16.6 Z"/><path d="M8 20.2 L12 16.5 L16.2 20"/><path d="M6.4 9 L10.2 11.8 M14 8.6 L17.4 8.9"/>',
    dossier: '<path d="M2.9 6.2 L9.1 6 L11.2 8.2 L21.1 8 L21.4 19 L3.2 19.4 Z"/>',
    loupe: '<circle cx="10.2" cy="10.4" r="6.2"/><path d="M14.8 15.2 L20.8 20.6"/>',
    ballon: '<circle cx="12" cy="12.1" r="8.8"/><path d="M12 7.6 L15.6 10.2 L14.3 14.5 L9.8 14.4 L8.4 10.1 Z"/><path d="M12 7.6 L12.2 3.4 M15.6 10.2 L19.6 9 M14.3 14.5 L16.9 18.2 M9.8 14.4 L7 18.1 M8.4 10.1 L4.5 9"/>',
    planchette: '<path d="M5.2 4.8 L18.8 4.4 L19.4 21 L5 21.4 Z"/><path d="M9.2 3 L15 2.8 L15.1 6.2 L9.1 6.4 Z"/><path d="M8.6 11 L15.6 10.8 M8.4 14.6 L15.8 14.3"/>',
    porte: '<path d="M6.2 21 L6.6 3.4 L17.6 3 L17.8 20.8"/><path d="M3.4 21.2 L20.8 20.9"/><circle cx="14.4" cy="12.4" r="1"/>',
    pluie: '<path d="M7 15.4 C3.8 15.6 3 11.6 6 10.6 C6.6 6.6 12.2 5.6 14 9 C17.6 8.2 19.8 12.6 17 15 L7 15.4"/><path d="M8 18 L7 21 M12.2 18 L11.2 21.4 M16.2 18 L15.2 21"/>',
    soleil: '<circle cx="12" cy="12" r="4.2"/><path d="M12 2.8 L12.1 5.4 M12 18.6 L12 21.4 M2.6 12 L5.4 12.2 M18.6 11.9 L21.4 12 M5.5 5.3 L7.3 7.2 M16.7 16.8 L18.6 18.7 M18.5 5.4 L16.7 7.3 M7.2 16.9 L5.3 18.6"/>',
    lune: '<path d="M19.6 14.6 C12.6 18.6 5.6 12.4 8.6 4.6 C4.2 6.4 3.4 14 8.4 18.8 C12.8 22.4 18.4 19 19.6 14.6 Z"/>',
    nuage: '<path d="M6.6 17.4 C2.8 17.6 2.4 12.4 6.2 11.8 C7 7.6 13 7 14.6 10.6 C18.8 10 21 15.4 17.4 17.2 Z"/>',
    gel: '<path d="M12 3 L12.1 21 M4.4 7.4 L19.7 16.6 M19.6 7.3 L4.3 16.7"/>',
    crayon: '<path d="M4 20.4 L5.2 15.6 L16.6 4.2 L19.8 7.4 L8.4 18.8 Z"/><path d="M14.4 6.4 L17.6 9.6"/>',
    agrafe: '<path d="M7 9.4 L7.2 18 C7.2 21 12.6 21.2 12.6 18 L12.4 6.4 C12.4 3.6 16.8 3.8 16.8 6.6 L16.6 15"/>',
    fleche: '<path d="M4 12.2 L19.6 11.8 M13.6 6 L19.8 11.9 L13.4 18"/>',
    sifflet: '<path d="M4 10.4 L14 10.2 C19 10.4 21 16 16.6 18.6 C12 21 6 18.2 5.4 14 Z"/><circle cx="14.2" cy="14.6" r="2"/>'
  };
  JG.icone = function (nom, taille) {
    var t = taille || 20;
    return JG.u.html('<svg viewBox="0 0 24 24" width="' + t + '" height="' + t + '" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false">' + (P[nom] || "") + '</svg>');
  };
  JG.iconeMeteo = function (etat) { return JG.icone({ degage: "soleil", couvert: "nuage", pluie: "pluie", gel: "gel" }[etat] || "nuage", 18); };

  /* Écusson de l'US Valbrune : bouclier grenat, bande or, fonderie (cheminée). Tracé à la main. */
  JG.ecusson = function (taille) {
    var t = taille || 30;
    return JG.u.html('<svg viewBox="0 0 32 36" width="' + t + '" height="' + (t * 1.12) + '" aria-hidden="true" focusable="false">' +
      '<path d="M3.2 3.6 L28.6 3 L29 19.4 C28.8 27 21 31.4 16.2 33.6 C10.6 31 3.4 26.6 3.4 19 Z" fill="#8E1B2E" stroke="#E8C25A" stroke-width="1.6"/>' +
      '<path d="M3.6 14.2 L28.8 13.6 L28.9 18.4 L3.6 19 Z" fill="#E8C25A"/>' +
      '<path d="M9.6 12.2 L9.8 6.4 L12.6 6.3 L12.7 12 M15.4 12 L15.5 8.2 L18.4 8.1 L18.4 11.9 M21 11.9 L21.1 9.6 L23 9.5 L23.1 11.8" fill="#E8C25A"/>' +
      '<path d="M10.4 25 L16.2 22.4 L22 25" fill="none" stroke="#E8C25A" stroke-width="1.8" stroke-linecap="round"/></svg>');
  };
})();

/* Pictogrammes de la barre latérale : tracés à la main pour ce projet (traits simples, 20x20, couleur du texte).
   Aucune icône empruntée à un autre jeu ou à une bibliothèque. */
(function () {
  var JG = window.JG;
  var D = {
    accueil: '<path d="M3 10 L10 3.5 L17 10 M5 9 V16.5 H15 V9"/>',
    boite: '<rect x="3" y="5" width="14" height="10"/><path d="M3 5.5 L10 11 L17 5.5"/>',
    effectif: '<circle cx="7" cy="7" r="2.4"/><circle cx="14" cy="8" r="2"/><path d="M2.5 16 C3 11.5 11 11.5 11.5 16 M12 14.5 C12.5 12 17 12 17.5 15"/>',
    plan: '<rect x="3.5" y="3.5" width="13" height="13"/><path d="M3.5 8 H16.5 M8 3.5 V16.5"/>',
    dyn: '<circle cx="6" cy="10" r="2"/><circle cx="14" cy="5.5" r="2"/><circle cx="14" cy="14.5" r="2"/><path d="M8 9 L12 6.5 M8 11 L12 13.5"/>',
    tactique: '<path d="M4.5 4.5 L8.5 8.5 M8.5 4.5 L4.5 8.5"/><circle cx="14" cy="14" r="2.4"/><path d="M6.5 13 C8 17 12 16.5 12 14.5 M12 6 H15.5 M14 4.5 L15.5 6 L14 7.5"/>',
    donnees: '<path d="M3.5 16.5 H16.5 M5.5 16 V10 M10 16 V4.5 M14.5 16 V8"/>',
    staff: '<circle cx="10" cy="6.5" r="2.8"/><path d="M4 16.5 C4.5 11 15.5 11 16 16.5 Z"/>',
    entrainement: '<path d="M3 16.5 L7.5 5 L10.5 11 L13 8 L17 16.5 Z"/>',
    medical: '<rect x="3.5" y="3.5" width="13" height="13"/><path d="M10 6.5 V13.5 M6.5 10 H13.5"/>',
    calendrier: '<rect x="3.5" y="4.5" width="13" height="12"/><path d="M3.5 8 H16.5 M7 3 V6 M13 3 V6"/>',
    coupe: '<path d="M6 3.5 H14 V8 C14 11 12 12 10 12 C8 12 6 11 6 8 Z M10 12 V15.5 M6.5 16.5 H13.5"/>',
    loupe: '<circle cx="8.5" cy="8.5" r="4.8"/><path d="M12 12 L16.5 16.5"/>',
    transferts: '<path d="M3.5 7 H15 M12 4 L15.5 7 L12 10 M16.5 13 H5 M8 10 L4.5 13 L8 16"/>',
    ecusson: '<path d="M4.5 3.5 H15.5 V10 C15.5 14 12.5 15.8 10 17 C7.5 15.8 4.5 14 4.5 10 Z"/>',
    vision: '<path d="M2.5 10 C5 5.5 15 5.5 17.5 10 C15 14.5 5 14.5 2.5 10 Z"/><circle cx="10" cy="10" r="2.3"/>',
    finances: '<circle cx="10" cy="10" r="6.5"/><path d="M12.3 7.6 C11.2 6.6 8 6.8 8 8.6 C8 10.6 12.3 9.4 12.3 11.5 C12.3 13.3 9 13.5 7.8 12.3"/>',
    pousse: '<path d="M10 16.5 V9 M10 11 C10 7 6 6 3.5 6.5 C3.5 10 6 11 10 11 M10 9 C10 5.5 13 4 16.5 4.5 C16.5 8 14 9 10 9"/>',
    match: '<circle cx="10" cy="10" r="6.5"/><path d="M10 6.2 L13.4 8.6 L12.1 12.5 H7.9 L6.6 8.6 Z"/>',
    chevron: '<path d="M7.5 4.5 L13 10 L7.5 15.5"/>',
    menu: '<path d="M3.5 6 H16.5 M3.5 10 H16.5 M3.5 14 H16.5"/>'
  };
  JG.icone = function (nom, taille) {
    var t = taille || 20;
    return JG.u.html('<svg viewBox="0 0 20 20" width="' + t + '" height="' + t + '" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round" stroke-linecap="round" aria-hidden="true" focusable="false">' + (D[nom] || "") + '</svg>');
  };
})();

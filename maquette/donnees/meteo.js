/* Météo : quatre états (À VALIDER : le doc dit « trois ou quatre »). Index = jour du calendrier. */
JG.donnees.meteo = {
  etats: {
    degage: { mot: "Dégagé" }, couvert: { mot: "Couvert" }, pluie: { mot: "Pluie" }, gel: { mot: "Gel" }
  },
  // [matin, après-midi]
  jours: {
    mar15: [["couvert", 4], ["degage", 8]],
    mer16: [["pluie", 6], ["pluie", 7]],
    jeu17: [["pluie", 5], ["couvert", 8]],
    ven18: [["couvert", 3], ["degage", 9]],
    sam19: [["gel", -1], ["degage", 7]],
    dim20: [["couvert", 4], ["couvert", 6]],
    lun21: [["pluie", 5], ["pluie", 6]]
  }
};

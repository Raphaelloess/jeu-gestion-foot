/* Calendrier : jours de la semaine jouée et rencontres. */
JG.donnees.calendrier = {
  jours: [
    { id: "lun14", barre: "Lun. 14 déc. 2026", court: "Lun. 14", long: "Lundi 14 déc." },
    { id: "mar15", barre: "Mar. 15 déc. 2026", court: "Mar. 15", long: "Mardi 15 déc. 2026" },
    { id: "mer16", barre: "Mer. 16 déc. 2026", court: "Mer. 16", long: "Mercredi 16 déc. 2026" },
    { id: "jeu17", barre: "Jeu. 17 déc. 2026", court: "Jeu. 17", long: "Jeudi 17 déc. 2026" },
    { id: "ven18", barre: "Ven. 18 déc. 2026", court: "Ven. 18", long: "Vendredi 18 déc. 2026" },
    { id: "sam19", barre: "Sam. 19 déc. 2026", court: "Sam. 19", long: "Samedi 19 déc. 2026", match: true },
    { id: "dim20", barre: "Dim. 20 déc. 2026", court: "Dim. 20", long: "Dimanche 20 déc. 2026" },
    { id: "lun21", barre: "Lun. 21 déc. 2026", court: "Lun. 21", long: "Lundi 21 déc. 2026" }
  ],
  jourDepart: 1,           // mardi 15
  rencontres: [
    { date: "Sam. 14 nov.", adv: "Cap-Rouge", lieu: "ext.", res: "V 3–1" },
    { date: "Sam. 21 nov.", adv: "Haut-Val", lieu: "dom.", res: "N 1–1" },
    { date: "Sam. 28 nov.", adv: "Fontclair", lieu: "ext.", res: "V 2–0" },
    { date: "Sam. 5 déc.", adv: "Lorvane", lieu: "dom.", res: "D 0–1" },
    { date: "Sam. 12 déc.", adv: "Brétigne", lieu: "ext.", res: "D 1–2" },
    { date: "Sam. 19 déc.", adv: "AS Verchamp (journée 17)", lieu: "dom.", res: "15 h", prochain: true },
    { date: "Sam. 26 déc.", adv: "Mont-Clair", lieu: "ext.", res: "15 h" },
    { date: "Mer. 30 déc.", adv: "Cap-Rouge", lieu: "dom.", res: "18 h" },
    { date: "Sam. 2 janv.", adv: "Plaine-Haute", lieu: "ext.", res: "15 h" },
    { date: "Sam. 9 janv.", adv: "Brétigne", lieu: "dom.", res: "15 h" }
  ],
  semaine: [
    "Samedi 19, 15 h : AS Verchamp, à domicile (journée 17)",
    "Jeudi 17, 17 h : entretien proposé, La Gazette du Sud",
    "Mercredi : point médical sur la charge, Dr Ferrand"
  ],
  infobulleMatch: "Samedi 19 : AS Verchamp, à domicile, 15 h"
};

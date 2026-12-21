using Jeu.Donnees;

namespace Jeu.Progression;

/// <summary>
/// L'effectif et le calendrier d'essai de « ./simu progression » (donnees/progression/essai.json). Ce n'est pas la
/// génération du jeu (chapitre 13, spec formation, à venir) : seulement de quoi faire tourner les règles et les lire.
/// </summary>
public sealed class EssaiDeProgression
{
    public const string Fichier = "donnees/progression/essai.json";

    public int AgeDeDepart { get; private init; }
    public double AttributMoyen, AttributEcartType, PointsParAnneeDeMaturite, PlafondMin, PlafondMax, VitesseMin, VitesseMax;
    public double AleaMin, AleaMax, FragiliteMin, FragiliteMax, ProMin, ProMax, PartDeGardiens, TitularisationMin, TitularisationMax;
    public int NiveauDuSoigneur { get; private init; }
    /// <summary>Le planning des 52 semaines d'une saison, dans l'ordre, à partir du 1er juillet.</summary>
    public IReadOnlyList<Planning> Saison { get; private set; } = Array.Empty<Planning>();
    public SortedDictionary<string, Planning> Semaines { get; } = new(StringComparer.Ordinal);
    public int RetourJoueurs, RetourAge, RetourJoursSuivis;
    public string RetourType = "";
    public double RetourF;
    public int DiagnosticBlessures;
    public int[] DiagnosticNiveaux = Array.Empty<int>();

    public static EssaiDeProgression Lire(string racineDuJeu, ReglagesDeProgression r)
    {
        ObjetStrict o = ObjetStrict.LireFichier(racineDuJeu, Fichier, "l'effectif et le calendrier d'essai de la commande progression");
        o.ExigerVersion(1);
        o.Texte("a_quoi_il_sert");
        ObjetStrict g = o.Objet("generation");
        var essai = new EssaiDeProgression
        {
            AgeDeDepart = (int)o.Entier("age_de_depart"),
            NiveauDuSoigneur = (int)o.Entier("niveau_du_soigneur"),
            AttributMoyen = g.Nombre("attribut_moyen"), AttributEcartType = g.Nombre("attribut_ecart_type"),
            PointsParAnneeDeMaturite = g.Nombre("points_par_annee_de_maturite"),
            PlafondMin = g.Nombre("plafond_min"), PlafondMax = g.Nombre("plafond_max"),
            VitesseMin = g.Nombre("vitesse_progression_min"), VitesseMax = g.Nombre("vitesse_progression_max"),
            AleaMin = g.Nombre("alea_annuel_min"), AleaMax = g.Nombre("alea_annuel_max"),
            FragiliteMin = g.Nombre("fragilite_min"), FragiliteMax = g.Nombre("fragilite_max"),
            ProMin = g.Nombre("professionnalisme_min"), ProMax = g.Nombre("professionnalisme_max"),
            PartDeGardiens = g.Nombre("part_de_gardiens"),
            TitularisationMin = g.Nombre("titularisation_min"), TitularisationMax = g.Nombre("titularisation_max"),
        };
        g.Fermer();

        ObjetStrict semaines = o.Objet("semaines");
        foreach (string nom in semaines.Cles)
        {
            IReadOnlyList<Noyau.Valeur> jours = semaines.Brut(nom).Sorte == Noyau.SorteDeValeur.Liste ? semaines.Brut(nom).Elements : throw semaines.Erreur(nom, "Attendu : sept jours.");
            if (jours.Count != 7) throw semaines.Erreur(nom, "Attendu : sept jours, du lundi au dimanche.");
            var planning = new List<JourDePlanning>();
            foreach (Noyau.Valeur jour in jours)
            {
                var creneaux = new List<Creneau>();
                bool match = false;
                foreach (Noyau.Valeur c in jour.Elements)
                {
                    string theme = c.Elements[0].EnTexte();
                    if (theme == "match") { match = true; continue; }
                    string intensite = c.Elements[1].EnTexte();
                    int i = Array.IndexOf(ReglagesDeProgression.NomsDesIntensites, intensite);
                    if (i < 0) throw semaines.Erreur(nom, $"Intensité inconnue « {intensite} ».");
                    creneaux.Add(new Creneau(ReglagesDeProgression.ThemeParNom(theme), (Intensite)i));
                }
                planning.Add(new JourDePlanning(creneaux, match));
            }
            var p = new Planning(planning);
            try { p.Valider(r); }
            catch (PlanningRefuse e) { throw semaines.Erreur(nom, e.Message); }
            essai.Semaines[nom] = p;
        }
        semaines.Fermer();

        var saison = new List<Planning>();
        foreach (ObjetStrict bloc in o.ListeDObjets("saison"))
        {
            string nom = bloc.TexteParmi("semaine", essai.Semaines.Keys.ToArray());
            long n = bloc.Entier("nombre");
            bloc.Fermer();
            for (long k = 0; k < n; k++) saison.Add(essai.Semaines[nom]);
        }
        if (saison.Count != (int)r.SemainesParAn)
            throw o.Erreur("saison", $"Attendu : {r.SemainesParAn} semaines en tout. Le fichier en donne {saison.Count}.");
        essai.Saison = saison;

        ObjetStrict ra = o.Objet("retour_anticipe");
        essai.RetourJoueurs = (int)ra.Entier("joueurs"); essai.RetourAge = (int)ra.Entier("age");
        essai.RetourType = r.Type(ra.Texte("type")).Id; essai.RetourF = ra.Nombre("f_de_retour"); essai.RetourJoursSuivis = (int)ra.Entier("jours_suivis");
        ra.Fermer();
        ObjetStrict d = o.Objet("diagnostic");
        essai.DiagnosticBlessures = (int)d.Entier("blessures");
        essai.DiagnosticNiveaux = d.Brut("niveaux").Elements.Select(v => (int)v.EnEntier()).ToArray();
        d.Fermer();
        o.Fermer();
        return essai;
    }
}

using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>
/// Ce qu'un joueur vit un jour donné, fourni par le calendrier (la future Saison) : le planning du jour, les minutes
/// prévues s'il joue, le style de jeu, le nombre de jours depuis son dernier match (P29), la part journalière de la
/// charge de l'axe individuel (P18), le niveau du soigneur (P39, spec du staff).
/// </summary>
public sealed record JourneeDuJoueur(
    int Jour, JourDePlanning Planning, double MinutesPrevues, StyleDeJeu Style, int? JoursDepuisDernierMatch,
    double PartDeLAxe, int NiveauSoigneur);

/// <summary>Ce que la journée a donné : blessure éventuelle, créneaux suivis, charge, heures d'exposition, minutes jouées.</summary>
public sealed class BilanDuJour
{
    public BlessureSurvenue? Blessure { get; set; }
    public List<Creneau> Suivis { get; } = new();
    public double Charge { get; set; }
    public double HeuresDeMatch { get; set; }
    public double HeuresDEntrainement { get; set; }
    public double MinutesJouees { get; set; }
    public bool Rentre { get; set; }
}

/// <summary>Les trois pas de P1 (jour, semaine, saison), dans l'ordre de P2.</summary>
public static class Cycle
{
    /// <summary>
    /// Le pas « jour » (P2 (a) à (d)) : pour chaque exposition, dans l'ordre (les créneaux, puis le match), la charge
    /// puis le tirage de blessure ; un joueur qui se blesse ne fait plus rien ce jour-là (P40). Puis la fatigue, puis le
    /// décompte des blessures d'avant ce jour.
    /// </summary>
    public static BilanDuJour Jour(ReglagesDeProgression r, Joueur j, JourneeDuJoueur jj, Hasard hasardDesBlessures)
    {
        var bilan = new BilanDuJour();
        bool dejaBlesse = j.Blessure != null;
        bool aFaitQuelqueChose = false;
        foreach (Creneau c in jj.Planning.Creneaux)
        {
            if (!j.Disponible || bilan.Blessure != null) break;
            bilan.Suivis.Add(c);
            if (!c.EstUneSeance) continue;
            aFaitQuelqueChose = true;
            bilan.Charge += TauxDEntrainement.Charge(r, c);
            bilan.HeuresDEntrainement += r.DureeSeance;
            bilan.Blessure = Blessures.Tirer(r, j, Exposition.DeSeance(c), jj.Jour, jj.JoursDepuisDernierMatch, jj.NiveauSoigneur, hasardDesBlessures);
        }
        if (aFaitQuelqueChose && j.AxeIndividuel != null && bilan.Blessure == null) bilan.Charge += jj.PartDeLAxe;
        if (jj.Planning.Match && jj.MinutesPrevues > 0.0 && j.Disponible && bilan.Blessure == null)
        {
            aFaitQuelqueChose = true;
            bilan.MinutesJouees = jj.MinutesPrevues;
            bilan.Charge += FatigueEtForme.ChargeDUnMatch(r, jj.MinutesPrevues, jj.Style);
            bilan.HeuresDeMatch += r.DureeSeance * jj.MinutesPrevues / r.MinutesParMatch;
            bilan.Blessure = Blessures.Tirer(r, j, Exposition.DeMatch(jj.MinutesPrevues), jj.Jour, jj.JoursDepuisDernierMatch, jj.NiveauSoigneur, hasardDesBlessures);
        }
        // Un joueur qui n'a rien fait (absent, ou remplaçant un jour de match) récupère comme un jour de repos (choix noté au rapport).
        bool recuperation = jj.Planning.EstUnJourDeRecuperation || !aFaitQuelqueChose;
        FatigueEtForme.Jour(r, j, bilan.Charge, recuperation);
        if (dejaBlesse && bilan.Blessure == null) bilan.Rentre = Blessures.Decompter(r, j, jj.Jour);
        return bilan;
    }

    /// <summary>
    /// Le pas « semaine », dimanche soir (P2 (e), (f)) : progression d'après les créneaux réellement suivis et la part de
    /// minutes (P20), puis forme.
    /// </summary>
    public static double[] FinDeSemaine(ReglagesDeProgression r, Joueur j, IReadOnlyList<Creneau> suivis, double partDeMinutes, Hasard hasardDeLaForme)
    {
        double[] e = TauxDEntrainement.Calculer(r, suivis, j.AxeIndividuel);
        Variation.Semaine(r, j, e, partDeMinutes);
        FatigueEtForme.Forme(r, j, hasardDeLaForme);
        return e;
    }

    /// <summary>Le pas « saison », au 1er juillet (P2 (g), (h)).</summary>
    public static void PremierJuillet(ReglagesDeProgression r, Joueur j, Hasard hasardDeLAlea) => Variation.PremierJuillet(r, j, hasardDeLAlea);
}

using Jeu.Donnees;
using System.Globalization;
using Jeu.Mesures;

namespace Jeu.Lot;

public enum Verdict { Vert, Rouge, NonMesure }

/// <summary>Une ligne du tableau du lot : le seuil, ce qui a été mesuré, et le verdict en toutes lettres.</summary>
public sealed record LigneDeVerdict(LigneDeSeuil Seuil, Verdict Verdict, double? Mesure, int Decimales, string Raison)
{
    public string TexteDuVerdict => Verdict switch
    {
        Verdict.Vert => "VERT",
        Verdict.Rouge => "ROUGE",
        _ => Raison.Length == 0 ? "NON MESURÉ" : $"NON MESURÉ ({Raison})",
    };

    /// <summary>Le nombre mesuré, avec un point, quel que soit le réglage de langue de l'ordinateur.</summary>
    public string TexteDeLaMesure => Mesure == null ? "-" : Mesure.Value.ToString("F" + Decimales, CultureInfo.InvariantCulture);
}

/// <summary>
/// Le résumé d'un lot et sa comparaison aux seuils. Les totaux sont des nombres entiers exacts ;
/// la division ne vient qu'à la fin : le même lot donne le même nombre sur toute machine.
/// </summary>
public static class Verdicts
{
    public const string RaisonGrandeurInconnue = "grandeur inconnue du module Mesures";
    public const string RaisonScenarioNonJoue = "scénario non joué dans ce lot";
    public const string RaisonSansPositions = "le journal ne contient pas de positions";
    public const string RaisonRienADiviser = "rien à diviser : le total du bas est nul";

    public static IReadOnlyList<LigneDeVerdict> Juger(TableauDesSeuils seuils, ResultatDuLot lot)
    {
        var lignes = new List<LigneDeVerdict>();
        foreach (LigneDeSeuil seuil in seuils.Lignes) lignes.Add(Juger(seuil, lot));
        return lignes;
    }

    public static LigneDeVerdict Juger(LigneDeSeuil seuil, ResultatDuLot lot)
    {
        Grandeur? grandeur = Catalogue.Trouver(seuil.Grandeur);
        if (grandeur == null) return NonMesure(seuil, RaisonGrandeurInconnue);

        // Une ligne qui nomme un autre scénario, ou deux scénarios à comparer, ne se mesure pas dans ce lot.
        MesuresDUnScenario? mesures = lot.Trouver(seuil.Scenario);
        if (mesures == null) return NonMesure(seuil, RaisonScenarioNonJoue);

        if (BesoinDesPositions(grandeur) && mesures.Matchs.Any(m => !m.PositionsFournies))
            return NonMesure(seuil, RaisonSansPositions);

        double? valeur = Resumer(grandeur, mesures.Matchs);
        if (valeur == null) return NonMesure(seuil, RaisonRienADiviser);

        // Les bornes sont comprises. La comparaison se fait sur le nombre calculé, pas sur son arrondi affiché.
        bool vert = valeur.Value >= seuil.Minimum && valeur.Value <= seuil.Maximum;
        return new LigneDeVerdict(seuil, vert ? Verdict.Vert : Verdict.Rouge, valeur, grandeur.Decimales, "");
    }

    private static LigneDeVerdict NonMesure(LigneDeSeuil seuil, string raison) =>
        new(seuil, Verdict.NonMesure, null, 0, raison);

    private static bool BesoinDesPositions(Grandeur g)
    {
        foreach (Quantite q in Catalogue.Quantites)
            if (q.TireeDesPositions && (q.Nom == g.Quantite || q.Nom == g.Diviseuse)) return true;
        return false;
    }

    /// <summary>Résume un lot selon la façon déclarée par la grandeur. Rend « rien » si la division est impossible.</summary>
    public static double? Resumer(Grandeur grandeur, IReadOnlyList<MesuresDUnMatch> matchs)
    {
        if (matchs.Count == 0) return null;
        int rang = Catalogue.Rang(grandeur.Quantite);
        if (rang < 0) throw new InvalidOperationException($"La grandeur « {grandeur.Nom} » nomme une quantité inconnue : « {grandeur.Quantite} ».");

        Int128 total = 0, totalDesCarres = 0;
        foreach (MesuresDUnMatch m in matchs)
        {
            Int128 x = m.Quantites[rang];
            total += x;
            totalDesCarres += x * x;
        }
        Int128 n = matchs.Count;

        switch (grandeur.Facon)
        {
            case FaconDeResumer.TotalParMatch:
                return (double)total / (double)n / grandeur.Diviseur;

            case FaconDeResumer.RapportDeDeuxTotaux:
            {
                int rangDuBas = grandeur.Diviseuse == null ? -1 : Catalogue.Rang(grandeur.Diviseuse);
                if (rangDuBas < 0) throw new InvalidOperationException($"La grandeur « {grandeur.Nom} » est un rapport, mais sa seconde quantité est inconnue.");
                Int128 totalDuBas = 0;
                foreach (MesuresDUnMatch m in matchs) totalDuBas += m.Quantites[rangDuBas];
                if (totalDuBas == 0) return null;
                return (double)total / (double)totalDuBas / grandeur.Diviseur;
            }

            case FaconDeResumer.EcartTypiqueEntreMatchs:
            {
                // Écart typique de la série entière (on divise par le nombre de matchs) :
                // racine de (n × somme des carrés − carré de la somme), divisée par n. Le terme sous la racine est exact.
                Int128 sousLaRacine = n * totalDesCarres - total * total;
                if (sousLaRacine < 0) sousLaRacine = 0;
                return Math.Sqrt((double)sousLaRacine) / (double)n / grandeur.Diviseur;
            }

            default:
                throw new InvalidOperationException("Façon de résumer inconnue.");
        }
    }

    /// <summary>Le total des anomalies techniques du lot, tous scénarios confondus. Attendu : zéro.</summary>
    public static long AnomaliesTechniques(ResultatDuLot lot)
    {
        int rang = Catalogue.Rang(Catalogue.AnomaliesTechniques);
        long total = 0;
        foreach (MesuresDUnScenario s in lot.Scenarios)
            foreach (MesuresDUnMatch m in s.Matchs) total += m.Quantites[rang];
        return total;
    }
}

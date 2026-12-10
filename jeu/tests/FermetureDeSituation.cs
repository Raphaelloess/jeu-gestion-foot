using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests;

/// <summary>
/// La fin d'une situation (spécification, Conventions communes) : au dernier pas de sa durée, elle se
/// ferme comme une période. Depuis la reprise du 2026-12-10, tout journal de situation finit donc par
/// « ballon_mort » (issue « fin_de_periode », sauf ballon déjà mort ou absent) puis « fin_de_periode ».
///
/// Les tests dont le sujet est AUTRE CHOSE que cette fermeture passent par ici : l'aide vérifie que la
/// fermeture est bien là, une seule fois, puis rend les événements du jeu sans elle. Les tests de la
/// fermeture elle-même (TestsDeLaFinDeSituation) lisent le journal brut.
/// </summary>
public static class FermetureDeSituation
{
    public const string FinDePeriode = "fin_de_periode";

    /// <summary>
    /// Les événements du journal sans les lignes de fermeture du dernier pas. Échoue si le journal n'a pas
    /// exactement une ligne « fin_de_periode » (celle de la fermeture, ou celle de R4 quand le jeu effectif
    /// a fini la période avant).
    /// </summary>
    public static Evenement[] EvenementsAvant(IEnumerable<LigneDuJournal> lignes)
    {
        LigneDuJournal[] toutes = lignes.ToArray();
        long dernierPas = toutes.OfType<Fin>().Single().Pas;
        Evenement[] evenements = toutes.OfType<Evenement>().ToArray();
        Evenement fin = Assert.Single(evenements, e => e.Genre == FinDePeriode);
        Assert.Equal("periode_1", fin.Issue);
        if (fin.Pas != dernierPas) return evenements;
        return evenements.Where(e => !(e.Pas == dernierPas && EstDeLaFermeture(e))).ToArray();
    }

    /// <summary>Vrai pour « fin_de_periode » et pour le « ballon_mort » qui la précède (issue « fin_de_periode »).</summary>
    public static bool EstDeLaFermeture(Evenement e) =>
        e.Genre == FinDePeriode || (e.Genre == "ballon_mort" && e.Issue == FinDePeriode);
}

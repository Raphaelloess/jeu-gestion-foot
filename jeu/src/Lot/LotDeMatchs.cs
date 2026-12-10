using System.Runtime.ExceptionServices;
using Jeu.Match.Contrat;
using Jeu.Mesures;

namespace Jeu.Lot;

/// <summary>
/// Un scénario tel que le lot le joue : son nom, de quoi fabriquer un moteur neuf pour chaque match,
/// et de quoi fabriquer l'entrée du match d'une graine. Le lot ne connaît aucun moteur par son nom :
/// il passe par la porte unique du contrat.
/// </summary>
public sealed record ScenarioDuLot(string Nom, Func<IMoteurDeMatch> NouveauMoteur, Func<long, EntreeDuMatch> EntreePourLaGraine);

/// <summary>Les mesures de chaque match d'un scénario, rangées dans l'ordre des graines.</summary>
public sealed record MesuresDUnScenario(string Scenario, IReadOnlyList<MesuresDUnMatch> Matchs);

/// <summary>
/// Ce qu'un lot a produit : pour chaque scénario joué, les mesures de chaque match. On garde le
/// détail par match, pas seulement les totaux : c'est ce détail qui se découpera plus tard en paquets.
/// Aujourd'hui la commande ne joue qu'un scénario ; la liste est là pour qu'en jouer plusieurs sur
/// les mêmes graines soit un ajout.
/// </summary>
public sealed record ResultatDuLot(long PremiereGraine, int NombreDeMatchs, IReadOnlyList<MesuresDUnScenario> Scenarios)
{
    public long DerniereGraine => PremiereGraine + NombreDeMatchs - 1;

    public MesuresDUnScenario? Trouver(string scenario)
    {
        foreach (MesuresDUnScenario s in Scenarios)
            if (string.Equals(s.Scenario, scenario, StringComparison.Ordinal)) return s;
        return null;
    }
}

public static class LotDeMatchs
{
    /// <summary>
    /// La brique du lot : un scénario, des graines → les mesures par match.
    /// Plusieurs matchs se jouent en même temps, mais chaque match est seul sur son fil, avec son
    /// propre moteur, et son résultat est rangé à la place de sa graine : le résultat est le même
    /// avec un fil ou plusieurs. Aucun journal n'est écrit ni gardé : chaque ligne est mesurée puis oubliée.
    /// « unMatchFini » reçoit le nombre de matchs finis ; il est appelé un match à la fois.
    /// </summary>
    public static MesuresDUnScenario JouerLesGraines(ScenarioDuLot scenario, long premiereGraine, int nombre, int fils,
        Action<int>? unMatchFini = null)
    {
        if (nombre < 1) throw new ArgumentOutOfRangeException(nameof(nombre), "Un lot joue au moins un match.");
        if (fils < 1) throw new ArgumentOutOfRangeException(nameof(fils), "Il faut au moins un fil.");

        var resultats = new MesuresDUnMatch[nombre];
        var verrou = new object();
        int finis = 0;
        try
        {
            Parallel.For(0, nombre, new ParallelOptions { MaxDegreeOfParallelism = fils }, i =>
            {
                long graine = premiereGraine + i;
                IMoteurDeMatch moteur = scenario.NouveauMoteur();
                EntreeDuMatch entree = scenario.EntreePourLaGraine(graine);
                resultats[i] = CalculDesMesures.Mesurer(LignesSeules(JournalDuMatch.Jouer(moteur, entree)));
                lock (verrou)
                {
                    finis++;
                    unMatchFini?.Invoke(finis);
                }
            });
        }
        catch (AggregateException e) when (e.InnerExceptions.Count > 0)
        {
            // L'appelant doit voir l'erreur d'origine (un réglage refusé, par exemple), pas son emballage.
            ExceptionDispatchInfo.Capture(e.InnerExceptions[0]).Throw();
        }
        return new MesuresDUnScenario(scenario.Nom, resultats);
    }

    private static IEnumerable<LigneDuJournal> LignesSeules(IEnumerable<LigneEcrite> journal)
    {
        foreach (LigneEcrite l in journal) yield return l.Ligne;
    }

    /// <summary>
    /// Les nombres de matchs finis pour lesquels on affiche l'avancement : à chaque dixième du lot.
    /// La liste ne dépend que de la taille du lot, jamais de la vitesse de la machine.
    /// </summary>
    public static IReadOnlyList<int> JalonsDAvancement(int nombre)
    {
        var jalons = new List<int>();
        for (int k = 1; k <= 10; k++)
        {
            int jalon = (int)(((long)nombre * k + 9) / 10);
            if (jalon >= 1 && (jalons.Count == 0 || jalons[^1] != jalon)) jalons.Add(jalon);
        }
        return jalons;
    }
}

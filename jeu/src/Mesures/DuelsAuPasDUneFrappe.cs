using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// R114 (2026-12-15), compteur à relire après le code : « duels au sol au pas d'une frappe du même porteur ». Un duel au
/// sol (ligne « duel », sorte « sol ») dont le porteur a, au même pas, une ligne de frappe (« passe », « centre »,
/// « degagement », « tir », datées du pas de la frappe). Depuis R114, ce nombre vaut 0 sur toute graine : c'est un test
/// de logique, pas un chiffre visé. Un duel résolu un pas avant la frappe (le porteur a éliminé le défenseur, puis passe)
/// est voulu et n'est pas compté ici. Tout vient du journal ; l'ordre des lignes n'importe pas (les frappes sont écrites
/// à leur fin, avec le pas de leur départ).
/// </summary>
public sealed class DuelsAuPasDUneFrappe
{
    private static readonly string[] GenresDeFrappe = { "passe", "centre", "degagement", "tir" };

    // Équipe : 0 pour A, 1 pour B (un ensemble trié, jamais un ensemble haché : règle des interdits du dépôt).
    private readonly SortedSet<(long Pas, int Equipe, int Numero)> _frappes = new();
    private readonly List<(long Pas, int Equipe, int Numero)> _duels = new();

    private static int Rang(string equipe) => equipe == Evenement.EquipeA ? 0 : 1;

    /// <summary>Lit une ligne du journal (les autres que les événements sont ignorées).</summary>
    public void Lire(LigneDuJournal ligne)
    {
        if (ligne is not Evenement ev || ev.Equipe is not string equipe || ev.Joueur is not int joueur) return;
        if (Array.IndexOf(GenresDeFrappe, ev.Genre) >= 0)
        {
            _frappes.Add((ev.Pas, Rang(equipe), joueur));
        }
        else if (ev.Genre == "duel" && ev.ChampPropre("sorte")?.EnTexte() == "sol"
            && ev.ChampPropre("porteur") is { Sorte: SorteDeValeur.Entier } p)
        {
            int porteur = (int)p.EnEntier();
            // La ligne « duel » porte l'équipe du vainqueur (R81) : le défenseur si l'issue est « ballon_gagne », le porteur sinon.
            int equipeDuPorteur = ev.Issue != "ballon_gagne" ? Rang(equipe) : 1 - Rang(equipe);
            _duels.Add((ev.Pas, equipeDuPorteur, porteur));
        }
    }

    /// <summary>Le nombre de duels au sol dont le porteur frappe au même pas.</summary>
    public int AuPasDUneFrappe => _duels.Count(d => _frappes.Contains(d));

    /// <summary>Le nombre de duels au sol lus.</summary>
    public int Duels => _duels.Count;

    /// <summary>Compte sur un journal entier.</summary>
    public static DuelsAuPasDUneFrappe Compter(IEnumerable<LigneDuJournal> lignes)
    {
        var c = new DuelsAuPasDUneFrappe();
        foreach (LigneDuJournal l in lignes) c.Lire(l);
        return c;
    }
}

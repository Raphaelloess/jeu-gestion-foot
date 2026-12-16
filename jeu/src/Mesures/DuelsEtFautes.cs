using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Étape 2.5b : le lot compte les fautes, les coups francs, les duels au sol et les tacles, les duels aériens et les têtes.
/// Tout vient des lignes « faute », « duel », « tete » et « remise_en_jeu » du journal. Ce sont des SIGNAUX à lire à côté
/// des repères réels (recherche/statistiques/03), jamais des cibles ni des seuils : ce module ne change rien au match.
/// Il ne connaît que le journal, pas le moteur qui l'a écrit.
/// </summary>
public static class DuelsEtFautes
{
    /// <summary>Ce que contiennent les lignes du journal (spécification, « Sortie : les événements du journal »).</summary>
    public const string GenreFaute = "faute", GenreDuel = "duel", GenreTete = "tete", GenreRemise = "remise_en_jeu";

    /// <summary>Compte, dans le tableau des quantités du match, ce que dit un événement. Un événement sans rapport n'ajoute rien.</summary>
    public static void Lire(Evenement ev, char equipe, long[] q)
    {
        void Plus(string nom) => q[Catalogue.Rang(nom)]++;
        switch (ev.Genre)
        {
            case GenreFaute:
                // « equipe » est celle du fautif.
                if (equipe == 'A') Plus(Catalogue.FautesA);
                else if (equipe == 'B') Plus(Catalogue.FautesB);
                break;
            case GenreRemise:
                // Un coup franc tiré : la remise en jeu de sorte « coup_franc », « equipe » est celle du tireur.
                if (ev.ChampPropre("sorte")?.EnTexte() == "coup_franc")
                {
                    if (equipe == 'A') Plus(Catalogue.CoupsFrancsA);
                    else if (equipe == 'B') Plus(Catalogue.CoupsFrancsB);
                }
                break;
            case GenreDuel:
                string? sorte = ev.ChampPropre("sorte")?.EnTexte();
                if (sorte == "aerien")
                {
                    // « joueur » et « equipe » sont ceux du vainqueur : le perdant de A est le vainqueur de B.
                    if (equipe == 'A') Plus(Catalogue.DuelsAeriensGagnesA);
                    else if (equipe == 'B') Plus(Catalogue.DuelsAeriensGagnesB);
                }
                else if (sorte == "sol")
                {
                    Plus(Catalogue.DuelsSol);
                    string? issue = ev.Issue;
                    string? declencheur = ev.ChampPropre("declencheur")?.EnTexte();
                    // Un duel de déclencheur « dribble » seul n'est pas un tacle : le défenseur n'a pas tenté de tacler.
                    bool tacle = declencheur == "tacle" || declencheur == "tacle_et_dribble";
                    if (issue == "ballon_gagne") { Plus(Catalogue.DuelsSolGagnesParLeDefenseur); if (tacle) Plus(Catalogue.TaclesGagnes); }
                    else if (issue == "defenseur_elimine") { Plus(Catalogue.DuelsSolGagnesParLePorteur); if (tacle) Plus(Catalogue.TaclesPerdus); }
                    else if (issue == "faute") { Plus(Catalogue.DuelsSolFautes); if (tacle) { Plus(Catalogue.TaclesPerdus); Plus(Catalogue.TaclesFautes); } }
                }
                break;
            case GenreTete:
                Plus(Catalogue.Tetes);
                if (ev.ChampPropre("duel")?.EnTexte() == "non") Plus(Catalogue.TetesSansDuel);
                if (ev.Issue == "degagement") Plus(Catalogue.TetesDegagements);
                break;
        }
    }
}

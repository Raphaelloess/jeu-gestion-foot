using Jeu.Match.Agents.Decision;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Tâche 2.3c, R47 : l'option dribble du porteur, évaluée dans l'ordre de R32 (entre les conduites et le dégagement).
/// Nombres attendus : spécification, « Mise en place détaillée des situations », S33, et calculs/defense-sortie.txt (S33).
/// </summary>
public partial class TestsDuPorteur
{
    [Fact(DisplayName = "R47, S33 : A7 (dribble 80, curseur dribble au cran 5) face à B4 figé (tacle 30) à 1,5 m : option dribble vers X = B4, D = (60,5 ; 0), p = 0,75, note 0,0641 ; conduite de côté −0,0064, temporisation −0,0098, conduite vers le but −0,0286 : la plus haute est le dribble")]
    public void R47_S33_LesNotes()
    {
        IReadOnlyList<NoteDOption> notes = Poser("s33").Notes("A", 7);
        NoteDOption dribble = Option(notes, DecisionDesJoueurs.OptionDribble, 4);
        Assert.Equal((60.5, 0.0), (Math.Round(dribble.U, 6), Math.Round(dribble.V, 6)));
        Assert.Equal(0.75, dribble.Reussite, 9);
        Note(0.0641, notes, DecisionDesJoueurs.OptionDribble, 4);
        Note(-0.0064, notes, DecisionDesJoueurs.OptionConduiteDroite);
        Note(-0.0064, notes, DecisionDesJoueurs.OptionConduiteGauche);
        Note(-0.0098, notes, DecisionDesJoueurs.OptionTemporisation);
        Note(-0.0286, notes, DecisionDesJoueurs.OptionConduiteBut);
        Assert.Equal(dribble, notes.MaxBy(n => n.Note));
        // R32 : le dribble vient après les conduites et avant le dégagement (ici absent) ; la temporisation reste la dernière.
        string[] ordre = notes.Select(n => n.Option).ToArray();
        Assert.True(Array.IndexOf(ordre, DecisionDesJoueurs.OptionDribble) > Array.LastIndexOf(ordre, DecisionDesJoueurs.OptionConduiteGauche));
        Assert.Equal(DecisionDesJoueurs.OptionTemporisation, ordre[^1]);
    }

    [Fact(DisplayName = "R47, curseur « dribble » (rôles relance et attaque placée) : le bonus s(cran) × dribble.bonus_role change la note du dribble, et elle seule, de 0,01 par cran double : cran 5 0,0641, cran 3 0,0541, cran 1 0,0441 ; à graine égale, le curseur change le comportement")]
    public void R47_CurseurDribble()
    {
        double Dribble(long cran) => Option(Poser("s33", tactiqueA: t =>
            Changer(Changer(t, Valeur.De(cran), "roles", "7", "attaque_placee", "dribble"), Valeur.De(cran), "roles", "7", "relance", "dribble")).Notes("A", 7),
            DecisionDesJoueurs.OptionDribble, 4).Note;
        Assert.Equal(0.0641, Dribble(5), 3);
        Assert.Equal(0.0541, Dribble(3), 3);
        Assert.Equal(0.0441, Dribble(1), 3);
        Assert.Equal(0.02, Dribble(5) - Dribble(1), 9);
    }

    [Theory(DisplayName = "R47 : pas d'option dribble si l'adversaire est à dribble.distance (2 m) ou plus (borne exclue), derrière le porteur (plus de 90 degrés de la direction du but : à 92 degrés non, à 88 oui, à 90 pile oui, borne comprise) ; à 1,99 m devant, l'option existe")]
    [InlineData("[57, 0]", "fige", false, "à 2 m exactement")]
    [InlineData("[56.99, 0]", "fige", true, "à 1,99 m")]
    [InlineData("[53.5, 0]", "fige", false, "derrière")]
    [InlineData("[55.05, 1.5]", "fige", true, "de côté, à 88 degrés")]
    [InlineData("[54.95, 1.5]", "fige", false, "de côté, à 92 degrés")]
    [InlineData("[55, 1.5]", "fige", true, "de côté, à 90 degrés pile : la borne « au plus » est comprise malgré l'arrondi du cosinus")]
    public void R47_QuiPeutEtreDribble(string position, string statut, bool option, string cas)
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[55, 0]", "{ \"dribble\": 80 }"), Joueur("B", 4, statut, position));
        IReadOnlyList<NoteDOption> notes = Poser("essai", racine).Notes("A", 7);
        Assert.True(option == notes.Any(n => n.Option == DecisionDesJoueurs.OptionDribble), cas);
    }

    [Fact(DisplayName = "R47 : le gardien adverse ne se dribble pas (« adversaire de champ ») : B1 à 1,5 m devant le porteur, aucune option dribble")]
    public void R47_PasLeGardien()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[95, 0]", "{ \"dribble\": 80 }"), Joueur("B", 1, "fige", "[96.5, 0]"));
        Assert.DoesNotContain(Poser("essai", racine).Notes("A", 7), n => n.Option == DecisionDesJoueurs.OptionDribble);
    }
}

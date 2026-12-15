using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 2.4, première moitié : le jeu de tête (spécification des étapes 1 et 2, « Jeu de tête », R108 à R111, et la
/// relecture technique du 13). R108 : le point de tête ; R109 : la tête sans duel ; R110 et R111 : le dégagement de la
/// tête dans la zone de danger, sinon la remise. R112 (la couverture) revient à tech-moteur-ia : elle n'est pas codée ici.
/// Les nombres attendus viennent du programme specs/moteur-de-match/calculs/compensation_tete_tir.py (sortie lancée le
/// 2026-12-15), jamais relevés sur le moteur ; là où le moteur s'en écarte, le test le dit.
/// Positions : repère de A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v (centimètres).
/// </summary>
public class TestsDuJeuDeTete
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    internal static MoteurAgents Moteur(bool sansDuel = false, bool sansPoint = false, bool sansTete = false, bool sansDegagement = false,
        Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? espion = null) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, espion)
        {
            SansDuelAerien = sansDuel, SansPointDeTete = sansPoint, SansTeteSansDuel = sansTete, SansDegagementDeLaTete = sansDegagement,
        };

    private static MoteurAgents ToutEteint() => Moteur(true, true, true, true);

    internal sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Evenement[] Evenements => Lignes.OfType<Evenement>().ToArray();
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Tetes => Evenements.Where(e => e.Genre == "tete").ToArray();
        public Evenement[] DuelsAeriens => Evenements.Where(e => e.Genre == "duel" && Texte(e, "sorte") == "aerien").ToArray();
    }

    internal static Partie Jouer(string situation, long graine = 1, MoteurAgents? moteur = null, bool sansDuel = false, bool sansPoint = false,
        bool sansTete = false, bool sansDegagement = false)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        MoteurAgents m = moteur ?? Moteur(sansDuel, sansPoint, sansTete, sansDegagement, p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos);
    }

    internal static string? Texte(Evenement e, string champ) => e.ChampPropre(champ)?.EnTexte();

    private static Valeur References(string fichier) => Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", fichier)));

    // ------------------------------------------------------------------ les interrupteurs

    [Fact(DisplayName = "Jeu de tête, interrupteurs (hors du fichier de réglages), situations : les quatre éteints (SansDuelAerien, SansPointDeTete, SansTeteSansDuel, SansDegagementDeLaTete), les 128 situations d'avant la tâche retrouvent leur empreinte (tests/references/empreintes-avant-jeu-aerien.json, relevées avant le code, graine 1) ; le jeu ne règle jamais les interrupteurs")]
    public void Interrupteurs_Situations()
    {
        var defaut = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(defaut.SansDuelAerien || defaut.SansPointDeTete || defaut.SansTeteSansDuel || defaut.SansDegagementDeLaTete);
        Valeur situations = References("empreintes-avant-jeu-aerien.json").Chercher("situations")!;
        Assert.Equal(128, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            string obtenue = Jouer(c.Nom, moteur: ToutEteint()).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec le jeu de tête éteint : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Jeu de tête, interrupteurs, matchs : les quatre éteints, les graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (b318.a678.e3f9 pour la 42, 8708.c627.e00f pour la 18) ; allumés, une autre empreinte")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void Interrupteurs_Matchs(long graine)
    {
        string g = graine.ToString(Invariant);
        string avant = References("empreintes-avant-jeu-aerien.json").Chercher("graines")!.Chercher(g)!.EnTexte();
        if (graine == 42) Assert.Equal("b318.a678.e3f9", avant);
        if (graine == 18) Assert.Equal("8708.c627.e00f", avant);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(avant, ((Fin)JournalDuMatch.Jouer(ToutEteint(), entree).Last().Ligne).Empreinte);
        Assert.NotEqual(avant, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }
}

using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 2.2h (spécification, sous R57, « Le receveur visé n'attend pas »). Comportement réel reproduit : le receveur
/// désigné sait que la passe est pour lui et vient au ballon (recherche/tactique/02-comportements-defensifs.md, repère
/// « le receveur vient au ballon »). La règle : la réaction de R57 ne s'applique pas au partenaire visé, pour cette
/// passe ; il peut changer de cible dès le pas qui suit la frappe (P0 + 1). Tous les autres joueurs, partenaires
/// compris, gardent la réaction de la tâche 2.2e (7 pas à 50 d'anticipation). R58 (jamais surpris) et R59 (manque de
/// préparation nul) l'exemptaient déjà : leurs tests sont R58_JoueurSurpris_S23 et R59 [2].
/// Ce sont des tests de SENS : aucun ne porte sur un nombre de passes coupées ou perdues.
/// </summary>
public partial class TestsDuBallonJoue
{
    private static MoteurAgents MoteurAuViseDAvant() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };

    [Fact(DisplayName = "R57, le receveur visé n'attend pas (tâche 2.2h), passe au sol : A6 passe au pas 1 (P0) vers A10, à 35 m ; A10 a le motif reception dès le pas 2 (P0 + 1) et a quitté sa place à ce pas ; l'adversaire B4 de la même scène garde sa réaction : premier motif interception au pas 8 (P0 + 7). Avec le visé d'avant la tâche, A10 n'a le motif reception qu'au pas 8")]
    public void R57_LeReceveurViseNAttendPas_PasseAuSol()
    {
        List<LigneDuJournal> lignes = JouerEnRestant(PasseLongueAvecUnAdversaire(50));
        Assert.Equal(1L, lignes.OfType<Evenement>().First(e => e.Genre == "passe").Pas);
        Trame[] t = Trames(lignes);
        Assert.NotEqual("\"reception\"", Motif(t[1], "A", 10));
        Assert.Equal(2L, PremierPasAvecLeMotif(lignes, "A", 10, "reception"));
        Assert.Equal(J(t[0], "A", 10).Position, J(t[1], "A", 10).Position);
        // Il vient au ballon : au pas 2 il s'est rapproché du passeur (x plus petit dans le repère du journal).
        Assert.True(J(t[2], "A", 10).Position.X < J(t[1], "A", 10).Position.X, "A10 n'a pas bougé vers le ballon au pas 2");
        // Les autres gardent leur réaction.
        Assert.Equal(8L, PremierPasAvecLeMotif(lignes, "B", 4, "interception"));
        for (int pas = 1; pas <= 7; pas++) Assert.Equal(J(t[0], "B", 4).Position, J(t[pas], "B", 4).Position);
        // Contre-épreuve : la règle d'avant.
        Assert.Equal(8L, PremierPasAvecLeMotif(JouerEnRestant(PasseLongueAvecUnAdversaire(50), MoteurAuViseDAvant()), "A", 10, "reception"));
    }

    [Fact(DisplayName = "R57, le receveur visé n'attend pas (tâche 2.2h), S11 du dépôt : A7 passe au pas 2 (P0) ; A10, visé, a le motif reception au pas 3 (P0 + 1) ; avec le visé d'avant, au pas 9 (P0 + 7)")]
    public void R57_LeReceveurViseNAttendPas_S11()
    {
        var lignes = Jouer(Depot.Racine, "s11");
        Evenement passe = lignes.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal((2L, "10"), (passe.Pas, Champ(passe, "vise")));
        Assert.Equal(3L, PremierPasAvecLeMotif(lignes, "A", 10, "reception"));
        Assert.Equal(9L, PremierPasAvecLeMotif(Jouer(Depot.Racine, "s11", viseDAvant: true), "A", 10, "reception"));
    }

    /// <summary>
    /// A7 en (40 ; 0) fait une passe lobée sans erreur vers le point (70 ; 0) ; A9, en (74 ; 3), en est le partenaire le plus
    /// proche. « partenaire » : « 9 » (A9 est visé) ou « null » (personne n'est visé : R57 envoie alors au point de chute le
    /// partenaire au plus petit temps d'accès, A9 encore, mais il n'est pas « le visé »).
    /// </summary>
    private static string PasseLobeeVersA9(string partenaire) => Essai("\"A\"", Tenu("A", 7), 30,
        Joueur("A", 7, "force_puis_fige", "[40, 0]", geste: Passe("[70, 0]", partenaire, "lobee"), attributs: Cinquante),
        Joueur("A", 9, "libre", "[74, 3]", attributs: Cinquante));

    [Fact(DisplayName = "R57, le receveur visé n'attend pas (tâche 2.2h), un partenaire non visé attend : même passe lobée de A7 au pas 1, vers le même point. A9 visé : motif reception au pas 2 (P0 + 1). Personne de visé : A9, partenaire au plus petit temps d'accès, n'a le motif reception qu'au pas 8 (P0 + 7) et ne bouge pas avant")]
    public void R57_UnPartenaireNonViseAttendSaReaction()
    {
        List<LigneDuJournal> vise = JouerEnRestant(PasseLobeeVersA9("9"));
        Evenement passeVisee = vise.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal((1L, "9", "\"lobee\""), (passeVisee.Pas, Champ(passeVisee, "vise"), Champ(passeVisee, "trajectoire")));
        Assert.Equal(2L, PremierPasAvecLeMotif(vise, "A", 9, "reception"));

        List<LigneDuJournal> sansVise = JouerEnRestant(PasseLobeeVersA9("null"));
        Evenement passe = sansVise.OfType<Evenement>().First(e => e.Genre == "passe");
        Assert.Equal((1L, "null"), (passe.Pas, Champ(passe, "vise")));
        Assert.Equal(8L, PremierPasAvecLeMotif(sansVise, "A", 9, "reception"));
        Trame[] t = Trames(sansVise);
        for (int pas = 1; pas <= 7; pas++) Assert.Equal(J(t[0], "A", 9).Position, J(t[pas], "A", 9).Position);
    }

    [Fact(DisplayName = "R57, le receveur visé n'attend pas (tâche 2.2h), « pour cette passe » seulement : S23, A10 visé rate son contrôle au pas 4 ; la passe est close, le ballon raté est une nouvelle trajectoire : A10 attend sa réaction comme tout le monde et n'a le motif ballon_libre qu'au pas 11 (4 + 7)")]
    public void R57_LeViseRetrouveSaReactionApresLaPasse()
    {
        Trame[] t = Trames(Jouer(Depot.Racine, "s23"));
        Assert.Equal("\"reception\"", Motif(t[2], "A", 10));
        for (int pas = 5; pas <= 10; pas++) Assert.NotEqual("\"ballon_libre\"", Motif(t[pas], "A", 10));
        Assert.Equal("\"ballon_libre\"", Motif(t[11], "A", 10));
    }

    // ------------------------------------------------------------------ non-régression : rien d'autre que l'attente du visé n'a changé

    private static Valeur ReferencesAvantLeReceveur() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-receveur.json")));

    /// <summary>
    /// Les données du dépôt, avec le carré jaune 4 de S47 remis à sa place d'avant la tâche (59,5 ; 0) : la tâche 2.2h l'a
    /// déplacé en (57,83 ; 0) pour qu'il reste à 1 m du receveur, qui vient maintenant plus tôt au ballon.
    /// </summary>
    private static readonly Lazy<string> DonneesAvantLeReceveur = new(() =>
    {
        string racine = Depot.AvecLaS12DAvantLePasseur(Depot.CopieDesDonnees());
        Depot.Remplacer(racine, "donnees/situations/s47.json", "        57.83,", "        59.5,");
        return racine;
    });

    [Fact(DisplayName = "Tâche 2.2h, non-régression : avec le receveur visé à l'ancienne (MoteurAgents.ReceveurViseALAncienne, hors du fichier de réglages) et le carré jaune 4 de S47 à sa place d'avant, les 70 situations retrouvent l'empreinte d'avant la tâche (tests/references/empreintes-avant-receveur.json) : rien d'autre que l'attente du visé n'a changé")]
    public void ReceveurVise_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(DonneesAvantLeReceveur.Value);
        Valeur situations = ReferencesAvantLeReceveur().Chercher("situations")!;
        Assert.Equal(70, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurAuViseDAvant(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées avec le visé d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Tâche 2.2h, non-régression : avec le receveur visé à l'ancienne, les matchs des graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant la tâche (bd6c.7c62.ec9c pour la graine 42, 64f1.6a65.7aeb pour la 18)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void ReceveurVise_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLeReceveur().Chercher("graines")!.Chercher(graine.ToString(System.Globalization.CultureInfo.InvariantCulture))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurAuViseDAvant(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Tâche 2.2h : le moteur du jeu ne joue jamais le visé d'avant : MoteurAgents.ReceveurViseALAncienne et PhysiqueDuPas.ViseAttendALAncienne sont faux tant qu'un test ne les règle pas")]
    public void ReceveurVise_LInterrupteurEstEteintParDefaut()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).ReceveurViseALAncienne);
        Assert.False(PhysiqueDuDepot().ViseAttendALAncienne);
    }
}

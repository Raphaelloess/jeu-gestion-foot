using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Tâche 2.2a1 (plan technique, détail de 2.2a, point 6) : la Décision calcule la désignation, la boucle
/// l'écrit. Les annonces sont fournies ici par le test (« designationsDEssai »), à la place de celles de la
/// vraie Décision : on regarde le chemin. L'annonce arrive dans l'état, la photo du pas suivant la montre,
/// « plus de désignation » l'efface, l'ouverture d'une période l'efface, une désignation incohérente est
/// refusée. Depuis la tâche 2.2a2, la vraie Décision relit la désignation de l'état et lui obéit : une
/// désignation posée par le test fait sortir le défenseur qu'elle nomme (tests/Match.Agents.Decision/TestsDuDefenseurDesigne.cs
/// pour les règles R75 et R76 elles-mêmes).
/// </summary>
public class TestsDeLaDesignationEcrite
{
    private static MoteurAgents Moteur(Func<PhotoDeLInstant, IReadOnlyList<AnnonceDeDesignation>>? essai = null) =>
        new(Moteurs.ReglagesTactiquesNonLus, null, essai);

    private static readonly AnnonceDeDesignation[] Rien = Array.Empty<AnnonceDeDesignation>();

    private static EntreeDuMatch Situation(string nom, long graine = 1)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        return CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(nom), graine);
    }

    private static string Empreinte(MoteurAgents moteur, EntreeDuMatch entree) =>
        ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte;

    private static JoueurSurLeTerrain UnJoueur(string equipe, int numero) => new()
    {
        Equipe = equipe, Numero = numero, Emplacement = numero, EstGardien = numero == 1,
        Qualites = Valeur.ObjetVide, Ecarts = Valeur.ObjetVide,
    };

    private static EtatDuMatch UnEtat() =>
        new(105.0, 68.0, new[] { UnJoueur("A", 4), UnJoueur("A", 5), UnJoueur("B", 7), UnJoueur("B", 9) },
            new BallonSurLeTerrain { Etat = BallonSurLeTerrain.Libre }, null);

    // ------------------------------------------------------------------ dans la boucle d'une situation

    [Fact(DisplayName = "R75 (2.2a1, 2.2a2) : la boucle écrit l'annonce de désignation dans l'état ; la photo du pas suivant la montre, gardée jusqu'à « plus de désignation » ; la Décision lui obéit : A5 cadre aux pas 2 à 4, plus ensuite")]
    public void R75_LaBoucleEcritLaDesignation()
    {
        // s05-hauteur-1 : onze joueurs de A qui se placent (le placement joue, Preparer est appelé), B7 porteur figé.
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        IReadOnlyList<AnnonceDeDesignation> Essai(PhotoDeLInstant photo)
        {
            photos[photo.Pas] = photo;
            long joue = photo.Pas + 1;
            if (joue == 1) return new[] { new AnnonceDeDesignation("A", new DesignationVue(1, 7, 5, DesignationDuDefenseur.Cadrage, null)) };
            if (joue == 4) return new[] { new AnnonceDeDesignation("A", null) };
            return Rien;
        }
        EntreeDuMatch entree = Situation("s05-hauteur-1");
        string avecEssai = Empreinte(Moteur(Essai), entree);

        var attendue = new DesignationVue(1, 7, 5, DesignationDuDefenseur.Cadrage, null);
        // La photo du pas 1 est prise avant l'écriture ; celles des pas 2 à 4 (états de fin des pas 1 à 3) la portent.
        Assert.Null(photos[0].DesignationDeA);
        Assert.Equal(attendue, photos[1].DesignationDeA);
        Assert.Equal(attendue, photos[2].DesignationDeA);
        Assert.Equal(attendue, photos[3].DesignationDeA);
        // « Plus de désignation » au pas 4 : la photo du pas 5 n'en a plus, ni aucune autre ensuite.
        Assert.All(photos.Where(p => p.Key >= 4), p => Assert.Null(p.Value.DesignationDeA));
        // L'autre équipe n'a rien reçu.
        Assert.All(photos.Values, p => Assert.Null(p.DesignationDeB));
        // Une seule mémoire, l'état : la Décision relit la désignation posée par le test et la suit (2.2a2).
        // Au pas 1, elle décide avec la sienne (personne : B7 est hors du rayon de 4 m de tous) ; aux pas 2 à 4,
        // A5 cadre ; au pas 5, la photo n'a plus de désignation.
        Trame[] t = JournalDuMatch.Jouer(Moteur(Essai), entree).Select(l => l.Ligne).OfType<Trame>().ToArray();
        string MotifDeA5(int pas) => t[pas].JoueursA.Single(j => j.Numero == 5).ChampsAjoutes[0].Valeur.EnJson();
        Assert.Equal("\"placement\"", MotifDeA5(1));
        foreach (int pas in new[] { 2, 3, 4 }) Assert.Equal("\"cadrage\"", MotifDeA5(pas));
        Assert.Equal("\"placement\"", MotifDeA5(5));
        Assert.NotEqual(Empreinte(Moteur(), entree), avecEssai);
    }

    [Fact(DisplayName = "R75 (2.2a1) : une désignation qui ne retient personne est écrite comme les autres, sans défenseur ni option")]
    public void R75_DesignationSansDefenseur()
    {
        EtatDuMatch etat = UnEtat();
        MoteurAgents.EcrireLesDesignations(etat, new[] { new AnnonceDeDesignation("B", new DesignationVue(12, 4, null, null, null)) });
        DesignationDuDefenseur d = etat.DesignationDeB!;
        Assert.Equal(12L, d.Pas);
        Assert.Same(etat.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4), d.PorteurVu);
        Assert.Null(d.Defenseur);
        Assert.Null(d.Option);
        Assert.Null(d.PartenaireX);
        Assert.Null(etat.DesignationDeA);
        // La photo la montre telle quelle.
        Assert.Equal(new DesignationVue(12, 4, null, null, null), etat.Photographier().DesignationDeB);
    }

    [Fact(DisplayName = "R75 (2.2a1) : deux annonces au même pas, une par équipe ; une coupe retrouve son partenaire X dans l'équipe du porteur ; « plus de désignation » efface")]
    public void R75_DeuxAnnoncesEtEffacement()
    {
        EtatDuMatch etat = UnEtat();
        MoteurAgents.EcrireLesDesignations(etat, new[]
        {
            new AnnonceDeDesignation("A", new DesignationVue(3, 7, 4, DesignationDuDefenseur.CoupeLigne, 9)),
            new AnnonceDeDesignation("B", new DesignationVue(3, 5, 9, DesignationDuDefenseur.Pressing, null)),
        });
        Assert.Same(etat.Joueurs.Single(j => j.Equipe == "B" && j.Numero == 9), etat.DesignationDeA!.PartenaireX);
        Assert.Same(etat.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4), etat.DesignationDeA.Defenseur);
        Assert.Equal(DesignationDuDefenseur.Pressing, etat.DesignationDeB!.Option);

        // Aucune annonce : rien ne bouge. « Plus de désignation » pour A : A seule est effacée.
        MoteurAgents.EcrireLesDesignations(etat, Rien);
        Assert.NotNull(etat.DesignationDeA);
        MoteurAgents.EcrireLesDesignations(etat, new[] { new AnnonceDeDesignation("A", null) });
        Assert.Null(etat.DesignationDeA);
        Assert.NotNull(etat.DesignationDeB);
    }

    [Fact(DisplayName = "R75 (2.2a1) : une désignation incohérente est refusée par DesignationDuDefenseur, et l'état garde l'ancienne")]
    public void R75_DesignationIncoherenteRefusee()
    {
        EtatDuMatch etat = UnEtat();
        var ancienne = new AnnonceDeDesignation("A", new DesignationVue(2, 7, 5, DesignationDuDefenseur.Cadrage, null));
        MoteurAgents.EcrireLesDesignations(etat, new[] { ancienne });

        // Un défenseur sans option, une option inconnue, une coupe sans X, un X avec un cadrage.
        foreach (DesignationVue v in new[]
        {
            new DesignationVue(3, 7, 5, null, null),
            new DesignationVue(3, 7, 5, "marquage", null),
            new DesignationVue(3, 7, 5, DesignationDuDefenseur.CoupeLigne, null),
            new DesignationVue(3, 7, 5, DesignationDuDefenseur.Cadrage, 9),
            new DesignationVue(3, 7, null, DesignationDuDefenseur.Pressing, null),
        })
        {
            Assert.Throws<ArgumentException>(() => MoteurAgents.EcrireLesDesignations(etat, new[] { new AnnonceDeDesignation("A", v) }));
            Assert.Equal(2L, etat.DesignationDeA!.Pas);
        }
        // Le partenaire X est le porteur lui-même : refusé par le constructeur aussi.
        Assert.Throws<ArgumentException>(() => MoteurAgents.EcrireLesDesignations(etat,
            new[] { new AnnonceDeDesignation("A", new DesignationVue(3, 7, 5, DesignationDuDefenseur.CoupeLigne, 7)) }));
        // Défauts de l'annonce elle-même : numéro absent, équipe inconnue, deux annonces pour la même équipe.
        Assert.Throws<ArgumentException>(() => MoteurAgents.EcrireLesDesignations(etat,
            new[] { new AnnonceDeDesignation("A", new DesignationVue(3, 8, 5, DesignationDuDefenseur.Cadrage, null)) }));
        Assert.Throws<ArgumentException>(() => MoteurAgents.EcrireLesDesignations(etat, new[] { new AnnonceDeDesignation("C", null) }));
        Assert.Throws<ArgumentException>(() => MoteurAgents.EcrireLesDesignations(etat,
            new[] { new AnnonceDeDesignation("B", null), new AnnonceDeDesignation("B", null) }));
        Assert.Equal(2L, etat.DesignationDeA!.Pas);
    }

    // ------------------------------------------------------------------ dans un match complet

    [Fact(DisplayName = "R75 (2.2a1) : à l'ouverture de la seconde période, les deux désignations sont effacées (match de la graine 42, désignations posées par le test)")]
    public void R75_LOuvertureDUnePeriodeEfface()
    {
        PhotoDeLInstant? finDeLaPremiere = null, debutDeLaSeconde = null;
        IReadOnlyList<AnnonceDeDesignation> Essai(PhotoDeLInstant photo)
        {
            if (photo.Periode == 1) finDeLaPremiere = photo;
            else debutDeLaSeconde ??= photo;
            if (photo.Periode == 1 && photo.Pas + 1 == 5)
                return new[]
                {
                    new AnnonceDeDesignation("A", new DesignationVue(5, 9, 4, DesignationDuDefenseur.Pressing, null)),
                    new AnnonceDeDesignation("B", new DesignationVue(5, 10, 6, DesignationDuDefenseur.CoupeLigne, 11)),
                };
            return Rien;
        }
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(42, true);
        Empreinte(Moteur(Essai), entree);

        // Rien ne l'efface pendant la première période : les annonces du test remplacent celles de la vraie Décision.
        Assert.Equal(new DesignationVue(5, 9, 4, DesignationDuDefenseur.Pressing, null), finDeLaPremiere!.DesignationDeA);
        Assert.Equal(new DesignationVue(5, 10, 6, DesignationDuDefenseur.CoupeLigne, 11), finDeLaPremiere.DesignationDeB);
        // La première photo jouée de la seconde période n'en a plus.
        Assert.Equal(2, debutDeLaSeconde!.Periode);
        Assert.Null(debutDeLaSeconde.DesignationDeA);
        Assert.Null(debutDeLaSeconde.DesignationDeB);
    }
}

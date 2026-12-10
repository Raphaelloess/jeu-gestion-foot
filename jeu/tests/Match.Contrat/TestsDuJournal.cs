using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Contrat;

/// <summary>Un moteur de test : il émet les lignes qu'on lui donne. Il sert à éprouver le contrat sans aucun moteur réel.</summary>
internal sealed class MoteurDeTest : IMoteurDeMatch
{
    private readonly Func<EntreeDuMatch, IMoteurDeMatch, IEnumerable<LigneDuJournal>> _lignes;

    public MoteurDeTest(Func<EntreeDuMatch, IMoteurDeMatch, IEnumerable<LigneDuJournal>> lignes) { _lignes = lignes; }

    public string Nom => "test";
    public int Version => 7;
    public IReadOnlyList<string> ReglagesDemandes => Array.Empty<string>();
    public IReadOnlyList<string> ReglagesTactiquesLus => Array.Empty<string>();
    public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => Array.Empty<string>();
    public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree) => _lignes(entree, this);
}

public class TestsDuJournal
{
    private static Trame UneTrame(long pas) => new()
    {
        Pas = pas,
        Ballon = new BallonDeTrame(new PointCm(0, 0), 0, LigneDuJournal.AucunChamp),
        JoueursA = new[] { new JoueurDeTrame(1, new PointCm(-4500, 0), LigneDuJournal.AucunChamp) },
        JoueursB = new[] { new JoueurDeTrame(1, new PointCm(4500, 120), LigneDuJournal.AucunChamp) },
    };

    private static Evenement UnEvenement(long pas, string? equipe = "A") => new()
    {
        Pas = pas, Genre = "essai_test", Joueur = 7, Equipe = equipe, Position = new PointCm(120, -345), Issue = "reussi",
    };

    [Fact(DisplayName = "Journal : la trame s'écrit dans la forme imposée, un objet par joueur")]
    public void FormeDeLaTrame()
    {
        Assert.Equal(
            "{\"type\":\"trame\",\"pas\":0,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00}," +
            "\"joueurs\":{\"A\":[{\"numero\":1,\"position\":[-45.00,0.00]}],\"B\":[{\"numero\":1,\"position\":[45.00,1.20]}]}}",
            EcritureDuJournal.Ecrire(UneTrame(0)));
    }

    [Fact(DisplayName = "Journal : l'événement s'écrit dans la forme imposée, avec son équipe")]
    public void FormeDeLEvenement()
    {
        Assert.Equal(
            "{\"type\":\"evenement\",\"pas\":12,\"genre\":\"essai_test\",\"joueur\":7,\"equipe\":\"A\",\"position\":[1.20,-3.45],\"issue\":\"reussi\"}",
            EcritureDuJournal.Ecrire(UnEvenement(12)));
    }

    [Fact(DisplayName = "Journal : un événement sans joueur écrit null pour le joueur, l'équipe, la position et l'issue")]
    public void EvenementSansJoueur()
    {
        var e = new Evenement { Pas = 3, Genre = "essai_vide" };
        Assert.Equal(
            "{\"type\":\"evenement\",\"pas\":3,\"genre\":\"essai_vide\",\"joueur\":null,\"equipe\":null,\"position\":null,\"issue\":null}",
            EcritureDuJournal.Ecrire(e));
        var relu = (Evenement)LectureDuJournal.LireLigne(EcritureDuJournal.Ecrire(e), 1)!;
        Assert.Null(relu.Joueur);
        Assert.Null(relu.Equipe);
        Assert.Null(relu.Position);
        Assert.Null(relu.Issue);
    }

    [Fact(DisplayName = "Journal : l'équipe d'un événement vaut A, B ou rien ; autre chose est refusé")]
    public void EquipeDUnEvenement()
    {
        EcritureDuJournal.Ecrire(UnEvenement(1, "A"));
        EcritureDuJournal.Ecrire(UnEvenement(1, "B"));
        EcritureDuJournal.Ecrire(UnEvenement(1, null));
        Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(UnEvenement(1, "C")));
    }

    [Fact(DisplayName = "Journal : les champs propres peuvent être des objets, des listes ou null, et se relisent")]
    public void ChampsPropres()
    {
        var e = new Evenement
        {
            Pas = 40, Genre = "essai_riche", Joueur = 9, Equipe = "B", Position = new PointCm(1, 2), Issue = "recue",
            ChampsPropres = new[]
            {
                new Champ("pas_fin", Valeur.De(55)),
                new Champ("touche_par", Valeur.Objet(new[] { new Champ("equipe", Valeur.De("B")), new Champ("numero", Valeur.De(4)) })),
                new Champ("sens", Valeur.Objet(new[] { new Champ("A", Valeur.De(1)), new Champ("B", Valeur.De(-1)) })),
                new Champ("point_vise", Valeur.Point(new PointCm(1234, -50))),
                new Champ("vise", Valeur.Nul),
                new Champ("liste", Valeur.Liste(new[] { Valeur.De(1), Valeur.Nul, Valeur.De("x") })),
            },
        };
        string texte = EcritureDuJournal.Ecrire(e);
        Assert.EndsWith(
            ",\"pas_fin\":55,\"touche_par\":{\"equipe\":\"B\",\"numero\":4},\"sens\":{\"A\":1,\"B\":-1},\"point_vise\":[12.34,-0.50],\"vise\":null,\"liste\":[1,null,\"x\"]}",
            texte);
        var relu = (Evenement)LectureDuJournal.LireLigne(texte, 1)!;
        Assert.Equal(55, relu.ChampPropre("pas_fin")!.EnEntier());
        Assert.Equal(4, relu.ChampPropre("touche_par")!.Chercher("numero")!.EnEntier());
        Assert.True(relu.ChampPropre("vise")!.EstNul);
        Assert.Null(relu.ChampPropre("absent"));
        Assert.Equal(texte, EcritureDuJournal.Ecrire(relu));
    }

    [Fact(DisplayName = "Journal : un champ propre ne peut pas prendre le nom d'un champ réservé (type, pas, genre…)")]
    public void ChampReserve()
    {
        var e = new Evenement { Pas = 1, Genre = "essai_test", ChampsPropres = new[] { new Champ("type", Valeur.De("tacle")) } };
        Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(e));
    }

    [Fact(DisplayName = "Journal : un moteur peut ajouter des champs dans l'en-tête, dans chaque équipe, par joueur et pour le ballon")]
    public void ChampsAjoutes()
    {
        // Depuis la tâche 1.0a, gardien, ligne_defensive, meneur_ligne et carte_de_valeur sont des champs
        // facultatifs nommés (plan 0.4) : ils s'écrivent à leur place, au même caractère près qu'avant.
        EntreeDuMatch entree = MatchCourt.Entree(joueursA: 2, joueursB: 2);
        var moteur = new MoteurDeTest((_, _) => Array.Empty<LigneDuJournal>());
        Entete entete = Entete.PourUnMatch(moteur, entree, 10, "continues", new[] { "essai.inutilise" },
            champsAjoutes: new[] { new Champ("champ_du_futur", Valeur.Objet(new[] { new Champ("max", Valeur.Fixe(125, 2)) })) },
            champsAjoutesEquipeB: new[] { new Champ("meneur_du_futur", Valeur.Nul) },
            facultatifsEquipeA: new FacultatifsDEquipe { Gardien = 1, LigneDefensive = new[] { 2 } },
            facultatifsEquipeB: new FacultatifsDEquipe { Gardien = 1 });
        string texte = EcritureDuJournal.Ecrire(entete);
        Assert.StartsWith(
            "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"test\",\"version\":7}," +
            "\"graine\":42,\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105.00,\"largeur\":68.00}," +
            "\"equipes\":{\"A\":{\"nom\":\"Équipe A\",\"joueurs\":[{\"numero\":1},{\"numero\":2}],\"gardien\":1,\"ligne_defensive\":[2]}," +
            "\"B\":{\"nom\":\"Équipe B\",\"joueurs\":[{\"numero\":1},{\"numero\":2}],\"gardien\":1,\"meneur_du_futur\":null}}," +
            "\"fournit\":\"continues\",\"reglages_tactiques_non_lus\":[\"essai.inutilise\"],\"empreintes\":{\"reglages\":\"", texte);
        Assert.EndsWith(",\"champ_du_futur\":{\"max\":1.25}}", texte);

        var relu = (Entete)LectureDuJournal.LireLigne(texte, 1)!;
        Assert.Equal(1, relu.EquipeA.Facultatifs.Gardien);
        Assert.Equal("meneur_du_futur", relu.EquipeB.ChampsAjoutes.Single().Nom);
        Assert.Equal(10500, relu.Terrain.LongueurCm);
        Assert.Equal(2, relu.EquipeB.Joueurs.Count);
        Assert.Equal(texte, EcritureDuJournal.Ecrire(relu));

        var trame = new Trame
        {
            Pas = 5,
            Ballon = new BallonDeTrame(new PointCm(1, 2), 30, new[] { new Champ("etat", Valeur.De("libre")), new Champ("porteur", Valeur.Nul) }),
            JoueursA = new[] { new JoueurDeTrame(1, new PointCm(3, 4), new[] { new Champ("motif", Valeur.De("conduite")), new Champ("geste", Valeur.Nul) }) },
            JoueursB = Array.Empty<JoueurDeTrame>(),
        };
        string texteTrame = EcritureDuJournal.Ecrire(trame);
        Assert.Equal(
            "{\"type\":\"trame\",\"pas\":5,\"ballon\":{\"position\":[0.01,0.02],\"hauteur\":0.30,\"etat\":\"libre\",\"porteur\":null}," +
            "\"joueurs\":{\"A\":[{\"numero\":1,\"position\":[0.03,0.04],\"motif\":\"conduite\",\"geste\":null}],\"B\":[]}}", texteTrame);
        Assert.Equal(texteTrame, EcritureDuJournal.Ecrire(LectureDuJournal.LireLigne(texteTrame, 2)!));
    }

    [Fact(DisplayName = "Journal (reprise R1) : une trame porte des champs ajoutés à son niveau ; relire puis réécrire ne perd rien")]
    public void ChampsAjoutesDUneTrame()
    {
        // Sans champ ajouté, le texte d'une trame est celui d'avant la reprise, au caractère près.
        Assert.Equal(
            "{\"type\":\"trame\",\"pas\":3,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00}," +
            "\"joueurs\":{\"A\":[{\"numero\":1,\"position\":[-45.00,0.00]}],\"B\":[{\"numero\":1,\"position\":[45.00,1.20]}]}}",
            EcritureDuJournal.Ecrire(UneTrame(3)));
        Assert.Empty(((Trame)LectureDuJournal.LireLigne(EcritureDuJournal.Ecrire(UneTrame(3)), 1)!).ChampsAjoutes);

        var trame = new Trame
        {
            Pas = 5,
            Ballon = new BallonDeTrame(new PointCm(1, 2), 30, LigneDuJournal.AucunChamp),
            JoueursA = new[] { new JoueurDeTrame(1, new PointCm(3, 4), LigneDuJournal.AucunChamp) },
            JoueursB = Array.Empty<JoueurDeTrame>(),
            ChampsAjoutes = new[]
            {
                new Champ("periode", Valeur.De(2)),
                new Champ("sens", Valeur.Objet(new[] { new Champ("A", Valeur.De(1)), new Champ("B", Valeur.De(-1)) })),
                new Champ("arret", Valeur.Nul),
            },
        };
        string texte = EcritureDuJournal.Ecrire(trame);
        Assert.Equal(
            "{\"type\":\"trame\",\"pas\":5,\"ballon\":{\"position\":[0.01,0.02],\"hauteur\":0.30}," +
            "\"joueurs\":{\"A\":[{\"numero\":1,\"position\":[0.03,0.04]}],\"B\":[]}," +
            "\"periode\":2,\"sens\":{\"A\":1,\"B\":-1},\"arret\":null}", texte);

        // Relire : les champs sont gardés, dans l'ordre. Réécrire : le même texte, au caractère près.
        var relue = (Trame)LectureDuJournal.LireLigne(texte, 2)!;
        Assert.Equal(new[] { "periode", "sens", "arret" }, relue.ChampsAjoutes.Select(c => c.Nom).ToArray());
        Assert.Equal(2, relue.ChampsAjoutes[0].Valeur.EnEntier());
        Assert.Equal(-1, relue.ChampsAjoutes[1].Valeur.Chercher("B")!.EnEntier());
        Assert.True(relue.ChampsAjoutes[2].Valeur.EstNul);
        Assert.Equal(texte, EcritureDuJournal.Ecrire(relue));

        // Un champ ajouté compte dans l'empreinte du match, comme tout le reste de la trame.
        string Empreinte(Trame t) => JournalDuMatch.Derouler(JournalDuMatch.Jouer(
            new MoteurDeTest((e, m) => new LigneDuJournal[] { Entete.PourUnMatch(m, e, 10, "continues", Array.Empty<string>()), t }),
            MatchCourt.Entree())).Empreinte;
        Assert.NotEqual(Empreinte(UneTrame(5)), Empreinte(new Trame
        {
            Pas = 5, Ballon = UneTrame(5).Ballon, JoueursA = UneTrame(5).JoueursA, JoueursB = UneTrame(5).JoueursB,
            ChampsAjoutes = new[] { new Champ("periode", Valeur.De(2)) },
        }));
    }

    [Theory(DisplayName = "Journal (reprise R1) : un champ ajouté à une trame ne peut pas prendre un nom réservé, ni être donné deux fois")]
    [InlineData("type", "periode")]
    [InlineData("pas", "periode")]
    [InlineData("ballon", "periode")]
    [InlineData("joueurs", "periode")]
    [InlineData("periode", "periode")]
    public void ChampReserveDUneTrame(string premier, string second)
    {
        var trame = new Trame
        {
            Pas = 5, Ballon = UneTrame(5).Ballon, JoueursA = UneTrame(5).JoueursA, JoueursB = UneTrame(5).JoueursB,
            ChampsAjoutes = new[] { new Champ(premier, Valeur.De(1)), new Champ(second, Valeur.De(2)) },
        };
        // « periode » puis « periode » : le doublon ; les autres cas : un nom réservé par le contrat.
        Assert.Throws<InvalidOperationException>(() => EcritureDuJournal.Ecrire(trame));
    }

    [Fact(DisplayName = "Journal : l'empreinte du match ne porte pas sur l'en-tête (R88) mais change à la moindre différence ailleurs")]
    public void EmpreinteHorsEntete()
    {
        IEnumerable<LigneDuJournal> Lignes(EntreeDuMatch entree, IMoteurDeMatch moteur, string[] nonLus, long y)
        {
            yield return Entete.PourUnMatch(moteur, entree, 10, "continues", nonLus);
            yield return UneTrame(0);
            yield return new Evenement { Pas = 1, Genre = "essai_test", Position = new PointCm(0, y) };
            yield return UneTrame(1);
        }

        Fin Jouer(string[] nonLus, long y, Valeur tactique) => JournalDuMatch.Derouler(JournalDuMatch.Jouer(
            new MoteurDeTest((e, m) => Lignes(e, m, nonLus, y)), MatchCourt.Entree(tactiqueA: tactique)));

        Fin reference = Jouer(new[] { "a" }, 0, MatchCourt.Tactique(1.0));
        Fin autreEntete = Jouer(new[] { "a", "b" }, 0, MatchCourt.Tactique(1.0, Valeur.De("autre chose")));
        Fin autrePosition = Jouer(new[] { "a" }, 1, MatchCourt.Tactique(1.0));
        Assert.Equal(reference.Empreinte, autreEntete.Empreinte);
        Assert.NotEqual(reference.Empreinte, autrePosition.Empreinte);
        Assert.Equal(2, reference.Trames);
        Assert.Equal(1, reference.Evenements);
        Assert.Equal(1, reference.Pas);
    }

    [Fact(DisplayName = "Journal : l'empreinte est celle des lignes trame et evenement, dans l'ordre, par la fonction unique du Noyau")]
    public void EmpreinteRecalculable()
    {
        List<LigneEcrite> lignes = MatchCourt.Jouer(MatchCourt.Entree());
        var fin = (Fin)lignes[^1].Ligne;
        string recalculee = Empreinte.DeLignes(lignes.Where(l => l.Ligne is Trame or Evenement).Select(l => l.Texte));
        Assert.Equal(fin.Empreinte, recalculee);
        Assert.IsType<Entete>(lignes[0].Ligne);
    }

    [Fact(DisplayName = "Journal : un moteur qui n'émet pas d'abord l'en-tête, ou qui en émet deux, est refusé")]
    public void EnteteObligatoire()
    {
        var sansEntete = new MoteurDeTest((_, _) => new LigneDuJournal[] { UneTrame(0) });
        Assert.Throws<InvalidOperationException>(() => JournalDuMatch.Jouer(sansEntete, MatchCourt.Entree()).ToList());
        var deuxEntetes = new MoteurDeTest((e, m) => new LigneDuJournal[]
        {
            Entete.PourUnMatch(m, e, 10, "aucune", Array.Empty<string>()),
            Entete.PourUnMatch(m, e, 10, "aucune", Array.Empty<string>()),
        });
        Assert.Throws<InvalidOperationException>(() => JournalDuMatch.Jouer(deuxEntetes, MatchCourt.Entree()).ToList());
    }

    [Fact(DisplayName = "Journal : relire un fichier puis le réécrire redonne les mêmes lignes et la même empreinte")]
    public void RelireEtReecrire()
    {
        EntreeDuMatch entree = MatchCourt.Entree();
        using var memoire = new MemoryStream();
        Fin fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(new Jeu.Match.Factice.MoteurFactice(), entree), memoire, entree.Options);
        string fichier = System.Text.Encoding.UTF8.GetString(memoire.ToArray());
        Assert.DoesNotContain("\r", fichier);
        Assert.False(fichier.StartsWith('﻿'));

        List<LigneDuJournal> relues = LectureDuJournal.Lire(new StringReader(fichier)).ToList();
        string[] textes = fichier.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(textes.Length, relues.Count);
        for (int i = 0; i < textes.Length; i++) Assert.Equal(textes[i], EcritureDuJournal.Ecrire(relues[i]));
        Assert.Equal(fin.Empreinte, ((Fin)relues[^1]).Empreinte);
        Assert.Equal(fin.Empreinte, Empreinte.DeLignes(relues.Where(l => l is Trame or Evenement).Select(EcritureDuJournal.Ecrire)));
    }

    private const string EnteteMinimal =
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":VERSION,\"moteur\":{\"nom\":\"x\",\"version\":1},\"graine\":1," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":105,\"largeur\":68.5},\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":[]},\"B\":{\"nom\":\"b\",\"joueurs\":[]}}," +
        "\"fournit\":\"aucune\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    [Fact(DisplayName = "Lecteur : il ignore une sorte de ligne et des champs qu'il ne connaît pas")]
    public void LecteurIgnoreLInconnu()
    {
        string fichier =
            EnteteMinimal.Replace("VERSION", "1").Replace("\"graine\":1,", "\"graine\":1,\"champ_du_futur\":{\"a\":[1,2]},") + "\n" +
            "{\"type\":\"sorte_du_futur\",\"quoi\":\"rien\"}\n" +
            "{\"type\":\"evenement\",\"pas\":4,\"genre\":\"essai_test\",\"nouveau\":true}\n" +
            "{\"type\":\"fin\",\"pas\":4,\"trames\":0,\"evenements\":1,\"empreinte\":\"aaaa.bbbb.cccc\",\"en_plus\":1}\n";
        List<LigneDuJournal> lignes = LectureDuJournal.Lire(new StringReader(fichier)).ToList();
        Assert.Equal(3, lignes.Count);
        var entete = (Entete)lignes[0];
        Assert.Equal(10500, entete.Terrain.LongueurCm);
        Assert.Equal(6850, entete.Terrain.LargeurCm);
        Assert.Single(entete.ChampsAjoutes);
        var evenement = (Evenement)lignes[1];
        Assert.Null(evenement.Equipe);
        Assert.True(evenement.ChampPropre("nouveau")!.EnBooleen());
        Assert.Equal("aaaa.bbbb.cccc", ((Fin)lignes[2]).Empreinte);
    }

    [Fact(DisplayName = "Lecteur : il s'arrête sur un numéro de version plus grand que le sien, avec un message clair")]
    public void LecteurSArreteSurUneVersionPlusGrande()
    {
        string fichier = EnteteMinimal.Replace("VERSION", "2") + "\n";
        JournalIllisible e = Assert.Throws<JournalIllisible>(() => LectureDuJournal.Lire(new StringReader(fichier)).ToList());
        Assert.Contains("format numéro 2", e.Message);
        Assert.Contains("ne sait lire que jusqu'au numéro 1", e.Message);
    }

    [Fact(DisplayName = "Lecteur : il accepte des événements qui n'arrivent pas dans l'ordre des pas (pas_fin)")]
    public void LecteurSansOrdreDesPas()
    {
        string fichier =
            EnteteMinimal.Replace("VERSION", "1") + "\n" +
            "{\"type\":\"evenement\",\"pas\":90,\"genre\":\"essai_b\"}\n" +
            "{\"type\":\"evenement\",\"pas\":12,\"genre\":\"essai_a\",\"pas_fin\":95}\n";
        List<Evenement> evenements = LectureDuJournal.Lire(new StringReader(fichier)).OfType<Evenement>().ToList();
        Assert.Equal(new long[] { 90, 12 }, evenements.Select(e => e.Pas).ToArray());
        Assert.Equal(95, evenements[1].ChampPropre("pas_fin")!.EnEntier());
    }

    [Theory(DisplayName = "Lecteur : un fichier vide, coupé au milieu d'une ligne ou sans en-tête est refusé avec le numéro de la ligne")]
    [InlineData("", "vide")]
    [InlineData("{\"type\":\"trame\",\"pas\":0}\n", "ligne 1")]
    [InlineData("{\"type\":\"entete\",\"format\":\"autre\"}\n", "ligne 1")]
    [InlineData("ENTETE\n{\"type\":\"evenement\",\"pas\":4,\"gen", "ligne 2")]
    public void LecteurRefuse(string fichier, string attendu)
    {
        fichier = fichier.Replace("ENTETE", EnteteMinimal.Replace("VERSION", "1"));
        JournalIllisible e = Assert.Throws<JournalIllisible>(() => LectureDuJournal.Lire(new StringReader(fichier)).ToList());
        Assert.Contains(attendu, e.Message);
    }

    [Fact(DisplayName = "Entrée : les empreintes des entrées se calculent sur les valeurs, et chacune suit ce qui la concerne")]
    public void EmpreintesDesEntreesSurLesValeurs()
    {
        EmpreintesDEntete reference = EmpreintesDesEntrees.Calculer(MatchCourt.Entree());
        Assert.Equal(reference, EmpreintesDesEntrees.Calculer(MatchCourt.Entree(graine: 99, ecrireLesPositions: false)));

        var reglages = MatchCourt.Reglages();
        reglages["ballon.vitesse"] = 31;
        EmpreintesDEntete r = EmpreintesDesEntrees.Calculer(MatchCourt.Entree(reglages: reglages));
        Assert.NotEqual(reference.Reglages, r.Reglages);
        Assert.Equal(reference.Tactiques, r.Tactiques);

        EmpreintesDEntete t = EmpreintesDesEntrees.Calculer(MatchCourt.Entree(tactiqueB: MatchCourt.Tactique(1.0, Valeur.De(3))));
        Assert.NotEqual(reference.Tactiques, t.Tactiques);
        Assert.Equal(reference.Reglages, t.Reglages);

        Assert.NotEqual(reference.Equipes, EmpreintesDesEntrees.Calculer(MatchCourt.Entree(joueursB: 10)).Equipes);
        Assert.NotEqual(reference.Conditions, EmpreintesDesEntrees.Calculer(MatchCourt.Entree(largeurCm: 6000)).Conditions);
    }

    [Fact(DisplayName = "Entrée : un réglage demandé mais absent arrête le moteur avec un message qui le nomme")]
    public void ReglageAbsent()
    {
        var reglages = MatchCourt.Reglages();
        reglages.Remove("ballon.vitesse");
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => MatchCourt.Jouer(MatchCourt.Entree(reglages: reglages)));
        Assert.Contains("ballon.vitesse", e.Message);
    }
}

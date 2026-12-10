using Jeu.Match.Contrat;
using Jeu.Match.Factice;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Factice;

public class TestsDuMoteurFactice
{
    [Fact(DisplayName = "Moteur factice : même graine, même empreinte de match, mêmes lignes")]
    public void MemeGraine_MemeEmpreinte()
    {
        List<LigneEcrite> a = MatchCourt.Jouer(MatchCourt.Entree(graine: 42));
        List<LigneEcrite> b = MatchCourt.Jouer(MatchCourt.Entree(graine: 42));
        Assert.Equal(a.Select(l => l.Texte), b.Select(l => l.Texte));
        Assert.Equal(((Fin)a[^1].Ligne).Empreinte, ((Fin)b[^1].Ligne).Empreinte);
    }

    [Fact(DisplayName = "Moteur factice : graine différente, empreinte différente")]
    public void GraineDifferente_EmpreinteDifferente()
    {
        string[] empreintes = new long[] { 1, 42, 43, 2026 }.Select(g => MatchCourt.Empreinte(MatchCourt.Entree(graine: g))).ToArray();
        Assert.Equal(empreintes.Length, empreintes.Distinct().Count());
    }

    [Fact(DisplayName = "Moteur factice : positions écrites ou non, même empreinte ; sans elles, le fichier n'a aucune trame")]
    public void PositionsEcritesOuNon_MemeEmpreinte()
    {
        (Fin Fin, string Fichier) Jouer(bool ecrire)
        {
            EntreeDuMatch entree = MatchCourt.Entree(ecrireLesPositions: ecrire);
            using var memoire = new MemoryStream();
            Fin fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(new MoteurFactice(), entree), memoire, entree.Options);
            return (fin, System.Text.Encoding.UTF8.GetString(memoire.ToArray()));
        }

        var avec = Jouer(true);
        var sans = Jouer(false);
        Assert.Equal(avec.Fin.Empreinte, sans.Fin.Empreinte);
        Assert.Equal(avec.Fin.Trames, sans.Fin.Trames);
        Assert.Contains("\"type\":\"trame\"", avec.Fichier);
        Assert.DoesNotContain("\"type\":\"trame\"", sans.Fichier);
        Assert.Contains("\"type\":\"evenement\"", sans.Fichier);
        Assert.Contains("\"type\":\"entete\"", sans.Fichier);
        Assert.Contains("\"type\":\"fin\"", sans.Fichier);
    }

    public static IEnumerable<object[]> TousLesReglages() => new MoteurFactice().ReglagesDemandes.Select(n => new object[] { n });

    [Theory(DisplayName = "Moteur factice : chaque réglage lu, une fois changé, change l'empreinte du match")]
    [MemberData(nameof(TousLesReglages))]
    public void ReglageLuChange_EmpreinteChangee(string nom)
    {
        string reference = MatchCourt.Empreinte(MatchCourt.Entree());
        var reglages = MatchCourt.Reglages();
        reglages[nom] = reglages[nom] * 2;
        Assert.NotEqual(reference, MatchCourt.Empreinte(MatchCourt.Entree(reglages: reglages)));
    }

    [Fact(DisplayName = "Moteur factice : il a au moins quatre valeurs de réglage, dont la durée du match")]
    public void AuMoinsQuatreReglages()
    {
        var moteur = new MoteurFactice();
        Assert.True(moteur.ReglagesDemandes.Count >= 4);
        Assert.Contains("temps.duree_du_match", moteur.ReglagesDemandes);

        var reglages = MatchCourt.Reglages();
        reglages["temps.duree_du_match"] = 2;
        reglages["temps.pas_par_seconde"] = 5;
        List<LigneEcrite> lignes = MatchCourt.Jouer(MatchCourt.Entree(reglages: reglages));
        var fin = (Fin)lignes[^1].Ligne;
        Assert.Equal(2 * 60 * 5, fin.Pas);
        Assert.Equal(fin.Pas + 1, fin.Trames);
        Assert.Equal(5, ((Entete)lignes[0].Ligne).PasParSeconde);
    }

    [Fact(DisplayName = "Moteur factice : le réglage tactique lu change le match (même graine, consigne changée, comportement différent)")]
    public void TactiqueLueChangee_EmpreinteChangee()
    {
        string reference = MatchCourt.Empreinte(MatchCourt.Entree());
        Assert.NotEqual(reference, MatchCourt.Empreinte(MatchCourt.Entree(tactiqueA: MatchCourt.Tactique(1.5))));
        Assert.NotEqual(reference, MatchCourt.Empreinte(MatchCourt.Entree(tactiqueB: MatchCourt.Tactique(0.5))));
    }

    [Fact(DisplayName = "Moteur factice : le réglage tactique non lu ne change pas l'empreinte du match, et il est déclaré dans l'en-tête")]
    public void TactiqueNonLueChangee_EmpreinteInchangee()
    {
        List<LigneEcrite> reference = MatchCourt.Jouer(MatchCourt.Entree());
        List<LigneEcrite> change = MatchCourt.Jouer(MatchCourt.Entree(
            tactiqueA: MatchCourt.Tactique(1.0, Valeur.De("tout autre chose")),
            tactiqueB: MatchCourt.Tactique(1.0, Valeur.Liste(new[] { Valeur.De(1), Valeur.De(2) }))));
        Assert.Equal(((Fin)reference[^1].Ligne).Empreinte, ((Fin)change[^1].Ligne).Empreinte);

        var entete = (Entete)reference[0].Ligne;
        var enteteChange = (Entete)change[0].Ligne;
        Assert.Equal(new[] { "essai.inutilise" }, entete.ReglagesTactiquesNonLus);
        Assert.Equal(new[] { "essai.inutilise" }, enteteChange.ReglagesTactiquesNonLus);
        // Le changement se voit quand même : dans l'empreinte des tactiques, écrite dans l'en-tête.
        Assert.NotEqual(entete.Empreintes.Tactiques, enteteChange.Empreintes.Tactiques);
    }

    [Fact(DisplayName = "Moteur factice : le terrain et le nombre de joueurs viennent de l'entrée, jamais d'une constante")]
    public void TerrainEtJoueursDeLEntree()
    {
        List<LigneEcrite> lignes = MatchCourt.Jouer(MatchCourt.Entree(longueurCm: 4000, largeurCm: 2050, joueursA: 5, joueursB: 7));
        var entete = (Entete)lignes[0].Ligne;
        Assert.Equal(new Terrain(4000, 2050), entete.Terrain);
        Assert.Equal(5, entete.EquipeA.Joueurs.Count);
        Assert.Equal(7, entete.EquipeB.Joueurs.Count);
        foreach (Trame t in lignes.Select(l => l.Ligne).OfType<Trame>())
        {
            Assert.Equal(5, t.JoueursA.Count);
            Assert.Equal(7, t.JoueursB.Count);
            foreach (PointCm p in t.JoueursA.Concat(t.JoueursB).Select(j => j.Position).Append(t.Ballon.Position))
            {
                Assert.InRange(p.X, -2000, 2000);
                Assert.InRange(p.Y, -1025, 1025);
            }
        }
        // Sur un terrain plus grand, les pastilles vont plus loin que les bords du petit.
        List<LigneEcrite> grand = MatchCourt.Jouer(MatchCourt.Entree());
        Assert.Contains(grand.Select(l => l.Ligne).OfType<Trame>(), t => t.JoueursA.Any(j => j.Position.X > 2000 || j.Position.X < -2000));
    }

    [Fact(DisplayName = "Moteur factice : au moins deux genres d'événements d'essai, préfixés essai_, dont un qui porte un joueur et son équipe")]
    public void EvenementsDEssai()
    {
        List<Evenement> evenements = MatchCourt.Jouer(MatchCourt.Entree()).Select(l => l.Ligne).OfType<Evenement>().ToList();
        string[] genres = evenements.Select(e => e.Genre).Distinct().OrderBy(g => g, StringComparer.Ordinal).ToArray();
        Assert.True(genres.Length >= 2, "Genres trouvés : " + string.Join(", ", genres));
        Assert.All(genres, g => Assert.StartsWith("essai_", g));
        Assert.Contains(evenements, e => e.Joueur != null && e.Equipe is "A" or "B");
        Assert.Contains(evenements, e => e.Joueur == null && e.Equipe == null);
        Assert.All(evenements.Where(e => e.Joueur != null), e => Assert.NotNull(e.Equipe));
        Assert.All(evenements, e => Assert.NotNull(e.Position));
    }

    [Fact(DisplayName = "Moteur factice : ses événements à issue différée portent pas_fin et n'arrivent pas dans l'ordre des pas")]
    public void IssueDifferee()
    {
        List<Evenement> evenements = MatchCourt.Jouer(MatchCourt.Entree()).Select(l => l.Ligne).OfType<Evenement>().ToList();
        List<Evenement> signaux = evenements.Where(e => e.Genre == MoteurFactice.GenreSignal).ToList();
        Assert.NotEmpty(signaux);
        Assert.All(signaux, s => Assert.True(s.ChampPropre("pas_fin")!.EnEntier() >= s.Pas));
        bool dansLOrdre = evenements.Zip(evenements.Skip(1), (a, b) => a.Pas <= b.Pas).All(x => x);
        Assert.False(dansLOrdre, "Le journal d'essai devrait contenir au moins un événement écrit après un événement plus tardif.");
    }

    [Fact(DisplayName = "Moteur factice : il dit qui il est (nom factice, version, MOTEUR FACTICE) et fournit des positions continues")]
    public void IlDitQuiIlEst()
    {
        var moteur = new MoteurFactice();
        Assert.Equal("factice", moteur.Nom);
        Assert.Equal("MOTEUR FACTICE", MoteurFactice.NomAffiche);
        var entete = (Entete)MatchCourt.Jouer(MatchCourt.Entree())[0].Ligne;
        Assert.Equal(new MoteurDEntete("factice", moteur.Version), entete.Moteur);
        Assert.Equal("continues", entete.Fournit);
        Assert.Equal(42, entete.Graine);
    }

    [Fact(DisplayName = "Moteur factice : il refuse une liste d'interventions non vide et un réglage absurde, avec un message en français")]
    public void EntreesRefusees()
    {
        EntreeDuMatch entree = MatchCourt.Entree() with { Interventions = new[] { Valeur.De("changement") } };
        Assert.Throws<ErreurDEntree>(() => MatchCourt.Jouer(entree));
        var reglages = MatchCourt.Reglages();
        reglages["temps.pas_par_seconde"] = 0;
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => MatchCourt.Jouer(MatchCourt.Entree(reglages: reglages)));
        Assert.Contains("temps.pas_par_seconde", e.Message);
    }
}

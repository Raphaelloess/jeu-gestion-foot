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

namespace Jeu.Tests.Decision;

/// <summary>
/// L'usure de la temporisation (spécification, sous R45, 2026-12-12 ; proposition, point 41) et le pas où
/// le porteur a obtenu le ballon (précision sous R31). La situation S43 « blocage » est la mise en place
/// SUPPOSÉE de la graine 18 (test de mécanisme, écrite depuis le bloc S43 de la spécification, pas depuis
/// les positions réelles du pas 6 780). Les notes attendues sont celles de la spécification (sous R45) ;
/// elles sont écrites avec quatre décimales : écart accepté 0,001.
/// </summary>
public class TestsDeLUsure
{
    private const double Tolerance = 0.001;

    private static MoteurAgents Moteur() => new(Moteurs.ReglagesTactiquesNonLus);

    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(Moteur(), entree).Select(l => l.Ligne).ToList();
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnTexte();

    /// <summary>Change, dans une copie d'agents.json, le nombre d'une valeur de réglage.</summary>
    private static void EcrireReglage(string racine, string nom, string valeur)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    /// <summary>
    /// La Décision et la photo du pas 0 de S43, comme les pose la boucle. « pas » et « obtention » remplacent le
    /// pas de la photo et le pas où A4 a obtenu le ballon : la décision regardée est celle du pas « pas + 1 ».
    /// </summary>
    private static (DecisionDesJoueurs Decision, PhotoDeLInstant Photo, JoueurVu A4) Poser(long pas, long? obtention)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s43"), 1);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree, out _);
        var impositions = ImpositionsDeLaSituation.Lire(entree.Depart!, etat, entree.Conditions.Terrain.LongueurCm);
        var decision = new DecisionDesJoueurs(new LecteurDeReglages(entree.ReglagesMoteur), etat.Longueur, etat.Largeur,
            new[] { new EquipeDeDecision("A", entree.Equipes.A.Tactique), new EquipeDeDecision("B", entree.Equipes.B.Tactique) },
            impositions.Postes.Select(p => new PosteImpose(p.Equipe, p.Numero, p.X, p.Y)).ToArray());
        PhotoDeLInstant photo = etat.Photographier();
        Assert.NotNull(photo.Obtention);
        photo = photo with
        {
            Pas = pas,
            Obtention = obtention is long o ? photo.Obtention! with { Pas = o } : null,
        };
        return (decision, photo, photo.Joueurs.Single(j => j.Equipe == "A" && j.Numero == 4));
    }

    private static double Note(IReadOnlyList<NoteDOption> notes, string option) => notes.Single(n => n.Option == option).Note;

    // ------------------------------------------------------------------ la règle, sur les notes sans bruit

    [Fact(DisplayName = "R45, usure (S43, notes sans bruit) : temporisation −0,0135, conduite à 45° vers les v positifs −0,0447, passe au sol vers A9 −0,0870 depuis la correction du 2026-12-15 (p = 0,075). Jusqu'à t = 30 pas de possession (temporisation.delai_usure), rien ne change ; au-delà, la temporisation perd 0,01 × (t − 30) × 0,1 et rien d'autre ne bouge. À t = 57 il temporise encore ; à t = 62, la conduite passe devant")]
    public void R45_Usure_NotesSansBruit()
    {
        IReadOnlyList<NoteDOption> Notes(long t)
        {
            // La décision du pas t, pour un porteur qui a obtenu le ballon au pas 0.
            var (decision, photo, a4) = Poser(t - 1, 0);
            return decision.NotesDuPorteur(photo, a4);
        }

        IReadOnlyList<NoteDOption> depart = Notes(2);
        Assert.True(Math.Abs(-0.0135 - Note(depart, "temporisation")) <= Tolerance, $"Temporisation au départ : {Note(depart, "temporisation"):0.0000}, la spécification annonce −0,0135.");
        Assert.True(Math.Abs(-0.0447 - Note(depart, "conduite_droite")) <= Tolerance, $"Conduite vers les v positifs : {Note(depart, "conduite_droite"):0.0000}, la spécification annonce −0,0447.");
        Assert.Equal("temporisation", depart.MaxBy(n => n.Note)!.Option);
        // Correction du 2026-12-15 (lecture du passeur, terme de réception, point 98) : B5, figé à 1 m de A9, retire
        // passe.perte_pression × 0,75 à p de la passe au sol vers A9 : p = 0,075 (0,225 avant), note −0,0870
        // (specs/moteur-de-match/calculs/defense-sortie.txt, section 9) ; le choix de A4 ne change pas.
        NoteDOption versA9 = depart.Single(n => n.Option == "passe_sol" && n.Partenaire == 9);
        Assert.True(Math.Abs(-0.0870 - versA9.Note) <= Tolerance, $"Passe au sol vers A9 : {versA9.Note:0.0000}, le programme annonce −0,0870.");
        Assert.Equal(0.075, versA9.Reussite, 3);

        foreach (long t in new long[] { 2, 12, 30, 31, 42, 57, 62, 100, 1000 })
        {
            IReadOnlyList<NoteDOption> notes = Notes(t);
            double usure = 0.01 * Math.Max(0, t - 30) * 0.1;
            Assert.Equal(Note(depart, "temporisation") - usure, Note(notes, "temporisation"), 12);
            // Aucune autre note ne change.
            foreach (NoteDOption n in notes.Where(n => n.Option != "temporisation"))
                Assert.Equal(depart.Single(d => d.Option == n.Option && d.Partenaire == n.Partenaire).Note, n.Note, 12);
        }
        Assert.Equal("temporisation", Notes(57).MaxBy(n => n.Note)!.Option);
        Assert.Equal("conduite_droite", Notes(62).MaxBy(n => n.Note)!.Option);
    }

    [Fact(DisplayName = "R31, précision (pas où il a obtenu le ballon) : l'usure lit le temps écoulé depuis l'obtention, pas le pas du match. Même photo au pas 61 : obtenu au pas 0, t = 62, usure 0,032 ; obtenu au pas 30, t = 32, usure 0,002 ; sans obtention connue, aucune usure")]
    public void R31_Precision_PasDObtention()
    {
        double Temporisation(long? obtention)
        {
            var (decision, photo, a4) = Poser(61, obtention);
            return Note(decision.NotesDuPorteur(photo, a4), "temporisation");
        }
        double sansUsure = Temporisation(null);
        Assert.Equal(sansUsure - 0.032, Temporisation(0), 12);
        Assert.Equal(sansUsure - 0.002, Temporisation(30), 12);
        Assert.Equal(sansUsure, Temporisation(61), 12);
    }

    [Fact(DisplayName = "R45, usure : la Décision passe des pas aux secondes avec 0,1, la durée du pas de la Physique (dix pas par seconde) ; elle lit temporisation.usure et temporisation.delai_usure, qui ne sont plus dans reglages_moteur_non_lus")]
    public void R45_Usure_ReglagesEtDureeDuPas()
    {
        Assert.Equal(PhysiqueDuPas.DureeDuPas, DecisionDesJoueurs.DureeDuPas);
        Assert.Equal(1.0 / MoteurAgents.PasParSeconde, DecisionDesJoueurs.DureeDuPas, 15);
        Assert.Contains("temporisation.usure", ReglagesDuPorteur.Lus);
        Assert.Contains("temporisation.delai_usure", ReglagesDuPorteur.Lus);
        Entete e = Jouer(Depot.Racine, "s43", 1).OfType<Entete>().Single();
        Assert.DoesNotContain("temporisation.usure", e.Facultatifs.ReglagesMoteurNonLus!);
        Assert.DoesNotContain("temporisation.delai_usure", e.Facultatifs.ReglagesMoteurNonLus!);
    }

    // ------------------------------------------------------------------ S43 et sa variante, jouées

    [Fact(DisplayName = "R45, usure, S43 (vingt graines) : B10 est en « coupe_ligne » dès le pas 1 et ne bouge pas tant que A4 ne bouge pas ; A4 reste sur place, motif « temporisation », puis part en conduite depuis (7,4 ; −7,25) vers (10,66 ; −3,46) à une décision comprise entre les pas 52 et 77. Aucune passe, aucun tir, aucun duel avant")]
    public void R45_Usure_S43()
    {
        // (10,66 ; −3,46) dans le repère de A, soit (−41,84 ; 3,46) dans le journal ; A4 part de (−45,1 ; 7,25).
        const double departX = -45.1, departY = 7.25, viseX = -41.84, viseY = 3.46;
        var pasDeDepart = new List<long>();
        for (long graine = 1; graine <= 20; graine++)
        {
            List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s43", graine);
            Evenement[] faits = lignes.OfType<Evenement>().Where(e => e.Genre != "phase").ToArray();
            Evenement? conduite = faits.Where(e => e.Genre == "conduite").MinBy(e => e.Pas);
            Assert.True(conduite != null, $"Graine {graine} : A4 n'est jamais parti en conduite ; l'usure ne joue pas.");
            pasDeDepart.Add(conduite!.Pas);
            Assert.InRange(conduite.Pas, 52, 77);
            Assert.Equal((4, "A"), (conduite.Joueur!.Value, conduite.Equipe!));
            Assert.Equal(Geometrie.EnCentimetres(departX, departY), conduite.Position!.Value);
            // L'arrivée est sur la demi-droite qui va du départ vers le point visé.
            double ax = conduite.ChampPropre("arrivee")!.Elements[0].EnReel() - departX;
            double ay = conduite.ChampPropre("arrivee")!.Elements[1].EnReel() - departY;
            double vx = viseX - departX, vy = viseY - departY;
            Assert.True(Math.Abs(ax * vy - ay * vx) / Math.Sqrt(vx * vx + vy * vy) < 0.02 && ax * vx + ay * vy > 0,
                $"Graine {graine} : la conduite va vers ({ax:0.00} ; {ay:0.00}) depuis le départ, pas vers (10,66 ; −3,46).");
            Assert.DoesNotContain(faits, e => e.Pas < conduite.Pas && e.Genre is "passe" or "tir" or "duel" or "centre" or "degagement");

            Trame[] trames = lignes.OfType<Trame>().ToArray();
            Trame premiere = trames.Single(t => t.Pas == 1);
            foreach (Trame t in trames.Where(t => t.Pas >= 1 && t.Pas < conduite.Pas))
            {
                Assert.Equal("temporisation", Motif(t, "A", 4));
                Assert.Equal(J(premiere, "A", 4).Position, J(t, "A", 4).Position);
                Assert.Equal("coupe_ligne", Motif(t, "B", 10));
                Assert.Equal(J(premiere, "B", 10).Position, J(t, "B", 10).Position);
            }
            Assert.Equal("conduite", Motif(trames.Single(t => t.Pas == conduite.Pas), "A", 4));
        }
        // Le bruit fait varier le pas de départ d'une graine à l'autre (52 à 77 selon la spécification).
        Assert.True(pasDeDepart.Distinct().Count() > 1, "Les vingt graines partent toutes au même pas : le bruit de R48 ne joue pas.");
    }

    [Fact(DisplayName = "R45, usure, S43 variante « blocage-sans-usure » (temporisation.usure à 0, écrit dans le fichier de la situation) : sur les vingt graines, aucune ligne « conduite », « passe », « tir » ni « duel » ; A4 et B10 immobiles du pas 1 au pas 100. C'est le blocage de la graine 18 ; usure éteinte dans agents.json, S43 donne le même journal")]
    public void R45_Usure_S43_SansUsure()
    {
        SituationLue variante = new DonneesDuJeu(Depot.Racine).LireSituation("s43-blocage-sans-usure");
        Assert.Equal(new[] { new KeyValuePair<string, double>("temporisation.usure", 0.0) }, variante.ReglagesChanges);
        for (long graine = 1; graine <= 20; graine++)
        {
            List<LigneDuJournal> lignes = Jouer(Depot.Racine, "s43-blocage-sans-usure", graine);
            Assert.Empty(FermetureDeSituation.EvenementsAvant(lignes).Where(e => e.Genre != "phase"));
            Trame[] trames = lignes.OfType<Trame>().Where(t => t.Pas >= 1).ToArray();
            Assert.Equal(100, trames.Length);
            Assert.All(trames, t =>
            {
                Assert.Equal(("temporisation", "coupe_ligne"), (Motif(t, "A", 4), Motif(t, "B", 10)));
                Assert.Equal((J(trames[0], "A", 4).Position, J(trames[0], "B", 10).Position), (J(t, "A", 4).Position, J(t, "B", 10).Position));
            });
        }
        // La clé « reglages » de la variante fait la même chose que la valeur changée dans agents.json.
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "temporisation.usure", "0");
        Assert.Equal(Empreinte(Depot.Racine, "s43-blocage-sans-usure", 7), Empreinte(racine, "s43", 7));
    }

    [Fact(DisplayName = "R45, usure : S40 ne change pas (sa dernière décision est au pas 27, sous temporisation.delai_usure) : même journal avec l'usure à 0,01 et à 0, sur trois graines")]
    public void R45_Usure_S40Inchangee()
    {
        string racine = Depot.CopieDesDonnees();
        EcrireReglage(racine, "temporisation.usure", "0");
        foreach (long graine in new long[] { 1, 2, 42 })
            Assert.Equal(Empreinte(racine, "s40", graine), Empreinte(Depot.Racine, "s40", graine));
        // Contrôle du contrôle : avec un délai de 0, l'usure joue dès la première décision, et S40 ne bouge pourtant pas
        // (temporisation 0,0682, conduites −0,0002 au mieux) : la marge de S40 ne dépend pas du délai.
        string sansDelai = Depot.CopieDesDonnees();
        EcrireReglage(sansDelai, "temporisation.delai_usure", "0");
        Assert.Equal(Empreinte(racine, "s40", 1), Empreinte(sansDelai, "s40", 1));
    }

    [Fact(DisplayName = "Situation, clé facultative « reglages » : un nom de réglage inconnu arrête la situation en nommant le fichier et la clé")]
    public void Situation_ReglageInconnu()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s43-blocage-sans-usure.json", "\"temporisation.usure\"", "\"temporisation.usur\"");
        var donnees = new DonneesDuJeu(racine);
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() =>
            CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("s43-blocage-sans-usure"), 1));
        Assert.Contains("donnees/situations/s43-blocage-sans-usure.json", e.Message);
        Assert.Contains("reglages → temporisation.usur", e.Message);
    }

    private static string Empreinte(string racine, string situation, long graine) =>
        JournalDuMatch.Derouler(JournalDuMatch.Jouer(Moteur(), CommandeSituation.Entree(new DonneesDuJeu(racine), Moteur(), new DonneesDuJeu(racine).LireSituation(situation), graine))).Empreinte;
}

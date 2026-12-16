using System.Globalization;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// Tâche 2.2f (spécification, sous R38, « La ligne lue au temps » ; point 45). Comportement réel reproduit : le passeur
/// choisit une ligne qu'aucun défenseur ne peut atteindre à temps (réaction + course contre temps du ballon), ou il renonce
/// (recherche/tactique/03-passes-coupees-en-route.md, repère 3). Les numéros entre crochets sont ceux de la liste « Tests à
/// écrire » de la spécification. Aucun test ne porte sur un nombre d'interceptions. Les valeurs attendues viennent de
/// specs/moteur-de-match/calculs/passeur_ligne.py (sortie : passeur_ligne-sortie.txt), jamais du moteur.
/// Correction du 2026-12-15 (sous R38, « Correction du 2026-12-15 » et « Correction du tour 2 ») : la ligne se lit jusqu'à
/// la rencontre W du receveur, aux points lus (le ballon tous les centièmes de seconde), « dans ses jambes » sur
/// [ballon, W], sans la clause « à l'arrivée, le receveur », qui devient le terme de réception pr_X (point 98). Les tests
/// 1, 3, 4 et 7 sont reposés, « derrière le receveur » est nouveau, (a) à (g) sont les tests de sens du bloc.
/// </summary>
public partial class TestsDuPorteur
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>Les réglages de la ligne lus dans le fichier du dépôt ; « arrivee » remplace « passe.vitesse_arrivee » (test [4]).</summary>
    private static ReglagesDeLaLigne Ligne(double? arrivee = null)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var lecteur = new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(v => new KeyValuePair<string, double>(v.Nom, v.Valeur))));
        var p = new ReglagesDuPorteur(lecteur);
        var d = new ReglagesDeLaDefense(lecteur);
        return new ReglagesDeLaLigne(p.Roulement, arrivee ?? p.PasseVitesseArrivee, p.PasseVitesseMax, p.MargeLigne, d.ControleRayon, p.ControleRayonSurpris);
    }

    /// <summary>Un adversaire aux attributs 50 (réaction 0,7 s, R7), en (u ; v), ses chiffres pris dans le fichier de réglage.</summary>
    private static AdversaireDeLaLigne A50(double u, double v)
    {
        ReglagesLus lus = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous);
        var d = new ReglagesDeLaDefense(new LecteurDeReglages(new ReglagesDuMoteur(lus.Valeurs.Select(x => new KeyValuePair<string, double>(x.Nom, x.Valeur)))));
        return new AdversaireDeLaLigne(u, v, TempsDeReaction.EnSecondes(d.ReactionMoyenne, d.ReactionEcart, 50),
            d.AccelerationPlancher + 0.5 * d.AccelerationEtendue, d.VitessePlancher + 0.5 * d.VitesseEtendue);
    }

    /// <summary>La passe au sol du porteur (pu ; pv) vers D, receveur aux attributs 50 en (ru ; rv) (en D si rien n'est dit).</summary>
    private static PassePrevue Passe(double pu, double pv, double du, double dv, double? ru = null, double? rv = null, ReglagesDeLaLigne? r = null) =>
        LaLigneDePasse.Prevoir(r ?? Ligne(), pu, pv, du, dv, A50(ru ?? du, rv ?? dv));

    /// <summary>f et retard d'une passe du porteur en (0 ; 0) vers D = le receveur, avec un seul adversaire.</summary>
    private static (double F, double Retard) F(double du, double dv, AdversaireDeLaLigne a, ReglagesDeLaLigne? r = null) =>
        LaLigneDePasse.FermetureDUnAdversaire(r ?? Ligne(), Passe(0, 0, du, dv, r: r), a);

    /// <summary>Le retard d'un adversaire sur une passe, lu avec « parPas » points par pas (1 : les seuls Q_k ; 10 : le centième ; 100 : le millième).</summary>
    private static double Retard(PassePrevue passe, AdversaireDeLaLigne a, int parPas, ReglagesDeLaLigne? r = null) =>
        LaLigneDePasse.FermetureDUnAdversaire(r ?? Ligne(), passe, a, parPas).Retard;

    /// <summary>
    /// p d'une passe au sol vers A11, sans et avec un adversaire figé en (bu ; bv) : porteur A7 en (60 ; 0), A10 en (75 ; 12),
    /// A11 en (75 ; −12), comme S12 ; la différence est passe.perte_ligne × f + passe.perte_pression × pr_X.
    /// </summary>
    private static (double Sans, double Avec) ReussiteVersA11(double bu, double bv)
    {
        string[] scene = { Joueur("A", 7, "libre", "[60, 0]"), Joueur("A", 10, "fige", "[75, 12]"), Joueur("A", 11, "fige", "[75, -12]") };
        double sans = Option(Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, scene)).Notes("A", 7), "passe_sol", 11).Reussite;
        double avec = Option(Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, scene.Append(Joueur("B", 4, "fige", Pos(bu, bv))).ToArray())).Notes("A", 7),
            "passe_sol", 11).Reussite;
        return (sans, avec);
    }

    private static string Pos(double u, double v) => "[" + u.ToString("0.###", Invariant) + ", " + v.ToString("0.###", Invariant) + "]";

    // ------------------------------------------------------------------ [0] le temps du ballon, partagé avec la Physique

    [Fact(DisplayName = "Ligne lue au temps [0], R12, R52 : la trajectoire prévue est celle de la frappe sans erreur (départ 12,0847 ; 13,7028 ; 15,3819 m/s pour 10, 15, 20 m) ; le ballon atteint D après 0,957 ; 1,345 ; 1,638 (19,21 m) ; 1,689 s. Un seul exemplaire du calcul (RoulementDuBallon, dans l'État), lu par la Décision et par la Physique")]
    public void LigneAuTemps_TempsDuBallon()
    {
        ReglagesDeLaLigne r = Ligne();
        foreach ((double d, double depart, double arrivee) in new[] { (10.0, 12.0847, 0.957), (15.0, 13.7028, 1.345), (17.0, 14.367, 1.488), (19.21, 15.112, 1.638), (20.0, 15.3819, 1.689) })
        {
            TrajectoireAuSol t = r.Roulement.TrajectoirePrevue(d, r.VitesseArrivee, r.VitesseMax);
            Assert.Equal(depart, t.VitesseDeDepart, 3);
            Assert.Equal(arrivee, t.TempsDArrivee, 3);
            Assert.Equal(d, t.DistanceDArrivee);
            // Les points de fin de pas : tous avant D, un tous les dixièmes de seconde.
            Assert.All(t.Points, q => Assert.True(q.Distance < d));
            for (int k = 0; k < t.Points.Count; k++) Assert.Equal((k + 1) * 0.1, t.Points[k].Temps, 9);
        }
    }

    [Fact(DisplayName = "Ligne lue au temps [0], correction du 2026-12-15 : receveur aux attributs 50 au point visé, la rencontre W est un point Q_k : passe de 10 m, Q_8 à 8,56 m du passeur ; de 19,21 m (S55), Q_13 à 16,01 m, 3,20 m devant le receveur ; de 20 m, Q_13 à 16,28 m. Les points lus sont un tous les centièmes de seconde jusqu'à l'arrivée et le dernier de chaque pas est Q_k : 95, 163 et 168 points (programme)")]
    public void LigneAuTemps_0_RencontreEtPointsLus()
    {
        ReglagesDeLaLigne r = Ligne();
        foreach ((double d, double w, int lus, double tw) in new[] { (10.0, 8.56, 95, 0.8), (19.21, 16.01, 163, 1.3), (20.0, 16.28, 168, 1.3) })
        {
            PassePrevue passe = Passe(0, 0, d, 0);
            Assert.Equal(w, passe.Rencontre.U, 2);
            Assert.Equal(0.0, passe.Rencontre.V, 9);
            Assert.Equal(passe.Rencontre.U, passe.Rencontre.S, 9);
            // W est un point Q_k : le ballon y est à la fin d'un pas.
            Assert.Contains(passe.Trajectoire.Points, q => Math.Abs(q.Distance - passe.Rencontre.S) < 1e-9 && Math.Abs(q.Temps - tw) < 1e-9);
            IReadOnlyList<(double Temps, double Distance)> points = passe.PointsLus(r);
            Assert.Equal(lus, points.Count);
            for (int k = 0; k < points.Count; k++) Assert.Equal((k + 1) * 0.01, points[k].Temps, 9);
            // Tous les dixièmes points sont les Q_k de la trajectoire prévue.
            foreach ((double t, double s) in passe.Trajectoire.Points)
                Assert.Contains(points, p => Math.Abs(p.Temps - t) < 1e-9 && Math.Abs(p.Distance - s) < 1e-9);
            Assert.All(points, p => Assert.True(p.Distance < d));
        }
        Assert.Equal(10, LaLigneDePasse.LecturesParPas);
    }

    // ------------------------------------------------------------------ [1] receveur marqué

    [Fact(DisplayName = "Ligne lue au temps [1], receveur marqué (reposé le 2026-12-15) : porteur en (60 ; 0), partenaires en (75 ; 12) et (75 ; −12), un adversaire 1,5 m derrière (75 ; −12), dans le prolongement de la passe : f vers lui = 0 (retard 0,788 s ; il valait 1 jusqu'au 15), mais le terme de réception (0,625) retire 0,125 de p ; sa note (0,0925) reste sous celle de l'autre passe (0,1119) ; sur vingt graines, qualite_decision 90, la première passe va vers (75 ; 12)")]
    public void LigneAuTemps_1_ReceveurMarque()
    {
        double l = Math.Sqrt(15.0 * 15.0 + 12.0 * 12.0);
        double mu = 75.0 + 1.5 * 15.0 / l, mv = -12.0 - 1.5 * 12.0 / l;
        (double f, double retard) = LaLigneDePasse.FermetureDUnAdversaire(Ligne(), Passe(60, 0, 75, -12), A50(mu, mv));
        Assert.Equal((0.0, 0.788), (f, Math.Round(retard, 3)));
        // La lecture d'avant le 15 : la clause « à l'arrivée, le receveur » la fermait.
        Assert.Equal(1.0, LaLigneDePasse.FermetureDUnAdversaireJusquaD(Ligne(), 60, 0, 75, -12, 75, -12, A50(mu, mv)).F);

        string racine = Essai("\"A\"", Tenu("A", 7), 6,
            Joueur("A", 7, "libre", "[60, 0]", "{\"qualite_decision\": 90}"), Joueur("A", 10, "fige", "[75, 12]"), Joueur("A", 11, "fige", "[75, -12]"),
            Joueur("B", 4, "fige", Pos(mu, mv)));
        IReadOnlyList<NoteDOption> notes = Poser("essai", racine).Notes("A", 7);
        Assert.Equal(0.125, Reglages().PassePertePression * 0.625, 9);
        // Au millimètre près : la scène pose le marqueur au millimètre, l'état au centimètre.
        Assert.Equal(Option(notes, "passe_sol", 10).Reussite - 0.125, Option(notes, "passe_sol", 11).Reussite, 3);
        Note(0.1119, notes, "passe_sol", 10);
        Note(0.0925, notes, "passe_sol", 11);
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement passe = PremierGeste(Jouer(racine, "essai", graine))!;
            Assert.Equal(("passe", "10"), (passe.Genre, Champ(passe, "vise")));
        }
    }

    // ------------------------------------------------------------------ [2] défenseur loin

    [Fact(DisplayName = "Ligne lue au temps [2], défenseur loin : passe de 20 m, un adversaire à 6 m du milieu de la ligne : f = 0, pr = 0 (loin de W et du receveur), et les notes sont exactement celles de la scène sans lui")]
    public void LigneAuTemps_2_DefenseurLoin()
    {
        (double f, double retard) = F(20, 0, A50(10, 6));
        Assert.Equal(0.0, f);
        Assert.True(retard > Ligne().Marge);

        IReadOnlyList<NoteDOption> sans = Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[60, 0]"))).Notes("A", 7);
        IReadOnlyList<NoteDOption> avec = Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[60, 0]"),
            Joueur("B", 4, "fige", "[50, 6]"))).Notes("A", 7);
        Assert.Equal(sans.Select(n => (n.Option, n.Partenaire, n.Note)), avec.Select(n => (n.Option, n.Partenaire, n.Note)));
    }

    // ------------------------------------------------------------------ [3] et [4] plus courte, plus rapide

    [Fact(DisplayName = "Ligne lue au temps [3], plus courte (reposé le 2026-12-15) : adversaire au milieu de la ligne, à 1 m d'elle, en amont de W ; passe de 10 m, adversaire en (5 ; 1) : retard 0,277 s, f = 0,0769 ; de 20 m, adversaire en (10 ; 1) : retard −0,014 s, f = 1 : la plus courte est jugée plus sûre (test de sens (f))")]
    public void LigneAuTemps_3_PlusCourte()
    {
        (double f10, double e10) = F(10, 0, A50(5, 1));
        (double f20, double e20) = F(20, 0, A50(10, 1));
        Assert.True(f10 < f20);
        Assert.Equal((0.0769, 0.277), (Math.Round(f10, 4), Math.Round(e10, 3)));
        Assert.Equal((1.0, -0.014), (f20, Math.Round(e20, 3)));
        // L'adversaire est en amont de W dans les deux passes.
        Assert.True(5.0 < Passe(0, 0, 10, 0).Rencontre.S && 10.0 < Passe(0, 0, 20, 0).Rencontre.S);
    }

    [Fact(DisplayName = "Ligne lue au temps [4], plus rapide (reposé le 2026-12-15) : passe de 20 m, adversaire en (10 ; 1) ; passe.vitesse_arrivee à 9 (le fichier) : f = 1 (retard −0,014 s) ; à 12 (changée par le test, pas dans le fichier) : f = 0,6040 (retard 0,119 s) : la plus rapide est jugée plus sûre (test de sens (f))")]
    public void LigneAuTemps_4_PlusRapide()
    {
        Assert.Equal(9.0, Ligne().VitesseArrivee);
        (double f9, double e9) = F(20, 0, A50(10, 1), Ligne(9.0));
        (double f12, double e12) = F(20, 0, A50(10, 1), Ligne(12.0));
        Assert.True(f12 < f9);
        Assert.Equal((1.0, -0.014), (f9, Math.Round(e9, 3)));
        Assert.Equal((0.6040, 0.119), (Math.Round(f12, 4), Math.Round(e12, 3)));
    }

    // ------------------------------------------------------------------ [5] dans ses jambes

    [Fact(DisplayName = "Ligne lue au temps [5], dans ses jambes (inchangé le 2026-12-15) : un adversaire à 3 m devant le passeur, à 0,3 m de la ligne (au plus controle.rayon_surpris) : f = 1. À 0,5, 1 et 1,5 m, il est jugé inoffensif (f = 0) : le ballon passe avant sa réaction (fidèle à R58, signalé par la spécification)")]
    public void LigneAuTemps_5_DansSesJambes()
    {
        (double f, double retard) = F(20, 0, A50(3, 0.3));
        Assert.Equal(1.0, f);
        Assert.True(double.IsNaN(retard));
        foreach (double h in new[] { 0.5, 1.0, 1.5 })
            Assert.Equal(0.0, F(20, 0, A50(3, h)).F);
    }

    // ------------------------------------------------------------------ [6] le sens

    [Fact(DisplayName = "Ligne lue au temps [6], sens : un adversaire au milieu d'une passe de 20 m, de 0,5 à 6 m de la ligne par pas de 0,25 m : f ne monte jamais quand il s'éloigne ; 1 à 1 m (test 3 reposé), 0 à 2 m et à 6 m (programme, corrigé le 2026-12-15)")]
    public void LigneAuTemps_6_Sens()
    {
        double avant = double.PositiveInfinity;
        for (int k = 0; k <= 22; k++)
        {
            double h = 0.5 + 0.25 * k;
            double f = F(20, 0, A50(10, h)).F;
            Assert.True(f <= avant, $"À {h} m de la ligne, f = {f} monte (avant : {avant})");
            avant = f;
        }
        Assert.Equal(1.0, F(20, 0, A50(10, 1.0)).F);
        Assert.Equal(0.0, F(20, 0, A50(10, 2.0)).F);
        Assert.Equal(0.0, F(20, 0, A50(10, 6.0)).F);
    }

    // ------------------------------------------------------------------ [7] le marqueur qui suit (remplacé le 2026-12-15)

    [Fact(DisplayName = "Ligne lue au temps [7], marqueur qui suit (remplacé le 2026-12-15) : receveur en (20 ; 0), D en (22 ; 0), adversaire en (20 ; 1,5) : f = 0 (retard 0,523 s) et pr_X = 0,625 (1 − 1,5 / 4) : il conteste la réception, il ne coupe pas la passe. Dans une scène (porteur en (40 ; 0), receveur figé en (60 ; 0), adversaire figé en (60 ; 1,5)), p baisse de passe.perte_pression × 0,625 = 0,125")]
    public void LigneAuTemps_7_MarqueurQuiSuit()
    {
        (double f, double retard) = LaLigneDePasse.FermetureDUnAdversaire(Ligne(), Passe(0, 0, 22, 0, 20, 0), A50(20, 1.5));
        Assert.Equal((0.0, 0.523), (f, Math.Round(retard, 3)));

        string[] scene = { Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[60, 0]") };
        double sans = Option(Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, scene)).Notes("A", 7), "passe_sol", 10).Reussite;
        double avec = Option(Poser("essai", Essai("\"A\"", Tenu("A", 7), 3, scene.Append(Joueur("B", 4, "fige", "[60, 1.5]")).ToArray())).Notes("A", 7),
            "passe_sol", 10).Reussite;
        Assert.Equal(Reglages().PassePertePression * 0.625, sans - avec, 9);
    }

    [Fact(DisplayName = "Ligne lue au temps, derrière le receveur (nouveau le 2026-12-15) : receveur en (20 ; 0) = D, un adversaire sur la ligne 1 m derrière, en (21 ; 0) : f = 0 (retard 0,792 s). Avant le 15 il la fermait (f = 1, retard −0,989 s à l'arrivée), par la clause « à l'arrivée, le receveur » et non par « dans ses jambes » : il est à 1 m du segment [ballon, D]")]
    public void LigneAuTemps_DerriereLeReceveur()
    {
        (double f, double retard) = F(20, 0, A50(21, 0));
        Assert.Equal((0.0, 0.792), (f, Math.Round(retard, 3)));
        (double fD, double eD) = LaLigneDePasse.FermetureDUnAdversaireJusquaD(Ligne(), 0, 0, 20, 0, 20, 0, A50(21, 0));
        Assert.Equal((1.0, -0.989), (fD, Math.Round(eD, 3)));
        Assert.Equal(1.0, Placement.DistanceAuSegment(21, 0, 0, 0, 20, 0), 9);
    }

    // ------------------------------------------------------------------ [8] les passes lobées

    [Fact(DisplayName = "Ligne lue au temps [8], passes lobées inchangées : porteur en (40 ; 0), partenaire à 30 m en (70 ; 0), un adversaire en (68 ; 2,5), qui gêne la réception de la lobée et ferme la passe au sol ; la note de la passe lobée est la même avec la ligne lue à l'ancienne et au temps ; celle de la passe au sol, non")]
    public void LigneAuTemps_8_LobeesInchangees()
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[40, 0]"), Joueur("A", 10, "fige", "[70, 0]"),
            Joueur("B", 4, "fige", "[68, 2.5]"));
        IReadOnlyList<NoteDOption> auTemps = Poser("essai", racine).Notes("A", 7);
        IReadOnlyList<NoteDOption> aLAncienne = Poser("essai", racine, ligneDAvant: true).Notes("A", 7);
        Assert.Equal(Option(aLAncienne, "passe_lobee", 10).Note, Option(auTemps, "passe_lobee", 10).Note);
        Assert.Equal(Option(aLAncienne, "passe_lobee", 10).Reussite, Option(auTemps, "passe_lobee", 10).Reussite);
        Assert.True(Option(auTemps, "passe_lobee", 10).Reussite < Reglages().LobeeReussiteBase - Reglages().LobeePerteParMetre * 30.0, "L'adversaire doit gêner la lobée");
        Assert.NotEqual(Option(aLAncienne, "passe_sol", 10).Note, Option(auTemps, "passe_sol", 10).Note);
    }

    // ------------------------------------------------------------------ [9] réglage refusé

    private static void EcrireReglage(string racine, string nom, string valeur)
    {
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    [Fact(DisplayName = "Ligne lue au temps [9], réglage refusé : passe.marge_ligne à 0, négative ou au-dessus de 1 : le match est refusé avant de jouer, en français, le message nomme le réglage et dit quoi corriger ; 0,1 et 1 sont admis")]
    public void LigneAuTemps_9_ReglageRefuse()
    {
        foreach (string valeur in new[] { "0", "-0.3", "1.01" })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, "passe.marge_ligne", valeur);
            ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(racine, "essai"));
            Assert.Contains("Le réglage « passe.marge_ligne »", e.Message);
            Assert.Contains("plus grand que 0 et au plus 1", e.Message);
            Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json", e.Message);
        }
        foreach (string valeur in new[] { "0.1", "1" })
        {
            string racine = Essai("\"A\"", Tenu("A", 7), 3, Joueur("A", 7, "libre", "[50, 0]"));
            EcrireReglage(racine, "passe.marge_ligne", valeur);
            Assert.IsType<Fin>(Jouer(racine, "essai")[^1]);
        }
    }

    // ------------------------------------------------------------------ [10] non-régression

    private static Valeur ReferencesAvantLaLigne() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-ligne.json")));

    /// <summary>Une copie des données avec B4 de S12 et S13 à sa place d'avant, faite une fois, jamais écrite après.</summary>
    private static readonly Lazy<string> SituationsDAvantLaLigne = new(() => Depot.AvecLesSituationsDAvantLaLigne(Depot.CopieDesDonnees()));

    [Fact(DisplayName = "Ligne lue au temps [10], non-régression : avec la ligne lue à l'ancienne (MoteurAgents.LigneDePasseALAncienne, hors du fichier de réglages) et B4 de S12 et S13 à sa place d'avant, les 65 situations retrouvent l'empreinte d'avant la tâche 2.2f (tests/references/empreintes-avant-ligne.json)")]
    public void LigneAuTemps_10_NonRegression_Situations()
    {
        var donnees = new DonneesDuJeu(SituationsDAvantLaLigne.Value);
        Valeur situations = ReferencesAvantLaLigne().Chercher("situations")!;
        Assert.Equal(65, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            // Tâche 2.2g : ces empreintes datent aussi d'avant le contrôle raté physique : le moteur rejoue le contrôle d'avant.
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par la ligne d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Ligne lue au temps [10], non-régression : avec la ligne lue à l'ancienne, les quatre matchs de référence retrouvent l'empreinte d'avant la tâche 2.2f (aff5.c431.55b8 pour la graine 42)")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    public void LigneAuTemps_10_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLaLigne().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        // Tâche 2.2g : ces empreintes datent aussi d'avant le contrôle raté physique : le moteur rejoue le contrôle d'avant.
            var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, LigneDePasseALAncienne = true, ControleALAncienne = Depot.ControleDAvant, ReceveurViseALAncienne = true, SansProtectionDeLAxe = true, SansAnticipation = true, LectureDuPasseurJusquaD = true };
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(moteur, entree).Last().Ligne).Empreinte);
    }

    // ------------------------------------------------------------------ [11] S12 et S13, test de sens (d)

    [Fact(DisplayName = "Ligne lue au temps [11] et test de sens (d), S12 et S13 (recalées le 13, S12 de nouveau le 2026-12-15) : S12, B4 du 13 en (66,78 ; −6,90) : retard 0,258 s, f = 0,1387, l'attendu tombait ; B4 recalé en (66,76 ; −6,93) : retard 0,289 s, f vers A11 = 0,0375, vers A10 = 0, notes 0,1119 (A10) et 0,1090 (A11) ; à 90 de qualité de décision, la passe va vers A10 sur vingt graines ; à 10, vers A11 sur une part des vingt (0,35 annoncé). S13, B4 en (45,5 ; 1,01) : W de A10 en (50,71 ; 0), retard 0,172 s, f = 0,4270, pr = 0 ; cran 1 il garde le ballon, cran 5 il passe")]
    public void LigneAuTemps_11_S12_S13()
    {
        ReglagesDeLaLigne r = Ligne();
        (double f13, double e13) = LaLigneDePasse.FermetureDUnAdversaire(r, Passe(60, 0, 75, -12), A50(66.78, -6.90));
        Assert.Equal((0.1387, 0.258), (Math.Round(f13, 4), Math.Round(e13, 3)));
        (double f11, double e11) = LaLigneDePasse.FermetureDUnAdversaire(r, Passe(60, 0, 75, -12), A50(66.76, -6.93));
        Assert.Equal((0.0375, 0.289), (Math.Round(f11, 4), Math.Round(e11, 3)));
        Assert.Equal(0.0, LaLigneDePasse.FermetureDUnAdversaire(r, Passe(60, 0, 75, 12), A50(66.76, -6.93)).F);
        IReadOnlyList<NoteDOption> notes = Poser("s12-qualite-90").Notes("A", 7);
        Note(0.1119, notes, "passe_sol", 10);
        Note(0.1090, notes, "passe_sol", 11);

        PassePrevue versA10 = Passe(38, 0, 53, 0);
        Assert.Equal((50.71, 0.0), (Math.Round(versA10.Rencontre.U, 2), Math.Round(versA10.Rencontre.V, 2)));
        (double fs13, double es13) = LaLigneDePasse.FermetureDUnAdversaire(r, versA10, A50(45.5, 1.01));
        Assert.Equal((0.4270, 0.172), (Math.Round(fs13, 4), Math.Round(es13, 3)));
        // pr = 0 : B4 à 5,31 m de W et à plus de 4 m de A10 ; p = 0,6465 (programme).
        Assert.Equal(0.6465, Option(Poser("s13-risque-5").Notes("A", 7), "passe_sol", 10).Reussite, 4);

        int versA11 = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Assert.Equal("passe>10:sol", Nom(PremierGeste(Jouer(Depot.Racine, "s12-qualite-90", graine))));
            string nom = Nom(PremierGeste(Jouer(Depot.Racine, "s12-qualite-10", graine)));
            Assert.Contains(nom, new[] { "passe>10:sol", "passe>11:sol" });
            if (nom == "passe>11:sol") versA11++;
        }
        Assert.InRange(versA11, 1, 19);
        Assert.Null(PremierGeste(Jouer(Depot.Racine, "s13-risque-1")));
        Assert.Equal("passe>10:sol", Nom(PremierGeste(Jouer(Depot.Racine, "s13-risque-5"))));
    }

    // ------------------------------------------------------------------ correction du 2026-12-15 : tests de sens (a) à (g)

    private static Valeur ReferencesAvantLePasseur() =>
        Valeur.LireJson(File.ReadAllText(Depot.Chemin("tests", "references", "empreintes-avant-passeur.json")));

    private static MoteurAgents MoteurJusquaD() => new(Moteurs.ReglagesTactiquesNonLus) { SansTacleNiDribble = true, SansAccesAuPointDeCadrage = true, SansJeuDeTete = true, SansTirDeRepli = true, LectureDuPasseurJusquaD = true };

    [Fact(DisplayName = "Lecture du passeur (a), non-régression : avec la lecture d'avant le 2026-12-15 (MoteurAgents.LectureDuPasseurJusquaD, hors du fichier de réglages : jusqu'à D, aux Q_k, avec la clause « à l'arrivée », sans terme de réception ; R104 sur les Q_k) et B4 de S12 remis en (66,78 ; −6,90), les 87 situations retrouvent l'empreinte d'avant (tests/references/empreintes-avant-passeur.json, relevées avant le code) ; le jeu ne règle jamais l'interrupteur")]
    public void LecturePasseur_a_NonRegression_Situations()
    {
        Assert.False(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus).LectureDuPasseurJusquaD);
        var donnees = new DonneesDuJeu(Depot.SituationsDAvantLePasseur.Value);
        Valeur situations = ReferencesAvantLePasseur().Chercher("situations")!;
        Assert.Equal(87, situations.Champs.Count);
        var ecarts = new List<string>();
        foreach (Champ c in situations.Champs)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, MoteurJusquaD(), donnees.LireSituation(c.Nom), 1);
            string obtenue = ((Fin)JournalDuMatch.Jouer(MoteurJusquaD(), entree).Last().Ligne).Empreinte;
            if (obtenue != c.Valeur.EnTexte()) ecarts.Add($"{c.Nom} : {c.Valeur.EnTexte()} attendue, {obtenue} obtenue");
        }
        Assert.True(ecarts.Count == 0, "Situations changées par la lecture d'avant : " + string.Join(" ; ", ecarts));
    }

    [Theory(DisplayName = "Lecture du passeur (a), non-régression : avec la lecture d'avant le 2026-12-15, les matchs des graines 1, 42, 43, 2026 et 18 retrouvent l'empreinte d'avant (2b41.e54a.fa97 pour la 42, bdb3.d5a0.2942 pour la 18) ; avec la correction, le match 42 en a une autre")]
    [InlineData(1L)]
    [InlineData(42L)]
    [InlineData(43L)]
    [InlineData(2026L)]
    [InlineData(18L)]
    public void LecturePasseur_a_NonRegression_Matchs(long graine)
    {
        string attendue = ReferencesAvantLePasseur().Chercher("graines")!.Chercher(graine.ToString(Invariant))!.EnTexte();
        if (graine == 42) Assert.Equal("2b41.e54a.fa97", attendue);
        if (graine == 18) Assert.Equal("bdb3.d5a0.2942", attendue);
        EntreeDuMatch entree = PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Entree(graine, false);
        Assert.Equal(attendue, ((Fin)JournalDuMatch.Jouer(MoteurJusquaD(), entree).Last().Ligne).Empreinte);
        if (graine == 42) Assert.NotEqual(attendue, ((Fin)JournalDuMatch.Jouer(Moteur(), entree).Last().Ligne).Empreinte);
    }

    [Fact(DisplayName = "Lecture du passeur (b), entre W et le receveur : scène de S55 (porteur (40 ; 0), receveur A10 (59,21 ; 0), W en (56,01 ; 0)). Adversaire en (59 ; 0), 0,21 m devant A10 : son seul point à temps est entre W et D, f = 0 (retard 0,432 s). En (57,61 ; 0) : il était « dans ses jambes » (f = 1) ; il ne l'est plus, et le point lu juste avant W lui rend f = 0,9971 (retard 0,001 s)")]
    public void LecturePasseur_b_EntreWEtLeReceveur()
    {
        PassePrevue s55 = Passe(40, 0, 59.21, 0);
        Assert.Equal(56.01, s55.Rencontre.U, 2);
        (double f59, double e59) = LaLigneDePasse.FermetureDUnAdversaire(Ligne(), s55, A50(59, 0));
        Assert.Equal((0.0, 0.432), (f59, Math.Round(e59, 3)));
        (double f57, double e57) = LaLigneDePasse.FermetureDUnAdversaire(Ligne(), s55, A50(57.61, 0));
        Assert.Equal((0.9971, 0.001), (Math.Round(f57, 4), Math.Round(e57, 3)));
        (double fD, double eD) = LaLigneDePasse.FermetureDUnAdversaireJusquaD(Ligne(), 40, 0, 59.21, 0, 59.21, 0, A50(57.61, 0));
        Assert.Equal(1.0, fD);
        Assert.True(double.IsNaN(eD));
    }

    [Fact(DisplayName = "Lecture du passeur (c), terme de réception : passe de 19,21 m de (60 ; 0) vers A11 (75 ; −12) ; un marqueur dans le prolongement, derrière A11, à 1,5 / 2 / 3 / 4 / 5 / 6 m : f = 0 à chaque place, et p baisse de passe.perte_pression × pr_X, pr_X = 0,625 / 0,5 / 0,25 / 0 / 0 / 0 : jamais en hausse quand il s'éloigne, nulle au-delà de 4 m de W et de A11 (programme)")]
    public void LecturePasseur_c_TermeDeReception()
    {
        double l = Math.Sqrt(15.0 * 15.0 + 12.0 * 12.0);
        double avant = double.PositiveInfinity;
        foreach ((double h, double pr) in new[] { (1.5, 0.625), (2.0, 0.5), (3.0, 0.25), (4.0, 0.0), (5.0, 0.0), (6.0, 0.0) })
        {
            double mu = 75.0 + h * 15.0 / l, mv = -12.0 - h * 12.0 / l;
            Assert.Equal(0.0, LaLigneDePasse.FermetureDUnAdversaire(Ligne(), Passe(60, 0, 75, -12), A50(mu, mv)).F);
            (double sans, double avec) = ReussiteVersA11(mu, mv);
            double lu = (sans - avec) / Reglages().PassePertePression;
            // Au millimètre près : la scène pose le marqueur au millimètre, l'état au centimètre.
            Assert.True(Math.Abs(lu - pr) < 0.002, $"Marqueur à {h} m : pr_X lu {lu}, attendu {pr}");
            Assert.True(lu <= avant);
            avant = lu;
        }
    }

    /// <summary>Les cas des tests de sens (e) et (g) : la passe, l'adversaire, et les retards du programme aux Q_k et au centième.</summary>
    private static IEnumerable<(string Nom, PassePrevue Passe, AdversaireDeLaLigne A, ReglagesDeLaLigne R, double Qk, double Centieme, double Tolerance)> CasDuPasDeCalcul()
    {
        ReglagesDeLaLigne r9 = Ligne(), r12 = Ligne(12.0);
        yield return ("S55, B5 (54 ; 3), réaction 0,7", Passe(40, 0, 59.21, 0), A50(54, 3), r9, 0.5397, 0.5356, 0.005);
        yield return ("S56, B5 (54 ; 1,46), réaction 0,8", Passe(40, 0, 59.21, 0), A50(54, 1.46) with { Reaction = 0.8 }, r9, 0.1799, 0.1625, 0.005);
        yield return ("S56 fort, B5 (54 ; 1,99), réaction 0,6", Passe(40, 0, 59.21, 0), A50(54, 1.99) with { Reaction = 0.6 }, r9, 0.1832, 0.1729, 0.005);
        yield return ("S12, B4 du 13 (66,78 ; −6,90)", Passe(60, 0, 75, -12), A50(66.78, -6.90), r9, 0.2866, 0.2584, 0.005);
        yield return ("S13, B4 (45,5 ; 1,01)", Passe(38, 0, 53, 0), A50(45.5, 1.01), r9, 0.1719, 0.1719, 0.005);
        yield return ("test 3, 10 m, adversaire (5 ; 1)", Passe(0, 0, 10, 0), A50(5, 1), r9, 0.4848, 0.2769, 0.02);
        yield return ("tests 3 et 4, 20 m, (10 ; 1), 9 m/s", Passe(0, 0, 20, 0), A50(10, 1), r9, 0.1947, -0.0140, 0.02);
        yield return ("test 4, 20 m, (10 ; 1), 12 m/s", Passe(0, 0, 20, 0, r: r12), A50(10, 1), r12, 0.1848, 0.1188, 0.02);
    }

    [Fact(DisplayName = "Lecture du passeur (e), le centième ne lit jamais plus tard que les Q_k : sur S55, S56, S56 fort, S12 (B4 du 13), S13 et les tests 3 et 4, le retard lu aux points lus est au plus celui lu aux seuls Q_k, et les deux sont ceux du programme (table « Correction du tour 2 »)")]
    public void LecturePasseur_e_CentiemeEtQk()
    {
        foreach ((string nom, PassePrevue passe, AdversaireDeLaLigne a, ReglagesDeLaLigne r, double qk, double centieme, _) in CasDuPasDeCalcul())
        {
            double auxQk = Retard(passe, a, 1, r), auCentieme = Retard(passe, a, LaLigneDePasse.LecturesParPas, r);
            Assert.True(auCentieme <= auxQk, $"{nom} : {auCentieme} au centième, {auxQk} aux Q_k");
            Assert.True(Math.Abs(auxQk - qk) < 0.00005 && Math.Abs(auCentieme - centieme) < 0.00005,
                $"{nom} : aux Q_k {auxQk:0.0000} (programme {qk:0.0000}), au centième {auCentieme:0.0000} (programme {centieme:0.0000})");
        }
    }

    [Fact(DisplayName = "Lecture du passeur (f), le sens des tests 3 et 4 : f(12 m/s) < f(9 m/s) sur la passe de 20 m ; f(10 m) < f(20 m) avec l'adversaire au milieu, à 1 m de la ligne")]
    public void LecturePasseur_f_Sens()
    {
        Assert.True(F(20, 0, A50(10, 1), Ligne(12.0)).F < F(20, 0, A50(10, 1), Ligne(9.0)).F);
        Assert.True(F(10, 0, A50(5, 1)).F < F(20, 0, A50(10, 1)).F);
    }

    [Fact(DisplayName = "Lecture du passeur (g), le pas de calcul : au millième de seconde au lieu du centième, le retard bouge de moins de 0,005 s pour S55, S56, S56 fort, S12 et S13 ; de moins de 0,02 s pour les trois cas des tests 3 et 4, où l'adversaire est exactement à controle.rayon de la ligne (précision du CEO du 2026-12-15)")]
    public void LecturePasseur_g_PasDeCalcul()
    {
        foreach ((string nom, PassePrevue passe, AdversaireDeLaLigne a, ReglagesDeLaLigne r, _, _, double tolerance) in CasDuPasDeCalcul())
        {
            double auCentieme = Retard(passe, a, LaLigneDePasse.LecturesParPas, r), auMillieme = Retard(passe, a, 100, r);
            Assert.True(Math.Abs(auCentieme - auMillieme) < tolerance, $"{nom} : {auCentieme:0.0000} au centième, {auMillieme:0.0000} au millième");
        }
    }
}

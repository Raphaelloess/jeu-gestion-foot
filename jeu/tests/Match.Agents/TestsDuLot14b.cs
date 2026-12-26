using System.Globalization;
using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 14b « étalonnage de la précision » (décision de Raphaël du 2026-12-23 ; LISEZMOI, section « Lot 14b ») : UN
/// coefficient, « tir.coefficient_dispersion_match », multiplie en match les deux écarts-types de la dispersion du tir
/// (R131). Il est ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts : valeur sans source publiée. La recherche
/// qui l'a fixé est gardée dans specs/moteur-de-match/calculs/etalonnage_de_la_precision/.
///
/// Ce que ces tests prouvent : l'interrupteur (éteint par défaut, à part des quatre règles du lot 14), le réglage (lu,
/// contrôlé, marqué, et égal à ce que la recherche a retenu), la loi (seul le niveau bouge : v^0,505 et v^2,06, le
/// cou-de-pied, le pied faible, la montée et E restent), la trajectoire d'une frappe à tirages imposés, un match
/// (éteint = l'empreinte d'avant ; coefficient 1 = l'empreinte d'avant ; sans R131 = aucun effet ; la Décision et la
/// Physique lisent le même coefficient) et les commandes (« match », « rejouer », « lot --differencie »).
/// AUCUN test sur un nombre de buts, de tirs ou de tirs cadrés d'un match : des signaux, jamais des cibles. Les tests de
/// comportement imposent leur coefficient (2,5 ou 3) : ils ne dépendent pas de la valeur étalonnée du fichier.
/// </summary>
public class TestsDuLot14b
{
    private const string Nom = "tir.coefficient_dispersion_match";
    private const string Marque = "ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts, valeur sans source publiée";

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    /// <summary>Les réglages du fichier, avec ce coefficient à la place du sien.</summary>
    private static ReglagesDuMoteur Avec(ReglagesDuMoteur r, double coefficient) =>
        new(r.ParNom.Select(x => KeyValuePair.Create(x.Key, x.Key == Nom ? coefficient : x.Value)));

    private static ReglagesDuMoteur ReglagesDuFichier() => PreparationDuMatch.Preparer(Depot.Racine, "agents", "base").Reglages;

    /// <summary>Un tireur de la scène S148 (B10, technique du tir 50), lu sur une photo : le modèle du tir ne lit que ses attributs.</summary>
    private static readonly Lazy<JoueurVu> Tireur = new(() =>
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        _ = JournalDuMatch.Jouer(m, CommandeSituation.Entree(donnees, m, donnees.LireSituation("s148"), 1)).ToList();
        return photos[1].Joueurs.Single(j => j.Equipe == "B" && j.Numero == 10);
    });

    private static ModeleDuTir Modele(double coefficient, bool etalonne, bool r131 = true) =>
        new(new LecteurDeReglages(Avec(ReglagesDuFichier(), coefficient)))
        {
            AvecDispersionDuTir = r131, AvecPiedDuTir = true, AvecFrappeQuiMonte = true, AvecPrecisionEtalonnee = etalonne,
        };

    // ================================================================== l'interrupteur

    [Fact(DisplayName = "Lot 14b, interrupteur : l'étalonnage de la précision est éteint par défaut dans le jeu ; « AvecLot14 » (l'option --avec-lot-14) ne l'allume pas et l'éteindre ne le touche pas ; il n'est ni dans les quatre règles du lot 14 (liste, noms, « une règle allumée »), ni dans « Allumes » ; allumé, il règle le modèle du tir (et R200 reste réglée à part) ; aucune situation ne peut l'allumer (aucun nom de règle nouveau)")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecPrecisionEtalonnee);
        m.AvecLot14 = true;
        Assert.False(m.AvecPrecisionEtalonnee);
        m.AvecPrecisionEtalonnee = true;
        Assert.True(m.AvecLot14);
        m.AvecLot14 = false;
        Assert.True(m.AvecPrecisionEtalonnee);

        Assert.False(InterrupteursDuLot14.Eteints.PrecisionEtalonnee);
        Assert.False(InterrupteursDuLot14.Allumes.PrecisionEtalonnee);
        var seul = new InterrupteursDuLot14(PrecisionEtalonnee: true);
        Assert.False(seul.UneRegleAllumee);
        Assert.Equal("", seul.Noms());
        Assert.Equal(new[] { "R198", "R199", "R200", "R201" }, seul.Liste().Select(x => x.Nom));
        Assert.DoesNotContain(seul.Liste(), x => x.Allumee);

        ModeleDuTir modele = Modele(2.5, etalonne: false);
        seul.Regler(modele);
        Assert.True(modele.AvecPrecisionEtalonnee);
        Assert.False(modele.AvecPressionDeFace);
        InterrupteursDuLot14.Allumes.Regler(modele);
        Assert.False(modele.AvecPrecisionEtalonnee);
        Assert.True(modele.AvecPressionDeFace);

        Assert.DoesNotContain(MoteurAgents.ReglesQuOnPeutAllumer, n => n.Contains("precision") || n.Contains("etalonn"));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
    }

    // ================================================================== le réglage

    [Fact(DisplayName = "Lot 14b, réglage : « tir.coefficient_dispersion_match » est dans agents.json, plus grand que 0, sans unité, et son mécanisme commence par « ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts, valeur sans source publiée » ; sa valeur est 8 (calibrage 1, adoptée le 25/12) alors que la recherche gardée dans le dépôt, trace d'histoire, a retenu 4 (ligne « RETENU : k = … » de specs/moteur-de-match/calculs/etalonnage_de_la_precision/recherche-sortie.txt) ; il est dans la liste des noms du moteur et dans celle du lot ; le modèle du tir le demande interrupteur éteint ; zéro, une valeur négative et « pas un nombre » sont refusés, avec le nom du réglage dans le message")]
    public void Reglage()
    {
        ReglageLu lu = new DonneesDuJeu(Depot.Racine).LireReglages("agents", NomsDesReglages.Tous).Valeurs.Single(v => v.Nom == Nom);
        Assert.True(lu.Valeur > 0.0);
        Assert.Equal("sans unité", lu.Unite);
        Assert.StartsWith(Marque, lu.Mecanisme);

        string sortie = File.ReadAllText(Path.Combine(Depot.Racine, "..", "specs", "moteur-de-match", "calculs", "etalonnage_de_la_precision", "recherche-sortie.txt"));
        var retenu = Regex.Match(sortie, @"^RETENU : k = ([\d,]+) ", RegexOptions.Multiline);
        Assert.True(retenu.Success, "recherche-sortie.txt n'a pas de ligne « RETENU : k = … » : la recherche n'a pas abouti, ou son compte rendu a changé de forme.");
        // La recherche a retenu k = 4 (lot 14b, gardée comme trace d'histoire). Le calibrage 1 (25/12) a adopté la dispersion 8 : c'est la
        // valeur du fichier, et le test l'attend ; la recherche, elle, dit toujours 4.
        Assert.Equal(4.0, double.Parse(retenu.Groups[1].Value.Replace(',', '.'), Invariant));
        Assert.Equal(8.0, lu.Valeur);

        Assert.Equal(Nom, ModeleDuTir.ReglageDuCoefficientDeDispersion);
        Assert.Contains(Nom, NomsDesReglages.Tous);
        Assert.Equal(new[] { Nom }, InterrupteursDuLot14.ReglagesLus);

        ReglagesDuMoteur r = ReglagesDuFichier();
        Assert.Equal(lu.Valeur, r.Demander(Nom));
        var lecteur = new LecteurDeReglages(r);
        Assert.Equal(lu.Valeur, new ModeleDuTir(lecteur).CoefficientDeDispersionEnMatch);
        Assert.DoesNotContain(Nom, lecteur.Fermer());

        foreach (double mauvaise in new[] { 0.0, -1.0, double.NaN })
            Assert.Contains(Nom, Assert.ThrowsAny<Exception>(() => new ModeleDuTir(new LecteurDeReglages(Avec(r, mauvaise)))).Message);
        Assert.Equal(0.5, new ModeleDuTir(new LecteurDeReglages(Avec(r, 0.5))).CoefficientDeDispersionEnMatch);
    }

    // ================================================================== la loi : seul le niveau bouge

    [Fact(DisplayName = "Lot 14b, la dispersion (test direct du modèle du tir, coefficient imposé 2,5) : à 14, 18, 23 m/s et à la vitesse maximale du tireur, du pied fort et du pied faible, les deux écarts-types valent exactement 2,5 fois ceux de R131, en largeur comme en hauteur ; la surface de frappe, le facteur E et la montée de R159 ne changent pas ; la loi mesurée reste (le rapport de deux vitesses, le rapport cou-de-pied sur intérieur et le rapport pied faible sur pied fort sont les mêmes avec et sans) ; coefficient 1 : la même dispersion, au bit près ; interrupteur éteint : le coefficient du fichier n'est pas lu ; sans R131 : « tir.erreur_angle » et « tir.erreur_hauteur », inchangés")]
    public void Dispersion_SeulLeNiveauBouge()
    {
        JoueurVu tireur = Tireur.Value;
        const double k = 2.5;
        ModeleDuTir sans = Modele(k, etalonne: false), avec = Modele(k, etalonne: true), aUn = Modele(1.0, etalonne: true);
        Assert.Equal(k, avec.CoefficientDeDispersionEnMatch);
        double vmax = sans.VitesseMaximaleDuTir(tireur);
        foreach (double v in new[] { 14.0, 18.0, 23.0, vmax })
            foreach (string pied in new[] { ModeleDuTir.PiedFort, ModeleDuTir.PiedFaible })
                foreach (double e in new[] { 1.0, 1.5 })
                {
                    DispersionDuTir d0 = sans.Dispersion(tireur, v, pied, e), d1 = avec.Dispersion(tireur, v, pied, e);
                    string cas = $"v = {v.ToString(Invariant)}, pied {pied}, E = {e.ToString(Invariant)}";
                    Assert.True(d1.SigmaH == d0.SigmaH * k, cas + " : σ_h n'est pas 2,5 fois celui de R131");
                    Assert.True(d1.SigmaV == d0.SigmaV * k, cas + " : σ_v n'est pas 2,5 fois celui de R131");
                    Assert.Equal((d0.E, d0.Surface, d0.Montee), (d1.E, d1.Surface, d1.Montee));
                    Assert.True(d0.Montee > 0.0, cas + " : la montée de R159 devrait jouer");
                    Assert.Equal(d0, aUn.Dispersion(tireur, v, pied, e));
                }

        // La loi mesurée : v^0,505 en largeur et v^2,06 en hauteur (deux vitesses à l'intérieur du pied), le cou-de-pied, le pied faible.
        foreach (ModeleDuTir m in new[] { sans, avec })
        {
            DispersionDuTir lent = m.Dispersion(tireur, 14.0, ModeleDuTir.PiedFort, 1.0), ref18 = m.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0);
            Assert.Equal((ModeleDuTir.SurfaceInterieur, ModeleDuTir.SurfaceInterieur), (lent.Surface, ref18.Surface));
            Proche(Math.Pow(14.0 / 18.0, 0.505), lent.SigmaH / ref18.SigmaH, "exposant en largeur", 1e-9);
            Proche(Math.Pow(14.0 / 18.0, 2.06), lent.SigmaV / ref18.SigmaV, "exposant en hauteur", 1e-9);
            DispersionDuTir fort = m.Dispersion(tireur, vmax, ModeleDuTir.PiedFort, 1.0), faible = m.Dispersion(tireur, vmax, ModeleDuTir.PiedFaible, 1.0);
            Assert.Equal(ModeleDuTir.SurfaceCouDePied, fort.Surface);
            Proche(1.225 * Math.Pow(vmax / 18.0, 0.505), fort.SigmaH / ref18.SigmaH, "cou-de-pied, largeur", 1e-9);
            Proche(1.37, faible.SigmaH / fort.SigmaH, "pied faible, largeur (attribut 50)", 1e-9);
            Proche(1.21, faible.SigmaV / fort.SigmaV, "pied faible, hauteur (attribut 50)", 1e-9);
        }
        Proche(2.0, sans.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0).SigmaH, "σ_h de référence", 1e-12);
        Proche(5.0, avec.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0).SigmaH, "σ_h de référence, étalonné à 2,5", 1e-12);
        Proche(1.75, avec.Dispersion(tireur, 18.0, ModeleDuTir.PiedFort, 1.0).SigmaV, "σ_v de référence, étalonné à 2,5", 1e-12);

        // Sans R131 : l'étalonnage n'a rien à multiplier.
        ModeleDuTir vieuxSans = Modele(k, etalonne: false, r131: false), vieuxAvec = Modele(k, etalonne: true, r131: false);
        Assert.Equal(vieuxSans.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.5), vieuxAvec.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.5));
        Assert.Equal((4.0, 3.0), (vieuxAvec.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.5).SigmaH, vieuxAvec.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.5).SigmaV));
    }

    [Fact(DisplayName = "Lot 14b, la trajectoire (la frappe de S81 : du point (94 ; 0) vers le coin droit du tireur, v = +3,16, à ras de terre, à 18 m/s, E = 1, tirage z1 = −1 vers l'extérieur) : sans l'étalonnage, la frappe tourne de 2,0° et franchit la ligne à 3,58 m de l'axe, dans le cadre ; étalonnée à 2,5, elle tourne de 5,0° et franchit à 4,23 m, hors du cadre ; au tirage z1 = 0 les deux frappes franchissent au point visé ; à tirage égal, un coefficient plus grand n'approche jamais la frappe du point visé (coefficients 1 ; 1,5 ; 2,5 ; 4)")]
    public void Trajectoire_LaFrappeDeS81()
    {
        JoueurVu tireur = Tireur.Value;
        const double x0 = 41.5, y0 = 0.0, xDuBut = 52.5, viseY = -3.16, v = 18.0;
        double Franchit(double coefficient, bool etalonne, double z1, out bool cadre)
        {
            DispersionDuTir d = Modele(coefficient, etalonne).Dispersion(tireur, v, ModeleDuTir.PiedFort, 1.0);
            TrajectoireDeTir t = ModeleDuTir.Trajectoire(x0, y0, xDuBut, 1, viseY, 0.0, v, d, z1, 0.0);
            cadre = ModeleDuTir.Cadre(t);
            return t.FranchitY;
        }
        double Attendu(double degres) => (xDuBut - x0) * Math.Tan(Math.Atan2(viseY - y0, xDuBut - x0) + degres * Math.PI / 180.0);

        double sans = Franchit(2.5, false, -1.0, out bool cadreSans), avec = Franchit(2.5, true, -1.0, out bool cadreAvec);
        Proche(Attendu(-2.0), sans, "franchit sans l'étalonnage", 1e-9);
        Proche(Attendu(-5.0), avec, "franchit, étalonné à 2,5", 1e-9);
        Proche(-3.58, sans, "franchit sans l'étalonnage (mètres)", 0.005);
        Proche(-4.23, avec, "franchit, étalonné à 2,5 (mètres)", 0.005);
        Assert.Equal((true, false), (cadreSans, cadreAvec));

        Proche(viseY, Franchit(2.5, true, 0.0, out bool auCentre), "tirage nul", 1e-9);
        Assert.True(auCentre);
        Assert.Equal(Franchit(2.5, false, 0.0, out _), Franchit(2.5, true, 0.0, out _));

        foreach (double z1 in new[] { -2.0, -1.0, 1.0, 2.0 })
        {
            double avant = 0.0;
            foreach (double coefficient in new[] { 1.0, 1.5, 2.5, 4.0 })
            {
                double ecart = Math.Abs(Franchit(coefficient, true, z1, out _) - viseY);
                Assert.True(ecart > avant, $"z1 = {z1.ToString(Invariant)}, coefficient {coefficient.ToString(Invariant)} : l'écart au point visé ({ecart.ToString(Invariant)} m) n'a pas grandi");
                avant = ecart;
            }
        }
    }

    // ================================================================== un match

    private static readonly Lazy<string> RacineDeCinqMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        return racine;
    });

    private sealed record MatchJoue(string Empreinte, MoteurAgents Moteur);

    /// <summary>
    /// Cinq minutes de jeu de la graine 42 sur « base » (dans une copie des données), tout allumé jusqu'au lot 14 compris,
    /// avec ce coefficient à la place de celui du fichier (« rien » : celui du fichier), puis le moteur tel que « regler »
    /// le règle.
    /// </summary>
    private static MatchJoue JouerCinqMinutes(double? coefficient, Action<MoteurAgents>? regler = null)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", "base");
        var moteur = (MoteurAgents)preparation.Moteur;
        moteur.AvecPressingSurLaPasse = true;
        moteur.AvecTirEtGardien = true;
        moteur.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(moteur);
        moteur.AvecCorrectionsDuDiagnostic = true;
        moteur.AvecValeurDeLaPossession = true;
        moteur.AvecContactsEtDuels = true;
        moteur.AvecJeuOuvert = true;
        moteur.AvecLot12 = true;
        moteur.AvecLot13 = true;
        moteur.AvecLot14 = true;
        regler?.Invoke(moteur);
        EntreeDuMatch entree = preparation.Entree(42, false);
        if (coefficient is double k) entree = entree with { ReglagesMoteur = Avec(entree.ReglagesMoteur, k) };
        List<LigneEcrite> lignes = JournalDuMatch.Jouer(moteur, entree).ToList();
        return new MatchJoue(((Fin)lignes[^1].Ligne).Empreinte, moteur);
    }

    [Fact(DisplayName = "Lot 14b, un match (cinq minutes de la graine 42 sur « base », tout allumé jusqu'au lot 14) : interrupteur éteint, le coefficient du fichier n'est pas lu (la même empreinte avec le coefficient du fichier et avec 3) ; allumé avec un coefficient de 1, la même empreinte qu'éteint, au bit près ; allumé avec 3, une autre empreinte, la même à chaque fois ; la Décision (la chance qu'estime le porteur) et la Physique (la frappe réelle) portent le même interrupteur et le même coefficient ; sans R131, l'étalonnage ne change rien (la même empreinte avec et sans)")]
    public void UnMatch()
    {
        static void Allumer(MoteurAgents m) => m.AvecPrecisionEtalonnee = true;
        MatchJoue eteint = JouerCinqMinutes(null);
        Assert.False(eteint.Moteur.ModeleDuTir!.AvecPrecisionEtalonnee);
        Assert.False(eteint.Moteur.DecisionDuDernierMatch!.ModeleDuTir.AvecPrecisionEtalonnee);
        Assert.Equal(eteint.Empreinte, JouerCinqMinutes(3.0).Empreinte);
        Assert.Equal(eteint.Empreinte, JouerCinqMinutes(1.0, Allumer).Empreinte);

        MatchJoue allume = JouerCinqMinutes(3.0, Allumer);
        Assert.NotEqual(eteint.Empreinte, allume.Empreinte);
        Assert.Equal(allume.Empreinte, JouerCinqMinutes(3.0, Allumer).Empreinte);
        ModeleDuTir physique = allume.Moteur.ModeleDuTir!, decision = allume.Moteur.DecisionDuDernierMatch!.ModeleDuTir;
        Assert.NotSame(physique, decision);
        Assert.Equal((true, 3.0), (physique.AvecPrecisionEtalonnee, physique.CoefficientDeDispersionEnMatch));
        Assert.Equal((true, 3.0), (decision.AvecPrecisionEtalonnee, decision.CoefficientDeDispersionEnMatch));
        Assert.True(physique.AvecPressionDeFace && decision.AvecPressionDeFace, "R200 (lot 14) devrait rester allumée à côté de l'étalonnage");
        JoueurVu tireur = Tireur.Value;
        Assert.Equal(physique.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.2), decision.Dispersion(tireur, 23.0, ModeleDuTir.PiedFort, 1.2));

        static void SansR131(MoteurAgents m) => m.AvecDispersionDuTir = false;
        MatchJoue sansR131 = JouerCinqMinutes(3.0, SansR131);
        Assert.NotEqual(eteint.Empreinte, sansR131.Empreinte);
        Assert.Equal(sansR131.Empreinte, JouerCinqMinutes(3.0, m => { SansR131(m); Allumer(m); }).Empreinte);
    }

    // ================================================================== les commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly string[] Avant = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective",
        "--avec-corrections-du-diagnostic", "--avec-valeur-de-la-possession", "--avec-contacts-et-duels", "--avec-jeu-ouvert", "--avec-lot-12", "--avec-lot-13", "--avec-lot-14" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Lot 14b, commandes : « --avec-lot-14b » sans les onze options d'avant (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert, lots 12, 13 et 14) est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il ne manque que « --avec-lot-14 » ; « --avec-sortie-gardee » n'est pas exigée ; refusée dans un lot ordinaire (il faut « --differencie ») et avec le moteur factice (« ne vaut que pour le moteur à agents ») ; « ./simu aide » la décrit ; avec les onze, « match » dit que l'étalonnage est allumé, donne la valeur du coefficient lue au fichier (ici 3, écrit dans la copie des données) et qu'elle est étalonnée sur les tirs cadrés, pas sur les buts, et l'empreinte change, la même à chaque fois ; « --avec-lot-14 » seule ne l'allume pas ; « rejouer » avec l'option retrouve le match (identique : OUI), sans l'option il le dit différent, et de même dans l'autre sens (la piste affichée nomme alors l'option) ; « lot --differencie » l'accepte et range son rapport dans un dossier à part (« …-lot-14-lot-14b-graines-1-a-1 »)")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 1500");
        // Un coefficient imposé dans la copie des données : le test ne dépend pas de la valeur étalonnée.
        string fichier = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(fichier);
        string ancien = Regex.Match(texte, "\"" + Regex.Escape(Nom) + "\": \\{\\s*\"valeur\": [0-9.]+").Value;
        Assert.NotEqual("", ancien);
        File.WriteAllText(fichier, texte.Replace(ancien, Regex.Replace(ancien, "\"valeur\": [0-9.]+", "\"valeur\": 3.0")));

        const string option = "--avec-lot-14b";
        Assert.Equal(option, CommandeMatch.DrapeauAvecLot14b);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLeLot14b);
        Assert.DoesNotContain("--avec-sortie-gardee", CommandeMatch.OptionsExigeesParLeLot14b);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-14")).Append(option).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-lot-14")).Append(option).ToArray());
        Assert.Contains("Il manque : --avec-lot-14.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains($"L'option {option} ne s'emploie, dans un lot, qu'avec --differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Assert.Contains("Commande entière à écrire : ./simu lot --matchs 20 --differencie " + entiere, lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);
        Assert.Contains("ne vaut que pour le moteur à agents", factice.Sortie + factice.Erreurs);
        Resultat aide = Lancer(racine, "aide");
        Assert.Contains("  " + option + " ", aide.Sortie);
        Assert.Contains(Nom, aide.Sortie);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.True(sans.Code == 0, "match sans l'option : " + sans.Sortie + sans.Erreurs);
        Assert.True(avec.Code == 0, "match avec l'option : " + avec.Sortie + avec.Erreurs);
        string allume = CommandeMatch.LigneDuLot14bAllume(3.0, "l'empreinte n'est pas celle du jeu.");
        Assert.Contains(Nom + " = 3,", allume);
        Assert.Contains(Nom + " = 2,625,", CommandeMatch.LigneDuLot14bAllume(2.625, ""));
        Assert.Contains("ÉTALONNÉE sur la part de tirs cadrés réelle, pas sur les buts, sans source publiée", allume);
        Assert.Contains(allume, avec.Sortie);
        Assert.DoesNotContain("Lot 14b", sans.Sortie);
        Assert.Contains("Lot 14 (R198", sans.Sortie);
        Assert.Contains("Lot 14 (R198", avec.Sortie);
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains(allume, rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).ToArray());
        Assert.NotEqual(0, rejoueSans.Code);
        Assert.Contains("Identique au journal enregistré : NON", rejoueSans.Sortie);
        Assert.Contains("ici : " + string.Join(" ", Avant), rejoueSans.Sortie);
        Assert.DoesNotContain("ici : " + entiere, rejoueSans.Sortie);
        // Le journal enregistré est maintenant celui du match sans l'étalonnage : rejoué avec, il est dit différent, et la piste nomme l'option.
        Resultat rejoueAvec = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, rejoueAvec.Code);
        Assert.Contains("Identique au journal enregistré : NON", rejoueAvec.Sortie);
        Assert.Contains("ici : " + entiere, rejoueAvec.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Lot 14b (étalonnage de la précision", lot.Sortie);
        Assert.Contains(Nom + " = 3,", lot.Sortie);
        Assert.Contains("-lot-13-lot-14-lot-14b-graines-1-a-1", lot.Sortie);
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).ToArray());
        Assert.Equal(0, lotSans.Code);
        Assert.DoesNotContain("lot-14b", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));
        Assert.DoesNotContain("Lot 14b", lotSans.Sortie);
        Assert.EndsWith("-lot-13-lot-14-lot-14b-graines-1-a-1", LotDifferencie.Dossier(1, 1, avecLot13: true, avecLot14: true, avecLot14b: true));
        Assert.EndsWith("-lot-13-lot-14-graines-1-a-1", LotDifferencie.Dossier(1, 1, avecLot13: true, avecLot14: true));
    }
}

using System.Reflection;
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
/// Tâche 1.4b, « le tir et le gardien provisoire » : le geste TIRER et ses erreurs (R51, R54), le tir
/// contré pendant le vol (R55), les quatre issues d'un tir (R56), l'arrêt (R69), la prise du ballon par
/// le gardien (R70), ce que R71 et R72 demandent à la Physique, et les situations S16, S17, S25 (forme
/// principale), S27, S28 (la prise) et S42 (l'exemple 2 et ses variantes). Plus deux tests qui manquaient
/// à la tâche 1.4a : R60 (le passeur retouche son ballon) et R62 (les signalements tombent).
///
/// Les valeurs attendues viennent de la spécification et du programme specs/moteur-de-match/calculs/tir.py.
/// Positions du journal : centimètres, origine au centre ; pour l'équipe A, x = u − 52,5 et y = −v.
/// Une fréquence se compte sur 200 graines, à trois écarts types autour de la part calculée.
/// </summary>
public class TestsDuTirEtDuGardien
{
    private static MoteurAgents Moteur(IDecision? decision = null) => new(Moteurs.ReglagesTactiquesNonLus, decision);

    /// <summary>« tirages » (tâche 2.2g) : U et z imposés au premier contrôle avec tirage (MoteurAgents.TiragesDuPremierControle).</summary>
    private static List<LigneDuJournal> Jouer(string racine, string situation, long graine = 1, IDecision? decision = null, (double U, double Z)? tirages = null)
    {
        var donnees = new DonneesDuJeu(racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation(situation), graine);
        return JournalDuMatch.Jouer(new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, decision) { TiragesDuPremierControle = tirages }, entree).Select(l => l.Ligne).ToList();
    }

    /// <summary>Les événements du jeu : sans les lignes « phase » ni la fermeture du dernier pas.</summary>
    private static Evenement[] Faits(IEnumerable<LigneDuJournal> lignes) => FermetureDeSituation.EvenementsAvant(lignes).Where(e => e.Genre != "phase").ToArray();

    private static string Suite(IEnumerable<Evenement> faits) => string.Join(" ", faits.Select(e => e.Genre + ":" + e.Issue));

    private static Trame[] Trames(IEnumerable<LigneDuJournal> lignes) => lignes.OfType<Trame>().ToArray();

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson() ?? "(absent)";

    private static string EtatDuBallon(Trame t) => t.Ballon.ChampsAjoutes[0].Valeur.EnTexte();

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string GesteDe(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[1].Valeur.EnJson();
    private static string MotifDe(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson();

    private static double Ecart(PointCm a, PointCm b) => Math.Sqrt((a.X - b.X) * (double)(a.X - b.X) + (a.Y - b.Y) * (double)(a.Y - b.Y)) / 100.0;

    private static Evenement LeTir(IEnumerable<LigneDuJournal> lignes) => lignes.OfType<Evenement>().Single(e => e.Genre == "tir");

    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    private static string AvecReglage(string nom, string valeur, string? racine = null)
    {
        racine ??= Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"" + System.Text.RegularExpressions.Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Réglage « {nom} » introuvable dans agents.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
        return racine;
    }

    // ------------------------------------------------------------------ situations écrites par les tests

    private static string Joueur(string equipe, int numero, string statut, string position = "null", string poste = "null", string geste = "null", string attributs = "{}") =>
        $"{{ \"equipe\": \"{equipe}\", \"numero\": {numero}, \"statut\": \"{statut}\", \"position\": {position}, \"poste\": {poste}, \"vitesse\": [0, 0], \"cible\": null, \"allure\": null, \"geste\": {geste}, \"attributs\": {attributs} }}";

    /// <summary>Le geste TIRER d'un fichier de situation : « vise_but » est [y, h], comme dans le journal.</summary>
    private static string Tir(string vise = "[-2.66, 1.0]", string erreur = "\"sans_erreur\"", string tirages = "null", string vitesse = "null") =>
        $"{{ \"nom\": \"TIRER\", \"parametres\": {{ \"vise_but\": {vise}, \"vitesse\": {vitesse} }}, \"erreur\": {erreur}, \"tirages\": {tirages} }}";

    private static string Passe(string point, string partenaire, string trajectoire, string vitesse = "null") =>
        $"{{ \"nom\": \"PASSER\", \"parametres\": {{ \"point_vise\": {point}, \"partenaire\": {partenaire}, \"trajectoire\": \"{trajectoire}\", \"vitesse\": {vitesse} }}, \"erreur\": \"sans_erreur\", \"tirages\": null }}";

    private static string Tenu(string equipe, int numero) =>
        $"{{ \"etat\": \"tenu\", \"porteur\": {{ \"equipe\": \"{equipe}\", \"numero\": {numero} }}, \"position\": null, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}";

    private static string Libre(string position) =>
        $"{{ \"etat\": \"libre\", \"porteur\": null, \"position\": {position}, \"hauteur\": 0, \"vitesse\": [0, 0, 0], \"remise\": null }}";

    /// <summary>Écrit la situation « essai » dans une copie des données et rend la racine de cette copie.</summary>
    private static string Essai(string possession, string ballon, int duree, params string[] joueurs)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "essai.json"),
            "{ \"version_format\": 1, \"format\": \"situation-de-test\", \"nom\": \"essai\", \"moteur\": \"agents\", \"description\": \"Situation écrite par un test de la tâche 1.4b.\", " +
            "\"equipes\": { \"A\": { \"equipe\": \"equipe-a\", \"tactique\": \"base-442-rayon-1\" }, \"B\": { \"equipe\": \"equipe-b\", \"tactique\": \"base-442-rayon-1\" } }, " +
            $"\"terrain\": {{ \"longueur\": 105, \"largeur\": 68 }}, \"duree\": {duree}, \"possession\": {possession}, \"ballon\": {ballon}, " +
            $"\"joueurs\": [ {string.Join(", ", joueurs)} ], \"deplacements\": [], \"affichage\": {{ \"pastille\": null, \"hauteur_du_ballon\": true }} }}");
        return racine;
    }

    /// <summary>L'exemple 2 écrit par un test : A10 en (89 ; 0) tire, B1 gardien en (103 ; 0), plus ce que le test ajoute.</summary>
    private static string Exemple2(string tir, int duree = 30, string gardien = "libre", string attributs = "{}", params string[] autres) =>
        Essai("\"A\"", Tenu("A", 10), duree,
            new[] { Joueur("A", 10, "force_puis_fige", "[89, 0]", geste: tir, attributs: attributs), Joueur("B", 1, gardien, "[103, 0]") }.Concat(autres).ToArray());

    /// <summary>Une Décision d'essai : le test dit ce que chaque joueur interrogé tente, d'après la photo.</summary>
    private sealed class DecisionDEssai : IDecision
    {
        private readonly Func<PhotoDeLInstant, JoueurVu, Intention> _intention;
        public DecisionDEssai(Func<PhotoDeLInstant, JoueurVu, Intention> intention) { _intention = intention; }
        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux) => _intention(photo, joueur);
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null, string? motif = "placement") => new(new Deplacement(j.X, j.Y, 0.0, motif), geste);

    private static Intention Aller(double x, double y, string motif = "placement") => new(new Deplacement(x, y, 1.0, motif), null);

    /// <summary>Le geste TIRER d'une Décision : « vise_but » [y, h] dans le repère du terrain.</summary>
    private static Geste TirerVers(double y, double h, double? vitesse = null, string erreur = PhysiqueDuPas.SansErreur, double[]? tirages = null) => new("TIRER", Valeur.Objet(new[]
    {
        new Champ("vise_but", Valeur.Liste(new[] { Valeur.Reel(y), Valeur.Reel(h) })),
        new Champ("vitesse", vitesse == null ? Valeur.Nul : Valeur.Reel(vitesse.Value)),
    }), erreur, tirages);

    private static Geste PasserVers(double x, double y, double? vitesse = null, string erreur = PhysiqueDuPas.SansErreur, double[]? tirages = null) => new("PASSER", Valeur.Objet(new[]
    {
        new Champ("point_vise", Valeur.Liste(new[] { Valeur.Reel(x), Valeur.Reel(y) })),
        new Champ("partenaire", Valeur.Nul),
        new Champ("trajectoire", Valeur.De("sol")),
        new Champ("vitesse", vitesse == null ? Valeur.Nul : Valeur.Reel(vitesse.Value)),
    }), erreur, tirages);

    // ------------------------------------------------------------------ R51, R54, R56, R69 : l'exemple 2 (S42)

    [Theory(DisplayName = "S42, R51, R54, R56, R69 : l'exemple 2. Sans erreur : franchit [−2,66 ; 1,00], cadré, but pour 3 cm. Tirages (+0,5 ; +1,0) : [−2,09 ; 1,85], arrêt. Tirages (+0,5 ; +1,7) : [−2,09 ; 2,45], non cadré, six mètres. Sous pression (E = 1,5), mêmes tirages : [−1,81 ; 2,27]")]
    [InlineData("s42", "cadre", "[-2.66,1.00]", "tir:cadre but:valide ballon_mort:but possession:remise")]
    [InlineData("s42-arret", "cadre", "[-2.09,1.85]", "tir:cadre arret:capte possession:gardien")]
    [InlineData("s42-non-cadre", "non_cadre", "[-2.09,2.45]", "tir:non_cadre ballon_mort:sortie_de_but possession:remise")]
    [InlineData("s42-pression", "cadre", "[-1.81,2.27]", "tir:cadre arret:capte possession:gardien")]
    public void S42_Exemple2(string situation, string issue, string franchit, string suite)
    {
        var lignes = Jouer(Depot.Racine, situation);
        Evenement[] faits = Faits(lignes);
        Evenement tir = faits[0];
        Assert.Equal(("tir", 1L, 10, "A", issue), (tir.Genre, tir.Pas, tir.Joueur!.Value, tir.Equipe, tir.Issue));
        Assert.Equal(new PointCm(3650, 0), tir.Position);
        Assert.Equal("[-2.66,1.00]", Champ(tir, "vise_but"));
        Assert.Equal(franchit, Champ(tir, "franchit"));
        Assert.Equal("null", Champ(tir, "contre_par"));
        // Vol de 16,2 m à 23 m/s : 0,71 s. Le ballon atteint le plan du but au pas 8, et la ligne « tir » y est écrite.
        Assert.Equal("8", Champ(tir, "pas_fin"));
        Assert.Equal(suite, Suite(faits));
        Assert.All(faits.Skip(1), e => Assert.Equal(8L, e.Pas));
        // Aucun tirage (erreur imposée, arrêt sans tirage) : toute graine donne le même journal.
        Assert.Equal(((Fin)lignes[^1]).Empreinte, ((Fin)Jouer(Depot.Racine, situation, 7)[^1]).Empreinte);
    }

    [Fact(DisplayName = "R54 : le tir vole en ligne droite, à vitesse constante (23 m/s pour un attribut de 50), en montant vers le point visé : à chaque pas 2,26 m de plus en x, 0,38 m en y, 14 cm de hauteur ; ballon « libre »")]
    public void R54_VolDroitEtVitesseConstante()
    {
        Trame[] t = Trames(Jouer(Depot.Racine, "s42"));
        // Direction (16 ; −2,66) au sol, 16,2196 m ; trajectoire de 16,2504 m avec 1 m de montée.
        double sol = Math.Sqrt(16.0 * 16.0 + 2.66 * 2.66), ligne = Math.Sqrt(sol * sol + 1.0);
        for (int k = 1; k <= 7; k++)
        {
            double parcouru = 23.0 * 0.1 * k;
            Assert.Equal("libre", EtatDuBallon(t[k]));
            Assert.InRange(t[k].Ballon.Position.X, 3650 + 100.0 * parcouru * 16.0 / ligne - 1, 3650 + 100.0 * parcouru * 16.0 / ligne + 1);
            Assert.InRange(t[k].Ballon.Position.Y, -100.0 * parcouru * 2.66 / ligne - 1, -100.0 * parcouru * 2.66 / ligne + 1);
            Assert.InRange(t[k].Ballon.HauteurCm, 100.0 * parcouru / ligne - 1, 100.0 * parcouru / ligne + 1);
        }
        Assert.Equal(new PointCm(3650 + 1132, -188), t[5].Ballon.Position);
        Assert.Equal(71, t[5].Ballon.HauteurCm);
    }

    [Fact(DisplayName = "R54 : une erreur d'élévation vers le bas (z2 = −3 : 3,53 − 9 degrés) ne fait pas passer le ballon sous le terrain : il rase le sol, « franchit » a une hauteur ramenée à 0, le tir reste cadré")]
    public void R54_HauteurNegativeRameneeAZero()
    {
        var lignes = Jouer(Exemple2(Tir(erreur: "\"imposee\"", tirages: "[0, -3]")), "essai");
        Evenement tir = LeTir(lignes);
        Assert.Equal(("cadre", "[-2.66,0.00]"), (tir.Issue, Champ(tir, "franchit")));
        Assert.All(Trames(lignes), t => Assert.Equal(0, t.Ballon.HauteurCm));
    }

    [Fact(DisplayName = "R54 : un tir dont l'erreur fait partir le ballon dans une direction qui ne coupe jamais le plan du but : « franchit » vide, non cadré ; le ballon suit sa ligne jusqu'à la touche, et la ligne « tir » est écrite au pas de cette sortie")]
    public void R54_TrajectoireQuiNeCoupeJamaisLePlan()
    {
        // A7 à 1 m de la ligne de but adverse, sur l'axe, vise un point à 30 m sur le côté (88 degrés de l'axe) ;
        // z1 = −3 le fait tourner de 12 degrés de plus vers sa droite : le ballon part en arrière.
        string racine = Essai("\"A\"", Tenu("A", 7), 40, Joueur("A", 7, "libre", "[104, 0]"));
        var decision = new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? TirerVers(-30.0, 1.0, null, PhysiqueDuPas.ErreurImposee, new[] { -3.0, 0.0 }) : null));
        Evenement[] faits = Faits(Jouer(racine, "essai", 1, decision));

        Assert.Equal("tir:non_cadre ballon_mort:touche possession:remise", Suite(faits));
        Evenement tir = faits[0], mort = faits[1];
        Assert.Equal("null", Champ(tir, "franchit"));
        Assert.Equal("[-30.00,1.00]", Champ(tir, "vise_but"));
        Assert.Equal(mort.Pas.ToString(), Champ(tir, "pas_fin"));
        Assert.InRange(mort.Pas, 14, 17);
        // Sorti par la ligne de touche du côté visé (y = −34), en deçà de la ligne de but : le ballon a reculé.
        Assert.Equal(-3400, mort.Position!.Value.Y);
        Assert.True(mort.Position.Value.X < 5150, $"sortie en x = {mort.Position.Value.X}");
        Assert.Equal((7, "A"), (mort.Joueur!.Value, mort.Equipe));
    }

    [Fact(DisplayName = "R3, R54 : erreur tirée dans le flux « physique », z1 (direction) puis z2 (élévation). Sur les graines 1 à 20 de S16, « franchit » est celui que donnent ces deux tirages pris dans cet ordre ; même graine, même tir")]
    public void R3_R54_OrdreDesTirages()
    {
        for (long graine = 1; graine <= 20; graine++)
        {
            Hasard flux = Hasard.Flux(graine, MoteurAgents.FluxPhysique);
            double z1 = flux.NormalePlafonnee(), z2 = flux.NormalePlafonnee();
            // S16 : A10 en (89 ; −6), point visé v = +2,66, h = 1 ; E = 1. Calcul de la spécification, en degrés.
            double du = 16.0, dv = 8.66, sol = Math.Sqrt(du * du + dv * dv);
            double angle = Math.Atan2(dv, du) - z1 * 4.0 * Math.PI / 180.0;
            double elevation = Math.Atan2(1.0, sol) + z2 * 3.0 * Math.PI / 180.0;
            double y = -(-6.0 + du * Math.Tan(angle)), h = Math.Max(0.0, du / Math.Cos(angle) * Math.Tan(elevation));

            Evenement tir = LeTir(Jouer(Depot.Racine, "s16", graine));
            IReadOnlyList<Valeur> franchit = tir.ChampPropre("franchit")!.Elements;
            Assert.InRange(franchit[0].EnReel(), y - 0.006, y + 0.006);
            Assert.InRange(franchit[1].EnReel(), h - 0.006, h + 0.006);
            Assert.Equal(Champ(tir, "franchit"), Champ(LeTir(Jouer(Depot.Racine, "s16", graine)), "franchit"));
        }
    }

    [Fact(DisplayName = "S16, R54, R56, R69 : tir de 17 m, erreur tirée. Toujours « vise_but » [−2,66 ; 1,00] ; « tir » puis « arret », « but » ou « ballon_mort » (non cadré). Parts calculées (tir.py) : arrêt 0,362, but 0,341, non cadré 0,297 ; sur 200 graines, chacune à trois écarts types")]
    public void S16_TirArret()
    {
        int arrets = 0, buts = 0, nonCadres = 0;
        for (long graine = 1; graine <= 200; graine++)
        {
            Evenement[] faits = Faits(Jouer(Depot.Racine, "s16", graine));
            Assert.Equal("[-2.66,1.00]", Champ(faits[0], "vise_but"));
            switch (Suite(faits))
            {
                case "tir:cadre arret:capte possession:gardien": arrets++; break;
                case "tir:cadre but:valide ballon_mort:but possession:remise": buts++; break;
                case "tir:non_cadre ballon_mort:sortie_de_but possession:remise": nonCadres++; break;
                default: Assert.Fail($"Graine {graine} : suite inattendue « {Suite(faits)} »."); break;
            }
        }
        Assert.InRange(arrets, 52, 92);
        Assert.InRange(buts, 49, 88);
        Assert.InRange(nonCadres, 41, 78);
    }

    [Fact(DisplayName = "R51, R54 : l'attribut « tir » change la vitesse et l'erreur. À 100 : 28 m/s (la ligne est atteinte au pas 6 au lieu du pas 8) et E = 0,5 ; les tirages (+0,5 ; +1,0) donnent [−2,37 ; 1,42] au lieu de [−2,09 ; 1,85]")]
    public void R51_R54_AttributTir()
    {
        Evenement tir = LeTir(Jouer(Exemple2(Tir(erreur: "\"imposee\"", tirages: "[0.5, 1.0]"), attributs: "{ \"tir\": 100 }"), "essai"));
        // Direction : 9,44 − 1 = 8,44 degrés ; élévation : 3,53 + 1,5 = 5,03 degrés.
        Assert.Equal(("cadre", "[-2.37,1.42]", "6"), (tir.Issue, Champ(tir, "franchit"), Champ(tir, "pas_fin")));
    }

    [Theory(DisplayName = "Règle 5 du contrat : un tir qui ne peut pas s'exécuter est refusé et compté, sans effet (le porteur garde le ballon, aucun tirage)")]
    [InlineData("absent", 80.0, "le geste ne précise pas son « vise_but » (deux nombres : y et h, en mètres)")]
    [InlineData("sous_terre", 80.0, "la hauteur visée est négative")]
    [InlineData("vertical", 105.0, "le point visé est à la verticale du tireur")]
    [InlineData("vitesse_nulle", 80.0, "la vitesse du tir doit être plus grande que zéro")]
    public void TirRefuse(string cas, double u, string raison)
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 5, Joueur("A", 7, "libre", $"[{u.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 0]"));
        Geste geste = cas switch
        {
            "absent" => new Geste("TIRER", Valeur.ObjetVide),
            "sous_terre" => TirerVers(0.0, -1.0),
            "vertical" => TirerVers(0.0, 0.0),
            _ => TirerVers(0.0, 1.0, 0.0),
        };
        var lignes = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? geste : null)));
        Evenement anomalie = Assert.Single(Faits(lignes));
        Assert.Equal((PhysiqueDuPas.GenreAnomalie, 1L, 7, "TIRER"), (anomalie.Genre, anomalie.Pas, anomalie.Joueur!.Value, anomalie.ChampPropre("action")!.EnTexte()));
        Assert.Contains(raison, anomalie.ChampPropre("raison")!.EnTexte());
        Assert.All(Trames(lignes)[..^1], t => Assert.Equal("tenu", EtatDuBallon(t)));
    }

    // ------------------------------------------------------------------ R55 : le tir contré

    [Fact(DisplayName = "S17, R55 : B4, figé à 3 m du tireur sur la trajectoire (ballon à 0,17 m du sol), contre le tir au pas 2 : « tir », issue « contre », « contre_par » B4, « franchit » reste [−2,66 ; 1,00] ; le ballon est libre, à l'arrêt, à 3 m de B4, du côté du tireur")]
    public void S17_TirContre()
    {
        var lignes = Jouer(Depot.Racine, "s17");
        Evenement tir = Assert.Single(Faits(lignes));
        Assert.Equal(("tir", 1L, 10, "A", "contre"), (tir.Genre, tir.Pas, tir.Joueur!.Value, tir.Equipe, tir.Issue));
        Assert.Equal("{\"equipe\":\"B\",\"numero\":4}", Champ(tir, "contre_par"));
        Assert.Equal(("[-2.66,1.00]", "[-2.66,1.00]", "2"), (Champ(tir, "vise_but"), Champ(tir, "franchit"), Champ(tir, "pas_fin")));

        Trame[] t = Trames(lignes);
        PointCm b4 = J(t[2], "B", 4).Position, a10 = J(t[2], "A", 10).Position;
        Assert.Equal(new PointCm(3914, 457), b4);
        for (int k = 2; k < t.Length - 1; k++)
        {
            Assert.Equal("libre", EtatDuBallon(t[k]));
            Assert.Equal(t[2].Ballon.Position, t[k].Ballon.Position);
            Assert.Equal(0, t[k].Ballon.HauteurCm);
        }
        Assert.InRange(Ecart(t[2].Ballon.Position, b4), 2.98, 3.02);
        Assert.True(CoteDuTireur(t[2].Ballon.Position, b4, a10) >= -1.0, "le ballon doit être du côté du tireur");
    }

    /// <summary>Le produit scalaire (ballon − contreur) · (tireur − contreur), en mètres carrés : positif ou nul du côté du tireur.</summary>
    private static double CoteDuTireur(PointCm ballon, PointCm contreur, PointCm tireur) =>
        ((ballon.X - contreur.X) * (double)(tireur.X - contreur.X) + (ballon.Y - contreur.Y) * (double)(tireur.Y - contreur.Y)) / 10000.0;

    [Fact(DisplayName = "S17, R55, R3 : le rebond est tiré dans le flux « physique », dans un éventail de 180 degrés centré sur la direction du tireur : sur 200 graines, toujours à 3 m de B4 et du côté du tireur, à gauche comme à droite, et pas toujours au même endroit")]
    public void R55_EventailDuRebond()
    {
        int aGauche = 0, presDuBord = 0;
        var lieux = new HashSet<PointCm>();
        for (long graine = 1; graine <= 200; graine++)
        {
            Trame t = Trames(Jouer(Depot.Racine, "s17", graine))[2];
            PointCm b4 = J(t, "B", 4).Position, a10 = J(t, "A", 10).Position, ballon = t.Ballon.Position;
            Assert.InRange(Ecart(ballon, b4), 2.98, 3.02);
            double cote = CoteDuTireur(ballon, b4, a10);
            Assert.True(cote >= -0.1, $"graine {graine} : ballon derrière le contreur ({cote})");
            // À plus de 60 degrés de la direction du tireur (3 m × 3 m × cos 60° = 4,5 m²) : un tiers de l'éventail.
            if (cote < 4.5) presDuBord++;
            double vectoriel = (ballon.X - b4.X) * (double)(a10.Y - b4.Y) - (ballon.Y - b4.Y) * (double)(a10.X - b4.X);
            if (vectoriel > 0.0) aGauche++;
            lieux.Add(ballon);
        }
        Assert.InRange(aGauche, 79, 121);
        Assert.InRange(presDuBord, 47, 87);
        Assert.True(lieux.Count > 150, $"{lieux.Count} lieux différents");
    }

    [Theory(DisplayName = "R55 (réponse à P4) : le contre se cherche pendant le vol, avec la position des joueurs à chaque pas. Un défenseur sur la trajectoire au pas de la frappe, qui s'en écarte, ne contre pas ; un défenseur à 3 m d'elle, qui y arrive avant le ballon, contre")]
    [InlineData(0.0, 10.0, false)]
    [InlineData(3.0, 0.0, true)]
    public void R55_ContrePendantLeVol(double departV, double cibleV, bool contre)
    {
        // A10 en (80 ; 0) tire à 6 m/s droit vers le centre du but ; B4 part de (95 ; departV) : le ballon y passe après 2,5 s.
        string v = departV.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string racine = Essai("\"A\"", Tenu("A", 10), 50, Joueur("A", 10, "libre", "[80, 0]"), Joueur("B", 4, "libre", $"[95, {v}]"));
        var decision = new DecisionDEssai((photo, j) => j.Equipe == "A"
            ? Rester(j, photo.Pas == 0 ? TirerVers(0.0, 1.0, 6.0) : null)
            : Aller(42.5, -cibleV));
        Evenement tir = LeTir(Jouer(racine, "essai", 1, decision));
        if (contre)
        {
            Assert.Equal(("contre", "{\"equipe\":\"B\",\"numero\":4}"), (tir.Issue, Champ(tir, "contre_par")));
            // À 0,5 m de B4, soit 14,5 m du tireur, à 6 m/s : au pas 25.
            Assert.Equal("25", Champ(tir, "pas_fin"));
        }
        else
        {
            Assert.Equal(("cadre", "null"), (tir.Issue, Champ(tir, "contre_par")));
        }
    }

    [Theory(DisplayName = "R55 : seul un ballon à hauteur de tête ou moins (2,6 m) se contre. Défenseur figé à 14 m sur la trajectoire : tir sans erreur, ballon à 0,86 m, contré ; élévation +9 degrés (z2 = +3), ballon à 3 m, il passe au-dessus et n'est pas cadré")]
    [InlineData("[0, 0]", "contre")]
    [InlineData("[0, 3]", "non_cadre")]
    public void R55_HauteurDeTete(string tirages, string issue)
    {
        // Le point à 14 m du tireur sur la droite (89 ; 0) → (105 ; 2,66).
        string racine = Exemple2(Tir(erreur: "\"imposee\"", tirages: tirages), 30, "libre", "{}", Joueur("B", 4, "fige", "[102.810, 2.296]"));
        Evenement tir = LeTir(Jouer(racine, "essai"));
        Assert.Equal(issue, tir.Issue);
        Assert.Equal(issue == "contre" ? "{\"equipe\":\"B\",\"numero\":4}" : "null", Champ(tir, "contre_par"));
        if (issue == "non_cadre") Assert.Equal("[-2.66,3.60]", Champ(tir, "franchit"));
    }

    [Fact(DisplayName = "R55, Notations : un partenaire du tireur contre aussi (« un joueur de champ autre que le tireur ») ; un partenaire et un adversaire au même point : un tirage du flux « physique » les départage (sur 200 graines, entre 79 et 121 fois l'équipe A)")]
    public void R55_PartenaireEtEgalite()
    {
        string seul = Exemple2(Tir(), 30, "libre", "{}", Joueur("A", 9, "fige", "[102.810, 2.296]"));
        Assert.Equal("{\"equipe\":\"A\",\"numero\":9}", Champ(LeTir(Jouer(seul, "essai")), "contre_par"));

        string deux = Exemple2(Tir(), 30, "libre", "{}", Joueur("A", 9, "fige", "[102.810, 2.296]"), Joueur("B", 4, "fige", "[102.810, 2.296]"));
        int pourA = 0;
        for (long graine = 1; graine <= 200; graine++)
        {
            Evenement tir = LeTir(Jouer(deux, "essai", graine));
            Assert.Equal("contre", tir.Issue);
            if (Champ(tir, "contre_par") == "{\"equipe\":\"A\",\"numero\":9}") pourA++;
        }
        Assert.InRange(pourA, 79, 121);
    }

    [Fact(DisplayName = "R55 : le gardien ne contre pas (ce n'est pas un joueur de champ), et un gardien figé ne tente pas l'arrêt : placé sur la trajectoire, il laisse passer le tir cadré, but. Sans aucun gardien sur le terrain : but aussi")]
    public void R55_R69_GardienFigeOuAbsent()
    {
        string fige = Essai("\"A\"", Tenu("A", 10), 30, Joueur("A", 10, "force_puis_fige", "[89, 0]", geste: Tir()), Joueur("B", 1, "fige", "[102.810, 2.296]"));
        Assert.Equal("tir:cadre but:valide ballon_mort:but possession:remise", Suite(Faits(Jouer(fige, "essai"))));
        string sans = Essai("\"A\"", Tenu("A", 10), 30, Joueur("A", 10, "force_puis_fige", "[89, 0]", geste: Tir()));
        Assert.Equal("tir:cadre but:valide ballon_mort:but possession:remise", Suite(Faits(Jouer(sans, "essai"))));
    }

    [Fact(DisplayName = "R55 : un contreur au même point que le tireur renvoie le ballon à 3 m, à l'opposé de la direction du tir (éventail de 180 degrés), au pas 1")]
    public void R55_ContreurSurLeTireur()
    {
        string racine = Exemple2(Tir(), 30, "libre", "{}", Joueur("B", 4, "fige", "[89, 0]"));
        for (long graine = 1; graine <= 20; graine++)
        {
            var lignes = Jouer(racine, "essai", graine);
            Evenement tir = LeTir(lignes);
            Assert.Equal(("contre", "1"), (tir.Issue, Champ(tir, "pas_fin")));
            PointCm ballon = Trames(lignes)[1].Ballon.Position;
            Assert.InRange(Ecart(ballon, new PointCm(3650, 0)), 2.98, 3.02);
            // Direction du tir : (16 ; −2,66). Le ballon est dans le demi-plan opposé.
            Assert.True((ballon.X - 3650) * 16.0 + ballon.Y * -2.66 <= 1.0, $"graine {graine} : ballon en {ballon}");
        }
    }

    [Fact(DisplayName = "R55, R63 : un tir contré près de la ligne de touche peut renvoyer le ballon dehors : il est sorti, le dernier joueur à l'avoir touché est le contreur, touche pour l'autre équipe ; sinon il reste en jeu à 3 m")]
    public void R55_R63_RebondHorsDuTerrain()
    {
        // A10 en (60 ; 33), à 1 m de la ligne de touche ; B4 figé à 3 m sur la droite qui va au point visé.
        string racine = Essai("\"A\"", Tenu("A", 10), 20, Joueur("A", 10, "force_puis_fige", "[60, 33]", geste: Tir()), Joueur("B", 4, "fige", "[62.49, 31.32]"));
        int dehors = 0, dedans = 0;
        for (long graine = 1; graine <= 60; graine++)
        {
            Evenement[] faits = Faits(Jouer(racine, "essai", graine));
            Assert.Equal("contre", faits[0].Issue);
            if (faits.Length == 1) { dedans++; continue; }
            dehors++;
            Assert.Equal("tir:contre ballon_mort:touche", Suite(faits));
            Assert.Equal((4, "B", "\"A\""), (faits[1].Joueur!.Value, faits[1].Equipe, Champ(faits[1], "equipe_remise")));
            Assert.Equal(-3400, faits[1].Position!.Value.Y);
        }
        // 30 % de l'éventail tombe derrière la ligne (calcul dans le rapport de la tâche) : 18 sur 60, à trois écarts types.
        Assert.InRange(dehors, 7, 29);
        Assert.True(dedans > 0);
    }

    [Fact(DisplayName = "R55, calcul : un segment de longueur nulle « entre » dans le cercle à la part 0 s'il y est déjà, jamais sinon ; un segment qui passe à côté, derrière ou avant n'y entre pas")]
    public void R55_EntreeDansLeCercle()
    {
        MethodInfo m = typeof(PhysiqueDuPas).GetMethod("EntreeDansLeCercle", BindingFlags.NonPublic | BindingFlags.Static)!;
        double? Entree(double x0, double y0, double x1, double y1, double px, double py) => (double?)m.Invoke(null, new object[] { x0, y0, x1, y1, px, py, 0.5 });
        Assert.Equal(0.0, Entree(0, 0, 0, 0, 0.3, 0));
        Assert.Null(Entree(0, 0, 0, 0, 0.6, 0));
        Assert.Equal(0.0, Entree(0, 0, 2, 0, 0.3, 0));
        Assert.Equal(0.25, Entree(0, 0, 2, 0, 1.0, 0)!.Value, 12);
        Assert.Null(Entree(0, 0, 2, 0, 1.0, 0.6));
        Assert.Null(Entree(0, 0, 2, 0, -1.0, 0));
        Assert.Null(Entree(0, 0, 2, 0, 3.0, 0));
    }

    // ------------------------------------------------------------------ R56 : les issues

    [Theory(DisplayName = "R56, Cas limites : un tir qui passe exactement sur le poteau (|y| = 3,66) est non cadré ; un centimètre à l'intérieur, il est cadré")]
    [InlineData("3.66", "non_cadre")]
    [InlineData("3.65", "cadre")]
    public void R56_ExactementSurLePoteau(string v, string issue)
    {
        // Le tireur est en face du point visé : le ballon ne dévie pas d'un cheveu.
        string racine = Essai("\"A\"", Tenu("A", 10), 30, Joueur("A", 10, "force_puis_fige", $"[89, {v}]", geste: Tir($"[-{v}, 1.0]")));
        Evenement tir = LeTir(Jouer(racine, "essai"));
        Assert.Equal((issue, $"[-{v},1.00]"), (tir.Issue, Champ(tir, "franchit")));
    }

    [Theory(DisplayName = "R56, R4, R66 : si la période (ou la situation) se termine pendant le vol, le tir reçoit « sans_suite » ; « franchit » garde le point que la trajectoire aurait atteint ; puis « ballon_mort » et « fin_de_periode »")]
    [InlineData(true)]
    [InlineData(false)]
    public void R56_SansSuite(bool parLaDuree)
    {
        string racine = Depot.CopieDesDonnees();
        if (parLaDuree) Depot.Remplacer(racine, "donnees/situations/s42.json", "\"duree\": 30", "\"duree\": 5");
        else AvecReglage("match.jeu_effectif_par_periode", "5", racine);
        Evenement[] tous = Jouer(racine, "s42").OfType<Evenement>().Where(e => e.Genre != "phase").ToArray();
        Assert.Equal("tir:sans_suite ballon_mort:fin_de_periode fin_de_periode:periode_1", Suite(tous));
        Assert.Equal(("[-2.66,1.00]", "null", "5"), (Champ(tous[0], "franchit"), Champ(tous[0], "contre_par"), Champ(tous[0], "pas_fin")));
        Assert.All(tous.Skip(1), e => Assert.Equal(5L, e.Pas));
    }

    // ------------------------------------------------------------------ R69 : l'arrêt

    [Theory(DisplayName = "R69, mécanisme des trois réglages du gardien provisoire : même graine, même tir (l'exemple 2, but pour 3 cm), un réglage changé, et le but devient un arrêt : portée 1,3 m, réaction 0,30 s, plongeon 4,5 m/s. À l'inverse, portée 0,5 m : l'arrêt de « s42-arret » devient un but")]
    [InlineData("s42", null, null, "but")]
    [InlineData("s42", "gardien_provisoire.portee", "1.3", "arret")]
    [InlineData("s42", "gardien_provisoire.reaction", "0.30", "arret")]
    [InlineData("s42", "gardien_provisoire.vitesse_plongeon", "4.5", "arret")]
    [InlineData("s42-arret", null, null, "arret")]
    [InlineData("s42-arret", "gardien_provisoire.portee", "0.5", "but")]
    public void R69_Reglages(string situation, string? reglage, string? valeur, string attendu)
    {
        string racine = reglage == null ? Depot.Racine : AvecReglage(reglage, valeur!);
        Evenement[] faits = Faits(Jouer(racine, situation));
        Assert.Equal("cadre", faits[0].Issue);
        Assert.Equal(attendu, faits[1].Genre);
    }

    [Fact(DisplayName = "S27, R69, R64, R65 : tir de 8 m sans erreur, gardien non figé à sa place : portée 1,28 m pour un écart de 2,66 m. « tir » (cadre), « but » (A10, pour A), « ballon_mort » (but) au pas 4 ; le ballon finit au fond du filet (R92), le gardien B1 va l'y prendre et le renvoie au sol vers le centre (R94), où B10 l'attend ; coup d'envoi pour B, remis par B10 (à égalité avec B11, le plus petit numéro) au pas 59, 5,5 s après le but (56 et 5,2 s avant la tâche 2.1b : le gardien court désormais à « gardien_provisoire.vitesse », R68) (A10, figé par le fichier, ne compte pas dans R95) ; puis B10 joue l'engagement : une « passe » qui porte « remise » : coup_d_envoi (R50, R67, tâche 1.4c1)")]
    public void S27_ButEtEngagement()
    {
        var lignes = Jouer(Depot.Racine, "s27");
        Evenement[] faits = Faits(lignes);
        Assert.Equal("tir:cadre but:valide ballon_mort:but possession:remise remise_en_jeu:jouee", Suite(faits.Take(5)));
        Assert.Equal(("[-2.66,1.00]", "4"), (Champ(faits[0], "franchit"), Champ(faits[0], "pas_fin")));
        // La remise est jouée au pas 59, quand B10, au centre depuis le pas 54, a pris le renvoi du gardien ; il passe au pas suivant, sans attendre « controle.delai ».
        Assert.Equal(59L, faits[4].Pas);
        Evenement engagement = faits.First(e => e.Genre == "passe");
        Assert.Equal((60L, 10, "B", "\"coup_d_envoi\"", "11"), (engagement.Pas, engagement.Joueur!.Value, engagement.Equipe, Champ(engagement, "remise"), Champ(engagement, "vise")));
        Assert.Equal((4L, 10, "A", "\"A\"", new PointCm(5250, -266)), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, Champ(faits[1], "pour"), faits[1].Position!.Value));
        Assert.Equal("\"B\"", Champ(faits[2], "equipe_remise"));
        Assert.Equal((10, "B", "\"coup_d_envoi\"", new PointCm(0, 0)), (faits[4].Joueur!.Value, faits[4].Equipe, Champ(faits[4], "sorte"), faits[4].Position!.Value));
        // Le gardien a tenté l'arrêt (il décide) : son geste est écrit dans la trame du pas 4.
        Assert.Equal("\"ARRETER\"", GesteDe(Trames(lignes)[4], "B", 1));
        // R95, point 3 : A10, figé par le fichier dans le camp de B, ne compte pas ; le coup d'envoi ne l'attend pas.
        Assert.Equal(new PointCm(4450, 0), Trames(lignes)[59].JoueursA.Single(j => j.Numero == 10).Position);

        // R92, le filet (valeurs de calculs/ballon.py : fond du filet en (107,00 ; 3,33), immobile 9 pas après le but).
        // Au pas du but le ballon est déjà derrière la ligne, à 1,08 m de haut ; il bute au fond, 2 m derrière, au pas 5,
        // tombe droit, sans rebond, et repose au sol au pas 13. Il n'est plus posé d'un coup au centre.
        Trame[] t = Trames(lignes);
        Assert.Equal(("mort", 108L), (EtatDuBallon(t[4]), t[4].Ballon.HauteurCm));
        Assert.InRange(t[4].Ballon.Position.X, 5251, 5449);
        // (Le journal écrit −3,32 : le calcul donne 3,325, le programme l'affiche 3,33.)
        Assert.All(Enumerable.Range(5, 11), pas => Assert.Equal(new PointCm(5450, -332), t[pas].Ballon.Position));
        Assert.True(t[12].Ballon.HauteurCm > 0);
        Assert.All(Enumerable.Range(13, 3), pas => Assert.Equal((0L, new PointCm(5450, -332)), (t[pas].Ballon.HauteurCm, t[pas].Ballon.Position)));
        Assert.All(Enumerable.Range(5, 11), pas => Assert.True(t[pas].Ballon.HauteurCm <= 244));
        // R94, R68 (tâche 2.1b) : le gardien B1 (motif « remise ») entre dans le filet à 3 m/s (« remise.allure » × « gardien_provisoire.vitesse »),
        // prend le ballon au pas 19, 1,5 s après le but (defense.py, partie 8 : 1,5 s ; 1,2 s quand il courait à la vitesse de ses attributs),
        // et le renvoie au pas suivant : 54 m au sol, parti à 25 m/s.
        Assert.Equal("\"remise\"", MotifDe(t[5], "B", 1));
        PointCm b1 = t[19].JoueursB.Single(j => j.Numero == 1).Position;
        Assert.True(b1.X > 5250);
        Assert.NotEqual(t[18].JoueursB.Single(j => j.Numero == 1).Position, t[18].Ballon.Position);
        Assert.Equal(b1, t[19].Ballon.Position);
        Assert.InRange(Ecart(t[20].Ballon.Position, t[19].Ballon.Position), 2.40, 2.50);
        Assert.Equal("\"gardien\"", MotifDe(t[20], "B", 1));
        // Sorti dans le filet, le gardien revient en courant : il n'est pas ramené d'un coup sur sa ligne.
        Assert.All(Enumerable.Range(20, 30), pas => Assert.True(Ecart(t[pas].JoueursB.Single(j => j.Numero == 1).Position, t[pas - 1].JoueursB.Single(j => j.Numero == 1).Position) <= 0.51, $"Le gardien saute au pas {pas}."));
        // Le renvoi roule droit vers le centre, en ralentissant, et reste « mort » : rien n'est écrit au journal (ce n'est pas une passe).
        Assert.All(Enumerable.Range(22, 37), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) < Ecart(t[pas - 1].Ballon.Position, t[pas - 2].Ballon.Position) + 0.011));
        Assert.All(Enumerable.Range(4, 55), pas => Assert.Equal("mort", EtatDuBallon(t[pas])));
        Assert.Equal(1, faits.Count(e => e.Genre == "passe" && e.Pas <= 60));
        // R94, point 3 : B10 (motif « remise ») va au centre et non au ballon ; il y est posé au pas 54 et prend le renvoi au pas 59, 5,5 s après le but, à 7,0 m/s (defense.py, partie 8 : 5,5 s).
        PointCm B10(int pas) => t[pas].JoueursB.Single(j => j.Numero == 10).Position;
        Assert.Equal("\"remise\"", MotifDe(t[5], "B", 10));
        Assert.True(Ecart(B10(30), new PointCm(0, 0)) < Ecart(B10(5), new PointCm(0, 0)));
        Assert.Equal((new PointCm(0, 0), new PointCm(0, 0), new PointCm(0, 0), "tenu"), (B10(54), B10(59), t[59].Ballon.Position, EtatDuBallon(t[59])));
        Assert.InRange(Ecart(t[58].Ballon.Position, t[57].Ballon.Position), 0.60, 0.75);
        // Du tir à l'engagement, le ballon ne fait jamais plus de 2,5 m en un pas (le renvoi à 25 m/s) : il ne saute plus.
        Assert.All(Enumerable.Range(1, 59), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) <= 2.51, $"Le ballon saute au pas {pas}."));
    }

    [Fact(DisplayName = "R95, s27-engagement (demande de Raphaël : « l'équipe engage avant que l'équipe ayant marqué se soit replacée ») : le même but, mais le buteur A10 décide après son tir. Le ballon est au centre au pas 59 (56 avant la tâche 2.1b, R68) ; le coup d'envoi attend le pas 119, 11,5 s après le but (ballon.py : 11,0 s), quand A10, revenu au trot (4,2 m/s), a repassé la ligne médiane ; à ce pas aucun joueur n'est dans le camp adverse et aucun adversaire dans le rond central")]
    public void R95_Engagement()
    {
        var lignes = Jouer(Depot.Racine, "s27-engagement");
        Evenement[] faits = Faits(lignes);
        Trame[] t = Trames(lignes);
        Assert.Equal("tir:cadre but:valide ballon_mort:but possession:remise remise_en_jeu:jouee", Suite(faits.Take(5)));
        Assert.Equal((4L, 119L, "\"coup_d_envoi\""), (faits[1].Pas, faits[4].Pas, Champ(faits[4], "sorte")));
        PointCm A(int pas, int numero) => t[pas].JoueursA.Single(j => j.Numero == numero).Position;
        // Le ballon, lui, est prêt bien avant : B10 le tient au centre, ballon aux pieds, motif « remise », du pas 59 au pas 118 (R50, R95).
        Assert.All(Enumerable.Range(59, 60), pas =>
        {
            Assert.Equal(("mort", new PointCm(0, 0)), (EtatDuBallon(t[pas]), t[pas].Ballon.Position));
            Assert.Equal(new PointCm(0, 0), t[pas].JoueursB.Single(j => j.Numero == 10).Position);
            Assert.Equal("\"remise\"", MotifDe(t[pas], "B", 10));
            // Tant que A10 est dans le camp de B (x > 0 : A attaque vers les x croissants), rien n'est joué.
            Assert.True(A(pas, 10).X > 0, $"Au pas {pas}, A10 est déjà dans son camp et le coup d'envoi n'est pas joué.");
        });
        // R95, point 2 : A10 se replace au trot, « remise.allure » (0,6 × 7 = 4,2 m/s), jamais en sprint, bien qu'il soit à plus de
        // « placement.distance_sprint » de sa cible.
        Assert.All(Enumerable.Range(6, 113), pas => Assert.True(Ecart(A(pas, 10), A(pas - 1, 10)) <= 0.43, $"A10 sprinte au pas {pas}."));
        Assert.InRange(Ecart(A(60, 10), A(59, 10)), 0.41, 0.43);
        // Au pas du coup d'envoi : A10 est posé sur la ligne médiane, hors du rond central (9,15 m du centre) ; A7 aussi est hors du rond.
        Assert.Equal(new PointCm(0, -915), A(119, 10));
        Assert.All(t[119].JoueursA, j => Assert.True(j.Position.X <= 0 && Ecart(j.Position, new PointCm(0, 0)) >= 9.14));
        Assert.All(t[119].JoueursB, j => Assert.True(j.Position.X >= 0));
        Assert.Equal("tenu", EtatDuBallon(t[119]));
        // La passe d'engagement part au pas suivant et porte « remise » : coup_d_envoi.
        Evenement engagement = faits.First(e => e.Genre == "passe");
        Assert.Equal((120L, 10, "B", "\"coup_d_envoi\""), (engagement.Pas, engagement.Joueur!.Value, engagement.Equipe, Champ(engagement, "remise")));
    }

    // ------------------------------------------------------------------ R91, R92, R94 : après la ligne (ballon naturel, 2026-12-11)

    [Fact(DisplayName = "R92 : le filet arrête aussi le ballon par le haut. Tir sous la barre (2,40 m) qui monte encore : dans le filet il ne dépasse pas 2,44 m, bute au fond, 2 m derrière la ligne, tombe droit et ne rebondit pas")]
    public void R92_HautDuFilet()
    {
        var lignes = Jouer(Exemple2(Tir("[0, 2.4]"), 40, "fige"), "essai");
        Evenement[] faits = Faits(lignes);
        Assert.Equal("tir:cadre but:valide ballon_mort:but", Suite(faits.Take(3)));
        Trame[] t = Trames(lignes);
        int but = (int)faits[1].Pas;
        // Sans le filet, le ballon serait à 2,40 m × (distance parcourue / 16 m), plus de 2,44 m, à la fin du pas du but.
        Assert.Equal((new PointCm(5450, 0), 244L, "mort"), (t[but].Ballon.Position, t[but].Ballon.HauteurCm, EtatDuBallon(t[but])));
        Assert.Equal(244, t.Max(x => x.Ballon.HauteurCm));
        // Il tombe droit : même point au sol, hauteur qui ne remonte jamais (pas de rebond), puis au sol pour de bon.
        Assert.All(Enumerable.Range(but + 1, 40 - but), pas =>
        {
            Assert.Equal(new PointCm(5450, 0), t[pas].Ballon.Position);
            Assert.True(t[pas].Ballon.HauteurCm <= t[pas - 1].Ballon.HauteurCm, $"Le ballon remonte au pas {pas}.");
        });
        Assert.Equal(0, t[40].Ballon.HauteurCm);
        Assert.True(t[but + 3].Ballon.HauteurCm > 0);
    }

    [Theory(DisplayName = "R91 : un tir à ras de terre qui sort à côté du but continue en ROULANT derrière la ligne (il ne s'envole pas, il ne passe pas sous le terrain), ralentit et bute contre la limite, 6 m plus loin ; de même avec une erreur vers le bas")]
    [InlineData(0.0)]
    [InlineData(-2.0)]
    public void R91_TirARasDeTerre(double z2)
    {
        string racine = Essai("\"A\"", Tenu("A", 10), 40, Joueur("A", 10, "libre", "[89, 0]"));
        var decision = new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? TirerVers(-6.0, 0.0, null, PhysiqueDuPas.ErreurImposee, new[] { 0.0, z2 }) : null));
        var lignes = Jouer(racine, "essai", 1, decision);
        Evenement[] faits = Faits(lignes);
        Assert.Equal("tir:non_cadre ballon_mort:sortie_de_but", Suite(faits.Take(2)));
        Trame[] t = Trames(lignes);
        Assert.All(t, x => Assert.Equal(0, x.Ballon.HauteurCm));
        int sortie = (int)faits[1].Pas;
        // Derrière la ligne il roule et freine (R12) : chaque pas est plus court que le précédent ; puis la limite l'arrête.
        Assert.True(t[sortie].Ballon.Position.X > 5250);
        Assert.True(Ecart(t[sortie + 2].Ballon.Position, t[sortie + 1].Ballon.Position) < Ecart(t[sortie].Ballon.Position, t[sortie - 1].Ballon.Position));
        Assert.Equal(5850, t[40].Ballon.Position.X);
        Assert.Equal(t[40].Ballon.Position, t[30].Ballon.Position);
    }

    [Fact(DisplayName = "R94, point 3 : si le tireur n'est pas encore au centre quand le renvoi du gardien y passe, le ballon continue, s'arrête de lui-même 17 m plus loin, et le tireur va le chercher, le rapporte au centre et engage ; pendant que le renvoi roule, il va au centre et non au ballon")]
    public void R94_RenvoiQuePersonneNAttend()
    {
        // S27, mais le seul joueur de champ de B est posté loin, en (95 ; 30) : à 4,2 m/s il lui faut 12 s pour venir au centre.
        string racine = Essai("\"A\"", Tenu("A", 10), 450,
            Joueur("A", 10, "force_puis_fige", "[97, 0]", geste: Tir()), Joueur("B", 1, "libre", "[103, 0]"), Joueur("B", 10, "libre", poste: "[95, 30]"));
        var lignes = Jouer(racine, "essai");
        Evenement[] faits = Faits(lignes);
        Assert.Equal("tir:cadre but:valide ballon_mort:but possession:remise remise_en_jeu:jouee", Suite(faits.Take(5)));
        Trame[] t = Trames(lignes);
        int but = (int)faits[1].Pas, remise = (int)faits[4].Pas;
        PointCm B10(int pas) => J(t[pas], "B", 10).Position;
        PointCm centre = new(0, 0);
        // Le renvoi (parti du filet vers le pas 17) franchit le centre sans que personne le prenne, et s'arrête au-delà.
        int arret = Enumerable.Range(60, remise - 60).First(pas => t[pas].Ballon.Position == t[pas + 1].Ballon.Position);
        PointCm repos = t[arret].Ballon.Position;
        // Frappé au plafond de 25 m/s (54 m à parcourir), il passe au centre à 6,9 m/s et roule encore 17,3 m (R12).
        Assert.InRange(Ecart(repos, centre), 16.8, 17.8);
        Assert.True(repos.X < 0);
        // Tant qu'il roule, B10 va vers le centre et non vers le ballon : il s'en rapproche à chaque pas, ou il y est déjà ;
        // il en est encore loin au pas où le ballon franchit la médiane.
        int passage = Enumerable.Range(but, arret - but).First(pas => t[pas].Ballon.Position.X < 0);
        Assert.True(Ecart(B10(passage), centre) > 5.0, $"B10 est à {Ecart(B10(passage), centre)} m du centre au passage du ballon.");
        Assert.All(Enumerable.Range(but + 3, arret - but - 3), pas => Assert.True(Ecart(B10(pas), centre) < Ecart(B10(pas - 1), centre) || Ecart(B10(pas), centre) < 0.05, $"B10 s'éloigne du centre au pas {pas}."));
        // Ensuite il va le chercher : il le ramasse là où il s'est arrêté, puis le porte au centre.
        int ramassage = Enumerable.Range(arret, remise - arret).First(pas => t[pas].Ballon.Position == B10(pas));
        Assert.True(Ecart(B10(ramassage), repos) <= 1.0);
        Assert.All(Enumerable.Range(arret, ramassage - arret), pas => Assert.Equal(repos, t[pas].Ballon.Position));
        Assert.All(Enumerable.Range(ramassage, remise - ramassage + 1), pas => Assert.Equal(B10(pas), t[pas].Ballon.Position));
        Assert.Equal((centre, "tenu", 10, "B"), (t[remise].Ballon.Position, EtatDuBallon(t[remise]), faits[4].Joueur!.Value, faits[4].Equipe));
        Assert.All(Enumerable.Range(but, remise - but), pas => Assert.Equal("mort", EtatDuBallon(t[pas])));
        Assert.All(Enumerable.Range(1, remise), pas => Assert.True(Ecart(t[pas].Ballon.Position, t[pas - 1].Ballon.Position) <= 2.51, $"Le ballon saute au pas {pas}."));
    }

    [Fact(DisplayName = "R69 (réponse à P15) : après « capte », le ballon est tenu par le gardien, à sa position de ce pas ; son geste ARRETER est dans la trame ; l'arrêt ne tire rien")]
    public void R69_ApresLArret()
    {
        var lignes = Jouer(Depot.Racine, "s42-arret");
        Evenement[] faits = Faits(lignes);
        // Depuis la tâche 1.4c1 (R68), le gardien suit le ballon devant son but pendant le vol : l'arrêt est écrit là où il est au pas 8.
        PointCm gardien = Trames(lignes)[8].JoueursB.Single(j => j.Numero == 1).Position;
        Assert.NotEqual(new PointCm(5050, 0), gardien);
        Assert.Equal((8L, 1, "B", gardien), (faits[1].Pas, faits[1].Joueur!.Value, faits[1].Equipe, faits[1].Position!.Value));
        Assert.Equal((1, "B", "10"), (faits[2].Joueur!.Value, faits[2].Equipe, Champ(faits[2], "perdue_par")));
        Trame[] t = Trames(lignes);
        Assert.Equal("libre", EtatDuBallon(t[7]));
        Assert.Equal("\"ARRETER\"", GesteDe(t[8], "B", 1));
        for (int k = 8; k < t.Length - 1; k++)
        {
            Assert.Equal("tenu", EtatDuBallon(t[k]));
            Assert.Equal("{\"equipe\":\"B\",\"numero\":1}", t[k].Ballon.ChampsAjoutes[1].Valeur.EnJson());
            // Le ballon est sur le gardien, qui revient à 2 m devant son but (R68) : il l'emmène.
            Assert.Equal((t[k].JoueursB.Single(j => j.Numero == 1).Position, 0L), (t[k].Ballon.Position, t[k].Ballon.HauteurCm));
        }
    }

    [Theory(DisplayName = "R69 : l'écart se mesure avec la position du gardien AU PAS DE LA FRAPPE (son plongeon est déjà dans sa portée). Un gardien qui court vers le point visé pendant le vol n'arrête pas le tir de l'exemple 2 ; un gardien qui s'en éloigne arrête quand même celui de « s42-arret », et tient le ballon là où il est arrivé")]
    [InlineData(0.0, 0.0, -2.66, "but")]
    [InlineData(0.5, 1.0, 3.0, "arret")]
    public void R69_PositionAuPasDeLaFrappe(double z1, double z2, double cibleY, string attendu)
    {
        string racine = Essai("\"A\"", Tenu("A", 10), 30, Joueur("A", 10, "libre", "[89, 0]"), Joueur("B", 1, "libre", "[103, 0]"));
        var decision = new DecisionDEssai((photo, j) => j.Equipe == "A"
            ? Rester(j, photo.Pas == 0 ? TirerVers(-2.66, 1.0, null, PhysiqueDuPas.ErreurImposee, new[] { z1, z2 }) : null)
            : Aller(50.5, cibleY, "gardien"));
        var lignes = Jouer(racine, "essai", 1, decision);
        Evenement[] faits = Faits(lignes);
        Assert.Equal(attendu, faits[1].Genre);
        Trame t8 = Trames(lignes)[8];
        PointCm gardien = J(t8, "B", 1).Position;
        // En 0,8 s il a couru plus d'un mètre dans le sens de sa cible.
        Assert.True(Math.Abs(gardien.Y) > 100 && Math.Sign(gardien.Y) == Math.Sign(cibleY), $"gardien en {gardien}");
        if (attendu == "arret")
        {
            Assert.Equal(gardien, faits[1].Position!.Value);
            Assert.Equal(("tenu", gardien), (EtatDuBallon(t8), t8.Ballon.Position));
        }
    }

    [Fact(DisplayName = "R69, règle 5 : un gardien qui ne décide pas mais demande ARRETER tente l'arrêt au pas où le tir cadré atteint sa ligne ; aux autres pas, son geste est refusé et compté")]
    public void R69_ArreterDemande()
    {
        string racine = Essai("\"A\"", Tenu("A", 10), 12, Joueur("A", 10, "libre", "[89, 0]"), Joueur("B", 1, "libre", "[103, 0]"));
        var decision = new DecisionDEssai((photo, j) => j.Equipe == "A"
            ? Rester(j, photo.Pas == 0 ? TirerVers(-2.66, 1.0, null, PhysiqueDuPas.ErreurImposee, new[] { 0.5, 1.0 }) : null)
            : Rester(j, new Geste("ARRETER", Valeur.ObjetVide), motif: null));
        Evenement[] faits = Faits(Jouer(racine, "essai", 1, decision));
        Assert.Contains(faits, e => e.Genre == "arret" && e.Pas == 8 && e.Joueur == 1);
        Evenement[] anomalies = faits.Where(e => e.Genre == PhysiqueDuPas.GenreAnomalie).ToArray();
        Assert.Equal(new long[] { 1, 2, 3, 4, 5, 6, 7, 9, 10, 11, 12 }, anomalies.Select(a => a.Pas));
        Assert.All(anomalies, a => Assert.Equal(("ARRETER", "aucun tir cadré n'a atteint sa ligne de but à ce pas (R69)"), (a.ChampPropre("action")!.EnTexte(), a.ChampPropre("raison")!.EnTexte())));
    }

    // ------------------------------------------------------------------ S25, forme principale

    [Fact(DisplayName = "S25, forme principale, R54, R56, R63, R65 : le tir franchit la ligne en y = −6 au pas 8 : « tir » (non_cadre), « ballon_mort » (sortie_de_but), six mètres pour B, ballon en (99,5 ; 0), remis par le gardien B1 ; pas de corner")]
    public void S25_SixMetres()
    {
        var lignes = Jouer(Depot.Racine, "s25");
        Evenement[] faits = Faits(lignes);
        Assert.Equal("tir:non_cadre ballon_mort:sortie_de_but possession:remise remise_en_jeu:jouee", Suite(faits.Take(4)));
        // Tâche 1.4c1 (R71, R50) : le gardien joue le six mètres au pas suivant, une « passe » qui porte « remise » : six_metres.
        Evenement relance = faits.First(e => e.Genre == "passe");
        Assert.Equal((faits[3].Pas + 1, 1, "B", "\"six_metres\""), (relance.Pas, relance.Joueur!.Value, relance.Equipe, Champ(relance, "remise")));
        Assert.Equal(("[-6.00,1.00]", "[-6.00,1.00]", "8"), (Champ(faits[0], "vise_but"), Champ(faits[0], "franchit"), Champ(faits[0], "pas_fin")));
        Assert.Equal((8L, new PointCm(5250, -600), "\"B\""), (faits[1].Pas, faits[1].Position!.Value, Champ(faits[1], "equipe_remise")));
        Assert.Equal((1, "B", "\"six_metres\"", new PointCm(4700, 0)), (faits[3].Joueur!.Value, faits[3].Equipe, Champ(faits[3], "sorte"), faits[3].Position!.Value));
        Assert.DoesNotContain(faits.Take(4), e => e.Genre is "but" or "arret");
    }

    // ------------------------------------------------------------------ R70 : la prise du gardien

    [Fact(DisplayName = "S28, R70, R60 : la passe trop longue arrive à 1,2 m du gardien adverse au pas 18 (14 avant le 2026-12-11 : elle freine plus fort) : il la prend sans tirage. « controle » (reussi, nature interception), « passe » (interceptee, arrivée en (101,8 ; 0), touchée par B1), « possession » (gardien) ; il tient le ballon 30 pas (gardien_provisoire.delai_relance), puis relance par une passe au pas 48 (R71) ; jusqu'à la relance, toute graine donne le même journal")]
    public void S28_PriseDuGardien()
    {
        var lignes = Jouer(Depot.Racine, "s28");
        Evenement[] faits = Faits(lignes);
        Assert.Equal("controle:reussi passe:interceptee possession:gardien", Suite(faits.Take(3)));
        Assert.Equal((18L, 1, "B", "\"interception\""), (faits[0].Pas, faits[0].Joueur!.Value, faits[0].Equipe, Champ(faits[0], "nature")));
        Assert.Equal(("[49.30,0.00]", "{\"equipe\":\"B\",\"numero\":1}", "18"), (Champ(faits[1], "arrivee"), Champ(faits[1], "touche_par"), Champ(faits[1], "pas_fin")));
        Assert.Equal((1, "B", "7"), (faits[2].Joueur!.Value, faits[2].Equipe, Champ(faits[2], "perdue_par")));
        Trame[] t = Trames(lignes);
        Assert.Equal("\"CONTROLER\"", GesteDe(t[18], "B", 1));
        for (int k = 18; k < 48; k++) Assert.Equal(("tenu", new PointCm(5050, 0)), (EtatDuBallon(t[k]), t[k].Ballon.Position));
        // R71 : une seule décision, 30 pas après la prise : une passe (jamais une conduite ni un tir, R72), frappée au pas 48.
        Evenement relance = faits.First(e => e.Pas > 18 && e.Genre is "passe" or "degagement");
        Assert.Equal((48L, 1, "B", "passe", "\"non\""), (relance.Pas, relance.Joueur!.Value, relance.Equipe, relance.Genre, Champ(relance, "remise")));
        Assert.Equal("libre", EtatDuBallon(t[48]));
        Assert.DoesNotContain(faits, e => e.Joueur == 1 && e.Equipe == "B" && e.Genre is "conduite" or "tir" or "centre");
        // Jusqu'à la relance, aucun tirage : les trames 0 à 47 sont les mêmes pour toute graine (le bruit de R48 commence avec la décision du gardien).
        for (long graine = 2; graine <= 6; graine++)
            Assert.Equal(t.Take(48).Select(x => x.Ballon.Position), Trames(Jouer(Depot.Racine, "s28", graine)).Take(48).Select(x => x.Ballon.Position));
    }

    [Fact(DisplayName = "R70, R72 : un gardien figé ne prend pas le ballon : la passe de S28 continue et entre dans le but (« passe » sortie, « but » de A7)")]
    public void R70_GardienFige()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/s28.json", "\"numero\": 1,\n      \"statut\": \"libre\"", "\"numero\": 1,\n      \"statut\": \"fige\"");
        Evenement[] faits = Faits(Jouer(racine, "s28"));
        Assert.DoesNotContain(faits, e => e.Genre == "controle");
        Assert.Equal("passe:sortie but:valide ballon_mort:but possession:remise", Suite(faits.Take(4)));
        Assert.Equal((7, "A"), (faits[1].Joueur!.Value, faits[1].Equipe));
    }

    [Fact(DisplayName = "R70, R60 : la prise d'une passe d'un partenaire est « recue » (nature reception) ; la possession ne change pas, aucune ligne « possession »")]
    public void R70_PasseEnRetrait()
    {
        string racine = Essai("\"B\"", Tenu("B", 4), 30, Joueur("B", 1, "libre", "[103, 0]"), Joueur("B", 4, "force_puis_fige", "[90, 0]", geste: Passe("[103, 0]", "null", "sol")));
        Evenement[] faits = Faits(Jouer(racine, "essai"));
        Assert.Equal("controle:reussi passe:recue", Suite(faits));
        Assert.Equal((1, "B", "\"reception\""), (faits[0].Joueur!.Value, faits[0].Equipe, Champ(faits[0], "nature")));
        Assert.Equal(("[49.30,0.00]", "{\"equipe\":\"B\",\"numero\":1}"), (Champ(faits[1], "arrivee"), Champ(faits[1], "touche_par")));
    }

    [Theory(DisplayName = "R70, S35 (variante « gardien seul ») : un ballon lobé qui arrive à 1,2 m du gardien à 0,68 m du sol (2,44 m au plus) est pris, au pas 30, en (101,8 ; 0) ; un ballon qui passe à 8 m au-dessus de lui ne l'est pas")]
    [InlineData("[57.5, 0]", "[102.5, 0]", "[103, 0]", true)]
    [InlineData("[60, 0]", "[100, 0]", "[80, 0]", false)]
    public void R70_Hauteur(string passeur, string point, string gardien, bool pris)
    {
        string racine = Essai("\"A\"", Tenu("A", 7), 34, Joueur("A", 7, "force_puis_fige", passeur, geste: Passe(point, "null", "lobee")), Joueur("B", 1, "libre", gardien));
        Evenement[] faits = Faits(Jouer(racine, "essai"));
        if (!pris)
        {
            Assert.DoesNotContain(faits, e => e.Genre == "controle");
            return;
        }
        Assert.Equal("controle:reussi passe:interceptee possession:gardien", Suite(faits));
        Assert.Equal((30L, "[49.30,0.00]"), (faits[0].Pas, Champ(faits[1], "arrivee")));
    }

    [Theory(DisplayName = "R70, R1 (opération 6, réponse à P7), R58 : ballon à l'arrêt. Gardien et joueur de champ à égale distance (1 m) : le gardien passe avant, sans tirage. Joueur de champ plus près : c'est lui qui tente. Gardien seul à 1,1 m (plus que « controle.rayon », moins que sa portée) : il le prend. Gardien qui ne décide pas mais demande CONTROLER : il le prend")]
    [InlineData("[101, 0]", "[99, 0]", true, "B1")]
    [InlineData("[101.1, 0]", "[99.1, 0]", true, "A9")]
    [InlineData("[101.1, 0]", null, true, "B1")]
    [InlineData("[101.1, 0]", null, false, "B1")]
    public void R70_PrioriteEtPortee(string gardien, string? attaquant, bool gardienDecide, string attendu)
    {
        var joueurs = new List<string> { Joueur("B", 1, "libre", gardien) };
        if (attaquant != null) joueurs.Add(Joueur("A", 9, "libre", attaquant));
        string racine = Essai("\"A\"", Libre("[100, 0]"), 3, joueurs.ToArray());
        var decision = new DecisionDEssai((_, j) => j.EstGardien && !gardienDecide ? Rester(j, new Geste("CONTROLER", Valeur.ObjetVide), motif: null) : Rester(j));
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement controle = Faits(Jouer(racine, "essai", graine, decision)).First(e => e.Genre == "controle");
            Assert.Equal((1L, attendu), (controle.Pas, controle.Equipe + controle.Joueur));
            if (attendu == "B1") Assert.Equal(("reussi", "\"ballon_libre\""), (controle.Issue, Champ(controle, "nature")));
        }
    }

    [Fact(DisplayName = "R70 (à valider) : le gardien ne reprend pas sa propre passe au pas où elle part : comme tout passeur, il attend « controle.delai_passeur » ; le ballon s'éloigne")]
    public void R70_LeGardienNeReprendPasSaPasse()
    {
        string racine = Essai("\"B\"", Tenu("B", 1), 20, Joueur("B", 1, "libre", "[103, 0]"));
        var decision = new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? PasserVers(32.5, 0.0, 5.0) : null, "gardien"));
        var lignes = Jouer(racine, "essai", 1, decision);
        Assert.DoesNotContain(lignes.OfType<Evenement>(), e => e.Genre == "controle");
        Trame[] t = Trames(lignes);
        Assert.Equal("libre", EtatDuBallon(t[1]));
        // Passe à 5 m/s : le ballon est encore à sa portée (1,2 m) aux pas 1 et 2 ; sans le délai, il le reprendrait aussitôt.
        Assert.True(Ecart(t[1].Ballon.Position, J(t[1], "B", 1).Position) < 1.2 && Ecart(t[2].Ballon.Position, J(t[2], "B", 1).Position) < 1.2, "aux pas 1 et 2 le ballon est encore à sa portée");
        Assert.True(Ecart(t[10].Ballon.Position, J(t[10], "B", 1).Position) > 3.0);
    }

    // ------------------------------------------------------------------ R71, R72, R73 : ce que la Physique en applique

    [Fact(DisplayName = "R71, R73 : ballon en main, le gardien provisoire ne subit aucune pression et ne lit pas ses attributs : sa passe (tirage +2 imposé) part pareil avec un adversaire à 1 m, ou avec « passe » à 100 ; elle change avec « gardien_provisoire.niveau » (100 : erreur divisée par deux)")]
    public void R71_R73_ErreurDuGardien()
    {
        PointCm Ballon(string racine)
        {
            var decision = new DecisionDEssai((photo, j) => Rester(j, j.EstGardien && photo.Pas == 0 ? PasserVers(32.5, 0.0, null, PhysiqueDuPas.ErreurImposee, new[] { 2.0, 0.0 }) : null, j.EstGardien ? "gardien" : null));
            return Trames(Jouer(racine, "essai", 1, decision))[10].Ballon.Position;
        }
        string Gardien(string attributs = "{}") => Joueur("B", 1, "libre", "[103, 0]", attributs: attributs);
        PointCm seul = Ballon(Essai("\"B\"", Tenu("B", 1), 12, Gardien()));
        // Passe vers les x décroissants, tournée de 2 × 2 degrés × E, avec E = 1,5 − 0,5 = 1 : 4 degrés.
        Assert.NotEqual(0, seul.Y);
        Assert.Equal(seul, Ballon(Essai("\"B\"", Tenu("B", 1), 12, Gardien(), Joueur("A", 9, "libre", "[104, 0]"))));
        Assert.Equal(seul, Ballon(Essai("\"B\"", Tenu("B", 1), 12, Gardien("{ \"passe\": 100 }"))));
        PointCm niveau100 = Ballon(AvecReglage("gardien_provisoire.niveau", "100", Essai("\"B\"", Tenu("B", 1), 12, Gardien())));
        Assert.InRange(Math.Abs(niveau100.Y), Math.Abs(seul.Y) * 0.45, Math.Abs(seul.Y) * 0.55);
    }

    [Theory(DisplayName = "R72 : le gardien provisoire ne conduit pas, ne tire pas, ne centre pas : le geste est refusé et compté (règle 5), il garde le ballon")]
    [InlineData("CONDUIRE")]
    [InlineData("TIRER")]
    [InlineData("CENTRER")]
    public void R72_GestesRefuses(string nom)
    {
        string racine = Essai("\"B\"", Tenu("B", 1), 5, Joueur("B", 1, "libre", "[103, 0]"));
        Geste geste = nom switch
        {
            "TIRER" => TirerVers(0.0, 1.0),
            "CONDUIRE" => new Geste(nom, Valeur.Objet(new[] { new Champ("direction", Valeur.Liste(new[] { Valeur.Reel(-1.0), Valeur.Reel(0.0) })) })),
            _ => new Geste(nom, Valeur.Objet(new[] { new Champ("point_vise", Valeur.Liste(new[] { Valeur.Reel(0.0), Valeur.Reel(0.0) })) })),
        };
        var lignes = Jouer(racine, "essai", 1, new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? geste : null, "gardien")));
        Evenement anomalie = Assert.Single(Faits(lignes));
        Assert.Equal((PhysiqueDuPas.GenreAnomalie, 1, "B", nom), (anomalie.Genre, anomalie.Joueur!.Value, anomalie.Equipe, anomalie.ChampPropre("action")!.EnTexte()));
        Assert.Equal("le gardien provisoire ne conduit pas, ne tire pas et ne centre pas (R72)", anomalie.ChampPropre("raison")!.EnTexte());
        Assert.All(Trames(lignes)[..^1], t => Assert.Equal(("tenu", new PointCm(5050, 0)), (EtatDuBallon(t), t.Ballon.Position)));
    }

    // ------------------------------------------------------------------ R60, R62 : les deux tests qui manquaient à la tâche 1.4a

    [Fact(DisplayName = "R60 (réponse à P15) : le passeur qui retouche le premier son propre ballon, « controle.delai_passeur » écoulé, compte comme un partenaire : issue « recue », et « touche_par » porte son propre numéro")]
    public void R60_LePasseurRetouche()
    {
        // A7 pousse le ballon à 3 m/s droit devant : il s'arrête 3 m plus loin (3² / (2 × 1,5)). Seul sur le terrain, il y court (R57).
        string racine = Essai("\"A\"", Tenu("A", 7), 60, Joueur("A", 7, "libre", "[50, 0]"));
        var decision = new DecisionDEssai((photo, j) => Rester(j, photo.Pas == 0 ? PasserVers(3.5, 0.0, 3.0) : null));
        for (long graine = 1; graine <= 20; graine++)
        {
            Evenement[] faits = Faits(Jouer(racine, "essai", graine, decision));
            Evenement controle = faits[0], passe = faits[1];
            Assert.Equal(("controle", 7, "A", "\"reception\""), (controle.Genre, controle.Joueur!.Value, controle.Equipe, Champ(controle, "nature")));
            // Pas avant la fin de son délai : cinq pas après la frappe du pas 1.
            Assert.True(controle.Pas > 6, $"graine {graine} : contrôle au pas {controle.Pas}");
            Assert.Equal(("passe", 1L, 7, "recue"), (passe.Genre, passe.Pas, passe.Joueur!.Value, passe.Issue));
            Assert.Equal(("{\"equipe\":\"A\",\"numero\":7}", controle.Pas.ToString()), (Champ(passe, "touche_par"), Champ(passe, "pas_fin")));
        }
    }

    [Fact(DisplayName = "R62 : les signalements tombent dès qu'un autre joueur touche le ballon. Mise en place de S26, plus B6 sur la trajectoire : quand B6 rate son contrôle et que A10, signalé au départ de la passe, prend ensuite le ballon, il n'y a pas de hors-jeu ; sans B6, il y en a un")]
    public void R62_SignalementsLeves()
    {
        string[] Joueurs(bool avecB6)
        {
            var joueurs = new List<string>
            {
                Joueur("A", 7, "force_puis_fige", "[55, 0]", geste: Passe("[80, 0]", "10", "sol", "25")),
                Joueur("A", 10, "libre", poste: "[80, 0]"),
                Joueur("B", 1, "libre", "[103, 0]"),
                Joueur("B", 4, "libre", poste: "[75, 8]"),
            };
            // B6, sans technique de contrôle, ne décide pas (il ne court pas) mais demande CONTROLER à chaque pas.
            if (avecB6) joueurs.Add(Joueur("B", 6, "libre", "[65, 0]", attributs: "{ \"controle\": 0 }"));
            return joueurs.ToArray();
        }
        // Décision d'essai : chacun reste à son poste. A10 décide (il ira chercher un ballon libre, R57) ; B4 ne décide
        // pas, pour que ce soit A10, et non lui, qui reprenne le ballon que B6 a laissé échapper.
        var decision = new DecisionDEssai((_, j) => j.Equipe == "B" && j.Numero == 6
            ? Rester(j, new Geste("CONTROLER", Valeur.ObjetVide), motif: null)
            : Rester(j, null, j.EstGardien ? "gardien" : j.Equipe == "A" ? "placement" : null));

        // Sans B6 : S26, A10 touche le premier, hors-jeu.
        Evenement[] sans = Faits(Jouer(Essai("\"A\"", Tenu("A", 7), 100, Joueurs(false)), "essai", 1, decision));
        Assert.Contains(sans, e => e.Genre == "hors_jeu" && e.Joueur == 10);

        string racine = Essai("\"A\"", Tenu("A", 7), 100, Joueurs(true));
        int leves = 0;
        for (long graine = 1; graine <= 60; graine++)
        {
            // Tâche 2.2g : B6, prêt (sa réaction est écoulée), ne rate plus qu'une fois sur vingt environ, même sans technique.
            // Une graine sur deux, le test impose son raté (U = 0,99) : le ballon file devant lui, vers A10.
            Evenement[] faits = Faits(Jouer(racine, "essai", graine, decision, tirages: graine % 2 == 0 ? (0.99, 0.0) : null));
            Evenement premier = faits.First(e => e.Genre == "controle");
            Assert.Equal((6, "B"), (premier.Joueur!.Value, premier.Equipe));
            // B6 a touché le premier : quelle que soit la suite, plus de hors-jeu sur cette passe.
            Assert.DoesNotContain(faits, e => e.Genre == "hors_jeu");
            Assert.Equal(premier.Issue == "rate" ? "contree" : "interceptee", faits.Single(e => e.Genre == "passe").Issue);
            if (premier.Issue == "rate" && faits.Any(e => e.Genre == "controle" && e.Equipe == "A" && e.Joueur == 10 && e.Issue == "reussi")) leves++;
        }
        Assert.True(leves >= 15, $"A10, signalé puis libéré, n'a repris le ballon que {leves} fois sur 60 graines");
    }

    // ------------------------------------------------------------------ réglages, empreintes

    [Theory(DisplayName = "1.4b : un réglage du tir ou du gardien provisoire sans sens arrête la situation avant de jouer, en français")]
    [InlineData("gardien_provisoire.niveau", "150", "Le réglage « gardien_provisoire.niveau » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer. Attendu : un niveau de 0 à 100, comme un attribut de joueur")]
    [InlineData("tir.eventail_contre", "400", "Attendu : une ouverture de 0 à 360 degrés")]
    [InlineData("tir.rayon_contre", "-1", "Le réglage « tir.rayon_contre » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle est négative). Attendu : un nombre positif ou nul")]
    [InlineData("gardien_provisoire.portee", "-0.5", "Attendu : un nombre positif ou nul")]
    public void ReglageSansSens(string nom, string valeur, string attendu)
    {
        var r = Lancer(AvecReglage(nom, valeur), "situation", "s42", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains(attendu, r.Erreurs);
        Assert.Contains("Corrige la valeur dans donnees/reglages/agents.json, puis relance.", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
    }

    [Theory(DisplayName = "R2 : chaque situation de la tâche 1.4b, jouée deux fois avec la graine 1, donne la même empreinte, celle du LISEZMOI ; sans tirage (les quatre formes de S42, où personne ne rejoue le ballon avant la fin), toute graine donne la même ; depuis la tâche 1.4c1, S25, S27 et S28 ont une suite jouée, donc des tirages")]
    // R113 (2026-12-15) : la ligne « tir » porte le champ « repli » (« non » pour ces tirs forcés ou retenus par leur note) ; avant :
    // s16 d50b.1c16.b898, s17 6c79.4158.8644, s25 f5a5.9d71.3d00, s27 a7c1.833b.37cd, s27-engagement 871c.1b91.7304, s42 f3e4.e982.0e7c,
    // s42-arret aa41.f0b6.0213, s42-non-cadre 9907.f680.9005, s42-pression 3237.7d0d.6f51 (MoteurAgents.SansTirDeRepli les retrouve).
    [InlineData("s16", "4773.674a.ab6e", true)]
    [InlineData("s17", "ecb8.78f5.e34a", true)]
    [InlineData("s25", "9fcf.6e83.632f", true)]
    [InlineData("s27", "92a2.eb32.95d6", true)]
    [InlineData("s27-engagement", "def4.6450.fdd7", true)]
    [InlineData("s28", "a5b5.dbe6.a971", true)]
    [InlineData("s42", "4170.561e.3b2c", false)]
    [InlineData("s42-arret", "6a06.b1b7.7f91", false)]
    [InlineData("s42-non-cadre", "994a.fdde.7e54", false)]
    [InlineData("s42-pression", "ee01.7f10.2640", false)]
    public void EmpreintesDesSituations(string situation, string empreinte, bool tirage)
    {
        string Empreinte(long graine) => ((Fin)Jouer(Depot.Racine, situation, graine)[^1]).Empreinte;
        Assert.Equal(empreinte, Empreinte(1));
        Assert.Equal(empreinte, Empreinte(1));
        if (tirage) Assert.NotEqual(empreinte, Empreinte(2));
        else Assert.Equal(empreinte, Empreinte(2));
    }

    // ------------------------------------------------------------------ R68, tâche 2.1b : la vitesse et l'accélération du gardien provisoire

    private const string AttributsRapides = "{ \"vitesse\": 90, \"acceleration\": 90 }";

    /// <summary>Une copie des données où le gardien B1 de la situation reçoit ces attributs (les autres joueurs gardent les leurs).</summary>
    private static string GardienAvecAttributs(string situation, string attributs, string? racine = null)
    {
        racine ??= Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        string texte = File.ReadAllText(chemin);
        var motif = new System.Text.RegularExpressions.Regex("(\"equipe\":\\s*\"B\",\\s*\"numero\":\\s*1,[^}]*?(?:\\{[^}]*\\}[^}]*?)*\"attributs\":\\s*)\\{\\s*\\}");
        if (!motif.IsMatch(texte)) throw new InvalidOperationException($"Gardien B1 sans attributs vides introuvable dans {situation}.json : le test est à revoir.");
        File.WriteAllText(chemin, motif.Replace(texte, m => m.Groups[1].Value + attributs, 1));
        return racine;
    }

    private static string EmpreinteDe(string racine, string situation) => ((Fin)Jouer(racine, situation)[^1]).Empreinte;

    /// <summary>Le pas où le gardien B1 ramasse le ballon mort (premier pas où le ballon est sur lui) et le pas de la remise.</summary>
    private static (int Mort, int Ramasse, int Remise) BallonMortDuGardien(List<LigneDuJournal> lignes)
    {
        Evenement[] faits = Faits(lignes);
        Trame[] t = Trames(lignes);
        int mort = (int)faits.First(e => e.Genre == "ballon_mort").Pas;
        int remise = (int)faits.First(e => e.Genre == "remise_en_jeu").Pas;
        int ramasse = Enumerable.Range(mort, remise - mort + 1).First(pas => t[pas].Ballon.Position == J(t[pas], "B", 1).Position);
        return (mort, ramasse, remise);
    }

    [Fact(DisplayName = "R68, R73, tâche 2.1b : la vitesse maximale du gardien provisoire est « gardien_provisoire.vitesse » (5 m/s), son accélération « gardien_provisoire.acceleration » (4 m/s²), son freinage une fois et demie celle-ci (6 m/s²), quels que soient ses attributs ; le test échoue s'il relit ses attributs (à 90 : 8,6 m/s et 5,6 m/s²) ; un joueur de champ aux mêmes attributs garde 8,6 m/s et 5,6 m/s²")]
    public void R68_LeGardienLitSesReglagesPasSesAttributs()
    {
        (PhysiqueDuPas, IReadOnlyList<JoueurVu>) Monter(string racine)
        {
            var donnees = new DonneesDuJeu(racine);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, Moteur(), donnees.LireSituation("essai"), 1);
            return (new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur)), MiseEnPlace.DepuisLeDepart(entree).Photographier().Joueurs);
        }
        string Situation(string attributsDuGardien) => Essai("\"A\"", Tenu("A", 10), 10,
            Joueur("A", 10, "fige", "[89, 0]"), Joueur("B", 1, "libre", "[103, 0]", attributs: attributsDuGardien), Joueur("B", 4, "fige", "[85, 10]", attributs: AttributsRapides));

        foreach (string attributs in new[] { "{}", AttributsRapides, "{ \"vitesse\": 10, \"acceleration\": 10 }" })
        {
            (PhysiqueDuPas physique, IReadOnlyList<JoueurVu> joueurs) = Monter(Situation(attributs));
            JoueurVu gardien = joueurs.Single(j => j.Equipe == "B" && j.Numero == 1);
            Assert.True(gardien.EstGardien);
            Assert.Equal(5.0, physique.VitesseMaximale(gardien), 12);
            Assert.Equal(4.0, physique.AccelerationMaximale(gardien), 12);
            Assert.Equal(6.0, physique.FreinageMaximal(gardien), 12);
            // Aucun autre joueur ne change : B4, joueur de champ à 90, court toujours d'après ses attributs (R7).
            JoueurVu b4 = joueurs.Single(j => j.Equipe == "B" && j.Numero == 4);
            Assert.False(b4.EstGardien);
            Assert.Equal(8.6, physique.VitesseMaximale(b4), 12);
            Assert.Equal(5.6, physique.AccelerationMaximale(b4), 12);
            Assert.Equal(8.4, physique.FreinageMaximal(b4), 12);
        }

        // Ce sont bien les deux réglages qui sont lus : changés dans le fichier, ils changent le gardien et lui seul.
        string racine = Situation(AttributsRapides);
        AvecReglage("gardien_provisoire.vitesse", "6.5", racine);
        AvecReglage("gardien_provisoire.acceleration", "3", racine);
        (PhysiqueDuPas autre, IReadOnlyList<JoueurVu> vus) = Monter(racine);
        JoueurVu g = vus.Single(j => j.EstGardien);
        Assert.Equal((6.5, 3.0, 4.5), (autre.VitesseMaximale(g), autre.AccelerationMaximale(g), autre.FreinageMaximal(g)));
        Assert.Equal(8.6, autre.VitesseMaximale(vus.Single(j => j.Equipe == "B" && j.Numero == 4)), 12);
    }

    [Fact(DisplayName = "R68, S25, tâche 2.1b (valeurs de calculs/defense.py, partie 8) : sortie au pas 8 ; le gardien, à 3 m/s (« remise.allure » × « gardien_provisoire.vitesse »), ramasse le ballon au pas 40, 3,2 s après, le pose au six mètres au pas 96, 8,8 s après, et la remise est jouée à ce pas ; avec le gardien à la vitesse de ses attributs (avant la tâche) : 2,4 s et 7,0 s")]
    public void R68_S25_LeGardienVaChercherLeBallon()
    {
        var lignes = Jouer(Depot.Racine, "s25");
        Assert.Equal((8, 40, 96), BallonMortDuGardien(lignes));
        Trame[] t = Trames(lignes);
        Assert.Equal((new PointCm(4700, 0), new PointCm(4700, 0), "tenu"), (J(t[96], "B", 1).Position, t[96].Ballon.Position, EtatDuBallon(t[96])));
        // Pendant qu'il va chercher le ballon et le rapporte (motif « remise »), il ne dépasse jamais 3 m/s, soit 30 cm par pas.
        Assert.All(Enumerable.Range(10, 86), pas =>
        {
            Assert.Equal("\"remise\"", MotifDe(t[pas], "B", 1));
            Assert.True(Ecart(J(t[pas], "B", 1).Position, J(t[pas - 1], "B", 1).Position) <= 0.315, $"Le gardien dépasse 3 m/s au pas {pas}.");
        });
        Assert.InRange(Ecart(J(t[30], "B", 1).Position, J(t[29], "B", 1).Position), 0.285, 0.315);
        // Sur tout le journal (placement compris, allure 1), jamais plus de 5 m/s.
        Assert.All(Enumerable.Range(1, 200), pas => Assert.True(Ecart(J(t[pas], "B", 1).Position, J(t[pas - 1], "B", 1).Position) <= 0.515, $"Le gardien dépasse 5 m/s au pas {pas}."));
    }

    [Theory(DisplayName = "R68, R73, tâche 2.1b : donner au gardien B1 90 de vitesse et d'accélération ne change rien au journal (même empreinte), dans son placement (S16, S28), quand il va chercher un ballon mort (S25, S27) et quand il court vers une passe qui lui est destinée (S26, R57) ; le test échoue si le gardien relit ses attributs")]
    [InlineData("s16")]
    [InlineData("s25")]
    [InlineData("s26")]
    [InlineData("s27")]
    [InlineData("s28")]
    public void R68_LesAttributsDuGardienNeChangentRien(string situation)
    {
        Assert.Equal(EmpreinteDe(Depot.Racine, situation), EmpreinteDe(GardienAvecAttributs(situation, AttributsRapides), situation));
    }

    [Theory(DisplayName = "R68, tâche 2.1b : les deux réglages agissent. Dans S25, avec « gardien_provisoire.vitesse » à 7 (la vitesse d'un joueur à 50, celle que le code donnait au gardien avant la tâche), la remise revient au pas 78 et le ramassage au pas 32 ; avec « gardien_provisoire.acceleration » à 2, le gardien démarre moins vite et la remise recule")]
    [InlineData("gardien_provisoire.vitesse", "7", 32, 78)]
    [InlineData("gardien_provisoire.acceleration", "2", -1, -1)]
    public void R68_LesReglagesDuGardienAgissent(string nom, string valeur, int ramasse, int remise)
    {
        var mesure = BallonMortDuGardien(Jouer(AvecReglage(nom, valeur), "s25"));
        if (remise >= 0) Assert.Equal((8, ramasse, remise), mesure);
        else
        {
            Assert.Equal(8, mesure.Mort);
            Assert.True(mesure.Ramasse > 40 && mesure.Remise > 96, $"Avec une accélération de 2 m/s², ramassage au pas {mesure.Ramasse} et remise au pas {mesure.Remise} : pas plus tard qu'avec 4 m/s².");
        }
    }

    [Theory(DisplayName = "R68, R57, tâche 2.1b : le temps d'accès au ballon du gardien provisoire se calcule aussi avec ses deux réglages. Passe en retrait au sol de B4 vers le gardien, qui arrive à 5 m de lui sur le côté : ses attributs (90 ou 10) ne changent pas le journal ; « gardien_provisoire.vitesse » à 8 le change")]
    [InlineData(AttributsRapides)]
    [InlineData("{ \"vitesse\": 10, \"acceleration\": 10 }")]
    public void R68_R57_TempsDAccesDuGardien(string attributs)
    {
        string Situation(string attributsDuGardien) => Essai("\"B\"", Tenu("B", 4), 60,
            Joueur("B", 1, "libre", "[103, 0]", attributs: attributsDuGardien), Joueur("B", 4, "force_puis_fige", "[75, 5]", geste: Passe("[99, 5]", "1", "sol")));
        string racine = Situation("{}");
        var lignes = Jouer(racine, "essai");
        // La situation éprouve bien R57 : le gardien court vers la passe (motif « reception ») et la prend.
        Assert.Contains(Trames(lignes), x => MotifDe(x, "B", 1) == "\"reception\"");
        Assert.Contains(Faits(lignes), e => e.Genre == "controle" && e.Joueur == 1 && e.Equipe == "B");
        string reference = ((Fin)lignes[^1]).Empreinte;
        Assert.Equal(reference, EmpreinteDe(Situation(attributs), "essai"));
        Assert.NotEqual(reference, EmpreinteDe(AvecReglage("gardien_provisoire.vitesse", "8", Situation("{}")), "essai"));
    }

    [Theory(DisplayName = "R68, tâche 2.1b : « gardien_provisoire.vitesse » ou « gardien_provisoire.acceleration » négative arrête la situation avant de jouer, en français")]
    [InlineData("gardien_provisoire.vitesse")]
    [InlineData("gardien_provisoire.acceleration")]
    public void R68_ReglageNegatif(string nom)
    {
        var r = Lancer(AvecReglage(nom, "-1"), "situation", "s25", "--graine", "1", "--sans-ouvrir");
        Assert.Equal(1, r.Code);
        Assert.Contains($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer (elle est négative). Attendu : un nombre positif ou nul : une vitesse ou une accélération maximale ne peut pas être négative. Corrige la valeur dans donnees/reglages/agents.json, puis relance.", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
    }
}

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
/// Tâche 2.2a2 : le défenseur désigné (spécification, section J, R75 et R76 et leurs précisions du
/// 2026-12-11 ; plan technique, détail de 2.2a). Les valeurs attendues sont celles de la spécification
/// (mises en place de S29, S30, S31) et du programme specs/moteur-de-match/calculs/defense.py, sections 1
/// à 3, jamais des valeurs relevées sur le moteur. Les distances se lisent sur les trames, au centimètre :
/// les tests acceptent 0,01 m.
///
/// La désignation se lit dans la photo du pas suivant, copie de l'état de la fin du pas : un espion branché
/// sur la boucle (« designationsDEssai ») voit chaque photo et rend « rien », ce qui laisse passer les
/// annonces de la vraie Décision. Il n'est appelé que si la boucle appelle Preparer, c'est-à-dire quand le
/// placement joue : son compte d'appels le prouve pour les quatre situations.
/// </summary>
public class TestsDuDefenseurDesigne
{
    private const double Tolerance = 0.01;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();

        /// <summary>La photo prise au début du pas « pas » : l'état de la fin du pas précédent.</summary>
        public PhotoDeLInstant AuDebutDu(long pas) => Photos[pas - 1];

        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
    }

    /// <summary>
    /// « sansAcces » : R115 éteinte (MoteurAgents.SansAccesAuPointDeCadrage), pour lire R75 telle qu'elle est écrite ;
    /// « avecRetouche » : la retouche du va-et-vient de R115 (tour 2) allumée ; éteinte par défaut depuis le 2026-12-15
    /// (décision de Raphaël), R115 telle que codée le 15.
    /// </summary>
    private static Partie Jouer(string situation, string? racine = null, long graine = 1, bool sansAcces = false, bool avecRetouche = false)
    {
        var donnees = new DonneesDuJeu(racine ?? Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation(situation), graine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; })
        {
            SansAccesAuPointDeCadrage = sansAcces, AvecRetoucheDuVaEtVient = avecRetouche,
        };
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), photos);
    }

    /// <summary>Une Décision construite comme le fait la boucle, pour lire les notes de R76 sur une photo.</summary>
    private static DecisionDesJoueurs Decision(EntreeDuMatch entree, bool avecRetouche = false) =>
        new(new LecteurDeReglages(entree.ReglagesMoteur), 105.0, 68.0,
            new[] { new EquipeDeDecision("A", entree.Equipes.A.Tactique), new EquipeDeDecision("B", entree.Equipes.B.Tactique) },
            Array.Empty<PosteImpose>()) { AvecRetoucheDuVaEtVient = avecRetouche };

    private static NotesDuDefenseur Notes(Partie p, long pas)
    {
        PhotoDeLInstant photo = p.AuDebutDu(pas);
        return Decision(p.Entree).Noter(photo, Vu(photo, "B", 4), Vu(photo, "A", 7));
    }

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    /// <summary>La distance entre deux joueurs dans une trame, en mètres.</summary>
    private static double Ecart(Trame t, (string, int) a, (string, int) b)
    {
        JoueurDeTrame ja = J(t, a.Item1, a.Item2), jb = J(t, b.Item1, b.Item2);
        double dx = (ja.Position.X - jb.Position.X) / 100.0, dy = (ja.Position.Y - jb.Position.Y) / 100.0;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Les désignations de B, une par pas où elle change, lues dans les photos.</summary>
    private static List<DesignationVue> DesignationsDeB(Partie p) =>
        p.Photos.Values.Select(ph => ph.DesignationDeB).OfType<DesignationVue>().DistinctBy(d => d.Pas).ToList();

    // ------------------------------------------------------------------ S29

    [Fact(DisplayName = "R75, R76, S29 : B4 est désigné au pas 1 et cadre à chaque désignation (pas 1, 6, 11… 56) ; etat.DesignationDeB lu après le pas 1 : (pas 1, porteur A7, B4, cadrage) ; cadrer 0,34, toujours au-dessus de presser ; le placement joue (Preparer appelé à chaque pas)")]
    public void S29_DesignationEtNotes()
    {
        Partie p = Jouer("s29");
        // La boucle a appelé Preparer aux soixante pas : le placement joue, aucune Décision de remplacement.
        Assert.Equal(Enumerable.Range(0, 60).Select(k => (long)k), p.Photos.Keys);
        Assert.Null(p.AuDebutDu(1).DesignationDeB);
        Assert.Equal(new DesignationVue(1, 7, 4, DesignationDuDefenseur.Cadrage, null), p.AuDebutDu(2).DesignationDeB);
        Assert.All(p.Photos.Values, ph => Assert.Null(ph.DesignationDeA));

        List<DesignationVue> designations = DesignationsDeB(p);
        Assert.Equal(Enumerable.Range(0, 12).Select(k => 1L + 5 * k), designations.Select(d => d.Pas));
        Assert.All(designations, d => Assert.Equal((7, (int?)4, DesignationDuDefenseur.Cadrage), (d.NumeroDuPorteurVu, d.NumeroDuDefenseur, d.Option)));

        NotesDuDefenseur n = Notes(p, 1);
        Assert.Equal(0.34, n.Cadrer, 2);
        Assert.Null(n.Couper);
        Assert.Equal(DesignationDuDefenseur.Cadrage, n.Option);
        // La spécification écrit « presser : 0,27 au plus » : c'est vrai tant que B4 est à 1,5 m ou plus du porteur.
        // À la désignation du pas 16, il en est à 0,46 m (porteur déjà avancé au début du pas) : presser vaut 0,291, encore sous 0,34 (signalé à design-technique).
        foreach (DesignationVue d in designations)
        {
            NotesDuDefenseur nd = Notes(p, d.Pas);
            Assert.True(nd.Presser < nd.Cadrer, $"pas {d.Pas} : presser {nd.Presser:F3}, cadrer {nd.Cadrer:F3}");
        }
        Assert.Equal(0.291, Notes(p, 16).Presser, 3);
    }

    [Fact(DisplayName = "R76, R8, S29 : B4 suit son point de cadrage (2 m devant le porteur) avec un retard : au plus près à 0,55 m au pas 17, puis 1,78 m au pas 60 ; toujours entre le porteur et son but ; motif « cadrage » à chaque pas")]
    public void S29_LeCadrageSuitLePorteur()
    {
        Trame[] t = Jouer("s29").Trames;
        double[] ecart = t.Select(tr => Ecart(tr, ("B", 4), ("A", 7))).ToArray();
        int auPlusPres = Enumerable.Range(1, 60).MinBy(k => ecart[k]);
        Assert.Equal(17, auPlusPres);
        Assert.Equal(0.55, ecart[17], Tolerance);
        Assert.Equal(1.78, ecart[60], Tolerance);
        for (int k = 1; k <= 60; k++)
        {
            // Le but de B est vers les x croissants : B4 est devant le porteur, sur l'axe.
            Assert.True(J(t[k], "B", 4).Position.X > J(t[k], "A", 7).Position.X, $"pas {k}");
            Assert.Equal(0L, J(t[k], "B", 4).Position.Y);
            Assert.Equal("cadrage", Motif(t[k], "B", 4));
        }
    }

    [Fact(DisplayName = "R75, S29 variante loin, R115 éteinte (R75 telle qu'elle est écrite) : le porteur reste hors du rayon de sortie de B4 (8 m) ; chaque désignation ne retient personne, B4 ne bouge pas (motif « placement ») ; porteur à 9,00 m au pas 30. Depuis R115 (2026-12-15), le porteur qui vient vers lui à 2 m/s fait sortir B4 : au pas 6 avec R115 du 15 (le jeu), au pas 1 avec la retouche du va-et-vient allumée (S29_Loin_PasAPas)")]
    public void S29_Loin_R115Eteinte_PersonneNEstDesigne()
    {
        Assert.Equal(4, Jouer("s29-loin").Photos[6].DesignationDeB!.NumeroDuDefenseur);
        Assert.Equal(4, Jouer("s29-loin", avecRetouche: true).Photos[1].DesignationDeB!.NumeroDuDefenseur);
        Partie p = Jouer("s29-loin", sansAcces: true);
        Assert.Equal(30, p.Photos.Count);
        List<DesignationVue> designations = DesignationsDeB(p);
        // Une désignation qui ne retient personne compte : la suivante vient cinq pas plus tard.
        Assert.Equal(new long[] { 1, 6, 11, 16, 21, 26 }, designations.Select(d => d.Pas));
        Assert.All(designations, d => Assert.Equal(new DesignationVue(d.Pas, 7, null, null, null), d));
        Trame[] t = p.Trames;
        for (int k = 1; k <= 30; k++)
        {
            Assert.Equal((2250L, 0L), (J(t[k], "B", 4).Position.X, J(t[k], "B", 4).Position.Y));
            Assert.Equal("placement", Motif(t[k], "B", 4));
        }
        Assert.Equal(9.00, Ecart(t[30], ("B", 4), ("A", 7)), Tolerance);
    }

    /// <summary>Les désignations de B faites pendant la partie (pas, numéro du désigné, ou rien), une par pas où elle est faite.</summary>
    private static (long Pas, int? Defenseur)[] FaitesParB(Partie p) =>
        DesignationsDeB(p).Select(d => (d.Pas, d.NumeroDuDefenseur)).ToArray();

    [Fact(DisplayName = "R115 et sa retouche du va-et-vient (tour 2), S29 variante loin, pas à pas (demande du CTO ; retouche allumée explicitement, éteinte par défaut depuis le 15) : au pas 1, sur la photo du pas 0 (porteur A7 à 2 m/s vers B4), la copie de B4 qui se pose avec son freinage arrive au point de cadrage en 24 pas, course 8,00 m (borne du rayon comprise) : rang 1, B4 sort dès le pas 1 ; R115 du 15 (départ arrêté, sans le freinage du bout) : 22 pas, 8,40 m, pas de rang 1, B4 ne sortait qu'au pas 6. Avec la retouche : B4 désigné aux pas 1, 6, 11, 16, 21, il tacle au pas 24 et le manque (« defenseur_elimine »), personne au pas 25 ; 5 événements ; empreinte fee4.7e2c.04c1 (R115 du 15 : 1de7.20da.c423, tacle au pas 27)")]
    public void S29_Loin_PasAPas()
    {
        Partie p = Jouer("s29-loin", avecRetouche: true);
        PhotoDeLInstant p0 = p.Photos[0];
        Assert.Equal(2.0, Vu(p0, "A", 7).Vx, 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage a = Decision(p.Entree, avecRetouche: true).AccesAuPoint(p0, Vu(p0, "B", 4), Vu(p0, "A", 7))!.Value;
        Assert.Equal((24L, 8.00), (a.Pas, Math.Round(a.Course, 2)));
        Assert.Equal(8.0, Decision(p.Entree, avecRetouche: true).RayonDeSortie(Vu(p0, "B", 4)), 9);
        DecisionDesJoueurs.AccesAuPointDeCadrage du15 = Decision(p.Entree).AccesAuPoint(p0, Vu(p0, "B", 4), Vu(p0, "A", 7))!.Value;
        Assert.Equal((22L, 8.40), (du15.Pas, Math.Round(du15.Course, 2)));
        Assert.Equal(new (long, int?)[] { (1, 4), (6, 4), (11, 4), (16, 4), (21, 4), (25, null) }, FaitesParB(p));
        Evenement duel = Assert.Single(p.Lignes.OfType<Evenement>(), e => e.Genre == "duel");
        Assert.Equal((24L, "defenseur_elimine"), (duel.Pas, duel.Issue));
        Assert.Equal(5, p.Lignes.OfType<Evenement>().Count());
        Assert.Equal("fee4.7e2c.04c1", p.Empreinte);
        Partie avant = Jouer("s29-loin");
        Assert.Equal(new (long, int?)[] { (1, null), (6, 4), (11, 4), (16, 4), (21, 4), (26, 4), (28, null) }, FaitesParB(avant));
        Assert.Equal("1de7.20da.c423", avant.Empreinte);
    }

    [Fact(DisplayName = "R115 et sa retouche du va-et-vient (tour 2), S31 pas à pas (demande du CTO ; retouche allumée explicitement, éteinte par défaut depuis le 15) : la retouche ne change rien : B4 désigné aux pas 1, 6, 11 ; il tacle au pas 12 et le manque (« defenseur_elimine ») ; personne aux pas 13 et 18 ; B4 de nouveau aux pas 23, 28, 33, 38 ; même empreinte, retouche allumée ou éteinte (e501.d776.9704)")]
    public void S31_PasAPas()
    {
        Partie p = Jouer("s31", avecRetouche: true), du15 = Jouer("s31");
        (long, int?)[] attendues = { (1, 4), (6, 4), (11, 4), (13, null), (18, null), (23, 4), (28, 4), (33, 4), (38, 4) };
        Assert.Equal(attendues, FaitesParB(p));
        Assert.Equal(attendues, FaitesParB(du15));
        Evenement duel = Assert.Single(p.Lignes.OfType<Evenement>(), e => e.Genre == "duel");
        Assert.Equal((12L, "defenseur_elimine"), (duel.Pas, duel.Issue));
        Assert.Equal(("e501.d776.9704", "e501.d776.9704"), (p.Empreinte, du15.Empreinte));
    }

    // ------------------------------------------------------------------ S30

    [Fact(DisplayName = "R75, R76, S30 (a), effort_pressing au cran 1 : rayon de sortie 4 m ; cadrer 0,325, presser 0,110 : B4 cadre ; déjà sur son point de cadrage, il reste en (57 ; 0) pendant 40 pas, motif « cadrage »")]
    public void S30_Pressing1_IlCadreSansBouger()
    {
        Partie p = Jouer("s30-pressing-1");
        Assert.Equal(40, p.Photos.Count);
        Assert.Equal(4.0, Decision(p.Entree).RayonDeSortie(Vu(p.AuDebutDu(1), "B", 4)), 9);
        NotesDuDefenseur n = Notes(p, 1);
        Assert.Equal((0.325, 0.110), (Math.Round(n.Cadrer, 4), Math.Round(n.Presser, 4)));
        Assert.Equal(DesignationDuDefenseur.Cadrage, n.Option);
        Assert.Equal(new DesignationVue(1, 7, 4, DesignationDuDefenseur.Cadrage, null), p.AuDebutDu(2).DesignationDeB);
        Trame[] t = p.Trames;
        for (int k = 1; k <= 40; k++)
        {
            Assert.Equal((450L, 0L), (J(t[k], "B", 4).Position.X, J(t[k], "B", 4).Position.Y));
            Assert.Equal("cadrage", Motif(t[k], "B", 4));
        }
    }

    [Fact(DisplayName = "R76, S30 (a), effort_pressing au cran 5 (sans fichier de situation) : presser 0,30 + 0,15 − 0,04 = 0,410, plus haut que cadrer (0,325) : B4 presse et va sur le porteur, motif « pressing » ; depuis la tâche 2.3c, il tacle au pas 6 (s30-pressing-5, TestsDuTacleEtDuDribble) ; le curseur change le comportement à graine égale")]
    public void S30_Pressing5_IlPresse()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/tactiques/base-442-pressing-1.json", "\"effort_pressing\": 1", "\"effort_pressing\": 5");
        Partie p = Jouer("s30-pressing-1", racine);
        Assert.Equal(12.0, Decision(p.Entree).RayonDeSortie(Vu(p.AuDebutDu(1), "B", 4)), 9);
        NotesDuDefenseur n = Notes(p, 1);
        Assert.Equal((0.325, 0.410), (Math.Round(n.Cadrer, 4), Math.Round(n.Presser, 4)));
        Assert.Equal(DesignationDuDefenseur.Pressing, n.Option);
        Assert.Equal(new DesignationVue(1, 7, 4, DesignationDuDefenseur.Pressing, null), p.AuDebutDu(2).DesignationDeB);
        Trame[] t = p.Trames;
        Assert.All(Enumerable.Range(1, 6), k => Assert.Equal("pressing", Motif(t[k], "B", 4)));
        // Il quitte son point de cadrage et vient sur le porteur ; depuis la tâche 2.3c, il tacle dès qu'il est à 1,5 m (pas 6).
        Assert.True(Ecart(t[5], ("B", 4), ("A", 7)) < 1.5);
        Assert.Equal("\"TACLER\"", J(t[6], "B", 4).ChampsAjoutes[1].Valeur.EnJson());
        Assert.NotEqual(Jouer("s30-pressing-1").Empreinte, p.Empreinte);
    }

    [Fact(DisplayName = "R76, S30 (b) : couper 0,3875, cadrer 0,325, presser 0,148 ; B4 coupe la ligne A7 – A10 (partenaire X : A10) et se pose en (62 ; 0) au pas 14, motif « coupe_ligne » ; sans R76 (pas de coupe), il ne quitterait pas (62 ; 3)")]
    public void S30_Coupe()
    {
        Partie p = Jouer("s30-coupe");
        Assert.Equal(40, p.Photos.Count);
        NotesDuDefenseur n = Notes(p, 1);
        Assert.InRange(n.Couper!.Value, 0.3875 - 1e-9, 0.3875 + 1e-9);
        Assert.Equal((0.325, 0.148), (Math.Round(n.Cadrer, 4), Math.Round(n.Presser, 3)));
        Assert.Equal((DesignationDuDefenseur.CoupeLigne, (int?)10), (n.Option, n.PartenaireX));
        Assert.All(DesignationsDeB(p), d => Assert.Equal((4, DesignationDuDefenseur.CoupeLigne, (int?)10), (d.NumeroDuDefenseur!.Value, d.Option, d.NumeroDuPartenaireX)));
        Trame[] t = p.Trames;
        Assert.NotEqual((950L, 0L), (J(t[13], "B", 4).Position.X, J(t[13], "B", 4).Position.Y));
        for (int k = 14; k <= 40; k++) Assert.Equal((950L, 0L), (J(t[k], "B", 4).Position.X, J(t[k], "B", 4).Position.Y));
        Assert.All(Enumerable.Range(1, 40), k => Assert.Equal("coupe_ligne", Motif(t[k], "B", 4)));
    }

    // ------------------------------------------------------------------ S31, jusqu'au tacle

    private const string S31JusquAuPas13 = """
{
  "version_format": 1, "format": "situation-de-test", "nom": "s31-approche", "moteur": "agents",
  "description": "S31 jusqu'au pas 13, avant le tacle (tâche 2.3c).",
  "equipes": { "A": { "equipe": "equipe-a", "tactique": "base-442" }, "B": { "equipe": "equipe-b", "tactique": "base-442" } },
  "terrain": { "longueur": 105, "largeur": 68 }, "duree": 13, "possession": "A",
  "ballon": { "etat": "tenu", "porteur": { "equipe": "A", "numero": 7 }, "position": null, "hauteur": 0, "vitesse": [0, 0, 0], "remise": null },
  "joueurs": [
    { "equipe": "A", "numero": 7, "statut": "deplace", "position": [55, 0], "poste": null, "vitesse": [0, 0], "cible": null, "allure": null, "geste": null, "attributs": {} },
    { "equipe": "B", "numero": 4, "statut": "libre", "position": null, "poste": [65, 0], "vitesse": [0, 0], "cible": null, "allure": null, "geste": null, "attributs": {} }
  ],
  "deplacements": [ { "qui": { "equipe": "A", "numero": 7 }, "du_pas": 0, "au_pas": 13, "depart": [55, 0], "arrivee": [61.5, 0] } ],
  "affichage": { "pastille": null, "hauteur_du_ballon": false }
}
""";

    [Fact(DisplayName = "R75 (T2), S31 jusqu'au pas 13, R115 éteinte (R75 telle qu'elle est écrite) : au pas 1 personne (porteur à 9,5 m, rayon 8 m) ; la désignation compte, on ne réessaie qu'au pas 6, où B4 est désigné et cadre ; distances du tableau de defense.py, pas 1 à 13. Depuis R115 (2026-12-15), B4 est désigné dès le pas 1 : le porteur vient vers lui à 5 m/s, le point de rencontre est à moins de 8 m de course")]
    public void S31_PersonneAuPas1PuisB4AuPas6()
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "s31-approche.json"), S31JusquAuPas13);
        Assert.Equal(new DesignationVue(1, 7, 4, DesignationDuDefenseur.Cadrage, null), DesignationsDeB(Jouer("s31-approche", racine))[0]);
        Partie p = Jouer("s31-approche", racine, sansAcces: true);
        List<DesignationVue> designations = DesignationsDeB(p);
        Assert.Equal(new DesignationVue(1, 7, null, null, null), designations[0]);
        Assert.Equal(new DesignationVue(6, 7, 4, DesignationDuDefenseur.Cadrage, null), designations[1]);
        Assert.Equal(new long[] { 1, 6, 11 }, designations.Select(d => d.Pas));
        double[] attendu = { 9.500, 9.000, 8.500, 8.000, 7.500, 6.950, 6.351, 5.706, 5.014, 4.278, 3.499, 2.679, 1.919 };
        Trame[] t = p.Trames;
        for (int k = 1; k <= 13; k++) Assert.Equal(attendu[k - 1], Ecart(t[k], ("B", 4), ("A", 7)), Tolerance);
        Assert.Equal("placement", Motif(t[5], "B", 4));
        Assert.Equal("cadrage", Motif(t[6], "B", 4));
    }

    // ------------------------------------------------------------------ plus de porteur : effacement

    private const string CoupePuisPasse = """
{
  "version_format": 1, "format": "situation-de-test", "nom": "s30-coupe-passe", "moteur": "agents",
  "description": "S30 (b), mais A7 passe vers A10 au premier pas.",
  "equipes": { "A": { "equipe": "equipe-a", "tactique": "base-442" }, "B": { "equipe": "equipe-b", "tactique": "base-442" } },
  "terrain": { "longueur": 105, "largeur": 68 }, "duree": 10, "possession": "A",
  "ballon": { "etat": "tenu", "porteur": { "equipe": "A", "numero": 7 }, "position": null, "hauteur": 0, "vitesse": [0, 0, 0], "remise": null },
  "joueurs": [
    { "equipe": "A", "numero": 7, "statut": "force_puis_fige", "position": [55, 0], "poste": null, "vitesse": [0, 0], "cible": null, "allure": null,
      "geste": { "nom": "PASSER", "parametres": { "point_vise": [80, 0], "partenaire": 10, "trajectoire": "sol", "vitesse": null }, "erreur": "sans_erreur", "tirages": null },
      "attributs": {} },
    { "equipe": "A", "numero": 10, "statut": "fige", "position": [80, 0], "poste": null, "vitesse": [0, 0], "cible": null, "allure": null, "geste": null, "attributs": {} },
    { "equipe": "B", "numero": 4, "statut": "libre", "position": null, "poste": [62, 3], "vitesse": [0, 0], "cible": null, "allure": null, "geste": null, "attributs": {} }
  ],
  "deplacements": [],
  "affichage": { "pastille": null, "hauteur_du_ballon": false }
}
""";

    [Fact(DisplayName = "R75 (T2) : dès qu'il n'y a plus de porteur, plus de désignation, sans attendre : B4 est désigné au pas 1 (coupe), A7 passe au pas 1, l'état n'a plus de désignation à la fin du pas 2")]
    public void PlusDePorteurPlusDeDesignation()
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "s30-coupe-passe.json"), CoupePuisPasse);
        Partie p = Jouer("s30-coupe-passe", racine);
        Assert.Equal(new DesignationVue(1, 7, 4, DesignationDuDefenseur.CoupeLigne, 10), p.AuDebutDu(2).DesignationDeB);
        Assert.Equal("libre", p.AuDebutDu(2).Ballon.Etat);
        Assert.Null(p.AuDebutDu(3).DesignationDeB);
        Assert.NotEqual("coupe_ligne", Motif(p.Trames[2], "B", 4));
    }

    // ------------------------------------------------------------------ S05, S06, S36 : effort_pressing au cran 1

    [Theory(DisplayName = "R75, S05, S06, S36 : effort_pressing au cran 1 pour A (rayon 4 m) ; B7 est hors de portée de tous : aucune désignation ne retient personne ; l'empreinte, celle d'avant la tâche 2.2a2, n'a changé qu'avec l'alignement de la ligne (R77, tâche 2.2b)")]
    [InlineData("s05-hauteur-1", "9694.1f06.6302")]
    [InlineData("s05-hauteur-5", "9e01.8e08.70ba")]
    [InlineData("s05-ligne-1", "4ac1.d538.08f3")]
    [InlineData("s05-ligne-5", "7d46.3645.8fd9")]
    [InlineData("s06-compacite-1", "55f8.291b.c009")]
    [InlineData("s06-compacite-5", "c676.d404.f997")]
    [InlineData("s36", "3dbb.9be5.cce1")]
    public void S05S06S36_AucuneDesignation(string situation, string empreinte)
    {
        Partie p = Jouer(situation);
        List<DesignationVue> deA = p.Photos.Values.Select(ph => ph.DesignationDeA).OfType<DesignationVue>().ToList();
        Assert.NotEmpty(deA);
        Assert.All(deA, d => Assert.Null(d.NumeroDuDefenseur));
        Assert.All(p.Photos.Values, ph => Assert.Null(ph.DesignationDeB));
        Assert.Equal(empreinte, p.Empreinte);
    }

    // ------------------------------------------------------------------ qui ne peut pas être désigné

    [Fact(DisplayName = "R75 : jamais de porteur pour la défense quand le gardien tient le ballon, quand le tireur tient le ballon avant sa remise, ni pendant un ballon mort ; le contrôle raté de l'équipe en possession en tient lieu")]
    public void QuiEstLePorteur()
    {
        PhotoDeLInstant photo = Jouer("s29").AuDebutDu(1);
        Assert.Equal(7, DecisionDesJoueurs.PorteurPourLaDefense(photo)!.Numero);
        Assert.Null(DecisionDesJoueurs.PorteurPourLaDefense(photo with { RemiseAJouer = new RemiseAJouerVue("touche", "A", 7) }));
        Assert.Null(DecisionDesJoueurs.PorteurPourLaDefense(photo with { Ballon = photo.Ballon with { Etat = BallonSurLeTerrain.Mort } }));
        var libre = photo with { Ballon = photo.Ballon with { Etat = BallonSurLeTerrain.Libre, EquipeDuPorteur = null, NumeroDuPorteur = null } };
        Assert.Null(DecisionDesJoueurs.PorteurPourLaDefense(libre));
        Assert.Equal(7, DecisionDesJoueurs.PorteurPourLaDefense(libre with { ControleRatePar = new JoueurNomme("A", 7) })!.Numero);
        // Un contrôle raté par l'équipe qui n'a pas la possession ne fait pas de porteur.
        Assert.Null(DecisionDesJoueurs.PorteurPourLaDefense(libre with { ControleRatePar = new JoueurNomme("B", 4) }));
        // Le gardien provisoire porteur n'est jamais attaqué.
        var gardien = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "A" ? j with { EstGardien = true } : j).ToArray() };
        Assert.Null(DecisionDesJoueurs.PorteurPourLaDefense(gardien));
    }

    [Fact(DisplayName = "R75 (T1) : un joueur que R57 envoie vers le ballon (motif « interception » ou « ballon_libre » dans la photo) ou éliminé (R84) n'est pas désigné ; le ballon non tenu ajoute presser_ballon_libre (0,3) à la note « presser »")]
    public void ExclusEtBallonLibre()
    {
        Partie p = Jouer("s30-pressing-1");
        PhotoDeLInstant photo = p.AuDebutDu(1);
        DecisionDesJoueurs d = Decision(p.Entree);
        JoueurVu b4 = Vu(photo, "B", 4);

        foreach (JoueurVu autre in new[] { b4 with { Motif = "interception" }, b4 with { Motif = "ballon_libre" }, b4 with { ElimineJusquAuPas = 3 } })
        {
            var vue = photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" ? autre : j).ToArray() };
            // Une Décision neuve à chaque fois : un pas déjà préparé n'annonce rien de plus.
            Decision(p.Entree).Preparer(vue, out IReadOnlyList<AnnonceDeDesignation> annonces);
            Assert.Equal(new AnnonceDeDesignation("B", new DesignationVue(1, 7, null, null, null)), Assert.Single(annonces));
        }
        // Éliminé jusqu'au pas 0 : il redécide au pas 1, il peut être désigné.
        var redecide = photo with { Pas = 0, Joueurs = photo.Joueurs.Select(j => j.Equipe == "B" ? b4 with { ElimineJusquAuPas = 0 } : j).ToArray() };
        var d2 = Decision(p.Entree);
        d2.Preparer(redecide, out IReadOnlyList<AnnonceDeDesignation> a2);
        Assert.Equal(4, Assert.Single(a2).Designation!.NumeroDuDefenseur);

        var libre = photo with { Ballon = photo.Ballon with { Etat = BallonSurLeTerrain.Libre }, ControleRatePar = new JoueurNomme("A", 7) };
        Assert.Equal(0.110 + 0.3, d.Noter(libre, b4, Vu(photo, "A", 7)).Presser, 9);
    }
}

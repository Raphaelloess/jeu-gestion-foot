using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 23 « les sorties de la défense » (R224 ; LesSortiesDeLaDefense.cs). Le lot n'a ni fichier de situation ni clé
/// « regles_allumees » : l'interrupteur s'allume par le moteur, comme R218 à R223. Les scènes sont celles du dépôt :
/// - « s58-duel » (jeu de tête) : B7, en (12 ; 27) du repère de A (A défend le but en u = 0), centre sans erreur vers
///   Z = (9 ; 0) ; A4 et B9 se disputent le ballon de la tête en C = (9,61 ; 5,47), au pas 15 ; A4 vainqueur dégage ;
/// - « s155-repousse » et « s155-revient » (R204) : A10 tire à 23 m/s ; le gardien B1 arrête au bout des bras (le ballon
///   file en corner) ou d'un contact plus franc (le ballon revient en jeu).
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie se calcule de tête (le calcul est écrit dans le test) ; les scènes comparent la
/// même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot23
{
    private sealed record Partie(List<LigneDuJournal> Lignes, SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] De(string genre) => Faits.Where(e => e.Genre == genre).OrderBy(e => e.Pas).ToArray();
        /// <summary>e de R204 (compteur hors journal, au millième), pour une scène à un seul arrêt.</summary>
        public double E => Moteur.CompteursDuLot15!.EnEntiers().Single(x => x.Cle == "arrets.somme_des_e").Valeur / 1000.0;
        /// <summary>Les événements de la scène sans leurs champs propres : pas, genre, équipe, joueur, issue.</summary>
        public List<(long, string, string?, int?, string?)> Resume => Faits.Select(e => (e.Pas, e.Genre, e.Equipe, e.Joueur, e.Issue)).ToList();
    }

    private static Partie Jouer(string situation, bool avecR224, long graine = 1, Action<JsonObject>? changer = null)
    {
        string racine = changer == null ? Depot.Racine : Depot.CopieDesDonnees();
        try
        {
            if (changer != null)
            {
                string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
                JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
                changer(o);
                File.WriteAllText(chemin, o.ToJsonString());
            }
            var donnees = new DonneesDuJeu(racine);
            var photos = new SortedDictionary<long, PhotoDeLInstant>();
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { AvecSortiesDeLaDefense = avecR224 };
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
            return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), photos, m);
        }
        finally
        {
            // Une copie des données par partie jouée : effacée aussitôt (consigne : ne rien laisser dans /tmp).
            if (changer != null)
                try { Directory.Delete(racine, recursive: true); } catch (IOException) { }
        }
    }

    private static Action<JsonObject> Reglages(double captee, double repoussee) =>
        o => o["reglages"] = new JsonObject { ["sorties.vitesse_captee"] = captee, ["sorties.vitesse_repoussee"] = repoussee };

    private static PhysiqueDuPas PhysiqueDuDepot()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        return new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), 1).ReglagesMoteur));
    }

    /// <summary>L'angle, en degrés, dont il faut tourner (ax ; ay) pour obtenir (bx ; by), sens inverse des aiguilles d'une montre.</summary>
    private static double Angle(double ax, double ay, double bx, double by) =>
        Math.Atan2(ax * by - ay * bx, ax * bx + ay * by) * 180.0 / Math.PI;

    // ------------------------------------------------------------------ R224, 1 : le dégagement de la tête disputé

    [Theory(DisplayName = "R224, 1, la direction (calcul de tête) : le ballon repart d'où il vient, vecteur unité opposé à sa vitesse au sol ; vitesse au sol nulle : droit vers la touche la plus proche (dans l'axe : v positif de l'équipe)")]
    [InlineData(1, 5.0, 3.0, -4.0, -0.6, 0.8)]      // le ballon allait vers (3 ; −4) : il repart vers (−3 ; 4) / 5
    [InlineData(-1, -5.0, 0.0, 10.0, 0.0, -1.0)]    // le ballon venait des y négatifs : il y retourne
    [InlineData(1, 5.0, 0.0, 0.0, 0.0, 1.0)]        // tombé droit, y = 5 : la touche la plus proche est celle des y positifs
    [InlineData(1, -5.0, 0.0, 0.0, 0.0, -1.0)]
    [InlineData(-1, -5.0, 0.0, 0.0, 0.0, -1.0)]     // le sens de l'équipe ne change pas la touche la plus proche
    [InlineData(1, 0.0, 0.0, 0.0, 0.0, -1.0)]       // dans l'axe : v = +1 de l'équipe, soit y = −sens
    [InlineData(-1, 0.0, 0.0, 0.0, 0.0, 1.0)]
    public void R224_LaDirection(int sens, double cy, double vx, double vy, double attenduX, double attenduY)
    {
        (double x, double y) = PhysiqueDuPas.DirectionDuDegagementDispute(sens, cy, vx, vy);
        Assert.Equal(attenduX, x, 12);
        Assert.Equal(attenduY, y, 12);
    }

    [Fact(DisplayName = "R224, 1, S58 « duel », vingt graines : A4 vainqueur du duel dégage au même pas, du même point, à la même hauteur ; éteinte, il vise loin et large (R111) ; allumée, il vise d'où vient le centre : D = C + 15 × (3 ; 27) / √738, soit (11,27 ; 20,38) ; le ballon part à 8 m/s, et l'erreur tirée (le même z) est 45 / 20 = 2,25 fois plus grande ; B9 vainqueur remet : même empreinte ; sans duel (S58) : même empreinte")]
    public void R224_TeteDisputee_S58Duel()
    {
        int degagements = 0, remises = 0;
        for (long graine = 1; graine <= 20; graine++)
        {
            Partie sans = Jouer("s58-duel", avecR224: false, graine), avec = Jouer("s58-duel", avecR224: true, graine);
            Evenement t0 = sans.De("tete").First(), t1 = avec.De("tete").First();
            Assert.Equal((t0.Pas, t0.Equipe, t0.Joueur, t0.Issue, t0.Position), (t1.Pas, t1.Equipe, t1.Joueur, t1.Issue, t1.Position));
            Assert.Equal(t0.ChampPropre("hauteur")!.EnReel(), t1.ChampPropre("hauteur")!.EnReel());
            Assert.Equal("oui", t1.ChampPropre("duel")!.EnTexte());
            if (t0.Issue != "degagement")
            {
                // B9 a gagné : sa tête est une remise (R86), que la règle ne touche pas.
                Assert.Equal(sans.Empreinte, avec.Empreinte);
                remises++;
                continue;
            }
            degagements++;
            // Repère du terrain : x = u − 52,5 ; y = −v. C au centimètre du journal.
            double cx = t1.Position!.Value.X / 100.0, cy = t1.Position!.Value.Y / 100.0;
            // Le centre va de B7 (12 ; 27) vers Z (9 ; 0) : il repart vers (+3 ; +27) en (u ; v), soit (+3 ; −27) / √738 sur le terrain.
            double norme = Math.Sqrt(3.0 * 3.0 + 27.0 * 27.0), mx = 3.0 / norme, my = -27.0 / norme;
            Valeur vise = t1.ChampPropre("point_vise")!;
            Assert.Equal(cx + 15.0 * mx, vise.Elements[0].EnReel(), 1);
            Assert.Equal(cy + 15.0 * my, vise.Elements[1].EnReel(), 1);
            Assert.InRange(vise.Elements[0].EnReel() + 52.5, 11.27 - 0.03, 11.27 + 0.03);
            Assert.InRange(-vise.Elements[1].EnReel(), 20.38 - 0.03, 20.38 + 0.03);
            // Éteinte : R111, loin du but et large ; le point visé est plus loin du but de A que C, et plus loin de l'axe.
            Valeur ancien = t0.ChampPropre("point_vise")!;
            Assert.True(ancien.Elements[0].EnReel() > cx + 5.0 && Math.Abs(ancien.Elements[1].EnReel()) > Math.Abs(cy) + 5.0, $"graine {graine} : R111 vise loin et large");
            // La vitesse du ballon au pas qui suit la tête : 8 m/s au sol dans les deux cas, la même vitesse verticale.
            BallonVu b0 = sans.Photos[t0.Pas + 1].Ballon, b1 = avec.Photos[t1.Pas + 1].Ballon;
            Assert.Equal(8.0, Math.Sqrt(b0.Vx * b0.Vx + b0.Vy * b0.Vy), 9);
            Assert.Equal(8.0, Math.Sqrt(b1.Vx * b1.Vx + b1.Vy * b1.Vy), 9);
            Assert.Equal(b0.Vz, b1.Vz, 9);
            // L'erreur de direction : z × 20° autour de la direction de R111 ; z × 45° autour de « d'où il vient ». Le même z.
            double erreurSans = Angle(ancien.Elements[0].EnReel() - cx, ancien.Elements[1].EnReel() - cy, b0.Vx, b0.Vy);
            double erreurAvec = Angle(mx, my, b1.Vx, b1.Vy);
            // Le point visé du journal est au centimètre : sa direction est connue à 0,05° près, donc 2,25 fois elle à 0,12° près.
            Assert.True(Math.Abs(erreurAvec - 2.25 * erreurSans) < 0.2, $"graine {graine} : erreur de {erreurAvec:F2}° allumée, {erreurSans:F2}° éteinte (attendu : 2,25 fois plus)");
            Assert.NotEqual(sans.Empreinte, avec.Empreinte);
        }
        Assert.True(degagements >= 3 && remises >= 3, $"sur vingt graines, A4 dégage {degagements} fois et B9 remet {remises} fois : les deux cas doivent être joués");

        // Sans duel (S58 : A4 seul sous le ballon), le dégagement reste celui de R111.
        Assert.Equal(Jouer("s58", avecR224: false).Empreinte, Jouer("s58", avecR224: true).Empreinte);
    }

    // ------------------------------------------------------------------ R224, 2 : l'arrêt capté

    [Fact(DisplayName = "R224, 2, la part captée (calcul de tête, réglages du dépôt : 12 et 26 m/s) : 1 jusqu'à 12 m/s ; 0 à partir de 26 ; 19 m/s : (26 − 19) / 14 = 0,5 ; 23 m/s : 3 / 14")]
    public void R224_LaPartCaptee()
    {
        PhysiqueDuPas p = PhysiqueDuDepot();
        Assert.Equal(1.0, p.PartCaptee(0.0));
        Assert.Equal(1.0, p.PartCaptee(12.0));
        Assert.Equal(0.5, p.PartCaptee(19.0), 12);
        Assert.Equal(3.0 / 14.0, p.PartCaptee(23.0), 12);
        Assert.Equal(0.0, p.PartCaptee(26.0));
        Assert.Equal(0.0, p.PartCaptee(40.0));
    }

    [Fact(DisplayName = "R224, 2 et 3, S155 (tir à 23 m/s) : « repousse » (au bout des bras, e > 0,5) et « revient » (contact plus franc, e < 0,5). Part captée 0,5 (réglages 13 et 33 : (33 − 23) / 20) : « revient » est capté, « repousse » reste repoussé et file en corner. Tir lent pour le gardien (réglages 23 et 23 : part 1) : les deux sont captés, au même pas. Tir rapide (réglages 12 et 23 : part 0) : les deux sont repoussés, à la même vitesse et du même côté ; « revient » ne revient plus vers le terrain : il part à e en profondeur pour 1 en largeur, vers la ligne de but. Éteinte : rien ne change, quels que soient les réglages")]
    public void R224_ArretCapteOuRepousseSurLeCote_S155()
    {
        Partie repousse = Jouer("s155-repousse", avecR224: false), revient = Jouer("s155-revient", avecR224: false);
        Assert.Equal(("repousse", "repousse"), (repousse.De("arret").Single().Issue, revient.De("arret").First().Issue));
        Assert.True(repousse.E > 0.5 && revient.E > 0.0 && revient.E < 0.5, $"e vaut {repousse.E} (« repousse ») et {revient.E} (« revient »)");
        long pasRepousse = repousse.De("arret").Single().Pas, pasRevient = revient.De("arret").First().Pas;

        // Part captée 0,5 : entre les deux e.
        Partie a = Jouer("s155-repousse", avecR224: true, changer: Reglages(13, 33)), b = Jouer("s155-revient", avecR224: true, changer: Reglages(13, 33));
        Assert.Equal(("repousse", pasRepousse), (a.De("arret").Single().Issue, a.De("arret").Single().Pas));
        Assert.Contains(a.De("ballon_mort"), e => e.Issue == "sortie_de_but" && e.ChampPropre("equipe_remise")!.EnTexte() == "A");
        Assert.DoesNotContain(a.Faits, e => e.Genre == "but");
        Assert.Equal(("capte", pasRevient), (b.De("arret").First().Issue, b.De("arret").First().Pas));
        // Capté : le gardien tient le ballon au pas de l'arrêt, A9 ne le reprend pas.
        Assert.Contains(b.De("possession"), e => e.Pas == pasRevient && e.Issue == "gardien" && e.Equipe == "B");
        Assert.DoesNotContain(b.De("controle"), e => e.Equipe == "A" && e.Pas > pasRevient && e.Pas < pasRevient + 20);

        // Le tir est lent pour ce gardien (23 m/s ≤ vitesse_captee) : tout arrêt est capté, même au bout des bras.
        Partie lent = Jouer("s155-repousse", avecR224: true, changer: Reglages(23, 23));
        Assert.Equal(("capte", pasRepousse), (lent.De("arret").Single().Issue, lent.De("arret").Single().Pas));
        Assert.DoesNotContain(lent.De("ballon_mort"), e => e.Issue == "sortie_de_but");
        Assert.Equal("capte", Jouer("s155-revient", avecR224: true, changer: Reglages(23, 23)).De("arret").First().Issue);

        // Le tir est rapide pour ce gardien (23 m/s ≥ vitesse_repoussee) : au-delà des bras, tout est repoussé (R224, 2)...
        Partie rapide = Jouer("s155-repousse", avecR224: true, changer: Reglages(12, 23)), cote = Jouer("s155-revient", avecR224: true, changer: Reglages(12, 23));
        Assert.Equal(("repousse", pasRepousse), (rapide.De("arret").Single().Issue, rapide.De("arret").Single().Pas));
        Assert.Contains(rapide.De("ballon_mort"), e => e.Issue == "sortie_de_but" && e.ChampPropre("equipe_remise")!.EnTexte() == "A");
        Assert.Equal(("repousse", pasRevient), (cote.De("arret").First().Issue, cote.De("arret").First().Pas));
        // ... et sur le côté (R224, 3). A attaque vers les x positifs : « vers la ligne de but » de B, c'est Vx > 0.
        BallonVu avant = revient.Photos[pasRevient + 1].Ballon, apres = cote.Photos[pasRevient + 1].Ballon;
        double Vitesse(BallonVu v) => Math.Sqrt(v.Vx * v.Vx + v.Vy * v.Vy);
        Assert.True(avant.Vx < 0.0, "éteinte, e < 0,5 : le ballon repoussé revient vers le terrain (profondeur 2e − 1)");
        Assert.InRange(-avant.Vx / Math.Abs(avant.Vy), 1.0 - 2.0 * revient.E - 0.002, 1.0 - 2.0 * revient.E + 0.002);
        Assert.True(apres.Vx > 0.0, "allumée : le ballon repoussé ne revient pas vers le terrain");
        Assert.InRange(apres.Vx / Math.Abs(apres.Vy), revient.E - 0.001, revient.E + 0.001);
        Assert.Equal(Vitesse(avant), Vitesse(apres), 9);
        Assert.Equal(Math.Sign(avant.Vy), Math.Sign(apres.Vy));
        Assert.Equal(avant.Hauteur, apres.Hauteur);
        Assert.DoesNotContain(cote.Faits, e => e.Genre == "but");

        // Dans les bras (S155, e = 0) : capté, règle allumée ou non.
        Assert.Equal("capte", Jouer("s155", avecR224: true, changer: Reglages(12, 23)).De("arret").Single().Issue);

        // Éteinte : les réglages ne jouent pas.
        Assert.Equal(repousse.Resume, Jouer("s155-repousse", avecR224: false, changer: Reglages(23, 23)).Resume);
        Assert.Equal(revient.Resume, Jouer("s155-revient", avecR224: false, changer: Reglages(13, 33)).Resume);
    }

    [Fact(DisplayName = "R224, 2, sans R204 (S155 « repousse-sans-regle ») : tout arrêt est capté, R224 allumée ou non, même journal")]
    public void R224_SansR204()
    {
        Partie sans = Jouer("s155-repousse-sans-regle", avecR224: false), avec = Jouer("s155-repousse-sans-regle", avecR224: true);
        Assert.Equal("capte", avec.De("arret").Single().Issue);
        Assert.Equal(sans.Empreinte, avec.Empreinte);
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R224, l'interrupteur : éteint par défaut dans le moteur ; la clé « r224-sorties-de-la-defense » du balayage n'allume que lui ; le plan « lot-23 » existe ; les trois réglages du lot")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecSortiesDeLaDefense);
        Interrupteurs.Appliquer(m, new[] { "r224-sorties-de-la-defense" });
        Assert.True(m.AvecSortiesDeLaDefense);
        Assert.False(m.AvecCentresDeLAilier);
        Assert.False(m.AvecJeuSurLesAiles);
        Assert.False(m.AvecReceptionDisputeeSurface);
        Assert.False(m.AvecGardeSerree);
        Assert.False(m.AvecTirDevie);
        Assert.False(m.AvecLot16);
        Assert.False(m.AvecDefenseCollective);
        Assert.Contains("lot-23", Plans.Noms);
        Assert.False(InterrupteursDuLot23.Eteints.SortiesDeLaDefense);
        Assert.Equal(new[] { "sorties.tete_erreur_angle", "sorties.vitesse_captee", "sorties.vitesse_repoussee" }, InterrupteursDuLot23.ReglagesLus);
    }

    [Theory(DisplayName = "R224, les réglages : un angle hors de 0 à 180, une vitesse captée négative, une vitesse repoussée plus petite que la vitesse captée arrêtent le match avant de jouer, en français, en nommant la clé")]
    [InlineData("sorties.tete_erreur_angle", -1.0)]
    [InlineData("sorties.tete_erreur_angle", 181.0)]
    [InlineData("sorties.vitesse_captee", -1.0)]
    [InlineData("sorties.vitesse_repoussee", 5.0)]
    public void ReglageRefuse(string nom, double valeur)
    {
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer("s155", avecR224: false, changer: o => o["reglages"] = new JsonObject { [nom] = valeur }));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}

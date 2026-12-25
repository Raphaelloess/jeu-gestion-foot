using System.Text.Json.Nodes;
using Jeu.Commande;
using Jeu.Commande.Balayage;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 21 « le jeu sur les ailes » (R222 ; LeJeuSurLesAiles.cs). Les scènes sont montées à partir de « s125 » (le lot n'a
/// ni fichier de situation ni clé « regles_allumees » : l'interrupteur s'allume par le moteur, comme R218 à R221) ; la
/// valeur du jeu (R140) y est allumée : les notes sont en probabilité de but.
/// Base commune, repère de A qui attaque vers u = 105 (le but de B est en (105 ; 0)) : A7 tient le ballon en (70 ; 0),
/// libre, et décide ; A9 est figé dans le couloir, en (75 ; 26), sans adversaire à moins de 27 m ; B4 est figé dans
/// l'axe, en (85 ; 0), entre le ballon et son but ; le gardien B1 est figé en (103 ; 0).
///
/// D'OÙ VIENNENT LES NOMBRES : la géométrie et la préférence se calculent de tête (le calcul est écrit dans chaque
/// test) ; les scènes comparent la même graine, règle allumée et éteinte. Aucun test ne porte sur un taux à atteindre.
/// </summary>
public class TestsDuLot21
{
    private sealed record Partie(List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        /// <summary>La première décision de A7 : celle du pas 2, sur la photo de départ.</summary>
        public DecisionNotee Premiere => Decisions.First(d => d.Equipe == "A" && d.Numero == 7);
    }

    private static Partie Jouer(Action<JsonObject> changer, bool avecR222, long graine = 1)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", "s125.json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer(o);
        File.WriteAllText(chemin, o.ToJsonString());
        var donnees = new DonneesDuJeu(racine);
        var decisions = new List<DecisionNotee>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { AvecJeuSurLesAiles = avecR222, NotesDuPorteur = decisions.Add };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s125"), graine);
        return new Partie(JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions);
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static void Placer(JsonObject situation, string equipe, int numero, double u, double v, string? statut = null)
    {
        JsonObject j = JoueurDuFichier(situation, equipe, numero);
        j["position"] = new JsonArray(u, v);
        if (statut != null) j["statut"] = statut;
    }

    private static void Ajouter(JsonObject situation, string equipe, int numero, double u, double v)
    {
        JsonObject copie = JsonNode.Parse(JoueurDuFichier(situation, "A", 9).ToJsonString())!.AsObject();
        copie["equipe"] = equipe;
        copie["numero"] = numero;
        copie["position"] = new JsonArray(u, v);
        copie["statut"] = "fige";
        situation["joueurs"]!.AsArray().Add(copie);
    }

    /// <summary>La base commune : A7 porteur libre en (pu ; pv), A9 figé en (a9u ; a9v), B4 figé en (85 ; 0).</summary>
    private static Action<JsonObject> Scene(double pu = 70, double pv = 0, double a9u = 75, double a9v = 26, Action<JsonObject>? enPlus = null) => o =>
    {
        o["duree"] = 10;
        Placer(o, "A", 7, pu, pv, "libre");
        Placer(o, "A", 9, a9u, a9v, "fige");
        Placer(o, "B", 4, 85, 0, "fige");
        enPlus?.Invoke(o);
    };

    /// <summary>Sept partenaires figés autour du porteur, tous à moins de 11 m de lui et hors des couloirs : A9, à 26,5 m, n'est plus l'un des six plus proches.</summary>
    private static void EntourerLePorteur(JsonObject o)
    {
        Ajouter(o, "A", 2, 62, -6);
        Ajouter(o, "A", 3, 62, -3);
        Ajouter(o, "A", 4, 62, 0);
        Ajouter(o, "A", 5, 62, 3);
        Ajouter(o, "A", 6, 62, 6);
        Ajouter(o, "A", 8, 60, -2);
        Ajouter(o, "A", 10, 60, 2);
    }

    private static OptionNotee? PasseVers(DecisionNotee d, string option, int numero) => d.Options.FirstOrDefault(x => x.Option == option && x.Cible == numero);

    /// <summary>La carte de fond de R140 avec les valeurs du fichier : 0,005 + (0,0625 − 0,005) × (1 − d / 100)².</summary>
    private static double CarteDeFond(double d) => 0.005 + (0.0625 - 0.005) * (1.0 - d / 100.0) * (1.0 - d / 100.0);

    // ------------------------------------------------------------------ la géométrie

    [Fact(DisplayName = "R222, large et libre : à 20 m ou plus de l'axe, sans adversaire de champ à moins de 5 m (à 5 m juste, libre ; le gardien ne compte pas)")]
    public void LargeEtLibre()
    {
        var personne = new List<(double U, double V, bool Gardien)>();
        Assert.True(DecisionDesJoueurs.LargeEtLibre(75, 26, 20, 5, personne));
        Assert.True(DecisionDesJoueurs.LargeEtLibre(75, -20, 20, 5, personne));
        // À 19,9 m de l'axe : pas large.
        Assert.False(DecisionDesJoueurs.LargeEtLibre(75, 19.9, 20, 5, personne));
        // Un adversaire de champ à 4,5 m : pas libre ; à 5 m juste : libre.
        Assert.False(DecisionDesJoueurs.LargeEtLibre(75, 26, 20, 5, new List<(double, double, bool)> { (75, 21.5, false) }));
        Assert.True(DecisionDesJoueurs.LargeEtLibre(75, 26, 20, 5, new List<(double, double, bool)> { (75, 21, false) }));
        // Le gardien adverse à 1 m ne compte pas.
        Assert.True(DecisionDesJoueurs.LargeEtLibre(75, 26, 20, 5, new List<(double, double, bool)> { (76, 26, true) }));
    }

    [Fact(DisplayName = "R222, le besoin d'écarter : le plus grand de la pression et du bloc (adversaires de champ entre le ballon et leur but, dans le tiers axial, divisés par « ailes.bloc_plein », plafonné à 1)")]
    public void Besoin()
    {
        // Porteur en u = 70, largeur 68 (tiers axial : |v| ≤ 11,33). Comptent : (80 ; 0) et (90 ; 5). Ne comptent pas : (60 ; 0),
        // derrière le ballon ; (85 ; 15), hors du tiers axial ; le gardien.
        var adversaires = new List<(double U, double V, bool Gardien)> { (80, 0, false), (90, 5, false), (60, 0, false), (85, 15, false), (103, 0, true) };
        // Deux sur quatre : 0,5 ; la pression 0,3 est plus petite.
        Assert.Equal(0.5, DecisionDesJoueurs.BesoinDEcarter(70, 0.3, 68, 4, adversaires), 12);
        // La pression 0,8 l'emporte.
        Assert.Equal(0.8, DecisionDesJoueurs.BesoinDEcarter(70, 0.8, 68, 4, adversaires), 12);
        // Deux sur deux : entier ; deux sur un : plafonné à 1.
        Assert.Equal(1.0, DecisionDesJoueurs.BesoinDEcarter(70, 0.3, 68, 2, adversaires), 12);
        Assert.Equal(1.0, DecisionDesJoueurs.BesoinDEcarter(70, 0.3, 68, 1, adversaires), 12);
        // Personne devant et aucune pression : aucun besoin.
        Assert.Equal(0.0, DecisionDesJoueurs.BesoinDEcarter(95, 0.0, 68, 2, adversaires), 12);
    }

    // ------------------------------------------------------------------ les scènes

    [Fact(DisplayName = "R222, il est servi : la passe au sol vers A9, large et libre, reçoit p × « ailes.preference » × B(porteur) × besoin ; éteinte, rien ; allumée, A7 la choisit")]
    public void IlEstServi()
    {
        Partie eteinte = Jouer(Scene(), avecR222: false), allumee = Jouer(Scene(), avecR222: true);
        OptionNotee avant = PasseVers(eteinte.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!;
        OptionNotee apres = PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!;
        // Le porteur est à 35 m du but : B = 0,005 + 0,0575 × 0,65² = 0,02929375. Le bloc : B4 seul, sur « ailes.bloc_plein » = 2 : 0,5 ;
        // aucune pression (B4 est à 15 m). La préférence : p × 1 × 0,02929375 × 0,5.
        Assert.Equal(0.02929375, CarteDeFond(35), 12);
        double attendue = apres.Reussite * 1.0 * 0.02929375 * 0.5;
        Assert.Null(avant.Valeur!.PreferenceDAile);
        Assert.Equal(attendue, apres.Valeur!.PreferenceDAile!.Value, 12);
        // La même passe, la même réussite ; la note monte de la préférence, et de rien d'autre.
        Assert.Equal(avant.Reussite, apres.Reussite, 12);
        Assert.Equal(avant.NoteSansBruit + attendue, apres.NoteSansBruit, 12);
        // La passe lobée vers lui la reçoit aussi, avec sa propre réussite.
        OptionNotee lobee = PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseLobee, 9)!;
        Assert.Equal(lobee.Reussite * 0.02929375 * 0.5, lobee.Valeur!.PreferenceDAile!.Value, 12);
        // Le choix : éteinte, A7 garde le ballon ; allumée, il sert A9.
        Assert.False(eteinte.Premiere.Choix is DecisionDesJoueurs.OptionPasseAuSol or DecisionDesJoueurs.OptionPasseLobee && eteinte.Premiere.CibleDuChoix == 9);
        Assert.True(allumee.Premiere.Choix is DecisionDesJoueurs.OptionPasseAuSol or DecisionDesJoueurs.OptionPasseLobee);
        Assert.Equal(9, allumee.Premiere.CibleDuChoix);
        Assert.NotEqual(eteinte.Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R222, il est vu : entouré de sept partenaires plus proches, A7 ne note aucune passe vers A9 (R33 : les six plus proches) ; allumée, il le voit et note la passe")]
    public void IlEstVu()
    {
        Action<JsonObject> scene = Scene(enPlus: EntourerLePorteur);
        Partie eteinte = Jouer(scene, avecR222: false), allumee = Jouer(scene, avecR222: true);
        Assert.Null(PasseVers(eteinte.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9));
        Assert.Null(PasseVers(eteinte.Premiere, DecisionDesJoueurs.OptionPasseLobee, 9));
        Assert.NotNull(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9));
        Assert.NotNull(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseLobee, 9));
        // Les six de R33 sont toujours là, et lui en plus : une passe au sol de plus.
        Assert.Equal(eteinte.Premiere.Options.Count(o => o.Option == DecisionDesJoueurs.OptionPasseAuSol) + 1,
            allumee.Premiere.Options.Count(o => o.Option == DecisionDesJoueurs.OptionPasseAuSol));
    }

    [Fact(DisplayName = "R222, serré de près, il n'est ni vu ni servi : un adversaire à 3 m de A9, la décision de A7 est celle de la règle éteinte")]
    public void PasLibre()
    {
        // B6 figé en (75 ; 23), à 3 m de A9 : A9 n'est plus libre.
        Action<JsonObject> marque = Scene(enPlus: o => { EntourerLePorteur(o); Ajouter(o, "B", 6, 75, 23); });
        Partie eteinte = Jouer(marque, avecR222: false), allumee = Jouer(marque, avecR222: true);
        Assert.Null(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9));
        Assert.Equal(eteinte.Empreinte, allumee.Empreinte);
        // Sans les sept partenaires, il est vu (R33) mais sa passe n'a pas de préférence.
        Action<JsonObject> seul = Scene(enPlus: o => Ajouter(o, "B", 6, 75, 23));
        Assert.Null(PasseVers(Jouer(seul, avecR222: true).Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!.Valeur!.PreferenceDAile);
        Assert.Equal(Jouer(seul, avecR222: false).Empreinte, Jouer(seul, avecR222: true).Empreinte);
    }

    [Fact(DisplayName = "R222, hors du couloir, pas de préférence : A9 à 15 m de l'axe, même empreinte qu'éteinte")]
    public void PasLarge()
    {
        Action<JsonObject> scene = Scene(a9v: 15);
        Partie allumee = Jouer(scene, avecR222: true);
        Assert.Null(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!.Valeur!.PreferenceDAile);
        Assert.Equal(Jouer(scene, avecR222: false).Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R222, le porteur placé dans un couloir n'écarte pas : A7 en (70 ; 22), A9 en (80 ; 28), aucune préférence, même empreinte qu'éteinte")]
    public void PorteurDansLeCouloir()
    {
        Action<JsonObject> scene = Scene(pv: 22, a9u: 80, a9v: 28);
        Partie allumee = Jouer(scene, avecR222: true);
        Assert.Null(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!.Valeur!.PreferenceDAile);
        Assert.Equal(Jouer(scene, avecR222: false).Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R222, sans adversaire devant lui ni pression, le porteur n'a pas besoin d'écarter : B4 derrière le ballon, aucune préférence, même empreinte qu'éteinte")]
    public void SansBesoin()
    {
        // B4 en (60 ; 0), 10 m derrière le porteur : le bloc est vide, la pression nulle. A9 en (68 ; 26), derrière le ballon :
        // B4 n'étant plus devant, un A9 plus haut que le ballon serait hors-jeu, donc sans passe notée (R37).
        Action<JsonObject> scene = Scene(a9u: 68, enPlus: o => Placer(o, "B", 4, 60, 0, "fige"));
        Partie allumee = Jouer(scene, avecR222: true);
        Assert.Null(PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!.Valeur!.PreferenceDAile);
        Assert.Equal(Jouer(scene, avecR222: false).Empreinte, allumee.Empreinte);
    }

    [Fact(DisplayName = "R222, « ailes.preference » à 0 : le partenaire large et libre est vu, mais sa passe n'est pas préférée")]
    public void PreferenceNulle()
    {
        Action<JsonObject> scene = Scene(enPlus: o => { EntourerLePorteur(o); o["reglages"] = new JsonObject { ["ailes.preference"] = 0 }; });
        Partie allumee = Jouer(scene, avecR222: true);
        OptionNotee passe = PasseVers(allumee.Premiere, DecisionDesJoueurs.OptionPasseAuSol, 9)!;
        Assert.Null(passe.Valeur!.PreferenceDAile);
    }

    // ------------------------------------------------------------------ l'interrupteur et les réglages

    [Fact(DisplayName = "R222, l'interrupteur : éteint par défaut dans le moteur ; la clé « r222-jeu-sur-les-ailes » du balayage n'allume que lui ; le plan « lot-21 » existe")]
    public void Interrupteur()
    {
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(m.AvecJeuSurLesAiles);
        Interrupteurs.Appliquer(m, new[] { "r222-jeu-sur-les-ailes" });
        Assert.True(m.AvecJeuSurLesAiles);
        Assert.False(m.AvecGardeSerree);
        Assert.False(m.AvecReceptionDisputeeSurface);
        Assert.False(m.AvecPasseQuiEtire);
        Assert.False(m.AvecValeurDuCentre);
        Assert.False(m.AvecLot16);
        Assert.False(m.AvecDefenseCollective);
        Assert.Contains("lot-21", Plans.Noms);
        Assert.False(InterrupteursDuLot21.Eteints.JeuSurLesAiles);
        Assert.Equal(new[] { "ailes.liberte_min", "ailes.bloc_plein", "ailes.preference" }, InterrupteursDuLot21.ReglagesLus);
    }

    [Theory(DisplayName = "R222, les réglages : une valeur négative de « ailes.* » (ou « ailes.bloc_plein » à 0) arrête le match avant de jouer, en français, en nommant la clé")]
    [InlineData("ailes.liberte_min", -1)]
    [InlineData("ailes.bloc_plein", 0)]
    [InlineData("ailes.preference", -1)]
    public void ReglageRefuse(string nom, double valeur)
    {
        Action<JsonObject> scene = Scene(enPlus: o => o["reglages"] = new JsonObject { [nom] = valeur });
        ErreurDEntree e = Assert.Throws<ErreurDEntree>(() => Jouer(scene, avecR222: false));
        Assert.Contains(nom, e.Message);
        Assert.Contains("donnees/reglages/agents.json", e.Message);
    }
}

using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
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

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot de corrections du diagnostic du 2026-12-21 (R158 le tireur ne connaît pas la portée exacte du gardien, R159 la frappe
/// forte monte, R160 le porteur libre est fermé avant la surface, R161 le sortant garde la sortie, R162 le gardien part avant
/// la frappe, R163 le gardien ferme l'angle, D1 les réflexes des gardiens du scénario différencié ; spécification
/// specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md). Les tests de sens 1 à 10 de sa section 6, les scènes
/// S103 à S109 et leurs variantes, les interrupteurs, les réglages et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux de S103, S104, S107 et S108 sont ceux de la spécification, que le moteur retrouve. Le
/// programme calculs/corrections_du_diagnostic.py, annoncé comme faisant foi, n'existait pas le jour du code : les pas de
/// S105 et de S106 sont ceux que le moteur réel donne (les scènes ont été ajustées, leurs descriptions le disent). Les
/// empreintes « allumé » ne sont pas écrites ici : ce ne sont pas des cibles.
///
/// Positions : S103, S104, S107, S109 dans le repère du chantier 2 (A attaque vers u = 105) ; S105, S106, S108 dans celui de
/// A, qui défend le but en u = 0 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDesCorrectionsDuDiagnostic
{
    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Notes, MoteurAgents Moteur,
        SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Entete Entete => (Entete)Lignes[0];
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
    }

    private static Partie Jouer(string situation, string[]? regles = null, Action<JsonObject>? changer = null, (string Nom, string Valeur)? reglage = null)
    {
        string racine = Depot.Racine;
        if (regles != null || changer != null || reglage != null)
        {
            racine = Depot.CopieDesDonnees();
            if (reglage is (string nom, string valeur))
            {
                string fichier = Path.Combine(racine, "donnees", "reglages", "agents.json");
                var motif = new Regex("(\"" + Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
                string texte = File.ReadAllText(fichier);
                Assert.Matches(motif, texte);
                File.WriteAllText(fichier, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
            }
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer?.Invoke(o);
            if (regles != null)
            {
                o.Remove("regles_allumees");
                if (regles.Length > 0) o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray());
            }
            File.WriteAllText(chemin, o.ToJsonString());
        }
        var donnees = new DonneesDuJeu(racine);
        var notes = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = notes.Add };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), 1);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), notes, moteur, photos);
    }

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(Trame t, string equipe, int numero) => J(t, equipe, numero).ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static (double U, double V) UV(Trame t, string equipe, int numero)
    {
        PointCm p = J(t, equipe, numero).Position;
        return ((p.X + 5250) / 100.0, -p.Y / 100.0);
    }

    private static (double U, double V) Ballon(Trame t) => ((t.Ballon.Position.X + 5250) / 100.0, -t.Ballon.Position.Y / 100.0);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.011) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu}, obtenu {obtenu}");

    private static JsonObject JoueurDe(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(x => x!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static JsonArray Nombres(params double[] v) => new(v.Select(x => (JsonNode)JsonValue.Create(x)!).ToArray());

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static Evenement Tir(Partie p) => p.Faits.Single(e => e.Genre == "tir");

    private static bool But(Partie p) => p.Faits.Any(e => e.Genre == "but");

    private static bool Arret(Partie p) => p.Faits.Any(e => e.Genre == "arret");

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static readonly string[] NomsDesRegles =
    {
        "portee_du_gardien_estimee", "frappe_qui_monte", "fermeture_du_porteur_libre", "sortie_gardee", "gardien_qui_anticipe", "gardien_ferme_l_angle",
    };

    private static readonly string[] TirEtArret = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien" };

    /// <summary>Le modèle du tir tel que la boucle le règle : R131 à R135, plus les règles du lot demandées.</summary>
    private static ModeleDuTir Modele(ReglagesDuMoteur reglages, bool r158 = false, bool r159 = false, bool r162 = false)
    {
        var m = new ModeleDuTir(new LecteurDeReglages(reglages));
        new InterrupteursDuTirEtDuGardien(true, true, true, true, true).Regler(m);
        new InterrupteursDesCorrectionsDuDiagnostic(PorteeEstimee: r158, FrappeQuiMonte: r159, GardienQuiAnticipe: r162).Regler(m);
        return m;
    }

    private static long Compte(Partie p, string cle) => p.Moteur.CompteursDesCorrectionsDuDiagnostic!.EnEntiers().Single(x => x.Cle == cle).Valeur;

    /// <summary>Le défenseur de A désigné sur la photo du pas (rien : personne).</summary>
    private static int? Designe(Partie p, long pas) => p.Photos[pas].DesignationDe("A")?.NumeroDuDefenseur;

    // ================================================================== interrupteurs, réglages, tout éteint

    [Fact(DisplayName = "Corrections du diagnostic, interrupteurs : les six règles R158 à R163 sont éteintes par défaut dans le jeu ; AvecCorrectionsDuDiagnostic en allume cinq (R158, R159, R160, R162, R163), n'allume PAS R161 (sortie du groupe : critère non tenu, les allers-retours montent) et n'allume aucun des chantiers 1 à 4 ; R161 garde son interrupteur à part, que le groupe ne lit ni n'écrit ; chacune a son interrupteur ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur ; les compteurs portent le même préfixe et les mêmes causes dans le moteur et dans le lot")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(moteur.AvecPorteeEstimee || moteur.AvecFrappeQuiMonte || moteur.AvecFermetureDuPorteurLibre || moteur.AvecSortieGardee
            || moteur.AvecGardienQuiAnticipe || moteur.AvecGardienQuiFermeLAngle || moteur.AvecCorrectionsDuDiagnostic);
        moteur.AvecCorrectionsDuDiagnostic = true;
        Assert.True(moteur.AvecPorteeEstimee && moteur.AvecFrappeQuiMonte && moteur.AvecFermetureDuPorteurLibre
            && moteur.AvecGardienQuiAnticipe && moteur.AvecGardienQuiFermeLAngle && moteur.AvecCorrectionsDuDiagnostic);
        // R161 est sortie du groupe (2026-12-21 : codée à la lettre, elle fait monter les allers-retours au lieu de les
        // baisser ; cause : un désigné dépassé remplacé par un autre dépassé, 1086 fois par match) : le groupe ne l'allume pas.
        Assert.False(moteur.AvecSortieGardee);
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse
            || moteur.AvecFermetureDesLignes || moteur.AvecSortirOuTenir);
        // Son interrupteur à part : il s'allume seul, le groupe ne le lit pas, et éteindre le groupe ne l'éteint pas.
        moteur.AvecSortieGardee = true;
        Assert.True(moteur.AvecCorrectionsDuDiagnostic);
        moteur.AvecCorrectionsDuDiagnostic = false;
        Assert.True(moteur.AvecSortieGardee);
        Assert.False(moteur.AvecPorteeEstimee || moteur.AvecFrappeQuiMonte || moteur.AvecFermetureDuPorteurLibre
            || moteur.AvecGardienQuiAnticipe || moteur.AvecGardienQuiFermeLAngle);
        moteur.AvecSortieGardee = false;
        // Chacune des cinq garde son interrupteur : en éteindre une éteint le groupe, pas les autres.
        moteur.AvecCorrectionsDuDiagnostic = true;
        moteur.AvecFrappeQuiMonte = false;
        Assert.False(moteur.AvecCorrectionsDuDiagnostic);
        Assert.True(moteur.AvecPorteeEstimee && moteur.AvecFermetureDuPorteurLibre);

        Assert.Equal(NomsDesRegles, new[] { MoteurAgents.ReglePorteeEstimee, MoteurAgents.RegleFrappeQuiMonte, MoteurAgents.RegleFermetureDuPorteurLibre,
            MoteurAgents.RegleSortieGardee, MoteurAgents.RegleGardienQuiAnticipe, MoteurAgents.RegleGardienQuiFermeLAngle });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        // Le lot « valeur de la possession » (R164 à R169) ajoute six noms après ceux-ci : la même comparaison, à leur rang.
        // Après elles : les six règles du lot « valeur de la possession », puis l'interrupteur de sa reprise (le duel prévu « comme le moteur »).
        // Chantier 5 (2026-12-21) : puis les quatre règles R170 à R173 (TestsDesContactsEtDuelsChantier5) : onze noms après ceux-ci.
        Assert.Equal(NomsDesRegles, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(11).TakeLast(6));
        Assert.False(InterrupteursDesCorrectionsDuDiagnostic.Eteints.UneRegleAllumee);
        Assert.Equal("R158, R159, R160, R161, R162, R163", InterrupteursDesCorrectionsDuDiagnostic.Allumes.Noms());
        Assert.Equal("R158, R159, R160, R162, R163", InterrupteursDesCorrectionsDuDiagnostic.AllumesParLOption.Noms());
        Assert.False(InterrupteursDesCorrectionsDuDiagnostic.AllumesParLOption.SortieGardee);
        Assert.Equal("R161", new InterrupteursDesCorrectionsDuDiagnostic(SortieGardee: true).Noms());
        Assert.Equal("R160", new InterrupteursDesCorrectionsDuDiagnostic(FermetureDuPorteurLibre: true).Noms());
        Assert.Equal(CompteursDesCorrectionsDuDiagnostic.Prefixe, Jeu.Lot.RenduDuLotDifferencie.PrefixeDesCorrectionsDuDiagnostic);
        Assert.Equal(CompteursDesCorrectionsDuDiagnostic.Causes, Jeu.Lot.RenduDuLotDifferencie.CausesDUnChangementDeDesigne);
        Assert.Equal(ListeDActions.ParametreLectureDuGardien, LectureDesSituations.ParametreLectureDuGardien);
    }

    [Fact(DisplayName = "Corrections du diagnostic, réglages : les six valeurs nouvelles sont lues dans agents.json aux valeurs de la spécification (section 3 : montée 0,91°, départ anticipé 0,22 s, lecture 0,66 à 0,76, avancée maximale 5,5 m, marge de relais 5 pas), elles sont dans la liste des noms du moteur, et le moteur les demande même éteint (aucune valeur « non lue » dans l'en-tête) ; une valeur hors de sa plage est refusée avec le nom du réglage")]
    public void Reglages()
    {
        Partie p = Jouer("s104-sans-regle");
        ReglagesDuMoteur r = p.Entree.ReglagesMoteur;
        var attendues = new (string Nom, double Valeur)[] { ("tir.montee_ref", 0.91), ("gardien.depart_anticipe", 0.22), ("gardien.lecture_lente", 0.66),
            ("gardien.lecture_vive", 0.76), ("gardien.avancee_max_tir", 5.5), ("designation.marge_relais", 5.0) };
        foreach ((string nom, double valeur) in attendues)
        {
            Assert.Equal(valeur, r.Demander(nom));
            Assert.Contains(nom, NomsDesReglages.Tous);
            Assert.Contains(nom, InterrupteursDesCorrectionsDuDiagnostic.ReglagesLus);
        }
        Assert.Empty(p.Entete.Facultatifs.ReglagesMoteurNonLus!);

        ReglagesDuMoteur Avec(string nom, double valeur) => new(r.ParNom.Select(x => KeyValuePair.Create(x.Key, x.Key == nom ? valeur : x.Value)));
        foreach ((string nom, double mauvaise) in new[] { ("tir.montee_ref", -0.1), ("gardien.depart_anticipe", -0.1), ("gardien.lecture_lente", 0.4),
            ("gardien.lecture_vive", 0.5), ("gardien.avancee_max_tir", 1.0) })
            Assert.Contains(nom, Assert.ThrowsAny<Exception>(() => new ModeleDuTir(new LecteurDeReglages(Avec(nom, mauvaise)))).Message);
        var equipes = new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) };
        Assert.Contains("designation.marge_relais", Assert.ThrowsAny<Exception>(() =>
            new DecisionDesJoueurs(new LecteurDeReglages(Avec("designation.marge_relais", -1.0)), 105.0, 68.0, equipes, Array.Empty<PosteImpose>())).Message);
        _ = new DecisionDesJoueurs(new LecteurDeReglages(Avec("designation.marge_relais", 0.0)), 105.0, 68.0, equipes, Array.Empty<PosteImpose>());
    }

    [Fact(DisplayName = "R158 à R163, test de sens 2 : une règle allumée sans la règle qu'elle exige ne change rien (même empreinte) : R158 sans R135, R159 sans R131, R162 sans R135 (aucun tirage de plus), R163 sans R157 ; et chaque règle allumée seule sur une scène qui ne la concerne pas ne change rien non plus (R160, R161, R163 sur S104 : un tir, personne ne défend ; R158, R159, R162 sur S108 : aucun tir)")]
    public void SansObjet_RienNeChange()
    {
        string[] sansArret = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee" };
        string reference = Jouer("s83", sansArret).Empreinte;
        Assert.Equal(reference, Jouer("s83", sansArret.Append("portee_du_gardien_estimee").ToArray()).Empreinte);
        Assert.Equal(reference, Jouer("s83", sansArret.Append("gardien_qui_anticipe").ToArray()).Empreinte);
        Assert.Equal(Jouer("s104", Array.Empty<string>()).Empreinte, Jouer("s104", new[] { "frappe_qui_monte" }).Empreinte);
        string[] sansR157 = { "gardien_bissectrice", "gardien_monte" };
        Assert.Equal(Jouer("s108", sansR157).Empreinte, Jouer("s108", sansR157.Append("gardien_ferme_l_angle").ToArray()).Empreinte);

        string tir = Jouer("s104").Empreinte;
        foreach (string regle in new[] { "fermeture_du_porteur_libre", "sortie_gardee", "gardien_ferme_l_angle" })
            Assert.Equal(tir, Jouer("s104", new[] { "dispersion_du_tir", "frappe_qui_monte", regle }).Empreinte);
        string[] placement = { "gardien_bissectrice", "gardien_monte", "gardien_entre_ses_poteaux", "gardien_ferme_l_angle" };
        string gardien = Jouer("s108").Empreinte;
        foreach (string regle in new[] { "portee_du_gardien_estimee", "frappe_qui_monte", "gardien_qui_anticipe" })
            Assert.Equal(gardien, Jouer("s108", placement.Append(regle).ToArray()).Empreinte);
        // Deux fois la même scène : la même empreinte (test de sens 10, première moitié).
        Assert.Equal(Jouer("s105").Empreinte, Jouer("s105").Empreinte);
    }

    // ================================================================== R158 : S103

    [Fact(DisplayName = "S103 (R158) : A10 ne connaît pas les réflexes du gardien : « p_estime » et « vise_but » sont les mêmes avec un gardien de réflexes 20, 50 ou 80 (sans la règle, S83 : ils diffèrent) ; au nœud central du coin bas droit, Δ = 2,9403 m : à 18,4 m/s, C_0 = 2,795 et C_1 = 3,314, A_est = 0,72 ; à 13,8 m/s A_est = 1 ; à 23 m/s A_est = 0 ; le p estimé du candidat à 18,4 m/s dépasse 0,1499 ; la Physique, elle, voit les vrais réflexes : le même tir exact à 18,4 m/s est un but contre réflexes 20 et un arrêt contre réflexes 80")]
    public void S103_IlNeConnaitPasLeGardien()
    {
        Partie p50 = Jouer("s103"), p20 = Jouer("s103-reflexes-20"), p80 = Jouer("s103-reflexes-80");
        string p = Champ(Tir(p50), "p_estime"), vise = Champ(Tir(p50), "vise_but");
        Assert.NotEqual("", p);
        Assert.Equal((p, vise), (Champ(Tir(p20), "p_estime"), Champ(Tir(p20), "vise_but")));
        Assert.Equal((p, vise), (Champ(Tir(p80), "p_estime"), Champ(Tir(p80), "vise_but")));
        Assert.NotEqual(Champ(Tir(Jouer("s83-reflexes-20")), "p_estime"), Champ(Tir(Jouer("s83-reflexes-80")), "p_estime"));

        // A_est entre le gardien le plus lent (réflexes 0) et le plus vif (réflexes 100), aux temps de vol de la spécification.
        ReglagesDuMoteur r = p50.Entree.ReglagesMoteur;
        ModeleDuTir m = Modele(r);
        GardienAuTir Gardien(int reflexes) => m.GardienAdverse(Jouer("s103", changer: o => JoueurDe(o, "B", 1)["attributs"] = new JsonObject { ["reflexes"] = reflexes }).Photos[1], "A")!;
        GardienAuTir lent = Gardien(0), vif = Gardien(100);
        Proche(0.144, lent.Reaction, "réaction, réflexes 0", 0.0005);
        Proche(3.0, lent.VitesseDePlongeon, "plongeon, réflexes 0", 0.0005);
        Proche(0.055, vif.Reaction, "réaction, réflexes 100", 0.0005);
        Proche(4.0, vif.VitesseDePlongeon, "plongeon, réflexes 100", 0.0005);
        const double delta = 2.9403;
        Proche(2.795, m.Couverture(lent, 0.7756), "C_0 à 18,4 m/s", 0.002);
        Proche(3.314, m.Couverture(vif, 0.7756), "C_1 à 18,4 m/s", 0.002);
        Proche(0.72, ModeleDuTir.ArretEstime(delta, m.Couverture(lent, 0.7756), m.Couverture(vif, 0.7756)), "A_est à 18,4 m/s", 0.005);
        Proche(3.570, m.Couverture(lent, 1.0341), "C_0 à 13,8 m/s", 0.002);
        Assert.Equal(1.0, ModeleDuTir.ArretEstime(delta, m.Couverture(lent, 1.0341), m.Couverture(vif, 1.0341)));
        Proche(2.849, m.Couverture(vif, 0.6204), "C_1 à 23 m/s", 0.002);
        Assert.Equal(0.0, ModeleDuTir.ArretEstime(delta, m.Couverture(lent, 0.6204), m.Couverture(vif, 0.6204)));

        // Test de sens 3 : A_est est entre 0 et 1 et ne monte jamais quand Δ monte ; C_1 = C_0 : 1 ou 0.
        double avant = 1.0;
        for (double d = 0.0; d <= 5.0; d += 0.05)
        {
            double a = ModeleDuTir.ArretEstime(d, 2.795, 3.314);
            Assert.InRange(a, 0.0, 1.0);
            Assert.True(a <= avant, $"A_est monte à Δ = {d}");
            avant = a;
        }
        Assert.Equal((1.0, 0.0), (ModeleDuTir.ArretEstime(0.9, 0.9, 0.9), ModeleDuTir.ArretEstime(0.91, 0.9, 0.9)));

        // Le p estimé ne dépend ni des réflexes ni de l'anticipation du gardien ; le p exact, si.
        ModeleDuTir estime = Modele(r, r158: true);
        JoueurVu Tireur(Partie x) => Vu(x.Photos[1], "A", 10);
        double coin = -estime.LargeurVisee(8);
        long Somme(Partie x, bool estimee) => estime.SommeDeLaChance(x.Photos[1], Tireur(x), coin, 0.0, 18.4, estimee: estimee);
        Partie anticipe = Jouer("s103", changer: o => JoueurDe(o, "B", 1)["attributs"] = new JsonObject { ["reflexes"] = 80, ["anticipation"] = 90 });
        Assert.Equal(Somme(p20, true), Somme(p80, true));
        Assert.Equal(Somme(p20, true), Somme(anticipe, true));
        Assert.NotEqual(Somme(p20, false), Somme(p80, false));
        Assert.True((double)Somme(p50, true) / estime.UniteDesSommes > 0.1499, "le p estimé du candidat à 18,4 m/s dépasse celui de S83 (0,1499)");

        // La Physique voit les vrais réflexes : à nœud imposé, l'issue est celle de S83 « reflexes-20 » et « reflexes-80 ».
        Action<JsonObject> a184 = o =>
        {
            JsonObject geste = JoueurDe(o, "A", 10)["geste"]!.AsObject();
            geste["parametres"]!["vise_but"] = Nombres(coin, 0.0);
            geste["parametres"]!["vitesse"] = 18.4;
        };
        Assert.True(But(Jouer("s103-reflexes-20", changer: a184)), "réflexes 20 : but");
        Assert.True(Arret(Jouer("s103-reflexes-80", changer: a184)), "réflexes 80 : arrêt");
    }

    // ================================================================== R159 : S104

    [Theory(DisplayName = "S104 (R159) : la hauteur du ballon sur la ligne de but (champ « franchit ») : visé au sol à 23 m/s, z2 = 0 : 0,30 m (0,00 sans la règle) ; à 18 m/s : 0,18 m (0,00) ; z2 = +1 à 23 m/s : 0,59 m (0,28) ; visé à 1,94 m, 23 m/s, z2 = +1 : 2,55 m, au-dessus de la barre, non cadré (2,23 m, cadré, sans la règle) ; la ligne « tir » ne porte aucun champ nouveau")]
    [InlineData("s104", "0.30", "cadre")]
    [InlineData("s104-sans-regle", "0.00", "cadre")]
    [InlineData("s104-vitesse-18", "0.18", "cadre")]
    [InlineData("s104-vitesse-18-sans-regle", "0.00", "cadre")]
    [InlineData("s104-z2", "0.59", "cadre")]
    [InlineData("s104-z2-sans-regle", "0.28", "cadre")]
    [InlineData("s104-haut", "2.55", "non_cadre")]
    [InlineData("s104-haut-sans-regle", "2.23", "cadre")]
    public void S104_LaFrappeForteMonte(string situation, string hauteur, string issue)
    {
        Evenement tir = Tir(Jouer(situation));
        Assert.Equal($"[-3.16,{hauteur}]", Champ(tir, "franchit"));
        Assert.Equal(issue, tir.Issue);
        Assert.Equal("", Champ(tir, "lecture"));
    }

    [Fact(DisplayName = "R159, test de sens 4 et valeurs : b(v) = 0,91° à 18 m/s, 1,51° à 23 m/s, 2,61° à 30 m/s ; à visée égale et z2 ≥ 0, une vitesse plus forte ne fait jamais passer le ballon plus bas ; règle éteinte, la montée de la dispersion vaut exactement 0 et la trajectoire est celle d'avant, au bit près")]
    public void R159_MonteeEtSens()
    {
        Partie p = Jouer("s104");
        ReglagesDuMoteur r = p.Entree.ReglagesMoteur;
        ModeleDuTir avec = Modele(r, r159: true), sans = Modele(r);
        Proche(0.91, avec.Montee(18.0), "b(18)", 0.005);
        Proche(1.51, avec.Montee(23.0), "b(23)", 0.005);
        Proche(2.61, avec.Montee(30.0), "b(30)", 0.005);
        // La photo de S103 (la même scène, A10 seul face au gardien), A10 reculé à la place de S104 (94 ; 0) : x = 41,5.
        PhotoDeLInstant photo = Jouer("s103").Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10) with { X = 41.5 };
        foreach (double z2 in new[] { 0.0, 0.5, 1.0, 2.0 })
            foreach (double h in new[] { 0.0, 0.97, 1.94 })
            {
                double avant = double.NegativeInfinity;
                for (double v = 12.0; v <= 30.0; v += 1.0)
                {
                    DispersionDuTir d = avec.Dispersion(a10, v, avec.PiedDuTir(photo, a10, -3.16), 1.0);
                    double franchit = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, -3.16, h, v, d, 0.0, z2).FranchitH;
                    Assert.True(franchit >= avant - 1e-9, $"visée h = {h}, z2 = {z2} : à {v} m/s le ballon passe plus bas ({franchit}) qu'à {v - 1} m/s ({avant})");
                    avant = franchit;
                }
            }
        DispersionDuTir eteinte = sans.Dispersion(a10, 23.0, sans.PiedDuTir(photo, a10, -3.16), 1.0);
        Assert.Equal(0.0, eteinte.Montee);
        Assert.Equal(Jouer("s104-sans-regle").Empreinte, Jouer("s104", new[] { "dispersion_du_tir" }).Empreinte);
    }

    // ================================================================== R160 : S105

    [Fact(DisplayName = "S105 (R160, l'autre bouge) : « effort_pressing » au cran 1, personne ne sort par les rangs 1 et 2 ; à la photo du pas 32, B9, libre, est à 24,5 m : A3 est désigné par le rang 3 (5 m de côté contre 9 m pour A4), option « cadrage » ; avant, personne (test de sens 5 : jamais de rang 3 au-delà de 16,5 m + « ligne.ecart_recul ») ; son motif est « cadrage » ou « engagement », jamais « pressing » : sa cible n'est pas le ballon ; B9 cesse d'être libre à 19 m du but, avant la photo du pas 48 ; « sans-regle » : personne n'est désigné avant la photo du pas 46 (rayon de 4 m) ; « cran-5 » : un défenseur est désigné par le rang 1 dès le pas 6, aucun rang 3 ; jusqu'à la photo du pas 31 la scène est la même sans R160, ensuite seul son point 4 joue")]
    public void S105_LePorteurLibreEstFerme()
    {
        Partie avec = Jouer("s105"), sans = Jouer("s105-sans-regle");
        for (int pas = 1; pas <= 31; pas++) Assert.Null(Designe(avec, pas));
        Proche(24.5, UV(avec.Au(32), "B", 9).U, "B9 à la photo du pas 32");
        Assert.Equal(3, Designe(avec, 32));
        Assert.Equal(DesignationDuDefenseur.Cadrage, avec.Photos[32].DesignationDe("A")!.Option);
        Assert.True(Compte(avec, "designations_de_rang_3") >= 1);
        for (int pas = 32; pas <= 48; pas++)
        {
            int designe = Designe(avec, pas)!.Value;
            Assert.Contains(Motif(avec.Au(pas), "A", designe), new[] { "cadrage", "engagement" });
        }
        Assert.Equal(1, Compte(avec, "porteurs_fermes"));
        Proche(19.0, Compte(avec, "distances_a_la_fermeture_cm") / 100.0, "u de B9 quand il cesse d'être libre");
        Assert.True(Compte(avec, "pas_porteur_libre_pres_de_la_surface") > 0);

        for (int pas = 1; pas <= 45; pas++) Assert.Null(Designe(sans, pas));
        Assert.Equal(3, Designe(sans, 46));
        Assert.Equal(0, Compte(sans, "designations_de_rang_3"));

        // « cran-5 » : le rang 1 désigne dès le pas 6 ; jamais de rang 3. Jusqu'à la photo du pas 31 (B9 au-delà de 24,5 m), la
        // scène est la même sans R160, au centimètre ; ensuite seul son point 4 joue (la ligne tient à 16,5 m sous un porteur pressé).
        Partie cran5 = Jouer("s105-cran-5");
        Assert.NotNull(Designe(cran5, 6));
        Assert.Equal(0, Compte(cran5, "designations_de_rang_3"));
        Partie cran5Sans = Jouer("s105-cran-5", changer: o =>
        {
            JsonArray regles = o["regles_allumees"]!.AsArray();
            regles.Remove(regles.Single(x => (string)x! == "fermeture_du_porteur_libre"));
        });
        for (int pas = 1; pas <= 31; pas++)
        {
            Assert.Equal(Designe(cran5Sans, pas), Designe(cran5, pas));
            foreach (int n in new[] { 2, 3, 4, 5 }) Assert.Equal(J(cran5Sans.Au(pas), "A", n).Position, J(cran5.Au(pas), "A", n).Position);
        }
    }

    [Fact(DisplayName = "S105 « aile » (R160, point 4, l'autre bouge) : B9, pressé par A7, descend le long de l'aile hors zone de danger ; avec la règle, dès qu'il est à 24,5 m ou moins, la ligne A2 à A5 descend tenir le bord de la surface : elle finit plus bas que lui, vers u = 16,5 ; « sans-regle » : elle reste à sa hauteur (jamais plus bas que 18 m, où il s'arrête) ; test de sens 5 : aucun rang 3, le porteur est pressé ; la règle sans R151 ne change pas la ligne")]
    public void S105_Aile_LaLigneTientAuBordDeLaSurface()
    {
        Partie avec = Jouer("s105-aile"), sans = Jouer("s105-aile-sans-regle");
        Trame finAvec = avec.Trames[^1], finSans = sans.Trames[^1];
        Proche(18.0, UV(finAvec, "B", 9).U, "B9 à la fin");
        foreach (int n in new[] { 2, 3, 4, 5 })
        {
            Assert.True(UV(finAvec, "A", n).U < 17.6, $"avec la règle, A{n} descend vers 16,5 (u = {UV(finAvec, "A", n).U})");
            Assert.True(UV(finAvec, "A", n).U >= 16.5 - 0.011, $"avec la règle, A{n} ne passe pas sous 16,5");
            Assert.True(UV(finSans, "A", n).U > UV(finAvec, "A", n).U + 0.5, $"sans la règle, A{n} reste plus haut");
            foreach (Trame t in sans.Trames) Assert.True(UV(t, "A", n).U >= 18.0 - 0.011, $"sans la règle, A{n} ne passe jamais sous B9 arrêté");
        }
        Assert.Equal(0, Compte(avec, "designations_de_rang_3"));
        // Jusqu'à la photo où B9 passe sous 24,5 m (pas 32), la règle ne change rien.
        for (int pas = 1; pas <= 32; pas++) Proche(UV(sans.Au(pas), "A", 3).U, UV(avec.Au(pas), "A", 3).U, $"pas {pas}", 0.001);
    }

    // ================================================================== R161 : S106

    [Fact(DisplayName = "S106 (R161, l'autre bouge, scène ajustée) : « il-file » : A3 désigné au départ, B9 file vers A4 : un seul changement A3 → A4, cause « un autre nettement mieux placé », aucun retour ; S106 (B9 fait demi-tour) : deux changements, tous deux de cause « nettement mieux placé », aucune autre cause ; avec « designation.marge_relais » très grande, A3 garde la sortie d'un bout à l'autre (aucun changement) ; plus la marge est grande, plus le relais est tardif (jamais plus tôt)")]
    public void S106_LeSortantGardeLaSortie()
    {
        Partie file = Jouer("s106-il-file");
        Assert.Equal(3, Designe(file, 1));
        long relais = Enumerable.Range(1, 44).First(pas => Designe(file, pas) == 4);
        for (long pas = relais; pas <= 44; pas++) Assert.Equal(4, Designe(file, pas));
        Assert.Equal(1, Compte(file, "changements.mieux_place"));
        Assert.Equal(1, CompteursDesCorrectionsDuDiagnostic.Causes.Sum(c => Compte(file, "changements." + c.Cle)));
        Assert.Equal(0, CompteursDeLaDesignation.Match(file.Moteur.CompteursDeLaDesignation!.AllersRetours));

        Partie demiTour = Jouer("s106");
        Assert.Equal(2, Compte(demiTour, "changements.mieux_place"));
        Assert.Equal(2, CompteursDesCorrectionsDuDiagnostic.Causes.Sum(c => Compte(demiTour, "changements." + c.Cle)));

        // Le seuil « k_J + marge ≤ k_D » : marge immense, D n'est jamais relevé ; le pas du relais ne recule jamais quand la marge monte.
        Partie jamais = Jouer("s106-il-file", reglage: ("designation.marge_relais", "100000"));
        for (int pas = 1; pas <= 44; pas++) Assert.Equal(3, Designe(jamais, pas));
        long avant = 0;
        foreach (string marge in new[] { "0", "5", "10", "15", "20" })
        {
            Partie p = Jouer("s106-il-file", reglage: ("designation.marge_relais", marge));
            long premier = Enumerable.Range(1, 44).Where(pas => Designe(p, pas) == 4).Select(pas => (long)pas).DefaultIfEmpty(long.MaxValue).First();
            Assert.True(premier >= avant, $"marge {marge} : relais au pas {premier}, plus tôt qu'avec une marge plus petite ({avant})");
            avant = premier;
        }
    }

    [Fact(DisplayName = "S106 « ligne » (R161, point 1 : R123 lit la ligne tenue ; D écarté par R119 seulement : gardé) : A3, membre de la ligne, désigné à la photo du pas 6, garde la sortie jusqu'au bout ; « sans-regle » : à la désignation de période suivante (pas 11), la ligne de R151 a reculé devant le porteur libre, R123 juge A3 trop loin d'elle et personne ne sort plus : le conflit R151-R123 du diagnostic ; le compteur des bascules de la ligne lue par R123 vaut 0 avec la règle")]
    public void S106_Ligne_R123LitLaLigneTenue()
    {
        Partie avec = Jouer("s106-ligne"), sans = Jouer("s106-ligne-sans-regle");
        Assert.Equal(3, Designe(avec, 6));
        for (int pas = 6; pas <= 39; pas++) Assert.Equal(3, Designe(avec, pas));
        Assert.Equal(3, Designe(sans, 6));
        for (int pas = 11; pas <= 39; pas++) Assert.Null(Designe(sans, pas));
        Assert.Equal(0, Compte(avec, "bascules_de_la_ligne_de_r123"));
        Assert.Equal(0, CompteursDesCorrectionsDuDiagnostic.Causes.Sum(c => Compte(avec, "changements." + c.Cle)));
    }

    [Fact(DisplayName = "R161, test de sens 6 sur une scène où le désigné est battu (S105 avec R160 et R161) : chaque changement de désigné porte une des causes de la règle ((c), dépassé, R123, nettement mieux placé) ; aucune des causes d'avant (rang perdu, cas (e), devancé de peu, R119) ; sans R161, la même scène change de désigné pour « rang perdu »")]
    public void R161_ChaqueChangementPorteUneCauseDeLaRegle()
    {
        Partie sans = Jouer("s105");
        Assert.True(Compte(sans, "changements.rang_perdu") > 0);
        Partie avec = Jouer("s105", changer: o => o["regles_allumees"]!.AsArray().Add("sortie_gardee"));
        foreach (string cause in new[] { "r119", "rang_perdu", "cas_e", "devance_de_peu", "autre" }) Assert.Equal(0, Compte(avec, "changements." + cause));
        Assert.Equal(1, Compte(avec, "sortie_gardee"));
        // De sa désignation (pas 32) à l'entrée de B9 dans la surface (pas 48), A3 garde la sortie : aucun échange avec A4.
        for (long pas = 32; pas <= 48; pas++) Assert.Equal(3, Designe(avec, pas));
        // Sans R161, sur la même scène, la sortie passe de A3 à A4 puis revient à A3 (rang 3 relu à chaque période).
        Assert.Contains(4, Enumerable.Range(32, 17).Select(pas => Designe(sans, pas)));
    }

    // ================================================================== R162 : S107

    [Fact(DisplayName = "S107 (R162) : tir exact au coin bas droit à 23 m/s (Δ = 2,9403 m, t_g = 0,6204 s), lecture imposée : « bon » : C = 3,566 m, arrêté, la ligne « tir » porte « lecture » : « bon » ; « mauvais » : C = 1,947 m, but, « lecture » : « mauvais » ; « sans-regle » : C = 2,606 m, but, aucun champ « lecture » ; q = 0,71 à anticipation 50 ; test de sens 7 : le bon côté ne couvre jamais moins que sans la règle, le mauvais jamais plus ; au nœud central la chance exacte vaut 1 − q")]
    public void S107_LeGardienPartAvantLaFrappe()
    {
        Partie bon = Jouer("s107-bon"), mauvais = Jouer("s107-mauvais"), sans = Jouer("s107-sans-regle");
        Assert.True(Arret(bon) && !But(bon));
        Assert.Equal("bon", Champ(Tir(bon), "lecture"));
        Assert.True(But(mauvais));
        Assert.Equal("mauvais", Champ(Tir(mauvais), "lecture"));
        Assert.True(But(sans));
        Assert.Equal("", Champ(Tir(sans), "lecture"));
        // Une lecture imposée qui n'est ni « bon » ni « mauvais » est refusée à la lecture de la situation.
        Assert.ThrowsAny<Exception>(() => Jouer("s107-bon", changer: o => JoueurDe(o, "A", 10)["geste"]!["parametres"]!["lecture_du_gardien"] = "gauche"));

        ModeleDuTir m = Modele(bon.Entree.ReglagesMoteur, r162: true);
        GardienAuTir g = m.GardienAdverse(bon.Photos[1], "A")!;
        Proche(0.71, g.ChanceDeLecture, "q à anticipation 50", 0.0005);
        Proche(3.566, m.CouvertureLue(g, 0.6204, true), "C, bon côté", 0.002);
        Proche(1.947, m.CouvertureLue(g, 0.6204, false), "C, mauvais côté", 0.002);
        Proche(2.606, m.Couverture(g, 0.6204), "C sans la règle", 0.002);
        for (double t = 0.0; t <= 2.0; t += 0.01)
        {
            Assert.True(m.CouvertureLue(g, t, true) >= m.Couverture(g, t) - 1e-12, $"bon côté, t = {t}");
            Assert.True(m.CouvertureLue(g, t, false) <= m.Couverture(g, t) + 1e-12, $"mauvais côté, t = {t}");
            Assert.True(m.CouvertureLue(g, t, false) >= g.PorteeSansBouger - 1e-12, $"mauvais côté, t = {t} : jamais moins que r0");
        }
        Proche(0.66, m.ChanceDeLecture(0.0), "q lent", 1e-9);
        Proche(0.76, m.ChanceDeLecture(1.0), "q vif", 1e-9);
    }

    [Fact(DisplayName = "R162, test de sens 9, le test exact de la fonction unique avec la lecture (S107, coin bas droit à 23 m/s) : pour chacun des 196 nœuds (z1 ; z2) de la grille et chacune des deux lectures, la Physique, avec ces tirages et cette lecture imposés, donne l'issue que la somme exacte a comptée (but ou non), aucun écart ; la somme q × buts(bon) + (1 − q) × buts(mauvais) est la somme exacte du modèle")]
    public void R162_TestExact_196NoeudsDeuxLectures()
    {
        Partie reference = Jouer("s107-bon");
        PhotoDeLInstant photo = reference.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = Modele(reference.Entree.ReglagesMoteur, r162: true);
        double coin = -m.LargeurVisee(8);
        DispersionDuTir d = m.Dispersion(a10, 23.0, m.PiedDuTir(photo, a10, coin), m.FacteurDErreur(photo, a10, "tir"));
        GardienAuTir gardien = m.GardienAdverse(photo, "A")!;
        double q = gardien.ChanceDeLecture, somme = 0.0;
        var ecarts = new List<string>();
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "situations", "s107-bon.json");
        string modeleDeScene = File.ReadAllText(chemin);
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 14; k++)
                foreach (bool bonCote in new[] { true, false })
                {
                    double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                    JsonObject o = JsonNode.Parse(modeleDeScene)!.AsObject();
                    JsonObject geste = JoueurDe(o, "A", 10)["geste"]!.AsObject();
                    geste["parametres"]!["vise_but"] = Nombres(coin, 0.0);
                    geste["parametres"]!["lecture_du_gardien"] = bonCote ? "bon" : "mauvais";
                    geste["erreur"] = "imposee";
                    geste["tirages"] = Nombres(z1, z2);
                    File.WriteAllText(chemin, o.ToJsonString());
                    var donnees = new DonneesDuJeu(racine);
                    var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
                    bool but = JournalDuMatch.Jouer(moteur, CommandeSituation.Entree(donnees, moteur, donnees.LireSituation("s107-bon"), 1))
                        .Select(l => l.Ligne).OfType<Evenement>().Any(e => e.Genre == "but");
                    TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, coin, 0.0, 23.0, d, z1, z2);
                    bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t, bonCote);
                    if (compte != but) ecarts.Add($"({z1} ; {z2}), {(bonCote ? "bon" : "mauvais")} côté : compté {compte}, Physique {but}");
                    if (but) somme += (double)ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k] * (bonCote ? q : 1.0 - q);
                }
        Assert.Empty(ecarts);
        double exacte = (double)m.SommeDeLaChance(photo, a10, coin, 0.0, 23.0, estimee: false) / m.UniteDesSommes;
        Proche(somme / ModeleDuTir.Unite, exacte, "somme exacte", 1e-4);
    }

    // ================================================================== R163 : S108

    [Theory(DisplayName = "S108 (R163) : la cible « tenir » du gardien A1, où il se pose, selon la place du ballon : (16 ; 0) → (5,5 ; 0), la borne ; (11 ; 0) → (5,26 ; 0) ; (8 ; 0) → (3,83 ; 0) ; (4 ; 0) → (2 ; 0), le plancher ; (15 ; 15) → (3,93 ; 3,66) ; (45 ; 0) → (8,34 ; 0), celle de R137")]
    [InlineData("s108", 5.5, 0.0)]
    [InlineData("s108-11", 5.26, 0.0)]
    [InlineData("s108-8", 3.83, 0.0)]
    [InlineData("s108-4", 2.0, 0.0)]
    [InlineData("s108-cote", 3.93, 3.66)]
    [InlineData("s108-loin", 8.34, 0.0)]
    public void S108_LeGardienFermeLAngle(string situation, double u, double v)
    {
        Partie p = Jouer(situation);
        Proche(u, UV(p.Au(39), "A", 1).U, situation + " (u)");
        Proche(v, UV(p.Au(39), "A", 1).V, situation + " (v)");
    }

    [Fact(DisplayName = "S108 « il-avance » (R163, l'autre bouge) et test de sens 8 : B9 avance de (16 ; 0) à (5 ; 0) ; le gardien tient à 5,5 m tant que B9 est à 11,5 m ou plus, puis recule ; quand B9 est à 3 m de lui, il ferme (motif « fermeture_gardien ») ; pour toute place du ballon, l'avancée est entre « gardien.avancee_tir » et max(« gardien.avancee_max_tir » ; a de R137), la largeur de la cible ne dépasse pas 3,66 m ; ballon sur la ligne de but ou derrière : a de R137 ; sans R157, la cible est celle d'avant")]
    public void S108_IlAvance_EtBornes()
    {
        Partie p = Jouer("s108-il-avance");
        for (int pas = 1; pas <= 10; pas++)
        {
            Assert.True(UV(p.Au(pas), "B", 9).U >= 11.5 - 0.011);
            Proche(5.5, UV(p.Au(pas), "A", 1).U, $"pas {pas} : le gardien tient à 5,5 m");
        }
        for (int pas = 12; pas <= 18; pas++)
            Assert.True(UV(p.Au(pas), "A", 1).U < UV(p.Au(pas - 1), "A", 1).U, $"pas {pas} : il recule");
        long ferme = p.Trames.First(t => t.Pas >= 1 && Motif(t, "A", 1) == ModeleDuTir.MotifFermetureDuGardien).Pas;
        Assert.InRange(UV(p.Au(ferme), "B", 9).U - UV(p.Au(ferme), "A", 1).U, 2.0, 3.6);
        Assert.Equal("gardien", Motif(p.Au(ferme - 2), "A", 1));

        ReglagesDuMoteur r = p.Entree.ReglagesMoteur;
        var equipes = new[] { new EquipeDeDecision("A", p.Entree.Equipes.A.Tactique), new EquipeDeDecision("B", p.Entree.Equipes.B.Tactique) };
        DecisionDesJoueurs Decision(bool r157, bool r163) => new(new LecteurDeReglages(r), 105.0, 68.0, equipes, Array.Empty<PosteImpose>())
        {
            TirEtGardien = new InterrupteursDuTirEtDuGardien(GardienSurLaBissectrice: true, GardienQuiMonte: true),
            DefenseCollective = new InterrupteursDeLaDefenseCollective(GardienEntreSesPoteaux: r157),
            CorrectionsDuDiagnostic = new InterrupteursDesCorrectionsDuDiagnostic(GardienQuiFermeLAngle: r163),
        };
        DecisionDesJoueurs avec = Decision(true, true), r157Seule = Decision(true, false), sansR157 = Decision(false, true), r136 = Decision(false, false);
        const double rp = 1.91;
        for (double profondeur = -2.0; profondeur <= 60.0; profondeur += 1.0)
            for (double y = -30.0; y <= 30.0; y += 2.5)
            {
                (double cp, double cy) = avec.CibleSurLaBissectrice(profondeur, y, rp);
                double d = Math.Sqrt(profondeur * profondeur + y * y), plafond = Math.Max(5.5, avec.AvanceeDuGardien(d));
                Assert.True(Math.Abs(cy) <= 3.66 + 1e-9, $"ballon ({profondeur} ; {y}) : cible large de {cy}");
                Assert.True(cp <= plafond + 1e-9 && cp >= -1e-9, $"ballon ({profondeur} ; {y}) : cible à {cp} de la ligne");
                if (profondeur <= 0.0) Assert.Equal(r157Seule.CibleSurLaBissectrice(profondeur, y, rp), (cp, cy));
                Assert.Equal(r136.CibleSurLaBissectrice(profondeur, y), sansR157.CibleSurLaBissectrice(profondeur, y, rp));
            }
        Proche(5.5, avec.CibleSurLaBissectrice(16.0, 0.0, rp).Profondeur, "(16 ; 0)", 1e-9);
        Proche(5.26, avec.CibleSurLaBissectrice(11.0, 0.0, rp).Profondeur, "(11 ; 0)", 0.005);
        Assert.Equal((2.0, 0.0), r157Seule.CibleSurLaBissectrice(16.0, 0.0, rp));
    }

    // ================================================================== D1 : S109

    [Fact(DisplayName = "S109 (D1) : les gardiens du scénario différencié ont leurs réflexes dans leur fichier : 40 pour « equipe-forte » (réaction 0,1084 s, plongeon 3,4 m/s), 80 pour « equipe-faible » (0,0728 s, 3,8 m/s) ; le même tir exact à 21 m/s dans le coin bas est arrêté par le gardien de « equipe-faible » et marque contre celui de « equipe-forte » ; l'en-tête du journal ne compte plus « reflexes » parmi les attributs lus par défaut dans ce scénario, et le compte toujours pour les équipes d'essai (S83), dont les fichiers n'ont pas changé")]
    public void S109_D1_LesReflexesDesGardiens()
    {
        Partie faible = Jouer("s109"), fort = Jouer("s109-gardien-fort");
        Assert.True(Arret(faible) && !But(faible), "le gardien de equipe-faible (réflexes 80) arrête");
        Assert.True(But(fort), "le gardien de equipe-forte (réflexes 40) est battu");
        ModeleDuTir m = Modele(faible.Entree.ReglagesMoteur);
        GardienAuTir g80 = m.GardienAdverse(faible.Photos[1], "A")!, g40 = m.GardienAdverse(fort.Photos[1], "A")!;
        Proche(0.0728, g80.Reaction, "réaction du gardien de equipe-faible", 0.00005);
        Proche(3.8, g80.VitesseDePlongeon, "plongeon du gardien de equipe-faible", 0.0005);
        Proche(0.1084, g40.Reaction, "réaction du gardien de equipe-forte", 0.00005);
        Proche(3.4, g40.VitesseDePlongeon, "plongeon du gardien de equipe-forte", 0.0005);
        string ParDefaut(Partie p) => string.Join(",", p.Entete.ChampsAjoutes.Where(c => c.Nom == "attributs_par_defaut").Select(c => c.Valeur.EnJson()));
        Assert.DoesNotContain("reflexes", ParDefaut(faible));
        Assert.Contains("reflexes", ParDefaut(Jouer("s83")));
        foreach ((string equipe, int reflexes) in new[] { ("equipe-forte", 40), ("equipe-faible", 80) })
        {
            JsonObject o = JsonNode.Parse(File.ReadAllText(Depot.Chemin("donnees", "equipes", equipe + ".json")))!.AsObject();
            JsonObject gardien = o["joueurs"]!.AsArray().Select(x => x!.AsObject()).Single(j => (bool)j["gardien"]!);
            Assert.Equal(reflexes, (int)gardien["reflexes"]!);
        }
        foreach (string equipe in new[] { "equipe-a", "equipe-b" })
            Assert.DoesNotContain("\"reflexes\"", File.ReadAllText(Depot.Chemin("donnees", "equipes", equipe + ".json")));
    }

    // ================================================================== le miroir

    private static void Miroir(JsonObject o)
    {
        static string Autre(JsonNode? e) => (string)e! == "A" ? "B" : "A";
        static JsonArray Tourne(JsonArray a) => new(105.0 - (double)a[0]!, -(double)a[1]!);
        static JsonArray Oppose(JsonArray a) => new(-(double)a[0]!, -(double)a[1]!);
        foreach (JsonObject j in o["joueurs"]!.AsArray().Select(x => x!.AsObject()))
        {
            j["equipe"] = Autre(j["equipe"]);
            foreach (string cle in new[] { "position", "poste" })
                if (j[cle] is JsonArray a) j[cle] = Tourne(a);
            if (j["vitesse"] is JsonArray v) j["vitesse"] = Oppose(v);
        }
        o["possession"] = Autre(o["possession"]);
        o["ballon"]!["porteur"]!["equipe"] = Autre(o["ballon"]!["porteur"]!["equipe"]);
        if (o["lignes_defensives"] is JsonObject lignes)
            o["lignes_defensives"] = new JsonObject(lignes.Select(l => KeyValuePair.Create(Autre(l.Key), l.Value?.DeepClone())));
        foreach (JsonObject d in o["deplacements"]!.AsArray().Select(x => x!.AsObject()))
        {
            d["qui"]!["equipe"] = Autre(d["qui"]!["equipe"]);
            d["depart"] = Tourne(d["depart"]!.AsArray());
            d["arrivee"] = Tourne(d["arrivee"]!.AsArray());
        }
        (JsonNode a, JsonNode b) tactiques = (o["equipes"]!["A"]!["tactique"]!.DeepClone(), o["equipes"]!["B"]!["tactique"]!.DeepClone());
        o["equipes"]!["A"]!["tactique"] = tactiques.b;
        o["equipes"]!["B"]!["tactique"] = tactiques.a;
        o["affichage"]!["pastille"]!["equipe"] = Autre(o["affichage"]!["pastille"]!["equipe"]);
    }

    [Theory(DisplayName = "R158 à R163, test de sens 10 (le miroir) : la scène jouée par l'autre équipe (positions tournées d'un demi-tour) donne à chaque pas les mêmes places, au centimètre, et les mêmes motifs, jusqu'au premier duel (son issue se tire au sort) ; deux fois la même scène : la même empreinte")]
    [InlineData("s105")]
    [InlineData("s105-aile")]
    [InlineData("s106")]
    [InlineData("s106-il-file")]
    [InlineData("s106-ligne")]
    [InlineData("s108-cote")]
    [InlineData("s108-il-avance")]
    public void Miroir_LesDeuxEquipesFontLesMemesChoix(string situation)
    {
        Partie p = Jouer(situation), m = Jouer(situation, changer: Miroir);
        Assert.Equal(p.Empreinte, Jouer(situation).Empreinte);
        long premierDuel = p.Faits.Where(e => e.Genre == "duel").Select(d => d.Pas).DefaultIfEmpty(long.MaxValue).Min();
        foreach (Trame t in p.Trames.Where(t => t.Pas < premierDuel))
        {
            Trame tm = m.Au(t.Pas);
            foreach ((string equipe, IReadOnlyList<JoueurDeTrame> joueurs) in new[] { ("A", t.JoueursA), ("B", t.JoueursB) })
                foreach (JoueurDeTrame j in joueurs)
                {
                    JoueurDeTrame jm = J(tm, equipe == "A" ? "B" : "A", j.Numero);
                    Assert.True(Math.Abs(j.Position.X + jm.Position.X) <= 1 && Math.Abs(j.Position.Y + jm.Position.Y) <= 1,
                        $"{situation}, pas {t.Pas}, {equipe}{j.Numero} : ({j.Position.X} ; {j.Position.Y}) contre ({jm.Position.X} ; {jm.Position.Y}) en miroir");
                    if (t.Pas >= 1) Assert.Equal(Motif(t, equipe, j.Numero), Motif(tm, equipe == "A" ? "B" : "A", j.Numero));
                }
        }
    }

    // ================================================================== commandes et empreintes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly Lazy<string> RacineCourte = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 600");
        return racine;
    });

    private static readonly string[] Chantiers = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective" };

    private static string Empreinte(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "R158 à R163, test de sens 1 : lot éteint, la graine 42 jouée avec les chantiers 1 à 4 garde son empreinte d'avant le lot, c76d.2df9.9e10 (les empreintes du jeu, graines 42 et 18, sont gardées par les tests de non-régression des empreintes)")]
    public void ToutEteint_EmpreinteDesChantiers1A4()
    {
        Resultat r = Lancer(Depot.CopieDesDonnees(), new[] { "match", "--graine", "42" }.Concat(Chantiers).ToArray());
        Assert.Equal(0, r.Code);
        Assert.Equal("c76d.2df9.9e10", Empreinte(r));
        Assert.Contains("lot éteint (par défaut), mêmes mesures", r.Sortie);
    }

    [Fact(DisplayName = "Corrections du diagnostic, commandes : « match --avec-corrections-du-diagnostic » sans les options des chantiers 1 à 4 est refusée en clair, avec la commande entière à écrire, et de même s'il en manque une seule ; avec les quatre, le match dit que les corrections sont allumées (R158, R159, R160, R162, R163 : sans R161, sortie du groupe parce qu'elle ne tient pas son critère), change d'empreinte et affiche le bloc des compteurs, « R161 éteinte » ; « rejouer » accepte l'option et retrouve la même empreinte ; « lot --differencie » l'accepte aussi, la refuse sans les chantiers et hors du lot différencié, et écrit dans un autre dossier ; deux fois le même match allumé : la même empreinte. R161 a son option, « --avec-sortie-gardee » : refusée sans « --avec-corrections-du-diagnostic » par « match », « rejouer » et « lot --differencie », avec la raison (critère non tenu, règle à récrire) et la commande entière ; acceptée avec elle, elle allume R161 seule en plus (les six règles au bloc, chaque changement de désigné porte une cause de R161), change encore l'empreinte, se rejoue à l'identique et écrit son lot dans un dossier à part")]
    public void Commandes()
    {
        string racine = RacineCourte.Value;
        const string option = "--avec-corrections-du-diagnostic";
        Assert.Equal(option, CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic);
        Assert.Equal(Chantiers, CommandeMatch.ChantiersExigesParLesCorrections);
        string entiere = string.Join(" ", Chantiers) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5", Chantiers[0], Chantiers[1], Chantiers[3], option } })
        {
            Resultat seule = Lancer(racine, commande);
            Assert.NotEqual(0, seule.Code);
            Assert.Contains("Commande entière à écrire : ./simu", seule.Sortie + seule.Erreurs);
            Assert.Contains(entiere, seule.Sortie + seule.Erreurs);
            Assert.Contains("Il manque : ", seule.Sortie + seule.Erreurs);
        }
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Chantiers).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Chantiers).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal(0, avec.Code);
        const string allumees = "Corrections du diagnostic (R158, R159, R160, R162, R163 ; R161 à part, option --avec-sortie-gardee) allumées";
        Assert.Contains(allumees, avec.Sortie);
        Assert.DoesNotContain(allumees, sans.Sortie);
        // R161 n'est plus dans le groupe : l'option du lot ne l'allume pas, et le bloc le dit.
        Assert.Contains("Règles allumées : R158, R159, R160, R162, R163.", avec.Sortie);
        Assert.DoesNotContain("Sortie gardée (R161) allumée", avec.Sortie);
        Assert.Contains("Pour allumer le lot : " + entiere, sans.Sortie);
        Assert.Contains("(a) Changements du désigné en place sur le même porteur, par cause", sans.Sortie);
        static string Causes(Resultat r) => r.Sortie.Split('\n').Single(l => l.Contains("(a) Changements du désigné en place sur le même porteur"));
        Assert.Contains("R161 éteinte", Causes(avec));
        Assert.Contains("R161 éteinte", Causes(sans));
        Assert.NotEqual("", Empreinte(avec));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));
        Assert.Equal(Empreinte(avec), Empreinte(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Chantiers).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(Empreinte(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Chantiers).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("règles du lot allumées", lot.Sortie);
        Assert.Contains("-corrections-du-diagnostic-graines-1-a-1", lot.Sortie);
        Assert.DoesNotContain("-sortie-gardee", lot.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));
        Assert.Contains("R161 éteinte", lot.Sortie);
        Assert.NotEqual(LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true),
            LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecCorrectionsDuDiagnostic: true));

        // ---- R161, la sortie gardée : son option à part, refusée sans les corrections du diagnostic.
        const string gardee = "--avec-sortie-gardee";
        Assert.Equal(gardee, CommandeMatch.DrapeauAvecSortieGardee);
        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", gardee }, new[] { "rejouer", "--graine", "5", gardee },
            new[] { "lot", "--matchs", "1", "--differencie", gardee }, new[] { "match", "--graine", "5" }.Concat(Chantiers).Append(gardee).ToArray(),
            new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Chantiers).Append(gardee).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {gardee} exige aussi {option}", dit);
            Assert.Contains("critère de la spécification non tenu", dit);
            Assert.Contains("un désigné dépassé est remplacé par un autre dépassé", dit);
            Assert.Contains("règle à récrire", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere + " " + gardee, dit);
        }
        Resultat lotOrdinaireGardee = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Chantiers).Append(option).Append(gardee).ToArray());
        Assert.NotEqual(0, lotOrdinaireGardee.Code);
        Assert.Contains("--differencie", lotOrdinaireGardee.Sortie + lotOrdinaireGardee.Erreurs);

        Resultat avecR161 = Lancer(racine, match.Append(option).Append(gardee).ToArray());
        Assert.Equal(0, avecR161.Code);
        Assert.Contains(allumees, avecR161.Sortie);
        Assert.Contains("Sortie gardée (R161) allumée par l'option --avec-sortie-gardee", avecR161.Sortie);
        Assert.Contains("critère de la spécification non tenu", avecR161.Sortie);
        Assert.Contains("Règles allumées : R158, R159, R160, R161, R162, R163.", avecR161.Sortie);
        string causes = Causes(avecR161);
        Assert.Contains("R161 allumée", causes);
        foreach (string cause in new[] { "rang perdu", "cas (e)", "devancé de moins", "R119", "autre :" }) Assert.DoesNotContain(cause, causes);
        // Un interrupteur n'éteint que sa règle : avec et sans R161, ce n'est pas le même match ; et le même match deux fois, si.
        Assert.NotEqual("", Empreinte(avecR161));
        Assert.NotEqual(Empreinte(avec), Empreinte(avecR161));
        Assert.NotEqual(Empreinte(sans), Empreinte(avecR161));
        Assert.Equal(Empreinte(avecR161), Empreinte(Lancer(racine, match.Append(option).Append(gardee).ToArray())));

        Resultat rejoueR161 = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Chantiers).Append(option).Append(gardee).ToArray());
        Assert.Equal(0, rejoueR161.Code);
        Assert.Contains(Empreinte(avecR161), rejoueR161.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoueR161.Sortie);
        Assert.Contains("Sortie gardée (R161) allumée", rejoueR161.Sortie);
        // Le journal de la graine 5 est maintenant celui du match avec R161 : le rejeu sans elle le voit différent (ce n'est pas la même règle).
        Resultat rejoueSansR161 = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Chantiers).Append(option).ToArray());
        Assert.Contains("Identique au journal enregistré : NON", rejoueSansR161.Sortie);
        Assert.Contains(gardee, rejoueSansR161.Sortie);

        Resultat lotR161 = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Chantiers).Append(option).Append(gardee).ToArray());
        Assert.Equal(0, lotR161.Code);
        Assert.Contains("Sortie gardée (R161) allumée", lotR161.Sortie);
        Assert.Contains("R161 allumée", lotR161.Sortie);
        Assert.Contains("-corrections-du-diagnostic-sortie-gardee-graines-1-a-1", lotR161.Sortie);
        Assert.NotEqual(LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecCorrectionsDuDiagnostic: true),
            LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecCorrectionsDuDiagnostic: true, avecSortieGardee: true));
    }
}

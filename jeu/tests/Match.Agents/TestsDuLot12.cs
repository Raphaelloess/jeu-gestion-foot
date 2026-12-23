using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Lot;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Decision;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Agents;

/// <summary>
/// Lot 12 « gardien, visée, soutien » du 2026-12-22 (R186 en jeu le gardien réagit au ballon, R187 le tireur vise un tiers
/// du but, R188 suivre l'action, R189 arriver de la deuxième ligne, R190 se montrer entre les lignes, R191 décrocher ou
/// prendre la profondeur, R192 rentrer ou s'écarter ; spécification specs/moteur-de-match/12-lot-gardien-soutien-visee.md).
/// Les scènes S132 à S139, les tests de sens de sa section 7, les interrupteurs, les compteurs et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux que le moteur donne sur les scènes, comparés à ceux de la spécification quand elle en
/// écrit. Scènes ajustées (positions ou pas du geste, jamais une valeur), chacune dite dans sa description : S133 (le tir
/// part au pas 2, pour que le gardien soit déjà en « fermeture_gardien » sur la photo de la frappe), S134 (deux défenseurs
/// devant A10 pour qu'il tire de lui-même ; « s134-impose » garde les positions de la spécification, tir forcé), S136
/// « il-le-suit » (B2 un peu plus près de l'axe, pour qu'un autre point s'ouvre).
/// Aucun test sur un nombre de buts, de tirs ou de passes d'un match : des signaux, jamais des cibles. Les empreintes
/// « allumé » ne sont pas écrites ici.
///
/// Positions : repère de A, qui attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDuLot12
{
    private const string R186 = "gardien_qui_reagit", R187 = "visee_par_zone", R188 = "soutien", R189 = "arrivee_deuxieme_ligne",
        R190 = "entre_les_lignes", R191 = "decrochage_ou_profondeur", R192 = "interieur_ou_largeur";

    private static readonly string[] Sept = { R186, R187, R188, R189, R190, R191, R192 };

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, List<DecisionNotee> Decisions,
        SortedDictionary<long, PhotoDeLInstant> Photos, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement Tir => Faits.Single(e => e.Genre == "tir");
        public bool But => Faits.Any(e => e.Genre == "but");
        public Evenement? Arret => Faits.SingleOrDefault(e => e.Genre == "arret");
        public DecisionDesJoueurs Decision => Moteur.DecisionDuDernierMatch!;
        public DecisionNotee Premiere => Decisions.OrderBy(d => d.Pas).First();
        public long Compte(string cle) => Moteur.CompteursDuLot12!.EnEntiers().Single(x => x.Cle == cle).Valeur;
    }

    private static Partie Jouer(string situation, Action<JsonObject>? changer = null, long graine = 1, string? racine = null)
    {
        racine ??= Depot.Racine;
        if (changer != null)
        {
            if (racine == Depot.Racine) racine = Depot.CopieDesDonnees();
            string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            changer(o);
            File.WriteAllText(chemin, o.ToJsonString());
        }
        var donnees = new DonneesDuJeu(racine);
        var decisions = new List<DecisionNotee>();
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; }) { NotesDuPorteur = decisions.Add };
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation(situation), graine);
        return new Partie(entree, JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).ToList(), decisions, photos, m);
    }

    private static void Allumer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (!allumees.Any(r => (string)r! == regle)) allumees.Add(regle);
    }

    private static void Retirer(JsonObject situation, params string[] regles)
    {
        JsonArray allumees = situation["regles_allumees"]!.AsArray();
        foreach (string regle in regles)
            if (allumees.FirstOrDefault(r => (string)r! == regle) is JsonNode n) allumees.Remove(n);
    }

    private static JsonObject JoueurDuFichier(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(j => j!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    /// <summary>Dans une copie des données : le curseur d'un emplacement de la tactique, mis à ce cran dans ces rôles.</summary>
    private static void MettreLeCran(string racine, string tactique, int emplacement, string curseur, int cran, params string[] roles)
    {
        string chemin = Path.Combine(racine, "donnees", "tactiques", tactique + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        JsonObject place = o["reglages"]!["roles"]![emplacement.ToString(Invariant)]!.AsObject();
        foreach (string role in roles)
        {
            Assert.True(place[role]!.AsObject().ContainsKey(curseur), $"curseur « {curseur} » absent du rôle « {role} »");
            place[role]![curseur] = cran;
        }
        File.WriteAllText(chemin, o.ToJsonString());
    }

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.00051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu.ToString(Invariant)}, obtenu {obtenu.ToString(Invariant)}");

    private static JoueurVu Vu(PhotoDeLInstant photo, string equipe, int numero) => photo.Joueurs.Single(j => j.Equipe == equipe && j.Numero == numero);

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static string Motif(JoueurDeTrame j) => j.ChampsAjoutes[0].Valeur.EnJson().Trim('"');

    private static string Motif(Trame t, string equipe, int numero) => Motif(J(t, equipe, numero));

    private static int[] QuiA(Trame t, string motif) => t.JoueursA.Where(j => Motif(j) == motif).Select(j => j.Numero).OrderBy(n => n).ToArray();

    private static (double Y, double H) Vise(Evenement tir)
    {
        string[] v = Champ(tir, "vise_but").Trim('[', ']').Split(',');
        return (double.Parse(v[0], Invariant), double.Parse(v[1], Invariant));
    }

    // ================================================================== interrupteurs

    [Fact(DisplayName = "Lot 12, interrupteurs : R186 à R192 sont éteintes par défaut dans le jeu ; AvecLot12 allume les sept règles et aucune règle d'un autre chantier ; chacune a son interrupteur (en éteindre une éteint le groupe, pas les autres) ; une situation les allume par « regles_allumees », mêmes noms dans Données et dans le moteur, les sept d'avant ceux des lots 13 et 14 dans la liste, sans doublon ; le paramètre « point_de_zone » d'un tir forcé a le même nom dans Données et dans le moteur ; les compteurs ont des clés distinctes, la règle allumée en tête, et le même préfixe « lot_12. » dans le moteur et dans le rendu du lot ; R88 : chaque règle de soutien dit le curseur qu'elle lit, et « entree_surface » et « entre_les_lignes » ne sont lus qu'en attaque placée")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        bool[] Lus() => new[] { moteur.AvecGardienQuiReagit, moteur.AvecViseeParZone, moteur.AvecSoutien, moteur.AvecArriveeDeLaDeuxiemeLigne,
            moteur.AvecEntreLesLignes, moteur.AvecDecrochageOuProfondeur, moteur.AvecInterieurOuLargeur };
        Assert.All(Lus(), Assert.False);
        Assert.False(moteur.AvecLot12);
        moteur.AvecLot12 = true;
        Assert.True(moteur.AvecLot12);
        Assert.All(Lus(), Assert.True);
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse || moteur.AvecFermetureDesLignes
            || moteur.AvecSortirOuTenir || moteur.AvecCorrectionsDuDiagnostic || moteur.AvecSortieGardee || moteur.AvecValeurDeLaPossession || moteur.AvecContactsEtDuels
            || moteur.AvecJeuOuvert);
        moteur.AvecEntreLesLignes = false;
        Assert.False(moteur.AvecLot12);
        Assert.Equal(new[] { true, true, true, true, false, true, true }, Lus());
        moteur.AvecLot12 = false;
        Assert.All(Lus(), Assert.False);
        moteur.AvecViseeParZone = true;
        Assert.Equal(1, Lus().Count(x => x));
        Assert.False(moteur.AvecLot12);

        Assert.Equal(Sept, MoteurAgents.ReglesDuLot12);
        Assert.Equal(Sept, new[] { MoteurAgents.RegleGardienQuiReagit, MoteurAgents.RegleViseeParZone, MoteurAgents.RegleSoutien, MoteurAgents.RegleArriveeDeLaDeuxiemeLigne,
            MoteurAgents.RegleEntreLesLignes, MoteurAgents.RegleDecrochageOuProfondeur, MoteurAgents.RegleInterieurOuLargeur });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(Sept, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(18).TakeLast(7));
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer.Count, MoteurAgents.ReglesQuOnPeutAllumer.Distinct().Count());
        Assert.Equal(ListeDActions.ParametrePointDeZone, LectureDesSituations.ParametrePointDeZone);
        Assert.Equal("point_de_zone", ListeDActions.ParametrePointDeZone);
        Assert.Equal((0, 2, 1), (LectureDesSituations.PointDeZoneMin, LectureDesSituations.PointDeZoneMax, ListeDActions.PointDeZoneParDefaut));

        Assert.False(InterrupteursDuLot12.Eteints.UneRegleAllumee);
        Assert.True(InterrupteursDuLot12.Allumes.UneRegleAllumee);
        Assert.Equal(new[] { "R186", "R187", "R188", "R189", "R190", "R191", "R192" }, InterrupteursDuLot12.Eteints.Liste().Select(x => x.Nom));
        Assert.Equal(7, InterrupteursDuLot12.Allumes.Liste().Count(x => x.Allumee));
        Assert.Equal("R186, R190", new InterrupteursDuLot12(GardienQuiReagit: true, EntreLesLignes: true).Noms());
        Assert.Equal(new[] { "appel.course_max" }, InterrupteursDuLot12.ReglagesLus);
        Assert.Equal(CompteursDuLot12.Prefixe, RenduDuLotDifferencie.PrefixeDuLot12);
        Assert.Equal("lot_12.", CompteursDuLot12.Prefixe);
        var cles = new CompteursDuLot12 { Regles = InterrupteursDuLot12.Allumes }.EnEntiers().Select(x => x.Cle).ToArray();
        Assert.Equal(cles.Length, cles.Distinct().Count());
        Assert.Equal("regles_allumees", cles[0]);
        Assert.Equal(Enumerable.Range(186, 7).Select(n => "regle.r" + n), cles.Skip(1).Take(7));

        Assert.Empty(InterrupteursDuLot12.Eteints.CurseursLus());
        Assert.Empty(new InterrupteursDuLot12(GardienQuiReagit: true, ViseeParZone: true).CurseursLus());
        Assert.Equal(new[] { ("soutien", true), ("entree_surface", false), ("entre_les_lignes", false), ("decrochage_profondeur", true), ("interieur_largeur", true) },
            InterrupteursDuLot12.Allumes.CurseursLus());
        Assert.Equal(new[] { ("entree_surface", false) }, new InterrupteursDuLot12(ArriveeDeLaDeuxiemeLigne: true).CurseursLus());
    }

    [Fact(DisplayName = "Lot 12, R88 : en-tête du match. Lot éteint, les cinq curseurs « soutien », « entree_surface », « entre_les_lignes », « decrochage_profondeur » et « interieur_largeur » sont dits « non lus » dans les trois rôles ; lot allumé, ils ne le sont plus en relance ni en attaque placée, sauf « entree_surface » et « entre_les_lignes » en relance (R189 et R190 ne jouent qu'en attaque placée) ; en défense, ils restent tous « non lus »")]
    public void R88_LesCurseursLusQuittentLaListeDesNonLus()
    {
        string[] cinq = { "soutien", "entree_surface", "entre_les_lignes", "decrochage_profondeur", "interieur_largeur" };
        string[] NonLus(bool allume)
        {
            PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", "base");
            var moteur = (MoteurAgents)preparation.Moteur;
            moteur.AvecLot12 = allume;
            var enTete = (Entete)JournalDuMatch.Jouer(moteur, preparation.Entree(42, false)).Select(l => l.Ligne).First();
            return enTete.ReglagesTactiquesNonLus.ToArray();
        }
        string[] eteint = NonLus(false), allume = NonLus(true);
        foreach (string curseur in cinq)
            foreach (string role in new[] { "relance", "attaque_placee", "defense" })
            {
                string nom = $"roles.{role}.{curseur}";
                Assert.Contains(nom, eteint);
                bool resteNonLu = role == "defense" || role == "relance" && curseur is "entree_surface" or "entre_les_lignes" && role == "relance";
                Assert.True(allume.Contains(nom) == resteNonLu, $"lot allumé, « {nom} » : non lu = {allume.Contains(nom)}, attendu {resteNonLu}");
            }
        Assert.Equal(eteint.Except(allume).OrderBy(x => x, StringComparer.Ordinal),
            new[] { "roles.relance.soutien", "roles.attaque_placee.soutien", "roles.attaque_placee.entree_surface", "roles.attaque_placee.entre_les_lignes",
                "roles.relance.decrochage_profondeur", "roles.attaque_placee.decrochage_profondeur", "roles.relance.interieur_largeur", "roles.attaque_placee.interieur_largeur" }
                .OrderBy(x => x, StringComparer.Ordinal));
        Assert.Empty(allume.Except(eteint));
    }

    // ================================================================== R186 : en jeu, le gardien réagit au ballon (S132, S133)

    [Fact(DisplayName = "S132 (R186) « il voit partir le tir de loin » : A10 en (82 ; 0), à 23 m, tire vers (v = +3,16 ; h = 0) à 23 m/s sans erreur ; B1 en (99,5 ; 0). Allumée : le gardien attend la frappe, plonge et arrête (arrêt « capte » au pas 11), aucun champ « lecture » dans le journal, aucun tirage de lecture ; compteurs : 1 tir cadré jugé et 1 arrêt dans la bande 18 à 25 m, 0 sans le temps de réagir. « sans-regle » (R162, lecture imposée « mauvais ») : but, champ « lecture » à « mauvais »")]
    public void S132_R186_IlVoitPartirLeTirDeLoin()
    {
        Partie avec = Jouer("s132"), sans = Jouer("s132-sans-regle");
        Assert.False(avec.But);
        Assert.Equal(("capte", 11L, 1), (avec.Arret!.Issue, avec.Arret.Pas, avec.Arret.Joueur));
        Assert.Equal("cadre", avec.Tir.Issue);
        Assert.Equal("", Champ(avec.Tir, "lecture"));
        Assert.Equal((1L, 1L, 0L, 0L), (avec.Compte("cadres.18_25"), avec.Compte("arrets.18_25"), avec.Compte("buts.18_25"), avec.Compte("cadres_sans_reaction")));
        Assert.Equal((1L, 1L), (avec.Compte("regles_allumees"), avec.Compte("regle.r186")));

        Assert.True(sans.But);
        Assert.Null(sans.Arret);
        Assert.Equal("mauvais", Champ(sans.Tir, "lecture"));
        Assert.Equal((1L, 0L, 1L, 0L), (sans.Compte("cadres.18_25"), sans.Compte("arrets.18_25"), sans.Compte("buts.18_25"), sans.Compte("regle.r186")));

        // La spécification : t_g = 0,768 s, Δ = 2,46 m, C = 3,05 m allumée (arrêté) ; 2,39 m du mauvais côté (but).
        ModeleDuTir m = avec.Decision.ModeleDuTir;
        Assert.True(m.AvecGardienQuiReagit && !m.GardienQuiDevine && m.AvecGardienQuiAnticipe);
        GardienAuTir g = m.GardienAdverse(avec.Photos[1], "A")!;
        Proche(3.05, m.Couverture(g, 0.768), "C allumée", 0.006);
        Proche(2.39, m.CouvertureLue(g, 0.768, false), "C du mauvais côté", 0.006);
        Assert.False(sans.Decision.ModeleDuTir.AvecGardienQuiReagit);
        Assert.True(sans.Decision.ModeleDuTir.GardienQuiDevine);
    }

    [Fact(DisplayName = "S133 (R186) « à bout portant, il bloque » : A9 en (97,5 ; 0) tire au pas 2 à 23 m/s vers h = 0,407 ; B1, à 2 m, est en « fermeture_gardien » sur la photo de la frappe. Le ballon traverse son plan avant la fin de sa réaction : il n'arrête que ce qui touche son corps. v = +2,440 : arrêté (compteur « sans réaction » : 1 cadré, 1 arrêt) ; « exterieur », v = +3,253 : but (1 cadré sans réaction, 0 arrêt). « sans-regle » : le même journal que la scène allumée, au bit près (R162, 1 : le ballon vient sur le gardien, la lecture ne joue pas)")]
    public void S133_R186_ABoutPortantIlBloque()
    {
        Partie avec = Jouer("s133"), exterieur = Jouer("s133-exterieur"), sans = Jouer("s133-sans-regle");
        Assert.Equal(2L, avec.Tir.Pas);
        Assert.Equal("fermeture_gardien", Motif(avec.Au(1), "B", 1));
        Assert.False(avec.But);
        Assert.Equal("capte", avec.Arret!.Issue);
        Assert.Equal((1L, 1L), (avec.Compte("cadres_sans_reaction"), avec.Compte("arrets_sans_reaction")));
        Assert.True(exterieur.But);
        Assert.Equal((1L, 0L), (exterieur.Compte("cadres_sans_reaction"), exterieur.Compte("arrets_sans_reaction")));
        Assert.Equal((-2.44, 0.41), Vise(avec.Tir));
        Assert.Equal((-3.25, 0.41), Vise(exterieur.Tir));
        Assert.Equal(avec.Empreinte, sans.Empreinte);
        Assert.Equal("", Champ(sans.Tir, "lecture"));
    }

    [Fact(DisplayName = "R186, test de sens 3 : à tir égal, le gardien qui réagit ne couvre jamais moins que celui de R162 parti du mauvais côté, jamais plus que celui parti du bon côté (de 0 à 2 s, par centième, gardien de S132) ; R186 allumée, la part d'arrêt que le tireur estime ne dépend plus de R162 (la même que R162 éteinte, au bit près, sur les trois points de la zone choisie de S134)")]
    public void R186_EntreLeMauvaisEtLeBonCote()
    {
        Partie p = Jouer("s132");
        ModeleDuTir m = p.Decision.ModeleDuTir;
        GardienAuTir g = m.GardienAdverse(p.Photos[1], "A")!;
        for (int c = 0; c <= 200; c++)
        {
            double t = c / 100.0;
            Assert.True(m.Couverture(g, t) >= m.CouvertureLue(g, t, false) - 1e-12, $"mauvais côté, t = {t}");
            Assert.True(m.Couverture(g, t) <= m.CouvertureLue(g, t, true) + 1e-12, $"bon côté, t = {t}");
        }
        Partie avec = Jouer("s134-impose"), sansR162 = Jouer("s134-impose", o => Retirer(o, "gardien_qui_anticipe"));
        Assert.Equal(avec.Empreinte, sansR162.Empreinte);
        Assert.Equal(Champ(avec.Tir, "p_estime"), Champ(sansR162.Tir, "p_estime"));
    }

    [Fact(DisplayName = "R186, test exact des 196 nœuds rejoué (S83, coin bas droit à 23 m/s, règles du tir de R131 à R135, plus R162 et R186) : pour chacun des 196 nœuds (z1 ; z2), la Physique, avec ces tirages imposés, donne l'issue que la somme du porteur compte avec le gardien de R135 (aucun tirage de lecture, aucun champ « lecture ») ; la somme des poids des buts est celle de la scène d'origine (3 785 642 850) et celle du modèle")]
    public void R186_TestExact_196Noeuds()
    {
        string racine = Depot.CopieDesDonnees();
        string[] regles = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_qui_anticipe", R186 };
        void Regler(JsonObject o) => o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)r!).ToArray());
        Partie reference = Jouer("s83", Regler, racine: racine);
        PhotoDeLInstant photo = reference.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = reference.Decision.ModeleDuTir;
        Assert.True(m.AvecGardienQuiReagit && m.AvecGardienQuiAnticipe && !m.GardienQuiDevine);
        double coin = -m.LargeurVisee(8);
        DispersionDuTir d = m.Dispersion(a10, 23.0, m.PiedDuTir(photo, a10, coin), m.FacteurDErreur(photo, a10, "tir"));
        GardienAuTir? gardien = m.GardienAdverse(photo, "A");
        long somme = 0;
        var ecarts = new List<string>();
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 14; k++)
            {
                double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                Partie p = Jouer("s83", o =>
                {
                    Regler(o);
                    JsonObject geste = JoueurDuFichier(o, "A", 10)["geste"]!.AsObject();
                    geste["parametres"]!["vise_but"] = new JsonArray(coin, 0.0);
                    geste["parametres"]!["vitesse"] = 23.0;
                    geste["erreur"] = "imposee";
                    geste["tirages"] = new JsonArray(z1, z2);
                }, racine: racine);
                TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, coin, 0.0, 23.0, d, z1, z2);
                bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t);
                if (compte != p.But) ecarts.Add($"({z1} ; {z2}) : compté {compte}, Physique {(p.But ? "but" : p.Tir.Issue)}");
                if (p.But) somme += ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k];
                Assert.Equal("", Champ(p.Tir, "lecture"));
            }
        Assert.Empty(ecarts);
        Assert.Equal(3785642850L, somme);
        Assert.Equal(somme, m.SommeDeLaChance(photo, a10, coin, 0.0, 23.0));
        Assert.Equal(somme, m.SommeDeReference(photo, a10, coin, 0.0, 23.0));
    }

    // ================================================================== R187 : le tireur vise un tiers du but (S134)

    [Fact(DisplayName = "S134 (R187) « il vise un côté, pas un point » : A10 en (89 ; 0), B1 en (99,5 ; 0), deux défenseurs en (91,5 ; ±3) qui le décident à tirer (scène ajustée). Allumée : il tire au pas 2 dans la zone basse droite, à 23 m/s, vers un des trois points de la zone, à h = 0,41 (jamais 0) ; la chance écrite (0,148) est la moyenne des trois points de la zone, pas celle du meilleur point. « sans-regle » : R134, visée au coin (−3,16 ; 0,00), chance 0,230, plus haute que celle de la zone. « gardien-decale », B1 en (99,5 ; +1,5) : la zone choisie est de l'autre côté (v < 0). « impose » (positions de la spécification, TIRER forcé sans visée) : zone basse droite, point du milieu sans tirage, visée (−2,44 ; 0,41), chance 0,138")]
    public void S134_R187_IlViseUnCote()
    {
        Partie avec = Jouer("s134"), sans = Jouer("s134-sans-regle"), decale = Jouer("s134-gardien-decale"), impose = Jouer("s134-impose");
        Assert.Equal((2L, "23.00", "0.148"), (avec.Tir.Pas, Champ(avec.Tir, "vitesse"), Champ(avec.Tir, "p_estime")));
        (double y, double h) = Vise(avec.Tir);
        Assert.Contains(y, new[] { -1.63, -2.44, -3.25 });
        Assert.Equal(0.41, h);
        Assert.Equal((1L, 1L, 1L), (avec.Compte("zone.bande_0.colonne_2"), avec.Compte("vitesse_choisie.2"), avec.Compte("point_tire.0") + avec.Compte("point_tire.1") + avec.Compte("point_tire.2")));
        Assert.Equal(1L, avec.Compte("tirs_estimes.0_1_a_0_2"));
        Assert.Equal(148L, avec.Compte("chances_pour_mille.0_1_a_0_2"));

        Assert.Equal(("[-3.16,0.00]", "0.230"), (Champ(sans.Tir, "vise_but"), Champ(sans.Tir, "p_estime")));
        Assert.Equal(0L, Enumerable.Range(0, 9).Sum(z => sans.Compte($"zone.bande_{z / 3}.colonne_{z % 3}")));

        (double yDecale, double hDecale) = Vise(decale.Tir);
        Assert.True(yDecale > 0.0, $"gardien décalé vers v > 0 : la visée est du côté v < 0 (y du journal > 0), obtenu y = {yDecale}");
        Assert.Equal(0.41, hDecale);
        Assert.Equal(0L, decale.Compte("zone.bande_0.colonne_2") + decale.Compte("zone.bande_1.colonne_2") + decale.Compte("zone.bande_2.colonne_2"));

        Assert.Equal((1L, "[-2.44,0.41]", "0.138"), (impose.Tir.Pas, Champ(impose.Tir, "vise_but"), Champ(impose.Tir, "p_estime")));
        Assert.Equal((1L, 1L), (impose.Compte("zone.bande_0.colonne_2"), impose.Compte("point_tire.1")));

        // La zone du modèle, sur la photo de la frappe : la somme de la zone est la somme de ses trois points (R133, la même fonction).
        ModeleDuTir m = impose.Decision.ModeleDuTir;
        PhotoDeLInstant photo = impose.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir.ZoneDuTir zone = m.ChoisirLaZone(photo with { Pas = photo.Pas }, a10);
        Assert.Equal((2, 0, 2, 23.0), (zone.Colonne, zone.Bande, zone.RangDeLaVitesse, zone.Vitesse));
        Proche(0.407, zone.ViseH, "hauteur de la bande basse");
        Proche(-1.627, zone.ViseY(0), "point 0");
        Proche(-2.440, zone.ViseY(1), "point 1");
        Proche(-3.253, zone.ViseY(2), "point 2");
        long[] points = Enumerable.Range(0, 3).Select(n => m.SommeDeLaChance(photo, a10, zone.ViseY(n), zone.ViseH, zone.Vitesse)).ToArray();
        Assert.Equal(zone.Somme, points.Sum());
        Assert.Equal(points, Enumerable.Range(0, 3).Select(n => m.SommeDeReference(photo, a10, zone.ViseY(n), zone.ViseH, zone.Vitesse)).ToArray());
        Proche(0.138, (double)zone.Somme / m.UniteDesZones, "chance de la zone");
        // Le point le plus à l'extérieur vaut le plus : le viser seul serait compter trois fois la meilleure chance.
        Assert.True(points[2] > points[1] && points[1] >= points[0], $"points : {string.Join(" ; ", points)}");
        Assert.True(3 * points[2] > zone.Somme);
    }

    [Fact(DisplayName = "S134 (R187), 300 graines : le tireur tire chaque fois dans la zone basse droite à 23 m/s ; les trois points de la zone sortent chacun environ une fois sur trois (entre 80 et 120 fois sur 300) ; jamais de visée à h = 0 ; le point tiré ne change ni la zone ni la chance écrite (la même à chaque graine)")]
    public void S134_R187_TroisCentsGraines()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        var parPoint = new SortedDictionary<double, int>();
        var chances = new SortedSet<string>(StringComparer.Ordinal);
        for (long graine = 1; graine <= 300; graine++)
        {
            var m = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, m, donnees.LireSituation("s134"), graine);
            Evenement tir = JournalDuMatch.Jouer(m, entree).Select(l => l.Ligne).OfType<Evenement>().First(e => e.Genre == "tir");
            (double y, double h) = Vise(tir);
            Assert.Equal(0.41, h);
            parPoint[y] = parPoint.GetValueOrDefault(y) + 1;
            chances.Add(Champ(tir, "p_estime"));
            Assert.Equal(1L, m.CompteursDuLot12!.ZonesChoisies[2]);
        }
        Assert.Equal(new[] { -3.25, -2.44, -1.63 }, parPoint.Keys);
        Assert.All(parPoint.Values, n => Assert.InRange(n, 80, 120));
        Assert.Equal(300, parPoint.Values.Sum());
        Assert.Equal(new[] { "0.148" }, chances);
    }

    [Fact(DisplayName = "R187, test de sens 4, le test exact : sur « s134-impose » (règles du tir de R131 à R135, R162, R186 et R187 : le gardien exact, sans portée estimée), pour chacun des trois points de la zone choisie et chacun des 196 nœuds (z1 ; z2), la Physique, à point et tirages imposés, donne l'issue que la somme de la zone a comptée ; la somme des poids des buts des trois points est la somme de la zone")]
    public void R187_TestExact_TroisPointsDe196Noeuds()
    {
        string racine = Depot.CopieDesDonnees();
        string[] regles = { "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_qui_anticipe", R186, R187 };
        void Regler(JsonObject o) => o["regles_allumees"] = new JsonArray(regles.Select(r => (JsonNode)r!).ToArray());
        Partie reference = Jouer("s134-impose", Regler, racine: racine);
        PhotoDeLInstant photo = reference.Photos[1];
        JoueurVu a10 = Vu(photo, "A", 10);
        ModeleDuTir m = reference.Decision.ModeleDuTir;
        ModeleDuTir.ZoneDuTir zone = m.ChoisirLaZone(photo with { Pas = photo.Pas }, a10);
        GardienAuTir? gardien = m.GardienAdverse(photo, "A");
        long somme = 0;
        var ecarts = new List<string>();
        for (int n = 0; n < 3; n++)
        {
            double y = zone.ViseY(n);
            DispersionDuTir d = m.Dispersion(a10, zone.Vitesse, m.PiedDuTir(photo, a10, y), m.FacteurDErreur(photo, a10, "tir"));
            for (int i = 0; i < 14; i++)
                for (int k = 0; k < 14; k++)
                {
                    double z1 = ModeleDuTir.Z[i], z2 = ModeleDuTir.Z[k];
                    Partie p = Jouer("s134-impose", o =>
                    {
                        Regler(o);
                        JsonObject geste = JoueurDuFichier(o, "A", 10)["geste"]!.AsObject();
                        geste["parametres"]![ListeDActions.ParametrePointDeZone] = n;
                        geste["erreur"] = "imposee";
                        geste["tirages"] = new JsonArray(z1, z2);
                    }, racine: racine);
                    TrajectoireDeTir t = ModeleDuTir.Trajectoire(a10.X, a10.Y, 52.5, 1, y, zone.ViseH, zone.Vitesse, d, z1, z2);
                    bool compte = !m.Contre(photo, a10, t) && ModeleDuTir.Cadre(t) && !m.Arrete(gardien, a10.X, a10.Y, 52.5, 1, t);
                    if (compte != p.But) ecarts.Add($"point {n}, ({z1} ; {z2}) : compté {compte}, Physique {(p.But ? "but" : p.Tir.Issue)}");
                    if (p.But) somme += ModeleDuTir.Poids[i] * ModeleDuTir.Poids[k];
                }
        }
        Assert.Empty(ecarts);
        Assert.Equal(zone.Somme, somme);
    }

    private static PhotoDeLInstant Avec(PhotoDeLInstant photo, string equipe, int numero, Func<JoueurVu, JoueurVu> changer) =>
        photo with { Joueurs = photo.Joueurs.Select(j => j.Equipe == equipe && j.Numero == numero ? changer(j) : j).ToArray() };

    private static PhotoDeLInstant Plus(PhotoDeLInstant photo, JoueurVu modele, int numero, double x, double y) =>
        photo with { Joueurs = photo.Joueurs.Append(modele with { Numero = numero, Emplacement = null, X = x, Y = y, Vx = 0.0, Vy = 0.0 }).ToArray() };

    [Fact(DisplayName = "R187, tests de sens 4 et 7 : (a) sans rien d'acquis, ModeleDuTir.MeilleureSommeDesZones rend la somme de ChoisirLaZone, au bit près, avec ou sans ses réductions exactes, pour chaque joueur de champ de quatre photos (S134, s134-impose, S136, S137) ; avec un acquis au-dessus de la vraie chance elle ne rend jamais plus, avec un acquis juste dessous elle rend la vraie somme ; (b) un contreur posé sur la ligne d'un des trois points de la zone, ou à 60 cm d'elle, hors du rayon de pression (à dispersion égale), ne fait jamais monter la valeur de la zone ; sur la ligne du point extérieur, le tireur change de côté ; ÉCART SIGNALÉ, non testé ici : dans le rayon de pression, un adversaire qui n'est pas sur la trajectoire fait MONTER la valeur de la zone (0,138 à 0,155 sur « s134-impose ») parce que la pression élargit la dispersion et que deux des trois points visés sont à la portée du gardien ; (c) deux photos identiques donnent la même zone ; (d) les deux équipes, en miroir, choisissent la même zone (même colonne, même bande, même vitesse, même somme, visées opposées)")]
    public void R187_ReductionsContreurMiroir()
    {
        foreach (string situation in new[] { "s134", "s134-impose", "s136", "s137" })
        {
            Partie p = Jouer(situation);
            ModeleDuTir modele = p.Decision.ModeleDuTir;
            PhotoDeLInstant photo = p.Photos[1];
            foreach (JoueurVu tireur in photo.Joueurs.Where(j => !j.EstGardien))
            {
                long attendue = modele.ChoisirLaZone(photo with { Pas = photo.Pas }, tireur).Somme;
                Assert.Equal(attendue, modele.MeilleureSommeDesZones(photo, tireur, 0.0, out _, out _, -1));
                Assert.Equal(attendue, modele.MeilleureSommeDesZones(photo, tireur, 0.0, out _, out _, -1, sansReductions: true));
                Assert.Equal(attendue, modele.MeilleureSommeDesZones(photo, tireur, 0.0, out _, out _, 13));
                double chance = (double)attendue / modele.UniteDesZones;
                Assert.True(modele.MeilleureSommeDesZones(photo, tireur, chance + 0.01, out _, out _, -1) <= attendue);
                Assert.Equal(attendue, modele.MeilleureSommeDesZones(photo, tireur, chance - 0.01, out _, out _, -1));
                Assert.Equal(attendue, modele.MeilleureSommeDesZones(photo, tireur, chance + 0.01, out _, out _, -1, sansReductions: true));
            }
        }

        Partie impose = Jouer("s134-impose");
        ModeleDuTir m = impose.Decision.ModeleDuTir;
        PhotoDeLInstant b = impose.Photos[1];
        JoueurVu a10 = Vu(b, "A", 10), b1 = Vu(b, "B", 1);
        ModeleDuTir.ZoneDuTir libre = m.ChoisirLaZone(b, a10);
        Assert.True(libre.Somme > 0);
        // (b) Un défenseur posé sur la ligne d'un des trois points de la zone, ou décalé de 60 cm, à 30 % du chemin ou plus loin
        // (hors du rayon de pression : la dispersion du tireur ne change pas).
        Assert.Equal(1.0, m.FacteurDErreur(b, a10, "tir") / m.FacteurDErreur(b, a10, "tir", sansPression: true));
        for (int n = 0; n < 3; n++)
            for (int dixieme = 3; dixieme <= 9; dixieme++)
                foreach (double decalage in new[] { -0.6, 0.0, 0.6 })
                {
                    double part = dixieme / 10.0;
                    PhotoDeLInstant avec = Plus(b, b1 with { EstGardien = false }, 4, a10.X + part * (52.5 - a10.X), a10.Y + part * (libre.ViseY(n) - a10.Y) + decalage);
                    JoueurVu tireur = Vu(avec, "A", 10);
                    Assert.Equal(m.FacteurDErreur(b, a10, "tir"), m.FacteurDErreur(avec, tireur, "tir"));
                    long somme = m.ChoisirLaZone(avec, tireur).Somme;
                    Assert.True(somme <= libre.Somme, $"défenseur vers le point {n}, à {part.ToString("0.0", Invariant)} du chemin, décalé de {decalage.ToString(Invariant)} : {somme} > {libre.Somme}");
                }
        // Sur la ligne même du point extérieur (le seul qui vaut quelque chose ici), la zone de droite perd de sa valeur : le tireur change de côté.
        PhotoDeLInstant ferme = Plus(b, b1 with { EstGardien = false }, 4, a10.X + 0.5 * (52.5 - a10.X), a10.Y + 0.5 * (libre.ViseY(2) - a10.Y));
        ModeleDuTir.ZoneDuTir autre = m.ChoisirLaZone(ferme, Vu(ferme, "A", 10));
        Assert.Equal((0, libre.Somme), (autre.Colonne, autre.Somme));
        // (c), (d)
        PhotoDeLInstant scene = Avec(b, "B", 1, j => j with { Y = -1.2 });
        PhotoDeLInstant copie = scene with { Joueurs = scene.Joueurs.ToArray() };
        ModeleDuTir.ZoneDuTir un = m.ChoisirLaZone(scene, Vu(scene, "A", 10)), deux = m.ChoisirLaZone(copie, Vu(copie, "A", 10));
        Assert.Equal(un, deux);
        PhotoDeLInstant miroir = scene with
        {
            SensDeA = -scene.SensDeA,
            Joueurs = scene.Joueurs.Select(j => j with { X = -j.X, Y = -j.Y, Vx = -j.Vx, Vy = -j.Vy }).ToArray(),
            Ballon = scene.Ballon with { X = -scene.Ballon.X, Y = -scene.Ballon.Y },
        };
        ModeleDuTir.ZoneDuTir enMiroir = m.ChoisirLaZone(miroir, Vu(miroir, "A", 10));
        Assert.Equal((un.Colonne, un.Bande, un.RangDeLaVitesse, un.Vitesse, un.ViseH, un.Somme, un.SommeSansContre, -un.Sens),
            (enMiroir.Colonne, enMiroir.Bande, enMiroir.RangDeLaVitesse, enMiroir.Vitesse, enMiroir.ViseH, enMiroir.Somme, enMiroir.SommeSansContre, enMiroir.Sens));
        for (int n = 0; n < 3; n++) Assert.Equal(-un.ViseY(n), enMiroir.ViseY(n));
    }

    [Fact(DisplayName = "R187, le but partagé en tiers : neuf largeurs de −3,253 à +3,253 par pas de 0,813 (symétrie exacte, le centre à 0), trois hauteurs 0,407 ; 1,220 ; 2,033 ; un tir forcé avec « point_de_zone » hors de 0 à 2 est refusé à la lecture de la situation, avec la clé, les valeurs permises et un exemple ; le paramètre n'est pas recopié dans le journal")]
    public void R187_LesTiersDuBut_EtLePointImpose()
    {
        for (int k = 0; k < 9; k++)
        {
            Proche(0.8133 * (k - 4), ModeleDuTir.LargeurDeZone(k), $"largeur {k}", 0.0002);
            Assert.Equal(-ModeleDuTir.LargeurDeZone(k), ModeleDuTir.LargeurDeZone(8 - k));
        }
        Assert.Equal(0.0, ModeleDuTir.LargeurDeZone(4));
        Proche(0.407, ModeleDuTir.HauteurDeZone(0), "bande basse", 0.0005);
        Proche(1.220, ModeleDuTir.HauteurDeZone(1), "bande du milieu", 0.0005);
        Proche(2.033, ModeleDuTir.HauteurDeZone(2), "bande haute", 0.0005);

        foreach (int mauvais in new[] { -1, 3 })
        {
            ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => Jouer("s134-impose", o => JoueurDuFichier(o, "A", 10)["geste"]!["parametres"]!["point_de_zone"] = mauvais));
            Assert.Contains("point_de_zone", e.Message);
            Assert.Contains("un nombre entier de 0 à 2", e.Message);
            Assert.Contains("Exemple : \"point_de_zone\": 1", e.Message);
            Assert.Contains("Exemple", e.Message);
        }
        string[] visees = Enumerable.Range(0, 3).Select(n => Champ(Jouer("s134-impose", o => JoueurDuFichier(o, "A", 10)["geste"]!["parametres"]!["point_de_zone"] = n).Tir, "vise_but")).ToArray();
        Assert.Equal(new[] { "[-1.63,0.41]", "[-2.44,0.41]", "[-3.25,0.41]" }, visees);
        Assert.Equal("", Champ(Jouer("s134-impose").Tir, "point_de_zone"));
    }

    // ================================================================== R188 : suivre l'action (S135)

    private static double UDe(Partie p, int numero, long? pas = null) => UV(J(pas is long n ? p.Au(n) : p.Trames[^1], "A", numero).Position).U;

    [Fact(DisplayName = "S135 (R188) « il suit l'action » : A10 porteur, déplacé de (69,5 ; 0) à (84,5 ; 0) en 3 s ; A8, arrêté en (55 ; −8), a sa place devant lui. « sans-regle » : il la rejoint à l'allure de R28 et finit à u = 67,32 ; allumée (cran 3) : allure 1 tant que la place est à plus de 7,5 m, il finit à u = 70,34, soit 3 m de mieux ; « cran-1 » : le même journal que « sans-regle », au bit près ; « cran-5 » : allure 1 jusqu'au bout, u = 70,70. Le compteur « pas_en_soutien » ne bouge qu'avec la règle. Test de sens 6 : de cran en cran (1 à 5), A8 ne finit jamais moins haut")]
    public void S135_R188_IlSuitLAction()
    {
        Partie avec = Jouer("s135"), sans = Jouer("s135-sans-regle"), cran1 = Jouer("s135-cran-1"), cran5 = Jouer("s135-cran-5");
        Proche(70.34, UDe(avec, 8), "A8, allumée", 0.006);
        Proche(67.32, UDe(sans, 8), "A8, sans la règle", 0.006);
        Proche(70.70, UDe(cran5, 8), "A8, cran 5", 0.006);
        Assert.Equal(sans.Empreinte, cran1.Empreinte);
        Assert.True(avec.Compte("pas_en_soutien") > 0);
        Assert.True(cran5.Compte("pas_en_soutien") > avec.Compte("pas_en_soutien"));
        Assert.Equal((0L, 0L), (sans.Compte("pas_en_soutien"), cran1.Compte("pas_en_soutien")));
        // La place visée ne change pas : A8 reste derrière le ballon et sur sa ligne v = −8.
        Assert.All(avec.Trames, t => Assert.True(UV(J(t, "A", 8).Position).U < UV(J(t, "A", 10).Position).U));
        Proche(-8.0, UV(J(avec.Trames[^1], "A", 8).Position).V, "A8 (v)", 0.02);

        string racine = Depot.CopieDesDonnees();
        double avant = double.NegativeInfinity;
        for (int cran = 1; cran <= 5; cran++)
        {
            MettreLeCran(racine, "base-442-rayon-1", 8, "soutien", cran, "relance", "attaque_placee");
            double u = UDe(Jouer("s135", racine: racine), 8);
            Assert.True(u >= avant, $"cran {cran} : u = {u}, moins haut qu'au cran d'avant ({avant})");
            avant = u;
        }
    }

    // ================================================================== R189 : arriver de la deuxième ligne (S136)

    [Fact(DisplayName = "S136 (R189) « il arrive dans la surface » : A10 tient le ballon en (85 ; 0) ; A8 en (77 ; −8), A7 en (77 ; 8) ; B4 (93 ; 0), B2 (92 ; 7) ; la limite à u = 94. L'axe et la droite sont fermés : A8, seul, court avec le motif « appel_surface » vers (94 ; −9,16) et y est au pas 40 (à 20 cm) ; A7 reste à sa place ; une course comptée, aucun changement de point. « sans-regle » et « cran-1 » (curseur « entree_surface » de A8 au cran 1) : personne ne part, même journal. « aile », ballon en (92 ; 28) : R179 décide seule (aucune course de R189). « il-le-suit » (B7 libre vient fermer le point ; B2 un peu plus près de l'axe, scène ajustée) : A8 garde son point tant qu'aucun autre n'est plus ouvert d'au moins 1 m, puis en change une seule fois")]
    public void S136_R189_IlArriveDansLaSurface()
    {
        Partie avec = Jouer("s136"), sans = Jouer("s136-sans-regle"), cran1 = Jouer("s136-cran-1"), aile = Jouer("s136-aile"), suivi = Jouer("s136-il-le-suit");
        foreach (Trame t in avec.Trames.Where(t => t.Pas >= 1))
        {
            Assert.Equal(new[] { 8 }, QuiA(t, ListeDActions.MotifAppelDeSurface));
            Assert.True(UV(J(t, "A", 8).Position).U <= 94.005, $"pas {t.Pas} : A8 au-delà de la limite");
        }
        (double u8, double v8) = UV(J(avec.Trames[^1], "A", 8).Position);
        Proche(94.0, u8, "A8 (u)", 0.2);
        Proche(-9.16, v8, "A8 (v)", 0.2);
        (double u7, double v7) = UV(J(avec.Trames[^1], "A", 7).Position);
        Proche(77.0, u7, "A7 (u)", 0.5);
        Proche(8.0, v7, "A7 (v)", 0.5);
        Assert.Equal((1L, 0L, 0L), (avec.Compte("courses.r189"), avec.Compte("changements_de_point.r189"), avec.Compte("courses.r190")));
        Assert.Equal((long)avec.Trames.Count(t => t.Pas >= 1), avec.Compte("pas_de_course.r189"));

        foreach (Partie p in new[] { sans, cran1 })
        {
            Assert.All(p.Trames, t => Assert.Empty(QuiA(t, ListeDActions.MotifAppelDeSurface)));
            Assert.Equal(0L, p.Compte("courses.r189"));
        }
        Assert.Equal(sans.Empreinte, cran1.Empreinte);

        Assert.Equal(0L, aile.Compte("courses.r189"));
        Assert.Contains(aile.Trames, t => QuiA(t, ListeDActions.MotifAppelDeSurface).Length > 0);

        Assert.Equal((1L, 1L), (suivi.Compte("courses.r189"), suivi.Compte("changements_de_point.r189")));
        Assert.All(suivi.Trames.Where(t => t.Pas >= 1), t => Assert.Equal(new[] { 8 }, QuiA(t, ListeDActions.MotifAppelDeSurface)));
    }

    [Fact(DisplayName = "R189, test de sens 6 : sur S136, de cran en cran du curseur « entree_surface » de A8 (1 à 5), un joueur qui part à un cran part aussi au cran suivant (personne au cran 1 ; A8 dès le cran 3) ; A7, plus loin (24,2 m), ne part à aucun cran tant que A8 est candidat (un seul coureur) ; A8 retiré des candidats (cran 1), A7 part au cran 5 de son propre curseur (course d'au plus 40 m) et pas au cran 3 (20 m)")]
    public void R189_MonterUnCranNEnleveAucunCandidat()
    {
        string racine = Depot.CopieDesDonnees();
        bool parti = false;
        for (int cran = 1; cran <= 5; cran++)
        {
            MettreLeCran(racine, "base-442-rayon-1", 8, "entree_surface", cran, "attaque_placee");
            Partie p = Jouer("s136", racine: racine);
            bool part = p.Compte("courses.r189") > 0;
            Assert.True(part || !parti, $"cran {cran} : A8 ne part plus");
            Assert.Equal(cran >= 3, part);
            if (part) Assert.All(p.Trames.Where(t => t.Pas >= 1), t => Assert.Equal(new[] { 8 }, QuiA(t, ListeDActions.MotifAppelDeSurface)));
            parti = part;
        }
        MettreLeCran(racine, "base-442-rayon-1", 8, "entree_surface", 1, "attaque_placee");
        Assert.Equal(0L, Jouer("s136", racine: racine).Compte("courses.r189"));
        MettreLeCran(racine, "base-442-rayon-1", 7, "entree_surface", 5, "attaque_placee");
        Partie a7 = Jouer("s136", racine: racine);
        Assert.Equal(1L, a7.Compte("courses.r189"));
        Assert.All(a7.Trames.Where(t => t.Pas >= 1), t => Assert.Equal(new[] { 7 }, QuiA(t, ListeDActions.MotifAppelDeSurface)));
    }

    // ================================================================== R190 : se montrer entre les lignes (S137)

    [Fact(DisplayName = "S137 (R190) « entre les lignes » : A4 tient le ballon en (60 ; 0) ; la ligne de B à u = 85, son milieu à u = 70 : u_I = 77,5. L'axe et la gauche sont fermés : A7 va vers (77,5 ; +13,6) avec le motif « entre_les_lignes » (au pas 40 : à 25 cm) ; A8 reste derrière le ballon, A6 et A9 restent larges ; une course de R190, aucune de R189. « sans-regle » et « cran-1 » : personne, même journal. « seul » (A8 retiré) : A7 reste aussi (équilibre : le compteur « retenu par l'équilibre » monte, aucune course). « ballon-passe » (ballon en (80 ; 0), au-delà de u_I) : R190 ne joue pas ; R189 envoie A7 vers la surface")]
    public void S137_R190_EntreLesLignes()
    {
        Partie avec = Jouer("s137"), sans = Jouer("s137-sans-regle"), cran1 = Jouer("s137-cran-1"), seul = Jouer("s137-seul"), passe = Jouer("s137-ballon-passe");
        foreach (Trame t in avec.Trames.Where(t => t.Pas >= 1))
        {
            Assert.Equal(new[] { 7 }, QuiA(t, ListeDActions.MotifEntreLesLignes));
            Assert.Empty(QuiA(t, ListeDActions.MotifAppelDeSurface));
        }
        Trame fin = avec.Trames[^1];
        (double u7, double v7) = UV(J(fin, "A", 7).Position);
        Proche(77.5, u7, "A7 (u)", 0.25);
        Proche(13.6, v7, "A7 (v)", 0.25);
        Assert.True(UV(J(fin, "A", 8).Position).U <= 60.0, "A8 reste derrière le ballon");
        Assert.True(UV(J(fin, "A", 6).Position).V > 20.4 && UV(J(fin, "A", 9).Position).V < -20.4, "A6 et A9 restent larges");
        Assert.Equal((1L, 0L, 0L, 0L), (avec.Compte("courses.r190"), avec.Compte("courses.r189"), avec.Compte("changements_de_point.r190"), avec.Compte("entre_les_lignes_retenu_par_l_equilibre")));

        foreach (Partie p in new[] { sans, cran1 })
        {
            Assert.All(p.Trames, t => Assert.Empty(QuiA(t, ListeDActions.MotifEntreLesLignes)));
            Assert.Equal(0L, p.Compte("courses.r190"));
        }
        Assert.Equal(sans.Empreinte, cran1.Empreinte);

        Assert.All(seul.Trames, t => Assert.Empty(QuiA(t, ListeDActions.MotifEntreLesLignes)));
        Assert.Equal(0L, seul.Compte("courses.r190"));
        Assert.True(seul.Compte("entre_les_lignes_retenu_par_l_equilibre") > 0);

        Assert.All(passe.Trames, t => Assert.Empty(QuiA(t, ListeDActions.MotifEntreLesLignes)));
        Assert.Equal((0L, 1L), (passe.Compte("courses.r190"), passe.Compte("courses.r189")));
        Assert.Contains(passe.Trames, t => QuiA(t, ListeDActions.MotifAppelDeSurface).SequenceEqual(new[] { 7 }));
    }

    [Fact(DisplayName = "R190, test de sens 6 : sur S137, de cran en cran du curseur « entre_les_lignes » de A7 (1 à 5), un joueur qui part à un cran part aussi au cran suivant (personne au cran 1 ; A7 dès le cran 3, à 18,9 m du point)")]
    public void R190_MonterUnCranNEnleveAucunCandidat()
    {
        string racine = Depot.CopieDesDonnees();
        bool parti = false;
        for (int cran = 1; cran <= 5; cran++)
        {
            MettreLeCran(racine, "base-442-rayon-1", 7, "entre_les_lignes", cran, "attaque_placee");
            Partie p = Jouer("s137", racine: racine);
            bool part = p.Compte("courses.r190") > 0;
            Assert.True(part || !parti, $"cran {cran} : A7 ne part plus");
            Assert.Equal(cran >= 3, part);
            parti = part;
        }
    }

    // ================================================================== R191, R192 : les deux curseurs (S138)

    [Fact(DisplayName = "S138 (R191, R192) « les deux curseurs » : ballon en (65,6 ; 0), A8 rejoint sa place. Cran 3 : (63,36 ; −8) ; « decrochage » (cran 1) : u = 55,36, 8 m plus bas ; « profondeur » (cran 5) : u = 71,36, 8 m plus haut ; « interieur » (cran 1) : v = 0 ; « largeur » (cran 5) : v = −16 (il s'écarte du même côté). « defense » (le curseur changé dans le seul rôle de défense) et « sans-regle » : le journal du cran 3, au bit près. Compteurs : « places_decalees » et « places_ecartees » ne bougent que dans leur variante")]
    public void S138_R191_R192_LesDeuxCurseurs()
    {
        Partie cran3 = Jouer("s138"), decrochage = Jouer("s138-decrochage"), profondeur = Jouer("s138-profondeur"), interieur = Jouer("s138-interieur"),
            largeur = Jouer("s138-largeur"), defense = Jouer("s138-defense"), sans = Jouer("s138-sans-regle");
        (double U, double V) Place(Partie p) => UV(J(p.Trames[^1], "A", 8).Position);
        void Est(Partie p, double u, double v, string quoi)
        {
            Proche(u, Place(p).U, quoi + " (u)", 0.02);
            Proche(v, Place(p).V, quoi + " (v)", 0.02);
        }
        Est(cran3, 63.36, -8.0, "cran 3");
        Est(decrochage, 55.36, -8.0, "décrochage");
        Est(profondeur, 71.36, -8.0, "profondeur");
        Est(interieur, 63.36, 0.0, "intérieur");
        Est(largeur, 63.36, -16.0, "largeur");
        Assert.Equal(cran3.Empreinte, defense.Empreinte);
        Assert.Equal(cran3.Empreinte, sans.Empreinte);
        Assert.Equal((0L, 0L), (cran3.Compte("places_decalees"), cran3.Compte("places_ecartees")));
        Assert.Equal((0L, 0L), (defense.Compte("places_decalees"), defense.Compte("places_ecartees")));
        Assert.True(decrochage.Compte("places_decalees") > 0 && decrochage.Compte("places_ecartees") == 0);
        Assert.True(profondeur.Compte("places_decalees") > 0 && profondeur.Compte("places_ecartees") == 0);
        Assert.True(interieur.Compte("places_ecartees") > 0 && interieur.Compte("places_decalees") == 0);
        Assert.True(largeur.Compte("places_ecartees") > 0 && largeur.Compte("places_decalees") == 0);
        // Chaque interrupteur n'éteint que sa règle : R191 éteinte, la variante « profondeur » redonne le cran 3 ; R192 éteinte, « largeur » aussi.
        Assert.Equal(cran3.Empreinte, Jouer("s138-profondeur", o => Retirer(o, R191)).Empreinte);
        Assert.Equal(profondeur.Empreinte, Jouer("s138-profondeur", o => Retirer(o, R192)).Empreinte);
        Assert.Equal(cran3.Empreinte, Jouer("s138-largeur", o => Retirer(o, R192)).Empreinte);
        Assert.Equal(largeur.Empreinte, Jouer("s138-largeur", o => Retirer(o, R191)).Empreinte);
    }

    // ================================================================== S139 : les scènes d'avant tiennent

    private static (long Pas, string Genre, string? Issue, int? Joueur)[] Resume(Partie p) =>
        p.Faits.Where(e => e.Genre != "phase").Select(e => (e.Pas, e.Genre, e.Issue, e.Joueur)).ToArray();

    [Theory(DisplayName = "S139 « les scènes d'avant tiennent » : S85, S108, S123 et S127, rejouées avec les sept règles du lot, gardent leur journal au bit près (même empreinte que la scène d'origine)")]
    [InlineData("s85")]
    [InlineData("s108")]
    [InlineData("s123")]
    [InlineData("s127")]
    public void S139_LesScenesDAvantTiennent(string scene)
    {
        Partie avant = Jouer(scene), lot = Jouer("s139-" + scene);
        Assert.NotEmpty(Resume(avant));
        Assert.Equal(avant.Empreinte, lot.Empreinte);
        Assert.Equal(7L, Enumerable.Range(186, 7).Sum(n => lot.Compte("regle.r" + n)));
    }

    [Fact(DisplayName = "S139, S122 rejouée avec le lot : son constat tient (à la première décision, mêmes notes sans bruit des deux passes au sol, 0,0094 vers A10 et 0,0239 vers A8, au bit près ; g0 = 1, g1 = 0,4101) ; le geste retenu change, de « temporisation » à « conduite_but ». Expliqué par ablation : R186 seule donne ce changement (le tir de loin n'est plus surestimé : sa chance tombe à 0, l'attente ne vaut plus ce tir) ; R187 seule, et R188 à R192 seules, redonnent le journal de S122 au bit près")]
    public void S139_S122_ExpliqueeParAblation()
    {
        Partie avant = Jouer("s122"), lot = Jouer("s139-s122");
        OptionNotee Passe(Partie p, int cible) => p.Premiere.Options.First(o => o.Option == "passe_sol" && o.Cible == cible);
        Assert.Equal(avant.Premiere.Pas, lot.Premiere.Pas);
        foreach (int cible in new[] { 10, 8 })
            Assert.Equal(Passe(avant, cible).NoteSansBruit, Passe(lot, cible).NoteSansBruit);
        Proche(0.0094, Passe(lot, 10).NoteSansBruit, "passe au sol vers A10", 0.00006);
        Proche(0.0239, Passe(lot, 8).NoteSansBruit, "passe au sol vers A8", 0.00006);
        Assert.Equal(1.0, Passe(lot, 10).Valeur!.GardeAuControle);
        Proche(0.4101, Passe(lot, 10).Valeur!.GardeALaDecision!.Value, "g1 de A10", 0.00006);
        Assert.Equal(("temporisation", "conduite_but"), (avant.Premiere.Choix, lot.Premiere.Choix));
        Assert.NotEqual(avant.Empreinte, lot.Empreinte);

        Partie r186 = Jouer("s122", o => Allumer(o, R186)), r187 = Jouer("s122", o => Allumer(o, R187)), soutien = Jouer("s122", o => Allumer(o, R188, R189, R190, R191, R192));
        Assert.Equal("conduite_but", r186.Premiere.Choix);
        Assert.Equal(avant.Empreinte, r187.Empreinte);
        Assert.Equal(avant.Empreinte, soutien.Empreinte);
    }

    // ================================================================== un match : chaque interrupteur seul, tests de sens 1, 2, 5 et 7

    private static readonly Lazy<string> RacineDeCinqMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        return racine;
    });

    private sealed record MatchJoue(List<LigneDuJournal> Lignes, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public long Compte(string cle) => Moteur.CompteursDuLot12!.EnEntiers().Single(x => x.Cle == cle).Valeur;
    }

    /// <summary>Cinq minutes de jeu (3000 pas, dans une copie des données), graine 42, tout ce qui précède le lot allumé (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert), plus ce que « regler » change.</summary>
    private static MatchJoue JouerCinqMinutes(Action<MoteurAgents>? regler = null, string scenario = "base", long graine = 42)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeCinqMinutes.Value, "agents", scenario);
        var moteur = (MoteurAgents)preparation.Moteur;
        moteur.AvecPressingSurLaPasse = true;
        moteur.AvecTirEtGardien = true;
        moteur.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(moteur);
        moteur.AvecCorrectionsDuDiagnostic = true;
        moteur.AvecValeurDeLaPossession = true;
        moteur.AvecContactsEtDuels = true;
        moteur.AvecJeuOuvert = true;
        regler?.Invoke(moteur);
        return new MatchJoue(JournalDuMatch.Jouer(moteur, preparation.Entree(graine, false)).Select(l => l.Ligne).ToList(), moteur);
    }

    private static readonly Lazy<MatchJoue> Eteint = new(() => JouerCinqMinutes());
    private static readonly Lazy<MatchJoue> ToutAllume = new(() => JouerCinqMinutes(m => m.AvecLot12 = true));

    /// <summary>Les compteurs que seule une règle allumée fait bouger (les autres, (a), (b) en partie et (d), se lisent aussi lot éteint : ils servent au match de référence).</summary>
    private static readonly (string Regle, Action<MoteurAgents> Allumer, string[] Compteurs)[] ParRegle =
    {
        ("r186", m => m.AvecGardienQuiReagit = true, Array.Empty<string>()),
        ("r187", m => m.AvecViseeParZone = true, Enumerable.Range(0, 9).Select(z => $"zone.bande_{z / 3}.colonne_{z % 3}").Concat(Enumerable.Range(0, 3).Select(v => "vitesse_choisie." + v)).Concat(Enumerable.Range(0, 3).Select(p => "point_tire." + p)).ToArray()),
        ("r188", m => m.AvecSoutien = true, new[] { "pas_en_soutien" }),
        ("r189", m => m.AvecArriveeDeLaDeuxiemeLigne = true, new[] { "courses.r189", "pas_de_course.r189", "courses_finies_par_une_reception.r189", "courses_finies_par_un_tir.r189", "courses_finies_par_une_perte.r189", "courses_finies_autrement.r189", "changements_de_point.r189" }),
        ("r190", m => m.AvecEntreLesLignes = true, new[] { "courses.r190", "pas_de_course.r190", "courses_finies_par_une_reception.r190", "courses_finies_par_un_tir.r190", "courses_finies_par_une_perte.r190", "courses_finies_autrement.r190", "changements_de_point.r190", "entre_les_lignes_retenu_par_l_equilibre" }),
        ("r191", m => m.AvecDecrochageOuProfondeur = true, new[] { "places_decalees" }),
        ("r192", m => m.AvecInterieurOuLargeur = true, new[] { "places_ecartees" }),
    };

    private static readonly string[] CompteursDesCourses = { "pertes_pendant_une_course", "pertes_suivies_d_un_tir_adverse" };

    [Fact(DisplayName = "R186 à R192, tests de sens 1 et 2 (cinq minutes de la graine 42 sur « base », tout ce qui précède allumé) : lot éteint, aucun compteur propre à une règle ne bouge ; chaque interrupteur seul n'allume que sa règle et ne fait bouger que ses compteurs ; R187, R188, R189 et R190 ont alors des compteurs au-dessus de zéro et une empreinte différente de l'état éteint, R186 aussi (empreinte) ; R191 seule, R192 seule, et les deux ensemble, sur « base » (tous les crans à 3), donnent l'empreinte de l'état éteint et aucune place décalée")]
    public void ChaqueInterrupteurSeul()
    {
        MatchJoue eteint = Eteint.Value;
        string[] propres = ParRegle.SelectMany(r => r.Compteurs).Concat(CompteursDesCourses).ToArray();
        Assert.Equal(0L, eteint.Compte("regles_allumees"));
        foreach (string cle in propres) Assert.True(eteint.Compte(cle) == 0, $"lot éteint : « {cle} » vaut {eteint.Compte(cle)}");
        foreach ((string regle, Action<MoteurAgents> allumer, string[] compteurs) in ParRegle)
        {
            MatchJoue m = JouerCinqMinutes(allumer);
            Assert.Equal((1L, 1L), (m.Compte("regles_allumees"), m.Compte("regle." + regle)));
            Assert.Equal(1L, Enumerable.Range(186, 7).Sum(n => m.Compte("regle.r" + n)));
            string[] permis = regle is "r189" or "r190" ? compteurs.Concat(CompteursDesCourses).ToArray() : compteurs;
            foreach (string autre in propres.Except(permis))
                Assert.True(m.Compte(autre) == 0, $"{regle} seule : le compteur « {autre} » d'une autre règle vaut {m.Compte(autre)}");
            if (regle is "r191" or "r192")
            {
                Assert.Equal(eteint.Empreinte, m.Empreinte);
                Assert.Equal(0L, m.Compte(compteurs[0]));
            }
            else
            {
                Assert.NotEqual(eteint.Empreinte, m.Empreinte);
                if (compteurs.Length > 0) Assert.True(compteurs.Sum(m.Compte) > 0, $"{regle} seule : ses compteurs restent à zéro");
            }
        }
        MatchJoue lesDeux = JouerCinqMinutes(m => { m.AvecDecrochageOuProfondeur = true; m.AvecInterieurOuLargeur = true; });
        Assert.Equal(eteint.Empreinte, lesDeux.Empreinte);
    }

    [Fact(DisplayName = "R186, R187, test de sens 2 : R186 sans R162 (« gardien qui anticipe » éteinte) ne change rien, R187 sans R134 (« choix de la visée » éteinte) non plus : la même empreinte que sans elles (cinq minutes de la graine 42)")]
    public void R186SansR162_R187SansR134_AucuneDifference()
    {
        static void SansR162(MoteurAgents m) => m.AvecGardienQuiAnticipe = false;
        static void SansR134(MoteurAgents m) => m.AvecChoixDeLaVisee = false;
        Assert.Equal(JouerCinqMinutes(SansR162).Empreinte, JouerCinqMinutes(m => { SansR162(m); m.AvecGardienQuiReagit = true; }).Empreinte);
        MatchJoue sansR134 = JouerCinqMinutes(SansR134), avecR187 = JouerCinqMinutes(m => { SansR134(m); m.AvecViseeParZone = true; });
        Assert.Equal(sansR134.Empreinte, avecR187.Empreinte);
        Assert.Equal(0L, Enumerable.Range(0, 9).Sum(z => avecR187.Compte($"zone.bande_{z / 3}.colonne_{z % 3}")));
    }

    [Fact(DisplayName = "Lot 12, tests de sens 5 et 7 (cinq minutes de la graine 42, les sept règles allumées, R179 éteinte pour que le motif « appel_surface » soit celui de R189 seule) : à aucun pas un membre de la ligne défensive, le gardien ou le porteur n'a le motif « appel_surface » ou « entre_les_lignes » ; jamais deux joueurs d'une équipe pour une règle ; jamais le même joueur pour les deux ; les courses comptées finissent toutes d'une des quatre façons ; le même match joué deux fois a la même empreinte, différente de l'état éteint")]
    public void R189_R190_JamaisLaLigneNiLePorteurNiDeux()
    {
        MatchJoue m = JouerCinqMinutes(x => { x.AvecLot12 = true; x.AvecAppelsDansLaSurface = false; });
        int pasAvecCourse = 0;
        // Le motif d'un pas est décidé sur la photo de ce pas (l'état à la fin du pas d'avant) : le porteur à exclure est celui de la trame d'avant.
        string? PorteurDe(Trame t) => t.Ballon.ChampsAjoutes.Where(c => c.Nom == "porteur").Select(c => c.Valeur.EnJson()).FirstOrDefault();
        Trame[] trames = m.Trames;
        for (int rang = 1; rang < trames.Length; rang++)
        {
            Trame t = trames[rang];
            string? porteurAvant = PorteurDe(trames[rang - 1]);
            foreach ((JoueurDeTrame[] joueurs, string equipe) in new[] { (t.JoueursA.ToArray(), "A"), (t.JoueursB.ToArray(), "B") })
            {
                int[] surface = joueurs.Where(j => Motif(j) == ListeDActions.MotifAppelDeSurface).Select(j => j.Numero).ToArray();
                int[] lignes = joueurs.Where(j => Motif(j) == ListeDActions.MotifEntreLesLignes).Select(j => j.Numero).ToArray();
                Assert.True(surface.Length <= 1 && lignes.Length <= 1, $"pas {t.Pas}, équipe {equipe} : {surface.Length} en « appel_surface », {lignes.Length} en « entre_les_lignes »");
                Assert.Empty(surface.Intersect(lignes));
                foreach (int n in surface.Concat(lignes))
                {
                    Assert.True(n is >= 6 and <= 11, $"pas {t.Pas}, {equipe}{n} : un gardien ou un membre de la ligne défensive court");
                    Assert.False(porteurAvant == $"{{\"equipe\":\"{equipe}\",\"numero\":{n}}}", $"pas {t.Pas}, {equipe}{n} : le porteur court");
                }
                if (surface.Length + lignes.Length > 0) pasAvecCourse++;
            }
        }
        Assert.True(pasAvecCourse > 0);
        foreach (string r in new[] { "r189", "r190" })
        {
            long finies = m.Compte("courses_finies_par_une_reception." + r) + m.Compte("courses_finies_par_un_tir." + r) + m.Compte("courses_finies_par_une_perte." + r) + m.Compte("courses_finies_autrement." + r);
            Assert.True(m.Compte("courses." + r) > 0);
            Assert.InRange(m.Compte("courses." + r) - finies, 0, 2);
            Assert.True(m.Compte("pas_de_course." + r) >= m.Compte("courses." + r));
        }

        Assert.Equal(ToutAllume.Value.Empreinte, JouerCinqMinutes(x => x.AvecLot12 = true).Empreinte);
        Assert.NotEqual(Eteint.Value.Empreinte, ToutAllume.Value.Empreinte);
        Assert.Equal(7L, Enumerable.Range(186, 7).Sum(n => ToutAllume.Value.Compte("regle.r" + n)));
    }

    [Fact(DisplayName = "Lot 12, réglage : « appel.course_max » à 0 ou négatif est refusé à la lecture des réglages, lot éteint ou allumé, avec son nom et ce qu'il doit être")]
    public void ReglageRefuse()
    {
        foreach (string mauvaise in new[] { "0", "-5" })
        {
            string racine = Depot.CopieDesDonnees();
            string chemin = Path.Combine(racine, "donnees", "reglages", "agents.json");
            JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
            JsonObject reglage = o["valeurs"]!["appel.course_max"]!.AsObject();
            Assert.Equal(40.0, (double)reglage["valeur"]!);
            reglage["valeur"] = double.Parse(mauvaise, Invariant);
            File.WriteAllText(chemin, o.ToJsonString());
            Exception e = Assert.ThrowsAny<Exception>(() => Jouer("s136", racine: racine));
            Assert.Contains("appel.course_max", e.Message);
            Assert.Contains("plus grand que zéro", e.Message);
            Assert.ThrowsAny<Exception>(() => Jouer("s127", racine: racine));
        }
    }

    // ================================================================== commandes

    private sealed record Resultat(int Code, string Sortie, string Erreurs);

    private static Resultat Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return new Resultat(code, sortie.ToString(), erreurs.ToString());
    }

    private static readonly string[] Avant = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective",
        "--avec-corrections-du-diagnostic", "--avec-valeur-de-la-possession", "--avec-contacts-et-duels", "--avec-jeu-ouvert" };

    private static string EmpreinteDe(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Lot 12, commandes : « --avec-lot-12 » sans les huit options d'avant (chantiers 1 à 5, corrections, valeur de la possession, jeu ouvert) est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il en manque une seule ; refusée dans un lot ordinaire (il faut « --differencie ») ; refusée avec le moteur factice ; avec tout, le match se joue, dit que le lot est allumé et écrit ses compteurs, son empreinte n'est pas celle du match sans l'option et se rejoue ; « rejouer » accepte l'option et dit OUI ; sans elle, il dit que ce n'est pas le même match (l'en-tête diffère : les curseurs lus) et nomme l'option ; « lot --differencie » l'accepte, écrit le bloc du lot et range son rapport dans un dossier à part ; l'aide en parle")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 1500");
        const string option = "--avec-lot-12";
        Assert.Equal(option, CommandeMatch.DrapeauAvecLot12);
        Assert.Equal(Avant, CommandeMatch.OptionsExigeesParLeLot12);
        string entiere = string.Join(" ", Avant) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-jeu-ouvert")).Append(option).ToArray() })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, new[] { "match", "--graine", "5" }.Concat(Avant.Where(a => a != "--avec-jeu-ouvert")).Append(option).ToArray());
        Assert.Contains("Il manque : --avec-jeu-ouvert.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains("--differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Avant).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Avant).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        string allume = CommandeMatch.LigneDuLot12Allume("l'empreinte n'est pas celle du jeu.");
        Assert.Contains("R186 à R192", allume);
        Assert.Contains(allume, avec.Sortie);
        Assert.DoesNotContain("Lot 12 (R186", sans.Sortie);
        Assert.NotEmpty(CommandeMatch.LignesDuLot12(new CompteursDuLot12 { Regles = InterrupteursDuLot12.Allumes }));
        Assert.Empty(CommandeMatch.LignesDuLot12(null));
        Assert.Empty(CommandeMatch.LignesDuLot12(new CompteursDuLot12 { Regles = InterrupteursDuLot12.Eteints }));
        Assert.Contains(CommandeMatch.LignesDuLot12(new CompteursDuLot12 { Regles = InterrupteursDuLot12.Allumes })[0], avec.Sortie);
        Assert.NotEqual("", EmpreinteDe(avec));
        Assert.NotEqual(EmpreinteDe(sans), EmpreinteDe(avec));
        Assert.Equal(EmpreinteDe(avec), EmpreinteDe(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(EmpreinteDe(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains("Lot 12 (R186", rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Avant).ToArray());
        // Le lot change l'en-tête (R88 : cinq curseurs ne sont plus « non lus ») : sans l'option, ce n'est pas le même match, et la commande dit pourquoi.
        Assert.Equal(0, rejoueSans.Code);
        Assert.DoesNotContain("Identique au journal enregistré : OUI", rejoueSans.Sortie);
        Assert.Contains("ce n'est pas le même match", rejoueSans.Sortie);
        Assert.Contains("les réglages tactiques non lus", rejoueSans.Sortie);
        Assert.Contains($"l'option {option}", rejoueSans.Sortie);
        Assert.Contains("rejoue avec la même option que la commande match", rejoueSans.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Lot 12 (R186", lot.Sortie);
        Assert.Contains("-lot-12-graines-1-a-1", lot.Sortie);
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Avant).ToArray());
        Assert.Equal(0, lotSans.Code);
        Assert.DoesNotContain("lot-12", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(option, aide.Sortie);
        Assert.Contains("R186", aide.Sortie);
    }
}

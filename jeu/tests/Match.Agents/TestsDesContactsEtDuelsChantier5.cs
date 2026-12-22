using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Jeu.Commande;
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
/// Chantier 5, « contacts et duels », du 2026-12-21 (R170 la tête à sa portée, R171 on dispute le premier contact, R172 le
/// dribble peut finir en faute, R173 le duel aérien peut finir en faute ; spécification
/// specs/moteur-de-match/10-chantier-5-contacts-et-duels.md). Les scènes S118 à S121 et leurs variantes, les tests de sens
/// 1 à 6 de sa section 6, les interrupteurs, les compteurs, la lecture des clés nouvelles d'une situation et les commandes.
///
/// D'OÙ VIENNENT LES NOMBRES : ceux de la spécification (faits à la main), que le moteur retrouve : hauteurs 2,10, 2,60,
/// 2,43 et 1,77 m, points de contact, cibles de S119, chances de S120, lieux des coups francs. Une seule scène a été
/// ajustée : dans S118, B4 part de (45 ; 3,5) au lieu de (44 ; 6) (de là, R57 cessait de l'envoyer au pas 7 et la tête
/// n'avait pas lieu ; la description de la scène le dit). Les empreintes « allumé » ne sont pas écrites ici : ce ne sont
/// pas des cibles.
///
/// Positions : repère de A, qui attaque vers u = 105 ; dans le journal, x = u − 52,5 et y = −v.
/// </summary>
public class TestsDesContactsEtDuelsChantier5
{
    private sealed record Partie(EntreeDuMatch Entree, List<LigneDuJournal> Lignes, MoteurAgents Moteur, SortedDictionary<long, PhotoDeLInstant> Photos)
    {
        public Trame[] Trames => Lignes.OfType<Trame>().ToArray();
        public Trame Au(long pas) => Trames.Single(t => t.Pas == pas);
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public Evenement[] Du(long pas) => Faits.Where(e => e.Pas == pas || (e.Genre == "passe" && Champ(e, "pas_fin") == pas.ToString())).ToArray();
        public long Compte(string cle) => Moteur.CompteursDesContactsEtDuels!.EnEntiers().Single(x => x.Cle == cle).Valeur;
    }

    private const string R170 = "tete_a_sa_portee", R171 = "premier_contact_dispute", R172 = "faute_sur_dribble", R173 = "faute_aerienne";

    private static readonly string[] NomsDesRegles = { R170, R171, R172, R173 };

    private static void EcrireReglageAgents(string racine, string nom, string valeur)
    {
        string fichier = Path.Combine(racine, "donnees", "reglages", "agents.json");
        var motif = new Regex("(\"" + Regex.Escape(nom) + "\":\\s*\\{\\s*\"valeur\":\\s*)[^,\\s]+,");
        string texte = File.ReadAllText(fichier);
        Assert.Matches(motif, texte);
        File.WriteAllText(fichier, motif.Replace(texte, m => m.Groups[1].Value + valeur + ",", 1));
    }

    private static string Ecrire(string situation, Action<JsonObject>? changer, (string Nom, string Valeur)? reglage = null)
    {
        string racine = Depot.CopieDesDonnees();
        if (reglage is (string nom, string valeur)) EcrireReglageAgents(racine, nom, valeur);
        string chemin = Path.Combine(racine, "donnees", "situations", situation + ".json");
        JsonObject o = JsonNode.Parse(File.ReadAllText(chemin))!.AsObject();
        changer?.Invoke(o);
        File.WriteAllText(chemin, o.ToJsonString());
        return racine;
    }

    private static Partie Jouer(string situation, Action<JsonObject>? changer = null, (string Nom, string Valeur)? reglage = null, long graine = 1)
    {
        string racine = changer == null && reglage == null ? Depot.Racine : Ecrire(situation, changer, reglage);
        var donnees = new DonneesDuJeu(racine);
        var photos = new SortedDictionary<long, PhotoDeLInstant>();
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, null, p => { photos[p.Pas] = p; return null!; });
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation(situation), graine);
        return new Partie(entree, JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).ToList(), moteur, photos);
    }

    private static string Champ(Evenement e, string nom) => e.ChampPropre(nom)?.EnJson().Trim('"') ?? "";

    private static (double U, double V) UV(PointCm p) => ((p.X + 5250) / 100.0, -p.Y / 100.0);

    private static (double U, double V) Lieu(Evenement e) => UV(e.Position!.Value);

    private static JoueurDeTrame J(Trame t, string equipe, int numero) => (equipe == "A" ? t.JoueursA : t.JoueursB).Single(j => j.Numero == numero);

    private static void Proche(double attendu, double obtenu, string quoi, double tolerance = 0.0051) =>
        Assert.True(Math.Abs(attendu - obtenu) <= tolerance, $"{quoi} : attendu {attendu}, obtenu {obtenu}");

    private static void AuPoint((double U, double V) attendu, (double U, double V) obtenu, string quoi)
    {
        Proche(attendu.U, obtenu.U, quoi + " (u)");
        Proche(attendu.V, obtenu.V, quoi + " (v)");
    }

    private static JsonObject JoueurDe(JsonObject situation, string equipe, int numero) =>
        situation["joueurs"]!.AsArray().Select(x => x!.AsObject()).Single(j => (string)j["equipe"]! == equipe && (int)j["numero"]! == numero);

    private static JsonArray Nombres(params double[] v) => new(v.Select(x => (JsonNode)JsonValue.Create(x)!).ToArray());

    private static void Regles(JsonObject o, params string[] sans)
    {
        var gardees = o["regles_allumees"]!.AsArray().Select(x => (string)x!).Where(r => !sans.Contains(r)).ToArray();
        o["regles_allumees"] = new JsonArray(gardees.Select(r => (JsonNode)JsonValue.Create(r)!).ToArray());
    }

    private static void Tirages(JsonObject o, double uPhysique, double? uArbitre, double? z) =>
        o["tirages_du_premier_duel_aerien"] = new JsonObject { ["u_physique"] = uPhysique, ["u_arbitre"] = uArbitre, ["z"] = z };

    private static double Tirage(long graine, string flux, int rang)
    {
        Hasard h = Hasard.Flux(graine, flux);
        double u = 0.0;
        for (int i = 0; i <= rang; i++) u = h.Unite();
        return u;
    }

    private static Evenement Tete(Partie p) => p.Faits.Single(e => e.Genre == "tete");

    // ================================================================== interrupteurs

    [Fact(DisplayName = "Contacts et duels, interrupteurs : R170 à R173 sont éteintes par défaut dans le jeu ; AvecContactsEtDuels allume les quatre et aucune règle d'un autre chantier ; chacune a son interrupteur (en éteindre une éteint le groupe, pas les autres) ; une situation les allume par « regles_allumees », mêmes noms, mêmes clés de situation dans Données et dans le moteur ; les compteurs portent le même préfixe, les mêmes types de faute et les mêmes zones dans le moteur et dans le lot")]
    public void Interrupteurs()
    {
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus);
        Assert.False(moteur.AvecTeteASaPortee || moteur.AvecPremierContactDispute || moteur.AvecFauteSurDribble || moteur.AvecFauteAerienne || moteur.AvecContactsEtDuels);
        moteur.AvecContactsEtDuels = true;
        Assert.True(moteur.AvecTeteASaPortee && moteur.AvecPremierContactDispute && moteur.AvecFauteSurDribble && moteur.AvecFauteAerienne && moteur.AvecContactsEtDuels);
        Assert.False(moteur.AvecDefenseCollective || moteur.AvecTirEtGardien || moteur.AvecValeurDuJeu || moteur.AvecPressingSurLaPasse
            || moteur.AvecFermetureDesLignes || moteur.AvecSortirOuTenir || moteur.AvecCorrectionsDuDiagnostic || moteur.AvecSortieGardee || moteur.AvecValeurDeLaPossession);
        moteur.AvecFauteSurDribble = false;
        Assert.False(moteur.AvecContactsEtDuels);
        Assert.True(moteur.AvecTeteASaPortee && moteur.AvecPremierContactDispute && moteur.AvecFauteAerienne);
        moteur.AvecContactsEtDuels = false;
        Assert.False(moteur.AvecTeteASaPortee || moteur.AvecPremierContactDispute || moteur.AvecFauteSurDribble || moteur.AvecFauteAerienne);
        moteur.AvecPremierContactDispute = true;
        Assert.True(moteur.AvecPremierContactDispute && !moteur.AvecTeteASaPortee && !moteur.AvecFauteSurDribble && !moteur.AvecFauteAerienne && !moteur.AvecContactsEtDuels);

        Assert.Equal(NomsDesRegles, new[] { MoteurAgents.RegleTeteASaPortee, MoteurAgents.ReglePremierContactDispute, MoteurAgents.RegleFauteSurDribble, MoteurAgents.RegleFauteAerienne });
        Assert.Equal(MoteurAgents.ReglesQuOnPeutAllumer, LectureDesSituations.ReglesQuOnPeutAllumer);
        Assert.Equal(NomsDesRegles, MoteurAgents.ReglesQuOnPeutAllumer.SkipLast(19).TakeLast(4));
        Assert.Equal(MoteurAgents.RegleFauteSurDribble, LectureDesSituations.RegleFauteSurDribble);
        Assert.Equal(MoteurAgents.CleDeLaFrappeEnCours, LectureDesSituations.CleDeLaFrappeEnCours);
        Assert.Equal(MoteurAgents.CleDesTiragesDuDuelAerien, LectureDesSituations.CleDesTiragesDuDuelAerien);

        Assert.False(InterrupteursDesContactsEtDuels.Eteints.UneRegleAllumee);
        Assert.Equal("", InterrupteursDesContactsEtDuels.Eteints.Noms());
        Assert.Equal("R170, R171, R172, R173", InterrupteursDesContactsEtDuels.Allumes.Noms());
        Assert.Equal("R170, R172", new InterrupteursDesContactsEtDuels(TeteASaPortee: true, FauteSurDribble: true).Noms());
        Assert.Equal("R171", new InterrupteursDesContactsEtDuels(PremierContactDispute: true).Noms());
        Assert.Equal("R173", new InterrupteursDesContactsEtDuels(FauteAerienne: true).Noms());

        Assert.Equal(CompteursDesContactsEtDuels.Prefixe, RenduDuLotDifferencie.PrefixeDesContactsEtDuels);
        Assert.Equal(CompteursDesContactsEtDuels.TypesDeFaute, RenduDuLotDifferencie.TypesDeFaute.Select(t => t.Cle));
        Assert.Equal(CompteursDesContactsEtDuels.Zones, RenduDuLotDifferencie.ZonesDUneFaute.Select(z => z.Cle));
    }

    // ================================================================== R170 : la tête à sa portée (S118)

    [Theory(DisplayName = "S118 (R170) : A9, seul sous un long ballon, le joue de la tête quand il descend à SA portée : allumée, 2,10 m au point (38,92 ; 0), au pas 9 ; « sans-regle », 2,60 m au point (38,33 ; 0), au pas 9 ; « grand » (195, détente 80 : portée 2,43 m), 2,43 m au point (38,53 ; 0) ; « petit » (165, détente 20 : portée 1,77 m), 1,77 m au point (39,29 ; 0), au pas 10 ; à chaque fois ligne « tete », « duel » non, et la passe de A6 « recue »")]
    [InlineData("s118", 9, 2.10, 38.92)]
    [InlineData("s118-sans-regle", 9, 2.60, 38.33)]
    [InlineData("s118-grand", 9, 2.43, 38.53)]
    [InlineData("s118-petit", 10, 1.77, 39.29)]
    public void R170_S118(string scene, long pas, double hauteur, double u)
    {
        Partie p = Jouer(scene);
        Evenement tete = Tete(p);
        Assert.Equal((pas, 9, "A", "non"), (tete.Pas, tete.Joueur!.Value, tete.Equipe, Champ(tete, "duel")));
        Proche(hauteur, double.Parse(Champ(tete, "hauteur"), System.Globalization.CultureInfo.InvariantCulture), "hauteur de la tête");
        AuPoint((u, 0.0), Lieu(tete), "point de la tête");
        Evenement passe = p.Faits.Single(e => e.Genre == "passe");
        Assert.Equal((0L, 6, "recue", pas.ToString()), (passe.Pas, passe.Joueur!.Value, passe.Issue, Champ(passe, "pas_fin")));
        Assert.DoesNotContain(p.Faits, e => e.Genre == "duel" && e.Pas <= pas);
        // Compteurs (a) : une tête sans duel, à cette hauteur ; la portée refuse un contact que la fenêtre commune donnait, sauf sans la règle.
        Assert.Equal((0L, 1L), (p.Compte("tetes_avec_duel"), p.Compte("tetes_sans_duel")));
        Assert.Equal((long)Math.Round(hauteur * 100), p.Compte("hauteurs_des_tetes_cm"));
        Assert.Equal(scene == "s118-sans-regle" ? 0L : 1L, p.Compte("contacts_refuses_par_la_portee"));
        Assert.Equal(scene == "s118-sans-regle" ? 0L : 1L, p.Compte("regle.r170"));
    }

    [Fact(DisplayName = "R170, test de sens 3, le test exact : avec une portée d'au moins 2,6 m pour tous (taille 200, détente 100 : 2,60 m), le journal de S118 est le même, ligne pour ligne, règle allumée ou éteinte ; et aucun contact n'est compté refusé par la portée")]
    public void R170_TestExact()
    {
        Partie avec = Jouer("s118-tous-grands"), sans = Jouer("s118-tous-grands-sans-regle");
        Assert.Equal(sans.Empreinte, avec.Empreinte);
        Assert.Equal(sans.Lignes.Count, avec.Lignes.Count);
        Assert.Equal(sans.Faits.Select(e => (e.Pas, e.Genre, e.Joueur, e.Issue, e.Position)), avec.Faits.Select(e => (e.Pas, e.Genre, e.Joueur, e.Issue, e.Position)));
        Assert.Equal((1L, 0L), (avec.Compte("regle.r170"), sans.Compte("regle.r170")));
        Assert.Equal(0L, avec.Compte("contacts_refuses_par_la_portee"));
        Proche(2.60, double.Parse(Champ(Tete(avec), "hauteur"), System.Globalization.CultureInfo.InvariantCulture), "hauteur");
    }

    [Fact(DisplayName = "R170, test de sens 3 : un joueur plus grand, toutes choses égales, ne touche jamais le ballon plus tard : dans S118, de 150 à 210 cm (détente 50), le pas de la tête ne croît jamais avec la taille, le point de contact ne s'éloigne jamais sur la trajectoire, la hauteur ne baisse jamais ; elle vaut la portée du joueur tant que celle-ci reste sous 2,6 m, puis 2,6 m")]
    public void R170_LePlusGrandJamaisPlusTard()
    {
        long pasDAvant = long.MaxValue;
        double uDAvant = double.MaxValue, hauteurDAvant = 0.0;
        for (int taille = 150; taille <= 210; taille += 10)
        {
            Partie p = Jouer("s118", o => JoueurDe(o, "A", 9)["attributs"] = new JsonObject { ["taille"] = taille });
            Evenement tete = Tete(p);
            double h = double.Parse(Champ(tete, "hauteur"), System.Globalization.CultureInfo.InvariantCulture), u = Lieu(tete).U;
            Assert.True(tete.Pas <= pasDAvant && u <= uDAvant + 1e-9 && h >= hauteurDAvant - 1e-9, $"taille {taille} : pas {tete.Pas} (avant {pasDAvant}), u {u} (avant {uDAvant}), hauteur {h} (avant {hauteurDAvant})");
            // Portée : taille / 100 + 0,6 × 0,5 + 0,2 × 0 ; plafonnée par « ballon.hauteur_tete ».
            Proche(Math.Min(2.6, taille / 100.0 + 0.3), h, $"hauteur à la taille {taille}");
            (pasDAvant, uDAvant, hauteurDAvant) = (tete.Pas, u, h);
        }
    }

    [Fact(DisplayName = "R170, point 4 : une portée au plus égale à la hauteur du pied : le joueur ne joue jamais de la tête. Avec « ballon.hauteur_pied » monté à 1,9 m dans une copie : A9 « petit » (portée 1,77 m, dessous) ne joue pas le ballon de la tête, il le contrôle (aucune ligne « tete ») ; A9 de 180 cm (portée 2,10 m, dessus) le joue de la tête à 2,10 m ; au réglage du jeu (1,0 m), le petit le joue de la tête à 1,77 m (S118 « petit »)")]
    public void R170_PorteeSousLePied()
    {
        Partie petit = Jouer("s118-petit", reglage: ("ballon.hauteur_pied", "1.9"));
        Assert.DoesNotContain(petit.Faits, e => e.Genre == "tete");
        Assert.Contains(petit.Faits, e => e.Genre == "controle" && e.Joueur == 9 && e.Equipe == "A");
        Assert.Equal((0L, 0L), (petit.Compte("tetes_sans_duel"), petit.Compte("tetes_avec_duel")));
        Partie moyen = Jouer("s118", reglage: ("ballon.hauteur_pied", "1.9"));
        Assert.Equal("2.10", Champ(Tete(moyen), "hauteur"));
        Assert.Equal("1.77", Champ(Tete(Jouer("s118-petit")), "hauteur"));
    }

    [Fact(DisplayName = "R170 : le plafond de tête d'un joueur est min(« ballon.hauteur_tete » ; sa portée) : 2,10 m aux attributs 50 et à 180 cm, 2,43 m à 195 cm et détente 80, 1,77 m à 165 cm et détente 20, 2,60 m à 200 cm et détente 100 (lu sur la photo de S118 et de ses variantes) ; règle éteinte : 2,60 m pour tous")]
    public void R170_PlafondDeTete()
    {
        foreach ((string scene, double plafond) in new[] { ("s118", 2.10), ("s118-grand", 2.43), ("s118-petit", 1.77), ("s118-tous-grands", 2.60) })
        {
            Partie p = Jouer(scene);
            JoueurVu a9 = p.Photos[0].Joueurs.Single(j => j.Equipe == "A" && j.Numero == 9);
            var allumee = new PhysiqueDuPas(new LecteurDeReglages(p.Entree.ReglagesMoteur)) { ContactsEtDuels = new InterrupteursDesContactsEtDuels(TeteASaPortee: true) };
            Assert.Equal(plafond, allumee.PlafondDeTete(a9), 9);
            // Règle éteinte : « ballon.hauteur_tete » pour tous.
            Assert.Equal(2.6, new PhysiqueDuPas(new LecteurDeReglages(p.Entree.ReglagesMoteur)).PlafondDeTete(a9), 9);
        }
    }

    // ================================================================== R171 : on dispute le premier contact (S119)

    private static EnvoyeVu Envoye(Partie p, string equipe, long pas = 1) => p.Photos[pas].BallonDispute!.De(equipe);

    [Fact(DisplayName = "S119 (R171, l'autre bouge) : A9 a son point de tête en (34,8 ; 0), au pas 4 ; B4, à 1,6155 m de ce point, y arriverait en 0,5548 s, dans la tolérance (0,4 + 1,5 / 7 = 0,6143 s) : allumée, dès le premier pas la cible de B4 est (34,8 ; 0), point de tête, pas 4, et il court vers A9 ; « sans-regle », sa cible est (36 ; 0), son point de tête de R108, pas 5 ; les envoyés sont les mêmes ; compteur : un envoyé déplacé, zéro sans la règle")]
    public void R171_S119()
    {
        Partie avec = Jouer("s119"), sans = Jouer("s119-sans-regle");
        foreach (Partie p in new[] { avec, sans })
        {
            EnvoyeVu a = Envoye(p, "A");
            Assert.Equal((9, true, (long?)4), (a.Numero, a.PointDeTete, a.PasDuBallon));
            AuPoint((34.8, 0.0), (a.X + 52.5, -a.Y), "point de A9");
            Assert.Equal(4, Envoye(p, "B").Numero);
            Assert.Equal(1L, p.Compte("vols_disputes"));
        }
        EnvoyeVu b = Envoye(avec, "B");
        Assert.Equal((true, (long?)4), (b.PointDeTete, b.PasDuBallon));
        AuPoint((34.8, 0.0), (b.X + 52.5, -b.Y), "cible de B4, règle allumée");
        EnvoyeVu bSans = Envoye(sans, "B");
        Assert.Equal((true, (long?)5), (bSans.PointDeTete, bSans.PasDuBallon));
        AuPoint((36.0, 0.0), (bSans.X + 52.5, -bSans.Y), "cible de B4, règle éteinte");
        Assert.Equal((1L, 0L), (avec.Compte("envoyes_deplaces"), sans.Compte("envoyes_deplaces")));
        // Il garde ce point aux pas suivants, et il y court : au pas 3 il est plus près de (34,8 ; 0) qu'au départ, et plus près que sans la règle.
        Assert.Equal(b, Envoye(avec, "B", 3));
        static double Reste(Partie p, long pas) { (double u, double v) = UV(J(p.Au(pas), "B", 4).Position); return Math.Sqrt((u - 34.8) * (u - 34.8) + v * v); }
        Assert.True(Reste(avec, 3) < Reste(avec, 0) - 0.2 && Reste(avec, 3) < Reste(sans, 3) - 0.05, $"avec {Reste(avec, 3)}, sans {Reste(sans, 3)}, départ {Reste(avec, 0)}");
        Assert.Equal("interception", J(avec.Au(1), "B", 4).ChampsAjoutes[0].Valeur.EnJson().Trim('"'));
        // Le contact : la tête de A9 au pas 4, à sa portée (2,10 m) ; le journal dit qu'il n'y a pas duel (B4 hors du rayon).
        Evenement tete = Tete(avec);
        Assert.Equal((4L, 9, "non"), (tete.Pas, tete.Joueur!.Value, Champ(tete, "duel")));
        // Deux fois la même scène : le même match.
        Assert.Equal(avec.Empreinte, Jouer("s119").Empreinte);
    }

    [Fact(DisplayName = "S119 « trop-loin » (R171) et test de sens 4 : B4 en (37,5 ; 1,8) atteindrait (34,8 ; 0) en 1,0595 s, hors de la tolérance, et n'a aucun point de tête : sa cible est le point de chute (39,53 ; 0), avec la règle comme sans elle (même empreinte, aucun envoyé déplacé). À la limite : B4 à 1,709 m du point (en (36,4 ; 0,6)) est déplacé, à 1,803 m (en (36,5 ; 0,6)) il ne l'est pas (limite : 1,755 m)")]
    public void R171_TropLoin()
    {
        Partie avec = Jouer("s119-trop-loin"), sans = Jouer("s119-trop-loin-sans-regle");
        foreach (Partie p in new[] { avec, sans })
        {
            EnvoyeVu b = Envoye(p, "B");
            Assert.Equal((4, false, (long?)null), (b.Numero, b.PointDeTete, b.PasDuBallon));
            AuPoint((39.53, 0.0), (b.X + 52.5, -b.Y), "cible de B4");
            Assert.Equal(0L, p.Compte("envoyes_deplaces"));
        }
        Assert.Equal(sans.Empreinte, avec.Empreinte);

        Partie dedans = Jouer("s119", o => JoueurDe(o, "B", 4)["position"] = Nombres(36.4, 0.6));
        Partie dehors = Jouer("s119", o => JoueurDe(o, "B", 4)["position"] = Nombres(36.5, 0.6));
        AuPoint((34.8, 0.0), (Envoye(dedans, "B").X + 52.5, -Envoye(dedans, "B").Y), "à 1,709 m : déplacé");
        AuPoint((36.0, 0.0), (Envoye(dehors, "B").X + 52.5, -Envoye(dehors, "B").Y), "à 1,803 m : il garde son point");
        Assert.Equal((1L, 0L), (dedans.Compte("envoyes_deplaces"), dehors.Compte("envoyes_deplaces")));
    }

    [Fact(DisplayName = "R171, la tolérance : un envoyé prend le point du premier contact si son temps d'accès est au plus t_c + « duel_aerien.rayon » / sa vitesse maximale, à un milliardième près : 0,5548 s contre 0,4 + 0,2143 : oui ; 1,0595 s : non ; l'égalité : oui ; un milliardième et demi de plus : non ; sans vitesse (tolérance absente) : jamais ; la tolérance d'un joueur aux attributs 50 est 1,5 / 7 s")]
    public void R171_Tolerance()
    {
        Assert.True(PhysiqueDuPas.PeutDisputerLePremierContact(0.5548, 0.4, 1.5 / 7.0));
        Assert.False(PhysiqueDuPas.PeutDisputerLePremierContact(1.0595, 0.4, 1.5 / 7.0));
        Assert.True(PhysiqueDuPas.PeutDisputerLePremierContact(0.4 + 1.5 / 7.0, 0.4, 1.5 / 7.0));
        Assert.False(PhysiqueDuPas.PeutDisputerLePremierContact(0.4 + 1.5 / 7.0 + 1.5e-9, 0.4, 1.5 / 7.0));
        Assert.False(PhysiqueDuPas.PeutDisputerLePremierContact(0.0, 0.4, null));
        Partie p = Jouer("s119");
        var physique = new PhysiqueDuPas(new LecteurDeReglages(p.Entree.ReglagesMoteur));
        JoueurVu b4 = p.Photos[0].Joueurs.Single(j => j.Equipe == "B" && j.Numero == 4);
        Assert.Equal(1.5 / 7.0, physique.ToleranceDuPremierContact(b4)!.Value, 9);
    }

    [Fact(DisplayName = "S119 « miroir » (R171, test de sens 6) : la même scène jouée par B vers u = 0 : A4 prend le point de B9, (70,2 ; 0), pas 4 ; à chaque pas jusqu'à la tête, les deux joueurs sont aux places en miroir de S119, au centimètre ; la tête de B9 est au pas 4, au point miroir")]
    public void R171_Miroir()
    {
        Partie p = Jouer("s119"), m = Jouer("s119-miroir");
        EnvoyeVu a4 = Envoye(m, "A"), b9 = Envoye(m, "B");
        Assert.Equal((4, true, (long?)4, 9, true, (long?)4), (a4.Numero, a4.PointDeTete, a4.PasDuBallon, b9.Numero, b9.PointDeTete, b9.PasDuBallon));
        AuPoint((70.2, 0.0), (a4.X + 52.5, -a4.Y), "cible de A4");
        Assert.Equal(1L, m.Compte("envoyes_deplaces"));
        for (long pas = 0; pas <= 4; pas++)
        {
            PointCm a9 = J(p.Au(pas), "A", 9).Position, b4 = J(p.Au(pas), "B", 4).Position;
            Assert.Equal(new PointCm(-a9.X, -a9.Y), J(m.Au(pas), "B", 9).Position);
            Assert.Equal(new PointCm(-b4.X, -b4.Y), J(m.Au(pas), "A", 4).Position);
        }
        Evenement tete = Tete(p), miroir = Tete(m);
        Assert.Equal((tete.Pas, 9, "B", new PointCm(-tete.Position!.Value.X, -tete.Position!.Value.Y)), (miroir.Pas, miroir.Joueur!.Value, miroir.Equipe, miroir.Position!.Value));
    }

    // ================================================================== R172 : le dribble peut finir en faute (S120)

    private static string IssueDuDuel(Partie p) => p.Faits.Single(e => e.Genre == "duel" && e.Pas == 1).Issue!;

    [Fact(DisplayName = "S120 (R172) : A7 dribble B6, de face et à l'arrêt, sans tacle : chance du défenseur 0,65, chance de faute 0,10. Tirages (arbitre 0,05 ; duel 0,70) : faute de B6 sur A7, lignes « duel » (issue faute, déclencheur dribble), « faute », « ballon_mort », coup franc pour A en (70 ; 0) ; (0,50 ; 0,70) : pas de faute, B6 éliminé ; « sans-regle », un seul tirage (0,05) : B6 gagne le ballon, aucune faute ; encadrement : (0,0999 ; x) faute, (0,10 ; 0,64) ballon gagné, (0,10 ; 0,66) éliminé")]
    public void R172_S120()
    {
        Partie faute = Jouer("s120");
        Evenement[] e = faute.Du(1).Where(x => x.Genre != "phase").ToArray();
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, e.Select(x => x.Genre));
        Assert.Equal(("faute", "sol", "dribble", "7", "6", "6"), (e[0].Issue, Champ(e[0], "sorte"), Champ(e[0], "declencheur"), Champ(e[0], "porteur"), Champ(e[0], "defenseur"), Champ(e[0], "perdant")));
        Assert.Equal((6, "B", "coup_franc", "7"), (e[1].Joueur!.Value, e[1].Equipe, e[1].Issue, Champ(e[1], "victime")));
        Assert.Equal(("faute", "A"), (e[2].Issue, Champ(e[2], "equipe_remise")));
        AuPoint((70.0, 0.0), Lieu(e[1]), "lieu de la faute");
        AuPoint((70.0, 0.0), UV(faute.Au(30).Ballon.Position), "lieu du coup franc");
        Assert.Equal((1L, 0L, 0L, 1L, 0L), (faute.Compte("fautes.dribble"), faute.Compte("fautes.tacle"), faute.Compte("fautes.aerienne"), faute.Compte("dribbles_seuls"), faute.Compte("duels_avec_tacle")));
        // (70 ; 0) est à 35 m de la ligne de but de B, la limite même de son tiers défensif : la limite est rangée au milieu.
        Assert.Equal((1L, 0L, 1L, 0L), (faute.Compte("fautes_zone.milieu"), faute.Compte("fautes_dans_la_surface"), faute.Compte("fautes_de.B"), faute.Compte("fautes_de.A")));

        Partie sansFaute = Jouer("s120-pas-de-faute");
        Assert.Equal("defenseur_elimine", IssueDuDuel(sansFaute));
        Assert.DoesNotContain(sansFaute.Faits, x => x.Genre == "faute");
        Assert.Equal((0L, 1L), (sansFaute.Compte("fautes.dribble"), sansFaute.Compte("dribbles_seuls")));

        Partie sansRegle = Jouer("s120-sans-regle");
        Assert.Equal("ballon_gagne", IssueDuDuel(sansRegle));
        Assert.DoesNotContain(sansRegle.Faits, x => x.Genre == "faute");
        Assert.Equal((0L, 0L), (sansRegle.Compte("fautes.dribble"), sansRegle.Compte("regle.r172")));

        string Avec(double uArbitre, double uDuel) => IssueDuDuel(Jouer("s120", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(uArbitre, uDuel)));
        Assert.Equal(("faute", "ballon_gagne", "defenseur_elimine"), (Avec(0.0999, 0.99), Avec(0.10, 0.64), Avec(0.10, 0.66)));
    }

    [Fact(DisplayName = "S120 « de-dos » (R172) : B6 dans le dos de A7 : chance de faute 0,25 (« faute.base » + « faute.part_dos »), chance du défenseur 0,35 ; tirages (0,20 ; 0,70) : faute ; de face (« de-face »), le même 0,20 ne donne pas de faute ; encadrement de dos : (0,2499 ; x) faute, (0,25 ; 0,34) ballon gagné, (0,25 ; 0,36) éliminé")]
    public void R172_DeDos()
    {
        Assert.Equal("faute", IssueDuDuel(Jouer("s120-de-dos")));
        Assert.Equal("defenseur_elimine", IssueDuDuel(Jouer("s120-de-face")));
        string Avec(double uArbitre, double uDuel) => IssueDuDuel(Jouer("s120-de-dos", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(uArbitre, uDuel)));
        Assert.Equal(("faute", "ballon_gagne", "defenseur_elimine"), (Avec(0.2499, 0.99), Avec(0.25, 0.34), Avec(0.25, 0.36)));
    }

    [Fact(DisplayName = "S120 « il-arrive » (R172, l'autre bouge) : B6 court vers A7 à 3 m/s au pas du duel : sa chance au duel monte à 0,725 (0,70 lui donne le ballon ; à l'arrêt il était éliminé) ; la chance de faute reste 0,10 : (0,10 ; 0,70) pas de faute, (0,0999 ; x) faute ; encadrement du duel : (0,10 ; 0,72) ballon gagné, (0,10 ; 0,73) éliminé")]
    public void R172_IlArrive()
    {
        Partie p = Jouer("s120-il-arrive");
        Assert.Equal("ballon_gagne", IssueDuDuel(p));
        Assert.DoesNotContain(p.Faits, x => x.Genre == "faute");
        AuPoint((71.8, 0.0), Lieu(p.Faits.Single(x => x.Genre == "possession" && x.Pas == 1)), "place de B6 au duel");
        string Avec(double uArbitre, double uDuel) => IssueDuDuel(Jouer("s120-il-arrive", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(uArbitre, uDuel)));
        Assert.Equal(("faute", "ballon_gagne", "defenseur_elimine"), (Avec(0.0999, 0.99), Avec(0.10, 0.72), Avec(0.10, 0.73)));
    }

    [Fact(DisplayName = "S120 « surface » (R172, test de sens 5) : la faute de B6 dans sa propre surface, en (90 ; 5), ne donne pas de penalty : le coup franc de A est ramené sur la limite, en (88,5 ; 5) ; compteur « dans la surface » : 1 ; zone : tiers défensif du fautif")]
    public void R172_Surface()
    {
        Partie p = Jouer("s120-surface");
        Evenement faute = p.Faits.Single(x => x.Genre == "faute");
        Assert.Equal((6, "B", "7"), (faute.Joueur!.Value, faute.Equipe, Champ(faute, "victime")));
        AuPoint((90.0, 5.0), Lieu(faute), "lieu de la faute");
        AuPoint((88.5, 5.0), Lieu(p.Faits.Single(x => x.Genre == "phase" && x.Issue == "phase_arretee")), "lieu du coup franc");
        AuPoint((88.5, 5.0), UV(p.Au(30).Ballon.Position), "ballon posé");
        Assert.Equal((1L, 1L, 1L), (p.Compte("fautes.dribble"), p.Compte("fautes_dans_la_surface"), p.Compte("fautes_zone.tiers_defensif")));
    }

    private static Intention Rester(JoueurVu j, Geste? geste = null) => new(new Deplacement(j.X, j.Y, 0.0, "placement"), geste);

    private static Geste GesteDribbler(int adversaire, params double[] tirages) =>
        new("DRIBBLER", Valeur.Objet(new[] { new Champ("adversaire", Valeur.De(adversaire)) }),
            tirages.Length > 0 ? PhysiqueDuPas.ErreurImposee : Geste.ErreurTiree, tirages.Length > 0 ? tirages : null);

    /// <summary>Le pas 1 de la scène de s31-force (A7 porteur en (55 ; 0), B4 de face en (56 ; 0), tacle 30 : chance du défenseur 0,53), A7 dribble B4 ; rend les événements et le tirage suivant de chaque flux.</summary>
    private static (IReadOnlyList<Evenement> Evenements, double ArbitreSuivant, double PhysiqueSuivant) UnDribble(long graine, bool fauteSurDribble, params double[] tirages)
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s31-force"), graine);
        EtatDuMatch etat = MiseEnPlace.DepuisLeDepart(entree);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur)) { ContactsEtDuels = new InterrupteursDesContactsEtDuels(FauteSurDribble: fauteSurDribble) };
        PhotoDeLInstant photo = etat.Photographier();
        etat.Pas = 1;
        Intention[] intentions = photo.Joueurs.Select(j => Rester(j, j.Equipe == "A" ? GesteDribbler(4, tirages) : null)).ToArray();
        Hasard arbitre = Hasard.Flux(graine, MoteurAgents.FluxArbitre), phys = Hasard.Flux(graine, MoteurAgents.FluxPhysique);
        IReadOnlyList<Evenement> ev = physique.Appliquer(etat, photo, intentions, phys, arbitre);
        return (ev, arbitre.Unite(), phys.Unite());
    }

    [Fact(DisplayName = "R172, ordre des tirages et test de sens 2 : sur un dribble seul, règle allumée, l'arbitre tire d'abord (faute si U < 0,10), puis, sans faute, le flux physique (ballon gagné si U < 0,53) ; avec faute, rien dans le flux physique ; tirages imposés (arbitre ; duel) : aucun flux n'est lu ; règle éteinte : le flux « arbitre » n'est pas tiré (rang inchangé). Le fautif est toujours le défenseur dribblé, la victime le porteur. Graines 1 à 80, issues recalculées à partir des flux")]
    public void R172_OrdreDesTirages()
    {
        int fautes = 0, gagnes = 0, elimines = 0;
        for (long graine = 1; graine <= 80; graine++)
        {
            double a0 = Tirage(graine, MoteurAgents.FluxArbitre, 0), a1 = Tirage(graine, MoteurAgents.FluxArbitre, 1);
            double p0 = Tirage(graine, MoteurAgents.FluxPhysique, 0), p1 = Tirage(graine, MoteurAgents.FluxPhysique, 1);

            var (ev, arbitreSuivant, physiqueSuivant) = UnDribble(graine, fauteSurDribble: true);
            Evenement duel = ev.Single(e => e.Genre == "duel");
            string attendue = a0 < 0.10 ? "faute" : p0 < 0.53 ? "ballon_gagne" : "defenseur_elimine";
            Assert.True(attendue == duel.Issue, $"graine {graine} : {duel.Issue}, attendu {attendue}");
            Assert.Equal(a1, arbitreSuivant);
            Assert.Equal(duel.Issue == "faute" ? p0 : p1, physiqueSuivant);
            if (duel.Issue == "faute")
            {
                fautes++;
                Evenement faute = ev.Single(e => e.Genre == "faute");
                Assert.Equal((4, "B", "7"), (faute.Joueur!.Value, faute.Equipe, Champ(faute, "victime")));
            }
            else
            {
                Assert.DoesNotContain(ev, e => e.Genre == "faute");
                if (duel.Issue == "ballon_gagne") gagnes++; else elimines++;
            }

            // Tirages imposés (arbitre, duel) : aucun flux n'est lu.
            (ev, arbitreSuivant, physiqueSuivant) = UnDribble(graine, fauteSurDribble: true, 0.5, 0.9);
            Assert.Equal("defenseur_elimine", ev.Single(e => e.Genre == "duel").Issue);
            Assert.Equal((a0, p0), (arbitreSuivant, physiqueSuivant));

            // Règle éteinte : rien dans le flux arbitre, un tirage dans le flux physique.
            (ev, arbitreSuivant, physiqueSuivant) = UnDribble(graine, fauteSurDribble: false);
            Assert.Equal(p0 < 0.53 ? "ballon_gagne" : "defenseur_elimine", ev.Single(e => e.Genre == "duel").Issue);
            Assert.Equal((a0, p1), (arbitreSuivant, physiqueSuivant));
        }
        // Les trois issues apparaissent : le test a bien parcouru chaque branche.
        Assert.True(fautes > 0 && gagnes > 0 && elimines > 0, $"fautes {fautes}, gagnés {gagnes}, éliminés {elimines}");
    }

    [Fact(DisplayName = "R172 : la chance de faute d'un dribble seul est borner(« faute.base » + « faute.part_dos » de dos ; « faute.min » ; « faute.max »), sans terme d'agressivité : 0,10 de face et de côté, 0,25 de dos ; les bornes, avec des réglages changés dans une copie (plafond 0,2 : 0,2 de dos ; plancher 0,15 : 0,15 de face) ; R173 : borner(« faute.base ») : 0,10, puis 0,15 au plancher")]
    public void R172_R173_ChancesDeFaute()
    {
        var donnees = new DonneesDuJeu(Depot.Racine);
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), donnees.LireSituation("s120"), 1);
        var physique = new PhysiqueDuPas(new LecteurDeReglages(entree.ReglagesMoteur));
        Assert.Equal(0.10, physique.ChanceDeFauteDUnDribble(EstimationDuDuel.DeFace), 12);
        Assert.Equal(0.10, physique.ChanceDeFauteDUnDribble(EstimationDuDuel.DeCote), 12);
        Assert.Equal(0.25, physique.ChanceDeFauteDUnDribble(EstimationDuDuel.DeDos), 12);
        Assert.Equal(0.10, physique.ChanceDeFauteAerienne(), 12);
        string racine = Depot.CopieDesDonnees();
        EcrireReglageAgents(racine, "faute.max", "0.2");
        EcrireReglageAgents(racine, "faute.min", "0.15");
        var d2 = new DonneesDuJeu(racine);
        var p2 = new PhysiqueDuPas(new LecteurDeReglages(CommandeSituation.Entree(d2, new MoteurAgents(Moteurs.ReglagesTactiquesNonLus), d2.LireSituation("s120"), 1).ReglagesMoteur));
        Assert.Equal((0.2, 0.15, 0.15), (p2.ChanceDeFauteDUnDribble(EstimationDuDuel.DeDos), p2.ChanceDeFauteDUnDribble(EstimationDuDuel.DeFace), p2.ChanceDeFauteAerienne()));
    }

    // ================================================================== R173 : le duel aérien peut finir en faute (S121)

    [Fact(DisplayName = "S121 (R173) : A9 et B4 au duel aérien en (38,92 ; 0), chance de A9 0,50, chance de faute 0,10. Tirages (duel 0,30 ; arbitre 0,05) : A9 gagne, B4, le perdant, est fautif : au pas 9, lignes « duel » (tete_gagnee), « passe » de A6 (recue, touchée par A9), « faute » (B4, victime A9), « ballon_mort » (remise A, dernier toucheur A9) ; aucune ligne « tete » ; coup franc pour A en (38,92 ; 0). (0,30 ; 0,50) : pas de faute, la tête de A9, « duel » oui, à 2,10 m, même journal que « sans-regle ». Encadrement : (0,30 ; 0,0999) faute, (0,30 ; 0,10) tête ; (0,4999 ; 0,05) B4 fautif, (0,50 ; 0,05) A9 fautif")]
    public void R173_S121()
    {
        Partie faute = Jouer("s121");
        Evenement[] e = faute.Du(9).Where(x => x.Genre != "phase").ToArray();
        Assert.Equal(new[] { "duel", "passe", "faute", "ballon_mort" }, e.Select(x => x.Genre));
        Assert.Equal((9, "A", "tete_gagnee", "aerien", "4"), (e[0].Joueur!.Value, e[0].Equipe, e[0].Issue, Champ(e[0], "sorte"), Champ(e[0], "perdant")));
        Assert.Equal((6, "recue", "9"), (e[1].Joueur!.Value, e[1].Issue, e[1].ChampPropre("touche_par")!.Chercher("numero")!.EnJson()));
        Assert.Equal((4, "B", "coup_franc", "9"), (e[2].Joueur!.Value, e[2].Equipe, e[2].Issue, Champ(e[2], "victime")));
        Assert.Equal((9, "A", "faute", "A"), (e[3].Joueur!.Value, e[3].Equipe, e[3].Issue, Champ(e[3], "equipe_remise")));
        AuPoint((38.92, 0.0), Lieu(e[2]), "lieu de la faute");
        AuPoint((38.92, 0.0), UV(faute.Au(30).Ballon.Position), "lieu du coup franc");
        Assert.Equal(0L, faute.Au(9).Ballon.HauteurCm);
        Assert.DoesNotContain(faute.Faits, x => x.Genre == "tete");
        Assert.Null(faute.Photos[9].BallonDispute);
        Assert.Equal((1L, 1L, 1L, 0L, 0L, 0L), (faute.Compte("fautes.aerienne"), faute.Compte("duels_aeriens"), faute.Compte("duels_aeriens_gagnes.A"), faute.Compte("duels_aeriens_gagnes.B"),
            faute.Compte("tetes_avec_duel"), faute.Compte("fautes.dribble")));
        Assert.Equal((1L, 0L, 1L), (faute.Compte("fautes_de.B"), faute.Compte("fautes_dans_la_surface"), faute.Compte("fautes_zone.milieu")));

        Partie sansFaute = Jouer("s121-pas-de-faute"), sansRegle = Jouer("s121-sans-regle");
        Evenement tete = sansFaute.Faits.Single(x => x.Genre == "tete");
        Assert.Equal((9L, 9, "A", "oui", "2.10"), (tete.Pas, tete.Joueur!.Value, tete.Equipe, Champ(tete, "duel"), Champ(tete, "hauteur")));
        Assert.DoesNotContain(sansFaute.Faits, x => x.Genre == "faute");
        Assert.Equal(sansRegle.Empreinte, sansFaute.Empreinte);
        Assert.Equal((0L, 1L, 1L), (sansFaute.Compte("fautes.aerienne"), sansFaute.Compte("tetes_avec_duel"), sansFaute.Compte("duels_aeriens")));
        Assert.Equal((0L, 0L), (sansRegle.Compte("regle.r173"), sansRegle.Compte("fautes.aerienne")));

        (int? Fautif, string? Equipe) Avec(double uPhysique, double uArbitre)
        {
            Evenement? f = Jouer("s121", o => Tirages(o, uPhysique, uArbitre, null)).Faits.SingleOrDefault(x => x.Genre == "faute");
            return (f?.Joueur, f?.Equipe);
        }
        Assert.Equal(((int?)4, "B"), Avec(0.30, 0.0999));
        Assert.Equal(((int?)null, (string?)null), Avec(0.30, 0.10));
        Assert.Equal(((int?)4, "B"), Avec(0.4999, 0.05));
        Assert.Equal(((int?)9, "A"), Avec(0.50, 0.05));
    }

    [Fact(DisplayName = "S121 « dans-sa-surface » (R173, test de sens 5) : passe de B6 pour B9 dans la surface de A ; tirages (0,70 ; 0,05) : B9 gagne, A4 est fautif dans sa propre surface, au point (12,17 ; 0) ; aucun penalty : le coup franc de B est ramené sur la limite, en (16,5 ; 0) ; la passe de B6 est « recue ». Avec (0,30 ; 0,05) : A4 gagne, B9 fautif : la passe de B6 est « contree » (touchée par A4), coup franc pour A sur place, en (12,17 ; 0) (ce n'est pas la surface du fautif)")]
    public void R173_DansSaSurface()
    {
        Partie p = Jouer("s121-dans-sa-surface");
        Evenement faute = p.Faits.Single(x => x.Genre == "faute");
        Assert.Equal((4, "A", "9"), (faute.Joueur!.Value, faute.Equipe, Champ(faute, "victime")));
        AuPoint((12.17, 0.0), Lieu(faute), "lieu de la faute");
        AuPoint((16.5, 0.0), UV(p.Au(30).Ballon.Position), "lieu du coup franc");
        Assert.Equal("recue", p.Faits.Single(x => x.Genre == "passe").Issue);
        Assert.Equal((1L, 1L, 1L, 1L), (p.Compte("fautes.aerienne"), p.Compte("fautes_dans_la_surface"), p.Compte("fautes_zone.tiers_defensif"), p.Compte("duels_aeriens_gagnes.B")));

        Partie contree = Jouer("s121-dans-sa-surface", o => Tirages(o, 0.30, 0.05, null));
        Evenement f2 = contree.Faits.Single(x => x.Genre == "faute");
        Assert.Equal((9, "B", "4"), (f2.Joueur!.Value, f2.Equipe, Champ(f2, "victime")));
        Evenement passe = contree.Faits.Single(x => x.Genre == "passe");
        Assert.Equal(("contree", "4"), (passe.Issue, passe.ChampPropre("touche_par")!.Chercher("numero")!.EnJson()));
        AuPoint((12.17, 0.0), UV(contree.Au(30).Ballon.Position), "coup franc de A, sur place");
        Assert.Equal((0L, 1L), (contree.Compte("fautes_dans_la_surface"), contree.Compte("fautes_zone.tiers_offensif")));
    }

    [Fact(DisplayName = "R173, ordre des tirages et test de sens 2 : sans tirage imposé, graines 1 à 60 : le gagnant du duel de S121 est A9 si le premier tirage du flux « physique » est sous 0,50, et il y a faute si le premier tirage du flux « arbitre » est sous 0,10 ; le fautif est toujours le perdant ; règle éteinte, jamais de faute et le même gagnant. Faute sifflée : le z de la tête n'est pas tiré (le journal est le même avec un z imposé)")]
    public void R173_OrdreDesTirages()
    {
        int fautes = 0, tetes = 0, gagnesParA = 0;
        for (long graine = 1; graine <= 60; graine++)
        {
            double a0 = Tirage(graine, MoteurAgents.FluxArbitre, 0), p0 = Tirage(graine, MoteurAgents.FluxPhysique, 0);
            Partie p = Jouer("s121", o => o.Remove("tirages_du_premier_duel_aerien"), graine: graine);
            Evenement duel = p.Faits.Single(e => e.Genre == "duel" && Champ(e, "sorte") == "aerien");
            int gagnant = p0 < 0.50 ? 9 : 4, perdant = p0 < 0.50 ? 4 : 9;
            Assert.True(duel.Joueur == gagnant && Champ(duel, "perdant") == perdant.ToString(), $"graine {graine} : gagnant {duel.Joueur}, attendu {gagnant}");
            Evenement? faute = p.Faits.SingleOrDefault(e => e.Genre == "faute" && e.Pas == duel.Pas);
            Assert.True((faute != null) == (a0 < 0.10), $"graine {graine} : faute {faute != null}, tirage de l'arbitre {a0}");
            if (faute != null)
            {
                fautes++;
                Assert.Equal((perdant, gagnant.ToString()), (faute.Joueur!.Value, Champ(faute, "victime")));
                Assert.DoesNotContain(p.Faits, e => e.Genre == "tete" && e.Pas == duel.Pas);
            }
            else
            {
                tetes++;
                Assert.Equal(gagnant, p.Faits.Single(e => e.Genre == "tete" && e.Pas == duel.Pas).Joueur);
            }
            if (gagnant == 9) gagnesParA++;
            Partie eteinte = Jouer("s121-sans-regle", o => o.Remove("tirages_du_premier_duel_aerien"), graine: graine);
            Assert.DoesNotContain(eteinte.Faits, e => e.Genre == "faute" && e.Pas == duel.Pas);
            Assert.Equal(gagnant, eteinte.Faits.Single(e => e.Genre == "duel" && Champ(e, "sorte") == "aerien").Joueur);
        }
        Assert.True(fautes > 0 && tetes > 0 && gagnesParA > 0 && gagnesParA < 60, $"fautes {fautes}, têtes {tetes}, gagnés par A {gagnesParA}");
        Assert.Equal(Jouer("s121").Empreinte, Jouer("s121", o => Tirages(o, 0.30, 0.05, 2.5)).Empreinte);
    }

    [Fact(DisplayName = "R173, sans frappe en cours : le même duel sur un ballon libre que personne n'a frappé (clé « frappe_en_cours » retirée) : la faute s'écrit sans ligne de frappe : « duel », « faute », « ballon_mort » ; le dernier toucheur est la victime")]
    public void R173_SansFrappeEnCours()
    {
        Partie p = Jouer("s121", o => o.Remove("frappe_en_cours"));
        Evenement duel = p.Faits.Single(e => e.Genre == "duel" && Champ(e, "sorte") == "aerien");
        Evenement[] e = p.Faits.Where(x => x.Pas == duel.Pas && x.Genre != "phase").ToArray();
        Assert.Equal(new[] { "duel", "faute", "ballon_mort" }, e.Select(x => x.Genre));
        Assert.DoesNotContain(p.Faits, x => x.Genre == "passe");
        Assert.Equal((4, "B", 9, "A"), (e[1].Joueur!.Value, e[1].Equipe, e[2].Joueur!.Value, e[2].Equipe));
    }

    // ================================================================== la lecture des clés nouvelles d'une situation

    private static string Refus(string situation, Action<JsonObject> changer)
    {
        string racine = Ecrire(situation, changer);
        return Assert.Throws<ErreurDeDonnees>(() => new DonneesDuJeu(racine).LireSituation(situation)).Message;
    }

    private static JsonObject Fragment(string message)
    {
        string exemple = message.Split("Exemple : ")[^1].Trim();
        return JsonNode.Parse("{" + exemple + "}")!.AsObject();
    }

    [Fact(DisplayName = "Situations, clé « frappe_en_cours » (chantier 5) : refusée avec un ballon tenu, un passeur non posé, un visé non posé, un visé qui est le passeur, une clé de trop ; acceptée avec un visé « null » ; chaque message donne un exemple, et l'exemple, recopié dans S118, se lit")]
    public void Lecture_FrappeEnCours()
    {
        string tenu = Refus("s118", o => o["ballon"] = new JsonObject { ["etat"] = "tenu", ["porteur"] = new JsonObject { ["equipe"] = "A", ["numero"] = 9 }, ["position"] = null, ["hauteur"] = 0, ["vitesse"] = Nombres(0, 0, 0), ["remise"] = null });
        Assert.Contains("demande un ballon « libre »", tenu);
        string passeur = Refus("s118", o => o["frappe_en_cours"]!["passeur"]!["numero"] = 8);
        string vise = Refus("s118", o => o["frappe_en_cours"]!["vise"] = 10);
        Assert.Contains("Le fichier contient 10", vise);
        string luiMeme = Refus("s118", o => o["frappe_en_cours"]!["vise"] = 6);
        string deTrop = Refus("s118", o => o["frappe_en_cours"]!["hauteur"] = 3);
        Assert.Contains("« passeur » désigne le joueur 8 de l'équipe A, qui n'est pas posé dans « joueurs »", passeur);
        foreach (string message in new[] { tenu, passeur, vise, luiMeme })
        {
            Assert.Contains("Exemple : \"frappe_en_cours\": { \"passeur\": { \"equipe\": \"A\", \"numero\": 6 }, \"vise\": 9 }", message);
            JsonObject exemple = Fragment(message);
            Partie p = Jouer("s118", o => o["frappe_en_cours"] = exemple["frappe_en_cours"]!.DeepClone());
            Assert.Equal(9, Tete(p).Joueur);
        }
        Assert.Contains("Clé inconnue", deTrop);
        Assert.Contains("frappe_en_cours → hauteur", deTrop);
        // Une passe vers personne : elle se lit et se joue (A9, le plus proche, y va comme un partenaire non visé).
        Partie versPersonne = Jouer("s118", o => o["frappe_en_cours"]!["vise"] = null);
        Assert.Equal("null", Champ(versPersonne.Faits.Single(e => e.Genre == "passe"), "vise"));
    }

    [Fact(DisplayName = "Situations, clé « tirages_du_premier_duel_aerien » (chantier 5) : refusée si « u_physique » ou « u_arbitre » sort de 0 à 1, si « z » sort de −3 à +3, s'il manque une clé ; « null » accepté pour « u_arbitre » et « z » ; chaque message donne un exemple, et l'exemple, recopié dans S121, se lit et donne la faute")]
    public void Lecture_TiragesDuDuelAerien()
    {
        string[] messages =
        {
            Refus("s121", o => Tirages(o, 1.5, 0.05, null)),
            Refus("s121", o => Tirages(o, 0.3, -0.1, null)),
            Refus("s121", o => Tirages(o, 0.3, 0.05, 3.5)),
        };
        Assert.Contains("u_physique", messages[0]);
        Assert.Contains("u_arbitre", messages[1]);
        Assert.Contains("z de −3 à +3", messages[2]);
        foreach (string message in messages)
        {
            Assert.Contains("Exemple : \"tirages_du_premier_duel_aerien\": { \"u_physique\": 0.3, \"u_arbitre\": 0.05, \"z\": 0 }", message);
            JsonObject exemple = Fragment(message);
            Partie p = Jouer("s121", o => o["tirages_du_premier_duel_aerien"] = exemple["tirages_du_premier_duel_aerien"]!.DeepClone());
            Assert.Equal(4, p.Faits.Single(e => e.Genre == "faute").Joueur);
        }
        Assert.Contains("Clé manquante", Refus("s121", o => o["tirages_du_premier_duel_aerien"]!.AsObject().Remove("z")));
    }

    [Fact(DisplayName = "Situations, DRIBBLER imposé (R172, point 2) : avec la règle « faute_sur_dribble » allumée, deux tirages (l'arbitre, puis le duel) ; un seul est refusé ; sans la règle, un seul, deux sont refusés ; trois toujours ; les exemples des messages, recopiés dans la scène, se lisent")]
    public void Lecture_TiragesDuDribble()
    {
        string unSeul = Refus("s120", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(0.5));
        Assert.Contains("allume la règle « faute_sur_dribble » (R172) : l'arbitre tire d'abord", unSeul);
        Assert.Contains("Exemple : \"erreur\": \"imposee\", \"tirages\": [0.5, 0.7]", unSeul);
        string deux = Refus("s120-sans-regle", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(0.5, 0.7));
        Assert.Contains("ne vont qu'avec la règle « faute_sur_dribble » (R172) allumée", deux);
        Assert.Contains("Attendu, pour le geste DRIBBLER : un nombre entre crochets, de 0 à 1 : le tirage du duel.", deux);
        Assert.Contains("Exemple : \"erreur\": \"imposee\", \"tirages\": [0.5]", deux);
        Assert.NotEqual("", Refus("s120", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(0.5, 0.7, 0.2)));
        Assert.NotEqual("", Refus("s120-sans-regle", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = Nombres(0.5, 0.7, 0.2)));

        // Les exemples : [0.5, 0.7] avec la règle (pas de faute, 0,7 ≥ 0,65 : éliminé) ; [0.5] sans elle (0,5 < 0,65 : ballon gagné).
        JsonObject avec = Fragment(unSeul), sans = Fragment(deux);
        Assert.Equal("defenseur_elimine", IssueDuDuel(Jouer("s120", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = avec["tirages"]!.DeepClone())));
        Assert.Equal("ballon_gagne", IssueDuDuel(Jouer("s120-sans-regle", o => JoueurDe(o, "A", 7)["geste"]!["tirages"] = sans["tirages"]!.DeepClone())));
    }

    // ================================================================== les compteurs et leur écriture

    [Fact(DisplayName = "Contacts et duels, compteurs : la zone d'une faute se compte par tiers depuis la ligne de but du fautif (moins de 35 m : tiers défensif ; de 35 à 70 m compris : milieu ; au-delà : tiers offensif) ; le bloc écrit dit quelles règles sont allumées (aucune, une, plusieurs, les quatre), « sans objet » sans tête, et toutes les lignes (a) à (d)")]
    public void Compteurs()
    {
        Assert.Equal(("tiers_defensif", "milieu", "milieu", "tiers_offensif"), (CompteursDesContactsEtDuels.Zone(34.99, 105), CompteursDesContactsEtDuels.Zone(35, 105),
            CompteursDesContactsEtDuels.Zone(70, 105), CompteursDesContactsEtDuels.Zone(70.01, 105)));

        static IReadOnlyList<string> Bloc(Dictionary<string, long> v, int matchs = 1) => RenduDuLotDifferencie.ContactsEtDuels(c => v.GetValueOrDefault(c), matchs);
        IReadOnlyList<string> vide = Bloc(new());
        Assert.Equal(6, vide.Count);
        Assert.EndsWith(": chantier éteint (par défaut), mêmes mesures.", vide[0]);
        Assert.Contains("hauteur moyenne du ballon à la tête : sans objet", vide[1]);
        Assert.Contains("allumée : R171 seulement.", Bloc(new() { ["regle.r171"] = 1 })[0]);
        Assert.Contains("allumées : R170, R172 seulement.", Bloc(new() { ["regle.r170"] = 1, ["regle.r172"] = 1 })[0]);

        var c = new CompteursDesContactsEtDuels { Regles = InterrupteursDesContactsEtDuels.Allumes, TetesAvecDuel = 2, TetesSansDuel = 6, SommeDesHauteurs = 16.0, ContactsRefusesParLaPortee = 3,
            VolsDisputes = 10, EnvoyesDeplaces = 4, EnvoyesDeplacesEnDuel = 1, DribblesSeuls = 7, DuelsAvecTacle = 5, DuelsAeriens = 4 };
        c.DuelsAeriensGagnes[0] = 3;
        c.DuelsAeriensGagnes[1] = 1;
        c.NoterLaFaute(CompteursDesContactsEtDuels.FauteDeTacle, CompteursDesContactsEtDuels.Milieu, fautifDeA: true, dansLaSurface: false);
        c.NoterLaFaute(CompteursDesContactsEtDuels.FauteDeDribble, CompteursDesContactsEtDuels.TiersDefensif, fautifDeA: false, dansLaSurface: true);
        c.NoterLaFaute(CompteursDesContactsEtDuels.FauteDeDribble, CompteursDesContactsEtDuels.TiersOffensif, fautifDeA: false, dansLaSurface: false);
        c.NoterLaFaute(CompteursDesContactsEtDuels.FauteAerienne, CompteursDesContactsEtDuels.Milieu, fautifDeA: true, dansLaSurface: false);
        Dictionary<string, long> valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        Assert.Equal((1L, 1600L, 2L, 1L, 2L, 1L), (valeurs["regles_allumees"], valeurs["hauteurs_des_tetes_cm"], valeurs["fautes.dribble"], valeurs["fautes.aerienne"], valeurs["fautes_zone.milieu"], valeurs["fautes_dans_la_surface"]));
        // Deux matchs : les nombres « par match » sont des moitiés.
        IReadOnlyList<string> plein = Bloc(valeurs.ToDictionary(x => x.Key, x => x.Key.StartsWith("regle") ? x.Value : x.Value * 2), 2);
        Assert.EndsWith(": les quatre règles allumées.", plein[0]);
        Assert.Contains("(a) Têtes jouées : 8,0 par match, dont sans duel : 75,0 %", plein[1]);
        Assert.Contains("hauteur moyenne du ballon à la tête : 2,00 m", plein[1]);
        Assert.Contains("(R170) : 3,0 par match", plein[1]);
        Assert.Contains("(b) Vols disputés (un envoyé par équipe, comptés à leur premier pas) : 10,0 par match ; envoyés portés au point du premier contact (R171) : 4,0 par match, dont pris ensuite dans un duel aérien : 25,0 %", plein[2]);
        Assert.Contains("(c) Fautes : 4,0 par match (2,0 de A, 2,0 de B) ; par type : sur un tacle (R82) : 1,0 ; sur un dribble seul (R172) : 2,0 ; dans un duel aérien (R173) : 1,0. Duels au sol avec un tacle : 5,0 par match ; dribbles seuls : 7,0 par match.", plein[3]);
        Assert.Contains("son tiers défensif 25,0 %", plein[4]);
        Assert.Contains("le tiers du milieu 50,0 %", plein[4]);
        Assert.Contains("dans sa propre surface (coup franc ramené sur la limite, aucun penalty) : 1,0 par match", plein[4]);
        Assert.Contains("(d) Duels aériens : 4,0 par match, gagnés par A : 75,0 %", plein[5]);

        // À l'écran d'un match : le bloc, puis la ligne des règles allumées, ou la commande qui allume le chantier.
        IReadOnlyList<string> ecran = CommandeMatch.LignesDesContactsEtDuels(c);
        Assert.Equal("  Règles allumées : R170, R171, R172, R173.", ecran[^1]);
        Assert.Equal("  Pour allumer le chantier : --avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-contacts-et-duels",
            CommandeMatch.LignesDesContactsEtDuels(new CompteursDesContactsEtDuels())[^1]);
        Assert.Empty(CommandeMatch.LignesDesContactsEtDuels(null));
    }

    // ================================================================== un match : chaque interrupteur seul, et les tests de sens 4 et 5

    private static readonly Lazy<string> RacineDeDixMinutes = new(() =>
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 6000");
        return racine;
    });

    private sealed record MatchJoue(List<LigneDuJournal> Lignes, MoteurAgents Moteur)
    {
        public string Empreinte => ((Fin)Lignes[^1]).Empreinte;
        public Evenement[] Faits => Lignes.OfType<Evenement>().ToArray();
        public long Compte(string cle) => Moteur.CompteursDesContactsEtDuels!.EnEntiers().Single(x => x.Cle == cle).Valeur;
    }

    /// <summary>Dix minutes de jeu (6000 pas, dans une copie des données), graine 42, chantiers 1 à 4 allumés, plus les règles du chantier 5 demandées.</summary>
    private static MatchJoue JouerDixMinutes(bool r170 = false, bool r171 = false, bool r172 = false, bool r173 = false)
    {
        PreparationDuMatch preparation = PreparationDuMatch.Preparer(RacineDeDixMinutes.Value, "agents", "base");
        var moteur = (MoteurAgents)preparation.Moteur;
        moteur.AvecPressingSurLaPasse = true;
        moteur.AvecTirEtGardien = true;
        moteur.AvecValeurDuJeu = true;
        CommandeMatch.AllumerLaDefenseCollective(moteur);
        moteur.AvecTeteASaPortee = r170;
        moteur.AvecPremierContactDispute = r171;
        moteur.AvecFauteSurDribble = r172;
        moteur.AvecFauteAerienne = r173;
        return new MatchJoue(JournalDuMatch.Jouer(moteur, preparation.Entree(42, false)).Select(l => l.Ligne).ToList(), moteur);
    }

    private static readonly Lazy<MatchJoue> Eteint = new(() => JouerDixMinutes());
    private static readonly Lazy<MatchJoue> ToutAllume = new(() => JouerDixMinutes(true, true, true, true));

    [Fact(DisplayName = "R170 à R173, test de sens 2 : chaque interrupteur seul ne change que ce qu'il nomme (dix minutes de la graine 42, chantiers 1 à 4 allumés) : R170 seule : aucun envoyé déplacé, aucune faute sur dribble ni aérienne ; R171 seule : aucun contact refusé par la portée, aucune faute nouvelle ; R172 seule : des fautes sur dribble, aucune aérienne, aucun déplacé, aucun refus ; R173 seule : aucune faute sur dribble, aucun déplacé, aucun refus ; tout éteint : rien de tout cela, et les fautes ne naissent que des tacles ; deux fois le même match allumé : la même empreinte")]
    public void ChaqueInterrupteurSeul()
    {
        MatchJoue eteint = Eteint.Value;
        Assert.Equal((0L, 0L, 0L, 0L, 0L), (eteint.Compte("regles_allumees"), eteint.Compte("contacts_refuses_par_la_portee"), eteint.Compte("envoyes_deplaces"), eteint.Compte("fautes.dribble"), eteint.Compte("fautes.aerienne")));
        Assert.Equal(eteint.Faits.Count(e => e.Genre == "faute"), (int)eteint.Compte("fautes.tacle"));
        Assert.True(eteint.Compte("vols_disputes") > 0 && eteint.Compte("dribbles_seuls") > 0 && eteint.Compte("duels_aeriens") > 0, "le match doit contenir des vols disputés, des dribbles seuls et des duels aériens");

        MatchJoue r170 = JouerDixMinutes(r170: true);
        Assert.Equal((1L, 0L, 0L, 0L, 0L, 0L), (r170.Compte("regle.r170"), r170.Compte("regle.r171"), r170.Compte("regle.r172"), r170.Compte("envoyes_deplaces"), r170.Compte("fautes.dribble"), r170.Compte("fautes.aerienne")));
        Assert.True(r170.Compte("contacts_refuses_par_la_portee") > 0);
        Assert.NotEqual(eteint.Empreinte, r170.Empreinte);

        MatchJoue r171 = JouerDixMinutes(r171: true);
        Assert.Equal((1L, 0L, 0L, 0L), (r171.Compte("regle.r171"), r171.Compte("contacts_refuses_par_la_portee"), r171.Compte("fautes.dribble"), r171.Compte("fautes.aerienne")));
        Assert.Equal(r171.Compte("envoyes_deplaces") == 0, r171.Empreinte == eteint.Empreinte);

        MatchJoue r172 = JouerDixMinutes(r172: true);
        Assert.Equal((1L, 0L, 0L, 0L), (r172.Compte("regle.r172"), r172.Compte("contacts_refuses_par_la_portee"), r172.Compte("envoyes_deplaces"), r172.Compte("fautes.aerienne")));
        Assert.NotEqual(eteint.Empreinte, r172.Empreinte);

        MatchJoue r173 = JouerDixMinutes(r173: true);
        Assert.Equal((1L, 0L, 0L, 0L), (r173.Compte("regle.r173"), r173.Compte("contacts_refuses_par_la_portee"), r173.Compte("envoyes_deplaces"), r173.Compte("fautes.dribble")));
        Assert.NotEqual(eteint.Empreinte, r173.Empreinte);

        Assert.Equal(ToutAllume.Value.Empreinte, JouerDixMinutes(true, true, true, true).Empreinte);
        Assert.NotEqual(eteint.Empreinte, ToutAllume.Value.Empreinte);
    }

    [Fact(DisplayName = "R172, R173, tests de sens 4 et 5 sur un match (dix minutes de la graine 42, les quatre règles allumées) : chaque faute suit un duel du même pas ; son fautif est le défenseur du duel au sol (tacle ou dribble) ou le perdant du duel aérien, sa victime le porteur ou le gagnant ; le journal et les compteurs disent le même nombre de fautes ; aucun coup franc n'est posé à l'intérieur de la surface du fautif ; les envoyés déplacés ne dépassent pas les vols disputés")]
    public void SurUnMatch_FautifEtLieu()
    {
        MatchJoue m = ToutAllume.Value;
        Evenement[] faits = m.Faits;
        int fautes = 0, surDribble = 0, aeriennes = 0;
        for (int i = 0; i < faits.Length; i++)
        {
            if (faits[i].Genre != "faute") continue;
            fautes++;
            Evenement faute = faits[i];
            Evenement duel = faits.Take(i).Last(e => e.Genre == "duel");
            Assert.Equal(faute.Pas, duel.Pas);
            if (Champ(duel, "sorte") == "aerien")
            {
                aeriennes++;
                Assert.Equal((Champ(duel, "perdant"), duel.Joueur!.Value.ToString()), (faute.Joueur!.Value.ToString(), Champ(faute, "victime")));
                Assert.NotEqual(duel.Equipe, faute.Equipe);
            }
            else
            {
                if (Champ(duel, "declencheur") == "dribble") surDribble++;
                Assert.Equal("faute", duel.Issue);
                Assert.Equal((Champ(duel, "defenseur"), Champ(duel, "porteur")), (faute.Joueur!.Value.ToString(), Champ(faute, "victime")));
            }
            // Le lieu de la remise : la ligne « phase », issue « phase_arretee », qui suit la faute.
            Evenement arret = faits.Skip(i).First(e => e.Genre == "phase" && e.Issue == "phase_arretee");
            Assert.InRange(arret.Pas, faute.Pas, faute.Pas + 1);
            PointCm lieu = arret.Position!.Value;
            long u = faute.Equipe == "A" ? 5250 + lieu.X : 5250 - lieu.X;
            Assert.False(u < 1650 && Math.Abs(lieu.Y) < 2016, $"coup franc posé dans la surface du fautif au pas {faute.Pas} : u = {u} cm, y = {lieu.Y} cm");
        }
        Assert.Equal((m.Compte("fautes.tacle") + m.Compte("fautes.dribble") + m.Compte("fautes.aerienne"), m.Compte("fautes.dribble"), m.Compte("fautes.aerienne")), ((long)fautes, (long)surDribble, (long)aeriennes));
        Assert.True(surDribble > 0, "le match doit contenir au moins une faute sur dribble");
        Assert.True(m.Compte("envoyes_deplaces") <= m.Compte("vols_disputes") && m.Compte("envoyes_deplaces_en_duel") <= m.Compte("envoyes_deplaces"));
        Assert.Equal(m.Compte("duels_aeriens"), m.Compte("duels_aeriens_gagnes.A") + m.Compte("duels_aeriens_gagnes.B"));
        Assert.Equal(faits.Count(e => e.Genre == "duel" && Champ(e, "sorte") == "aerien"), (int)m.Compte("duels_aeriens"));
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

    private static readonly string[] Chantiers = { "--avec-pressing-sur-la-passe", "--avec-tir-et-gardien", "--avec-valeur-du-jeu", "--avec-defense-collective" };

    private static string Empreinte(Resultat r) => Regex.Match(r.Sortie, @"[0-9a-f]{4}\.[0-9a-f]{4}\.[0-9a-f]{4}").Value;

    [Fact(DisplayName = "Contacts et duels, commandes : « --avec-contacts-et-duels » sans les options des chantiers 1 à 4 est refusée en clair par « match », « rejouer » et « lot --differencie », avec ce qui manque et la commande entière à écrire, et de même s'il en manque une seule ; refusée dans un lot ordinaire (il faut « --differencie ») ; refusée avec le moteur factice ; avec les quatre, le match dit que R170 à R173 sont allumées, change d'empreinte et affiche le bloc des compteurs ; sans elle le bloc dit « chantier éteint » et donne la commande qui l'allume ; « rejouer » accepte l'option et retrouve la même empreinte, et sans elle voit un autre match et nomme l'option ; « lot --differencie » l'accepte, écrit dans un autre dossier et affiche le bloc ; l'aide la décrit")]
    public void Commandes()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/reglages/agents.json", "\"valeur\": 16800", "\"valeur\": 3000");
        const string option = "--avec-contacts-et-duels";
        Assert.Equal(option, CommandeMatch.DrapeauAvecContactsEtDuels);
        string entiere = string.Join(" ", Chantiers) + " " + option;

        foreach (string[] commande in new[] { new[] { "match", "--graine", "5", option }, new[] { "rejouer", "--graine", "5", option }, new[] { "lot", "--matchs", "1", "--differencie", option },
            new[] { "match", "--graine", "5", Chantiers[0], Chantiers[1], Chantiers[3], option } })
        {
            Resultat refus = Lancer(racine, commande);
            string dit = refus.Sortie + refus.Erreurs;
            Assert.NotEqual(0, refus.Code);
            Assert.Contains($"L'option {option} exige aussi les options des chantiers 1 à 4", dit);
            Assert.Contains("Il manque : ", dit);
            Assert.Contains("Commande entière à écrire : ./simu " + (commande[0] == "lot" ? "lot --matchs 20 --differencie " : commande[0] + " --graine 42 ") + entiere, dit);
        }
        Resultat uneSeule = Lancer(racine, "match", "--graine", "5", Chantiers[0], Chantiers[1], Chantiers[3], option);
        Assert.Contains("Il manque : --avec-valeur-du-jeu.", uneSeule.Sortie + uneSeule.Erreurs);
        Resultat lotOrdinaire = Lancer(racine, new[] { "lot", "--matchs", "1" }.Concat(Chantiers).Append(option).ToArray());
        Assert.NotEqual(0, lotOrdinaire.Code);
        Assert.Contains($"L'option {option} ne s'emploie, dans un lot, qu'avec --differencie", lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Assert.Contains("Commande entière à écrire : ./simu lot --matchs 20 --differencie " + entiere, lotOrdinaire.Sortie + lotOrdinaire.Erreurs);
        Resultat factice = Lancer(Depot.CopieDesDonneesFactice(), new[] { "match", "--graine", "5" }.Concat(Chantiers).Append(option).ToArray());
        Assert.NotEqual(0, factice.Code);

        string[] match = new[] { "match", "--graine", "5" }.Concat(Chantiers).ToArray();
        Resultat sans = Lancer(racine, match);
        Resultat avec = Lancer(racine, match.Append(option).ToArray());
        Assert.Equal((0, 0), (sans.Code, avec.Code));
        const string allumes = "Contacts et duels (R170 à R173) allumés par l'option --avec-contacts-et-duels : éteints dans le jeu, l'empreinte n'est pas celle du jeu.";
        Assert.Contains(allumes, avec.Sortie);
        Assert.DoesNotContain(allumes, sans.Sortie);
        Assert.Contains("Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles) : les quatre règles allumées.", avec.Sortie);
        Assert.Contains("  Règles allumées : R170, R171, R172, R173.", avec.Sortie);
        Assert.Contains("Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles) : chantier éteint (par défaut), mêmes mesures.", sans.Sortie);
        Assert.Contains("  Pour allumer le chantier : " + entiere, sans.Sortie);
        foreach (string ligne in new[] { "(a) Têtes jouées", "(b) Vols disputés", "(c) Fautes", "(d) Duels aériens" })
        {
            Assert.Contains(ligne, sans.Sortie);
            Assert.Contains(ligne, avec.Sortie);
        }
        Assert.NotEqual("", Empreinte(avec));
        Assert.NotEqual(Empreinte(sans), Empreinte(avec));
        Assert.Equal(Empreinte(avec), Empreinte(Lancer(racine, match.Append(option).ToArray())));

        Resultat rejoue = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Chantiers).Append(option).ToArray());
        Assert.Equal(0, rejoue.Code);
        Assert.Contains(Empreinte(avec), rejoue.Sortie);
        Assert.Contains("Identique au journal enregistré : OUI", rejoue.Sortie);
        Assert.Contains("Contacts et duels (R170 à R173) allumés", rejoue.Sortie);
        Resultat rejoueSans = Lancer(racine, new[] { "rejouer", "--graine", "5", "--sans-ouvrir" }.Concat(Chantiers).ToArray());
        Assert.Contains("Identique au journal enregistré : NON", rejoueSans.Sortie);
        Assert.Contains(option, rejoueSans.Sortie);

        Resultat lot = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Chantiers).Append(option).ToArray());
        Assert.Equal(0, lot.Code);
        Assert.Contains("Contacts et duels (R170 à R173) allumés par l'option --avec-contacts-et-duels", lot.Sortie);
        Assert.Contains("les quatre règles allumées.", lot.Sortie);
        Assert.Contains("-defense-collective-contacts-et-duels-graines-1-a-1", lot.Sortie);
        Assert.NotEqual(LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true),
            LotDifferencie.Dossier(1, 1, true, true, true, avecDefenseCollective: true, avecContactsEtDuels: true));
        Resultat lotSans = Lancer(racine, new[] { "lot", "--matchs", "1", "--differencie" }.Concat(Chantiers).ToArray());
        Assert.Contains("chantier éteint (par défaut), mêmes mesures.", lotSans.Sortie);
        Assert.DoesNotContain("contacts-et-duels", lotSans.Sortie.Split('\n').Single(l => l.StartsWith("Ce rapport est enregistré dans")));

        Resultat aide = Lancer(racine, "aide");
        Assert.Contains(option, aide.Sortie);
        Assert.Contains("R170 à R173", aide.Sortie);
    }
}

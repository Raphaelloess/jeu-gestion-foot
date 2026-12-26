using System.Globalization;
using System.Text;

namespace Jeu.Lot;

/// <summary>Un match du lot différencié, mesuré : ses mesures de jeu, son empreinte, et le nom de chaque équipe.</summary>
public sealed record MatchDifferencie(MesuresDeJeuDUnMatch Mesures, string Empreinte)
{
    public long Buts(char equipe) => Mesures.Compte("buts." + equipe);
}

/// <summary>
/// Le rapport du lot différencié (chantier 0 de l'audit du 2026-12-20), en français, et son détail par match. Rien ne dépend de l'heure
/// ni de la machine. Aucune ligne n'est une cible ni un verdict : ce sont des constats, avec leur incertitude (intervalle de Wilson
/// pour les fréquences, écart-type entre matchs pour les valeurs par match).
/// </summary>
public static class RenduDuLotDifferencie
{
    // Les bandes de lecture du tir : des conventions de mesure (comme les seuils de l'audit), pas des réglages du jeu.
    private static readonly double[] BornesDeDistanceM = { 6, 12, 18, 25 };
    private static readonly double[] BornesDAngleDegres = { 8, 15, 25, 40 };

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static string V(double x, string format = "0.0") => x.ToString(format, Inv).Replace('.', ',');
    private static string V(double? x, string format = "0.0") => x == null ? "sans objet" : V(x.Value, format);

    /// <summary>Une fréquence : « 63,2 % [61,0 ; 65,4] (630 sur 997) » ; l'intervalle est celui de Wilson à 95 %.</summary>
    public static string Taux(long succes, long essais)
    {
        if (essais == 0) return "sans objet (0 cas)";
        var w = Statistiques.Wilson(succes, essais)!.Value;
        return $"{V(100.0 * succes / essais)} % [{V(100 * w.Bas)} ; {V(100 * w.Haut)}] ({succes} sur {essais})";
    }

    private static string Resume(IReadOnlyList<double> valeurs, string format = "0.0")
    {
        if (valeurs.Count == 0) return "sans objet";
        string sd = Statistiques.EcartType(valeurs) is double e ? V(e, format) : "sans objet";
        return $"moyenne {V(Statistiques.Moyenne(valeurs), format)}, écart-type {sd}, de {V(valeurs.Min(), format)} à {V(valeurs.Max(), format)}";
    }

    public static IReadOnlyList<string> Rapport(IReadOnlyList<MatchDifferencie> matchs, string nomA, string nomB, bool gardienProvisoire)
    {
        var l = new List<string>();
        int n = matchs.Count;
        var ms = matchs.Select(m => m.Mesures).ToList();
        double Pps(MesuresDeJeuDUnMatch m) => m.PasParSeconde;
        l.Add("TABLEAU DE BORD DU LOT DIFFÉRENCIÉ (chantier 0 de l'audit du 2026-12-20)");
        l.Add($"Équipe A : {nomA}.  Équipe B : {nomB}.  {n} {(n > 1 ? "matchs" : "match")}.");
        l.Add("Ce sont des constats, jamais des cibles. [a ; b] : intervalle de Wilson à 95 % (il suppose des essais indépendants : les passes ou");
        l.Add("les tirs d'un même match ne le sont pas, il est donc plus étroit que l'incertitude réelle ; l'écart-type entre matchs complète).");
        if (gardienProvisoire)
            l.Add("Gardien : provisoire dans le moteur actuel (mêmes capacités pour les deux équipes) ; les attributs de gardien écrits dans les fichiers d'équipe ne sont pas lus.");
        l.Add("");

        // 1. Domination.
        long victoiresA = matchs.Count(m => m.Buts('A') > m.Buts('B')), nuls = matchs.Count(m => m.Buts('A') == m.Buts('B')), victoiresB = n - victoiresA - nuls;
        var butsA = matchs.Select(m => (double)m.Buts('A')).ToList();
        var butsB = matchs.Select(m => (double)m.Buts('B')).ToList();
        var ecart = matchs.Select(m => (double)(m.Buts('A') - m.Buts('B'))).ToList();
        var possessionA = ms.Select(m => PartDePossession(m)).Where(x => x != null).Select(x => 100.0 * x!.Value).ToList();
        l.Add("1. DOMINATION");
        l.Add($"  Matchs gagnés par A : {Taux(victoiresA, n)} ; nuls : {nuls} ; gagnés par B : {victoiresB}");
        l.Add($"  Buts de A par match : {Resume(butsA)}");
        l.Add($"  Buts de B par match : {Resume(butsB)}");
        l.Add($"  Différence de buts A - B : {Resume(ecart)}");
        l.Add($"  Part de possession de A (en % du temps où une équipe a le ballon) : {Resume(possessionA)}");
        l.Add($"  Tirs par match : A {Resume(ms.Select(m => (double)m.Compte("tirs.A")).ToList())} ; B {Resume(ms.Select(m => (double)m.Compte("tirs.B")).ToList())}");
        l.Add($"  Passes par match : A {Resume(ms.Select(m => (double)m.Compte("passes.A")).ToList())} ; B {Resume(ms.Select(m => (double)m.Compte("passes.B")).ToList())}");
        l.Add("");

        // 2. Par possession.
        l.Add("2. PAR POSSESSION (de l'obtention du ballon à sa perte, au ballon mort ou à la fin de la période)");
        foreach (char eq in new[] { 'A', 'B' })
        {
            var poss = ms.SelectMany(m => m.Possessions.Where(p => p.Equipe == eq).Select(p => (Possession: p, Pps: Pps(m)))).ToList();
            l.Add($"  Équipe {eq} : {poss.Count} possessions");
            if (poss.Count == 0) continue;
            var durees = poss.Select(p => p.Possession.DureePas / p.Pps).ToList();
            var passes = poss.Select(p => (double)p.Possession.Passes).ToList();
            var pressions = poss.Where(p => p.Possession.PressionMoyenne != null).Select(p => p.Possession.PressionMoyenne!.Value).ToList();
            l.Add($"    durée (s) : médiane {V(Statistiques.Mediane(durees))}, moyenne {V(Statistiques.Moyenne(durees))}, 90e centile {V(Statistiques.Centile(durees, 0.9))}");
            l.Add($"    passes par possession : médiane {V(Statistiques.Mediane(passes))}, moyenne {V(Statistiques.Moyenne(passes))}, 90e centile {V(Statistiques.Centile(passes, 0.9))} ; sans aucune passe : {Taux(poss.Count(p => p.Possession.Passes == 0), poss.Count)}");
            l.Add($"    pression moyenne du porteur (0 à 1, R35) : moyenne des possessions {V(Statistiques.Moyenne(pressions), "0.000")} sur {pressions.Count} possessions qui ont une décision");
            for (int z = 1; z <= 4; z++)
                l.Add($"    zone la plus avancée atteinte : quart {z}{(z == 1 ? " (le sien)" : z == 4 ? " (le dernier, devant le but adverse)" : "")} : {Taux(poss.Count(p => p.Possession.ZoneAtteinte == z), poss.Count)}");
            foreach (string issue in new[] { "but", "tir", "passe_coupee", "tacle", "ballon_libre", "sortie", "fin_de_periode", "autre", "fin_de_match" })
            {
                long k = poss.Count(p => p.Possession.Issue == issue);
                if (k > 0) l.Add($"    issue « {issue} » : {Taux(k, poss.Count)}");
            }
        }
        l.Add("");

        // 3. Première touche.
        long dec = ms.Sum(m => m.Decisions), dec7 = ms.Sum(m => m.DecisionsAPasLe7), tirsD = ms.Sum(m => m.TirsDecides), tirs7 = ms.Sum(m => m.TirsDansLes7Pas);
        l.Add("3. PREMIÈRE TOUCHE (décisions du porteur, cas « jeu »)");
        l.Add($"  Décisions prises à 7 pas (0,7 s) ou moins après l'obtention : {Taux(dec7, dec)}");
        l.Add($"  Tirs décidés dans les 0,7 premières secondes : {Taux(tirs7, tirsD)}");
        // Chantier 3 (R140 à R148) : les compteurs de la Décision, relevés avec la même mesure règles allumées ou éteintes.
        long decisionsDuPorteur = ms.Sum(m => m.Compte("valeur_du_jeu.decisions"));
        if (decisionsDuPorteur > 0)
        {
            const string choisie = "valeur_du_jeu.choisie.", evaluee = "valeur_du_jeu.evaluee.";
            long tirsChoisis = ms.Sum(m => m.Compte("valeur_du_jeu.tirs"));
            l.Add("  Choix du porteur (valeur du jeu, R140 à R148 ; compteurs de la Décision, hors journal ; toutes les décisions, remises et gardien compris) :");
            foreach (string cle in Cles(ms, evaluee))
            {
                string option = cle.Substring(evaluee.Length);
                long fois = Total(ms, cle), choix = Total(ms, choisie + option);
                l.Add($"    {option,-16} évaluée {V((double)fois / n),8} fois par match, choisie {V((double)choix / n),8} fois par match ({Taux(choix, fois)} des évaluations)");
            }
            l.Add($"    Temporisations choisies « par attente » (R144, la meilleure passe dans une demi-seconde vaut plus que rester) par match : {Resume(ms.Select(m => (double)m.Compte("valeur_du_jeu.temporisations_par_attente")).ToList())}");
            l.Add($"    Tirs choisis hors de la surface : {Taux(ms.Sum(m => m.Compte("valeur_du_jeu.tirs_hors_surface")), tirsChoisis)} ; à la première décision après l'obtention : {Taux(ms.Sum(m => m.Compte("valeur_du_jeu.tirs_a_la_premiere_decision")), tirsChoisis)} ; retenus par R113 (tir de repli) : {Taux(ms.Sum(m => m.Compte("valeur_du_jeu.tirs_de_repli")), tirsChoisis)}");
            foreach (string cle in Cles(ms, "valeur_du_jeu.composante_au_tir."))
                l.Add($"    Au tir choisi, la valeur du lieu du tireur vient de « {cle.Substring("valeur_du_jeu.composante_au_tir.".Length)} » : {Taux(Total(ms, cle), tirsChoisis)}");
            l.Add($"    Coût par match : lieux évalués {V((double)ms.Sum(m => m.Compte("valeur_du_jeu.lieux_evalues")) / n, "0")}, chances de tir d'un lieu {V((double)ms.Sum(m => m.Compte("valeur_du_jeu.chances_de_lieu")) / n, "0")}, chances de tir offertes à l'adversaire {V((double)ms.Sum(m => m.Compte("valeur_du_jeu.chances_de_la_perte")) / n, "0")} ; lectures de R104 sans candidat {V((double)ms.Sum(m => m.Compte("valeur_du_jeu.lectures_sans_candidat")) / n, "0")}, avec candidat {V((double)ms.Sum(m => m.Compte("valeur_du_jeu.lectures_avec_candidat")) / n, "0")}");
        }
        l.Add("");

        // 4. Le tir.
        var tirs = ms.SelectMany(m => m.Tirs).ToList();
        l.Add("4. LE TIR : conversion réelle contre l'estimation p du porteur (p = « réussite estimée » de l'option tir, R40, ou R133 quand elle est allumée ; on donne les buts et les cadrés)");
        l.Add($"  Tirs : {tirs.Count} dont {tirs.Count(t => t.P != null)} avec une estimation p (les autres : tir sans décision notée).");
        l.AddRange(TableauDuTir("distance au but (m)", tirs, t => t.DistanceM, BornesDeDistanceM, "m"));
        l.AddRange(TableauDuTir("angle d'ouverture (degrés)", tirs, t => t.AngleDegres, BornesDAngleDegres, "°"));
        // Chantier 2 (R131 à R139) : les compteurs de la Physique, relevés avec la même mesure règles allumées ou éteintes.
        long frappes = ms.Sum(m => m.Compte("tir_gardien.tirs"));
        if (frappes > 0)
        {
            l.Add("  Tir et gardien (R131 à R139 ; compteurs de la Physique, hors journal ; des signaux, jamais des cibles) :");
            long cadres = 0, arrets = 0;
            var parHauteur = new List<string>();
            foreach ((string cle, string nom) in new[] { ("bas", "bas (moins de 0,8 m)"), ("mi", "mi-hauteur"), ("haut", "haut (plus de 1,6 m)") })
            {
                long c = ms.Sum(m => m.Compte("tir_gardien.cadres_" + cle)), a = ms.Sum(m => m.Compte("tir_gardien.arrets_" + cle));
                cadres += c;
                arrets += a;
                parHauteur.Add($"{nom} {Taux(a, c)}");
            }
            l.Add($"    Tirs cadrés : {Taux(cadres, frappes)} des tirs frappés ; arrêts : {Taux(arrets, cadres)} des tirs cadrés");
            l.Add($"    Arrêts par hauteur au plan du but : {string.Join(" ; ", parHauteur)}");
            l.Add($"    Tirs du pied faible : {Taux(ms.Sum(m => m.Compte("tir_gardien.tirs_du_pied_faible")), frappes)}");
            foreach (string cle in Cles(ms, "tir_gardien.part_").Where(k => k.EndsWith(".cadre", StringComparison.Ordinal)))
            {
                string racine = cle.Substring(0, cle.Length - ".cadre".Length);
                string[] morceaux = racine.Substring("tir_gardien.part_".Length).Split('.');
                long c = Total(ms, cle), nc = Total(ms, racine + ".non_cadre"), ct = Total(ms, racine + ".contre");
                l.Add($"    Part {morceaux[0].Replace('_', ',')} de la vitesse maximale, {morceaux[1]} : {c + nc + ct} tirs, cadrés {Taux(c, c + nc + ct)}, contrés {Taux(ct, c + nc + ct)}");
            }
            foreach ((int h, string nom) in new[] { (0, "ras de terre"), (1, "mi-hauteur"), (2, "haut") })
            {
                var ligne = Cles(ms, $"tir_gardien.visee_h{h}_k").OrderBy(k => int.Parse(k.Substring(k.LastIndexOf('k') + 1), System.Globalization.CultureInfo.InvariantCulture)).Select(k => Total(ms, k)).ToList();
                if (ligne.Count > 0) l.Add($"    Points visés, {nom} (de la gauche du tireur à sa droite) : {string.Join(" ", ligne)}");
            }
            l.Add($"    Points visés hors de la carte (R134 éteinte) : {ms.Sum(m => m.Compte("tir_gardien.visees_hors_carte"))}");
            l.Add($"    Distance du gardien à sa ligne au pas du tir (tranches : moins de 1 m ; 1 à 2,5 ; 2,5 à 4 ; 4 à 6 ; 6 à 10 ; 10 m et plus) : {string.Join(" ", Cles(ms, "tir_gardien.avancee_tranche_").Select(k => Total(ms, k)))}");
            l.Add($"    Gardien, par match : pas en fermeture {Resume(ms.Select(m => (double)m.Compte("tir_gardien.pas_en_fermeture")).ToList())} ; pas en sortie {Resume(ms.Select(m => (double)m.Compte("tir_gardien.pas_en_sortie")).ToList())} ; ballons pris en sortie {Resume(ms.Select(m => (double)m.Compte("tir_gardien.ballons_pris_en_sortie")).ToList())}");
        }
        l.Add("");

        // 5. Pression à la réception.
        var recep = ms.SelectMany(m => m.Receptions).ToList();
        var distances = recep.Where(r => r.AdversaireProcheM != null).Select(r => r.AdversaireProcheM!.Value).ToList();
        l.Add("5. PRESSION DU PORTEUR À LA PREMIÈRE DÉCISION APRÈS UNE RÉCEPTION");
        l.Add($"  Pression nulle : {Taux(recep.Count(r => r.Pression <= 0.0), recep.Count)}");
        l.Add($"  Distance de l'adversaire le plus proche (m) : médiane {V(Statistiques.Mediane(distances))}, quartiles {V(Statistiques.Centile(distances, 0.25))} et {V(Statistiques.Centile(distances, 0.75))} ({distances.Count} cas)");
        l.Add($"  Adversaire à moins de 2 m : {Taux(distances.Count(d => d < 2.0), distances.Count)}");
        l.Add("");

        // 6. Passes.
        long passesTotal = ms.Sum(m => m.Passes.Count);
        var longueurs = ms.SelectMany(m => m.Passes.Select(p => p.LongueurM)).ToList();
        var gains = ms.SelectMany(m => m.Passes.Select(p => p.GainM)).ToList();
        l.Add("6. PASSES (direction vers le but adverse ; but visé, ou point d'arrivée à défaut)");
        l.Add($"  Vers l'avant (plus de {V(MesuresDeJeu.SeuilDeDirectionM, "0")} m) : {Taux(ms.Sum(m => m.Compte("passes_avant")), passesTotal)}");
        l.Add($"  Latérales : {Taux(ms.Sum(m => m.Compte("passes_laterales")), passesTotal)}");
        l.Add($"  Vers l'arrière : {Taux(ms.Sum(m => m.Compte("passes_arriere")), passesTotal)}");
        l.Add($"  Gain moyen vers le but : {V(Statistiques.Moyenne(gains))} m ; longueur médiane {V(Statistiques.Mediane(longueurs))} m, 90e centile {V(Statistiques.Centile(longueurs, 0.9))} m");
        l.Add($"  Changements d'aile (déplacement latéral de {V(MesuresDeJeu.ChangementDAileM, "0")} m ou plus) par match : {Resume(ms.Select(m => (double)m.Compte("changements_d_aile")).ToList())}");
        l.Add($"  Passes de {V(MesuresDeJeu.PasseLongueM, "0")} m et plus par match : {Resume(ms.Select(m => (double)m.Compte("passes_longues")).ToList())}");
        l.Add("");

        // 7. Contacts.
        l.Add("7. FAUTES ET DUELS");
        l.Add($"  Fautes par match : {Resume(ms.Select(m => (double)m.Compte("fautes")).ToList())}");
        foreach (string cle in Cles(ms, "faute.")) l.Add($"    fautes de type « {cle.Substring(6)} » : {Total(ms, cle)} en tout");
        l.Add($"  Duels au sol par match : {Resume(ms.Select(m => (double)m.Compte("duels_sol")).ToList())}");
        foreach (string cle in Cles(ms, "duel_sol.")) l.Add($"    duel au sol « {cle.Substring(9)} » (déclencheur.issue) : {Total(ms, cle)} en tout");
        long tetes = ms.Sum(m => m.Compte("tetes")), tetesSansDuel = ms.Sum(m => m.Compte("tetes_sans_duel"));
        l.Add($"  Duels aériens par match : {Resume(ms.Select(m => (double)m.Compte("duels_aeriens")).ToList())}");
        l.Add($"  Têtes : {tetes} en tout, dont sans duel : {Taux(tetesSansDuel, tetes)} ; duels aériens gagnés par A : {Taux(ms.Sum(m => m.Compte("duels_aeriens_gagnes.A")), ms.Sum(m => m.Compte("duels_aeriens")))}");
        l.Add("");

        // 8. Désignation du défenseur.
        long enCadrage = ms.Sum(m => m.Compte("designation.pas_en_cadrage")), depasses = ms.Sum(m => m.Compte("designation.cadreurs_depasses"));
        l.Add("8. DÉFENSE SUR LE PORTEUR (désignation du défenseur qui sort, R115)");
        l.Add($"  Cadreurs dépassés : {Taux(depasses, enCadrage)} des pas en cadrage");
        l.Add($"  Allers-retours de désignation par match : {Resume(ms.Select(m => (double)m.Compte("designation.allers_retours")).ToList())}");
        l.Add($"  Changements de désigné (même porteur) par match : {Resume(ms.Select(m => (double)m.Compte("designation.changements")).ToList())}");
        // Chantier 1 (R126 à R130) : les compteurs de la Décision, relevés avec la même mesure règles allumées ou éteintes.
        long passesAuSol = ms.Sum(m => m.Compte("pressing_passe.passes_au_sol")), premieres = ms.Sum(m => m.Compte("pressing_passe.premieres_decisions"));
        if (passesAuSol > 0)
        {
            l.Add("  Pressing sur la passe (R126 à R130 ; compteurs de la Décision, hors journal) :");
            l.Add($"    Passes au sol vers un joueur de champ avec un défenseur désigné pendant le vol : {Taux(ms.Sum(m => m.Compte("pressing_passe.passes_avec_un_designe")), passesAuSol)}");
            l.Add($"    Première décision du receveur d'une passe au sol, adversaire le plus proche à 2 m ou moins : {Taux(ms.Sum(m => m.Compte("pressing_passe.premieres_decisions_proches")), premieres)}");
            l.Add($"    Première décision du receveur d'une passe au sol, pression nulle : {Taux(ms.Sum(m => m.Compte("pressing_passe.premieres_decisions_sans_pression")), premieres)}");
            l.Add($"    Changements de désigné pendant un vol par match : {Resume(ms.Select(m => (double)m.Compte("pressing_passe.changements_en_vol")).ToList())} ; dont « plus à temps » : {ms.Sum(m => m.Compte("pressing_passe.changements_en_vol_faute_de_temps"))} en tout");
            l.Add($"    Désignations de période où le désigné en place a perdu la sortie faute de couverture : {ms.Sum(m => m.Compte("pressing_passe.changements_faute_de_couverture"))} en tout");
        }
        // Chantier 4 (R149 à R157) : les compteurs « Défense collective », relevés avec la même mesure règles allumées ou éteintes.
        if (ms.Any(m => m.Compte(PrefixeDeLaDefenseCollective + "tirs") > 0 || m.Compte(PrefixeDeLaDefenseCollective + "pas_avec_porteur_et_ligne") > 0))
        {
            var suites = Cles(ms, PrefixeDeLaDefenseCollective + "apres_l_arret.").Select(c => c.Substring((PrefixeDeLaDefenseCollective + "apres_l_arret.").Length)).ToList();
            foreach (string ligne in DefenseCollective(cle => Total(ms, PrefixeDeLaDefenseCollective + cle), ms.Count, suites)) l.Add("  " + ligne);
        }
        // Lot de corrections du diagnostic (R158 à R163) : les compteurs (a) à (d), relevés avec la même mesure règles allumées ou éteintes.
        if (ms.Any(m => m.Compte(PrefixeDesCorrectionsDuDiagnostic + "tirs") > 0 || Cles(new[] { m }, PrefixeDesCorrectionsDuDiagnostic + "changements.").Any(c => m.Compte(c) > 0)))
            foreach (string ligne in CorrectionsDuDiagnostic(cle => Total(ms, PrefixeDesCorrectionsDuDiagnostic + cle), ms.Count)) l.Add("  " + ligne);
        // Lot « valeur de la possession » (R164 à R169) : les compteurs (a) à (f), relevés avec la même mesure règles allumées ou éteintes.
        if (ms.Any(m => m.Compte(PrefixeDeLaValeurDeLaPossession + "possessions.A") > 0 || m.Compte(PrefixeDeLaValeurDeLaPossession + "possessions.B") > 0))
            foreach (string ligne in ValeurDeLaPossession(cle => Total(ms, PrefixeDeLaValeurDeLaPossession + cle), ms.Count, Total(ms, "valeur_du_jeu.lieux_evalues"))) l.Add("  " + ligne);
        // Chantier 5 (R170 à R173) : les compteurs « Contacts et duels », (a) à (d), relevés avec la même mesure règles allumées ou éteintes.
        if (ms.Any(m => Cles(new[] { m }, PrefixeDesContactsEtDuels).Any(c => m.Compte(c) > 0)))
            foreach (string ligne in ContactsEtDuels(cle => Total(ms, PrefixeDesContactsEtDuels + cle), ms.Count)) l.Add("  " + ligne);
        // Lot « jeu ouvert » (R174 à R185) : les compteurs que seul le moteur sait ; écrits quand une règle du lot est allumée.
        if (ms.Any(m => m.Compte(PrefixeDuJeuOuvert + "regles_allumees") > 0))
            foreach (string ligne in JeuOuvert(cle => Total(ms, PrefixeDuJeuOuvert + cle), ms.Count)) l.Add("  " + ligne);
        // Lot 12 (R186 à R192) : les compteurs que seul le moteur sait ; écrits quand une règle du lot est allumée.
        if (ms.Any(m => m.Compte(PrefixeDuLot12 + "regles_allumees") > 0))
            foreach (string ligne in Lot12(cle => Total(ms, PrefixeDuLot12 + cle), ms.Count)) l.Add("  " + ligne);
        if (ms.Any(m => m.Compte(PrefixeDuLot13 + "regles_allumees") > 0))
            foreach (string ligne in Lot13(cle => Total(ms, PrefixeDuLot13 + cle), ms.Count)) l.Add("  " + ligne);
        if (ms.Any(m => m.Compte(PrefixeDuLot14 + "regles_allumees") > 0))
            foreach (string ligne in Lot14(cle => Total(ms, PrefixeDuLot14 + cle), ms.Count)) l.Add("  " + ligne);
        if (ms.Any(m => m.Compte(PrefixeDuLot15 + "regles_allumees") > 0))
            foreach (string ligne in Lot15(cle => Total(ms, PrefixeDuLot15 + cle), ms.Count)) l.Add("  " + ligne);
        l.Add("");

        // 9. Dispersion entre matchs.
        l.Add("9. DISPERSION ENTRE MATCHS (par métrique : moyenne, écart-type, et demi-largeur de l'intervalle à 95 % de la moyenne = 1,96 x écart-type / racine de N)");
        foreach ((string nom, List<double> valeurs) in SeriesParMatch(matchs))
        {
            double? sd = Statistiques.EcartType(valeurs);
            string demi = sd == null ? "sans objet" : V(1.96 * sd.Value / Math.Sqrt(valeurs.Count), "0.00");
            l.Add($"  {nom,-46} moyenne {V(Statistiques.Moyenne(valeurs), "0.00"),9}   écart-type {V(sd, "0.00"),9}   ± {demi}");
        }
        l.Add("  Pour qu'un écart entre deux lots soit lu comme réel : il doit dépasser les demi-largeurs des deux lots, et être confirmé sur d'autres graines.");
        return l;
    }

    private static IEnumerable<string> TableauDuTir(string titre, List<TirMesure> tirs, Func<TirMesure, double> mesure, double[] bornes, string unite)
    {
        yield return $"  Par bande de {titre} : bande | tirs | buts (conversion) | cadrés | p moyen | écart conversion - p (points)";
        for (int b = 0; b <= bornes.Length; b++)
        {
            double bas = b == 0 ? double.NegativeInfinity : bornes[b - 1], haut = b == bornes.Length ? double.PositiveInfinity : bornes[b];
            var dedans = tirs.Where(t => mesure(t) >= bas && mesure(t) < haut).ToList();
            string nom = b == 0 ? $"moins de {V(bornes[0], "0")} {unite}" : b == bornes.Length ? $"{V(bornes[^1], "0")} {unite} et plus" : $"{V(bornes[b - 1], "0")} à {V(bornes[b], "0")} {unite}";
            var avecP = dedans.Where(t => t.P != null).ToList();
            double? pMoyen = avecP.Count == 0 ? null : avecP.Average(t => t.P!.Value);
            long buts = dedans.Count(t => t.But);
            string ecart = pMoyen == null || dedans.Count == 0 ? "sans objet" : V(100.0 * buts / dedans.Count - 100.0 * pMoyen.Value, "+0.0;-0.0;0.0");
            yield return $"    {nom,-20} | {dedans.Count,5} | {Taux(buts, dedans.Count),-48} | {(dedans.Count == 0 ? "sans objet" : V(100.0 * dedans.Count(t => t.Cadre) / dedans.Count) + " %"),-10} | {(pMoyen == null ? "sans objet" : V(100 * pMoyen.Value) + " %"),-10} | {ecart}";
        }
    }

    private static double? PartDePossession(MesuresDeJeuDUnMatch m)
    {
        long a = m.Compte("pas_de_possession.A"), b = m.Compte("pas_de_possession.B");
        return a + b == 0 ? null : (double)a / (a + b);
    }

    private static IEnumerable<string> Cles(IEnumerable<MesuresDeJeuDUnMatch> ms, string prefixe) =>
        ms.SelectMany(m => m.Comptes.Keys).Where(k => k.StartsWith(prefixe, StringComparison.Ordinal)).Distinct().OrderBy(k => k, StringComparer.Ordinal);

    private static long Total(IEnumerable<MesuresDeJeuDUnMatch> ms, string cle) => ms.Sum(m => m.Compte(cle));

    /// <summary>Le préfixe des clés des compteurs « Corrections du diagnostic » (le même que CompteursDesCorrectionsDuDiagnostic.Prefixe ; un test les compare).</summary>
    public const string PrefixeDesCorrectionsDuDiagnostic = "corrections.";

    /// <summary>Les causes d'un changement de désigné, clé et nom en clair, dans l'ordre d'écriture (les mêmes que CompteursDesCorrectionsDuDiagnostic.Causes ; un test les compare).</summary>
    public static readonly IReadOnlyList<(string Cle, string Nom)> CausesDUnChangementDeDesigne = new[]
    {
        ("cas_c", "(c) il ne peut plus être désigné"),
        ("depasse", "dépassé"),
        ("r123", "R123 (trop loin de sa ligne)"),
        ("mieux_place", "un autre nettement mieux placé"),
        ("r119", "R119 (plus couvert)"),
        ("rang_perdu", "rang perdu (période)"),
        ("cas_e", "cas (e) (rang perdu entre deux périodes)"),
        ("devance_de_peu", "devancé de moins d'une période (période)"),
        ("en_vol", "pendant une passe (R126)"),
        ("autre", "autre"),
    };

    /// <summary>
    /// Lot de corrections du diagnostic (R158 à R163) : le bloc « Corrections du diagnostic », compteurs (a) à (d) de la
    /// section 5 de la spécification, pour un match (« matchs » = 1) ou pour un lot. Des signaux, jamais des cibles.
    /// « total » : la somme d'un compteur par sa clé sans préfixe. Les hauteurs au franchissement, les hauteurs visées et
    /// l'avancée du gardien au tir sont dans le bloc « Tir et gardien » ; les allers-retours, au-dessus (R115).
    /// </summary>
    public static IReadOnlyList<string> CorrectionsDuDiagnostic(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        bool allume = total("regles_allumees") > 0, sortieGardee = total("sortie_gardee") > 0;
        long changements = CausesDUnChangementDeDesigne.Sum(c => total("changements." + c.Cle));
        string Part(long x) => changements == 0 ? "" : $" ({V(100.0 * x / changements)} %)";
        string causes = string.Join(" ; ", CausesDUnChangementDeDesigne
            .Where(c => total("changements." + c.Cle) > 0)
            .Select(c => $"{c.Nom} : {ParMatch(total("changements." + c.Cle))}{Part(total("changements." + c.Cle))}"));
        long tirs = total("tirs"), fermes = total("porteurs_fermes");
        string[] tranches = { "moins de 2 m", "2 à 4 m", "4 à 6 m", "6 à 8 m", "8 m et plus" };
        string[] bandes = { "moins de 6 m", "6 à 12 m", "12 à 18 m", "18 à 25 m", "25 m et plus" };
        string parTranche = string.Join(", ", tranches.Select((nom, t) => $"{nom} {total($"defenseur_au_tir_tranche_{t}")}"));
        string parBande = string.Join(" ; ", bandes.Select((nom, b) =>
        {
            long n = total($"tirs_estimes_bande_{b}");
            return n == 0 ? $"{nom} : aucun tir" : $"{nom} : estimé {Moyenne(total($"p_estime_bande_{b}_millioniemes"), n, 10_000.0, "0.0")} %, exact {Moyenne(total($"p_exact_bande_{b}_millioniemes"), n, 10_000.0, "0.0")} % ({n} tirs)";
        }));
        long bonnes = total("lectures_bonnes"), mauvaises = total("lectures_mauvaises");
        return new[]
        {
            $"Corrections du diagnostic (R158 à R163 ; compteurs hors journal, des signaux, jamais des cibles) : {(allume ? "règles du lot allumées" : "lot éteint (par défaut), mêmes mesures")}.",
            $"  (a) Changements du désigné en place sur le même porteur, par cause (une seule par changement ; {ParMatch(changements)} par match en tout{(sortieGardee ? " ; R161 allumée" : " ; R161 éteinte")}) : {(causes.Length == 0 ? "aucun" : causes)}.",
            $"      Le désigné quitté était dépassé (toutes causes) : {ParMatch(total("changements_d_un_depasse"))} par match, dont remplacé par un joueur lui-même dépassé : {ParMatch(total("changements_d_un_depasse_vers_un_depasse"))} par match. Entre deux membres voisins de la ligne : {ParMatch(total("changements_entre_voisins"))} par match, "
                + $"dont le quitté était désigné depuis 10 pas ou moins : {ParMatch(total("echanges_rapides_entre_voisins"))} par match. Bascules de la ligne que lit R123 (porteur libre ↔ pressé, hors zone) : {ParMatch(total("bascules_de_la_ligne_de_r123"))} par match.",
            $"  (b) Porteur libre près de la surface (condition de R160) : {ParMatch(total("pas_porteur_libre_pres_de_la_surface"))} équipes-pas par match ; désignations de rang 3 : {ParMatch(total("designations_de_rang_3"))} par match ; "
                + $"porteurs qui cessent d'y être libres en gardant le ballon : {ParMatch(fermes)} par match, à {Moyenne(total("distances_a_la_fermeture_cm"), fermes, 100.0, "0.0")} m de la ligne de but en moyenne, déjà dans la surface : {Taux(total("porteurs_fermes_dans_la_surface"), fermes)}.",
            $"      Défenseur de champ le plus proche du tireur à la frappe ({tirs} tirs) : {parTranche} ; à 2 m ou moins : {Taux(total("tirs_defenseur_proche"), tirs)}.",
            $"  (c) Tir : non cadrés passés au-dessus de la barre, entre les poteaux : {Taux(total("non_cadres_au_dessus"), total("non_cadres"))} des non cadrés. "
                + $"Chance que le tireur s'est donnée et chance exacte du même tir (vrais attributs du gardien), par distance au but : {parBande}.",
            $"  (d) Gardien (R162) : tirs cadrés jugés avec une lecture : {bonnes + mauvaises}, du bon côté {Taux(bonnes, bonnes + mauvaises)} ; arrêtés après une bonne lecture : {Taux(total("arrets_bonne_lecture"), bonnes)} ; "
                + $"après une mauvaise : {Taux(total("arrets_mauvaise_lecture"), mauvaises)} ; jugés sans lecture : {Taux(total("arrets_sans_lecture"), total("tirs_juges_sans_lecture"))} arrêtés.",
        };
    }

    /// <summary>Le préfixe des clés des compteurs « Contacts et duels » (le même que CompteursDesContactsEtDuels.Prefixe ; un test les compare).</summary>
    public const string PrefixeDesContactsEtDuels = "contacts.";

    /// <summary>Les types de faute, clé et nom en clair, dans l'ordre d'écriture (les mêmes clés que CompteursDesContactsEtDuels.TypesDeFaute ; un test les compare).</summary>
    public static readonly IReadOnlyList<(string Cle, string Nom)> TypesDeFaute = new[]
    {
        ("tacle", "sur un tacle (R82)"),
        ("dribble", "sur un dribble seul (R172)"),
        ("aerienne", "dans un duel aérien (R173)"),
        ("retenue", "sur une retenue sans tacle (R241)"),
    };

    /// <summary>Les zones d'une faute, vues de l'équipe du fautif, clé et nom en clair (les mêmes clés que CompteursDesContactsEtDuels.Zones ; un test les compare).</summary>
    public static readonly IReadOnlyList<(string Cle, string Nom)> ZonesDUneFaute = new[]
    {
        ("tiers_defensif", "son tiers défensif"),
        ("milieu", "le tiers du milieu"),
        ("tiers_offensif", "son tiers offensif"),
    };

    /// <summary>
    /// Chantier 5 (R170 à R173) : le bloc « Contacts et duels », compteurs (a) à (d) de la section 5 de la spécification,
    /// pour un match (« matchs » = 1) ou pour un lot. Des signaux, jamais des cibles. « total » : la somme d'un compteur
    /// par sa clé sans préfixe. Le compteur (e), le coût, est la durée du match ou du lot : la commande l'écrit.
    /// </summary>
    public static IReadOnlyList<string> ContactsEtDuels(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        var regles = new[] { ("regle.r170", "R170"), ("regle.r171", "R171"), ("regle.r172", "R172"), ("regle.r173", "R173") }
            .Where(r => total(r.Item1) > 0).Select(r => r.Item2).ToList();
        string etat = regles.Count == 4 ? "les quatre règles allumées"
            : regles.Count == 0 ? "chantier éteint (par défaut), mêmes mesures"
            : $"allumée{(regles.Count > 1 ? "s" : "")} : {string.Join(", ", regles)} seulement";
        long avec = total("tetes_avec_duel"), sans = total("tetes_sans_duel"), tetes = avec + sans;
        string hauteur = tetes == 0 ? "sans objet" : V(total("hauteurs_des_tetes_cm") / 100.0 / tetes, "0.00") + " m";
        long disputes = total("vols_disputes"), deplaces = total("envoyes_deplaces");
        long fautes = TypesDeFaute.Sum(t => total("fautes." + t.Cle));
        // R241 (lot 32) : la retenue n'est écrite que s'il y en a eu, pour que l'écran d'un match sans elle reste celui d'avant.
        string parType = string.Join(" ; ", TypesDeFaute.Where(t => t.Cle != "retenue" || total("fautes." + t.Cle) > 0).Select(t => $"{t.Nom} : {ParMatch(total("fautes." + t.Cle))}"));
        string parZone = string.Join(", ", ZonesDUneFaute.Select(z => $"{z.Nom} {Taux(total("fautes_zone." + z.Cle), fautes)}"));
        long aeriens = total("duels_aeriens");
        return new[]
        {
            $"Contacts et duels (R170 à R173 ; compteurs hors journal, des signaux, jamais des cibles) : {etat}.",
            $"  (a) Têtes jouées : {ParMatch(tetes)} par match, dont sans duel : {Taux(sans, tetes)} ; hauteur moyenne du ballon à la tête : {hauteur}. "
                + $"Vols où la portée d'un joueur refuse un contact que la fenêtre commune donnait (R170) : {ParMatch(total("contacts_refuses_par_la_portee"))} par match.",
            $"  (b) Vols disputés (un envoyé par équipe, comptés à leur premier pas) : {ParMatch(disputes)} par match ; envoyés portés au point du premier contact (R171) : {ParMatch(deplaces)} par match, "
                + $"dont pris ensuite dans un duel aérien : {Taux(total("envoyes_deplaces_en_duel"), deplaces)}.",
            $"  (c) Fautes : {ParMatch(fautes)} par match ({ParMatch(total("fautes_de.A"))} de A, {ParMatch(total("fautes_de.B"))} de B) ; par type : {parType}. "
                + $"Duels au sol avec un tacle : {ParMatch(total("duels_avec_tacle"))} par match ; dribbles seuls : {ParMatch(total("dribbles_seuls"))} par match.",
            $"      Lieu de la faute, vu de l'équipe du fautif : {parZone} ; dans sa propre surface (coup franc ramené sur la limite, aucun penalty) : {ParMatch(total("fautes_dans_la_surface"))} par match.",
            $"  (d) Duels aériens : {ParMatch(aeriens)} par match, gagnés par A : {Taux(total("duels_aeriens_gagnes.A"), aeriens)}, par B : {Taux(total("duels_aeriens_gagnes.B"), aeriens)}.",
        };
    }

    /// <summary>Le préfixe des clés des compteurs « Jeu ouvert » (le même que CompteursDuJeuOuvert.Prefixe ; un test les compare).</summary>
    public const string PrefixeDuJeuOuvert = "jeu_ouvert.";

    /// <summary>
    /// Lot « jeu ouvert » (R174 à R185) : le bloc « Jeu ouvert », pour un match (« matchs » = 1) ou pour un lot : ce que
    /// chaque règle allumée a lu, prévu ou changé (compteurs (c) à (f) de la section 5 de la spécification, la part que
    /// seul le moteur sait). Des signaux, jamais des cibles. « total » : la somme d'un compteur par sa clé sans préfixe.
    /// Ce qui se lit dans le journal (ballons par joueur, couloirs, conduites longues, tirs par joueur, fautes par équipe)
    /// est mesuré par le programme specs/moteur-de-match/calculs/mesure_valeur_de_la_possession ; la durée est celle du lot.
    /// </summary>
    public static IReadOnlyList<string> JeuOuvert(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string[] numeros = { "r174", "r175", "r176", "r177", "r178", "r179", "r180", "r181", "r182", "r183", "r184", "r185" };
        string regles = string.Join(", ", numeros.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        long accueils = total("accueils_calcules"), disputees = total("passes_choisies_disputees"), libres = total("passes_choisies_libres");
        long courses = total("courses_lues"), chocs = total("chocs_prevus");
        long centres = total("centres_evalues"), choisis = total("centres_choisis");
        long fautes = total("fautes_lues");
        string reussite = choisis == 0 ? "sans objet" : V(total("reussite_prevue_des_centres_choisis_pour_mille") / 1000.0 / choisis, "0.000");
        string candidats = centres == 0 ? "sans objet" : V((double)total("candidats_des_centres") / centres, "0.00");
        string rho = fautes == 0 ? "sans objet" : V(total("somme_des_rho_pour_mille") / 1000.0 / fautes, "0.000");
        string enAppel = total("pas_avec_appels") == 0 ? "sans objet" : V((double)total("joueurs_en_appel") / total("pas_avec_appels"), "0.00");
        return new[]
        {
            $"Jeu ouvert (R174 à R185 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : {regles}. R178 (la tête au but) s'allume avec le lot 15 ; R185 n'est pas codée.",
            $"  R174, duels d'accueil déroulés : {ParMatch(accueils)} par match, dont un tacle prévu avant la décision du receveur (g1 < 1) : {Taux(total("accueils_avec_tacle_prevu"), accueils)}, "
                + $"dès son contrôle (g0 < 1) : {Taux(total("accueils_avec_tacle_au_controle"), accueils)}. Passes choisies vers un receveur disputé : {Taux(disputees, disputees + libres)} des {ParMatch(disputees + libres)} passes choisies par match.",
            $"  R175, courses libres lues : {ParMatch(courses)} par match ; la course le long de la ligne vaut plus que celle vers le but : {Taux(total("courses_d_aile_retenues"), courses)} ; "
                + $"course qui finit hors de portée de tir (elle valait 0, elle vaut le terrain gagné) : {Taux(total("courses_hors_de_portee"), courses)}.",
            $"  R176, conduites prévues arrêtées par un corps dont la prévision continue : {ParMatch(chocs)} par match, dont un tacle prévu dans les pas ajoutés : {Taux(total("chocs_prevus_avec_tacle"), chocs)}.",
            $"  R177, centres évalués (porteur sur l'aile, dernier tiers) : {ParMatch(centres)} par match, sans partenaire dans la surface (pas d'option centre) : {Taux(total("centres_sans_candidat"), centres)} ; "
                + $"candidats par centre évalué : {candidats} ; centres choisis : {ParMatch(choisis)} par match, réussite prévue moyenne : {reussite}.",
            $"  R179, pas où des joueurs attaquent la surface : {ParMatch(total("pas_avec_appels"))} par match ; joueurs en appel à ces pas : {enAppel}.",
            $"  R180, pas où un désigné qui retarde a son allure plafonnée : {ParMatch(total("retards_ralentis"))} par match.",
            $"  R181, désignations du suivant (porteur que personne ne tient) : {ParMatch(total("designations_du_suivant"))} par match ; relais au contact : {ParMatch(total("relais_au_contact"))} par match.",
            $"  R182, décisions de tacle changées : il tacle là où l'ancien test attendait : {ParMatch(total("tacles_en_plus"))} par match ; il attend là où il taclait : {ParMatch(total("tacles_en_moins"))} par match.",
            $"  R183, duels où la chance de faute lit le retard : {ParMatch(fautes)} par match ; ρ moyen : {rho} ; ρ > 1 (défenseur dominé) : {Taux(total("fautes_plus_probables"), fautes)} ; ρ < 1 (dominant) : {Taux(total("fautes_moins_probables"), fautes)}.",
            $"  R184, tacles du dernier défenseur que le seuil aurait refusés : {ParMatch(total("tacles_du_dernier"))} par match.",
        };
    }

    /// <summary>Le préfixe des clés des compteurs « Lot 12 » (le même que CompteursDuLot12.Prefixe ; un test les compare).</summary>
    public const string PrefixeDuLot12 = "lot_12.";

    /// <summary>
    /// Lot 12 (R186 à R192) : le bloc « Lot 12 », pour un match (« matchs » = 1) ou pour un lot : compteurs (a) à (e) de
    /// la section 6 de la spécification, la part que seul le moteur sait. Des signaux, jamais des cibles : on compare au
    /// vrai football après coup, on ne règle rien. « total » : la somme d'un compteur par sa clé sans préfixe.
    /// Ce qui se lit dans le journal (tirs, réceptions et temps à moins de 25 m, par numéro) est mesuré par le programme
    /// specs/moteur-de-match/calculs/mesure_valeur_de_la_possession.
    /// </summary>
    public static IReadOnlyList<string> Lot12(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        string[] numeros = { "r186", "r187", "r188", "r189", "r190", "r191", "r192" };
        string regles = string.Join(", ", numeros.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        (string Cle, string Nom)[] bandes = { ("0_6", "moins de 6 m"), ("6_12", "6 à 12 m"), ("12_18", "12 à 18 m"), ("18_25", "18 à 25 m"), ("25_et_plus", "25 m et plus") };
        (string Cle, string Nom)[] tranches = { ("moins_de_0_1", "moins de 0,1"), ("0_1_a_0_2", "0,1 à 0,2"), ("0_2_a_0_4", "0,2 à 0,4"), ("0_4_a_0_7", "0,4 à 0,7"), ("0_7_et_plus", "0,7 et plus") };
        var l = new List<string>
        {
            $"Lot 12 (R186 à R192 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : {regles}.",
            "  (a) Gardien, tirs cadrés qu'il juge (ni contrés ni déviés avant lui), selon la distance du tireur au but :",
        };
        foreach ((string cle, string nom) in bandes)
        {
            long cadres = total("cadres." + cle);
            l.Add($"      {nom} : {ParMatch(cadres)} par match ; arrêtés : {Taux(total("arrets." + cle), cadres)} ; buts : {Taux(total("buts." + cle), cadres)}.");
        }
        l.Add($"      Sans le temps de réagir (le ballon passe son plan avant la fin de sa réaction) : {ParMatch(total("cadres_sans_reaction"))} par match ; arrêtés par le corps : {Taux(total("arrets_sans_reaction"), total("cadres_sans_reaction"))}.");
        long zones = 0;
        for (int z = 0; z < 9; z++) zones += total($"zone.bande_{z / 3}.colonne_{z % 3}");
        string[] nomsDesBandes = { "basse", "milieu", "haute" };
        if (zones > 0)
        {
            l.Add($"  (b) Visée (R187), tirs décidés par le tireur : {ParMatch(zones)} par match. Zones choisies, de la gauche à la droite du tireur :");
            for (int b = 2; b >= 0; b--)
                l.Add($"      bande {nomsDesBandes[b]} : {string.Join(" | ", Enumerable.Range(0, 3).Select(c => V(100.0 * total($"zone.bande_{b}.colonne_{c}") / zones) + " %"))}");
            l.Add($"      Vitesse choisie (de la plus basse à la plus haute part) : {string.Join(" | ", Enumerable.Range(0, 3).Select(v => V(100.0 * total($"vitesse_choisie.{v}") / zones) + " %"))} ; "
                + $"point tiré dans la zone (gauche, milieu, droite) : {string.Join(" | ", Enumerable.Range(0, 3).Select(p => V(100.0 * total($"point_tire.{p}") / zones) + " %"))}.");
        }
        else l.Add("  (b) Visée : R187 éteinte ou sans effet (aucune zone choisie).");
        l.Add("      Chance estimée par le tireur contre buts marqués (à ne pas casser : l'audit 3 la trouvait juste) :");
        foreach ((string cle, string nom) in tranches)
        {
            long tirs = total("tirs_estimes." + cle);
            l.Add($"      p {nom} : {tirs} tirs, p moyen {Moyenne(total("chances_pour_mille." + cle), tirs, 1000.0, "0.000")}, buts : {Taux(total("buts_estimes." + cle), tirs)}.");
        }
        l.Add($"      Tirs non cadrés : à côté {ParMatch(total("non_cadres_a_cote"))} par match, au-dessus {ParMatch(total("non_cadres_au_dessus"))} par match.");
        l.Add($"  (c) Soutien. R188, joueurs-pas où le soutien fait courir (allure 1 au lieu de celle de R28) : {ParMatch(total("pas_en_soutien"))} par match.");
        foreach ((string cle, string nom) in new[] { ("r189", "R189, courses vers la surface"), ("r190", "R190, courses entre les lignes") })
        {
            long courses = total("courses." + cle);
            l.Add($"      {nom} : {ParMatch(courses)} par match, de {Moyenne(total("pas_de_course." + cle), courses, 10.0, "0.0")} s en moyenne ; finies par une réception du coureur : {Taux(total("courses_finies_par_une_reception." + cle), courses)} ; "
                + $"par un tir de son équipe : {Taux(total("courses_finies_par_un_tir." + cle), courses)} ; par une perte du ballon : {Taux(total("courses_finies_par_une_perte." + cle), courses)} ; "
                + $"autrement (passe vers un autre, condition qui tombe) : {Taux(total("courses_finies_autrement." + cle), courses)} ; changements de point : {ParMatch(total("changements_de_point." + cle))} par match.");
        }
        l.Add($"      R190 retenue par l'équilibre (plus personne ne resterait derrière le ballon) : {ParMatch(total("entre_les_lignes_retenu_par_l_equilibre"))} pas par match.");
        long tirsComptes = total("tirs_comptes");
        l.Add($"      Coéquipiers de champ du tireur dans la surface au moment du tir : {Moyenne(total("coequipiers_dans_la_surface_au_tir"), tirsComptes)} en moyenne ; tirs sans aucun : {Taux(total("tirs_sans_coequipier_dans_la_surface"), tirsComptes)}.");
        l.Add($"  (d) Tirs : {ParMatch(tirsComptes)} par match pour les deux équipes ; frappés hors de la surface : {Taux(total("tirs_hors_surface"), tirsComptes)} ; "
            + $"d'une possession jamais entrée dans la surface : {Taux(total("tirs_de_possessions_sans_surface"), tirsComptes)}.");
        long pertes = total("pertes_pendant_une_course");
        l.Add($"  (e) Le prix des courses : ballons perdus pendant une course de R189 ou de R190 : {ParMatch(pertes)} par match ; suivis d'un tir adverse dans les 15 s : {Taux(total("pertes_suivies_d_un_tir_adverse"), pertes)}.");
        l.Add($"  R191, R192 : places de photo décalées en profondeur : {ParMatch(total("places_decalees"))} par match ; en largeur : {ParMatch(total("places_ecartees"))} par match (0 quand tous les crans sont à 3).");
        return l;
    }

    /// <summary>Le préfixe des clés des compteurs « Lot 13 » (le même que CompteursDuLot13.Prefixe ; un test les compare).</summary>
    public const string PrefixeDuLot13 = "lot_13.";

    /// <summary>
    /// Lot 13 (R193 à R197) : le bloc « Lot 13 », pour un match (« matchs » = 1) ou pour un lot : compteurs (a) à (e) de
    /// la section 5 de la spécification, la part que seul le moteur sait. Des signaux, jamais des cibles : on compare au
    /// vrai football après coup, on ne règle rien. « total » : la somme d'un compteur par sa clé sans préfixe.
    /// Les mêmes compteurs, lot éteint (l'« avant »), s'obtiennent avec le programme
    /// specs/moteur-de-match/calculs/mesure_valeur_de_la_possession, qui écrit ce bloc dans tous les cas.
    /// </summary>
    public static IReadOnlyList<string> Lot13(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        string[] numeros = { "r193", "r194", "r195", "r196", "r197" };
        string regles = string.Join(", ", numeros.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        (string Cle, string Nom)[] bandes = { ("0_6", "moins de 6 m"), ("6_12", "6 à 12 m"), ("12_18", "12 à 18 m"), ("18_25", "18 à 25 m"), ("25_et_plus", "25 m et plus") };
        (string Cle, string Nom)[] etats = { ("pret.pres", "prêt, sur la ligne"), ("pret.loin", "prêt, loin de la ligne"), ("en_course.pres", "en course, sur la ligne"), ("en_course.loin", "en course, loin de la ligne") };
        long Somme(string debut) => bandes.Sum(b => total(debut + "." + b.Cle));
        var l = new List<string>
        {
            $"Lot 13 (R193 à R197 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : {(regles.Length > 0 ? regles : "aucune")}.",
            "  (a) Le gardien au pas de la frappe, selon la distance du tireur au but (« sa place » : la cible que la Décision lui donne à ce pas ; « la ligne » : celle du tireur au centre du but) :",
        };
        foreach ((string cle, string nom) in bandes.Append(("", "toutes distances")))
        {
            long T(string debut) => cle.Length > 0 ? total(debut + "." + cle) : Somme(debut);
            long frappes = T("frappes"), avecPlace = T("frappes_avec_une_place");
            l.Add($"      {nom} : {ParMatch(frappes)} frappes par match ; avancée devant sa ligne : {Moyenne(T("avancee_cm"), frappes, 100.0)} m ; écart à la ligne : {Moyenne(T("ecart_a_la_ligne_cm"), frappes, 100.0)} m ; "
                + $"écart à sa place : {Moyenne(T("ecart_a_la_place_cm"), avecPlace, 100.0)} m ; vitesse : {Moyenne(T("vitesse_cm_par_s"), frappes, 100.0)} m/s ; "
                + $"à la vitesse d'arrêt net ou moins : {Taux(T("gardien_arrete"), frappes)} ; prêt (vitesse en largeur à la vitesse d'arrêt net ou moins) : {Taux(T("gardien_pret"), frappes)}.");
        }
        l.Add("  (b) Tirs cadrés qu'il juge (ni contrés ni déviés avant lui) et leurs buts, selon qu'il est prêt ou en course, sur la ligne (0,5 m ou moins) ou plus loin :");
        long butsPres = 0, butsEnTout = 0;
        foreach ((string cle, string nom) in etats)
        {
            long cadres = Somme("cadres." + cle), buts = Somme("buts." + cle);
            butsEnTout += buts;
            if (cle.EndsWith("pres", StringComparison.Ordinal)) butsPres += buts;
            l.Add($"      {nom} : {ParMatch(cadres)} par match ; buts : {Taux(buts, cadres)}.");
        }
        l.Add($"      Part des buts encaissés avec le gardien sur la ligne (0,5 m ou moins) : {Taux(butsPres, butsEnTout)}.");
        foreach ((string cle, string nom) in bandes)
        {
            long cadres = etats.Sum(e => total($"cadres.{e.Cle}.{cle}")), buts = etats.Sum(e => total($"buts.{e.Cle}.{cle}"));
            long cadresPres = total($"cadres.pret.pres.{cle}") + total($"cadres.en_course.pres.{cle}"), butsPresIci = total($"buts.pret.pres.{cle}") + total($"buts.en_course.pres.{cle}");
            l.Add($"      {nom} : {ParMatch(cadres)} cadrés par match, buts : {Taux(buts, cadres)} ; gardien sur la ligne : {Taux(butsPresIci, cadresPres)} ; plus loin : {Taux(buts - butsPresIci, cadres - cadresPres)}.");
        }
        long choix = 0;
        for (int a = 0; a < 9; a++) choix += total($"avancee_choisie.{a}");
        if (choix > 0)
        {
            l.Add($"  (c) R194, gardiens-pas où il choisit son avancée : {ParMatch(choix)} par match ; avancée choisie : {Moyenne(total("avancees_choisies_cm"), choix, 100.0)} m en moyenne, pour un plafond (R163 et R137) de {Moyenne(total("plafonds_cm"), choix, 100.0)} m.");
            l.Add($"      Rang choisi, de l'avancée la plus petite (« gardien.avancee_tir ») au plafond : {string.Join(" | ", Enumerable.Range(0, 9).Select(a => V(100.0 * total($"avancee_choisie.{a}") / choix) + " %"))}.");
            l.Add($"      Le plus grand danger, à l'avancée choisie, est la passe suivante : {Taux(total("pas_ou_la_passe_decide"), choix)} ; aucun danger calculé (il garde le plafond) : {Taux(total("pas_sans_danger"), choix)}.");
        }
        else l.Add("  (c) R194 éteinte ou sans effet (aucune avancée choisie).");
        long arrivees = total("arrivees_a_portee_de_tir");
        l.Add($"  (d) Passes attendues arrivées à portée de tir : {ParMatch(arrivees)} par match ; gardien à l'arrêt quand le ballon arrive : {Taux(total("arrivees_gardien_a_l_arret"), arrivees)} ; à la vitesse d'arrêt net ou moins : {Taux(total("arrivees_gardien_pret"), arrivees)} ; "
            + $"distance qui lui manquait jusqu'à sa place : {Moyenne(total("distances_manquantes_cm"), arrivees, 100.0)} m en moyenne.");
        l.Add($"      R195 : gardiens-pas de freinage pendant une passe : {ParMatch(total("pas_de_freinage"))} par match ; en pas chassés : {ParMatch(total("pas_chasses"))} par match.");
        long contrePied = total("tirs_a_contre_pied");
        l.Add($"  (e) Tirs cadrés où le gardien, en course, est pris à contre-pied (le ballon part du côté opposé à sa course) : {ParMatch(contrePied)} par match ; buts : {Taux(total("buts_a_contre_pied"), contrePied)}.");
        l.Add($"  R197 : à l'ouverture de la seconde période, joueurs encore éliminés par un duel de la première : {ParMatch(total("elimines_a_la_pause"))} par match ; encore dans le délai entre deux duels : {ParMatch(total("en_delai_de_duel_a_la_pause"))} par match (effacés si R197 est allumée).");
        return l;
    }

    /// <summary>Le préfixe des clés des compteurs « Lot 15 » (le même que CompteursDuLot15.Prefixe ; un test les compare).</summary>
    public const string PrefixeDuLot15 = "lot_15.";

    /// <summary>
    /// Le bloc « Lot 15 (R202 à R211) » (spécification 15, section 5), à partir des compteurs hors journal additionnés sur
    /// « matchs » matchs (1 pour un seul match). Des signaux, jamais des cibles. Écrit seulement si une règle du lot est
    /// allumée ; les compteurs marqués * de la spécification ((a), (b), (c), (d), (h)) tournent aussi lot éteint, et se
    /// lisent alors avec le programme specs/moteur-de-match/calculs/mesure_valeur_de_la_possession.
    /// </summary>
    public static IReadOnlyList<string> Lot15(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.00");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        string[] numeros = { "r202", "r203", "r204", "r205", "r206", "r207", "r208", "r209", "r210", "r211" };
        string regles = string.Join(", ", numeros.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        long fautes = total("fautes"), tires = total("penaltys.tires");
        long sorties = total("sorties_de_but.attaquant") + total("sorties_de_but.defenseur") + total("sorties_de_but.gardien") + total("sorties_de_but.aucun");
        long bras = total("arrets.dans_les_bras"), bout = total("arrets.au_bout_des_bras"), repousses = total("repousses");
        long joues = total("corners.joues"), tetes = total("tetes.au_but"), proches = total("coups_francs.proches");
        long cfTirs = Enumerable.Range(0, 4).Sum(k => total("cf_tirs.bande." + k)), cfButs = Enumerable.Range(0, 4).Sum(k => total("cf_buts.bande." + k));
        string[] bandes = { "moins de 20 m", "20 à 25 m", "25 à 30 m", "30 m et plus" };
        var l = new List<string>
        {
            $"Lot 15 (R202 à R211 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : {(regles.Length > 0 ? regles : "aucune")}.",
            $"  (a) Fautes : {ParMatch(fautes)} par match ; dans la surface du fautif : {ParMatch(total("fautes_dans_la_surface"))} par match ({Taux(total("fautes_dans_la_surface"), fautes)} des fautes). "
                + $"Penaltys accordés : {ParMatch(total("penaltys.accordes"))} par match ; tirés : {tires} ; colonne du tireur : gauche {Taux(total("penaltys.colonne.gauche"), tires)}, centre {Taux(total("penaltys.colonne.centre"), tires)}, droite {Taux(total("penaltys.colonne.droite"), tires)}.",
            $"      Penaltys marqués : {Taux(total("penaltys.marques"), tires)} ; arrêtés : {Taux(total("penaltys.arretes"), tires)} ; à côté ou au-dessus : {Taux(total("penaltys.a_cote"), tires)}. "
                + $"Gardien : bon côté {total("penaltys.bon_cote")}, mauvais côté {total("penaltys.mauvais_cote")}, ballon dans l'axe {total("penaltys.au_centre")}. Penaltys frappés avec un joueur dans la surface (doit valoir 0) : {total("penaltys.avec_un_joueur_dans_la_surface")}. Penaltys tirés après « remise.attente_max » pas d'attente (des joueurs se gênent et n'atteignent pas leur place) : {total("penaltys.partis_a_l_attente")}.",
            $"  (b) Fautes par cas de R210 : occasion nette détruite {Taux(total("fautes_par_cas.occasion_nette"), fautes)} (dont dans la surface : {total("occasions_nettes_dans_la_surface")}) ; par derrière {Taux(total("fautes_par_cas.par_derriere"), fautes)} ; "
                + $"attaque prometteuse arrêtée {Taux(total("fautes_par_cas.attaque_prometteuse"), fautes)} ; le reste {Taux(total("fautes_par_cas.reste"), fautes)}.",
            $"      Cartons : jaunes {ParMatch(total("jaunes.a") + total("jaunes.b"))} par match ({ParMatch(total("jaunes.a"))} à A, {ParMatch(total("jaunes.b"))} à B), dont deuxièmes jaunes {total("cartons.deuxiemes_jaunes")} ; "
                + $"rouges {ParMatch(total("rouges.a") + total("rouges.b"))} par match ({ParMatch(total("rouges.a"))} à A, {ParMatch(total("rouges.b"))} à B), dont directs {total("cartons.rouges_directs")}.",
            $"  (c) Sorties derrière la ligne de but, hors du cadre : {ParMatch(sorties)} par match ; dernier toucheur : attaquant {Taux(total("sorties_de_but.attaquant"), sorties)}, défenseur {Taux(total("sorties_de_but.defenseur"), sorties)}, "
                + $"gardien {Taux(total("sorties_de_but.gardien"), sorties)}, personne {Taux(total("sorties_de_but.aucun"), sorties)}.",
            $"      Dernier contact du défenseur : tête {total("sorties_du_defenseur.tete")}, contrôle raté {total("sorties_du_defenseur.controle_rate")}, tir contré {total("sorties_du_defenseur.tir_contre")}, "
                + $"frappe (passe, dégagement) {total("sorties_du_defenseur.frappe")}, tacle {total("sorties_du_defenseur.tacle")} (toujours 0 : un tacle gagné donne le ballon au défenseur), autre {total("sorties_du_defenseur.autre")}. "
                + $"Corners accordés : {ParMatch(total("corners.accordes"))} par match ({ParMatch(total("corners.a"))} à A, {ParMatch(total("corners.b"))} à B) ; joués : {ParMatch(joues)}.",
            $"  (d) Arrêts (R135 allumée) : dans les bras (Δ ≤ r0) {Taux(bras, bras + bout)} ; au bout des bras {Taux(bout, bras + bout)}, e moyen {Moyenne(total("arrets.somme_des_e"), bout, 1000.0)}. "
                + $"Ballons repoussés (R204) : {ParMatch(repousses)} par match ; ensuite : corner {Taux(total("repousses.en_corner"), repousses)}, repris par l'attaque {Taux(total("repousses.repris_par_l_attaque"), repousses)}, "
                + $"par la défense {Taux(total("repousses.repris_par_la_defense"), repousses)}, autre {Taux(total("repousses.autres"), repousses)} ; but de l'attaque dans les 5 s : {Taux(total("repousses.buts"), repousses)}.",
            $"  (e) Corners joués : {ParMatch(joues)} par match ; point visé : P1 {total("corners.point.1")}, P2 {total("corners.point.2")}, P3 {total("corners.point.3")}, P4 {total("corners.point.4")}, P5 {total("corners.point.5")}, en passe {total("corners.en_passe")} ; "
                + $"partis à « remise.attente_max » : {total("corners.partis_a_l_attente")}.",
            $"      Premier contact : attaque {Taux(total("corners.premier_contact.attaque"), joues)}, défense {Taux(total("corners.premier_contact.defense"), joues)}, gardien {Taux(total("corners.premier_contact.gardien"), joues)}, "
                + $"personne {Taux(total("corners.premier_contact.personne"), joues)} ; premier contact disputé (duel aérien) : {Taux(total("corners.disputes"), joues)} ; tir au premier contact : {Taux(total("corners.tir_au_premier_contact"), joues)}.",
            $"      Dans les 10 s : tir de l'attaque {Taux(total("corners.avec_tir"), joues)} ; but {Taux(total("corners.avec_but"), joues)} ; ballon tenu par la défense (la « contre-attaque » de la spécification, lue ainsi) {Taux(total("corners.recuperes"), joues)}.",
            $"  (f) Têtes jugées hors de la zone de dégagement : {ParMatch(total("tetes.jugees"))} par match ; têtes au but : {ParMatch(tetes)} par match, à {Moyenne(total("tetes.distance_cm"), tetes, 100.0, "0.0")} m du but en moyenne ; "
                + $"cadrées {Taux(total("tetes.cadrees"), tetes)} ; buts {Taux(total("tetes.buts"), tetes)} ; venues d'un corner {total("tetes.origine.corner")}, d'un coup franc {total("tetes.origine.coup_franc")}, du jeu {total("tetes.origine.jeu")}.",
            $"  (g) Coups francs de faute à « tir.distance_max » ou moins du but : {ParMatch(proches)} par match ; tir {Taux(total("coups_francs.tires"), proches)}, centre {Taux(total("coups_francs.centres"), proches)}, passe {Taux(total("coups_francs.passes"), proches)} ; "
                + $"centres des autres coups francs : {ParMatch(total("coups_francs.lointains_centres"))} par match. Murs : {ParMatch(total("murs"))} par match, de {Moyenne(total("murs.taille"), total("murs"), 1.0, "0.0")} hommes en moyenne.",
            $"      Tirs directs : {cfTirs} ; par-dessus le mur {total("cf_tirs.par_dessus")}, à côté du mur {total("cf_tirs.a_cote")}, contrés {total("cf_tirs.contres")} ; cadrés {Taux(total("cf_tirs.cadres"), cfTirs)} ; buts {Taux(cfButs, cfTirs)} ; "
                + "buts par distance : " + string.Join(" ; ", Enumerable.Range(0, 4).Select(k => $"{bandes[k]} {total("cf_buts.bande." + k)} sur {total("cf_tirs.bande." + k)}")) + ".",
            $"  (h) Passes choisies : {ParMatch(total("passes.choisies"))} par match ; vers un partenaire à moins de 1 m de la limite du hors-jeu : {Taux(total("passes.pres_de_la_limite"), total("passes.choisies"))} ; "
                + $"partenaires vus écartés pour hors-jeu, comptés à chaque passe choisie : {ParMatch(total("passes.partenaires_ecartes"))} par match.",
            $"  (i) Joueurs exclus sortis : {ParMatch(total("dix.sortis"))} par match ; temps de ballon en jeu avec un joueur de moins : {V(total("dix.pas") / 600.0 / matchs, "0.0")} min par match. "
                + $"Penaltys et corners joués : {total("remises.regardees")} ; paires de joueurs à moins de 0,5 m l'un de l'autre à la remise, hors mur : {Moyenne(total("remises.paires"), total("remises.regardees"))} par remise.",
        };
        return l;
    }

    /// <summary>Le préfixe des clés des compteurs « Lot 14 » (le même que CompteursDuLot14.Prefixe ; un test les compare).</summary>
    public const string PrefixeDuLot14 = "lot_14.";

    /// <summary>
    /// Lot 14 (R198 à R201) : le bloc « Lot 14 », pour un match (« matchs » = 1) ou pour un lot : compteurs (a) à (g) de
    /// la section 5 de la spécification, la part que seul le moteur sait. Des signaux, jamais des cibles : on compare au
    /// vrai football après coup, on ne règle rien. « total » : la somme d'un compteur par sa clé sans préfixe.
    /// Les mêmes compteurs, lot éteint (l'« avant », qui mesure les causes du diagnostic), s'obtiennent avec le programme
    /// specs/moteur-de-match/calculs/mesure_valeur_de_la_possession, qui écrit ce bloc dans tous les cas.
    /// </summary>
    public static IReadOnlyList<string> Lot14(Func<string, long> total, int matchs)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        string[] numeros = { "r198", "r199", "r200", "r201" };
        string regles = string.Join(", ", numeros.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        (string Cle, string Nom)[] bandes = { ("0_6", "moins de 6 m"), ("6_12", "6 à 12 m"), ("12_18", "12 à 18 m"), ("18_25", "18 à 25 m"), ("25_et_plus", "25 m et plus") };
        (string Cle, string Nom)[] raisons =
        {
            ("pas_a_temps", "à portée mais pas à temps"), ("hors_du_rayon", "à temps mais hors du rayon de sortie"), ("ecarte", "à temps et à portée, écarté par R119 ou R123"),
            ("ni_a_temps_ni_a_portee", "ni à temps ni à portée"), ("aucun_candidat", "personne ne pouvait être désigné"), ("r126_eteinte", "R126 éteinte"),
        };
        long Somme(string debut) => bandes.Sum(b => total(debut + "." + b.Cle));
        var l = new List<string>
        {
            $"Lot 14 (R198 à R201 ; compteurs hors journal, des signaux, jamais des cibles) : règles allumées : {(regles.Length > 0 ? regles : "aucune")}.",
            "  (a) Au pas de chaque frappe, selon la distance du tireur au but : le défenseur de champ le plus proche du tireur, et le plus proche DEVANT lui (du côté du but visé) :",
        };
        foreach ((string cle, string nom) in bandes.Append(("", "toutes distances")))
        {
            long T(string debut) => cle.Length > 0 ? total(debut + "." + cle) : Somme(debut);
            long frappes = T("frappes"), avec = T("frappes_avec_un_defenseur"), devant = T("frappes_avec_un_defenseur_devant");
            l.Add($"      {nom} : {ParMatch(frappes)} frappes par match ; le plus proche : {Moyenne(T("plus_proche_cm"), avec, 100.0)} m, à 2 m ou moins : {Taux(T("plus_proche_a_2_m"), frappes)}, à 4 m ou moins : {Taux(T("plus_proche_a_4_m"), frappes)} ; "
                + $"le plus proche devant : {Moyenne(T("devant_cm"), devant, 100.0)} m, à 2 m ou moins : {Taux(T("devant_a_2_m"), frappes)}, à 4 m ou moins : {Taux(T("devant_a_4_m"), frappes)}.");
        }
        l.Add("  (b) Défenseurs de champ dans le triangle tireur–poteaux au pas de la frappe (le centre du joueur dans le triangle) ; pour chaque cas : tirs, buts, contrés :");
        foreach ((string cle, string nom) in bandes.Append(("", "toutes distances")))
        {
            long T(string debut) => cle.Length > 0 ? total(debut + "." + cle) : Somme(debut);
            long frappes = T("frappes");
            string Cas(int c, string titre)
            {
                long tirs = T($"corps_{c}.tirs");
                return $"{titre} : {Taux(tirs, frappes)} des tirs, buts {Taux(T($"corps_{c}.buts"), tirs)}, contrés {Taux(T($"corps_{c}.contres"), tirs)}";
            }
            l.Add($"      {nom} : {Cas(0, "aucun")} ; {Cas(1, "un")} ; {Cas(2, "deux et plus")}.");
        }
        long obtenus = total("tirs_avec_obtention"), immediats = total("tirs_immediats"), apresPasse = total("tirs_immediats_apres_une_passe"), avecDesigne = total("tirs_immediats_avec_un_designe");
        l.Add($"  (c) Délai entre l'obtention du ballon et le tir : {Moyenne(total("delais_en_pas"), obtenus, 10.0)} s en moyenne ; à 0,3 s ou moins : {Taux(immediats, obtenus)} ; de 0,4 à 1 s : {Taux(total("tirs_dans_la_seconde"), obtenus)} ; au-delà : {Taux(total("tirs_plus_tard"), obtenus)}.");
        l.Add($"      Tirs à 0,3 s ou moins qui suivent l'arrivée d'une passe au sol attendue : {ParMatch(apresPasse)} par match ({Taux(apresPasse, immediats)} des tirs à 0,3 s ou moins) ; avec un désigné pendant le vol : {Taux(avecDesigne, apresPasse)} ; avec un couvreur (R101) pendant le vol : {Taux(total("tirs_immediats_avec_un_couvreur"), apresPasse)}.");
        l.Add($"      Sans désigné pendant le vol ({ParMatch(apresPasse - avecDesigne)} par match), ce qui manquait au choix de R126 au premier pas du vol : "
            + string.Join(" ; ", raisons.Select(r => $"{r.Nom} : {Taux(total("tirs_immediats_sans_designe." + r.Cle), apresPasse - avecDesigne)}"))
            + $". Aucun joueur non dépassé mesurable (R199 ne trouverait personne) : {Taux(total("tirs_immediats_sans_non_depasse"), apresPasse - avecDesigne)}.");
        l.Add("  (d) Pression lue par le tir, avec R35 (tout adversaire de champ à « pression.rayon » ou moins) et avec R200 (de face seulement) ; calculées toutes deux, celle qui sert est celle de la règle en vigueur :");
        foreach ((string cle, string nom) in bandes.Append(("", "toutes distances")))
        {
            long T(string debut) => cle.Length > 0 ? total(debut + "." + cle) : Somme(debut);
            long frappes = T("frappes");
            l.Add($"      {nom} : R35 : {Moyenne(T("pression_milliemes"), frappes, 1000.0)} en moyenne, tirs sous pression (plus que 0) : {Taux(T("sous_pression"), frappes)} ; R200 : {Moyenne(T("pression_de_face_milliemes"), frappes, 1000.0)}, sous pression : {Taux(T("sous_pression_de_face"), frappes)}.");
        }
        long arrivees = total("arrivees_pres_du_but"), enVol = total("arrivees_avec_un_designe_en_vol"), designes = total("arrivees_avec_un_designe"), couvreurs = total("arrivees_avec_un_couvreur");
        l.Add($"  (e) Passes au sol attendues arrivées près du but (à 16,5 m + « ligne.ecart_recul » ou moins de la ligne de but) : {ParMatch(arrivees)} par match ; avec un désigné pendant le vol : {Taux(enVol, arrivees)}.");
        l.Add($"      À l'arrivée : un désigné sur le receveur : {Taux(designes, arrivees)}, à {Moyenne(total("designe_a_k_etoile_cm"), designes, 100.0)} m de K* en moyenne ; un couvreur : {Taux(couvreurs, arrivees)}, à {Moyenne(total("couvreur_a_k_cm"), couvreurs, 100.0)} m de K ; "
            + $"un défenseur de champ dans le triangle point d'arrivée–poteaux : {Taux(total("arrivees_avec_un_corps_dans_le_triangle"), arrivees)}.");
        l.Add($"      Sans désigné pendant le vol ({ParMatch(arrivees - enVol)} par match), ce qui manquait au choix de R126 : "
            + string.Join(" ; ", raisons.Select(r => $"{r.Nom} : {Taux(total("arrivees_sans_designe." + r.Cle), arrivees - enVol)}"))
            + $". Aucun joueur non dépassé mesurable : {Taux(total("arrivees_sans_non_depasse"), arrivees - enVol)}.");
        long parR199 = total("designations_par_r199");
        l.Add($"  (f) R199 : désignations faites pendant un vol par « le premier arrivé » : {ParMatch(parR199)} par match, dont celles que R126 aurait refusées (désigné ni à temps, ni à portée, ou écarté) : {Taux(total("designations_que_r126_aurait_refusees"), parR199)} ; "
            + $"changements de désigné pendant un vol qui arrive près du but : {ParMatch(total("changements_en_vol_pres_du_but"))} par match.");
        long horsLigne = Somme("hors_ligne_au_tir");
        long frappesEnTout = Somme("frappes");
        l.Add($"  (g) R201 : joueurs-pas où la règle joue (éteinte : où elle jouerait) : {ParMatch(total("joueurs_pas_de_retour_defensif"))} par match. Au pas de la frappe, joueurs de champ de l'équipe qui défend hors de sa ligne défensive (milieux et attaquants) "
            + $"plus près de leur but que le ballon : {Moyenne(Somme("hors_ligne_derriere_le_ballon"), frappesEnTout)} par tir, sur {Moyenne(horsLigne, frappesEnTout)} ("
            + string.Join(" ; ", bandes.Select(b => $"{b.Nom} : {Moyenne(total("hors_ligne_derriere_le_ballon." + b.Cle), total("frappes." + b.Cle))}")) + ").");
        return l;
    }

    /// <summary>Le préfixe des clés des compteurs « Valeur de la possession » (le même que CompteursDeLaValeurDeLaPossession.Prefixe ; un test les compare).</summary>
    public const string PrefixeDeLaValeurDeLaPossession = "possession.";

    /// <summary>
    /// Lot « valeur de la possession » (R164 à R169) : le bloc « Valeur de la possession », compteurs (a) à (f) de la
    /// section 5 de la spécification, pour un match (« matchs » = 1) ou pour un lot. Des signaux, jamais des cibles.
    /// « total » : la somme d'un compteur par sa clé sans préfixe ; « lieux » : les lieux évalués (compteur du chantier 3).
    /// La durée du lot (compteur f) est la dernière ligne de la commande. Les mesures sont celles de la Décision : une
    /// possession est une suite de pas où la même équipe a la possession lisible ; elle est « arrivée » quand son porteur
    /// décide à moins de 25 m du centre du but.
    /// </summary>
    public static IReadOnlyList<string> ValeurDeLaPossession(Func<string, long> total, int matchs, long lieux)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        bool allume = total("regles_allumees") > 0;
        string[] cles = { "r164", "r165", "r166", "r167", "r168", "r169" };
        string regles = string.Join(", ", cles.Where(c => total("regle." + c) > 0).Select(c => c.ToUpperInvariant()));
        long passes = total("passes_choisies"), parLaSuite = total("passes_par_la_suite");
        string Equipe(string e)
        {
            long possessions = total("possessions." + e), arrivees = total("possessions_arrivees." + e), tirs = total("tirs_choisis." + e);
            return $"{e} : {ParMatch(possessions)} possessions par match, de {Moyenne(total("pas_de_possession." + e), possessions, 10.0, "0.0")} s en moyenne ; arrivées à moins de 25 m : {Taux(arrivees, possessions)} ; "
                + $"parmi elles, finies par un tir choisi : {Taux(total("possessions_arrivees_avec_tir." + e), arrivees)} ; tirs choisis par possession arrivée : {Moyenne(tirs, arrivees)} ; "
                + $"tirs choisis par possession : {Moyenne(tirs, possessions, 1.0, "0.000")} ; tirs choisis : {ParMatch(tirs)} par match, dont à la première décision après l'obtention : {Taux(total("tirs_a_la_premiere_decision." + e), tirs)} ; "
                + $"décisions à 12-18 m où le tir est choisi : {Taux(total("tirs_dans_la_bande." + e), total("decisions_dans_la_bande." + e))}";
        }
        // (c), réécrit par la reprise du 21/12 (spécification, R.5) : trois lignes par type d'option.
        string[] nomsDesTranches = { "0", "moins de 0,1", "0,1 à 0,3", "0,3 à 0,6", "0,6 et plus" };
        string Garde(string type, string nom)
        {
            long suivies = total("gardes_suivies." + type), pertes = total("pertes_constatees." + type);
            return $"{nom} ({suivies} choisies, suivies jusqu'à la décision suivante du porteur) : perte prévue {Moyenne(total("pertes_prevues_millioniemes." + type), suivies, 10_000.0, "0.0")} % en moyenne, "
                + $"perte constatée (par un tacle) {Taux(pertes, suivies)}"
                + (total("regle." + (type == "conduite" ? "r166" : "r167")) > 0
                    ? $" ; tacle prévu : {Taux(total("tacles_prevus." + type), suivies)}"
                        + (total("contacts_prevus." + type) > 0 ? $", contact prévu : {Taux(total("contacts_prevus." + type), suivies)}" : "")
                        + $" ; parmi les pertes constatées : un tacle était prévu {Taux(total("pertes_avec_tacle_prevu." + type), pertes)}, "
                        + $"au même pas {Taux(total("pertes_avec_tacle_au_meme_pas." + type), pertes)}, à un autre pas {Taux(total("pertes_avec_tacle_a_un_autre_pas." + type), pertes)}"
                        + (total("contacts_prevus." + type) > 0 ? $", un contact était prévu {Taux(total("pertes_avec_contact_prevu." + type), pertes)}" : "")
                        + $", le tacleur est le presseur prévu {Taux(total("pertes_par_le_presseur_prevu." + type), pertes)}"
                    : " ; duel prévu éteint : la perte prévue est 1 − p de la règle en vigueur");
        }
        string ParTranche(string type) =>
            "        par tranche de perte prévue (prévue en moyenne → constatée) : " + string.Join(" ; ", Enumerable.Range(0, nomsDesTranches.Length).Select(k =>
            {
                long gardes = total($"tranche{k}.gardes.{type}");
                return gardes == 0
                    ? $"{nomsDesTranches[k]} : aucune garde"
                    : $"{nomsDesTranches[k]} : {Moyenne(total($"tranche{k}.pertes_prevues_millioniemes.{type}"), gardes, 10_000.0, "0.0")} % → {Taux(total($"tranche{k}.pertes_constatees.{type}"), gardes)}";
            })) + ".";
        string Autour(string type)
        {
            long ancienne = total("pertes_ancienne_mesure." + type);
            return $"        désigné changé avant la décision suivante (PV-7) : {Taux(total("designe_change." + type), total("gardes_avec_presseur." + type))} ; "
                + $"arrêts par un corps (R155) : prévus {total("arrets_prevus." + type)}, constatés {total("arrets_constates." + type)}, prévus et constatés {total("arrets_prevus_et_constates." + type)} ; "
                + $"ancienne mesure (tout duel perdu dans {(type == "conduite" ? "0,9" : "0,5")} s) : {Taux(ancienne, total("gardes_suivies." + type))}, dont par un tacle avant la décision suivante {total("pertes_constatees." + type)}, "
                + $"par un tacle après elle {total("pertes_apres_la_decision_suivante." + type)}, dans un dribble du porteur {total("pertes_dans_un_dribble." + type)}, déclencheur non lu {total("pertes_de_declencheur_inconnu." + type)}.";
        }
        var lignes = new List<string>
        {
            $"Valeur de la possession (R164 à R169 ; compteurs hors journal, des signaux, jamais des cibles) : {(allume ? $"règles allumées : {regles} ; passes suivantes comptées : {total("passes_suivantes") / matchs} ; duel prévu comme le moteur (DP1 à DP5) : {(total("regle.duel_comme_le_moteur") > 0 ? "oui" : "non")}" : "lot éteint (par défaut), mêmes mesures")}.",
            $"  (a) Suites (R164) : options choisies par la suite (S au-dessus de la valeur du lieu) : {ParMatch(total("choix_par_la_suite"))} par match ; parmi elles, passes : {ParMatch(parLaSuite)} par match, "
                + $"vers l'arrière (plus de 3 m) : {Taux(total("passes_par_la_suite_vers_l_arriere"), parLaSuite)}, changements d'aile (plus de 25 m de côté) : {Taux(total("passes_par_la_suite_changement_d_aile"), parLaSuite)}.",
            $"      Toutes les passes choisies ({ParMatch(passes)} par match ; point visé, au choix du porteur) : vers l'avant {Taux(total("passes_choisies_vers_l_avant"), passes)} ; vers l'arrière {Taux(total("passes_choisies_vers_l_arriere"), passes)} ; changements d'aile {Taux(total("passes_choisies_changement_d_aile"), passes)}.",
            $"  (b) Tirs. {Equipe("A")}.",
            $"      {Equipe("B")}.",
            $"  (c) Le duel prévu face au moteur. {Garde("conduite", "Conduites")}.",
            ParTranche("conduite"),
            Autour("conduite"),
            $"      {Garde("attente", "Attentes")}.",
            ParTranche("attente"),
            Autour("attente"),
            $"  (d) Après un tir non marqué : l'équipe du tireur tient de nouveau le ballon dans les 3 s : {Taux(total("tirs_non_marques_repris"), total("tirs_non_marques"))} (à comparer à tir.part_reprise).",
            $"  (e) Boucles de passes : passes qui reviennent au passeur précédent en moins de 2 s : {Taux(total("passes_en_boucle"), total("passes_frappees"))} des passes frappées.",
            $"  (f) Coût, par match : décisions du porteur {ParMatch(total("decisions_du_porteur"))} ; lieux évalués {ParMatch(lieux)} ({Moyenne(lieux, total("decisions_du_porteur"), 1.0, "0.0")} par décision) ; suites évaluées {ParMatch(total("suites_evaluees"))} (passes de suite notées : {ParMatch(total("passes_de_suite"))}) ; "
                + $"chances du même tir (R165) {ParMatch(total("chances_du_meme_tir"))}, candidats de tir écourtés par la réduction {ParMatch(total("candidats_ecourtes"))}, visées calculées en entier par chance {Moyenne(total("candidats_de_tir") - total("candidats_ecourtes"), total("chances_du_meme_tir"), 1.0, "0.0")} ; valeurs relues en mémoire {ParMatch(total("valeurs_en_memoire"))} ; "
                + $"duels prévus {ParMatch(total("duels_prevus"))}, dont réglés sans rien dérouler (C4) {ParMatch(total("duels_regles_sans_derouler"))} ; passes de suite écartées par la borne (C1) {ParMatch(total("passes_ecartees_par_la_borne"))} ; chances de tir qui lisent d'abord la visée gagnante d'un lieu voisin (C3) {ParMatch(total("chances_avec_visee_en_premier"))}.",
        };
        // (f) élargi (outil de mesure seulement) : le temps propre de chaque partie, relevé par le chronomètre du programme de mesure.
        if (total("chronometre") > 0)
        {
            string Secondes(string nom) => V(total("temps_microsecondes." + nom) / 1_000_000.0 / matchs, "0.0");
            lignes.Add($"      Temps de calcul par match (chronomètre de mesure, temps propre de chaque partie, en secondes d'un cœur) : valeur d'un lieu hors tir (V_0) {Secondes("v0_hors_tir")} ; "
                + $"chance de tir d'un lieu {Secondes("chance_de_tir")} ; Π et Σ {Secondes("pi_et_sigma")} ; passes de suite (S_k) {Secondes("s_k")} ; duel prévu {Secondes("duel_prevu")} ; "
                + $"reste de la décision du porteur {Secondes("decision_reste")} ; reste du match {Secondes("hors_decision")}.");
        }
        return lignes;
    }

    /// <summary>Le préfixe des clés des compteurs « Défense collective » (le même que CompteursDeLaDefenseCollective.Prefixe ; un test les compare).</summary>
    public const string PrefixeDeLaDefenseCollective = "defense_collective.";

    /// <summary>
    /// Chantier 4 (R149 à R157) : le bloc « Défense collective », compteurs (a) à (e) et (g) de la section 5 de la
    /// spécification, pour un match (« matchs » = 1) ou pour un lot. Des signaux, jamais des cibles. « total » : la somme
    /// d'un compteur par sa clé sans préfixe ; « suites » : ce que les porteurs arrêtés ont fait ensuite. Le compteur (f)
    /// (désignations, allers-retours, cadreurs dépassés) est celui de R115, écrit au-dessus ; (h) est la durée du lot.
    /// </summary>
    public static IReadOnlyList<string> DefenseCollective(Func<string, long> total, int matchs, IReadOnlyList<string> suites)
    {
        string ParMatch(long x) => V((double)x / matchs, "0.0");
        string Moyenne(long somme, long sur, double echelle = 1.0, string format = "0.00") => sur == 0 ? "sans objet" : V(somme / echelle / sur, format);
        long proches = total("tirs_proches"), entrees = total("entrees_en_zone"), pasLigne = total("pas_avec_porteur_et_ligne"), pasZone = total("pas_en_zone");
        bool allume = total("regles_allumees") > 0;
        string apres = suites.Count == 0 ? "aucune" : string.Join(", ", suites.Select(x => $"{x} {total("apres_l_arret." + x)}"));
        return new[]
        {
            $"Défense collective (R149 à R157 ; compteurs hors journal, des signaux, jamais des cibles) : {(allume ? "règles du chantier allumées" : "chantier éteint (par défaut), mêmes mesures")}.",
            $"  (a) Tirs de 12 m ou moins : {proches} sur {total("tirs")} tirs. Mètres parcourus ballon au pied par le tireur dans les 3 s d'avant : {Moyenne(total("metres_conduits_cm"), proches, 100.0)} m en moyenne ; "
                + $"un défenseur de champ à 2 m ou moins au tir : {Taux(total("tirs_proches_defenseur_proche"), proches)} ; un tacle tenté sur le tireur dans ces 3 s : {Taux(total("tirs_proches_apres_un_tacle"), proches)} ; "
                + $"conduites arrêtées (R155) dans ces 3 s : {total("conduites_arretees_avant_le_tir")} ; au moins un défenseur de champ dans le triangle tireur-poteaux : {Taux(total("tirs_proches_triangle_occupe"), proches)} ({Moyenne(total("defenseurs_dans_le_triangle"), proches)} par tir).",
            $"  (b) La ligne. Entrées du porteur dans la zone de danger balle au pied : {ParMatch(entrees)} par match ; écart moyen u_P − u de la ligne à l'entrée : {Moyenne(total("ecarts_a_l_entree_cm"), entrees, 100.0)} m (positif : la ligne est entre lui et le but) ; "
                + $"il a déjà passé toute la ligne : {Taux(total("entrees_ligne_passee"), entrees)}. Porteur libre (personne à 4 m) : {Taux(total("pas_porteur_libre"), pasLigne)} des pas ; "
                + $"pas où R151 {(allume ? "baisse" : "baisserait")} la ligne : {Taux(total("pas_ligne_baisse"), pasLigne)} ; bascules libre / pressé d'un même porteur : {ParMatch(total("bascules_libre_presse"))} par match ; "
                + $"porteurs qui passent toute la ligne balle au pied hors zone : {ParMatch(total("porteurs_passant_la_ligne"))} par match.",
            $"  (c) La zone, par équipe-pas en zone ({pasZone}) : menaces vues {Moyenne(total("menaces_vues"), pasZone)}, prises {Moyenne(total("menaces_prises"), pasZone)}, sans preneur {Moyenne(total("menaces_sans_preneur"), pasZone)} ; "
                + $"changements de preneur d'une même menace d'un pas au suivant : {ParMatch(total("changements_de_preneur"))} par match ; pas où le désigné n'a pas de couvreur : {Taux(total("pas_sans_couvreur"), total("pas_en_zone_avec_un_designe"))}.",
            $"  (d) Engagements : pas en motif « engagement » : {ParMatch(total("pas_en_engagement"))} par match ; tacles en zone : {ParMatch(total("tacles_en_zone"))} par match, gagnés {Taux(total("tacles_gagnes_en_zone"), total("tacles_en_zone"))} ; "
                + $"hors zone : {ParMatch(total("tacles_hors_zone"))} par match, gagnés {Taux(total("tacles_gagnes_hors_zone"), total("tacles_hors_zone"))}.",
            $"  (e) Corps qui bloquent (R155) : conduites arrêtées : {ParMatch(total("conduites_arretees"))} par match ; pas où un porteur sans conduite est retenu : {ParMatch(total("pas_retenus_sans_conduite"))} par match ; à la décision suivante : {apres}.",
            $"  (g) Gardien : |v| moyen de sa cible au pas du tir : {Moyenne(total("v_cible_du_gardien_cm"), total("tirs_avec_cible_du_gardien"), 100.0)} m ; cible hors de ses poteaux : {Taux(total("cibles_du_gardien_hors_poteaux"), total("tirs_avec_cible_du_gardien"))}.",
        };
    }

    /// <summary>Les métriques par match du détail et de la dispersion (le même ensemble dans le rapport et dans le fichier tableur).</summary>
    public static IReadOnlyList<(string Nom, List<double> Valeurs)> SeriesParMatch(IReadOnlyList<MatchDifferencie> matchs)
    {
        var ms = matchs.Select(m => m.Mesures).ToList();
        List<double> De(Func<MatchDifferencie, double?> f) => matchs.Select(f).Where(x => x != null).Select(x => x!.Value).ToList();
        double Pps(MesuresDeJeuDUnMatch m) => m.PasParSeconde;
        return new (string, List<double>)[]
        {
            ("buts de A", De(m => m.Buts('A'))),
            ("buts de B", De(m => m.Buts('B'))),
            ("tirs de A", De(m => m.Mesures.Compte("tirs.A"))),
            ("tirs de B", De(m => m.Mesures.Compte("tirs.B"))),
            ("passes de A", De(m => m.Mesures.Compte("passes.A"))),
            ("passes de B", De(m => m.Mesures.Compte("passes.B"))),
            ("part de possession de A (%)", De(m => PartDePossession(m.Mesures) is double p ? 100 * p : null)),
            ("durée médiane d'une possession (s)", De(m => Statistiques.Mediane(m.Mesures.Possessions.Select(p => p.DureePas / Pps(m.Mesures)).ToList()))),
            ("passes par possession (moyenne du match)", De(m => Statistiques.Moyenne(m.Mesures.Possessions.Select(p => (double)p.Passes).ToList()))),
            ("part des décisions à 7 pas ou moins (%)", De(m => m.Mesures.Decisions == 0 ? null : 100.0 * m.Mesures.DecisionsAPasLe7 / m.Mesures.Decisions)),
            ("part des tirs décidés dans les 0,7 s (%)", De(m => m.Mesures.TirsDecides == 0 ? null : 100.0 * m.Mesures.TirsDansLes7Pas / m.Mesures.TirsDecides)),
            ("pression nulle à la réception (%)", De(m => m.Mesures.Receptions.Count == 0 ? null : 100.0 * m.Mesures.Receptions.Count(r => r.Pression <= 0.0) / m.Mesures.Receptions.Count)),
            ("adversaire à moins de 2 m à la réception (%)", De(m =>
            {
                var d = m.Mesures.Receptions.Where(r => r.AdversaireProcheM != null).ToList();
                return d.Count == 0 ? null : 100.0 * d.Count(r => r.AdversaireProcheM < 2.0) / d.Count;
            })),
            ("passes vers l'avant (%)", De(m => m.Mesures.Passes.Count == 0 ? null : 100.0 * m.Mesures.Compte("passes_avant") / m.Mesures.Passes.Count)),
            ("changements d'aile", De(m => m.Mesures.Compte("changements_d_aile"))),
            ("fautes", De(m => m.Mesures.Compte("fautes"))),
            ("duels aériens", De(m => m.Mesures.Compte("duels_aeriens"))),
            ("allers-retours de désignation", De(m => m.Mesures.Compte("designation.allers_retours"))),
            ("cadreurs dépassés (% des pas en cadrage)", De(m => m.Mesures.Compte("designation.pas_en_cadrage") == 0 ? null
                : 100.0 * m.Mesures.Compte("designation.cadreurs_depasses") / m.Mesures.Compte("designation.pas_en_cadrage"))),
        };
    }

    /// <summary>Le détail par match (tableur, séparateur « ; », nombres à virgule) : une ligne par match, une colonne par métrique.</summary>
    public static string DetailParMatch(IReadOnlyList<MatchDifferencie> matchs)
    {
        var series = SeriesParMatch(matchs);
        var sb = new StringBuilder();
        // Une métrique sans valeur dans un match (rien à diviser) laisse sa case vide : on recalcule par match, pas par la liste filtrée.
        var colonnes = new List<(string Nom, Func<MatchDifferencie, string> Valeur)>();
        for (int k = 0; k < series.Count; k++)
        {
            string nom = series[k].Nom;
            int kk = k;
            colonnes.Add((nom, m => V(SeriesParMatch(new[] { m })[kk].Valeurs.Cast<double?>().FirstOrDefault(), "0.##")));
        }
        sb.Append("graine;empreinte;").AppendLine(string.Join(";", colonnes.Select(c => c.Nom)));
        foreach (MatchDifferencie m in matchs)
            sb.Append(m.Mesures.Graine.ToString(Inv)).Append(';').Append(m.Empreinte).Append(';')
              .AppendLine(string.Join(";", colonnes.Select(c => { string v = c.Valeur(m); return v == "sans objet" ? "" : v; })));
        return sb.ToString();
    }
}

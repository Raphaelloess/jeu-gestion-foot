using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Lot;

/// <summary>
/// Une décision du porteur, telle que l'outil de mesure la lit (notes du porteur) : le moteur la fournit à part du journal,
/// sans rien y changer. « Equipe » vaut 'A' ou 'B'. « Possession » : les pas écoulés depuis l'obtention du ballon.
/// « PDuTir » : l'estimation p du porteur pour l'option « tir », s'il l'a évaluée (rien sinon).
/// </summary>
public sealed record DecisionLue(long Pas, char Equipe, int Numero, double Pression, double? AdversaireProche,
    long Possession, string Cas, string? Choix, double? PDuTir);

/// <summary>Une possession : de l'obtention du ballon par une équipe à sa perte (ou au ballon mort, ou à la fin de période).</summary>
public sealed record PossessionMesuree(char Equipe, long DureePas, int Passes, double? PressionMoyenne, int ZoneAtteinte, string Issue, int Tirs);

/// <summary>Un tir, avec l'estimation p du porteur quand elle est connue. L'angle est celui sous lequel il voit les deux poteaux.</summary>
public sealed record TirMesure(char Equipe, double DistanceM, double AngleDegres, bool Cadre, bool But, double? P);

/// <summary>Une passe : sa longueur, son gain vers le but adverse (négatif : vers l'arrière) et son déplacement latéral, en mètres.</summary>
public sealed record PasseMesuree(char Equipe, double LongueurM, double GainM, double LateralM);

/// <summary>Ce qu'un match donne au tableau de bord du chantier 0. Des constats : aucun n'est une cible.</summary>
public sealed class MesuresDeJeuDUnMatch
{
    public required long Graine { get; init; }
    public required int PasParSeconde { get; init; }
    public required IReadOnlyList<PossessionMesuree> Possessions { get; init; }
    public required IReadOnlyList<TirMesure> Tirs { get; init; }
    public required IReadOnlyList<PasseMesuree> Passes { get; init; }

    /// <summary>Les décisions du porteur en tout (cas « jeu » seulement), et celles prises dans les 0,7 premières secondes de possession.</summary>
    public required long Decisions { get; init; }
    public required long DecisionsAPasLe7 { get; init; }

    /// <summary>Les décisions qui ont choisi le tir, et parmi elles celles prises dans les 0,7 premières secondes de possession.</summary>
    public required long TirsDecides { get; init; }
    public required long TirsDansLes7Pas { get; init; }

    /// <summary>Pour chaque première décision après une obtention du ballon : la pression, et la distance de l'adversaire le plus proche (rien s'il n'y en a pas).</summary>
    public required IReadOnlyList<(double Pression, double? AdversaireProcheM)> Receptions { get; init; }

    /// <summary>Compteurs nommés (fautes par issue, duels, têtes, buts, tirs, passes par équipe) : voir MesuresDeJeu.</summary>
    public required IReadOnlyDictionary<string, long> Comptes { get; init; }

    /// <summary>Des tirs dont l'estimation p du porteur manque (tir sans décision notée : coup franc, penalty, situation).</summary>
    public long Compte(string nom) => Comptes.TryGetValue(nom, out long v) ? v : 0;
}

/// <summary>
/// Le calcul du chantier 0 de l'audit du moteur (2026-12-20) : mesures par possession, par première touche, par tir et par passe,
/// lues dans le journal d'un match et dans ses décisions notées. Il ne décide de rien et ne cible aucun chiffre : il compte des
/// comportements (voir specs/modele-de-donnees.md, section 12). Il vit dans Lot et non dans Mesures : Mesures est surveillé par les tests « Interdits »
/// (déterminisme du match), et ces mesures de lecture ne touchent à aucun match.
/// </summary>
public static class MesuresDeJeu
{
    /// <summary>
    /// Les conventions de lecture ci-dessous sont celles de l'audit (parties 3 et 7), pas des réglages du jeu : elles disent comment on range
    /// ce que le moteur a fait, et ne changent aucun comportement.
    /// </summary>
    public const double SeuilDeDirectionM = 3.0;      // une passe est « vers l'avant » au-delà de 3 m de gain, « vers l'arrière » en deçà de -3 m
    public const double ChangementDAileM = 25.0;      // un déplacement latéral de 25 m ou plus
    public const double PasseLongueM = 30.0;          // « passes de 30 m et plus » (partie 7)
    public const long PremiersPas = 7;                // « dans les 0,7 premières secondes » : 7 pas à 10 pas par seconde
    public const double DemiLargeurDuButM = 3.66;     // la géométrie d'un but de football (7,32 m)

    internal sealed record Evt(long Pas, int Ordre, Evenement E);

    /// <summary>
    /// Lit le journal ligne par ligne et ne garde que le nécessaire (les événements, et la position du ballon à chaque trame) :
    /// un match entier de trames ne tient pas en mémoire à plusieurs en même temps. « Terminer » donne les mesures, une fois les
    /// décisions du match connues (elles arrivent pendant que le journal se joue).
    /// </summary>
    public sealed class Collecteur
    {
        internal Entete? Entete;

        /// <summary>L'empreinte de la ligne de fin du journal, quand elle a été lue.</summary>
        public string? Empreinte { get; private set; }
        internal readonly List<Evt> Evenements = new();
        internal readonly List<(long Pas, double X)> Trames = new();
        private int _ordre;

        public void Lire(LigneDuJournal ligne)
        {
            switch (ligne)
            {
                case Entete e: Entete = e; break;
                case Trame t: Trames.Add((t.Pas, t.Ballon.Position.X / 100.0)); break;
                case Evenement ev: Evenements.Add(new Evt(ev.Pas, _ordre++, ev)); break;
                case Fin f: Empreinte = f.Empreinte; break;
            }
        }

        public MesuresDeJeuDUnMatch Terminer(IReadOnlyList<DecisionLue> decisions, IReadOnlyDictionary<string, long>? supplementaires = null) =>
            Calculer(this, decisions, supplementaires);
    }

    /// <summary>
    /// « supplementaires » : des compteurs que le moteur tient hors du journal (désignation du défenseur : allers-retours, cadreurs
    /// dépassés), ajoutés tels quels aux compteurs nommés du match.
    /// </summary>
    public static MesuresDeJeuDUnMatch Calculer(IEnumerable<LigneDuJournal> journal, IReadOnlyList<DecisionLue> decisions,
        IReadOnlyDictionary<string, long>? supplementaires = null)
    {
        var collecteur = new Collecteur();
        foreach (LigneDuJournal ligne in journal) collecteur.Lire(ligne);
        return collecteur.Terminer(decisions, supplementaires);
    }

    private static MesuresDeJeuDUnMatch Calculer(Collecteur collecteur, IReadOnlyList<DecisionLue> decisions, IReadOnlyDictionary<string, long>? supplementaires)
    {
        Entete? entete = collecteur.Entete;
        List<Evt> evenements = collecteur.Evenements;
        List<(long Pas, double X)> trames = collecteur.Trames;
        if (entete == null) throw new JournalIllisible("Journal illisible : il n'a pas d'en-tête, on ne peut pas le mesurer.");
        evenements.Sort((a, b) => a.Pas != b.Pas ? a.Pas.CompareTo(b.Pas) : a.Ordre.CompareTo(b.Ordre));
        double demiLongueur = entete.Terrain.LongueurCm / 200.0;

        // Le sens d'attaque de chaque équipe, période par période (+1 : vers les x positifs).
        var periodes = new List<(long Pas, int SensA, int SensB)>();
        foreach (Evt v in evenements)
            if (v.E.Genre == "debut_de_periode" && v.E.ChampPropre("sens") is { Sorte: SorteDeValeur.Objet } s
                && s.Chercher("A") is { } a && s.Chercher("B") is { } b)
                periodes.Add((v.Pas, (int)a.EnEntier(), (int)b.EnEntier()));
        // Sans « debut_de_periode » lisible, on suppose A vers +x et B vers -x (le sens de la première période du moteur).
        if (periodes.Count == 0) periodes.Add((0, 1, -1));
        int Sens(char equipe, long pas)
        {
            (long Pas, int SensA, int SensB) courante = periodes[0];
            foreach (var p in periodes) if (p.Pas <= pas) courante = p;
            return equipe == 'A' ? courante.SensA : courante.SensB;
        }

        var comptes = new Dictionary<string, long>();
        void Plus(string nom, long n = 1) => comptes[nom] = comptes.GetValueOrDefault(nom) + n;
        static char Lettre(string? e) => e == Evenement.EquipeA ? 'A' : e == Evenement.EquipeB ? 'B' : '-';
        static PointCm? Point(Valeur? v) =>
            v is { Sorte: SorteDeValeur.Liste } l && l.Elements.Count == 2 && l.Elements[0].EstNombre && l.Elements[1].EstNombre
                ? Geometrie.EnCentimetres(l.Elements[0].EnReel(), l.Elements[1].EnReel())
                : null;

        // --- Les buts, pour savoir quel tir a marqué : le dernier tir de l'équipe qui précède le but (et dont la trajectoire finit à son pas).
        var buts = evenements.Where(v => v.E.Genre == "but").Select(v => (v.Pas, Equipe: v.E.ChampPropre("pour") is { Sorte: SorteDeValeur.Texte } t ? Lettre(t.EnTexte()) : Lettre(v.E.Equipe))).ToList();
        var tirsEvt = evenements.Where(v => v.E.Genre == "tir").ToList();
        var tirMarque = new HashSet<Evt>();
        foreach (var but in buts)
        {
            Evt? tir = tirsEvt.LastOrDefault(t => t.Pas <= but.Pas && Lettre(t.E.Equipe) == but.Equipe && !tirMarque.Contains(t));
            if (tir != null) tirMarque.Add(tir); else Plus("but_sans_tir");
            Plus("buts." + but.Equipe);
        }

        // --- L'estimation p du porteur, retrouvée par (équipe, numéro, pas) : la décision « tir » est écrite au pas du tir.
        var pDesTirs = new Dictionary<(char, int, long), double>();
        foreach (DecisionLue d in decisions)
            if (d.Choix == "tir" && d.PDuTir is double p) pDesTirs[(d.Equipe, d.Numero, d.Pas)] = p;

        var tirs = new List<TirMesure>();
        foreach (Evt v in tirsEvt)
        {
            char eq = Lettre(v.E.Equipe);
            if (eq == '-' || v.E.Position is not PointCm pos) continue;
            double x = pos.X / 100.0, y = pos.Y / 100.0;
            double dx = Sens(eq, v.Pas) * demiLongueur - x;
            double distance = Math.Sqrt(dx * dx + y * y);
            double ax = dx, ay1 = -DemiLargeurDuButM - y, ay2 = DemiLargeurDuButM - y;
            double cos = (ax * ax + ay1 * ay2) / (Math.Sqrt(ax * ax + ay1 * ay1) * Math.Sqrt(ax * ax + ay2 * ay2));
            double angle = Math.Acos(Math.Clamp(cos, -1.0, 1.0)) * 180.0 / Math.PI;
            bool cadre = v.E.Issue is "cadre";
            double? pEstime = v.E.Joueur is int numero && pDesTirs.TryGetValue((eq, numero, v.Pas), out double pp) ? pp : null;
            tirs.Add(new TirMesure(eq, distance, angle, cadre || tirMarque.Contains(v), tirMarque.Contains(v), pEstime));
            Plus("tirs." + eq);
            if (v.E.Issue != null) Plus("tir_issue." + v.E.Issue);
            if (pEstime == null) Plus("tirs_sans_estimation");
        }

        // --- Les passes : direction, longueur, changements d'aile.
        var passes = new List<PasseMesuree>();
        foreach (Evt v in evenements)
        {
            Evenement e = v.E;
            if (e.Genre != "passe" || e.Position is not PointCm depart) continue;
            char eq = Lettre(e.Equipe);
            PointCm? but = Point(e.ChampPropre("point_vise")) ?? Point(e.ChampPropre("arrivee"));
            if (eq == '-' || but is not PointCm cible) continue;
            double gain = Sens(eq, v.Pas) * (cible.X - depart.X) / 100.0;
            double lateral = (cible.Y - depart.Y) / 100.0;
            double longueur = Math.Sqrt(((cible.X - depart.X) / 100.0) * ((cible.X - depart.X) / 100.0) + lateral * lateral);
            passes.Add(new PasseMesuree(eq, longueur, gain, lateral));
            Plus("passes." + eq);
            Plus(gain > SeuilDeDirectionM ? "passes_avant" : gain < -SeuilDeDirectionM ? "passes_arriere" : "passes_laterales");
            if (Math.Abs(lateral) >= ChangementDAileM) Plus("changements_d_aile");
            if (longueur >= PasseLongueM) Plus("passes_longues");
            if (e.Issue != null) Plus("passe_issue." + e.Issue);
        }

        // --- Fautes, duels, têtes.
        foreach (Evt v in evenements)
        {
            Evenement e = v.E;
            char eq = Lettre(e.Equipe);
            switch (e.Genre)
            {
                case "anomalie_technique":
                    Plus("anomalies_techniques");
                    break;
                case "faute":
                    Plus("fautes");
                    Plus("faute." + (e.Issue ?? "sans_issue"));
                    if (eq != '-') Plus("fautes_par." + eq);
                    break;
                case "duel":
                    string sorte = e.ChampPropre("sorte") is { Sorte: SorteDeValeur.Texte } so ? so.EnTexte() : "";
                    string declencheur = e.ChampPropre("declencheur") is { Sorte: SorteDeValeur.Texte } de ? de.EnTexte() : "";
                    if (sorte == "aerien")
                    {
                        Plus("duels_aeriens");
                        if (eq != '-') Plus("duels_aeriens_gagnes." + eq);
                    }
                    else if (sorte == "sol")
                    {
                        Plus("duels_sol");
                        Plus("duel_sol." + declencheur + "." + (e.Issue ?? "sans_issue"));
                    }
                    break;
                case "tete":
                    Plus("tetes");
                    if (e.ChampPropre("duel") is { Sorte: SorteDeValeur.Texte } d2 && d2.EnTexte() == "non") Plus("tetes_sans_duel");
                    break;
            }
        }

        // --- Les possessions.
        var departs = evenements.Where(v => v.E.Genre == "possession" && Lettre(v.E.Equipe) != '-').ToList();
        var arrets = evenements.Where(v => v.E.Genre is "ballon_mort" or "fin_de_periode").Select(v => (v.Pas, v.E.Genre)).ToList();
        var decisionsParEquipe = new Dictionary<char, List<DecisionLue>> { ['A'] = new(), ['B'] = new() };
        foreach (DecisionLue d in decisions) if (d.Equipe is 'A' or 'B') decisionsParEquipe[d.Equipe].Add(d);
        var possessions = new List<PossessionMesuree>();
        int iTrame = 0;
        for (int k = 0; k < departs.Count; k++)
        {
            Evt debut = departs[k];
            char eq = Lettre(debut.E.Equipe);
            long finPossession = k + 1 < departs.Count ? departs[k + 1].Pas : trames.Count > 0 ? trames[^1].Pas : debut.Pas;
            string? arret = null;
            foreach (var a in arrets)
                if (a.Pas > debut.Pas && a.Pas <= finPossession) { finPossession = a.Pas; arret = a.Genre; break; }

            int nbPasses = 0, nbTirs = 0; bool but = false;
            foreach (Evt v in evenements)
            {
                if (v.Pas < debut.Pas) continue;
                if (v.Pas > finPossession) break;
                if (Lettre(v.E.Equipe) != eq) continue;
                if (v.E.Genre == "passe") nbPasses++;
                else if (v.E.Genre == "tir") nbTirs++;
                else if (v.E.Genre == "but") but = true;
            }
            // Seules les décisions de jeu comptent pour la pression : à une remise (coup d'envoi, six mètres), il n'y a pas de pression à mesurer.
            var siennes = decisionsParEquipe[eq].Where(d => d.Cas == "jeu" && d.Pas >= debut.Pas && d.Pas <= finPossession).ToList();
            double? pression = siennes.Count == 0 ? null : siennes.Average(d => d.Pression);

            // La zone atteinte : le quart de terrain le plus avancé où le ballon est passé pendant la possession (1 : son quart, 4 : le dernier).
            while (iTrame < trames.Count && trames[iTrame].Pas < debut.Pas) iTrame++;
            double plusAvance = double.NegativeInfinity;
            for (int j = iTrame; j < trames.Count && trames[j].Pas <= finPossession; j++)
                plusAvance = Math.Max(plusAvance, Sens(eq, trames[j].Pas) * trames[j].X);
            int zone = double.IsNegativeInfinity(plusAvance) ? 1 : (int)Math.Clamp(Math.Floor((plusAvance + demiLongueur) / (demiLongueur / 2.0)) + 1, 1, 4);

            string suivante = k + 1 < departs.Count ? departs[k + 1].E.Issue ?? "" : "";
            string issue = but ? "but" : nbTirs > 0 ? "tir"
                : arret == "ballon_mort" ? "sortie"
                : arret == "fin_de_periode" ? "fin_de_periode"
                : suivante == "interception" ? "passe_coupee"
                : suivante == "tacle" ? "tacle"
                : suivante == "ballon_libre" ? "ballon_libre"
                : suivante == "" ? "fin_de_match" : "autre";
            possessions.Add(new PossessionMesuree(eq, finPossession - debut.Pas, nbPasses, pression, zone, issue, nbTirs));
            Plus("pas_de_possession." + eq, finPossession - debut.Pas);
        }

        // --- Première touche : décisions dans les 0,7 s, tirs dans les 0,7 s, pression à la première décision de chaque obtention.
        long nbDecisions = 0, aPas7 = 0, tirsDecides = 0, tirsA7 = 0;
        var receptions = new List<(double, double?)>();
        DecisionLue? precedente = null;
        foreach (DecisionLue d in decisions)
        {
            bool premiere = precedente == null || precedente.Equipe != d.Equipe || precedente.Numero != d.Numero || d.Possession <= precedente.Possession;
            precedente = d;
            if (d.Cas != "jeu") continue;
            nbDecisions++;
            if (d.Possession <= PremiersPas) aPas7++;
            if (d.Choix == "tir") { tirsDecides++; if (d.Possession <= PremiersPas) tirsA7++; }
            if (premiere) receptions.Add((d.Pression, d.AdversaireProche));
        }

        if (supplementaires != null)
            foreach (var c in supplementaires) Plus(c.Key, c.Value);

        return new MesuresDeJeuDUnMatch
        {
            Graine = entete.Graine,
            PasParSeconde = entete.PasParSeconde,
            Possessions = possessions,
            Tirs = tirs,
            Passes = passes,
            Decisions = nbDecisions,
            DecisionsAPasLe7 = aPas7,
            TirsDecides = tirsDecides,
            TirsDansLes7Pas = tirsA7,
            Receptions = receptions,
            Comptes = comptes,
        };
    }
}

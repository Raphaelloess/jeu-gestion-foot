using System.Diagnostics;
using Jeu.Match.Agents;
using Jeu.Match.Contrat;

namespace Jeu.Commande.Balayage;

/// <summary>Une configuration à jouer : les lots allumés et, éventuellement, des réglages changés (nom, valeur).</summary>
public sealed record Configuration(string Nom, IReadOnlyList<string> Lots, IReadOnlyDictionary<string, double>? Reglages = null)
{
    public static Configuration De(IEnumerable<string> lots) { var l = lots.ToArray(); return new Configuration(Interrupteurs.Nom(l), l); }
}

/// <summary>Ce qu'un match a donné : des comptes tirés du journal (jamais jugés ici), la durée, et l'erreur s'il y en a une.</summary>
public sealed class Resultat
{
    public string Configuration { get; init; } = "";
    public long Graine { get; init; }
    public string Empreinte { get; init; } = "";
    public double Secondes { get; init; }
    public string? Erreur { get; init; }
    public bool AuBout { get; init; }
    public long Pas { get; init; }
    public SortedDictionary<string, long> Comptes { get; init; } = new(StringComparer.Ordinal);

    public long Compte(string cle) => Comptes.TryGetValue(cle, out long v) ? v : 0;
}

/// <summary>Joue un match du moteur à agents dans une configuration, sans rien écrire sur disque, et en tire les comptes du journal.</summary>
public static class Partie
{
    /// <summary>Les comptes par équipe (suffixe _A et _B) et au total (sans suffixe) lus dans les événements du journal.</summary>
    /// <summary>Vrai si l'événement a lieu dans l'une des deux surfaces de réparation (16,5 m × 40,32 m).</summary>
    private static bool DansUneSurface(Evenement e) =>
        e.Position is { } p && Math.Abs(p.X / 100.0) > 52.5 - 16.5 && Math.Abs(p.Y / 100.0) < 20.16;

    public static void Compter(Evenement e, SortedDictionary<string, long> c)
    {
        void Plus(string cle)
        {
            c[cle] = c.GetValueOrDefault(cle) + 1;
            if (e.Equipe is "A" or "B") { string k = cle + "_" + e.Equipe; c[k] = c.GetValueOrDefault(k) + 1; }
        }
        string issue = e.Issue ?? "";
        // Lot 21 (mesure du jeu sur les ailes) : les actions de ballon rangées à leur place de DÉPART, comme la fiche statistiques 09
        // (Wyscout) : dans le tiers offensif de l'équipe, puis au milieu de terrain, par couloir (aile à plus de 20,2 m de l'axe,
        // couloir intérieur de 68/6 m à 20,2 m, axe). Le sens de chaque équipe vient du début de la période.
        if (e.Genre is "passe" or "centre" or "tir" or "tete" or "degagement" or "duel" or "remise_en_jeu" && e.Position is { } lieu
            && e.Equipe is "A" or "B" && c.TryGetValue("_sens_" + e.Equipe, out long sensDuLieu))
        {
            double lx = lieu.X / 100.0 * sensDuLieu, ly = Math.Abs(lieu.Y / 100.0);
            string couloir = ly > 20.2 ? "aile" : ly > 68.0 / 6.0 ? "couloir" : "axe";
            if (lx > 17.5) Plus("actions_off_" + couloir);
            else if (lx >= -17.5) Plus("actions_mil_" + couloir);
        }
        string Texte(string champ) => e.ChampPropre(champ) is { Sorte: Jeu.Noyau.SorteDeValeur.Texte } v ? v.EnTexte() : "";
        switch (e.Genre)
        {
            case "tir":
                Plus("tirs");
                if (e.Position is { } pt)
                {
                    // Distance au but le plus proche (le tireur attaque celui qu'il vise), en tranches réelles : < 11 m, 11 à 18, 18 à 25, 25 et plus.
                    double dx = 52.5 - Math.Abs(pt.X / 100.0), dy = pt.Y / 100.0, dist = Math.Sqrt(dx * dx + dy * dy);
                    int b = dist < 11 ? 1 : dist < 18 ? 2 : dist < 25 ? 3 : 4;
                    Plus("tirs_d" + b);
                    if (issue == "cadre") { Plus("cadres_d" + b); c["_d_" + e.Equipe] = b; }
                }
                // Placement des tirs cadrés dans le but : colonne (centre |y| < 1,22 m, côté sinon) × hauteur (bas < 0,8 m, milieu < 1,6 m, haut) ; but compté par le dernier tir cadré de l'équipe.
                if (issue == "cadre" && e.ChampPropre("franchit") is { Sorte: Jeu.Noyau.SorteDeValeur.Liste } fr && fr.Elements.Count == 2)
                {
                    double fy = Math.Abs(fr.Elements[0].EnReel()), fh = fr.Elements[1].EnReel();
                    string zone = (fy < 1.22 ? "c" : "s") + (fh < 0.8 ? "b" : fh < 1.6 ? "m" : "h");
                    Plus("pl_" + zone);
                    c["_pl_" + e.Equipe] = (zone[0] == 'c' ? 0 : 3) + (zone[1] == 'b' ? 0 : zone[1] == 'm' ? 1 : 2) + 1;
                }
                if (DansUneSurface(e)) Plus("tirs_surface");
                if (issue == "cadre") Plus("tirs_cadres");
                else if (issue == "contre") Plus("tirs_contres");
                else if (issue == "non_cadre") Plus("tirs_non_cadres");
                break;
            case "but": Plus("buts"); if (c.TryGetValue("_d_" + e.Equipe, out long bd)) Plus("buts_d" + bd); if (c.TryGetValue("_pl_" + e.Equipe, out long bp)) Plus("plb_" + new[] { "cb", "cm", "ch", "sb", "sm", "sh" }[bp - 1]); break;
            // Lot 23 (mesure des sorties de la défense) : les arrêts captés et les arrêts repoussés, à part.
            case "arret": Plus("arrets"); Plus(issue == "repousse" ? "arrets_repousses" : "arrets_captes"); { string tireur = e.Equipe == "A" ? "B" : "A"; if (c.TryGetValue("_d_" + tireur, out long ba)) c["arrets_d" + ba] = c.GetValueOrDefault("arrets_d" + ba) + 1; } break;
            case "faute": Plus("fautes"); if (DansUneSurface(e)) Plus("fautes_surface"); break;
            case "carton": Plus(issue == "rouge" ? "rouges" : "jaunes"); break;
            case "hors_jeu": Plus("hors_jeu"); break;
            case "passe":
                Plus("passes");
                if (issue == "recue") Plus("passes_recues");
                if (e.ChampPropre("arrivee") is { Sorte: Jeu.Noyau.SorteDeValeur.Liste } a && a.Elements.Count == 2)
                {
                    // Où arrivent les passes : couloir central (|y| ≤ 68/6 m) ou ailes ; et, parmi elles, celles qui arrivent dans un dernier tiers (|x| > 17,5 m).
                    double ax = a.Elements[0].EnReel(), ay = a.Elements[1].EnReel();
                    bool aile = Math.Abs(ay) > 68.0 / 6.0, tiers = Math.Abs(ax) > 17.5;
                    Plus(aile ? "passes_ailes" : "passes_axe");
                    // Passes qui entrent dans une surface (départ dehors, arrivée dedans) : tentées et reçues ; réel Wyscout hors centres : 12,4 tentées, 7,0 réussies (56 %).
                    if (e.Position is { } depart && !DansUneSurface(e) && Math.Abs(ax) > 52.5 - 16.5 && Math.Abs(ay) < 20.16 && Texte("sorte") != "centre")
                    { Plus("passes_entrant_surface"); if (issue == "recue") Plus("passes_entrant_surface_recues"); }
                    if (tiers) Plus(aile ? "passes_t3_ailes" : "passes_t3_axe");
                    // Lot 21 (mesure du jeu sur les ailes) : les passes qui arrivent dans le tiers OFFENSIF de l'équipe qui passe (les 35 derniers
                    // mètres vers le but qu'elle attaque : le « dernier tiers » de la fiche statistiques 09), par couloir d'arrivée : aile (à plus
                    // de 20,2 m de l'axe), couloir intérieur (de 68/6 m à 20,2 m), axe. Le sens de chaque équipe vient du début de la période.
                    if (e.Equipe is "A" or "B" && c.TryGetValue("_sens_" + e.Equipe, out long sensDeLEquipe) && ax * sensDeLEquipe > 17.5)
                        Plus(Math.Abs(ay) > 20.2 ? "passes_t3off_aile" : aile ? "passes_t3off_couloir" : "passes_t3off_axe");
                    // Les « centres au sens large » de Wyscout (tout ballon donné de l'aile vers la surface) : en plus des centres du moteur
                    // (option « centre »), les passes lobées parties de l'aile du tiers offensif et arrivées dans la surface.
                    if (e.Position is { } d2 && e.Equipe is "A" or "B" && c.TryGetValue("_sens_" + e.Equipe, out long sens2) && Texte("trajectoire") == "lobee"
                        && d2.X / 100.0 * sens2 > 17.5 && Math.Abs(d2.Y / 100.0) > 20.2 && ax * sens2 > 52.5 - 16.5 && Math.Abs(ay) < 20.16)
                        Plus("passes_lobees_aile_vers_surface");
                }
                break;
            case "debut_de_periode":
                // Le sens de chaque équipe pour la période (1 : elle attaque vers les x positifs), gardé pour les comptes par tiers offensif.
                if (e.ChampPropre("sens") is { Sorte: Jeu.Noyau.SorteDeValeur.Objet } lesSens)
                    foreach (Jeu.Noyau.Champ champ in lesSens.Champs) c["_sens_" + champ.Nom] = champ.Valeur.EnEntier();
                break;
            case "centre":
                Plus("centres"); Plus(issue == "recue" ? "centres_recus" : issue == "contree" ? "centres_contres" : "centres_autres");
                // Lot 22 (mesure des centres de l'ailier) : les centres du jeu (ni corner, ni coup franc), ceux qui sont reçus, ceux qui sont joués à ras de terre.
                if (Texte("remise") is "non" or "")
                {
                    Plus("centres_du_jeu");
                    if (issue == "recue") Plus("centres_du_jeu_recus");
                    if (Texte("trajectoire") == "sol") Plus("centres_du_jeu_au_sol");
                }
                break;
            // Lot 28 (mesure de la pression de construction) : les réceptions contrôlées ou ratées, et celles qu'un adversaire presse (pression R35 non nulle).
            case "controle":
                if (Texte("nature") == "reception")
                {
                    Plus("receptions");
                    if (e.ChampPropre("pression") is { } pression && pression.EnReel() > 0.0) Plus("receptions_sous_pression");
                }
                break;
            case "degagement": Plus("degagements"); break;
            case "tete": Plus("tetes"); break;
            case "conduite": Plus("conduites"); break;
            case "duel":
                if (Texte("sorte") == "aerien") Plus("duels_aeriens"); else Plus("duels_sol");
                // Lot 25 : les tacles tentés (duel au sol né d'un tacle, tacle en retard sifflé compris, comme le bloc « Fautes, duels et tacles ») et gagnés.
                if (Texte("declencheur") is "tacle" or "tacle_et_dribble") { Plus("tacles"); if (issue == "ballon_gagne") Plus("tacles_gagnes"); }
                if (Texte("declencheur") == "dribble") { Plus("dribbles"); if (DansUneSurface(e)) { Plus("dribbles_surface"); if (issue == "faute") Plus("dribbles_surface_faute"); } if (issue == "faute") Plus("dribbles_faute"); }
                break;
            case "ballon_mort":
                if (issue == "sortie_de_but") Plus("sorties_de_but");
                else if (issue == "touche") Plus("touches");
                break;
            case "remise_en_jeu":
                string sorte = issue == "jouee" || issue == "" ? "" : issue;
                string s = Texte("sorte");
                if (s == "penalty") Plus("penaltys");
                else if (s == "corner") Plus("corners");
                else if (s == "coup_franc") Plus("coups_francs");
                else if (s == "six_metres") Plus("six_metres");
                break;
        }
    }

    public static Resultat Jouer(PreparationDuMatch preparation, Configuration configuration, long graine, bool profil = false)
    {
        var chrono = Stopwatch.StartNew();
        var comptes = new SortedDictionary<string, long>(StringComparer.Ordinal);
        string empreinte = "";
        long pas = 0;
        bool fini = false;
        try
        {
            IMoteurDeMatch moteur = profil
                ? new MoteurAgents(Moteurs.ReglagesTactiquesNonLus) { ChronometreDeLaPossession = () => Stopwatch.GetTimestamp() * 1_000_000 / Stopwatch.Frequency }
                : Moteurs.Trouver(MoteurAgents.NomDuMoteur, "balayage", "./simu balayage");
            if (moteur is MoteurAgents agents) Interrupteurs.Appliquer(agents, configuration.Lots);
            ReglagesDuMoteur reglages = preparation.Reglages;
            if (configuration.Reglages is { Count: > 0 })
            {
                var paires = reglages.ParNom.Select(p => configuration.Reglages.TryGetValue(p.Key, out double v) ? new KeyValuePair<string, double>(p.Key, v) : p).ToList();
                foreach (string nom in configuration.Reglages.Keys)
                    if (!paires.Any(p => p.Key == nom)) throw new ErreurDeCommande($"Réglage inconnu : « {nom} ».");
                reglages = new ReglagesDuMoteur(paires);
            }
            var entree = new EntreeDuMatch(graine, preparation.Equipes, preparation.Conditions, reglages, Array.Empty<Jeu.Noyau.Valeur>(), new OptionsDuMatch(false));
            foreach (LigneEcrite ligne in JournalDuMatch.Jouer(moteur, entree))
            {
                if (ligne.Ligne is Evenement e) Compter(e, comptes);
                else if (ligne.Ligne is Fin f) { empreinte = f.Empreinte; pas = f.Pas; fini = true; }
            }
            if (profil && moteur is MoteurAgents { CompteursDeLaValeurDeLaPossession: { } cp })
                for (int i = 0; i < Jeu.Match.Agents.Decision.CompteursDeLaValeurDeLaPossession.NomsDesTemps.Length; i++)
                    comptes["temps_" + Jeu.Match.Agents.Decision.CompteursDeLaValeurDeLaPossession.NomsDesTemps[i] + "_ms"] = cp.Temps[i] / 1000;
            return Fabriquer(null);
        }
        catch (Exception e)
        {
            return Fabriquer(e.GetType().Name + " : " + e.Message.Split('\n')[0]);
        }

        Resultat Fabriquer(string? erreur) => new()
        {
            Configuration = configuration.Nom, Graine = graine, Empreinte = empreinte, Secondes = Math.Round(chrono.Elapsed.TotalSeconds, 2),
            Erreur = erreur, AuBout = fini, Pas = pas, Comptes = comptes,
        };
    }
}

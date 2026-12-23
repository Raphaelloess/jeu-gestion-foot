using System.Globalization;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Commande.Balayage;

/// <summary>Un cas à rejouer : un événement du journal d'un match, avec de quoi le retrouver (configuration, graine, pas).</summary>
public sealed record UnCas(string Type, string Configuration, long Graine, long Pas, string Equipe, int Joueur, string Issue, string Detail)
{
    /// <summary>Le pas du temps de match en minutes de terrain (un pas dure un dixième de seconde).</summary>
    public double Minute => Pas / 600.0;

    public string Ligne() => string.Join("\t", Type, Configuration, Graine.ToString(CultureInfo.InvariantCulture), Pas.ToString(CultureInfo.InvariantCulture), Equipe, Joueur.ToString(CultureInfo.InvariantCulture), Issue, Detail);

    public static UnCas Lire(string ligne)
    {
        string[] p = ligne.Split('\t');
        return new UnCas(p[0], p[1], long.Parse(p[2], CultureInfo.InvariantCulture), long.Parse(p[3], CultureInfo.InvariantCulture), p[4], int.Parse(p[5], CultureInfo.InvariantCulture), p[6], p.Length > 7 ? p[7] : "");
    }
}

/// <summary>
/// L'extraction des cas d'un journal (outil « choisir les cas » de la demande de Raphaël du 2026-12-23). Un type de cas = une
/// définition écrite ici, en une ligne, lue dans le journal ; aucune règle du moteur n'est touchée. Les définitions sont celles
/// de la fiche d'arrêt : chaque ligne de la fiche renvoie à un ou plusieurs types.
/// </summary>
public static class ExtractionDesCas
{
    /// <summary>Les types connus et ce que chacun désigne (affiché par « ./simu cas --liste »).</summary>
    public static readonly IReadOnlyList<(string Type, string Definition)> Types = new[]
    {
        ("tir_cadre", "un tir dont l'issue est « cadré » (arrêté ou but)"),
        ("tir_non_cadre", "un tir hors du cadre"),
        ("tir_contre", "un tir contré par un défenseur"),
        ("but", "un but"),
        ("arret", "un arrêt du gardien (capté ou repoussé)"),
        ("tir_presse", "un tir pris avec un adversaire à moins de 2 m du tireur (positions du pas du tir)"),
        ("tir_libre", "un tir pris sans adversaire à moins de 4 m du tireur"),
        ("attaque_surface", "un tir pris de l'intérieur de la surface de réparation adverse (16,5 m × 40,32 m)"),
        ("penalty", "un penalty tiré"),
        ("corner", "un corner joué"),
        ("coup_franc", "un coup franc joué"),
        ("faute", "une faute sifflée"),
        ("jaune", "un carton jaune"),
        ("rouge", "un carton rouge"),
        ("centre", "un centre"),
        ("tete", "une tête (remise ou dégagement)"),
        ("duel_aerien", "un duel aérien"),
        ("dribble", "un duel au sol déclenché par un dribble"),
        ("long_ballon", "une passe lobée de plus de 30 m"),
        ("degagement", "un dégagement"),
        ("hors_jeu", "un hors-jeu sifflé"),
    };

    public static IEnumerable<UnCas> Extraire(IEnumerable<LigneDuJournal> journal, string configuration, long graine, double longueurDuTerrainM = 105.0, double largeurDuTerrainM = 68.0)
    {
        Trame? derniere = null;
        var cas = new List<UnCas>();
        double demiLongueur = longueurDuTerrainM / 2.0;
        foreach (LigneDuJournal ligne in journal)
        {
            if (ligne is Trame t) { derniere = t; continue; }
            if (ligne is not Evenement e) continue;
            string eq = e.Equipe ?? "";
            int joueur = e.Joueur ?? 0;
            string issue = e.Issue ?? "";
            string Texte(string champ) => e.ChampPropre(champ) is { Sorte: SorteDeValeur.Texte } v ? v.EnTexte() : "";
            void Ajouter(string type, string detail = "") => cas.Add(new UnCas(type, configuration, graine, e.Pas, eq, joueur, issue, detail));
            switch (e.Genre)
            {
                case "tir":
                {
                    if (issue == "cadre") Ajouter("tir_cadre"); else if (issue == "non_cadre") Ajouter("tir_non_cadre"); else if (issue == "contre") Ajouter("tir_contre");
                    if (e.Position is { } p)
                    {
                        double x = p.X / 100.0, y = p.Y / 100.0;
                        // La surface adverse : le but attaqué est celui du sens d'attaque ; on lit la distance au but le plus proche.
                        if (Math.Abs(x) > demiLongueur - 16.5 && Math.Abs(y) < 20.16) Ajouter("attaque_surface", $"à {demiLongueur - Math.Abs(x):0.0} m de la ligne de but");
                    }
                    if (derniere != null && e.Position != null)
                    {
                        double proche = double.PositiveInfinity;
                        var adverses = eq == "A" ? derniere.JoueursB : derniere.JoueursA;
                        foreach (JoueurDeTrame j in adverses)
                        {
                            double dx = (j.Position.X - e.Position.Value.X) / 100.0, dy = (j.Position.Y - e.Position.Value.Y) / 100.0;
                            proche = Math.Min(proche, Math.Sqrt(dx * dx + dy * dy));
                        }
                        string detail = $"adversaire le plus proche à {proche:0.0} m";
                        if (proche < 2.0) Ajouter("tir_presse", detail); else if (proche > 4.0) Ajouter("tir_libre", detail);
                    }
                    break;
                }
                case "but": Ajouter("but"); break;
                case "arret": Ajouter("arret"); break;
                case "faute": Ajouter("faute"); break;
                case "carton": Ajouter(issue == "rouge" ? "rouge" : "jaune", Texte("motif")); break;
                case "centre": Ajouter("centre"); break;
                case "tete": Ajouter("tete", issue); break;
                case "hors_jeu": Ajouter("hors_jeu"); break;
                case "degagement": Ajouter("degagement", issue); break;
                case "duel":
                    if (Texte("sorte") == "aerien") Ajouter("duel_aerien", issue);
                    else if (Texte("declencheur") == "dribble") Ajouter("dribble", issue);
                    break;
                case "passe":
                    if (Texte("trajectoire") == "lobee" && e.ChampPropre("arrivee") is { Sorte: SorteDeValeur.Liste } a && a.Elements.Count == 2 && e.Position is { } d)
                    {
                        double ax = Valeur(a.Elements[0]), ay = Valeur(a.Elements[1]);
                        double dist = Math.Sqrt(Math.Pow(ax - d.X / 100.0, 2) + Math.Pow(ay - d.Y / 100.0, 2));
                        if (dist > 30.0) Ajouter("long_ballon", $"{dist:0} m");
                    }
                    break;
                case "remise_en_jeu":
                {
                    string sorte = Texte("sorte");
                    if (sorte == "penalty") Ajouter("penalty"); else if (sorte == "corner") Ajouter("corner"); else if (sorte == "coup_franc") Ajouter("coup_franc");
                    break;
                }
            }
        }
        return cas;
    }

    private static double Valeur(Valeur v) => v.EnReel();
}

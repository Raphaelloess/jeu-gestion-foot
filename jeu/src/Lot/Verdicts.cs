using Jeu.Donnees;
using System.Globalization;
using Jeu.Mesures;

namespace Jeu.Lot;

public enum Verdict { Vert, Rouge, NonMesure }

/// <summary>Un paquet de graines d'un test de sens : la grandeur dans chaque scénario, et si l'écart va dans le sens attendu (rien si elle est incalculable).</summary>
public sealed record DetailDePaquet(int Numero, long PremiereGraine, long DerniereGraine, double? Premier, double? Second, bool? DansLeSens)
{
    public double? Ecart => Premier == null || Second == null ? null : Second.Value - Premier.Value;
}

/// <summary>Une ligne du tableau du lot : le seuil, ce qui a été mesuré, et le verdict en toutes lettres.</summary>
public sealed record LigneDeVerdict(LigneDeSeuil Seuil, Verdict Verdict, double? Mesure, int Decimales, string Raison)
{
    /// <summary>Pour un test de sens : la grandeur dans chaque scénario sur tout le lot, puis l'écart (second moins premier).</summary>
    public double? MesurePremier { get; init; }
    public double? MesureSecond { get; init; }

    /// <summary>Pour un test de sens : le détail des paquets, dans l'ordre des graines. Vide si le test n'a pas pu être découpé.</summary>
    public IReadOnlyList<DetailDePaquet> Paquets { get; init; } = Array.Empty<DetailDePaquet>();

    /// <summary>Faux pour un test dont l'étape n'est pas encore atteinte par le moteur : il s'affiche, il ne compte pas.</summary>
    public bool CompteDansLeTotal { get; init; } = true;

    /// <summary>Vrai pour un test de sens ROUGE sur moins de 1 000 matchs : le rouge n'est pas encore établi.</summary>
    public bool ARConfirmer { get; init; }

    public int PaquetsDansLeSens => Paquets.Count(p => p.DansLeSens == true);

    public string TexteDuVerdict
    {
        get
        {
            string mot = Verdict switch
            {
                Verdict.Vert => "VERT",
                Verdict.Rouge => "ROUGE",
                _ => Raison.Length == 0 ? "NON MESURÉ" : $"NON MESURÉ ({Raison})",
            };
            if (Seuil.EstUnTestDeSens && Verdict != Verdict.NonMesure)
                mot += $" ({PaquetsDansLeSens} paquets sur {Seuil.Paquets})";
            if (ARConfirmer)
                mot += $" ; {Verdicts.TexteAConfirmer}";
            if (!CompteDansLeTotal)
                mot += $" ; hors compte avant l'étape {Seuil.Etape}";
            return mot;
        }
    }

    /// <summary>Le nombre mesuré, avec un point, quel que soit le réglage de langue de l'ordinateur.</summary>
    public string TexteDeLaMesure
    {
        get
        {
            if (!Seuil.EstUnTestDeSens) return Mesure == null ? "-" : Mesure.Value.ToString("F" + Decimales, CultureInfo.InvariantCulture);
            string Nombre(double? v) => v == null ? "-" : v.Value.ToString("F" + Decimales, CultureInfo.InvariantCulture);
            string ecart = MesurePremier == null || MesureSecond == null ? "-" : (MesureSecond.Value - MesurePremier.Value).ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);
            return $"{Seuil.Scenario} {Nombre(MesurePremier)} ; {Seuil.ScenarioSecond} {Nombre(MesureSecond)} ; écart {ecart}";
        }
    }

    /// <summary>Ce que le test attend : une fourchette, ou un sens tenu dans tous les paquets exigés.</summary>
    public string TexteDeLAttendu => Seuil.EstUnTestDeSens
        ? $"écart {Seuil.Sens}, dans {Seuil.PaquetsExiges} paquets sur {Seuil.Paquets} ({Seuil.Unite})"
        : $"de {Seuil.TexteDuMinimum} à {Seuil.TexteDuMaximum} {Seuil.Unite}";
}

/// <summary>
/// Le résumé d'un lot et sa comparaison aux seuils. Les totaux sont des nombres entiers exacts ;
/// la division ne vient qu'à la fin : le même lot donne le même nombre sur toute machine.
/// </summary>
public static class Verdicts
{
    public const string RaisonGrandeurInconnue = "grandeur inconnue du module Mesures";
    public const string RaisonScenarioNonJoue = "scénario non joué dans ce lot";
    public const string RaisonSansPositions = "le journal ne contient pas de positions";
    public const string RaisonRienADiviser = "rien à diviser : le total du bas est nul";

    /// <summary>Décision du CTO : un test de sens ne se déclare rouge qu'à ce nombre de matchs. C'est une règle de l'outil, pas un réglage du jeu.</summary>
    public const int MatchsPourDeclarerUnSensRouge = 1000;
    public const string TexteAConfirmer = "à confirmer à 1 000";

    public const string RaisonLotTropPetit = "lot trop petit pour être découpé en paquets";
    public const string RaisonSansEntete = "le journal ne dit pas le sens d'attaque ou ne nomme pas gardiens et lignes";

    /// <summary>
    /// « etapeDuMoteur » : l'étape que le moteur déclare avoir atteinte (hors journal). Un test dont l'étape est plus
    /// avancée s'affiche mais ne compte pas dans « N verts sur M ». Sans étape déclarée, tout compte.
    /// </summary>
    public static IReadOnlyList<LigneDeVerdict> Juger(TableauDesSeuils seuils, ResultatDuLot lot, int? etapeDuMoteur = null)
    {
        var lignes = new List<LigneDeVerdict>();
        foreach (LigneDeSeuil seuil in seuils.Lignes)
        {
            LigneDeVerdict v = Juger(seuil, lot);
            if (etapeDuMoteur != null && seuil.NumeroDEtape is int etape && etape > etapeDuMoteur.Value)
                v = v with { CompteDansLeTotal = false };
            lignes.Add(v);
        }
        return lignes;
    }

    /// <summary>
    /// Marque « à confirmer à 1 000 » tout test de sens ROUGE quand le lot joue moins de 1 000 matchs. Le verdict
    /// reste ROUGE et reste compté : seul l'affichage prévient que le rouge n'est pas encore établi.
    /// </summary>
    public static IReadOnlyList<LigneDeVerdict> MarquerLesRougesAConfirmer(IReadOnlyList<LigneDeVerdict> verdicts, int nombreDeMatchs) =>
        nombreDeMatchs >= MatchsPourDeclarerUnSensRouge
            ? verdicts
            : verdicts.Select(v => v.Seuil.EstUnTestDeSens && v.Verdict == Verdict.Rouge ? v with { ARConfirmer = true } : v).ToArray();

    /// <summary>Les matchs du paquet « i » sur « p » : un découpage en morceaux contigus, le plus égal possible, dans l'ordre des graines.</summary>
    public static (int Debut, int Nombre) Paquet(int nombreDeMatchs, int paquets, int i)
    {
        int debut = (int)((long)nombreDeMatchs * i / paquets);
        int fin = (int)((long)nombreDeMatchs * (i + 1) / paquets);
        return (debut, fin - debut);
    }

    private static LigneDeVerdict JugerUnTestDeSens(LigneDeSeuil seuil, Grandeur grandeur, ResultatDuLot lot)
    {
        MesuresDUnScenario? premier = lot.Trouver(seuil.Scenario);
        MesuresDUnScenario? second = seuil.ScenarioSecond == null ? null : lot.Trouver(seuil.ScenarioSecond);
        if (premier == null || second == null) return NonMesure(seuil, RaisonScenarioNonJoue);
        if (premier.Matchs.Count != second.Matchs.Count) return NonMesure(seuil, "les deux scénarios n'ont pas joué les mêmes graines");
        foreach (MesuresDUnScenario s in new[] { premier, second })
        {
            if (BesoinDesPositions(grandeur) && s.Matchs.Any(m => !m.PositionsFournies)) return NonMesure(seuil, RaisonSansPositions);
            if (BesoinDeLEntete(grandeur) && s.Matchs.Any(m => !m.EnteteComplet)) return NonMesure(seuil, RaisonSansEntete);
        }
        int n = premier.Matchs.Count;
        if (n < seuil.Paquets) return NonMesure(seuil, RaisonLotTropPetit);

        var details = new List<DetailDePaquet>();
        bool incalculable = false;
        string raison = "";
        for (int i = 0; i < seuil.Paquets; i++)
        {
            (int debut, int nombre) = Paquet(n, seuil.Paquets, i);
            double? a = Resumer(grandeur, premier.Matchs.Skip(debut).Take(nombre).ToArray());
            double? b = Resumer(grandeur, second.Matchs.Skip(debut).Take(nombre).ToArray());
            bool? dansLeSens = null;
            if (a != null && b != null)
            {
                // Une égalité, zéro compris, n'est pas dans le sens attendu (règle M3).
                double ecart = b.Value - a.Value;
                dansLeSens = seuil.SensAuDessus ? ecart > 0 : ecart < 0;
            }
            else if (!incalculable)
            {
                incalculable = true;
                raison = $"paquet {i + 1} : {RaisonRienADiviser}";
            }
            details.Add(new DetailDePaquet(i + 1, premier.Matchs[debut].Graine, premier.Matchs[debut + nombre - 1].Graine, a, b, dansLeSens));
        }

        double? tout1 = Resumer(grandeur, premier.Matchs), tout2 = Resumer(grandeur, second.Matchs);
        int bons = details.Count(d => d.DansLeSens == true);
        Verdict verdict = incalculable ? Verdict.NonMesure : bons >= seuil.PaquetsExiges ? Verdict.Vert : Verdict.Rouge;
        return new LigneDeVerdict(seuil, verdict, null, grandeur.Decimales, raison)
        {
            MesurePremier = tout1,
            MesureSecond = tout2,
            Paquets = details,
        };
    }

    public static LigneDeVerdict Juger(LigneDeSeuil seuil, ResultatDuLot lot)
    {
        Grandeur? grandeur = Catalogue.Trouver(seuil.Grandeur);
        if (grandeur == null) return NonMesure(seuil, RaisonGrandeurInconnue);
        if (seuil.EstUnTestDeSens) return JugerUnTestDeSens(seuil, grandeur, lot);

        // Une ligne qui nomme un autre scénario, ou deux scénarios à comparer, ne se mesure pas dans ce lot.
        MesuresDUnScenario? mesures = lot.Trouver(seuil.Scenario);
        if (mesures == null) return NonMesure(seuil, RaisonScenarioNonJoue);

        if (BesoinDesPositions(grandeur) && mesures.Matchs.Any(m => !m.PositionsFournies))
            return NonMesure(seuil, RaisonSansPositions);
        if (BesoinDeLEntete(grandeur) && mesures.Matchs.Any(m => !m.EnteteComplet))
            return NonMesure(seuil, RaisonSansEntete);

        double? valeur = Resumer(grandeur, mesures.Matchs);
        if (valeur == null) return NonMesure(seuil, RaisonRienADiviser);

        // Les bornes sont comprises. La comparaison se fait sur le nombre calculé, pas sur son arrondi affiché.
        bool vert = valeur.Value >= seuil.Minimum && valeur.Value <= seuil.Maximum;
        return new LigneDeVerdict(seuil, vert ? Verdict.Vert : Verdict.Rouge, valeur, grandeur.Decimales, "");
    }

    private static LigneDeVerdict NonMesure(LigneDeSeuil seuil, string raison) =>
        new(seuil, Verdict.NonMesure, null, 0, raison);

    private static bool BesoinDesPositions(Grandeur g)
    {
        foreach (Quantite q in Catalogue.Quantites)
            if (q.TireeDesPositions && (q.Nom == g.Quantite || q.Nom == g.Diviseuse)) return true;
        return false;
    }

    private static bool BesoinDeLEntete(Grandeur g)
    {
        foreach (Quantite q in Catalogue.Quantites)
            if (q.TireeDeLEntete && (q.Nom == g.Quantite || q.Nom == g.Diviseuse)) return true;
        return false;
    }

    /// <summary>Résume un lot selon la façon déclarée par la grandeur. Rend « rien » si la division est impossible.</summary>
    public static double? Resumer(Grandeur grandeur, IReadOnlyList<MesuresDUnMatch> matchs)
    {
        if (matchs.Count == 0) return null;
        int rang = Catalogue.Rang(grandeur.Quantite);
        if (rang < 0) throw new InvalidOperationException($"La grandeur « {grandeur.Nom} » nomme une quantité inconnue : « {grandeur.Quantite} ».");

        Int128 total = 0, totalDesCarres = 0;
        foreach (MesuresDUnMatch m in matchs)
        {
            Int128 x = m.Quantites[rang];
            total += x;
            totalDesCarres += x * x;
        }
        Int128 n = matchs.Count;

        switch (grandeur.Facon)
        {
            case FaconDeResumer.TotalParMatch:
                return (double)total / (double)n / grandeur.Diviseur;

            case FaconDeResumer.RapportDeDeuxTotaux:
            {
                int rangDuBas = grandeur.Diviseuse == null ? -1 : Catalogue.Rang(grandeur.Diviseuse);
                if (rangDuBas < 0) throw new InvalidOperationException($"La grandeur « {grandeur.Nom} » est un rapport, mais sa seconde quantité est inconnue.");
                Int128 totalDuBas = 0;
                foreach (MesuresDUnMatch m in matchs) totalDuBas += m.Quantites[rangDuBas];
                if (totalDuBas == 0) return null;
                return (double)total * grandeur.Multiplicateur / (double)totalDuBas / grandeur.Diviseur;
            }

            case FaconDeResumer.EcartAutourDeCinquanteDUnRapport:
            {
                int rangDuBas = grandeur.Diviseuse == null ? -1 : Catalogue.Rang(grandeur.Diviseuse);
                if (rangDuBas < 0) throw new InvalidOperationException($"La grandeur « {grandeur.Nom} » est un rapport, mais sa seconde quantité est inconnue.");
                double somme = 0;
                foreach (MesuresDUnMatch m in matchs)
                {
                    long bas = m.Quantites[rangDuBas];
                    if (bas == 0) return null; // un match sans ballon en jeu n'a pas de possession : la série est incalculable
                    double ecart = (100.0 * m.Quantites[rang] - 50.0 * bas) / bas;
                    somme += ecart * ecart;
                }
                return Math.Sqrt(somme / (double)n);
            }

            case FaconDeResumer.EcartTypiqueEntreMatchs:
            {
                // Écart typique de la série entière (on divise par le nombre de matchs) :
                // racine de (n × somme des carrés − carré de la somme), divisée par n. Le terme sous la racine est exact.
                Int128 sousLaRacine = n * totalDesCarres - total * total;
                if (sousLaRacine < 0) sousLaRacine = 0;
                return Math.Sqrt((double)sousLaRacine) / (double)n / grandeur.Diviseur;
            }

            default:
                throw new InvalidOperationException("Façon de résumer inconnue.");
        }
    }

    /// <summary>Le total des anomalies techniques du lot, tous scénarios confondus. Attendu : zéro.</summary>
    public static long AnomaliesTechniques(ResultatDuLot lot)
    {
        int rang = Catalogue.Rang(Catalogue.AnomaliesTechniques);
        long total = 0;
        foreach (MesuresDUnScenario s in lot.Scenarios)
            foreach (MesuresDUnMatch m in s.Matchs) total += m.Quantites[rang];
        return total;
    }
}

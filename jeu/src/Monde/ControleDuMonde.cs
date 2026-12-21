using System.Security.Cryptography;
using System.Text;
using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>Le verdict d'un test décidable de la spécification (T1 à T14).</summary>
public sealed record VerdictDuMonde(string Code, bool Reussi, string Texte);

/// <summary>Les signaux d'un pays (spécification, « SIGNAUX ») : jamais des cibles, des repères pour chercher un défaut.</summary>
public sealed record SignauxDuPays(
    string Pays, string Nom, int Clubs, int Joueurs, double PartEtrangers, double TailleGardiens, double AgeMoyenD1,
    double PartDixAnsEnD1, int Champions, double PartDesDeuxPremiers, double RapportHautBasD1, double RapportD1D2);

/// <summary>
/// Les tests T2 à T14 de la spécification, appliqués à un monde généré, et les signaux. T1 (même graine, même monde)
/// demande deux générations : la commande et les tests les font, puis passent les deux mondes ici.
/// </summary>
public static class ControleDuMonde
{
    /// <summary>Un nombre écrit avec un point et un nombre fixe de décimales, sans dépendre de la langue de la machine.</summary>
    public static string Nombre(double x, int decimales)
    {
        var sb = new StringBuilder();
        double p = 1.0;
        for (int i = 0; i < decimales; i++) p *= 10.0;
        long m = Maths.Arrondir(x * p);
        if (decimales == 0) Valeur.EcrireEntier(sb, m);
        else Valeur.EcrireFixe(sb, m, decimales);
        return sb.ToString();
    }

    private static double Moyenne(IEnumerable<double> v)
    {
        double s = 0; int n = 0;
        foreach (double x in v) { s += x; n++; }
        return n == 0 ? double.NaN : s / n;
    }

    private static double Mediane(IEnumerable<double> v)
    {
        double[] t = v.OrderBy(x => x).ToArray();
        int n = t.Length;
        return n % 2 == 1 ? t[n / 2] : (t[n / 2 - 1] + t[n / 2]) / 2.0;
    }

    /// <summary>Les joueurs de chaque club, dans l'ordre des clubs (index aligné sur m.Clubs).</summary>
    private static List<List<int>> IndicesParClub(MondeGenere m)
    {
        var parClub = new List<List<int>>();
        var rang = new SortedDictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < m.Clubs.Count; i++) { rang[m.Clubs[i].Id] = i; parClub.Add(new List<int>()); }
        for (int j = 0; j < m.Joueurs.Count; j++) parClub[rang[m.Joueurs[j].Club]].Add(j);
        return parClub;
    }

    /// <summary>
    /// Tous les verdicts, dans l'ordre de la spécification. « memeGraine » : le même monde généré une seconde fois ;
    /// « autreGraine » : le monde de la graine suivante.
    /// </summary>
    public static IReadOnlyList<VerdictDuMonde> Verdicts(MondeGenere m, MondeGenere memeGraine, MondeGenere autreGraine, DonneesDuMonde d)
    {
        var v = new List<VerdictDuMonde>();
        string e1 = EcritureDuMonde.Empreinte(m), e2 = EcritureDuMonde.Empreinte(memeGraine), e3 = EcritureDuMonde.Empreinte(autreGraine);
        v.Add(new("T1", e1 == e2, $"même graine deux fois, même monde : empreinte {e1}" + (e1 == e2 ? "" : $" puis {e2}")));
        v.Add(new("T1b", e1 != e3, $"graine {autreGraine.Graine} : autre monde (empreinte {e3})"));
        v.AddRange(VerdictsT2aT14(m, d));
        return v;
    }

    public static IReadOnlyList<VerdictDuMonde> VerdictsT2aT14(MondeGenere m, DonneesDuMonde d)
    {
        ReglagesDuMonde r = d.Reglages;
        var v = new List<VerdictDuMonde>();
        IReadOnlyList<Club> clubs = m.Clubs;
        IReadOnlyList<Joueur> js = m.Joueurs;
        IReadOnlyList<double> L = m.Coulisses.NiveauxActuels;
        var parClub = IndicesParClub(m);
        int nc = clubs.Count, nj = js.Count;

        v.Add(new("T2", nc >= r.ClubsMin && nc <= r.ClubsMax && nj >= r.JoueursMin && nj <= r.JoueursMax,
            $"{nc} clubs (de {r.ClubsMin} à {r.ClubsMax}), {nj} joueurs (de {r.JoueursMin} à {r.JoueursMax})"));

        var nomsClubs = new SortedSet<string>(clubs.Select(c => c.Nom), StringComparer.Ordinal);
        var nomsJoueurs = new SortedSet<string>(js.Select(j => j.NomComplet), StringComparer.Ordinal);
        v.Add(new("T3", nomsClubs.Count == nc && nomsJoueurs.Count == nj,
            $"noms uniques : {nomsClubs.Count} noms de clubs pour {nc} clubs, {nomsJoueurs.Count} noms de joueurs pour {nj} joueurs"));

        bool t4 = js.All(j => j.Attributs.All(a => a.Valeur >= 1 && a.Valeur <= 99) && j.Taille >= 160 && j.Taille <= 205);
        v.Add(new("T4", t4, "attributs de 1 à 99, tailles de 160 à 205 cm"));

        int t5 = 0;
        for (int j = 0; j < nj; j++) if (js[j].Plafond < Maths.Arrondir(L[j]) - 1) t5++;
        v.Add(new("T5", t5 == 0, $"plafond au moins égal au niveau actuel moins 1 ({t5} exception(s))"));

        int t6 = 0;
        for (int i = 0; i < nc; i++)
        {
            var eff = parClub[i].Where(j => !js[j].Jeune).ToArray();
            int attendu = r.Effectif.Count + (clubs[i].Division == 1 ? 1 : 0);
            int gardiens = eff.Count(j => js[j].PosteOrigine == "G");
            if (gardiens != 3 || eff.Length != attendu) t6++;
        }
        v.Add(new("T6", t6 == 0, $"3 gardiens et {r.Effectif.Count} joueurs d'effectif ({r.Effectif.Count + 1} en 1re division) par club ({t6} club(s) hors règle)"));

        double ageMoyen = Moyenne(js.Where(j => !j.Jeune).Select(j => (double)j.Age));
        var agesClubs = parClub.Select(l => Moyenne(l.Where(j => !js[j].Jeune).Select(j => (double)js[j].Age))).ToArray();
        int aMin = js.Min(j => j.Age), aMax = js.Max(j => j.Age);
        v.Add(new("T7", aMin >= 16 && aMax <= 39 && ageMoyen >= 25 && ageMoyen <= 27,
            $"âges de {aMin} à {aMax}, âge moyen d'effectif {Nombre(ageMoyen, 2)} (attendu 25 à 27), clubs de {Nombre(agesClubs.Min(), 1)} à {Nombre(agesClubs.Max(), 1)} ans"));

        double tg = Moyenne(js.Where(j => j.PosteOrigine == "G").Select(j => (double)j.Taille));
        v.Add(new("T8", tg >= 186 && tg <= 191, $"taille moyenne des gardiens {Nombre(tg, 1)} cm (attendu 186 à 191)"));

        double ga = (double)js.Count(j => j.Pied == "gauche") / nj;
        v.Add(new("T9", ga >= 0.20 && ga <= 0.28, $"gauchers {Nombre(100 * ga, 1)} % (attendu 20 à 28 %)"));

        // T10 : niveau moyen de l'effectif, division par division, dans chaque pays.
        var t10 = new List<string>();
        bool t10ok = true;
        foreach (Pays p in d.Pays)
        {
            var parDiv = new List<double>();
            for (int div = 1; div <= p.Divisions.Count; div++)
            {
                var niv = new List<double>();
                for (int i = 0; i < nc; i++)
                    if (clubs[i].Pays == p.Id && clubs[i].Division == div)
                        foreach (int j in parClub[i]) if (!js[j].Jeune) niv.Add(L[j]);
                parDiv.Add(Moyenne(niv));
            }
            for (int k = 1; k < parDiv.Count; k++) if (!(parDiv[k - 1] > parDiv[k])) t10ok = false;
            t10.Add(p.Id + " " + string.Join(" > ", parDiv.Select(x => Nombre(x, 1))));
        }
        v.Add(new("T10", t10ok, "niveau moyen D1 > D2 > D3 dans chaque pays : " + string.Join(" ; ", t10)));

        var xs = new double[nc]; var ys = new double[nc];
        for (int i = 0; i < nc; i++)
        {
            xs[i] = clubs[i].NiveauCible;
            ys[i] = Moyenne(parClub[i].Where(j => !js[j].Jeune).Select(j => L[j]));
        }
        double mx = Moyenne(xs), my = Moyenne(ys), sxy = 0, sxx = 0, syy = 0;
        for (int i = 0; i < nc; i++) { sxy += (xs[i] - mx) * (ys[i] - my); sxx += (xs[i] - mx) * (xs[i] - mx); syy += (ys[i] - my) * (ys[i] - my); }
        double corr = sxy / Maths.Racine(sxx * syy);
        v.Add(new("T11", corr > 0.9, $"corrélation niveau du club / niveau moyen de l'effectif {Nombre(corr, 3)} (attendu plus de 0.9)"));

        double fMin = clubs.Min(c => c.NiveauCible), fMax = clubs.Max(c => c.NiveauCible);
        v.Add(new("T12", fMin >= 15 && fMax <= 90, $"niveau des clubs de {Nombre(fMin, 1)} à {Nombre(fMax, 1)} (attendu 15 à 90)"));

        bool t13 = clubs.All(c => c.Capacite >= 1000 && c.Revenus > 0 && c.Prestige >= 0 && c.Prestige <= 100);
        v.Add(new("T13", t13, $"capacités de {clubs.Min(c => c.Capacite)} à {clubs.Max(c => c.Capacite)} places, revenus positifs, prestiges de {Nombre(clubs.Min(c => c.Prestige), 1)} à {Nombre(clubs.Max(c => c.Prestige), 1)}"));

        int t14 = js.Count(j => !NomVientDesListes(j, d));
        v.Add(new("T14", t14 == 0, $"chaque nom de joueur sort des listes de noms.json ({t14} nom(s) hors liste)"));
        return v;
    }

    /// <summary>T14 : prénom de la culture de sa nationalité, nom = racine + suffixe de la même culture.</summary>
    public static bool NomVientDesListes(Joueur j, DonneesDuMonde d)
    {
        Culture c = d.CultureDe(d.PaysDe(j.Nationalite).Culture);
        if (!c.Prenoms.Contains(j.Prenom)) return false;
        foreach (string racine in c.RacinesNoms)
            foreach (string suffixe in c.SuffixesNoms)
                if (GenerateurDeMonde.Capitaliser(racine + suffixe) == j.Nom) return true;
        return false;
    }

    // ---------------------------------------------------------------- signaux

    public static IReadOnlyList<SignauxDuPays> SignauxParPays(MondeGenere m, DonneesDuMonde d)
    {
        var parClub = IndicesParClub(m);
        var liste = new List<SignauxDuPays>();
        foreach (Pays p in d.Pays)
        {
            var idx = Enumerable.Range(0, m.Clubs.Count).Where(i => m.Clubs[i].Pays == p.Id).ToArray();
            var js = idx.SelectMany(i => parClub[i]).Select(j => m.Joueurs[j]).ToArray();
            double etr = (double)js.Count(j => j.Nationalite != p.Id) / js.Length;
            double tg = Moyenne(js.Where(j => j.PosteOrigine == "G").Select(j => (double)j.Taille));
            double ageD1 = Moyenne(idx.Where(i => m.Clubs[i].Division == 1).SelectMany(i => parClub[i]).Select(j => m.Joueurs[j]).Where(j => !j.Jeune).Select(j => (double)j.Age));
            var d1 = idx.Where(i => m.Clubs[i].Division == 1).ToArray();
            double dixAns = Moyenne(d1.Select(i =>
            {
                IReadOnlyList<int> t = m.Coulisses.DivisionsParSaison[i];
                int depuis = t.Count > 10 ? t.Count - 10 : 0;
                return (double)t.Skip(depuis).Count(x => x == 0) / (t.Count - depuis);
            }));
            int champions = new SortedSet<string>(m.Histoire.Where(s => s.Pays == p.Id).Select(s => s.Champion), StringComparer.Ordinal).Count;
            double[] rev = d1.Select(i => m.Clubs[i].Revenus).OrderByDescending(x => x).ToArray();
            double deux = (rev[0] + rev[1]) / rev.Sum();
            double d2 = Mediane(idx.Where(i => m.Clubs[i].Division == 2).Select(i => m.Clubs[i].Revenus));
            liste.Add(new SignauxDuPays(p.Id, p.Nom, idx.Length, js.Length, etr, tg, ageD1, dixAns, champions, deux, rev[0] / rev[rev.Length - 1], Mediane(rev) / d2));
        }
        return liste;
    }

    /// <summary>Les signaux qui ne sont pas par pays, en lignes prêtes à imprimer.</summary>
    public static IReadOnlyList<string> SignauxGeneraux(MondeGenere m)
    {
        var lignes = new List<string>();
        var js = m.Joueurs;
        double seuil = Mediane(m.Clubs.Where(c => c.Division == 1).Select(c => c.NiveauCible));
        var jeunes = js.Where(j => j.Jeune).ToArray();
        double part = (double)jeunes.Count(j => j.Plafond >= seuil) / jeunes.Length;
        var moins21 = Enumerable.Range(0, js.Count).Where(j => js[j].Age < 21).Select(j => js[j].Plafond - m.Coulisses.NiveauxActuels[j]);
        lignes.Add($"jeunes dont le plafond atteint le niveau médian de 1re division ({Nombre(seuil, 1)}) : {Nombre(100 * part, 0)} % ; plafond moins niveau, moyenne des moins de 21 ans : {Nombre(Moyenne(moins21), 1)}");
        var groupes = new[] { ("G", new[] { "G" }), ("D", new[] { "DC", "LAT" }), ("M", new[] { "MDEF", "MC", "MOFF" }), ("A", new[] { "AIL", "AC" }) };
        lignes.Add("âge moyen d'effectif par poste (ordre G > D > M > A attendu) : " + string.Join(" ; ",
            groupes.Select(g => g.Item1 + " " + Nombre(Moyenne(js.Where(j => !j.Jeune && g.Item2.Contains(j.PosteOrigine)).Select(j => (double)j.Age)), 2))));
        return lignes;
    }

    // ---------------------------------------------------------------- empreinte du programme de contrôle

    /// <summary>
    /// L'empreinte telle que la calcule specs/monde/calculs/generation_controle.py (T1) : SHA-256 du texte JSON
    /// [[nom du club, ln revenus arrondi à 9 décimales]…, [nom du joueur, attributs, plafond]…], 16 premiers chiffres
    /// hexadécimaux. Sert seulement à comparer le code au programme de contrôle, graine pour graine.
    /// </summary>
    public static string EmpreinteDeControle(MondeGenere m)
    {
        var sb = new StringBuilder("[");
        bool premier = true;
        void Sep() { if (!premier) sb.Append(", "); premier = false; }
        for (int i = 0; i < m.Clubs.Count; i++)
        {
            Sep();
            sb.Append('[').Append(TexteJsonAscii(m.Clubs[i].Nom)).Append(", ").Append(ReelCommePython(m.Coulisses.LnRevenus[i])).Append(']');
        }
        foreach (Joueur j in m.Joueurs)
        {
            Sep();
            sb.Append('[').Append(TexteJsonAscii(j.NomComplet)).Append(", {");
            for (int k = 0; k < j.Attributs.Count; k++)
            {
                if (k > 0) sb.Append(", ");
                sb.Append(TexteJsonAscii(j.Attributs[k].Nom)).Append(": ");
                Valeur.EcrireEntier(sb, j.Attributs[k].Valeur);
            }
            sb.Append("}, ");
            Valeur.EcrireEntier(sb, j.Plafond);
            sb.Append(']');
        }
        sb.Append(']');
        byte[] h = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        const string hexa = "0123456789abcdef";
        var e = new StringBuilder();
        for (int i = 0; i < 8; i++) e.Append(hexa[h[i] >> 4]).Append(hexa[h[i] & 15]);
        return e.ToString();
    }

    /// <summary>round(x, 9) écrit comme Python : décimales sans zéros inutiles, au moins un chiffre après le point.</summary>
    private static string ReelCommePython(double x)
    {
        string t = Nombre(x, 9).TrimEnd('0');
        if (t.EndsWith('.')) t += "0";
        return t == "-0.0" ? "0.0" : t;
    }

    private static string TexteJsonAscii(string s)
    {
        const string hexa = "0123456789abcdef";
        var sb = new StringBuilder("\"");
        foreach (char c in s)
        {
            if (c == '"') sb.Append("\\\"");
            else if (c == '\\') sb.Append("\\\\");
            else if (c < ' ' || c > '~') sb.Append("\\u").Append(hexa[c >> 12]).Append(hexa[(c >> 8) & 15]).Append(hexa[(c >> 4) & 15]).Append(hexa[c & 15]);
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }
}

using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 2 (R131 à R139) : les compteurs HORS JOURNAL « Tir et gardien » d'un match (spécification, section 3,
/// compteurs (b) à (e)). Ce sont des signaux à lire à côté des sources de la fiche recherche/tactique/10, JAMAIS des
/// cibles : rien dans le moteur ne les relit, et ils ne changent ni le journal ni l'empreinte. Le compteur (a), la
/// conversion par bande à côté du p estimé, se lit dans la section 4 du lot différencié, qui existe déjà.
/// La Physique les tient : c'est elle qui frappe, arrête et fait prendre le ballon.
/// </summary>
public sealed class CompteursDuTirEtDuGardien
{
    /// <summary>Les bornes hautes (exclues) des tranches de la distance du gardien à sa ligne au pas d'un tir, en mètres ; la dernière tranche est « au-delà ».</summary>
    public static readonly IReadOnlyList<double> TranchesDAvancee = new[] { 1.0, 2.5, 4.0, 6.0, 10.0 };

    /// <summary>(c) : sous cette hauteur (m), un tir est « bas » ; au-dessus de la seconde, « haut » ; entre les deux, « mi ».</summary>
    public const double HauteurBasse = 0.8, HauteurHaute = 1.6;

    public const string VitesseAutre = "autre", SurfaceInconnue = "sans_surface";

    /// <summary>(b) : les tirs par (part de vitesse, surface) et par issue (« cadre », « non_cadre », « contre »). La part : « 0,6 », « 0,8 », « 1 » (R134), ou « autre » (tir forcé à une autre vitesse).</summary>
    public SortedDictionary<(string Part, string Surface, string Issue), long> TirsParVitesseEtSurface { get; } = new();

    /// <summary>(b) : les tirs frappés du pied faible (R132), et tous les tirs frappés.</summary>
    public long TirsDuPiedFaible { get; private set; }
    public long Tirs { get; private set; }

    /// <summary>(c) : les tirs cadrés et les arrêts par hauteur au plan du but : rang 0 bas, 1 mi, 2 haut.</summary>
    public long[] CadresParHauteur { get; } = new long[3];
    public long[] ArretsParHauteur { get; } = new long[3];

    /// <summary>(d) : les points visés, [hauteur 0 à 2][largeur 0 à N − 1] (R134) ; « HorsCarte » : un point visé qui n'est pas un candidat (R42, tir forcé).</summary>
    public long[][] CarteDesVisees { get; private set; } = Array.Empty<long[]>();
    public long ViseesHorsCarte { get; private set; }

    /// <summary>(e) : la distance du gardien adverse à sa ligne au pas de chaque tir, par tranche (<see cref="TranchesDAvancee"/>, plus « au-delà ») ; et les tirs sans gardien adverse sur le terrain.</summary>
    public long[] AvanceeDuGardien { get; } = new long[TranchesDAvancee.Count + 1];
    public long TirsSansGardien { get; private set; }

    /// <summary>(e) : les pas passés par un gardien en « fermeture_gardien » et en « sortie_gardien », et les ballons pris par un gardien en sortie (R138, R70).</summary>
    public long PasEnFermeture { get; set; }
    public long PasEnSortie { get; set; }
    public long BallonsPrisEnSortie { get; set; }

    // La part de vitesse du tir en cours, notée à la frappe, relue à l'issue.
    private string _part = VitesseAutre;

    private static int RangDeHauteur(double h) => h < HauteurBasse ? 0 : h > HauteurHaute ? 2 : 1;

    /// <summary>
    /// Une part de vitesse en texte, à la virgule, au centième (« 0,6 », « 0,85 », « 1 »), écrite chiffre à chiffre : la
    /// langue de la machine n'a pas sa place dans le moteur.
    /// </summary>
    public static string TexteDeLaPart(double part)
    {
        long centiemes = Maths.Arrondir(part * 100.0);
        long entier = centiemes / 100, dixiemes = centiemes % 100 / 10, reste = centiemes % 10;
        return reste != 0 ? $"{entier},{dixiemes}{reste}" : dixiemes != 0 ? $"{entier},{dixiemes}" : $"{entier}";
    }

    /// <summary>Au pas de la frappe : la vitesse, le pied, le point visé, la place du gardien.</summary>
    public void NoterLaFrappe(ModeleDuTir modele, JoueurVu tireur, int sens, double xDuBut, double viseY, double viseH, double vitesse, string? surface, string? pied, GardienAuTir? gardien)
    {
        Tirs++;
        if (pied == ModeleDuTir.PiedFaible) TirsDuPiedFaible++;

        _part = VitesseAutre;
        double vMax = modele.VitesseMaximaleDuTir(tireur);
        foreach (double part in modele.PartsDeVitesse)
            if (vitesse == part * vMax) _part = TexteDeLaPart(part);

        if (CarteDesVisees.Length == 0)
            CarteDesVisees = Enumerable.Range(0, ModeleDuTir.NombreDeHauteurs).Select(_ => new long[modele.NombreDePoints]).ToArray();
        int rangH = -1, rangY = -1;
        for (int h = 0; h < ModeleDuTir.NombreDeHauteurs; h++)
            if (viseH == modele.HauteurVisee(h)) rangH = h;
        for (int k = 0; k < modele.NombreDePoints; k++)
            if (viseY == -sens * modele.LargeurVisee(k)) rangY = k;
        if (rangH >= 0 && rangY >= 0) CarteDesVisees[rangH][rangY]++;
        else ViseesHorsCarte++;

        if (gardien == null) { TirsSansGardien++; return; }
        // La distance à sa ligne, lue sur la photo même quand R135 est éteinte (le modèle ne la calcule alors pas).
        double avancee = sens * (xDuBut - gardien.X);
        int tranche = 0;
        while (tranche < TranchesDAvancee.Count && avancee >= TranchesDAvancee[tranche]) tranche++;
        AvanceeDuGardien[tranche]++;
    }

    /// <summary>Quand l'issue du tir est connue : « cadre » (avec la hauteur au plan du but), « non_cadre » ou « contre ».</summary>
    public void NoterLIssue(string? surface, string issue, double? hauteur)
    {
        var cle = (_part, surface ?? SurfaceInconnue, issue);
        TirsParVitesseEtSurface[cle] = TirsParVitesseEtSurface.GetValueOrDefault(cle) + 1;
        if (hauteur is double h) CadresParHauteur[RangDeHauteur(h)]++;
    }

    /// <summary>Un tir cadré arrêté, à cette hauteur au plan du but.</summary>
    public void NoterLArret(double hauteur) => ArretsParHauteur[RangDeHauteur(hauteur)]++;
}

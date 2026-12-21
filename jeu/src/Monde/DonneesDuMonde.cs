using Jeu.Donnees;
using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>Un pays du monde (M3, fichier donnees/monde/pays.json). Tout ce qui le distingue est lu, rien n'est écrit dans le code.</summary>
public sealed record Pays(
    string Id, string Nom, string Culture, IReadOnlyList<int> Divisions, double R1, double RapportD1D2,
    int NombreDeGeants, double FacteurDesGeants, double PartEtrangers, double AgeMoyen, double Remplissage,
    double AffluenceD1, double TaillePays, double TalentLocal, double RatioSalaires, int Montees, double HabitantsRef)
{
    public int NombreDeClubs => Divisions.Sum();
}

/// <summary>Les listes de noms d'une culture (M31, donnees/monde/noms.json).</summary>
public sealed record Culture(
    string Nom, IReadOnlyList<string> Prenoms, IReadOnlyList<string> RacinesNoms, IReadOnlyList<string> SuffixesNoms,
    IReadOnlyList<string> RacinesLieux, IReadOnlyList<string> SuffixesLieux, IReadOnlyList<string> FormesClub);

/// <summary>Une loi normale coupée : N(moyenne ; sigma) ramené à [min, max].</summary>
public sealed record LoiCoupee(double Moyenne, double Sigma, double Min, double Max);

/// <summary>Ce qui dépend du groupe de poste (G, D, M, A) : M23, M26, M27, M30.</summary>
public sealed record Groupe(
    string Nom, double EcartAge, double TailleMoyenne, double TailleSigma, double FacteurEtrangers,
    IReadOnlyList<double?> Decalages, IReadOnlyList<string> Cles)
{
    /// <summary>La moyenne des décalages des 6 attributs clés : retirée à chaque attribut, pour que la moyenne des clés vaille le niveau L (M26).</summary>
    public double MoyenneDesCles { get; init; }
}

/// <summary>Les réglages du générateur (donnees/monde/generation.json). Chaque champ porte la règle qu'il sert.</summary>
public sealed record ReglagesDuMonde
{
    public long GraineParDefaut { get; init; }
    // M7
    public double SigmaVille { get; init; }
    public double BruitDeRang { get; init; }
    // M8, M14
    public IReadOnlyList<double> ExposantsDivisions { get; init; } = Array.Empty<double>();
    public double PoidsVille { get; init; }
    public double BruitInitial { get; init; }
    // M9
    public double NiveauBase { get; init; }
    public double Beta { get; init; }
    public double RevenuRef { get; init; }
    public double BruitNiveau { get; init; }
    // M15 à M17
    public int Saisons { get; init; }
    public double Eta { get; init; }
    public double Rappel { get; init; }
    public double BruitAnnuel { get; init; }
    public double BruitCoupe { get; init; }
    // M18
    public double PrestigeDepart { get; init; }
    public double PrestigePente { get; init; }
    public double PrestigeMemoire { get; init; }
    public IReadOnlyList<double> PrestigeBase { get; init; } = Array.Empty<double>();
    public IReadOnlyList<double> PrestigeAmplitude { get; init; } = Array.Empty<double>();
    // M12
    public double ElasticitePopulation { get; init; }
    public IReadOnlyList<double> EffetsDivision { get; init; } = Array.Empty<double>();
    public int ArrondiCapacite { get; init; }
    public int PlancherCapacite { get; init; }
    public IReadOnlyList<(string Pays, int Plancher)> PlanchersParPays { get; init; } = Array.Empty<(string, int)>();
    public string FormeNomStade { get; init; } = "";
    // M13
    public double CentileAcheteur { get; init; }
    public double CentileFormateur { get; init; }
    // M20, M21
    public IReadOnlyList<string> Effectif { get; init; } = Array.Empty<string>();
    public string SupplementPremiereDivision { get; init; } = "";
    public IReadOnlyList<string> Jeunes { get; init; } = Array.Empty<string>();
    public IReadOnlyList<(string SousPoste, string Groupe)> SousPostes { get; init; } = Array.Empty<(string, string)>();
    // M23
    public double SigmaAge { get; init; }
    public double SigmaAgeClub { get; init; }
    public int AgeMin { get; init; }
    public int AgeMax { get; init; }
    public int AgeJeunesMin { get; init; }
    public int AgeJeunesMax { get; init; }
    // M24, M25
    public LoiCoupee NiveauJoueur { get; init; } = new(0, 0, 0, 0);
    public int AgePivot { get; init; }
    public double PenteMarge { get; init; }
    public double PlafondMax { get; init; }
    public LoiCoupee PlafondJeunes { get; init; } = new(0, 0, 0, 0);
    // M26
    public IReadOnlyList<string> Attributs { get; init; } = Array.Empty<string>();
    public double BruitAttribut { get; init; }
    public int AttributMin { get; init; }
    public int AttributMax { get; init; }
    public IReadOnlyList<Groupe> Groupes { get; init; } = Array.Empty<Groupe>();
    // M27, M28
    public double TailleMin { get; init; }
    public double TailleMax { get; init; }
    public double PartGauchers { get; init; }
    public double PartAmbidextres { get; init; }
    public LoiCoupee PiedFaible { get; init; } = new(0, 0, 0, 0);
    // M29
    public LoiCoupee VitesseProgression { get; init; } = new(0, 0, 0, 0);
    public LoiCoupee AleaAnnuel { get; init; } = new(0, 0, 0, 0);
    public LoiCoupee Fragilite { get; init; } = new(0, 0, 0, 0);
    public LoiCoupee Professionnalisme { get; init; } = new(0, 0, 0, 0);
    public LoiCoupee Ambition { get; init; } = new(0, 0, 0, 0);
    // M30, M31
    public double FacteurPaysPlusRiche { get; init; }
    public int EssaisDeNoms { get; init; }
    public int AnneeMin { get; init; }
    public int AnneeMax { get; init; }
    // Cas limites
    public int ClubsMin { get; init; }
    public int ClubsMax { get; init; }
    public int JoueursMin { get; init; }
    public int JoueursMax { get; init; }
    public int ClubsParDivisionMin { get; init; }

    public Groupe GroupeDe(string sousPoste)
    {
        foreach (var (sp, g) in SousPostes)
            if (sp == sousPoste)
                foreach (Groupe groupe in Groupes)
                    if (groupe.Nom == g) return groupe;
        throw new InvalidOperationException($"Sous-poste sans groupe : {sousPoste}.");
    }

    public int PlancherDe(string pays)
    {
        foreach (var (p, plancher) in PlanchersParPays)
            if (p == pays) return plancher;
        return PlancherCapacite;
    }
}

/// <summary>Tout ce que lit le générateur : pays, réglages, noms. Rien d'autre n'entre dans un monde, à part la graine.</summary>
public sealed class DonneesDuMonde
{
    public const string FichierPays = "donnees/monde/pays.json";
    public const string FichierReglages = "donnees/monde/generation.json";
    public const string FichierNoms = "donnees/monde/noms.json";

    public IReadOnlyList<Pays> Pays { get; }
    public ReglagesDuMonde Reglages { get; }
    public IReadOnlyList<Culture> Cultures { get; }

    /// <summary>L'empreinte des trois fichiers lus (forme canonique) : un monde se désigne par sa graine et par elle.</summary>
    public string Empreinte { get; }

    public DonneesDuMonde(IReadOnlyList<Pays> pays, ReglagesDuMonde reglages, IReadOnlyList<Culture> cultures, string empreinte)
    {
        Pays = pays; Reglages = reglages; Cultures = cultures; Empreinte = empreinte;
    }

    public Culture CultureDe(string nom) => Cultures.First(c => c.Nom == nom);
    public Pays PaysDe(string id) => Pays.First(p => p.Id == id);

    /// <summary>Lit et contrôle les trois fichiers ouverts du monde. Un défaut arrête tout, avec le fichier et la clé.</summary>
    public static DonneesDuMonde Lire(string racineDuJeu)
    {
        ObjetStrict fr = ObjetStrict.LireFichier(racineDuJeu, FichierReglages, "les réglages du générateur de monde");
        ReglagesDuMonde reglages = LireReglages(fr);
        ObjetStrict fn = ObjetStrict.LireFichier(racineDuJeu, FichierNoms, "les listes de noms du monde");
        IReadOnlyList<Culture> cultures = LireNoms(fn);
        ObjetStrict fp = ObjetStrict.LireFichier(racineDuJeu, FichierPays, "les pays du monde");
        IReadOnlyList<Pays> pays = LirePays(fp, cultures, reglages);
        string empreinte = Jeu.Noyau.Empreinte.DeTexte(fr.Contenu.Canonique() + fn.Contenu.Canonique() + fp.Contenu.Canonique());
        return new DonneesDuMonde(pays, reglages, cultures, empreinte);
    }

    // ---------------------------------------------------------------- outils de lecture

    private static IReadOnlyList<string> Textes(ObjetStrict o, string cle, int auMoins = 1)
    {
        Valeur v = o.Brut(cle);
        if (v.Sorte != SorteDeValeur.Liste || v.Elements.Count < auMoins || v.Elements.Any(e => e.Sorte != SorteDeValeur.Texte || e.EnTexte().Length == 0))
            throw o.Erreur(cle, $"Attendu : une liste d'au moins {auMoins} texte(s) non vides, entre crochets. Exemple : [\"Aldo\", \"Berto\"].");
        return v.Elements.Select(e => e.EnTexte()).ToArray();
    }

    private static IReadOnlyList<double> NombresListe(ObjetStrict o, string cle, int combien)
    {
        Valeur v = o.Brut(cle);
        if (v.Sorte != SorteDeValeur.Liste || v.Elements.Count != combien || v.Elements.Any(e => !e.EstNombre))
            throw o.Erreur(cle, $"Attendu : une liste de {combien} nombres entre crochets.");
        return v.Elements.Select(e => e.EnReel()).ToArray();
    }

    private static int EntierEntre(ObjetStrict o, string cle, long min, long max)
    {
        long n = o.Entier(cle);
        if (n < min || n > max) throw o.Erreur(cle, $"Attendu : un nombre entier de {min} à {max}. Le fichier contient {n}.");
        return (int)n;
    }

    private static double NombreEntre(ObjetStrict o, string cle, double min, double max)
    {
        double x = o.Nombre(cle);
        if (!(x >= min && x <= max)) throw o.Erreur(cle, $"Attendu : un nombre de {Ecrire(min)} à {Ecrire(max)}. Le fichier contient {Ecrire(x)}.");
        return x;
    }

    private static string Ecrire(double x)
    {
        var sb = new System.Text.StringBuilder();
        Valeur.EcrireFixe(sb, Maths.Arrondir(x * 1000.0), 3);
        return sb.ToString().TrimEnd('0').TrimEnd('.');
    }

    private static LoiCoupee Loi(ObjetStrict o)
    {
        var loi = new LoiCoupee(o.Nombre("moyenne"), NombreEntre(o, "sigma", 0, 1000), o.Nombre("min"), o.Nombre("max"));
        o.Fermer();
        if (loi.Min > loi.Max) throw o.Erreur("min", "Attendu : min inférieur ou égal à max.");
        return loi;
    }

    private static List<string> Composition(ObjetStrict o, string cle, IReadOnlyList<(string, string)> sousPostes)
    {
        var liste = new List<string>();
        foreach (ObjetStrict e in o.ListeDObjets(cle))
        {
            string sp = e.TexteParmi("sous_poste", sousPostes.Select(s => s.Item1).ToArray());
            int n = EntierEntre(e, "nombre", 0, 30);
            e.Fermer();
            for (int i = 0; i < n; i++) liste.Add(sp);
        }
        return liste;
    }

    // ---------------------------------------------------------------- generation.json

    private static ReglagesDuMonde LireReglages(ObjetStrict f)
    {
        f.ExigerVersion(1);
        f.Texte("note");
        long graine = f.Entier("graine_par_defaut");
        if (graine < 0 || graine > Hasard.GraineMax) throw f.Erreur("graine_par_defaut", $"Attendu : un nombre entier de 0 à {Hasard.GraineMax}.");

        ObjetStrict villes = f.Objet("villes"); villes.Texte("regle");
        double sigmaVille = NombreEntre(villes, "sigma", 0, 5), bruitDeRang = NombreEntre(villes, "bruit_de_rang", 0, 10); villes.Fermer();

        ObjetStrict rev = f.Objet("revenus"); rev.Texte("regle");
        var expo = NombresListe(rev, "exposants_divisions", 3);
        double poidsVille = rev.Nombre("poids_ville"), bruitInitial = NombreEntre(rev, "bruit_initial", 0, 10); rev.Fermer();

        ObjetStrict niv = f.Objet("niveau_club"); niv.Texte("regle");
        double baseN = niv.Nombre("base"), beta = NombreEntre(niv, "beta", 0, 100), revRef = NombreEntre(niv, "revenu_ref", 1e-9, 1e12), bruitN = NombreEntre(niv, "bruit", 0, 100); niv.Fermer();

        ObjetStrict h = f.Objet("histoire"); h.Texte("regle");
        int saisons = EntierEntre(h, "saisons", 1, 200);
        double eta = NombreEntre(h, "eta", 0, 10), rappel = NombreEntre(h, "rappel", 0, 1), bruitAnnuel = NombreEntre(h, "bruit_annuel", 0, 10), bruitCoupe = NombreEntre(h, "bruit_coupe", 0, 100); h.Fermer();

        ObjetStrict pr = f.Objet("prestige"); pr.Texte("regle");
        double pDep = pr.Nombre("depart"), pPente = pr.Nombre("pente_depart"), pMem = NombreEntre(pr, "memoire", 0, 1);
        var pBase = NombresListe(pr, "base_par_division", 4); var pAmp = NombresListe(pr, "amplitude_par_division", 4); pr.Fermer();

        ObjetStrict st = f.Objet("stade"); st.Texte("regle");
        double elast = st.Nombre("elasticite_population"); var effets = NombresListe(st, "effets_division", 3);
        if (effets.Any(e => !(e > 0))) throw st.Erreur("effets_division", "Attendu : trois nombres plus grands que zéro.");
        int arrondi = EntierEntre(st, "arrondi", 1, 100000), plancher = EntierEntre(st, "plancher", 0, 1000000);
        var planchers = new List<(string, int)>();
        foreach (ObjetStrict p in st.ListeDObjets("planchers_par_pays")) { planchers.Add((p.Texte("pays"), EntierEntre(p, "plancher", 0, 1000000))); p.Fermer(); }
        string formeStade = st.Texte("forme_nom");
        if (!formeStade.Contains("{V}")) throw st.Erreur("forme_nom", "Attendu : un texte qui contient {V} (la ville). Exemple : \"Stade de {V}\".");
        st.Fermer();

        ObjetStrict stg = f.Objet("strategie"); stg.Texte("regle");
        double cA = NombreEntre(stg, "centile_acheteur", 0, 1), cF = NombreEntre(stg, "centile_formateur", 0, 1); stg.Fermer();

        ObjetStrict eff = f.Objet("effectif"); eff.Texte("regle");
        var sousPostes = new List<(string, string)>();
        foreach (ObjetStrict sp in eff.ListeDObjets("sous_postes")) { sousPostes.Add((sp.Texte("sous_poste"), sp.TexteParmi("groupe", new[] { "G", "D", "M", "A" }))); sp.Fermer(); }
        var effectif = Composition(eff, "composition", sousPostes);
        string supplement = eff.TexteParmi("supplement_premiere_division", sousPostes.Select(s => s.Item1).ToArray());
        var jeunes = Composition(eff, "jeunes", sousPostes);
        eff.Fermer();

        ObjetStrict age = f.Objet("age"); age.Texte("regle");
        double sAge = NombreEntre(age, "sigma", 0, 20), sAgeC = NombreEntre(age, "sigma_club", 0, 20);
        int aMin = EntierEntre(age, "min", 14, 50), aMax = EntierEntre(age, "max", 14, 50), jMin = EntierEntre(age, "jeunes_min", 14, 50), jMax = EntierEntre(age, "jeunes_max", 14, 50); age.Fermer();
        if (aMin > aMax || jMin > jMax) throw age.Erreur("min", "Attendu : chaque min inférieur ou égal à son max.");

        ObjetStrict nj = f.Objet("niveau_joueur"); nj.Texte("regle");
        var niveauJ = new LoiCoupee(0, NombreEntre(nj, "sigma", 0, 50), nj.Nombre("min"), nj.Nombre("max")); nj.Fermer();

        ObjetStrict mg = f.Objet("marge"); mg.Texte("regle");
        int pivot = EntierEntre(mg, "age_pivot", 14, 50); double pente = NombreEntre(mg, "pente", 0, 20), plafondMax = NombreEntre(mg, "plafond_max", 1, 99); mg.Fermer();

        ObjetStrict pj = f.Objet("plafond_jeunes"); pj.Texte("regle");
        var plafondJ = new LoiCoupee(pj.Nombre("decalage"), NombreEntre(pj, "sigma", 0, 50), pj.Nombre("min"), pj.Nombre("max")); pj.Fermer();

        ObjetStrict at = f.Objet("attributs"); at.Texte("regle");
        var attributs = Textes(at, "ordre");
        double bruitA = NombreEntre(at, "bruit", 0, 50); int atMin = EntierEntre(at, "min", 0, 100), atMax = EntierEntre(at, "max", 0, 100); at.Fermer();

        var groupes = new List<Groupe>();
        foreach (ObjetStrict g in f.ListeDObjets("groupes"))
        {
            string nom = g.TexteParmi("groupe", new[] { "G", "D", "M", "A" });
            double ecartAge = g.Nombre("ecart_age"), tMoy = g.Nombre("taille_moyenne"), tSig = NombreEntre(g, "taille_sigma", 0, 50), fEtr = NombreEntre(g, "facteur_etrangers", 0, 10);
            ObjetStrict dec = g.Objet("decalages");
            var decalages = new List<double?>();
            foreach (string a in attributs) decalages.Add(dec.EstNul(a) ? null : dec.Nombre(a));
            dec.Fermer();
            var cles = Textes(g, "cles", 1);
            foreach (string c in cles)
            {
                int k = attributs.ToList().IndexOf(c);
                if (k < 0 || decalages[k] == null) throw g.Erreur("cles", $"La clé « {c} » doit être un attribut de « attributs → ordre » avec un décalage non nul (null = attribut absent du poste).");
            }
            g.Fermer();
            double moyenne = cles.Sum(c => decalages[attributs.ToList().IndexOf(c)]!.Value) / cles.Count;
            groupes.Add(new Groupe(nom, ecartAge, tMoy, tSig, fEtr, decalages, cles) { MoyenneDesCles = moyenne });
        }
        foreach (var (sp, g) in sousPostes)
            if (!groupes.Any(x => x.Nom == g)) throw f.Erreur("groupes", $"Le groupe « {g} » (sous-poste {sp}) n'est pas décrit.");

        ObjetStrict ta = f.Objet("taille"); ta.Texte("regle");
        double tMin = ta.Nombre("min"), tMax = ta.Nombre("max"); ta.Fermer();

        ObjetStrict pi = f.Objet("pied"); pi.Texte("regle");
        double pG = NombreEntre(pi, "part_gauchers", 0, 1), pA = NombreEntre(pi, "part_ambidextres", 0, 1);
        var pf = new LoiCoupee(pi.Nombre("pied_faible_moyenne"), NombreEntre(pi, "pied_faible_sigma", 0, 100), EntierEntre(pi, "pied_faible_min", 0, 100), EntierEntre(pi, "pied_faible_max", 0, 100)); pi.Fermer();

        ObjetStrict ca = f.Objet("caches"); ca.Texte("regle");
        LoiCoupee vp = Loi(ca.Objet("vitesse_progression")), al = Loi(ca.Objet("alea_annuel")), fr = Loi(ca.Objet("fragilite")), pro = Loi(ca.Objet("professionnalisme")), amb = Loi(ca.Objet("ambition")); ca.Fermer();

        ObjetStrict na = f.Objet("nationalite"); na.Texte("regle");
        double fRiche = NombreEntre(na, "facteur_pays_plus_riche", 0, 10); na.Fermer();

        ObjetStrict no = f.Objet("noms"); no.Texte("regle");
        int essais = EntierEntre(no, "essais", 1, 100000), anMin = EntierEntre(no, "annee_min", 1000, 3000), anMax = EntierEntre(no, "annee_max", 1000, 3000); no.Fermer();
        if (anMin > anMax) throw no.Erreur("annee_min", "Attendu : annee_min inférieure ou égale à annee_max.");

        ObjetStrict co = f.Objet("controle"); co.Texte("regle");
        int cMin = EntierEntre(co, "clubs_min", 0, 1000000), cMax = EntierEntre(co, "clubs_max", 0, 1000000), jjMin = EntierEntre(co, "joueurs_min", 0, 10000000), jjMax = EntierEntre(co, "joueurs_max", 0, 10000000), cDiv = EntierEntre(co, "clubs_par_division_min", 2, 1000); co.Fermer();
        f.Fermer();

        return new ReglagesDuMonde
        {
            GraineParDefaut = graine,
            SigmaVille = sigmaVille, BruitDeRang = bruitDeRang,
            ExposantsDivisions = expo, PoidsVille = poidsVille, BruitInitial = bruitInitial,
            NiveauBase = baseN, Beta = beta, RevenuRef = revRef, BruitNiveau = bruitN,
            Saisons = saisons, Eta = eta, Rappel = rappel, BruitAnnuel = bruitAnnuel, BruitCoupe = bruitCoupe,
            PrestigeDepart = pDep, PrestigePente = pPente, PrestigeMemoire = pMem, PrestigeBase = pBase, PrestigeAmplitude = pAmp,
            ElasticitePopulation = elast, EffetsDivision = effets, ArrondiCapacite = arrondi, PlancherCapacite = plancher, PlanchersParPays = planchers, FormeNomStade = formeStade,
            CentileAcheteur = cA, CentileFormateur = cF,
            Effectif = effectif, SupplementPremiereDivision = supplement, Jeunes = jeunes, SousPostes = sousPostes,
            SigmaAge = sAge, SigmaAgeClub = sAgeC, AgeMin = aMin, AgeMax = aMax, AgeJeunesMin = jMin, AgeJeunesMax = jMax,
            NiveauJoueur = niveauJ, AgePivot = pivot, PenteMarge = pente, PlafondMax = plafondMax, PlafondJeunes = plafondJ,
            Attributs = attributs, BruitAttribut = bruitA, AttributMin = atMin, AttributMax = atMax, Groupes = groupes,
            TailleMin = tMin, TailleMax = tMax, PartGauchers = pG, PartAmbidextres = pA, PiedFaible = pf,
            VitesseProgression = vp, AleaAnnuel = al, Fragilite = fr, Professionnalisme = pro, Ambition = amb,
            FacteurPaysPlusRiche = fRiche, EssaisDeNoms = essais, AnneeMin = anMin, AnneeMax = anMax,
            ClubsMin = cMin, ClubsMax = cMax, JoueursMin = jjMin, JoueursMax = jjMax, ClubsParDivisionMin = cDiv,
        };
    }

    // ---------------------------------------------------------------- noms.json

    private static IReadOnlyList<Culture> LireNoms(ObjetStrict f)
    {
        // Ce fichier, écrit par la Conception, porte « version » (et pas « version_format ») : on le lit tel quel.
        long version = f.Entier("version");
        if (version != 1) throw f.Erreur("version", $"Attendu : 1. Le fichier contient {version}. Ce programme ne sait lire que la version 1.");
        f.Texte("note");
        ObjetStrict cu = f.Objet("cultures");
        var cultures = new List<Culture>();
        foreach (string nom in cu.Cles)
        {
            ObjetStrict c = cu.Objet(nom);
            var culture = new Culture(nom, Textes(c, "prenoms"), Textes(c, "racines_noms"), Textes(c, "suffixes_noms"),
                Textes(c, "racines_lieux"), Textes(c, "suffixes_lieux"), Textes(c, "formes_club"));
            foreach (string forme in culture.FormesClub)
                if (!forme.Contains("{L}")) throw c.Erreur("formes_club", $"La forme « {forme} » ne contient pas {{L}} (le lieu). Exemple : \"{{L}} Town\".");
            c.Fermer();
            cultures.Add(culture);
        }
        cu.Fermer();
        f.Fermer();
        return cultures;
    }

    // ---------------------------------------------------------------- pays.json

    private static IReadOnlyList<Pays> LirePays(ObjetStrict f, IReadOnlyList<Culture> cultures, ReglagesDuMonde r)
    {
        f.ExigerVersion(1);
        f.Texte("note");
        var liste = new List<Pays>();
        foreach (ObjetStrict p in f.ListeDObjets("pays"))
        {
            string id = p.Texte("id");
            if (id.Length != 3 || !id.All(ch => ch >= 'A' && ch <= 'Z')) throw p.Erreur("id", $"Attendu : trois lettres majuscules (exemple : \"AUR\"). Le fichier contient « {id} ».");
            if (liste.Any(x => x.Id == id)) throw p.Erreur("id", $"L'identifiant « {id} » est déjà pris par un autre pays.");
            string nom = p.Texte("nom");
            string culture = p.TexteParmi("culture", cultures.Select(c => c.Nom).ToArray());
            Valeur dv = p.Brut("divisions");
            if (dv.Sorte != SorteDeValeur.Liste || dv.Elements.Count < 2 || dv.Elements.Count > 4 || dv.Elements.Any(e => e.Sorte != SorteDeValeur.Entier))
                throw p.Erreur("divisions", "Attendu : une liste de 2 à 4 nombres entiers (clubs par division, de la 1re à la dernière). Exemple : [20, 22, 20].");
            int[] divisions = dv.Elements.Select(e => (int)e.EnEntier()).ToArray();
            if (divisions.Any(d => d < r.ClubsParDivisionMin))
                throw p.Erreur("divisions", $"Une division a moins de {r.ClubsParDivisionMin} clubs : refusé (spécification du monde, « Cas limites »).");
            double r1 = NombreEntre(p, "r1", 1e-6, 1e9), rapport = NombreEntre(p, "rapport_d1_d2", 1.0, 1000);
            ObjetStrict g = p.Objet("geants");
            int ng = EntierEntre(g, "nombre", 0, divisions[0]); double fg = NombreEntre(g, "facteur", 1e-6, 1000); g.Fermer();
            double pe = NombreEntre(p, "part_etrangers", 0, 1), age = NombreEntre(p, "age_moyen", 16, 40), rem = NombreEntre(p, "remplissage", 0.01, 1);
            double aff = NombreEntre(p, "affluence_d1", 0, 1e7), tp = NombreEntre(p, "taille_pays", -20, 20), tal = NombreEntre(p, "talent_local", -50, 50);
            double sal = NombreEntre(p, "ratio_salaires", 0, 5);
            int montees = EntierEntre(p, "montees", 1, 100);
            if (2 * montees > divisions.Min()) throw p.Erreur("montees", $"Avec {montees} montées et autant de descentes, la plus petite division ({divisions.Min()} clubs) n'a plus assez de clubs.");
            double hab = NombreEntre(p, "habitants_ref", 1, 1e9);
            p.Fermer();
            liste.Add(new Pays(id, nom, culture, divisions, r1, rapport, ng, fg, pe, age, rem, aff, tp, tal, sal, montees, hab));
        }
        f.Fermer();
        if (liste.Count == 0) throw f.Erreur("pays", "Attendu : au moins un pays.");
        int clubs = liste.Sum(p => p.NombreDeClubs);
        long joueurs = liste.Sum(p => (long)p.NombreDeClubs * (r.Effectif.Count + r.Jeunes.Count) + p.Divisions[0]);
        if (clubs < r.ClubsMin || clubs > r.ClubsMax)
            throw f.Erreur("pays", $"Le monde aurait {clubs} clubs : il en faut de {r.ClubsMin} à {r.ClubsMax} (spécification du monde, « Cas limites »). Change les tailles de division.");
        if (joueurs < r.JoueursMin || joueurs > r.JoueursMax)
            throw f.Erreur("pays", $"Le monde aurait {joueurs} joueurs : il en faut de {r.JoueursMin} à {r.JoueursMax} (spécification du monde, « Cas limites »). Change les tailles de division.");
        return liste;
    }
}

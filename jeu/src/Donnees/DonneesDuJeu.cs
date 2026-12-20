using Jeu.Noyau;

namespace Jeu.Donnees;

public sealed record ParDefautLu(string Moteur, string Scenario);

public sealed record ReglageLu(string Nom, double Valeur, string Unite, string Mecanisme);

public sealed record ReglagesLus(string Fichier, string Moteur, IReadOnlyList<ReglageLu> Valeurs);

public sealed record ScenarioLu(
    string Fichier, string Nom, string Moteur,
    string EquipeA, string TactiqueA, string EquipeB, string TactiqueB,
    long LongueurDuTerrainCm, long LargeurDuTerrainCm, Valeur AutresConditions);

public sealed record JoueurLu(int Numero, Valeur Qualites);

/// <summary>
/// « Composition » : pour chaque emplacement de 1 à 11 (case 0 = emplacement 1), le numéro du joueur
/// qui l'occupe. Rien pour le moteur factice, dont les équipes n'ont pas d'emplacements.
/// </summary>
public sealed record EquipeLue(string Fichier, string Nom, IReadOnlyList<JoueurLu> Joueurs, IReadOnlyList<int>? Composition = null);

public sealed record TactiqueLue(string Fichier, string Nom, Valeur Reglages);

/// <summary>
/// Les fichiers ouverts de jeu/donnees/. Ce module sait où ils sont rangés et les lit strictement.
/// Il ne connaît aucun moteur : ce que chaque moteur attend (noms des réglages, clés tactiques)
/// lui est donné par l'appelant.
/// </summary>
public sealed class DonneesDuJeu
{
    public const string FichierParDefaut = "donnees/par-defaut.json";
    private const long Version = 1;

    // Le moteur factice range tout ce qui ne sert qu'à lui dans un seul dossier (plan technique, « Arborescence »).
    private const string MoteurFactice = "factice";
    private const string DossierFactice = "donnees/factice";

    private readonly string _racine;

    public DonneesDuJeu(string racineDuJeu) { _racine = racineDuJeu; }

    public ParDefautLu LireParDefaut()
    {
        ObjetStrict o = ObjetStrict.LireFichier(_racine, FichierParDefaut, "le moteur et le scénario pris quand la commande n'en nomme pas");
        o.ExigerVersion(Version);
        var lu = new ParDefautLu(o.Texte("moteur"), o.Texte("scenario"));
        o.Fermer();
        return lu;
    }

    public string FichierDesReglages(string moteur) =>
        moteur == MoteurFactice ? DossierFactice + "/reglages.json" : $"donnees/reglages/{moteur}.json";

    private string FichierDuScenario(string moteur, string nom) =>
        moteur == MoteurFactice ? $"{DossierFactice}/scenario-{nom}.json" : $"donnees/scenarios/{nom}.json";

    private string FichierDEquipe(string moteur, string nom) =>
        moteur == MoteurFactice ? $"{DossierFactice}/{nom}.json" : $"donnees/equipes/{nom}.json";

    private string FichierDeTactique(string moteur, string nom) =>
        moteur == MoteurFactice ? $"{DossierFactice}/{nom}.json" : $"donnees/tactiques/{nom}.json";

    /// <summary>Les noms des scénarios disponibles pour un moteur, rangés par ordre alphabétique.</summary>
    public IReadOnlyList<string> Scenarios(string moteur)
    {
        string dossier = moteur == MoteurFactice ? DossierFactice : "donnees/scenarios";
        string prefixe = moteur == MoteurFactice ? "scenario-" : "";
        string complet = Path.Combine(_racine, dossier.Replace('/', Path.DirectorySeparatorChar));
        if (!Directory.Exists(complet)) return Array.Empty<string>();
        return Directory.GetFiles(complet, prefixe + "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f)!.Substring(prefixe.Length))
            .Where(EstUnNomSimple)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>Un nom de fichier sans dossier ni point : lettres sans accent, chiffres, tirets.</summary>
    public static bool EstUnNomSimple(string nom)
    {
        if (nom.Length == 0) return false;
        foreach (char c in nom)
        {
            bool admis = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_';
            if (!admis) return false;
        }
        return true;
    }

    /// <summary>
    /// Lit le fichier de réglages d'un moteur. « demandes » est la liste des noms que le moteur
    /// demandera : un nom en trop ou en moins dans le fichier arrête tout.
    /// </summary>
    public ReglagesLus LireReglages(string moteur, IReadOnlyList<string> demandes)
    {
        string fichier = FichierDesReglages(moteur);
        ObjetStrict o = ObjetStrict.LireFichier(_racine, fichier, $"les valeurs de réglage du moteur « {moteur} »");
        o.ExigerVersion(Version);
        string moteurEcrit = o.Texte("moteur");
        if (moteurEcrit != moteur)
            throw o.Erreur("moteur", $"Attendu : « {moteur} ». Le fichier contient « {moteurEcrit} ».");
        ObjetStrict valeurs = o.Objet("valeurs");
        var lus = new List<ReglageLu>();
        foreach (string nom in demandes)
        {
            // Une valeur de réglage manquante : le message dit sa forme, celle des valeurs voisines du fichier.
            ObjetStrict v = valeurs.Objet(nom,
                $"la valeur de réglage « {nom} », que le moteur « {moteur} » exige, écrite comme ses voisines : " +
                "{ \"valeur\": un nombre, \"unite\": \"…\", \"mecanisme\": \"…\" }");
            lus.Add(new ReglageLu(nom, v.Nombre("valeur"), v.Texte("unite"), v.Texte("mecanisme")));
            v.Fermer();
        }
        valeurs.Fermer();
        o.Fermer();
        return new ReglagesLus(fichier, moteur, lus);
    }

    /// <summary>
    /// Le dossier des scénarios d'outil de mesure (chantier 0 de l'audit du 2026-12-20) : même format que donnees/scenarios/,
    /// mais à part, pour que « ./simu lot » (les treize scénarios des seuils) ne les voie pas.
    /// </summary>
    public const string DossierDesScenariosDeMesure = "donnees/mesure";

    /// <summary>Les noms des scénarios de mesure du moteur à agents, par ordre alphabétique.</summary>
    public IReadOnlyList<string> ScenariosDeMesure()
    {
        string complet = Path.Combine(_racine, DossierDesScenariosDeMesure.Replace('/', Path.DirectorySeparatorChar));
        if (!Directory.Exists(complet)) return Array.Empty<string>();
        return Directory.GetFiles(complet, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f)!)
            .Where(EstUnNomSimple)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
    }

    public ScenarioLu LireScenarioDeMesure(string moteur, string nom) =>
        LireScenarioDuFichier($"{DossierDesScenariosDeMesure}/{nom}.json", moteur, nom);

    public ScenarioLu LireScenario(string moteur, string nom) =>
        LireScenarioDuFichier(FichierDuScenario(moteur, nom), moteur, nom);

    private ScenarioLu LireScenarioDuFichier(string fichier, string moteur, string nom)
    {
        ObjetStrict o = ObjetStrict.LireFichier(_racine, fichier, $"le scénario « {nom} » (qui joue contre qui, avec quelles tactiques)");
        o.ExigerVersion(Version);
        string nomEcrit = o.Texte("nom");
        if (nomEcrit != nom)
            throw o.Erreur("nom", $"Attendu : « {nom} », comme le nom du fichier. Le fichier contient « {nomEcrit} ».");
        string moteurEcrit = o.Texte("moteur");
        if (moteurEcrit != moteur)
            throw o.Erreur("moteur", $"Attendu : « {moteur} ». Le fichier contient « {moteurEcrit} » : ce scénario n'est pas fait pour ce moteur.");

        ObjetStrict equipes = o.Objet("equipes");
        ObjetStrict a = equipes.Objet("A");
        ObjetStrict b = equipes.Objet("B");
        string equipeA = NomDeFichier(a, "equipe"), tactiqueA = NomDeFichier(a, "tactique");
        string equipeB = NomDeFichier(b, "equipe"), tactiqueB = NomDeFichier(b, "tactique");
        a.Fermer();
        b.Fermer();
        equipes.Fermer();

        ObjetStrict conditions = o.Objet("conditions");
        ObjetStrict terrain = conditions.Objet("terrain");
        long longueur = Longueur(terrain, "longueur");
        long largeur = Longueur(terrain, "largeur");
        terrain.Fermer();
        conditions.Fermer();
        o.Fermer();

        // Pelouse, météo, arbitre : neutres pour l'instant, donc aucune autre clé n'est admise.
        return new ScenarioLu(fichier, nom, moteur, equipeA, tactiqueA, equipeB, tactiqueB, longueur, largeur, Valeur.ObjetVide);
    }

    private static string NomDeFichier(ObjetStrict o, string cle)
    {
        string nom = o.Texte(cle);
        if (!EstUnNomSimple(nom))
            throw o.Erreur(cle, $"Attendu : un nom de fichier sans dossier ni « .json » (lettres minuscules sans accent, chiffres, tirets). Le fichier contient « {nom} ».");
        return nom;
    }

    private static long Longueur(ObjetStrict o, string cle)
    {
        double metres = o.Nombre(cle);
        if (!(metres > 0.0 && metres <= 1000.0))
            throw o.Erreur(cle, "Attendu : une longueur en mètres, plus grande que zéro et d'au plus 1000.");
        return Geometrie.EnCentimetres(metres);
    }

    public EquipeLue LireEquipe(string moteur, string nom)
    {
        if (moteur != MoteurFactice) return LectureDesEquipes.Lire(_racine, FichierDEquipe(moteur, nom), nom);

        string fichier = FichierDEquipe(moteur, nom);
        ObjetStrict o = ObjetStrict.LireFichier(_racine, fichier, $"l'équipe d'essai « {nom} »");
        o.ExigerVersion(Version);
        string nomDEquipe = o.Texte("nom");
        var joueurs = new List<JoueurLu>();
        foreach (ObjetStrict j in o.ListeDObjets("joueurs"))
        {
            long numero = j.Entier("numero");
            if (numero < 1 || numero > 99)
                throw j.Erreur("numero", "Attendu : un numéro entre 1 et 99.");
            if (joueurs.Any(x => x.Numero == numero))
                throw j.Erreur("numero", $"Le numéro {numero} est porté par deux joueurs de la même équipe.");
            j.Fermer();
            // Les joueurs du moteur factice n'ont pas de qualités : aucune autre clé n'est admise.
            joueurs.Add(new JoueurLu((int)numero, Valeur.ObjetVide));
        }
        o.Fermer();
        return new EquipeLue(fichier, nomDEquipe, joueurs);
    }

    /// <summary>Lit une situation de test (plan 0.4, demande 4) : voir <see cref="LectureDesSituations"/>.</summary>
    public SituationLue LireSituation(string nom)
    {
        if (!EstUnNomSimple(nom))
            throw new ErreurDeDonnees(
                $"Nom de situation refusé : « {nom} ».\nUn nom de situation s'écrit sans dossier ni « .json » : lettres minuscules sans accent, chiffres, tirets. Exemple : course");
        return LectureDesSituations.Lire(_racine, $"{DossierDesSituations}/{nom}.json", nom);
    }

    public const string DossierDesSituations = "donnees/situations";

    /// <summary>Les noms des situations de test, rangés par ordre alphabétique.</summary>
    public IReadOnlyList<string> Situations()
    {
        string complet = Path.Combine(_racine, DossierDesSituations.Replace('/', Path.DirectorySeparatorChar));
        if (!Directory.Exists(complet)) return Array.Empty<string>();
        return Directory.GetFiles(complet, "*.json")
            .Select(f => Path.GetFileNameWithoutExtension(f)!)
            .Where(EstUnNomSimple)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>Lit une tactique de donnees/tactiques/ au format de la spécification : voir <see cref="LectureDesTactiques"/>.</summary>
    public TactiqueLue LireTactique(string nom)
    {
        if (!EstUnNomSimple(nom))
            throw new ErreurDeDonnees(
                $"Nom de tactique refusé : « {nom} ».\nUn nom de tactique s'écrit sans dossier ni « .json » : lettres minuscules sans accent, chiffres, tirets. Exemple : base-442");
        return LectureDesTactiques.Lire(_racine, $"donnees/tactiques/{nom}.json", nom);
    }

    /// <summary>
    /// Lit une tactique. « clesConnues » : toutes les clés que le moteur connaît, lues ou non.
    /// Elles sont toutes obligatoires ; la valeur d'une clé peut être « null ». La forme des valeurs
    /// n'est pas contrôlée ici : elle est fixée par la spécification, et c'est le moteur qui la lit.
    /// </summary>
    public TactiqueLue LireTactique(string moteur, string nom, IReadOnlyList<string> clesConnues)
    {
        // Hors moteur factice, la forme d'une tactique est celle de la spécification (tâche 1.0c) :
        // la lecture stricte la contrôle entièrement, « clesConnues » ne sert qu'au moteur factice.
        if (moteur != MoteurFactice) return LireTactique(nom);

        string fichier = FichierDeTactique(moteur, nom);
        ObjetStrict o = ObjetStrict.LireFichier(_racine, fichier, $"la tactique d'essai « {nom} »");
        o.ExigerVersion(Version);
        string nomEcrit = o.Texte("nom");
        ObjetStrict reglages = o.Objet("reglages");
        var champs = new List<Champ>();
        foreach (string cle in clesConnues) champs.Add(new Champ(cle, reglages.Brut(cle)));
        reglages.Fermer();
        o.Fermer();
        return new TactiqueLue(fichier, nomEcrit, Valeur.Objet(champs));
    }
}

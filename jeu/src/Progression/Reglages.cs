using Jeu.Donnees;
using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>Les thèmes d'un créneau d'entraînement (chapitre 9 ; la spec en code 8, P15).</summary>
public enum Theme { Repos, Recuperation, Technique, PlanPrincipal, PlanDeRechange, CoupsDePiedArretes, Opposition, Physique }

/// <summary>Les intensités d'un créneau (P15).</summary>
public enum Intensite { Legere, Normale, Forte }

/// <summary>Le traitement possible d'une blessure grave (P43).</summary>
public enum Traitement { Aucun, OperationSeule, OperationOuRepos }

public enum Gravite { Legere, Moyenne, Grave }

/// <summary>Une ligne du catalogue des blessures (P35). « Part » en pour cent.</summary>
public sealed record TypeDeBlessure(
    int Indice, string Id, string Nom, double Part, double Mediane, double Min, double Max,
    double KRecidive, double JoursEnPlusSiRecidive, bool Muscle, bool MalusAge, Traitement Traitement, Gravite Gravite);

/// <summary>
/// Les onze interrupteurs de P4, un par bloc. Éteint = le bloc ne change rien. Tous éteints dans le fichier de réglages
/// (consigne du CTO, 2026-12-21) ; une commande ou un test les allume pour une simulation, jamais pour le jeu.
/// </summary>
public sealed record Interrupteurs(
    bool CourbeAge, bool Alea, bool Maturite, bool Entrainement, bool TempsDeJeu, bool Fatigue, bool Forme,
    bool Blessures, bool Recidive, bool RetourAnticipe, bool Operation)
{
    /// <summary>Les noms du fichier de réglages, dans l'ordre de P4.</summary>
    public static readonly string[] Noms =
    {
        "p_courbe_age", "p_alea", "p_maturite", "p_entrainement", "p_temps_de_jeu", "p_fatigue", "p_forme",
        "p_blessures", "p_recidive", "p_retour_anticipe", "p_operation",
    };

    public static readonly Interrupteurs ToutEteint = new(false, false, false, false, false, false, false, false, false, false, false);

    public bool[] EnListe() => new[] { CourbeAge, Alea, Maturite, Entrainement, TempsDeJeu, Fatigue, Forme, Blessures, Recidive, RetourAnticipe, Operation };

    public static Interrupteurs DeListe(IReadOnlyList<bool> b) => new(b[0], b[1], b[2], b[3], b[4], b[5], b[6], b[7], b[8], b[9], b[10]);

    /// <summary>Les mêmes, avec ces blocs allumés (noms de P4). Un nom inconnu est refusé.</summary>
    public Interrupteurs Avec(params string[] noms)
    {
        bool[] b = EnListe();
        foreach (string n in noms)
        {
            int i = Array.IndexOf(Noms, n);
            if (i < 0) throw new ArgumentException($"« {n} » n'est pas un interrupteur de la progression. Interrupteurs : {string.Join(", ", Noms)}.");
            b[i] = true;
        }
        return DeListe(b);
    }

    public IEnumerable<string> Allumes() => Noms.Where((_, i) => EnListe()[i]);
}

/// <summary>
/// Toutes les valeurs chiffrées de la spec progression, lues dans donnees/reglages/progression.json. Aucune n'est dans
/// le code (P4 : « chaque valeur chiffrée ci-dessous est un réglage du fichier »). Lecture stricte : une clé inconnue,
/// manquante ou du mauvais type arrête tout, avec un message en français qui nomme le fichier et la clé.
/// </summary>
public sealed class ReglagesDeProgression
{
    public const string Fichier = "donnees/reglages/progression.json";

    private readonly SortedDictionary<string, Valeur> _valeurs = new(StringComparer.Ordinal);
    private readonly List<string> _lues = new();
    private readonly string _fichier;

    public Interrupteurs Interrupteurs { get; private set; } = Interrupteurs.ToutEteint;
    public IReadOnlyList<TypeDeBlessure> Catalogue { get; private set; } = Array.Empty<TypeDeBlessure>();

    // Courbe (P5 à P10)
    public double[] AgesDeTranche { get; private set; } = Array.Empty<double>();
    public double[][] Courbe { get; private set; } = Array.Empty<double[]>();
    public double AgeCourbeMin, SemainesParAn, GardienAgeDebut, GardienDecalageMax, MaturiteAgeFin, MaturiteDuree, LargeurFrein;
    // Aléa (P11)
    public double AleaPoidsCommun, AleaPoidsPropre, AleaTroncature;
    // Formule (P13)
    public double DeclinBase, DeclinPente, ProBase, ProPente;
    // Entraînement (P15 à P19)
    public double[] ChargeTheme = new double[8], ChargeIntensite = new double[3];
    /// <summary>[thème, groupe] ; groupes : 0 = VIT et ENDU, 1 = TECH, 2 = MENT.</summary>
    public double[,] PoidsTheme = new double[8, 3];
    public IReadOnlyList<IReadOnlyList<string>> SemaineDeReference { get; private set; } = Array.Empty<IReadOnlyList<string>>();
    public double EPlancher, EPlafond, AxeBonus, AxePlafond, AxeChargeSemaine, PresenceManager, CoachMin, CoachMax;
    public int MaxCreneauxSemaine, MaxCreneauxJour, MaxOppositions;
    // Temps de jeu (P20)
    public double MinutesAgeMax, MAZero, Seuil1, MSeuil1, Seuil2, MSeuil2, PoidsReserve, MinutesParMatch;
    // Aisance, pied faible (P21, P22)
    public double AisanceSemainesParPoint, AisancePlafond, PiedFaibleGainParAn, PiedFaibleAgeMax;
    // Blessure d'une séance (P23)
    public double[] BlessureIntensite = new double[3];
    public double BlessureOpposition;
    // Fatigue, forme (P24 à P28)
    public double FatigueRecup, FatigueRecupRepos, FatigueProBase, FatigueProPente, FatigueGainParUa;
    public double ChargeMatchBase, ChargeMatchPressing, ChargeMatchTempo, ChargeMatchRotation;
    public double FondBaisse, FondBaisseRepos, FondGainParUa, FondPartDansFe;
    public double SeuilFe, EtendueFe, MalusPhysique, MalusMental, FormeDiviseur, MalusVitesseRetour;
    public double FormeMemoire, FormePoidsRythme, FormeAmpleur, FormeCentre, FormeMinutesPleines, FormeJoursRythme, FormeEcartType, FormeBorne;
    // Blessures (P32 à P44)
    public double TauxMatch, TauxEntrainement, DureeSeance, MalusFatigue, DensiteJours, DensiteCoef, AgeDebut, AgeBase, AgePlafond;
    public double DureeSigma, DureeTroncature, DureeProBase, DureeProPente, FenetreRecidive, PlausibiliteMin, PlausibiliteMax;
    public double DiagSigmaBase, DiagSigmaPente, DiagLargeurBase, DiagLargeurPente, DiagMinimumJours, JoursParSemaine;
    public double RetourFMin, RetourCoef, RetourCoefJours, MotRetourFaible, MotRetourNet, OperationDureeRepos, OperationKRepos;
    public double SeuilLeger, SeuilGrave, IaSeuilRetour;
    // Ce que le joueur voit
    public double MotFatigueCorrect, MotFatigueFatigue, MotFatigueABout, MotFatigueBruit, MotFatigueJoursAvantMatch;
    public double MotProgNettement, MotProgProgresse, MotProgDecline, MotProgBruit;
    public double DefautProfessionnalisme, DefautFragilite;

    public static readonly string[] NomsDesThemes =
        { "repos", "recuperation", "technique", "plan_principal", "plan_de_rechange", "coups_de_pied_arretes", "opposition", "physique" };
    public static readonly string[] NomsDesIntensites = { "legere", "normale", "forte" };
    private static readonly string[] NomsDesGroupes = { "vit_endu", "tech", "ment" };

    /// <summary>Lit le fichier de réglages de la progression, depuis le dossier jeu/.</summary>
    public static ReglagesDeProgression Lire(string racineDuJeu) =>
        new(ObjetStrict.LireFichier(racineDuJeu, Fichier, "les réglages de la progression des joueurs (specs/progression/01-regles-progression.md)"));

    private ReglagesDeProgression(ObjetStrict racine)
    {
        _fichier = racine.Fichier;
        racine.ExigerVersion(1);
        racine.Texte("domaine");
        racine.Texte("source");
        ObjetStrict inter = racine.Objet("interrupteurs");
        Interrupteurs = Interrupteurs.DeListe(Interrupteurs.Noms.Select(inter.Booleen).ToArray());
        inter.Fermer();

        ObjetStrict valeurs = racine.Objet("valeurs");
        foreach (string cle in valeurs.Cles)
        {
            ObjetStrict v = valeurs.Objet(cle);
            _valeurs[cle] = v.Brut("valeur");
            v.Texte("unite");
            v.Texte("mecanisme");
            v.Fermer();
        }
        valeurs.Fermer();
        LireLesValeurs();
        foreach (string cle in _valeurs.Keys)
            if (!_lues.Contains(cle))
                throw new ErreurDeDonnees($"Clé inconnue dans {_fichier} : « valeurs → {cle} »\nAucune règle de la progression ne lit cette valeur. Corrige le nom de la clé ou retire-la, puis relance.");

        var catalogue = new List<TypeDeBlessure>();
        foreach (ObjetStrict b in racine.ListeDObjets("catalogue_des_blessures"))
        {
            double mediane = b.Nombre("mediane");
            Gravite g = mediane <= SeuilLeger ? Gravite.Legere : mediane > SeuilGrave ? Gravite.Grave : Gravite.Moyenne;
            string t = b.TexteParmi("traitement", new[] { "aucun", "operation_seule", "operation_ou_repos" });
            var type = new TypeDeBlessure(catalogue.Count, b.Texte("id"), b.Texte("nom"), b.Nombre("part"), mediane, b.Nombre("min"), b.Nombre("max"),
                b.Nombre("k_recidive"), b.Nombre("jours_en_plus_si_recidive"), b.Booleen("muscle"), b.Booleen("malus_age"),
                t == "aucun" ? Traitement.Aucun : t == "operation_seule" ? Traitement.OperationSeule : Traitement.OperationOuRepos, g);
            b.Fermer();
            if (catalogue.Any(c => c.Id == type.Id))
                throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier} : la blessure « {type.Id} » est écrite deux fois dans catalogue_des_blessures.");
            if (!(type.Min <= type.Mediane && type.Mediane <= type.Max))
                throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier} : la blessure « {type.Id} » doit avoir min ≤ médiane ≤ max.");
            catalogue.Add(type);
        }
        double somme = catalogue.Sum(c => c.Part);
        if (Maths.Absolu(somme - 100.0) > 1e-6)
            throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier} : la somme des parts du catalogue des blessures vaut {somme:0.###} au lieu de 100 (P35).");
        Catalogue = catalogue;
        racine.Fermer();
    }

    private Valeur Brut(string nom)
    {
        if (!_lues.Contains(nom)) _lues.Add(nom);
        return _valeurs.TryGetValue(nom, out Valeur? v)
            ? v
            : throw new ErreurDeDonnees($"Clé manquante dans {_fichier} : « valeurs → {nom} »\nAjoute cette valeur (voir specs/progression/01-regles-progression.md), ou reprends le fichier d'origine du dépôt.");
    }

    private double N(string nom)
    {
        Valeur v = Brut(nom);
        return v.EstNombre ? v.EnReel() : throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier}, clé « valeurs → {nom} → valeur »\nAttendu : un nombre (avec un point pour les décimales).");
    }

    private double[] Liste(string nom, int combien)
    {
        Valeur v = Brut(nom);
        if (v.Sorte != SorteDeValeur.Liste || v.Elements.Count != combien || v.Elements.Any(e => !e.EstNombre))
            throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier}, clé « valeurs → {nom} → valeur »\nAttendu : une liste de {combien} nombres entre crochets.");
        return v.Elements.Select(e => e.EnReel()).ToArray();
    }

    private void LireLesValeurs()
    {
        AgesDeTranche = Liste("courbe.ages_de_tranche", 11);
        Courbe = new[] { Liste("courbe.vit", 11), Liste("courbe.endu", 11), Liste("courbe.tech", 11), Liste("courbe.ment", 11) };
        AgeCourbeMin = N("courbe.age_courbe_min"); SemainesParAn = N("courbe.semaines_par_an");
        GardienAgeDebut = N("gardien.age_debut_decalage"); GardienDecalageMax = N("gardien.decalage_max");
        MaturiteAgeFin = N("maturite.age_fin"); MaturiteDuree = N("maturite.duree_effacement"); LargeurFrein = N("plafond.largeur_frein");
        AleaPoidsCommun = N("alea.poids_commun"); AleaPoidsPropre = N("alea.poids_propre"); AleaTroncature = N("alea.troncature");
        DeclinBase = N("declin.base"); DeclinPente = N("declin.pente_entrainement"); ProBase = N("pro.coef_base"); ProPente = N("pro.coef_pente");
        for (int t = 0; t < 8; t++)
        {
            ChargeTheme[t] = N("charge.theme." + NomsDesThemes[t]);
            for (int g = 0; g < 3; g++) PoidsTheme[t, g] = N($"entrainement.poids.{NomsDesThemes[t]}.{NomsDesGroupes[g]}");
        }
        for (int i = 0; i < 3; i++)
        {
            ChargeIntensite[i] = N("charge.intensite." + NomsDesIntensites[i]);
            BlessureIntensite[i] = N("blessure.coef_intensite." + NomsDesIntensites[i]);
        }
        Valeur semaine = Brut("entrainement.semaine_de_reference");
        string[] admis = NomsDesThemes.Append("match").ToArray();
        if (semaine.Sorte != SorteDeValeur.Liste || semaine.Elements.Count != 7
            || semaine.Elements.Any(j => j.Sorte != SorteDeValeur.Liste || j.Elements.Any(t => t.Sorte != SorteDeValeur.Texte || !admis.Contains(t.EnTexte()))))
            throw new ErreurDeDonnees($"Mauvaise valeur dans {_fichier}, clé « valeurs → entrainement.semaine_de_reference → valeur »\n" +
                $"Attendu : sept listes (lundi à dimanche) de thèmes pris parmi {string.Join(", ", admis)}.");
        SemaineDeReference = semaine.Elements.Select(j => (IReadOnlyList<string>)j.Elements.Select(t => t.EnTexte()).ToArray()).ToArray();
        EPlancher = N("entrainement.plancher"); EPlafond = N("entrainement.plafond"); AxeBonus = N("entrainement.axe_bonus");
        AxePlafond = N("entrainement.axe_plafond"); AxeChargeSemaine = N("entrainement.axe_charge_semaine");
        PresenceManager = N("entrainement.presence_manager"); CoachMin = N("entrainement.coef_coach_min"); CoachMax = N("entrainement.coef_coach_max");
        MaxCreneauxSemaine = (int)N("entrainement.max_creneaux_semaine"); MaxCreneauxJour = (int)N("entrainement.max_creneaux_jour");
        MaxOppositions = (int)N("entrainement.max_oppositions_semaine");
        MinutesAgeMax = N("minutes.age_max"); MAZero = N("minutes.m_a_zero"); Seuil1 = N("minutes.seuil_1"); MSeuil1 = N("minutes.m_seuil_1");
        Seuil2 = N("minutes.seuil_2"); MSeuil2 = N("minutes.m_seuil_2"); PoidsReserve = N("minutes.poids_reserve"); MinutesParMatch = N("minutes.par_match");
        AisanceSemainesParPoint = N("aisance.semaines_par_point"); AisancePlafond = N("aisance.plafond");
        PiedFaibleGainParAn = N("pied_faible.gain_par_an"); PiedFaibleAgeMax = N("pied_faible.age_max");
        BlessureOpposition = N("blessure.coef_opposition");
        FatigueRecup = N("fatigue.recuperation_base"); FatigueRecupRepos = N("fatigue.recuperation_repos");
        FatigueProBase = N("fatigue.pro_base"); FatigueProPente = N("fatigue.pro_pente"); FatigueGainParUa = N("fatigue.gain_par_ua");
        ChargeMatchBase = N("charge_match.base"); ChargeMatchPressing = N("charge_match.pressing");
        ChargeMatchTempo = N("charge_match.tempo"); ChargeMatchRotation = N("charge_match.rotation");
        FondBaisse = N("fond.baisse"); FondBaisseRepos = N("fond.baisse_repos"); FondGainParUa = N("fond.gain_par_ua"); FondPartDansFe = N("fond.part_dans_fe");
        SeuilFe = N("effectif.seuil_fe"); EtendueFe = N("effectif.etendue_fe"); MalusPhysique = N("effectif.malus_physique");
        MalusMental = N("effectif.malus_mental"); FormeDiviseur = N("effectif.forme_diviseur"); MalusVitesseRetour = N("effectif.malus_vitesse_retour");
        FormeMemoire = N("forme.memoire"); FormePoidsRythme = N("forme.poids_rythme"); FormeAmpleur = N("forme.ampleur_rythme");
        FormeCentre = N("forme.rythme_centre"); FormeMinutesPleines = N("forme.minutes_pleines"); FormeJoursRythme = N("forme.jours_rythme");
        FormeEcartType = N("forme.ecart_type"); FormeBorne = N("forme.borne");
        TauxMatch = N("blessure.taux_match"); TauxEntrainement = N("blessure.taux_entrainement"); DureeSeance = N("blessure.duree_seance");
        MalusFatigue = N("blessure.malus_fatigue"); DensiteJours = N("blessure.densite_jours"); DensiteCoef = N("blessure.densite_coef");
        AgeDebut = N("blessure.age_debut"); AgeBase = N("blessure.age_base"); AgePlafond = N("blessure.age_plafond");
        DureeSigma = N("duree.sigma"); DureeTroncature = N("duree.troncature"); DureeProBase = N("duree.pro_base"); DureeProPente = N("duree.pro_pente");
        FenetreRecidive = N("recidive.fenetre"); PlausibiliteMin = N("recidive.plausibilite_min"); PlausibiliteMax = N("recidive.plausibilite_max");
        DiagSigmaBase = N("diagnostic.sigma_base"); DiagSigmaPente = N("diagnostic.sigma_pente");
        DiagLargeurBase = N("diagnostic.largeur_base"); DiagLargeurPente = N("diagnostic.largeur_pente");
        DiagMinimumJours = N("diagnostic.minimum_jours"); JoursParSemaine = N("diagnostic.jours_par_semaine");
        RetourFMin = N("retour.f_min"); RetourCoef = N("retour.coef"); RetourCoefJours = N("retour.coef_jours_recidive");
        MotRetourFaible = N("mots_retour.seuil_faible"); MotRetourNet = N("mots_retour.seuil_net");
        OperationDureeRepos = N("operation.coef_duree_repos"); OperationKRepos = N("operation.coef_k_repos");
        SeuilLeger = N("gravite.seuil_leger"); SeuilGrave = N("gravite.seuil_grave"); IaSeuilRetour = N("ia.seuil_retour");
        MotFatigueCorrect = N("mots_fatigue.seuil_correct"); MotFatigueFatigue = N("mots_fatigue.seuil_fatigue");
        MotFatigueABout = N("mots_fatigue.seuil_a_bout"); MotFatigueBruit = N("mots_fatigue.bruit"); MotFatigueJoursAvantMatch = N("mots_fatigue.jours_avant_match");
        MotProgNettement = N("mots_progression.seuil_nettement"); MotProgProgresse = N("mots_progression.seuil_progresse");
        MotProgDecline = N("mots_progression.seuil_decline"); MotProgBruit = N("mots_progression.bruit");
        DefautProfessionnalisme = N("defauts.professionnalisme"); DefautFragilite = N("defauts.fragilite");
    }

    /// <summary>Une copie avec d'autres interrupteurs : pour une simulation de contrôle ou un test, jamais écrite dans le fichier.</summary>
    public ReglagesDeProgression AvecInterrupteurs(Interrupteurs i)
    {
        var copie = (ReglagesDeProgression)MemberwiseClone();
        copie.Interrupteurs = i;
        return copie;
    }

    private double[]? _references;

    /// <summary>REF de chaque attribut (P16), calculé une fois : il ne dépend que des réglages.</summary>
    public double[] ReferencesParAttribut() =>
        _references ??= Enumerable.Range(0, Attributs.Nombre).Select(a => TauxDEntrainement.Reference(this, a)).ToArray();

    public TypeDeBlessure Type(string id) =>
        Catalogue.FirstOrDefault(c => c.Id == id) ?? throw new ErreurDeDonnees($"Blessure inconnue : « {id} ». Elle n'est pas dans le catalogue de {Fichier} (cas limite : refusée au chargement).");

    public static int Groupe(Famille f) => f switch { Famille.Vit or Famille.Endu => 0, Famille.Tech => 1, _ => 2 };

    public static Theme ThemeParNom(string nom)
    {
        int i = Array.IndexOf(NomsDesThemes, nom);
        if (i < 0) throw new ArgumentException($"Thème inconnu : « {nom} ». Thèmes : {string.Join(", ", NomsDesThemes)}.");
        return (Theme)i;
    }
}

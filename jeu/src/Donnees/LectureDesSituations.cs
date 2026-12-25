using Jeu.Noyau;

namespace Jeu.Donnees;

/// <summary>
/// Une situation de test lue et contrôlée. « Depart » est ce qui entre dans le champ « depart » de
/// l'entrée du match : la durée, la possession, le ballon, les joueurs, les déplacements, tels qu'écrits
/// dans le fichier. « Affichage » va dans l'en-tête du journal, pour la visionneuse. « Empreinte » est
/// celle des valeurs du fichier (une fin de ligne ou un espace changés ne la changent pas).
/// </summary>
public sealed record SituationLue(
    string Fichier, string Nom, string Empreinte, string Moteur, string Description,
    string EquipeA, string TactiqueA, string EquipeB, string TactiqueB,
    long LongueurDuTerrainCm, long LargeurDuTerrainCm, long DureeEnPas,
    Valeur Depart, Valeur Affichage)
{
    /// <summary>
    /// Les valeurs de réglage du moteur que la situation change, dans l'ordre du fichier (clé facultative
    /// « reglages ») : vide le plus souvent. Elles remplacent celles du fichier de réglages pour cette
    /// situation seulement. C'est le nom du réglage qui est contrôlé par la commande, contre la liste du moteur.
    /// </summary>
    public IReadOnlyList<KeyValuePair<string, double>> ReglagesChanges { get; init; } = Array.Empty<KeyValuePair<string, double>>();
}

/// <summary>
/// La lecture stricte d'une situation de test (plan 0.4, demande 4 de la spécification des étapes 1
/// et 2, « Conventions communes » de la mise en place détaillée). Tout ce qu'une situation impose est
/// écrit dans son fichier ; toute clé est obligatoire, « null » quand elle ne s'applique pas. Une seule
/// exception, ajoutée le 2026-12-12 pour la variante « blocage-sans-usure » de S43 (une variante qui change
/// une valeur de réglage du moteur, et non une tactique ou un attribut) : la clé « reglages », facultative,
/// { "nom.du_reglage": nombre, … }. Facultative pour que les situations déjà écrites gardent leur fichier
/// et leur empreinte. Seconde exception, le 2026-12-13 (tâche 2.2g, S23) : « tirages_du_premier_controle », [U, z].
/// Les suivantes : « lignes_defensives », « regles_eteintes » (2026-12-14), « tirages_de_lecture » (2026-12-15),
/// « elimines_au_depart » (tâche 2.3c, S54), « regles_allumees » (2026-12-15, S64), « frappe_en_cours » et
/// « tirages_du_premier_duel_aerien » (chantier 5, 2026-12-21, S118 à S121).
/// La forme du fichier est une proposition de la tâche 1.0a (le plan et la spécification disent ce
/// qu'une situation doit pouvoir imposer, pas comment l'écrire).
///
/// Repère : toutes les positions sont (u ; v) en mètres dans le repère de l'équipe A, qui attaque vers
/// les u croissants (spécification, « Notations » et « Conventions communes ») ; u de 0 à la longueur,
/// v de −largeur/2 à +largeur/2. Les points du but (« vise_but », « franchit ») sont [y, h], comme dans
/// le journal.
/// </summary>
public static class LectureDesSituations
{
    public const string FormatDuFichier = "situation-de-test";

    /// <summary>Ce que fait un joueur posé par la situation (« Conventions communes »).</summary>
    public static readonly IReadOnlyList<string> Statuts = new[] { "libre", "fige", "force", "force_puis_fige", "deplace" };

    public static readonly IReadOnlyList<string> EtatsDuBallon = new[] { "tenu", "libre", "mort" };

    /// <summary>Les sortes de remise en jeu de l'événement « remise_en_jeu » (spécification, « Sortie »).</summary>
    public static readonly IReadOnlyList<string> SortesDeRemise = new[] { "coup_d_envoi", "touche", "six_metres", "coup_franc", "corner", "penalty" };

    public static readonly IReadOnlyList<string> Erreurs = new[] { "tiree", "sans_erreur", "imposee" };

    private static readonly string[] Equipes = { "A", "B" };

    /// <summary>Les gestes de la liste d'actions (R87) et les paramètres que chacun précise, dans l'ordre.</summary>
    private static readonly (string Geste, string[] Parametres)[] Gestes =
    {
        ("PASSER", new[] { "point_vise", "partenaire", "trajectoire", "vitesse" }),
        ("TIRER", new[] { "vise_but", "vitesse" }),
        ("CONDUIRE", new[] { "direction" }),
        ("TEMPORISER", Array.Empty<string>()),
        ("DEGAGER", new[] { "direction" }),
        ("CENTRER", new[] { "point_vise" }),
        ("CONTROLER", Array.Empty<string>()),
        ("ARRETER", new[] { "franchit" }),
        ("DRIBBLER", new[] { "adversaire" }),
        ("TACLER", new[] { "adversaire", "agressivite" }),
        ("DISPUTER_DE_LA_TETE", Array.Empty<string>()),
    };

    public static IReadOnlyList<string> NomsDesGestes => Gestes.Select(g => g.Geste).ToArray();

    /// <summary>
    /// L'agressivité d'un tacle forcé (R80, R87, tâche 2.1) : un cran entier de 1 à 5, l'échelle des crans
    /// de l'éditeur de tactiques. Les mêmes bornes que ListeDActions (module Match.Agents.Etat), que le
    /// module Données n'a pas le droit de lire (plan technique, tableau « Modules ») : un test les compare.
    /// </summary>
    public const long AgressiviteMin = 1, AgressiviteMax = 5;

    /// <summary>
    /// Le nombre de tirages imposés d'un duel au sol forcé (« Vocabulaire ajouté pour les gestes forcés de
    /// l'étape 2 ») : deux nombres entre 0 et 1 pour TACLER (le tirage de la faute, R82, puis celui du
    /// duel, R83), un pour DRIBBLER (celui du duel, R83). Rien pour les autres gestes, qui gardent z1 et z2.
    /// </summary>
    public static int? TiragesDUnDuel(string geste) => geste == "TACLER" ? 2 : geste == "DRIBBLER" ? 1 : null;

    /// <summary>
    /// Chantier 5 (R172, « le dribble peut finir en faute », point 2) : quand la situation allume « faute_sur_dribble », les
    /// tirages imposés d'un DRIBBLER forcé sont deux, dans cet ordre : celui de la faute (flux « arbitre »), puis celui du
    /// duel (R83). Sans cette règle, un seul, comme toujours (<see cref="TiragesDUnDuel"/>).
    /// </summary>
    public const int TiragesDUnDribbleAvecFaute = 2;

    /// <summary>Le nom de la règle R172 dans « regles_allumees » (le même que MoteurAgents.RegleFauteSurDribble ; un test les compare).</summary>
    public const string RegleFauteSurDribble = "faute_sur_dribble";

    private const double LongueurMax = 1000.0;

    public static SituationLue Lire(string racine, string fichier, string nom)
    {
        ObjetStrict o = ObjetStrict.LireFichier(racine, fichier, $"la situation de test « {nom} »");
        o.ExigerVersion(1);
        string format = o.Texte("format");
        if (format != FormatDuFichier)
            throw o.Erreur("format", $"Attendu : « {FormatDuFichier} ». Le fichier contient « {format} » : ce n'est pas une situation de test.");
        string nomEcrit = o.Texte("nom");
        if (nomEcrit != nom)
            throw o.Erreur("nom", $"Attendu : « {nom} », comme le nom du fichier. Le fichier contient « {nomEcrit} ».");
        string moteur = o.Texte("moteur");
        if (!DonneesDuJeu.EstUnNomSimple(moteur))
            throw o.Erreur("moteur", "Attendu : le nom d'un moteur, par exemple « agents ».");
        string description = o.Texte("description");

        ObjetStrict equipes = o.Objet("equipes");
        ObjetStrict a = equipes.Objet("A");
        ObjetStrict b = equipes.Objet("B");
        string equipeA = NomDeFichier(a, "equipe"), tactiqueA = NomDeFichier(a, "tactique");
        string equipeB = NomDeFichier(b, "equipe"), tactiqueB = NomDeFichier(b, "tactique");
        a.Fermer();
        b.Fermer();
        equipes.Fermer();

        ObjetStrict terrain = o.Objet("terrain");
        double longueur = Longueur(terrain, "longueur");
        double largeur = Longueur(terrain, "largeur");
        terrain.Fermer();

        long duree = o.Entier("duree");
        if (duree < 1)
            throw o.Erreur("duree", "Attendu : une durée d'au moins 1 pas (dix pas font une seconde).");

        var lecture = new Lecture(longueur, largeur, duree);

        string? possession = o.EstNul("possession") ? null : o.TexteParmi("possession", Equipes);

        // Les joueurs d'abord : le ballon, les déplacements et l'affichage les désignent.
        foreach (ObjetStrict j in o.ListeDObjets("joueurs")) lecture.LireJoueur(j);

        ObjetStrict? ballon = o.ObjetOuNul("ballon");
        if (ballon != null) lecture.LireBallon(ballon, possession);

        foreach (ObjetStrict d in o.ListeDObjets("deplacements")) lecture.LireDeplacement(d, ballon != null);
        lecture.VerifierLesDeplaces();

        // Clé facultative : les valeurs de réglage du moteur que cette situation change (voir l'en-tête de la classe).
        var reglages = new List<KeyValuePair<string, double>>();
        if (o.Cles.Contains(CleDesReglages))
        {
            ObjetStrict r = o.Objet(CleDesReglages, "un objet { \"nom.du_reglage\": un nombre, … }");
            foreach (string cle in r.Cles) reglages.Add(new KeyValuePair<string, double>(cle, r.Nombre(cle)));
            r.Fermer();
        }

        // Clé facultative (tâche 2.2g, S23) : les deux tirages du premier contrôle avec tirage de la situation.
        bool tiragesDuControle = o.Cles.Contains(CleDesTiragesDuControle);
        if (tiragesDuControle)
        {
            const string exemple = "\nExemple : \"tirages_du_premier_controle\": [0.99, 1]";
            IReadOnlyList<Valeur> t = o.Nombres(CleDesTiragesDuControle, 2, "U puis z : U de 0 à 1 (le contrôle est réussi si U est plus petit que 1 − la chance de rater), z de −3 à +3 (la déviation du ballon raté)");
            if (!(t[0].EnReel() >= 0.0 && t[0].EnReel() <= 1.0))
                throw o.Erreur(CleDesTiragesDuControle, "Attendu : le premier nombre, U, de 0 à 1 (0,99 : le contrôle est raté dès que la chance de rater dépasse 0,01)." + exemple);
            if (!(t[1].EnReel() >= -3.0 && t[1].EnReel() <= 3.0))
                throw o.Erreur(CleDesTiragesDuControle, "Attendu : le second nombre, z, de −3 à +3 (la loi normale est coupée à 3 ; +1 : le ballon raté dévie d'un écart-type sur sa gauche)." + exemple);
        }

        // Clé facultative (retouche de l'axe, 2026-12-14) : qui est membre de la ligne défensive, et qui la mène.
        bool lignes = o.Cles.Contains(CleDesLignesDefensives);
        if (lignes) lecture.LireLesLignesDefensives(o.Objet(CleDesLignesDefensives, "un objet { \"A\": { \"membres\": [4, 5], \"meneur\": 4 } }"));

        // Clé facultative (retouche de l'axe, 2026-12-14) : les règles que cette variante éteint, par leur nom.
        bool eteintes = o.Cles.Contains(CleDesReglesEteintes);
        if (eteintes) ExigerDesNomsDeRegles(o, CleDesReglesEteintes, ReglesQuOnPeutEteindre, "éteindre");

        // Clé facultative (2026-12-15, tour 3 de la retouche du va-et-vient) : les règles éteintes par défaut que cette
        // situation allume, par leur nom.
        bool allumees = o.Cles.Contains(CleDesReglesAllumees);
        if (allumees) ExigerDesNomsDeRegles(o, CleDesReglesAllumees, ReglesQuOnPeutAllumer, "allumer");

        // Clé facultative (S56 reposée, 2026-12-15, variante « s56-part ») : les tirages de lecture imposés d'un défenseur (R104).
        bool tiragesDeLecture = o.Cles.Contains(CleDesTiragesDeLecture);
        if (tiragesDeLecture) lecture.LireLesTiragesDeLecture(o.ListeDObjets(CleDesTiragesDeLecture), o);

        // Clé facultative (tâche 2.3c, S54) : des joueurs éliminés dès le départ, et marqués « en retour » s'il y a lieu (R84, R103).
        bool elimines = o.Cles.Contains(CleDesElimines);
        if (elimines) lecture.LireLesElimines(o.ListeDObjets(CleDesElimines), o);

        // Clé facultative (lot 15, S160) : des joueurs qui ont déjà reçu un carton jaune avant le départ (R210 : le deuxième exclut).
        bool avertis = o.Cles.Contains(CleDesAvertis);
        if (avertis) lecture.LireLesAvertis(o.ListeDObjets(CleDesAvertis), o);

        // Chantier 5 (R172) : un DRIBBLER forcé aux tirages imposés en a un sans la règle « faute_sur_dribble », deux avec elle.
        lecture.VerifierLesTiragesDesDribbles(allumees && o.Brut(CleDesReglesAllumees).Elements.Any(x => x.EnTexte() == RegleFauteSurDribble));

        // Clés facultatives (chantier 5, S118 à S121) : la passe déjà en vol au pas 0, et les tirages du premier duel aérien.
        bool frappeEnCours = o.Cles.Contains(CleDeLaFrappeEnCours);
        if (frappeEnCours) lecture.LireLaFrappeEnCours(o, ballon);
        bool tiragesDuDuelAerien = o.Cles.Contains(CleDesTiragesDuDuelAerien);
        if (tiragesDuDuelAerien) LireLesTiragesDuDuelAerien(o);

        ObjetStrict affichage = o.Objet("affichage");
        if (!affichage.EstNul("pastille")) lecture.ExigerJoueur(affichage.Objet("pastille"), "pastille", null);
        affichage.Booleen("hauteur_du_ballon");
        affichage.Fermer();

        o.Fermer();

        Valeur racineDuFichier = o.Contenu;
        var champsDuDepart = new List<Champ>
        {
            new Champ("duree", racineDuFichier.Chercher("duree")!),
            new Champ("possession", racineDuFichier.Chercher("possession")!),
            new Champ("ballon", racineDuFichier.Chercher("ballon")!),
            new Champ("joueurs", racineDuFichier.Chercher("joueurs")!),
            new Champ("deplacements", racineDuFichier.Chercher("deplacements")!),
        };
        // Seulement quand la situation l'écrit : le départ des autres situations ne change pas.
        if (tiragesDuControle) champsDuDepart.Add(new Champ(CleDesTiragesDuControle, racineDuFichier.Chercher(CleDesTiragesDuControle)!));
        if (lignes) champsDuDepart.Add(new Champ(CleDesLignesDefensives, racineDuFichier.Chercher(CleDesLignesDefensives)!));
        if (eteintes) champsDuDepart.Add(new Champ(CleDesReglesEteintes, racineDuFichier.Chercher(CleDesReglesEteintes)!));
        if (allumees) champsDuDepart.Add(new Champ(CleDesReglesAllumees, racineDuFichier.Chercher(CleDesReglesAllumees)!));
        if (tiragesDeLecture) champsDuDepart.Add(new Champ(CleDesTiragesDeLecture, racineDuFichier.Chercher(CleDesTiragesDeLecture)!));
        if (elimines) champsDuDepart.Add(new Champ(CleDesElimines, racineDuFichier.Chercher(CleDesElimines)!));
        if (avertis) champsDuDepart.Add(new Champ(CleDesAvertis, racineDuFichier.Chercher(CleDesAvertis)!));
        if (frappeEnCours) champsDuDepart.Add(new Champ(CleDeLaFrappeEnCours, racineDuFichier.Chercher(CleDeLaFrappeEnCours)!));
        if (tiragesDuDuelAerien) champsDuDepart.Add(new Champ(CleDesTiragesDuDuelAerien, racineDuFichier.Chercher(CleDesTiragesDuDuelAerien)!));
        Valeur depart = Valeur.Objet(champsDuDepart);

        return new SituationLue(
            fichier, nom, Empreinte.DeTexte(racineDuFichier.Canonique()), moteur, description,
            equipeA, tactiqueA, equipeB, tactiqueB,
            Geometrie.EnCentimetres(longueur), Geometrie.EnCentimetres(largeur), duree,
            depart, racineDuFichier.Chercher("affichage")!)
        {
            ReglagesChanges = reglages,
        };
    }

    /// <summary>Clé facultative d'une situation : les valeurs de réglage du moteur qu'elle change.</summary>
    public const string CleDesReglages = "reglages";

    /// <summary>
    /// Seconde clé facultative (tâche 2.2g, 2026-12-13, pour S23) : [U, z], les deux tirages imposés au premier
    /// contrôle avec tirage de la situation (R59) : U décide de la réussite, z de la déviation du ballon raté. Les
    /// tirages imposés d'un geste (z1, z2) ne couvraient que la frappe ; un contrôle n'est pas un geste écrit dans le
    /// fichier, il arrive quand le ballon passe. Facultative pour que les autres situations gardent leur empreinte.
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDesTiragesDuControle) : un test les compare.
    /// </summary>
    public const string CleDesTiragesDuControle = "tirages_du_premier_controle";

    /// <summary>
    /// Troisième clé facultative (retouche de l'axe, 2026-12-14 ; demande de la spécification pour S50 « ballon-bas »,
    /// S51, S60, et déjà pour S57) : { "A": { "membres": [numéros], "meneur": numéro ou null }, "B": … }. Pour une
    /// équipe nommée, ces joueurs SONT la ligne défensive de la situation (R22), à la place de celle que la tactique
    /// donnerait, et « meneur » la mène (R77) ; une liste vide : personne n'est membre de la ligne. Une équipe non
    /// nommée garde la ligne de sa tactique. Facultative pour que les autres situations gardent leur empreinte.
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDesLignesDefensives) : un test les compare.
    /// </summary>
    public const string CleDesLignesDefensives = "lignes_defensives";

    /// <summary>
    /// Quatrième clé facultative (retouche de l'axe, 2026-12-14) : la liste des règles qu'une VARIANTE de situation
    /// éteint (« sans-prise » de S60), quand aucune valeur de réglage ne les éteint. Ce n'est pas une option du jeu :
    /// seul un fichier de situation de test peut l'écrire ; un match ne la lit jamais.
    /// Le même nom et les mêmes règles sont lus par le moteur à agents (MoteurAgents) : un test les compare.
    /// </summary>
    public const string CleDesReglesEteintes = "regles_eteintes";

    /// <summary>La clé facultative d'un déplacement de joueur : libre de décider à partir de son dernier pas (S64). Le même nom dans ImpositionsDeLaSituation.</summary>
    public const string ClePuisLibre = "puis_libre";

    /// <summary>
    /// Les règles qu'une situation peut éteindre. « axe_retouche_du_14 » : toute la retouche du 2026-12-14 de « protéger
    /// l'axe » (preneurs, ligne qui descend, allure…) : le moteur du 13. « anticipation » (tâche 2.2i) : R104 et R105,
    /// aucun défenseur ne part avant la passe (variantes « sans-anticipation »). « compensation » (2026-12-15) : R106 et
    /// R107, le défenseur dépassé n'est pas relayé et la ligne passée par le ballon ne court pas (variantes « sans-compensation »).
    /// « acces_au_point_de_cadrage » (2026-12-15) : R115, le défenseur qui sort se choisit comme avant elle, par R75 et R106
    /// (variantes « sans-regle » de S63, et « s57-sans-compensation », « s62-sans-compensation », qui montrent « comme avant R106 »).
    /// Tâche 2.4 (le jeu de tête) : « duel_aerien » (R85), « point_de_tete » (R108), « tete_sans_duel » (R109),
    /// « degagement_de_la_tete » (R110 et R111), « couverture_du_duel » (R112, la couverture de celui qui va au duel) ; la
    /// variante « s58-sans-regle » éteint les quatre dernières (R85, plus ancienne, reste). « tir_de_repli » (R113, tirer de
    /// loin faute de mieux ; variante « s59-sans-regle »).
    /// </summary>
    public static readonly IReadOnlyList<string> ReglesQuOnPeutEteindre = new[] { "axe_retouche_du_14", "anticipation", "compensation", "acces_au_point_de_cadrage",
        "duel_aerien", "point_de_tete", "tete_sans_duel", "degagement_de_la_tete", "couverture_du_duel", "tir_de_repli" };

    /// <summary>
    /// Sixième clé facultative (2026-12-15, tour 3 de la retouche du va-et-vient de R115) : la liste des règles, éteintes
    /// par défaut, qu'une situation de test allume. Ce n'est pas une option du jeu : seul un fichier de situation de test
    /// peut l'écrire. Le même nom et les mêmes règles sont lus par le moteur à agents (MoteurAgents) : un test les compare.
    /// </summary>
    public const string CleDesReglesAllumees = "regles_allumees";

    /// <summary>
    /// Les règles qu'une situation peut allumer. « retouche_du_va_et_vient » (retouche du tour 2 de R115, 2026-12-15,
    /// éteinte par défaut par décision de Raphaël du 15 : elle aggrave les allers-retours) : copie lancée, rang du désigné
    /// sur sa propre cible, garde de la place, rang 2 au temps (S64 ; sa variante « s64-regle-du-15 » ne l'allume pas).
    /// Cycle 2.6, lot 1 (2026-12-16), éteintes par défaut (point B) : « ombre_de_couverture » (R116), « repartition_des_lignes »
    /// (R117), « lignes_deja_fermees » (R118) ; S65 à S70 les allument, leurs variantes « sans-regle » non.
    /// Cycle 2.6, lot 2 (2026-12-16), éteintes par défaut (point G) : « sortie_couverte » (R119), « angle_de_sortie » (R120),
    /// « couvreur_au_point » (R121), « partage_de_la_ligne » (R122), « profondeur_de_sortie » (R123), « approche_freinee »
    /// (R124), « resserrement_de_la_ligne » (R125) ; S71 à S78 allument celles de leur scène.
    /// Chantier 1 (2026-12-20), éteintes par défaut : « pression_sur_la_passe » (R126), « declencheurs_de_pression » (R127),
    /// « sortant_engage » (R128), « marge_de_maintien » (R129), « fuite_seule » (R130) ; S79, S80 et les variantes « engage »
    /// allument celles de leur scène.
    /// </summary>
    public static readonly IReadOnlyList<string> ReglesQuOnPeutAllumer = new[] { "retouche_du_va_et_vient", "ombre_de_couverture", "repartition_des_lignes", "lignes_deja_fermees",
        "sortie_couverte", "angle_de_sortie", "couvreur_au_point", "partage_de_la_ligne", "profondeur_de_sortie", "approche_freinee", "resserrement_de_la_ligne",
        "pression_sur_la_passe", "declencheurs_de_pression", "sortant_engage", "marge_de_maintien", "fuite_seule",
        // Chantier 2 (2026-12-20), éteintes par défaut : R131 à R139, dans l'ordre ; S81 à S87 allument celles de leur scène.
        "dispersion_du_tir", "pied_du_tir", "chance_du_tir_unique", "choix_de_la_visee", "arret_du_gardien", "gardien_bissectrice",
        "gardien_monte", "gardien_sort_ou_tient", "gardien_attributs_de_course",
        // Chantier 3 (2026-12-21), éteintes par défaut : R140 à R148, dans l'ordre ; S88 à S94 allument celles de leur scène.
        "unite_de_but", "lieu_lit_la_defense", "course_libre", "perte_lue", "attente_du_demarquage", "dribble_comme_le_duel",
        "centre_aile_libre", "conduite_le_long_de_l_aile", "sans_tir_de_repli",
        // Chantier 4 (2026-12-21), éteintes par défaut : R149 à R157, dans l'ordre ; S95 à S102 allument celles de leur scène.
        "menace_sans_ballon", "bloc_qui_glisse", "ligne_qui_recule", "engagement_couvert", "couvreur_premier_arrive", "resserrement_en_zone",
        "corps_qui_bloque", "defense_projetee", "gardien_entre_ses_poteaux",
        // Lot de corrections du diagnostic (2026-12-21), éteintes par défaut : R158 à R163, dans l'ordre ; S103 à S108 allument celles de leur scène.
        "portee_du_gardien_estimee", "frappe_qui_monte", "fermeture_du_porteur_libre", "sortie_gardee", "gardien_qui_anticipe", "gardien_ferme_l_angle",
        // Lot « valeur de la possession » (2026-12-21), éteintes par défaut : R164 à R169, dans l'ordre ; S110 à S116 allument celles de leur scène.
        "possession_a_plusieurs_coups", "meme_tir_partout", "conduite_comme_le_duel", "attente_comme_le_duel", "tir_consomme_la_possession", "attente_sans_le_meme_tir",
        // Reprise du 2026-12-21 du même lot, éteint par défaut : le duel prévu de R166 et R167 fait les mêmes pas que le moteur (DP1 à DP5) ; S117 l'allume.
        "duel_prevu_comme_le_moteur",
        // Chantier 5 (2026-12-21), éteintes par défaut : R170 à R173, dans l'ordre ; S118 à S121 allument celles de leur scène.
        "tete_a_sa_portee", "premier_contact_dispute", RegleFauteSurDribble, "faute_aerienne",
        // Lot « jeu ouvert » (2026-12-22), éteintes par défaut : R174 à R185, dans l'ordre ; S122 à S131 allument celles de leur scène.
        // « tete_au_but » (R178) et « premiere_touche » (R185) sont des noms connus, mais ces deux règles ne sont pas codées : le moteur refuse de les allumer.
        "reception_disputee", "espace_qui_vaut", "suite_du_choc", "centre_vers_un_partenaire", "tete_au_but", "appels_dans_la_surface",
        "retard_qui_ralentit", "suivant_qui_sort", "tacle_sur_la_situation", "faute_du_retard", "dernier_qui_engage", "premiere_touche",
        // Lot 12 (2026-12-22), éteintes par défaut : R186 à R192, dans l'ordre ; S132 à S139 allument celles de leur scène.
        "gardien_qui_reagit", "visee_par_zone", "soutien", "arrivee_deuxieme_ligne", "entre_les_lignes", "decrochage_ou_profondeur", "interieur_ou_largeur",
        // Lot 13 (2026-12-22), éteintes par défaut : R193 à R197, dans l'ordre ; S140 à S144 et S146 allument celles de leur scène.
        // « pause_efface_les_duels » (R197) est sans effet dans une situation : elle n'a qu'une période.
        "gardien_suit_la_passe", "gardien_garde_la_passe", "gardien_pose", "contre_pied_du_gardien", "pause_efface_les_duels",
        // Lot 14 (2026-12-22), éteintes par défaut : R198 à R201, dans l'ordre ; S147 à S152 allument celles de leur scène.
        "defense_lit_l_arrivee", "fermeture_des_la_frappe", "pression_de_face", "retour_defensif",
        // Lot 15 (R202 à R205, R207 à R211) ; R206 s'allume par « tete_au_but ».
        "penalty", "corner", "arret_repousse", "placement_sur_corner", "coup_franc_direct", "mur", "coup_franc_dans_la_surface", "cartons", "exclusion" };

    /// <summary>Lot 12 (R187, 7) : le paramètre facultatif « point_de_zone » d'un geste TIRER forcé sans point visé : le point de la zone choisie, 0 à 2 (absent : 1, le milieu). Le même mot que ListeDActions (un test les compare).</summary>
    public const string ParametrePointDeZone = "point_de_zone";
    public const long PointDeZoneMin = 0, PointDeZoneMax = 2;

    /// <summary>Chantier 2 (R132, 4) : le paramètre facultatif « pied_du_tir » d'un geste TIRER forcé, et ses deux valeurs. Les mêmes mots que ModeleDuTir (un test les compare).</summary>
    public const string ParametrePiedDuTir = "pied_du_tir";
    public static readonly IReadOnlyList<string> PiedsDuTir = new[] { "fort", "faible" };

    /// <summary>Lot de corrections du diagnostic (R162, S107) : le paramètre facultatif « lecture_du_gardien » d'un geste TIRER forcé, et ses deux valeurs. Les mêmes mots que ListeDActions (un test les compare).</summary>
    public const string ParametreLectureDuGardien = "lecture_du_gardien";
    public static readonly IReadOnlyList<string> LecturesDuGardien = new[] { "bon", "mauvais" };

    /// <summary>Contrôle d'une clé « regles_eteintes » ou « regles_allumees » : une liste non vide de noms connus, sans doublon.</summary>
    private static void ExigerDesNomsDeRegles(ObjetStrict o, string cle, IReadOnlyList<string> possibles, string verbe)
    {
        string exemple = $"\nExemple : \"{cle}\": [\"{possibles[0]}\"]";
        Valeur liste = o.Brut(cle);
        if (liste.Sorte != SorteDeValeur.Liste || liste.Elements.Count == 0 || liste.Elements.Any(x => x.Sorte != SorteDeValeur.Texte))
            throw o.Erreur(cle, "Attendu : une liste d'au moins un nom de règle, entre crochets." + exemple);
        foreach (Valeur x in liste.Elements)
            if (!possibles.Contains(x.EnTexte()))
                throw o.Erreur(cle, $"« {x.EnTexte()} » n'est pas une règle qu'une situation peut {verbe}. Possibles : {string.Join(", ", possibles)}." + exemple);
        if (liste.Elements.Select(x => x.EnTexte()).Distinct().Count() != liste.Elements.Count)
            throw o.Erreur(cle, "La même règle est écrite deux fois." + exemple);
    }

    /// <summary>
    /// Cinquième clé facultative (S56 reposée, 2026-12-15, point 99 ; forme proposée par `design-technique` dans le
    /// modèle de données, 4.7, confirmée par le code) : les tirages de lecture imposés d'un défenseur à une lecture de
    /// R104. Une liste d'objets { "joueur": { "equipe", "numero" }, "pas": L, "receveur": numéro de X, "u_passe": U,
    /// "u_autres": U, "u_intuition": U }. À la lecture du pas L, si ce joueur est candidat pour X, ses tirages ne sont pas
    /// pris dans le flux « decision » : U de la passe au sol vers X, U de toute autre option, puis U_i. Refusé : U hors de
    /// 0 à 1, L sous 1, joueur ou receveur non posé, deux objets pour le même joueur au même pas. Seul un fichier de
    /// situation de test l'écrit ; un match ne la lit jamais. Le même nom est lu par le moteur à agents dans le départ
    /// (MoteurAgents.CleDesTiragesDeLecture) : un test les compare.
    /// </summary>
    public const string CleDesTiragesDeLecture = "tirages_de_lecture";

    /// <summary>
    /// Sixième clé facultative (tâche 2.3c, demande de la spécification pour S54 et S52) : des joueurs « éliminés dès le
    /// départ, en retour, battus par tel porteur ». Une liste d'objets { "joueur": { "equipe", "numero" }, "jusqu_au_pas": n,
    /// "battu_par": numéro ou null }. Le joueur est éliminé du pas 1 au pas n compris (R84, « éliminé jusqu'au pas ») ; si
    /// « battu_par » est le numéro d'un adversaire posé, il est aussi marqué « en retour » contre lui (R103), comme au pas d'un
    /// duel perdu ; null : éliminé sans la marque (variante « sans-retour »). Refusé : n sous 1 ou au-delà de la durée,
    /// joueur non posé ou gardien, adversaire non posé, le même joueur deux fois. Seul un fichier de situation l'écrit.
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDesElimines) : un test les compare.
    /// </summary>
    public const string CleDesElimines = "elimines_au_depart";

    /// <summary>
    /// Clé facultative du lot 15 (S160, « deuxième jaune ») : les joueurs qui ont déjà reçu un carton jaune avant le départ
    /// de la situation. Une faute qui leur vaut un jaune les exclut alors (R210, « deuxieme_jaune »). Sans la clé, personne.
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDesAvertis) : un test les compare.
    /// </summary>
    public const string CleDesAvertis = "avertis_au_depart";

    /// <summary>
    /// Septième clé facultative (chantier 5, 2026-12-21, demande de la spécification pour S118 à S121 : « les scènes
    /// aériennes posent le ballon en vol au pas 0, avec une frappe en cours dont les réactions sont écoulées pour tous ») :
    /// { "passeur": { "equipe", "numero" }, "vise": numéro ou null }. Le ballon « libre » de la situation est alors une
    /// passe de ce joueur, déjà partie : elle porte le pas 0 dans le journal, vise la place du partenaire nommé (ou
    /// personne), et chacun peut courir vers elle dès le premier pas. Refusé : pas de ballon ou ballon non « libre »,
    /// passeur non posé, visé non posé dans l'équipe du passeur, visé = passeur. Seul un fichier de situation l'écrit.
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDeLaFrappeEnCours) : un test les compare.
    /// </summary>
    public const string CleDeLaFrappeEnCours = "frappe_en_cours";

    /// <summary>
    /// Huitième clé facultative (chantier 5, 2026-12-21, pour S121) : { "u_physique": U, "u_arbitre": U ou null,
    /// "z": z ou null }, les tirages imposés du premier duel aérien de la situation, dans l'ordre de R173 : U du gagnant
    /// (R85), U de la faute (lu seulement si la règle « faute_aerienne » est allumée), z de la direction de la tête (de −3 à
    /// +3). « null » : ce tirage est pris dans son flux. Un duel aérien n'est pas un geste écrit dans le fichier, il arrive
    /// quand le ballon passe : d'où une clé à part, comme « tirages_du_premier_controle ».
    /// Le même nom est lu par le moteur à agents dans le départ (MoteurAgents.CleDesTiragesDuDuelAerien) : un test les compare.
    /// </summary>
    public const string CleDesTiragesDuDuelAerien = "tirages_du_premier_duel_aerien";

    private static void LireLesTiragesDuDuelAerien(ObjetStrict o)
    {
        const string exemple = "\nExemple : \"tirages_du_premier_duel_aerien\": { \"u_physique\": 0.3, \"u_arbitre\": 0.05, \"z\": 0 }";
        ObjetStrict t = o.Objet(CleDesTiragesDuDuelAerien, "un objet { \"u_physique\": U, \"u_arbitre\": U ou null, \"z\": z ou null }");
        double u = t.Nombre("u_physique");
        if (!(u >= 0.0 && u <= 1.0))
            throw t.Erreur("u_physique", "Attendu : U de 0 à 1 (le joueur de l'équipe A gagne le duel si U est plus petit que sa chance, R85)." + exemple);
        if (!t.EstNul("u_arbitre"))
        {
            double a = t.Nombre("u_arbitre");
            if (!(a >= 0.0 && a <= 1.0))
                throw t.Erreur("u_arbitre", "Attendu : U de 0 à 1 (il y a faute si U est plus petit que la chance de faute, R173), ou null pour laisser le moteur tirer." + exemple);
        }
        if (!t.EstNul("z"))
        {
            double z = t.Nombre("z");
            if (!(z >= -3.0 && z <= 3.0))
                throw t.Erreur("z", "Attendu : z de −3 à +3 (la loi normale est coupée à 3 ; 0 : la tête part droit vers son point visé), ou null pour laisser le moteur tirer." + exemple);
        }
        t.Fermer();
    }

    /// <summary>
    /// Clé facultative d'un geste imposé (retouche de l'axe, 2026-12-14, pour la variante « passe » de S60) : le pas
    /// où le geste est tenté, de 1 à la durée. Absente : le premier pas, comme toujours (« forcé au pas 0 »).
    /// </summary>
    public const string CleDuPasDuGeste = "au_pas";

    private static string NomDeFichier(ObjetStrict o, string cle)
    {
        string nom = o.Texte(cle);
        if (!DonneesDuJeu.EstUnNomSimple(nom))
            throw o.Erreur(cle, $"Attendu : un nom de fichier sans dossier ni « .json » (lettres minuscules sans accent, chiffres, tirets). Le fichier contient « {nom} ».");
        return nom;
    }

    private static double Longueur(ObjetStrict o, string cle)
    {
        double metres = o.Nombre(cle);
        if (!(metres > 0.0 && metres <= LongueurMax))
            throw o.Erreur(cle, $"Attendu : une longueur en mètres, plus grande que zéro et d'au plus 1000.");
        return metres;
    }

    /// <summary>Ce qui a été lu jusque-là, pour les contrôles croisés (un joueur désigné doit être posé).</summary>
    private sealed class Lecture
    {
        private readonly double _longueur, _demiLargeur;
        private readonly long _duree;
        private readonly List<(string Equipe, long Numero, string Statut)> _joueurs = new();
        private readonly List<(string Equipe, long Numero)> _deplacesParLaSituation = new();

        public Lecture(double longueur, double largeur, long duree)
        {
            _longueur = longueur;
            _demiLargeur = largeur / 2.0;
            _duree = duree;
        }

        public void LireJoueur(ObjetStrict j)
        {
            string equipe = j.TexteParmi("equipe", Equipes);
            long numero = j.Entier("numero");
            if (numero < 1 || numero > 99)
                throw j.Erreur("numero", "Attendu : un numéro entre 1 et 99.");
            if (_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                throw j.Erreur("numero", $"Le joueur {numero} de l'équipe {equipe} est posé deux fois.");

            string statut = j.TexteParmi("statut", Statuts);
            if (!j.EstNul("position")) PointDuTerrain(j, "position");
            if (!j.EstNul("poste")) PointDuTerrain(j, "poste");
            j.Nombres("vitesse", 2, "vu et vv, en mètres par seconde");

            // Une cible et une allure imposées vont ensemble (S01).
            bool cible = !j.EstNul("cible");
            if (cible) j.Nombres("cible", 2, "u et v, en mètres ; elle peut être hors du terrain");
            if (j.EstNul("allure") != !cible)
                throw j.Erreur(cible ? "allure" : "cible", "Une cible imposée et une allure imposée vont ensemble : écris les deux, ou null aux deux.");
            if (cible)
            {
                double allure = j.Nombre("allure");
                if (!(allure > 0.0 && allure <= 1.0))
                    throw j.Erreur("allure", "Attendu : une part de la vitesse du joueur, plus grande que 0 et d'au plus 1.");
            }

            bool force = statut is "force" or "force_puis_fige";
            ObjetStrict? geste = j.ObjetOuNul("geste");
            if (force && geste == null)
                throw j.Erreur("geste", $"Un joueur au statut « {statut} » a un premier geste imposé : écris-le ici.");
            if (!force && geste != null)
                throw j.Erreur("geste", $"Seul un joueur au statut « force » ou « force_puis_fige » a un geste imposé ; celui-ci est « {statut} ». Écris null, ou change son statut.");
            if (geste != null) LireGeste(geste);

            // Les écarts aux attributs du fichier d'équipe (« sauf écart écrit ») : un objet, éventuellement vide.
            ObjetStrict attributs = j.Objet("attributs");
            foreach (string cle in attributs.Cles)
            {
                if (cle == "taille")
                {
                    long t = attributs.Entier(cle);
                    if (t < 150 || t > 210) throw attributs.Erreur(cle, "Attendu : une taille de 150 à 210 centimètres.");
                }
                else if (LectureDesEquipes.Attributs.Contains(cle) || LectureDesEquipes.AttributsAeriens.Contains(cle) || LectureDesEquipes.AttributsFacultatifs.Contains(cle))
                {
                    long n = attributs.Entier(cle);
                    if (n < 0 || n > 100) throw attributs.Erreur(cle, "Attendu : un nombre entier de 0 à 100.");
                }
                // Chantier 2 (R132) : le pied fort, « droit » ou « gauche ».
                else if (cle == LectureDesEquipes.AttributPied) attributs.TexteParmi(cle, LectureDesEquipes.Pieds);
                else
                    throw attributs.Erreur(cle,
                        $"« {cle} » n'est pas un attribut qu'une situation peut changer. Possibles : {string.Join(", ", LectureDesEquipes.Attributs.Append("taille").Concat(LectureDesEquipes.AttributsAeriens).Append(LectureDesEquipes.AttributPied).Concat(LectureDesEquipes.AttributsFacultatifs))}.");
            }
            attributs.Fermer();
            j.Fermer();

            _joueurs.Add((equipe, numero, statut));
            if (statut == "deplace") _deplacesParLaSituation.Add((equipe, numero));
        }

        private void LireGeste(ObjetStrict g)
        {
            string nom = g.TexteParmi("nom", NomsDesGestes);
            string[] attendus = Gestes.First(x => x.Geste == nom).Parametres;
            ObjetStrict p = g.Objet("parametres");
            foreach (string cle in attendus)
            {
                switch (cle)
                {
                    case "point_vise": p.Nombres(cle, 2, "u et v, en mètres"); break;
                    case "direction": p.Nombres(cle, 2, "du et dv, une direction dans le repère de l'équipe A"); break;
                    case "vise_but":
                        // Chantier 2 (S83) : null, le tireur choisit lui-même sa visée (R134 ; éteinte, le point de R42) ;
                        // deux nombres, elle est imposée.
                        if (!p.EstNul(cle)) p.Nombres(cle, 2, "y et h, en mètres, comme dans le journal ; ou null : le tireur choisit sa visée");
                        break;
                    case "franchit": p.Nombres(cle, 2, "y et h, en mètres, comme dans le journal"); break;
                    case "trajectoire": p.TexteParmi(cle, new[] { "sol", "lobee" }); break;
                    case "partenaire":
                        if (!p.EstNul(cle)) p.Entier(cle);
                        break;
                    case "adversaire": p.Entier(cle); break;
                    case "agressivite":
                        long cran = p.Entier(cle);
                        if (cran < AgressiviteMin || cran > AgressiviteMax)
                            throw p.Erreur(cle,
                                $"Attendu : l'agressivité du tacle, un cran entier de {AgressiviteMin} à {AgressiviteMax} (3 : ni prudent ni agressif). Le fichier contient {cran}.\nExemple : \"agressivite\": 3");
                        break;
                    case "vitesse":
                        // null : la vitesse vient des règles (R52 à R54) ; un nombre : elle est imposée.
                        if (!p.EstNul(cle) && !(p.Nombre(cle) > 0.0))
                            throw p.Erreur(cle, "Attendu : une vitesse en mètres par seconde plus grande que zéro, ou null.");
                        break;
                }
            }
            // Chantier 2 (R132, 4) : un TIRER peut dire de quel pied il est frappé ; ce paramètre facultatif passe avant le
            // pied que la règle déduit de la photo.
            if (nom == "TIRER" && p.Cles.Contains(ParametrePiedDuTir)) p.TexteParmi(ParametrePiedDuTir, PiedsDuTir);
            // Lot de corrections du diagnostic (R162, S107) : un TIRER peut imposer le côté que le gardien adverse lit avant la frappe.
            if (nom == "TIRER" && p.Cles.Contains(ParametreLectureDuGardien)) p.TexteParmi(ParametreLectureDuGardien, LecturesDuGardien);
            // Lot 22 (R223) et lot 25 (R227) : un CENTRER peut dire sa trajectoire, « sol » ou « lobee » ; sans elle, il est lobé comme avant.
            if (nom == "CENTRER" && p.Cles.Contains("trajectoire")) p.TexteParmi("trajectoire", new[] { "sol", "lobee" });
            // Lot 12 (R187, 7) : un TIRER peut dire lequel des trois points de la zone choisie il vise (sans tirage).
            if (nom == "TIRER" && p.Cles.Contains(ParametrePointDeZone))
            {
                long point = p.Entier(ParametrePointDeZone);
                if (point < PointDeZoneMin || point > PointDeZoneMax)
                    throw p.Erreur(ParametrePointDeZone,
                        $"Attendu : le point de la zone visée, un nombre entier de {PointDeZoneMin} à {PointDeZoneMax} (0 : le plus à gauche du tireur ; 1 : le milieu ; 2 : le plus à droite). Le fichier contient {point}.\nExemple : \"{ParametrePointDeZone}\": 1");
            }
            p.Fermer();

            if (g.Cles.Contains(CleDuPasDuGeste))
            {
                long pas = g.Entier(CleDuPasDuGeste);
                if (pas < 1 || pas > _duree)
                    throw g.Erreur(CleDuPasDuGeste, $"Attendu : le pas où le geste est tenté, de 1 à la durée de la situation ({_duree}). Le fichier contient {pas}.\nExemple : \"{CleDuPasDuGeste}\": 30");
            }

            string erreur = g.TexteParmi("erreur", Erreurs);
            if (TiragesDUnDuel(nom) is int combien)
            {
                // Un duel au sol n'a pas d'erreur d'exécution : ses tirages sont des chances, entre 0 et 1, pas des z.
                // Chantier 5 (R172) : un DRIBBLER imposé à deux tirages est lu ici ; qu'il aille avec la règle
                // « faute_sur_dribble » se contrôle une fois les règles lues (VerifierLesTiragesDesDribbles).
                bool deuxPourUnDribble = nom == "DRIBBLER" && erreur == "imposee"
                    && g.Brut("tirages") is { Sorte: SorteDeValeur.Liste } liste && liste.Elements.Count == TiragesDUnDribbleAvecFaute;
                LireLesTiragesDUnDuel(g, nom, erreur, deuxPourUnDribble ? TiragesDUnDribbleAvecFaute : combien);
                if (nom == "DRIBBLER" && erreur == "imposee") _dribblesImposes.Add((g, deuxPourUnDribble ? TiragesDUnDribbleAvecFaute : combien));
            }
            else if (erreur == "imposee")
            {
                IReadOnlyList<Valeur> z = g.Nombres("tirages", 2, "z1 et z2, chacun de −3 à +3");
                if (z.Any(t => !(t.EnReel() >= -3.0 && t.EnReel() <= 3.0)))
                    throw g.Erreur("tirages", "Attendu : deux tirages z1 et z2, chacun de −3 à +3 (la loi normale est coupée à 3).");
            }
            else if (!g.EstNul("tirages"))
                throw g.Erreur("tirages", $"Des tirages imposés ne vont qu'avec « erreur »: \"imposee\" ; ici « {erreur} ». Écris null.");
            g.Fermer();
        }

        /// <summary>
        /// Les tirages imposés d'un TACLER ou d'un DRIBBLER forcé. « tiree » : le moteur tire (« tirages » :
        /// null). « imposee » : le fichier donne les tirages, chacun de 0 à 1. « sans_erreur » ne veut rien
        /// dire pour un duel : il est refusé, pour qu'on ne croie pas avoir écrit un duel gagné d'avance.
        /// </summary>
        private static void LireLesTiragesDUnDuel(ObjetStrict g, string nom, string erreur, int combien)
        {
            string sens = combien == 2
                ? "deux nombres entre crochets, chacun de 0 à 1 : le tirage de la faute, puis celui du duel"
                : "un nombre entre crochets, de 0 à 1 : le tirage du duel";
            string exemple = combien == 2 ? "\"erreur\": \"imposee\", \"tirages\": [0.99, 0.8]" : "\"erreur\": \"imposee\", \"tirages\": [0.5]";
            if (erreur == "sans_erreur")
                throw g.Erreur("erreur",
                    $"« sans_erreur » ne s'applique pas au geste {nom} : un duel n'a pas d'erreur d'exécution, il a des tirages. " +
                    $"Écris \"tiree\" pour laisser le moteur tirer, ou \"imposee\" avec {sens}.\nExemple : {exemple}");
            if (erreur != "imposee")
            {
                if (!g.EstNul("tirages"))
                    throw g.Erreur("tirages", $"Des tirages imposés ne vont qu'avec « erreur »: \"imposee\" ; ici « {erreur} ». Écris null.");
                return;
            }
            Valeur t = g.Brut("tirages");
            if (t.Sorte != SorteDeValeur.Liste || t.Elements.Count != combien || t.Elements.Any(e => !e.EstNombre)
                || t.Elements.Any(e => !(e.EnReel() >= 0.0 && e.EnReel() <= 1.0)))
                throw g.Erreur("tirages", $"Attendu, pour le geste {nom} : {sens}. Le fichier contient {t.EnJson()}.\nExemple : {exemple}");
        }

        /// <summary>Chantier 5 (R172) : les DRIBBLER forcés aux tirages imposés, avec le nombre de tirages écrits (un ou deux).</summary>
        private readonly List<(ObjetStrict Geste, int Tirages)> _dribblesImposes = new();

        /// <summary>
        /// Chantier 5 (R172, point 2) : avec la règle « faute_sur_dribble » allumée, un DRIBBLER imposé donne deux tirages
        /// (celui de la faute, puis celui du duel) ; sans elle, un seul (celui du duel). Refusé sinon : un tirage de trop ou
        /// de moins changerait le sens du premier sans le dire.
        /// </summary>
        public void VerifierLesTiragesDesDribbles(bool fauteSurDribble)
        {
            foreach ((ObjetStrict g, int tirages) in _dribblesImposes)
            {
                if (fauteSurDribble && tirages != TiragesDUnDribbleAvecFaute)
                    throw g.Erreur("tirages",
                        $"La situation allume la règle « {RegleFauteSurDribble} » (R172) : l'arbitre tire d'abord. Attendu, pour le geste DRIBBLER : deux nombres entre crochets, chacun de 0 à 1 : le tirage de la faute, puis celui du duel. " +
                        $"Le fichier contient {g.Brut("tirages").EnJson()}.\nExemple : \"erreur\": \"imposee\", \"tirages\": [0.5, 0.7]");
                if (!fauteSurDribble && tirages != TiragesDUnDuel("DRIBBLER"))
                    throw g.Erreur("tirages",
                        $"Attendu, pour le geste DRIBBLER : un nombre entre crochets, de 0 à 1 : le tirage du duel. Deux nombres ne vont qu'avec la règle « {RegleFauteSurDribble} » (R172) allumée dans « {CleDesReglesAllumees} » ; sans elle, l'arbitre ne tire pas sur un dribble seul. " +
                        $"Écris un seul nombre, ou allume la règle. Le fichier contient {g.Brut("tirages").EnJson()}.\nExemple : \"erreur\": \"imposee\", \"tirages\": [0.5]");
            }
        }

        /// <summary>La clé « frappe_en_cours » (voir CleDeLaFrappeEnCours) : un ballon libre, un passeur posé, un visé posé de son équipe ou null.</summary>
        public void LireLaFrappeEnCours(ObjetStrict racine, ObjetStrict? ballon)
        {
            const string exemple = "\nExemple : \"frappe_en_cours\": { \"passeur\": { \"equipe\": \"A\", \"numero\": 6 }, \"vise\": 9 }";
            if (ballon == null || ballon.Texte("etat") != "libre")
                throw racine.Erreur(CleDeLaFrappeEnCours, "Une frappe en cours au départ demande un ballon « libre », avec sa position, sa hauteur et sa vitesse : c'est lui qui est la passe déjà partie. Change le ballon, ou retire cette clé." + exemple);
            ObjetStrict f = racine.Objet(CleDeLaFrappeEnCours, "un objet { \"passeur\": { \"equipe\": \"A\", \"numero\": 6 }, \"vise\": 9 }");
            ObjetStrict passeur = f.Objet("passeur");
            string equipe = passeur.TexteParmi("equipe", Equipes);
            long numero = passeur.Entier("numero");
            passeur.Fermer();
            if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                throw passeur.Erreur("numero", $"« passeur » désigne le joueur {numero} de l'équipe {equipe}, qui n'est pas posé dans « joueurs » : pose-le (figé, loin de la scène, suffit), ou nomme un joueur posé." + exemple);
            if (!f.EstNul("vise"))
            {
                long vise = f.Entier("vise");
                if (vise == numero || !_joueurs.Any(x => x.Equipe == equipe && x.Numero == vise))
                    throw f.Erreur("vise", $"Attendu : le numéro d'un partenaire du passeur (équipe {equipe}, autre que le {numero}) posé dans « joueurs », ou null (une passe vers personne). Le fichier contient {vise}." + exemple);
            }
            f.Fermer();
        }

        /// <summary>La clé « lignes_defensives » : par équipe nommée, des membres posés, sans doublon, et un meneur pris parmi eux.</summary>
        public void LireLesLignesDefensives(ObjetStrict l)
        {
            const string exemple = "\nExemple : \"lignes_defensives\": { \"A\": { \"membres\": [4, 5], \"meneur\": 4 } }";
            foreach (string equipe in l.Cles)
            {
                if (!Equipes.Contains(equipe))
                    throw l.Erreur(equipe, "Attendu : « A » ou « B », le nom d'une équipe." + exemple);
                ObjetStrict e = l.Objet(equipe);
                Valeur membres = e.Brut("membres");
                if (membres.Sorte != SorteDeValeur.Liste || membres.Elements.Any(m => m.Sorte != SorteDeValeur.Entier))
                    throw e.Erreur("membres", "Attendu : la liste des numéros des membres de la ligne défensive, entre crochets (vide : personne)." + exemple);
                long[] numeros = membres.Elements.Select(m => m.EnEntier()).ToArray();
                if (numeros.Distinct().Count() != numeros.Length)
                    throw e.Erreur("membres", "Un même joueur est écrit deux fois." + exemple);
                foreach (long n in numeros)
                    if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == n))
                        throw e.Erreur("membres", $"Le joueur {n} de l'équipe {equipe} n'est pas posé dans « joueurs »." + exemple);
                if (e.EstNul("meneur"))
                {
                    if (numeros.Length > 0)
                        throw e.Erreur("meneur", "Une ligne qui a des membres a un meneur : écris son numéro." + exemple);
                }
                else
                {
                    long meneur = e.Entier("meneur");
                    if (!numeros.Contains(meneur))
                        throw e.Erreur("meneur", $"Le meneur ({meneur}) doit être l'un des membres de la ligne." + exemple);
                }
                e.Fermer();
            }
            l.Fermer();
        }

        /// <summary>La clé « tirages_de_lecture » (voir CleDesTiragesDeLecture) : « racine » sert au message d'une liste vide.</summary>
        public void LireLesTiragesDeLecture(IReadOnlyList<ObjetStrict> liste, ObjetStrict racine)
        {
            const string exemple = "\nExemple : \"tirages_de_lecture\": [ { \"joueur\": { \"equipe\": \"B\", \"numero\": 5 }, \"pas\": 1, \"receveur\": 10, \"u_passe\": 0.999, \"u_autres\": 0, \"u_intuition\": 0.999 } ]";
            if (liste.Count == 0)
                throw racine.Erreur(CleDesTiragesDeLecture, "Attendu : une liste d'au moins un objet entre accolades." + exemple);
            var vus = new List<(string, long, long)>();
            foreach (ObjetStrict t in liste)
            {
                ObjetStrict qui = t.Objet("joueur");
                string equipe = qui.TexteParmi("equipe", Equipes);
                long numero = qui.Entier("numero");
                qui.Fermer();
                if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                    throw qui.Erreur("numero", $"« joueur » désigne le joueur {numero} de l'équipe {equipe}, qui n'est pas posé dans « joueurs »." + exemple);
                long pas = t.Entier("pas");
                if (pas < 1)
                    throw t.Erreur("pas", "Attendu : le pas de la lecture, 1 ou plus (la lecture du pas 1 se fait sur l'état du pas 0)." + exemple);
                if (vus.Contains((equipe, numero, pas)))
                    throw t.Erreur("pas", $"Le joueur {numero} de l'équipe {equipe} a déjà des tirages imposés au pas {pas} : un seul objet par joueur et par pas." + exemple);
                vus.Add((equipe, numero, pas));
                long receveur = t.Entier("receveur");
                string autre = equipe == "A" ? "B" : "A";
                if (!_joueurs.Any(x => x.Equipe == autre && x.Numero == receveur))
                    throw t.Erreur("receveur", $"Attendu : le numéro d'un joueur de l'équipe {autre} (le receveur de la passe lue), posé dans « joueurs ». Le fichier contient {receveur}." + exemple);
                foreach (string cle in new[] { "u_passe", "u_autres", "u_intuition" })
                {
                    double u = t.Nombre(cle);
                    if (!(u >= 0.0 && u <= 1.0))
                        throw t.Erreur(cle, "Attendu : un tirage U de 0 à 1, bornes comprises." + exemple);
                }
                t.Fermer();
            }
        }

        /// <summary>La clé « avertis_au_depart » (voir CleDesAvertis) : des joueurs posés, chacun une fois.</summary>
        public void LireLesAvertis(IReadOnlyList<ObjetStrict> liste, ObjetStrict racine)
        {
            const string exemple = "\nExemple : \"avertis_au_depart\": [ { \"equipe\": \"B\", \"numero\": 4 } ]";
            if (liste.Count == 0)
                throw racine.Erreur(CleDesAvertis, "Attendu : une liste d'au moins un objet entre accolades." + exemple);
            var vus = new List<(string, long)>();
            foreach (ObjetStrict qui in liste)
            {
                string equipe = qui.TexteParmi("equipe", Equipes);
                long numero = qui.Entier("numero");
                qui.Fermer();
                if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                    throw qui.Erreur("numero", $"Le joueur {numero} de l'équipe {equipe} n'est pas posé dans « joueurs »." + exemple);
                if (vus.Contains((equipe, numero)))
                    throw qui.Erreur("numero", $"Le joueur {numero} de l'équipe {equipe} est écrit deux fois." + exemple);
                vus.Add((equipe, numero));
            }
        }

        /// <summary>La clé « elimines_au_depart » (voir CleDesElimines) : « racine » sert au message d'une liste vide.</summary>
        public void LireLesElimines(IReadOnlyList<ObjetStrict> liste, ObjetStrict racine)
        {
            const string exemple = "\nExemple : \"elimines_au_depart\": [ { \"joueur\": { \"equipe\": \"A\", \"numero\": 4 }, \"jusqu_au_pas\": 10, \"battu_par\": 9 } ]";
            if (liste.Count == 0)
                throw racine.Erreur(CleDesElimines, "Attendu : une liste d'au moins un objet entre accolades." + exemple);
            var vus = new List<(string, long)>();
            foreach (ObjetStrict e in liste)
            {
                ObjetStrict qui = e.Objet("joueur");
                string equipe = qui.TexteParmi("equipe", Equipes);
                long numero = qui.Entier("numero");
                qui.Fermer();
                if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                    throw qui.Erreur("numero", $"« joueur » désigne le joueur {numero} de l'équipe {equipe}, qui n'est pas posé dans « joueurs »." + exemple);
                if (vus.Contains((equipe, numero)))
                    throw qui.Erreur("numero", $"Le joueur {numero} de l'équipe {equipe} est écrit deux fois." + exemple);
                vus.Add((equipe, numero));
                long jusqua = e.Entier("jusqu_au_pas");
                if (jusqua < 1 || jusqua > _duree)
                    throw e.Erreur("jusqu_au_pas", $"Attendu : le dernier pas de l'élimination, de 1 à la durée de la situation ({_duree}) ; le joueur redécide au pas suivant." + exemple);
                if (!e.EstNul("battu_par"))
                {
                    long battu = e.Entier("battu_par");
                    string autre = equipe == "A" ? "B" : "A";
                    if (!_joueurs.Any(x => x.Equipe == autre && x.Numero == battu))
                        throw e.Erreur("battu_par", $"Attendu : le numéro du porteur de l'équipe {autre} qui l'a battu, posé dans « joueurs », ou null (pas de marque « en retour »). Le fichier contient {battu}." + exemple);
                }
                e.Fermer();
            }
        }

        public void LireBallon(ObjetStrict b, string? possession)
        {
            string etat = b.TexteParmi("etat", EtatsDuBallon);
            ObjetStrict? porteur = b.ObjetOuNul("porteur");
            bool position = !b.EstNul("position");
            if (etat == "tenu")
            {
                if (porteur == null)
                    throw b.Erreur("porteur", "Un ballon « tenu » a un porteur : écris-le ici.");
                if (position)
                    throw b.Erreur("position", "Un ballon « tenu » est à la position de son porteur : écris null.");
                (string equipe, _) = ExigerJoueur(porteur, "porteur", null);
                if (possession != null && possession != equipe)
                    throw b.Erreur("porteur", $"La possession imposée est « {possession} », mais le porteur est de l'équipe {equipe}.");
            }
            else
            {
                if (porteur != null)
                    throw b.Erreur("porteur", $"Un ballon « {etat} » n'a pas de porteur : écris null.");
                if (!position)
                    throw b.Erreur("position", $"Un ballon « {etat} » a une position : écris-la ici.");
            }
            if (position) PointDuTerrain(b, "position");

            double hauteur = b.Nombre("hauteur");
            if (!(hauteur >= 0.0 && hauteur <= LongueurMax))
                throw b.Erreur("hauteur", "Attendu : une hauteur en mètres, zéro ou plus.");
            b.Nombres("vitesse", 3, "vu, vv et la vitesse verticale, en mètres par seconde");

            ObjetStrict? remise = b.ObjetOuNul("remise");
            if (etat == "mort" && remise == null)
                throw b.Erreur("remise", "Un ballon « mort » au pas 0 attend sa remise en jeu : écris sa sorte et l'équipe qui la tire.");
            if (etat != "mort" && remise != null)
                throw b.Erreur("remise", $"Seul un ballon « mort » a une remise ; celui-ci est « {etat} ». Écris null.");
            if (remise != null)
            {
                remise.TexteParmi("sorte", SortesDeRemise);
                remise.TexteParmi("equipe", Equipes);
                remise.Fermer();
            }
            b.Fermer();
        }

        public void LireDeplacement(ObjetStrict d, bool ilYAUnBallon)
        {
            // « qui » : "ballon", ou un joueur posé au statut « deplace ».
            Valeur qui = d.Brut("qui");
            if (qui.Sorte == SorteDeValeur.Texte)
            {
                if (qui.EnTexte() != "ballon")
                    throw d.Erreur("qui", "Attendu : \"ballon\", ou un joueur écrit { \"equipe\": \"A\", \"numero\": 7 }.");
                if (!ilYAUnBallon)
                    throw d.Erreur("qui", "La situation n'a pas de ballon (« ballon »: null) : elle ne peut pas le déplacer.");
            }
            else
            {
                (string equipe, long numero) = ExigerJoueur(d.Objet("qui"), "qui", null);
                if (!_deplacesParLaSituation.Contains((equipe, numero)))
                    throw d.Erreur("qui", $"Le joueur {numero} de l'équipe {equipe} n'a pas le statut « deplace » : la situation ne peut pas le déplacer.");
            }

            long du = d.Entier("du_pas"), au = d.Entier("au_pas");
            if (du < 0 || au < du || au > _duree)
                throw d.Erreur("au_pas", $"Attendu : 0 ≤ du_pas ≤ au_pas ≤ la durée ({_duree}). Le fichier contient du_pas {du}, au_pas {au}.");
            PointDuTerrain(d, "depart");
            PointDuTerrain(d, "arrivee");
            // Clé facultative (R115, retouche du tour 2, demande (i), S64) : « puis_libre » vrai, le joueur cesse d'être
            // déplacé par la situation au pas « au_pas » : posé à l'arrivée avec la vitesse de son déplacement, il décide dès ce
            // pas, comme un joueur libre. Seulement pour un joueur.
            if (d.Cles.Contains(ClePuisLibre))
            {
                bool libre = d.Booleen(ClePuisLibre);
                if (libre && qui.Sorte == SorteDeValeur.Texte)
                    throw d.Erreur(ClePuisLibre, "Seul un joueur peut être libéré après son déplacement, pas le ballon. Écris false, ou retire la clé.\nExemple : \"puis_libre\": true");
                if (libre && au == du)
                    throw d.Erreur(ClePuisLibre, $"Un joueur libéré garde la vitesse de son déplacement : il faut au moins un pas de déplacement (du_pas {du}, au_pas {au}).\nExemple : \"du_pas\": 1, \"au_pas\": 6, \"puis_libre\": true");
            }
            d.Fermer();
            _deplaces.Add(qui.Sorte == SorteDeValeur.Texte ? ("ballon", 0) : (qui.Chercher("equipe")!.EnTexte(), qui.Chercher("numero")!.EnEntier()));
        }

        private readonly List<(string, long)> _deplaces = new();

        /// <summary>Un joueur au statut « deplace » sans aucun déplacement écrit serait un oubli : on le dit.</summary>
        public void VerifierLesDeplaces()
        {
            foreach ((string equipe, long numero) in _deplacesParLaSituation)
                if (!_deplaces.Contains((equipe, numero)))
                    throw new ErreurDeDonnees(
                        $"Situation incomplète : le joueur {numero} de l'équipe {equipe} a le statut « deplace », mais aucun déplacement ne le nomme dans « deplacements ». Ajoute-en un, ou change son statut.");
        }

        /// <summary>Un joueur désigné ({ "equipe", "numero" }) doit être parmi les joueurs posés.</summary>
        public (string, long) ExigerJoueur(ObjetStrict j, string ou, string? equipeImposee)
        {
            string equipe = j.TexteParmi("equipe", Equipes);
            long numero = j.Entier("numero");
            j.Fermer();
            if (!_joueurs.Any(x => x.Equipe == equipe && x.Numero == numero))
                throw j.Erreur("numero", $"« {ou} » désigne le joueur {numero} de l'équipe {equipe}, qui n'est pas posé dans « joueurs ».");
            if (equipeImposee != null && equipe != equipeImposee)
                throw j.Erreur("equipe", $"Attendu : l'équipe {equipeImposee}.");
            return (equipe, numero);
        }

        private void PointDuTerrain(ObjetStrict o, string cle)
        {
            IReadOnlyList<Valeur> p = o.Nombres(cle, 2, "u et v, en mètres, dans le repère de l'équipe A");
            double u = p[0].EnReel(), v = p[1].EnReel();
            if (!(u >= 0.0 && u <= _longueur && v >= -_demiLargeur && v <= _demiLargeur))
                throw o.Erreur(cle,
                    $"Le point ({FormeCourte(u)} ; {FormeCourte(v)}) est hors du terrain : u va de 0 à {FormeCourte(_longueur)}, v de {FormeCourte(-_demiLargeur)} à {FormeCourte(_demiLargeur)}.");
        }

        private static string FormeCourte(double x) => Geometrie.TexteEnMetres(Geometrie.EnCentimetres(x));
    }
}

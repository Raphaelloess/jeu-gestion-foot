using Jeu.Match.Contrat;

namespace Jeu.Commande.Commandes;

/// <summary>La commande « match » : joue un match par sa graine et écrit son journal.</summary>
public sealed class CommandeMatch : ICommande
{
    private const string OptionGraine = "--graine";
    private const string DrapeauSansPositions = "--sans-positions";

    /// <summary>
    /// Outil de mesure (2026-12-15) : écrire aussi, dans un fichier à part, les notes que le porteur donne à chaque option
    /// à chaque décision. Le journal et son empreinte restent les mêmes que sans l'option.
    /// </summary>
    public const string DrapeauNotesDuPorteur = "--notes-du-porteur";

    /// <summary>
    /// Outil de mesure (2026-12-25) : les lots à allumer pour ce match, par leur clé (la liste unique des interrupteurs),
    /// séparés par des virgules ; « candidate » vaut les quinze lots de la configuration candidate. Comme « rejouer --lots ».
    /// </summary>
    public const string OptionLots = "--lots";

    /// <summary>
    /// R115, retouche du tour 2 (va-et-vient) : éteinte par défaut (décision de Raphaël du 2026-12-15) ; cette option
    /// l'allume pour ce match seulement, pour comparer. Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecRetoucheDuVaEtVient = "--avec-retouche-du-va-et-vient";

    /// <summary>
    /// Cycle 2.6, lot 1 (R116 à R118, fermeture des lignes) : éteint par défaut (point B de la spécification) ; cette option
    /// allume les trois règles pour ce match seulement, pour regarder. Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecFermetureDesLignes = "--avec-fermeture-des-lignes";

    /// <summary>
    /// Cycle 2.6, lot 2 (R119 à R125, sortir ou tenir) : éteint par défaut (point G de la spécification) ; cette option allume
    /// les sept règles pour ce match seulement, pour regarder. Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecSortirOuTenir = "--avec-sortir-ou-tenir";

    /// <summary>
    /// Chantier 1 de l'audit du 2026-12-20 (R126 à R130, pressing sur la passe) : éteint par défaut ; cette option allume les
    /// cinq règles pour ce match seulement, pour regarder. Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecPressingSurLaPasse = "--avec-pressing-sur-la-passe";

    /// <summary>
    /// Chantier 2 de l'audit du 2026-12-20 (R131 à R139, le tir et le gardien) : éteint par défaut ; cette option allume les
    /// neuf règles pour ce match seulement, pour regarder. Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecTirEtGardien = "--avec-tir-et-gardien";

    /// <summary>
    /// Chantier 3 de l'audit du 2026-12-20 (R140 à R148, la valeur du jeu du porteur) : éteint par défaut ; cette option
    /// allume les neuf règles pour ce match seulement, pour regarder. Elle exige --avec-tir-et-gardien (R140 note le tir sur
    /// la chance du modèle du tir, R133). Ce n'est pas un réglage du jeu : l'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecValeurDuJeu = "--avec-valeur-du-jeu";

    /// <summary>
    /// Chantier 4 de l'audit du 2026-12-20 (R149 à R157, la défense collective) : éteint par défaut ; cette option allume les
    /// neuf règles, et avec elles les lots 1 et 2 du cycle 2.6 (R116 à R125), pour ce match seulement. Elle exige
    /// --avec-pressing-sur-la-passe (R119 et R124 n'ont leur effet qu'avec R128 et R130). L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecDefenseCollective = "--avec-defense-collective";

    /// <summary>
    /// Lot de corrections du diagnostic du 2026-12-21 (R158 le tireur qui ne connaît pas le gardien, R159 la frappe qui
    /// monte, R160 la fermeture du porteur libre, R162 le gardien qui anticipe, R163 le gardien qui ferme l'angle) : éteint
    /// par défaut ; cette option allume ces cinq règles pour ce match seulement. Elle exige les options des chantiers 1 à 4
    /// (chaque règle retouche une règle de ces chantiers). L'empreinte change avec elle. R161 (la sortie gardée) n'en fait
    /// plus partie : voir <see cref="DrapeauAvecSortieGardee"/>.
    /// </summary>
    public const string DrapeauAvecCorrectionsDuDiagnostic = "--avec-corrections-du-diagnostic";

    /// <summary>
    /// R161, la sortie gardée, sortie du groupe des corrections du diagnostic le 2026-12-21 : codée à la lettre, elle ne
    /// tient pas son critère (les allers-retours de désignation montent d'environ 72 à 1043 par match, parce qu'un désigné
    /// dépassé est remplacé par un autre dépassé, 1086 fois par match) ; elle est à récrire. Cette option l'allume quand
    /// même, pour ce match seulement, pour la remesurer. Refusée sans --avec-corrections-du-diagnostic.
    /// </summary>
    public const string DrapeauAvecSortieGardee = "--avec-sortie-gardee";

    /// <summary>Pourquoi R161 est à part, en une phrase, pour les messages et l'aide (les nombres : lot différencié, graines 1 à 20, 2026-12-21).</summary>
    public const string PourquoiLaSortieGardeeEstAPart =
        "critère de la spécification non tenu (les allers-retours de désignation montent d'environ 72 à 1043 par match : un désigné dépassé est remplacé par un autre dépassé, 1086 fois par match) ; règle à récrire";

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : la sortie gardée (R161) sans les corrections du
    /// diagnostic. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerLesCorrectionsDuDiagnostic(bool avecSortieGardee, bool avecCorrections, string exemple)
    {
        if (avecSortieGardee && !avecCorrections)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecSortieGardee} exige aussi {DrapeauAvecCorrectionsDuDiagnostic} : R161 (le sortant garde la sortie) a été sortie de ce lot, {PourquoiLaSortieGardeeEstAPart}. Elle ne se mesure qu'avec lui.\n" +
                $"Ajoute {DrapeauAvecCorrectionsDuDiagnostic} (et les options des chantiers 1 à 4 qu'elle exige).\n" +
                $"Commande entière à écrire : {exemple} {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecCorrectionsDuDiagnostic} {DrapeauAvecSortieGardee}");
    }

    /// <summary>La ligne qui dit que la sortie gardée (R161) est allumée ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDeLaSortieGardeeAllumee(string suite) =>
        $"Sortie gardée (R161) allumée par l'option {DrapeauAvecSortieGardee} : éteinte dans le jeu et hors du lot de corrections, {PourquoiLaSortieGardeeEstAPart}. {suite}";

    /// <summary>
    /// Lot « valeur de la possession » du 2026-12-21 (R164 un lieu vaut aussi la passe qu'on y fera ensuite, R165 le même
    /// tir partout, R166 et R167 la conduite et l'attente lues dans le duel, R168 le tir écrit ce qui reste après lui, R169
    /// attendre ne vaut pas le même tir) : éteint par défaut ; cette option allume les six règles pour ce match seulement.
    /// Elle exige les options des chantiers 1 à 4 et --avec-corrections-du-diagnostic (ses règles retouchent la valeur du
    /// jeu du porteur, qui ne joue qu'avec eux). L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecValeurDeLaPossession = "--avec-valeur-de-la-possession";

    /// <summary>
    /// Chantier 5 de l'audit du 2026-12-20 (R170 la tête à sa portée, R171 on dispute le premier contact, R172 le dribble
    /// peut finir en faute, R173 le duel aérien peut finir en faute) : éteint par défaut ; cette option allume les quatre
    /// règles pour ce match seulement. Elle exige les options des chantiers 1 à 4 (ses situations et ses mesures sont
    /// écrites pour le moteur de ces chantiers). L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecContactsEtDuels = "--avec-contacts-et-duels";

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : les contacts et duels sans une des options des
    /// chantiers 1 à 4. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerLesChantiers1A4PourLesContacts(bool avecContactsEtDuels, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective, string exemple)
    {
        if (!avecContactsEtDuels) return;
        var manquent = new List<string>();
        if (!avecPressingSurLaPasse) manquent.Add(DrapeauAvecPressingSurLaPasse);
        if (!avecTirEtGardien) manquent.Add(DrapeauAvecTirEtGardien);
        if (!avecValeurDuJeu) manquent.Add(DrapeauAvecValeurDuJeu);
        if (!avecDefenseCollective) manquent.Add(DrapeauAvecDefenseCollective);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecContactsEtDuels} exige aussi les options des chantiers 1 à 4 : ses règles (R170 à R173 : la tête à sa portée, le premier contact disputé, la faute sur un dribble, la faute dans un duel aérien) se jugent sur le moteur de ces chantiers.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecContactsEtDuels}");
    }

    /// <summary>La ligne qui dit que les contacts et duels sont allumés ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDesContactsEtDuelsAllumes(string suite) =>
        $"Contacts et duels (R170 à R173) allumés par l'option {DrapeauAvecContactsEtDuels} : éteints dans le jeu, {suite}";

    /// <summary>
    /// Lot « jeu ouvert » du 2026-12-22 (R174 la réception disputée, R175 l'espace qui vaut, R176 la suite du choc, R177 le
    /// centre vers un partenaire, R179 les appels dans la surface, R180 le retard qui ralentit, R181 le suivant sort, R182
    /// le tacle sur la situation, R183 la faute du retard, R184 le dernier engage) : éteint par défaut ; cette option
    /// allume les dix règles pour ce match seulement (R178 s'allume avec le lot 15, R185 n'est pas codée). Elle exige les options des
    /// chantiers 1 à 5, des corrections et de la valeur de la possession. L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecJeuOuvert = "--avec-jeu-ouvert";

    /// <summary>Les sept options que --avec-jeu-ouvert exige, dans l'ordre où on les écrit.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeJeuOuvert = new[] { DrapeauAvecPressingSurLaPasse, DrapeauAvecTirEtGardien, DrapeauAvecValeurDuJeu, DrapeauAvecDefenseCollective, DrapeauAvecCorrectionsDuDiagnostic, DrapeauAvecValeurDeLaPossession, DrapeauAvecContactsEtDuels };

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le jeu ouvert sans une des options des chantiers
    /// 1 à 5, des corrections ou de la valeur de la possession. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeJeuOuvertExige(bool avecJeuOuvert, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, string exemple)
    {
        if (!avecJeuOuvert) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeJeuOuvert[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecJeuOuvert} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic et de la valeur de la possession : ses règles (R174 à R177, R179 à R184) retouchent la valeur du jeu du porteur, le duel prévu et la défense de ces chantiers, et ne se jugent qu'avec eux.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeJeuOuvert)} {DrapeauAvecJeuOuvert}");
    }

    /// <summary>La ligne qui dit que le jeu ouvert est allumé ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuJeuOuvertAllume(string suite) =>
        $"Jeu ouvert (R174 à R177, R179 à R184 ; R178, la tête au but, s'allume avec le lot 15 ; R185 pas encore codée) allumé par l'option {DrapeauAvecJeuOuvert} : éteint dans le jeu, {suite}";

    /// <summary>
    /// R174 à R185 (lot « jeu ouvert ») : le bloc « Jeu ouvert » d'un match, compteurs de la section 5 de la spécification
    /// que seul le moteur sait ; le même texte que le lot différencié. Des signaux, jamais des cibles. Rien, lot éteint.
    /// </summary>
    public static IReadOnlyList<string> LignesDuJeuOuvert(Jeu.Match.Agents.Etat.CompteursDuJeuOuvert? c)
    {
        if (c == null || !c.Regles.UneRegleAllumee) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        var lignes = new List<string>(Jeu.Lot.RenduDuLotDifferencie.JeuOuvert(cle => valeurs.GetValueOrDefault(cle), 1));
        lignes.Add($"  Règles allumées : {c.Regles.Noms()}.");
        return lignes;
    }

    /// <summary>
    /// Lot 12 « gardien, visée, soutien » du 2026-12-22 (R186 en jeu le gardien réagit au ballon, R187 le tireur vise un
    /// tiers du but, R188 suivre l'action, R189 arriver de la deuxième ligne, R190 se montrer entre les lignes, R191
    /// décrocher ou prendre la profondeur, R192 rentrer ou s'écarter) : éteint par défaut ; cette option allume les sept
    /// règles pour ce match seulement. Elle exige les huit options des lots précédents (pas --avec-sortie-gardee).
    /// L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecLot12 = "--avec-lot-12";

    /// <summary>Les huit options que --avec-lot-12 exige, dans l'ordre où on les écrit.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeLot12 = new[] { DrapeauAvecPressingSurLaPasse, DrapeauAvecTirEtGardien, DrapeauAvecValeurDuJeu, DrapeauAvecDefenseCollective, DrapeauAvecCorrectionsDuDiagnostic, DrapeauAvecValeurDeLaPossession, DrapeauAvecContactsEtDuels, DrapeauAvecJeuOuvert };

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le lot 12 sans une des huit options des lots
    /// précédents. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeLot12Exige(bool avecLot12, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, bool avecJeuOuvert, string exemple)
    {
        if (!avecLot12) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeLot12[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecLot12} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession et du jeu ouvert : ses règles (R186 à R192) retouchent le gardien, la visée du tir et le placement de ces lots, et ne se jugent qu'avec eux.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeLot12)} {DrapeauAvecLot12}");
    }

    /// <summary>La ligne qui dit que le lot 12 est allumé ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuLot12Allume(string suite) =>
        $"Lot 12 (R186 à R192 : le gardien réagit au ballon, le tireur vise un tiers du but, les milieux accompagnent et arrivent) allumé par l'option {DrapeauAvecLot12} : éteint dans le jeu, {suite}";

    /// <summary>
    /// R186 à R192 (lot 12) : le bloc « Lot 12 » d'un match, compteurs de la section 6 de la spécification que seul le
    /// moteur sait ; le même texte que le lot différencié. Des signaux, jamais des cibles. Rien, lot éteint.
    /// </summary>
    public static IReadOnlyList<string> LignesDuLot12(Jeu.Match.Agents.Etat.CompteursDuLot12? c)
    {
        if (c == null || !c.Regles.UneRegleAllumee) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        return Jeu.Lot.RenduDuLotDifferencie.Lot12(cle => valeurs.GetValueOrDefault(cle), 1);
    }

    /// <summary>
    /// Lot 13 « le gardien au moment du tir » du 2026-12-22 (R193 pendant la passe le gardien se place face à l'endroit où
    /// elle arrive, R194 il recule quand le plus grand danger est la passe suivante, R195 il est posé quand le ballon
    /// arrive, R196 le gardien en course part de sa vitesse, R197 la pause efface les duels) : éteint par défaut ; cette
    /// option allume les cinq règles pour ce match seulement. Elle exige les huit options des lots précédents et
    /// --avec-lot-12 (pas --avec-sortie-gardee). L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecLot13 = "--avec-lot-13";

    /// <summary>Les neuf options que --avec-lot-13 exige, dans l'ordre où on les écrit : les huit du lot 12, puis --avec-lot-12.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeLot13 = OptionsExigeesParLeLot12.Append(DrapeauAvecLot12).ToArray();

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le lot 13 sans une des neuf options des lots
    /// précédents. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeLot13Exige(bool avecLot13, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, bool avecJeuOuvert, bool avecLot12, string exemple)
    {
        if (!avecLot13) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12 };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeLot13[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecLot13} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession, du jeu ouvert et du lot 12 : ses règles (R193 à R197) retouchent le placement du gardien et son arrêt tels que ces lots les font, et ne se jugent qu'avec eux.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeLot13)} {DrapeauAvecLot13}");
    }

    /// <summary>La ligne qui dit que le lot 13 est allumé ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuLot13Allume(string suite) =>
        $"Lot 13 (R193 à R197 : pendant la passe le gardien se place face à l'endroit où elle arrive, il recule quand la passe suivante est le plus grand danger, il est posé quand le ballon arrive, le gardien en course part de sa vitesse, la pause efface les duels) allumé par l'option {DrapeauAvecLot13} : éteint dans le jeu, {suite}";

    /// <summary>
    /// R193 à R197 (lot 13) : le bloc « Lot 13 » d'un match, compteurs de la section 5 de la spécification que seul le
    /// moteur sait ; le même texte que le lot différencié. Des signaux, jamais des cibles. Rien, lot éteint (les mêmes
    /// compteurs, lot éteint, se lisent avec le programme de mesure : c'est l'« avant »).
    /// </summary>
    public static IReadOnlyList<string> LignesDuLot13(Jeu.Match.Agents.Etat.CompteursDuLot13? c)
    {
        if (c == null || !c.Regles.UneRegleAllumee) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        return Jeu.Lot.RenduDuLotDifferencie.Lot13(cle => valeurs.GetValueOrDefault(cle), 1);
    }

    /// <summary>
    /// Lot 14 « fermer le tireur » du 2026-12-22 (R198 la défense se place où la passe arrive, R199 près du but le premier
    /// arrivé sort dès la frappe, R200 on gêne le tireur de face, R201 les dépassés reviennent en courant) : éteint par
    /// défaut ; cette option allume les quatre règles pour ce match seulement. Elle exige les neuf options du lot 13 et
    /// --avec-lot-13 (pas --avec-sortie-gardee). L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecLot14 = "--avec-lot-14";

    /// <summary>Les dix options que --avec-lot-14 exige, dans l'ordre où on les écrit : les neuf du lot 13, puis --avec-lot-13.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeLot14 = OptionsExigeesParLeLot13.Append(DrapeauAvecLot13).ToArray();

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le lot 14 sans une des dix options des lots
    /// précédents. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeLot14Exige(bool avecLot14, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, bool avecJeuOuvert, bool avecLot12, bool avecLot13, string exemple)
    {
        if (!avecLot14) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13 };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeLot14[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecLot14} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession, du jeu ouvert, du lot 12 et du lot 13 : ses règles (R198 à R201) retouchent la désignation pendant la passe, la zone de danger et le tir tels que ces lots les font, et ne se jugent qu'avec eux.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeLot14)} {DrapeauAvecLot14}");
    }

    /// <summary>La ligne qui dit que le lot 14 est allumé ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuLot14Allume(string suite) =>
        $"Lot 14 (R198 à R201 : pendant la passe la défense se place face à l'endroit où elle arrive, près du but le premier arrivé sort dès la frappe, seul un défenseur placé devant le tireur le gêne, les milieux dépassés reviennent en courant) allumé par l'option {DrapeauAvecLot14} : éteint dans le jeu, {suite}";

    /// <summary>
    /// Lot 14b, « étalonnage de la précision » (décision de Raphaël du 2026-12-23) : éteint par défaut ; cette option
    /// multiplie, pour ce match seulement, la dispersion de tous les tirs (R131, largeur et hauteur) par UN coefficient,
    /// « tir.coefficient_dispersion_match », ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts (valeur sans
    /// source publiée). Elle exige les dix options du lot 14 et --avec-lot-14. L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecLot14b = "--avec-lot-14b";

    /// <summary>Les onze options que --avec-lot-14b exige, dans l'ordre où on les écrit : les dix du lot 14, puis --avec-lot-14.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeLot14b = OptionsExigeesParLeLot14.Append(DrapeauAvecLot14).ToArray();

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le lot 14b sans une des onze options des lots
    /// précédents. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeLot14bExige(bool avecLot14b, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, bool avecJeuOuvert, bool avecLot12, bool avecLot13, bool avecLot14, string exemple)
    {
        if (!avecLot14b) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14 };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeLot14b[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecLot14b} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession, du jeu ouvert et des lots 12, 13 et 14 : son coefficient de dispersion a été étalonné sur la part de tirs cadrés de matchs joués avec tous ces lots, et il ne multiplie que la dispersion du chantier 2 (R131).\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeLot14b)} {DrapeauAvecLot14b}");
    }

    /// <summary>
    /// Lot 15, « coups de pied arrêtés et cartons » (R202 à R211) : éteint par défaut ; cette option allume les dix règles
    /// pour ce match seulement (R206 est R178 du lot « jeu ouvert », qu'elle allume aussi). Elle exige les onze options du
    /// lot 14b et --avec-lot-14b. L'empreinte change avec elle.
    /// </summary>
    public const string DrapeauAvecLot15 = "--avec-lot-15";

    /// <summary>Les douze options que --avec-lot-15 exige, dans l'ordre où on les écrit : les onze du lot 14b, puis --avec-lot-14b.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLeLot15 = OptionsExigeesParLeLot14b.Append(DrapeauAvecLot14b).ToArray();

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : le lot 15 sans une des douze options des lots
    /// précédents. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLeLot15Exige(bool avecLot15, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective,
        bool avecCorrections, bool avecValeurDeLaPossession, bool avecContactsEtDuels, bool avecJeuOuvert, bool avecLot12, bool avecLot13, bool avecLot14, bool avecLot14b, string exemple)
    {
        if (!avecLot15) return;
        bool[] presentes = { avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, avecLot14b };
        var manquent = new List<string>();
        for (int i = 0; i < presentes.Length; i++)
            if (!presentes[i]) manquent.Add(OptionsExigeesParLeLot15[i]);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecLot15} exige aussi les options des chantiers 1 à 5, des corrections du diagnostic, de la valeur de la possession, du jeu ouvert et des lots 12, 13, 14 et 14b : le penalty, l'arrêt repoussé, la tête au but et le coup franc direct emploient le tir et le gardien du chantier 2 (R133, R135), le centre sur corner emploie le lot « jeu ouvert » (R177), et le lot a été écrit et mesuré avec tous ces lots.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLeLot15)} {DrapeauAvecLot15}");
    }

    /// <summary>La ligne qui dit que le lot 15 est allumé ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuLot15Allume(string suite) =>
        $"Lot 15 (R202 à R211 : une faute dans la surface donne un penalty, un ballon sorti par un défenseur derrière sa ligne donne un corner, l'arrêt au bout des bras repousse le ballon, on se place et on centre sur corner, la tête peut aller au but, un coup franc proche peut se tirer par-dessus un mur ou s'envoyer dans la surface, le carton suit la nature de la faute et l'exclu sort) allumé par l'option {DrapeauAvecLot15} : éteint dans le jeu, {suite}";

    /// <summary>
    /// R202 à R211 (lot 15) : le bloc « Lot 15 » d'un match, compteurs de la section 5 de la spécification que seul le
    /// moteur sait ; le même texte que le lot différencié. Des signaux, jamais des cibles. Rien, lot éteint (les compteurs
    /// marqués * se lisent alors avec le programme de mesure).
    /// </summary>
    public static IReadOnlyList<string> LignesDuLot15(Jeu.Match.Agents.Etat.CompteursDuLot15? c)
    {
        if (c == null || !c.Regles.UneRegleAllumee) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        return Jeu.Lot.RenduDuLotDifferencie.Lot15(cle => valeurs.GetValueOrDefault(cle), 1);
    }

    /// <summary>La ligne qui dit que le lot 14b est allumé, avec la valeur du coefficient lue au fichier ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDuLot14bAllume(double coefficient, string suite) =>
        $"Lot 14b (étalonnage de la précision : la dispersion de chaque tir, en largeur et en hauteur, est multipliée par {Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion} = {coefficient.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')}, une valeur ÉTALONNÉE sur la part de tirs cadrés réelle, pas sur les buts, sans source publiée) allumé par l'option {DrapeauAvecLot14b} : éteint dans le jeu, {suite}";

    /// <summary>
    /// R198 à R201 (lot 14) : le bloc « Lot 14 » d'un match, compteurs de la section 5 de la spécification que seul le
    /// moteur sait ; le même texte que le lot différencié. Des signaux, jamais des cibles. Rien, lot éteint (les mêmes
    /// compteurs, lot éteint, se lisent avec le programme de mesure : ce sont les causes du diagnostic).
    /// </summary>
    public static IReadOnlyList<string> LignesDuLot14(Jeu.Match.Agents.Etat.CompteursDuLot14? c)
    {
        if (c == null || !c.Regles.UneRegleAllumee) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        return Jeu.Lot.RenduDuLotDifferencie.Lot14(cle => valeurs.GetValueOrDefault(cle), 1);
    }

    /// <summary>Les cinq options que --avec-valeur-de-la-possession exige, dans l'ordre où on les écrit.</summary>
    public static readonly IReadOnlyList<string> OptionsExigeesParLaValeurDeLaPossession = new[] { DrapeauAvecPressingSurLaPasse, DrapeauAvecTirEtGardien, DrapeauAvecValeurDuJeu, DrapeauAvecDefenseCollective, DrapeauAvecCorrectionsDuDiagnostic };

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : la valeur de la possession sans une des options
    /// des chantiers 1 à 4 ou sans les corrections du diagnostic. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerCeQueLaValeurDeLaPossessionExige(bool avecValeurDeLaPossession, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu,
        bool avecDefenseCollective, bool avecCorrections, string exemple)
    {
        if (!avecValeurDeLaPossession) return;
        var manquent = new List<string>();
        if (!avecPressingSurLaPasse) manquent.Add(DrapeauAvecPressingSurLaPasse);
        if (!avecTirEtGardien) manquent.Add(DrapeauAvecTirEtGardien);
        if (!avecValeurDuJeu) manquent.Add(DrapeauAvecValeurDuJeu);
        if (!avecDefenseCollective) manquent.Add(DrapeauAvecDefenseCollective);
        if (!avecCorrections) manquent.Add(DrapeauAvecCorrectionsDuDiagnostic);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecValeurDeLaPossession} exige aussi les options des chantiers 1 à 4 et {DrapeauAvecCorrectionsDuDiagnostic} : ses règles (R164 à R169) retouchent la valeur du jeu du porteur, la chance du tir et la lecture du duel, qui ne jouent qu'avec eux.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", OptionsExigeesParLaValeurDeLaPossession)} {DrapeauAvecValeurDeLaPossession}");
    }

    /// <summary>La ligne qui dit que la valeur de la possession est allumée ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDeLaValeurDeLaPossessionAllumee(string suite) =>
        $"Valeur de la possession (R164 à R169) allumée par l'option {DrapeauAvecValeurDeLaPossession} : éteinte dans le jeu, {suite}";

    /// <summary>Les quatre options que --avec-corrections-du-diagnostic exige, dans l'ordre où on les écrit.</summary>
    public static readonly IReadOnlyList<string> ChantiersExigesParLesCorrections = new[] { DrapeauAvecPressingSurLaPasse, DrapeauAvecTirEtGardien, DrapeauAvecValeurDuJeu, DrapeauAvecDefenseCollective };

    /// <summary>
    /// Le refus commun à « match », « rejouer » et « lot --differencie » : les corrections du diagnostic sans une des options
    /// des chantiers 1 à 4. Le message donne la commande entière à écrire.
    /// </summary>
    public static void ExigerLesChantiers1A4(bool avecCorrections, bool avecPressingSurLaPasse, bool avecTirEtGardien, bool avecValeurDuJeu, bool avecDefenseCollective, string exemple)
    {
        if (!avecCorrections) return;
        var manquent = new List<string>();
        if (!avecPressingSurLaPasse) manquent.Add(DrapeauAvecPressingSurLaPasse);
        if (!avecTirEtGardien) manquent.Add(DrapeauAvecTirEtGardien);
        if (!avecValeurDuJeu) manquent.Add(DrapeauAvecValeurDuJeu);
        if (!avecDefenseCollective) manquent.Add(DrapeauAvecDefenseCollective);
        if (manquent.Count == 0) return;
        throw new ErreurDeCommande(
            $"L'option {DrapeauAvecCorrectionsDuDiagnostic} exige aussi les options des chantiers 1 à 4 : ses règles (R158, R159, R160, R162, R163) retouchent le tir et le gardien, la désignation du défenseur et la ligne qui recule, qui ne jouent qu'avec ces chantiers.\n" +
            $"Il manque : {string.Join(" ", manquent)}.\n" +
            $"Commande entière à écrire : {exemple} {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecCorrectionsDuDiagnostic}");
    }

    /// <summary>La ligne qui dit que les corrections du diagnostic sont allumées ; « suite » : ce que cela change pour la commande.</summary>
    public static string LigneDesCorrectionsAllumees(string suite) =>
        $"Corrections du diagnostic (R158, R159, R160, R162, R163 ; R161 à part, option {DrapeauAvecSortieGardee}) allumées par l'option {DrapeauAvecCorrectionsDuDiagnostic} : éteintes dans le jeu, {suite}";

    /// <summary>Le refus commun à « match », « rejouer » et « lot --differencie » : la défense collective sans le pressing sur la passe.</summary>
    public static void ExigerLePressingSurLaPasse(bool avecDefenseCollective, bool avecPressingSurLaPasse, string exemple)
    {
        if (avecDefenseCollective && !avecPressingSurLaPasse)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecDefenseCollective} exige aussi {DrapeauAvecPressingSurLaPasse} : elle allume les lots 1 et 2 (R116 à R125), et « sortir seulement couvert » (R119) et l'approche freinée (R124) n'ont leur effet qu'avec R128 et R130 (chantier 1).\n" +
                $"Ajoute {DrapeauAvecPressingSurLaPasse}.\nExemple : {exemple} {DrapeauAvecPressingSurLaPasse} {DrapeauAvecDefenseCollective}");
    }

    /// <summary>Ce que l'option --avec-defense-collective allume sur un moteur : les neuf règles du chantier 4 et les lots 1 et 2 (R116 à R125).</summary>
    public static void AllumerLaDefenseCollective(Jeu.Match.Agents.MoteurAgents agents)
    {
        agents.AvecDefenseCollective = true;
        agents.AvecFermetureDesLignes = true;
        agents.AvecSortirOuTenir = true;
    }

    /// <summary>Le refus commun à « match », « rejouer » et « lot --differencie » : la valeur du jeu sans le tir et le gardien.</summary>
    public static void ExigerLeTirEtLeGardien(bool avecValeurDuJeu, bool avecTirEtGardien, string exemple)
    {
        if (avecValeurDuJeu && !avecTirEtGardien)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecValeurDuJeu} exige aussi {DrapeauAvecTirEtGardien} : la valeur du jeu (R140) note le tir sur la chance du modèle du tir (R133, chantier 2).\n" +
                $"Ajoute {DrapeauAvecTirEtGardien}.\nExemple : {exemple} {DrapeauAvecTirEtGardien} {DrapeauAvecValeurDuJeu}");
    }

    public string Nom => "match";
    public string Exemple => "./simu match --graine 42";
    public string Resume => "Joue un match et écrit son journal. Même graine, même empreinte.";

    /// <summary>Le nom du fichier du journal d'une graine, relatif au dossier jeu/. Le même pour toutes les commandes.</summary>
    public static string FichierDuJournal(long graine) => $"sorties/matchs/match-{graine}.journal.jsonl";

    /// <summary>R115, compteur (j) : le fichier du détail des allers-retours de la désignation, à côté du journal (hors du journal).</summary>
    public static string FichierDesAllersRetours(long graine) => $"sorties/matchs/match-{graine}.allers-retours.txt";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments,
            new[] { OptionGraine, PreparationDuMatch.OptionMoteur, PreparationDuMatch.OptionScenario, OptionLots },
            new[] { DrapeauSansPositions, DrapeauNotesDuPorteur, DrapeauAvecRetoucheDuVaEtVient, DrapeauAvecFermetureDesLignes, DrapeauAvecSortirOuTenir, DrapeauAvecPressingSurLaPasse, DrapeauAvecTirEtGardien, DrapeauAvecValeurDuJeu, DrapeauAvecDefenseCollective, DrapeauAvecCorrectionsDuDiagnostic, DrapeauAvecSortieGardee, DrapeauAvecValeurDeLaPossession, DrapeauAvecContactsEtDuels, DrapeauAvecJeuOuvert, DrapeauAvecLot12, DrapeauAvecLot13, DrapeauAvecLot14, DrapeauAvecLot14b, DrapeauAvecLot15 });
        long graine = lus.Graine(Nom);
        bool ecrireLesPositions = !lus.Drapeau(DrapeauSansPositions);
        bool notesDuPorteur = lus.Drapeau(DrapeauNotesDuPorteur);
        string[] lotsDemandes = (lus.Valeur(OptionLots) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(x => x == "candidate" ? Balayage.Interrupteurs.Candidate : new[] { x }).Distinct().ToArray();
        foreach (string cle in lotsDemandes) Balayage.Interrupteurs.Trouver(cle);
        bool avecRetouche = lus.Drapeau(DrapeauAvecRetoucheDuVaEtVient);
        bool avecFermeture = lus.Drapeau(DrapeauAvecFermetureDesLignes);
        bool avecSortirOuTenir = lus.Drapeau(DrapeauAvecSortirOuTenir);
        bool avecPressingSurLaPasse = lus.Drapeau(DrapeauAvecPressingSurLaPasse);
        bool avecTirEtGardien = lus.Drapeau(DrapeauAvecTirEtGardien);
        bool avecValeurDuJeu = lus.Drapeau(DrapeauAvecValeurDuJeu);
        bool avecDefenseCollective = lus.Drapeau(DrapeauAvecDefenseCollective);
        bool avecCorrections = lus.Drapeau(DrapeauAvecCorrectionsDuDiagnostic);
        bool avecSortieGardee = lus.Drapeau(DrapeauAvecSortieGardee);
        bool avecValeurDeLaPossession = lus.Drapeau(DrapeauAvecValeurDeLaPossession);
        bool avecContactsEtDuels = lus.Drapeau(DrapeauAvecContactsEtDuels);
        bool avecJeuOuvert = lus.Drapeau(DrapeauAvecJeuOuvert);
        bool avecLot12 = lus.Drapeau(DrapeauAvecLot12);
        bool avecLot13 = lus.Drapeau(DrapeauAvecLot13);
        bool avecLot14 = lus.Drapeau(DrapeauAvecLot14);
        bool avecLot14b = lus.Drapeau(DrapeauAvecLot14b);
        bool avecLot15 = lus.Drapeau(DrapeauAvecLot15);
        // Le lot 15 avant tout : son refus donne la commande entière, les douze options d'un coup.
        ExigerCeQueLeLot15Exige(avecLot15, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, avecLot14b, Exemple);
        // Puis le lot 14b : son refus donne la commande entière, les onze options d'un coup.
        ExigerCeQueLeLot14bExige(avecLot14b, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, avecLot14, Exemple);
        // Puis le lot 14 : son refus donne la commande entière, les dix options d'un coup.
        ExigerCeQueLeLot14Exige(avecLot14, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, avecLot13, Exemple);
        // Puis le lot 13 : son refus donne la commande entière, les neuf options d'un coup.
        ExigerCeQueLeLot13Exige(avecLot13, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, avecLot12, Exemple);
        // Le lot 12 en premier : son refus donne la commande entière, les huit options d'un coup.
        ExigerCeQueLeLot12Exige(avecLot12, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, avecJeuOuvert, Exemple);
        // Le jeu ouvert d'abord : son refus donne la commande entière, les sept options d'un coup.
        ExigerCeQueLeJeuOuvertExige(avecJeuOuvert, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, avecValeurDeLaPossession, avecContactsEtDuels, Exemple);
        // La valeur de la possession ensuite : son refus donne la commande entière, quelle que soit l'option qui manque.
        ExigerCeQueLaValeurDeLaPossessionExige(avecValeurDeLaPossession, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, avecCorrections, Exemple);
        // De même pour les contacts et duels (chantier 5) : refusés sans les quatre options des chantiers 1 à 4.
        ExigerLesChantiers1A4PourLesContacts(avecContactsEtDuels, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, Exemple);
        ExigerLeTirEtLeGardien(avecValeurDuJeu, avecTirEtGardien, Exemple);
        ExigerLePressingSurLaPasse(avecDefenseCollective, avecPressingSurLaPasse, Exemple);
        ExigerLesCorrectionsDuDiagnostic(avecSortieGardee, avecCorrections, Exemple);
        ExigerLesChantiers1A4(avecCorrections, avecPressingSurLaPasse, avecTirEtGardien, avecValeurDuJeu, avecDefenseCollective, Exemple);

        PreparationDuMatch preparation = PreparationDuMatch.Preparer(contexte, lus, Exemple);
        EntreeDuMatch entree = preparation.Entree(graine, ecrireLesPositions);
        var agentsNotes = preparation.Moteur as Jeu.Match.Agents.MoteurAgents;
        if (notesDuPorteur && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauNotesDuPorteur} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : {Exemple} {DrapeauNotesDuPorteur}");
        if (avecRetouche && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecRetoucheDuVaEtVient} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défenseur qui sort sur le porteur.\n" +
                $"Exemple : {Exemple} {DrapeauAvecRetoucheDuVaEtVient}");
        if (avecFermeture && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecFermetureDesLignes} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de joueurs qui ferment les lignes de passe.\n" +
                $"Exemple : {Exemple} {DrapeauAvecFermetureDesLignes}");
        if (avecSortirOuTenir && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecSortirOuTenir} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défenseurs qui sortent sur le porteur.\n" +
                $"Exemple : {Exemple} {DrapeauAvecSortirOuTenir}");
        if (avecPressingSurLaPasse && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecPressingSurLaPasse} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défenseur désigné pendant une passe.\n" +
                $"Exemple : {Exemple} {DrapeauAvecPressingSurLaPasse}");
        if (avecTirEtGardien && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecTirEtGardien} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni tireur qui choisit sa visée ni gardien qui plonge.\n" +
                $"Exemple : {Exemple} {DrapeauAvecTirEtGardien}");
        if (avecValeurDuJeu && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecValeurDuJeu} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : {Exemple} {DrapeauAvecTirEtGardien} {DrapeauAvecValeurDuJeu}");

        if (avecDefenseCollective && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecDefenseCollective} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de défense qui se place.\n" +
                $"Exemple : {Exemple} {DrapeauAvecPressingSurLaPasse} {DrapeauAvecDefenseCollective}");

        if (avecCorrections && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecCorrectionsDuDiagnostic} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni tireur, ni gardien, ni défenseur qui sort.\n" +
                $"Exemple : {Exemple} {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecCorrectionsDuDiagnostic}");

        if (avecValeurDeLaPossession && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecValeurDeLaPossession} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de porteur qui note ses options.\n" +
                $"Exemple : {Exemple} {string.Join(" ", OptionsExigeesParLaValeurDeLaPossession)} {DrapeauAvecValeurDeLaPossession}");

        if (avecContactsEtDuels && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecContactsEtDuels} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni duel, ni tête, ni faute.\n" +
                $"Exemple : {Exemple} {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecContactsEtDuels}");

        if (avecJeuOuvert && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecJeuOuvert} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni porteur qui note ses options, ni défenseur désigné.\n" +
                $"Exemple : {Exemple} {string.Join(" ", OptionsExigeesParLeJeuOuvert)} {DrapeauAvecJeuOuvert}");

        if (avecLot12 && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecLot12} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni gardien qui plonge, ni tireur qui vise, ni milieu qui accompagne.\n" +
                $"Exemple : {Exemple} {string.Join(" ", OptionsExigeesParLeLot12)} {DrapeauAvecLot12}");

        if (avecLot13 && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecLot13} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a pas de gardien qui se place ni qui plonge.\n" +
                $"Exemple : {Exemple} {string.Join(" ", OptionsExigeesParLeLot13)} {DrapeauAvecLot13}");

        if (avecLot14 && agentsNotes == null)
            throw new ErreurDeCommande(
                $"L'option {DrapeauAvecLot14} ne vaut que pour le moteur à agents : le moteur « {preparation.Moteur.Nom} » n'a ni défenseur désigné pendant la passe, ni zone de danger.\n" +
                $"Exemple : {Exemple} {string.Join(" ", OptionsExigeesParLeLot14)} {DrapeauAvecLot14}");

        // Lot 14b : pas de refus propre pour un autre moteur que « agents ». L'option exige --avec-pressing-sur-la-passe
        // (et les dix autres), que ce moteur refuse déjà plus haut, en clair : un second refus ici ne serait jamais atteint.

        string relatif = FichierDuJournal(graine);
        string complet = Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(complet)!);
        string relatifDesNotes = NotesDuPorteurEnFichier.Fichier(graine);

        Fin fin;
        long decisions = 0;
        NotesDuPorteurEnFichier? notes = notesDuPorteur
            ? new NotesDuPorteurEnFichier(Path.Combine(contexte.Racine, relatifDesNotes.Replace('/', Path.DirectorySeparatorChar)), graine, Path.GetFileName(relatif))
            : null;
        try
        {
            // Les notes passent par un observateur du moteur, hors du journal : le journal écrit est le même que sans elles.
            if (agentsNotes != null) agentsNotes.NotesDuPorteur = notes == null ? null : notes.Ecrire;
            // La retouche n'est allumée que pour ce match : le moteur est rendu éteint dans le « finally ».
            if (agentsNotes != null) agentsNotes.AvecRetoucheDuVaEtVient = avecRetouche;
            // De même pour le lot 1 du cycle 2.6 (les trois règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecFermetureDesLignes = avecFermeture;
            // De même pour le lot 2 du cycle 2.6 (les sept règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecSortirOuTenir = avecSortirOuTenir;
            // De même pour le chantier 1 (pressing sur la passe, les cinq règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecPressingSurLaPasse = avecPressingSurLaPasse;
            // De même pour le chantier 2 (le tir et le gardien, les neuf règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecTirEtGardien = avecTirEtGardien;
            // De même pour le chantier 3 (la valeur du jeu, les neuf règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecValeurDuJeu = avecValeurDuJeu;
            // De même pour le chantier 4 (la défense collective : les neuf règles, et les lots 1 et 2 avec elles).
            if (agentsNotes != null && avecDefenseCollective) AllumerLaDefenseCollective(agentsNotes);
            // De même pour le lot de corrections du diagnostic (ses cinq règles d'un coup ; R161 à part, par son option).
            if (agentsNotes != null) { agentsNotes.AvecCorrectionsDuDiagnostic = avecCorrections; agentsNotes.AvecSortieGardee = avecSortieGardee; }
            // De même pour le lot « valeur de la possession » (les six règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecValeurDeLaPossession = avecValeurDeLaPossession;
            // De même pour le chantier 5 (contacts et duels, les quatre règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecContactsEtDuels = avecContactsEtDuels;
            // De même pour le lot « jeu ouvert » (les dix règles codées d'un coup).
            if (agentsNotes != null) agentsNotes.AvecJeuOuvert = avecJeuOuvert;
            // De même pour le lot 12 (les sept règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecLot12 = avecLot12;
            // De même pour le lot 13 (les cinq règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecLot13 = avecLot13;
            // De même pour le lot 14 (les quatre règles d'un coup).
            if (agentsNotes != null) agentsNotes.AvecLot14 = avecLot14;
            // De même pour le lot 14b (l'étalonnage de la précision : un interrupteur à part).
            if (agentsNotes != null) agentsNotes.AvecPrecisionEtalonnee = avecLot14b;
            // De même pour le lot 15 (les dix règles d'un coup, R178 comprise) ; jamais écrit sans l'option, pour ne pas toucher R178.
            if (agentsNotes != null && avecLot15) agentsNotes.AvecLot15 = true;
            // Outil de mesure (2026-12-25) : --lots a,b,c allume les lots de la liste unique des interrupteurs, comme « rejouer --lots »,
            // pour écrire les notes du porteur d'une configuration que les options --avec-… ne savent pas dire (R212 à R222).
            if (agentsNotes != null && lotsDemandes.Length > 0) Balayage.Interrupteurs.Appliquer(agentsNotes, lotsDemandes);
            using (var fichier = new FileStream(complet, FileMode.Create, FileAccess.Write))
            {
                fin = JournalDuMatch.Enregistrer(JournalDuMatch.Jouer(preparation.Moteur, entree), fichier, entree.Options);
            }
            if (notes != null)
            {
                notes.Terminer(fin.Empreinte);
                decisions = notes.Decisions;
            }
        }
        finally
        {
            if (agentsNotes != null) { agentsNotes.NotesDuPorteur = null; agentsNotes.AvecRetoucheDuVaEtVient = false; agentsNotes.AvecFermetureDesLignes = false; agentsNotes.AvecSortirOuTenir = false; agentsNotes.AvecPressingSurLaPasse = false; agentsNotes.AvecTirEtGardien = false; agentsNotes.AvecValeurDuJeu = false; agentsNotes.AvecDefenseCollective = false; agentsNotes.AvecCorrectionsDuDiagnostic = false; agentsNotes.AvecSortieGardee = false; agentsNotes.AvecValeurDeLaPossession = false; agentsNotes.AvecContactsEtDuels = false; agentsNotes.AvecJeuOuvert = false; agentsNotes.AvecLot12 = false; agentsNotes.AvecLot13 = false; agentsNotes.AvecLot14 = false; agentsNotes.AvecPrecisionEtalonnee = false; if (avecLot15) agentsNotes.AvecLot15 = false; }
            notes?.Dispose();
        }

        TextWriter sortie = contexte.Sortie;
        preparation.AfficherLeChoix(sortie);
        sortie.WriteLine($"Graine    : {graine}");
        sortie.WriteLine($"Équipes   : {entree.Equipes.A.Nom} (ronds) contre {entree.Equipes.B.Nom} (carrés)");
        sortie.WriteLine($"Match joué : {fin.Pas} pas simulés, {fin.Evenements} événements.");
        sortie.WriteLine($"Empreinte : {fin.Empreinte}");
        sortie.WriteLine($"Journal écrit dans : {relatif}");
        if (!ecrireLesPositions)
            sortie.WriteLine("Positions non écrites dans le fichier (option --sans-positions) : l'empreinte est la même qu'avec elles.");
        if (lotsDemandes.Length > 0)
            sortie.WriteLine($"Lots allumés par l'option {OptionLots} : {Balayage.Interrupteurs.Nom(lotsDemandes)} ; éteints dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecRetouche)
            sortie.WriteLine($"Retouche du va-et-vient (R115, tour 2) allumée par l'option {DrapeauAvecRetoucheDuVaEtVient} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecFermeture)
            sortie.WriteLine($"Fermeture des lignes (R116 à R118) allumée par l'option {DrapeauAvecFermetureDesLignes} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecSortirOuTenir)
            sortie.WriteLine($"Sortir ou tenir (R119 à R125) allumé par l'option {DrapeauAvecSortirOuTenir} : éteint dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecPressingSurLaPasse)
            sortie.WriteLine($"Pressing sur la passe (R126 à R130) allumé par l'option {DrapeauAvecPressingSurLaPasse} : éteint dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecTirEtGardien)
            sortie.WriteLine($"Tir et gardien (R131 à R139) allumés par l'option {DrapeauAvecTirEtGardien} : éteints dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecValeurDuJeu)
            sortie.WriteLine($"Valeur du jeu (R140 à R148) allumée par l'option {DrapeauAvecValeurDuJeu} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecDefenseCollective)
            sortie.WriteLine($"Défense collective (R149 à R157, avec les lots 1 et 2, R116 à R125) allumée par l'option {DrapeauAvecDefenseCollective} : éteinte dans le jeu, l'empreinte n'est pas celle du jeu.");
        if (avecCorrections)
            sortie.WriteLine(LigneDesCorrectionsAllumees("l'empreinte n'est pas celle du jeu."));
        if (avecSortieGardee)
            sortie.WriteLine(LigneDeLaSortieGardeeAllumee("L'empreinte n'est pas celle du lot de corrections."));
        if (avecValeurDeLaPossession)
            sortie.WriteLine(LigneDeLaValeurDeLaPossessionAllumee("l'empreinte n'est pas celle du jeu."));
        if (avecContactsEtDuels)
            sortie.WriteLine(LigneDesContactsEtDuelsAllumes("l'empreinte n'est pas celle du jeu."));
        if (avecJeuOuvert)
            sortie.WriteLine(LigneDuJeuOuvertAllume("l'empreinte n'est pas celle du jeu."));
        if (avecLot12)
            sortie.WriteLine(LigneDuLot12Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot13)
            sortie.WriteLine(LigneDuLot13Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot14)
            sortie.WriteLine(LigneDuLot14Allume("l'empreinte n'est pas celle du jeu."));
        if (avecLot14b)
            sortie.WriteLine(LigneDuLot14bAllume(preparation.Reglages.Demander(Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion), "l'empreinte n'est pas celle du jeu."));
        if (avecLot15)
            sortie.WriteLine(LigneDuLot15Allume("l'empreinte n'est pas celle du jeu."));
        if (notesDuPorteur)
            sortie.WriteLine($"Notes du porteur écrites dans : {relatifDesNotes} ({decisions} décisions ; hors du journal, l'empreinte est la même que sans l'option).");
        // Mesures P12 : lues dans le journal qu'on vient d'écrire (un signal, pas un verdict). R114 : dans la même lecture,
        // les duels au sol au pas d'une frappe du même porteur.
        var duelsEtFrappes = new Jeu.Mesures.DuelsAuPasDUneFrappe();
        using (var lecture = new StreamReader(complet, new System.Text.UTF8Encoding(false)))
        {
            sortie.WriteLine();
            IEnumerable<LigneDuJournal> lignes = LectureDuJournal.Lire(lecture).Select(l => { duelsEtFrappes.Lire(l); return l; });
            Jeu.Mesures.MesuresDUnMatch mesures = Jeu.Mesures.CalculDesMesures.Mesurer(lignes);
            foreach (string ligne in Jeu.Lot.RenduDuLot.DefenseDesTirs(new[] { mesures }))
                sortie.WriteLine(ligne);
            // Étape 2.5b : fautes, duels et tacles du match, avec le repère réel à côté (un signal, jamais un verdict).
            // Seulement pour le moteur à agents : le moteur factice n'a ni faute ni duel (comme pour les tacles sans objet plus bas).
            if (preparation.Moteur is Jeu.Match.Agents.MoteurAgents)
            {
                sortie.WriteLine();
                foreach (string ligne in Jeu.Lot.RenduDuLot.DuelsEtFautes(new[] { mesures }))
                    sortie.WriteLine(ligne);
            }
        }
        // R114 (point 102) : deux compteurs, sans ligne de journal (format à confirmer par le CTO). Seulement pour le
        // moteur à agents : le moteur factice n'a pas de duels.
        if (preparation.Moteur is Jeu.Match.Agents.MoteurAgents agents && agents.CompteursDesDuels is { } duels)
        {
            sortie.WriteLine();
            foreach (string ligne in LignesDesTaclesSansObjet(duels.TaclesSansObjet, duelsEtFrappes.AuPasDUneFrappe))
                sortie.WriteLine(ligne);
        }
        // R106, R107 et R115 (2026-12-15) : compteurs comptés pendant le jeu par la Décision, hors du journal.
        if (preparation.Moteur is Jeu.Match.Agents.MoteurAgents moteurAgents && moteurAgents.CompteursDeLaCompensation is { } compensation)
        {
            sortie.WriteLine();
            // R115, compteur (j) : le détail des allers-retours, dans un fichier à part (jamais le journal) ; sa ligne
            // ferme le bloc de R115.
            string? relatifDesAllersRetours = null;
            if (moteurAgents.CompteursDeLaDesignation is { AccesAuPointDeCadrage: true } designation)
            {
                relatifDesAllersRetours = FichierDesAllersRetours(graine);
                File.WriteAllLines(Path.Combine(contexte.Racine, relatifDesAllersRetours.Replace('/', Path.DirectorySeparatorChar)),
                    LignesDesAllersRetours(designation, graine), new System.Text.UTF8Encoding(false));
            }
            foreach (string ligne in LignesDeLaCompensation(compensation, moteurAgents.CompteursDeLaDesignation, relatifDesAllersRetours))
                sortie.WriteLine(ligne);
            // R116 à R118 (cycle 2.6, lot 1) : le bloc des compteurs de la fermeture des lignes, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDeLaFermeture(moteurAgents.CompteursDeLaFermeture))
                sortie.WriteLine(ligne);
            // R119 à R125 (cycle 2.6, lot 2) : le bloc des compteurs de « sortir ou tenir », hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDeSortirOuTenir(moteurAgents.CompteursDeSortirOuTenir))
                sortie.WriteLine(ligne);
            // R126 à R130 (chantier 1) : le bloc des compteurs du pressing sur la passe, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDuPressingSurLaPasse(moteurAgents.CompteursDuPressingSurLaPasse, moteurAgents.CompteursDeLaDesignation, moteurAgents.CompteursDeSortirOuTenir))
                sortie.WriteLine(ligne);
            // R131 à R139 (chantier 2) : le bloc des compteurs du tir et du gardien, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDuTirEtDuGardien(moteurAgents.CompteursDuTirEtDuGardien, moteurAgents.ModeleDuTir, avecTirEtGardien))
                sortie.WriteLine(ligne);
            // R140 à R148 (chantier 3) : le bloc des compteurs de la valeur du jeu, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDeLaValeurDuJeu(moteurAgents.CompteursDeLaValeurDuJeu, avecValeurDuJeu))
                sortie.WriteLine(ligne);
            // R149 à R157 (chantier 4) : le bloc des compteurs de la défense collective, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDeLaDefenseCollective(moteurAgents.CompteursDeLaDefenseCollective))
                sortie.WriteLine(ligne);
            // R158 à R163 (lot de corrections du diagnostic) : le bloc des compteurs, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDesCorrectionsDuDiagnostic(moteurAgents.CompteursDesCorrectionsDuDiagnostic))
                sortie.WriteLine(ligne);
            // R164 à R169 (lot « valeur de la possession ») : le bloc des compteurs, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDeLaValeurDeLaPossession(moteurAgents.CompteursDeLaValeurDeLaPossession, moteurAgents.CompteursDeLaValeurDuJeu))
                sortie.WriteLine(ligne);
            // R170 à R173 (chantier 5, contacts et duels) : le bloc des compteurs, hors du journal.
            sortie.WriteLine();
            foreach (string ligne in LignesDesContactsEtDuels(moteurAgents.CompteursDesContactsEtDuels))
                sortie.WriteLine(ligne);
            // R174 à R185 (lot « jeu ouvert ») : le bloc des compteurs, hors du journal ; rien, lot éteint.
            IReadOnlyList<string> jeuOuvert = LignesDuJeuOuvert(moteurAgents.CompteursDuJeuOuvert);
            if (jeuOuvert.Count > 0) sortie.WriteLine();
            foreach (string ligne in jeuOuvert)
                sortie.WriteLine(ligne);
            // R186 à R192 (lot 12) : le bloc des compteurs, hors du journal ; rien, lot éteint.
            IReadOnlyList<string> lot12 = LignesDuLot12(moteurAgents.CompteursDuLot12);
            if (lot12.Count > 0) sortie.WriteLine();
            foreach (string ligne in lot12)
                sortie.WriteLine(ligne);
            // R193 à R197 (lot 13) : le bloc des compteurs, hors du journal ; rien, lot éteint.
            IReadOnlyList<string> lot13 = LignesDuLot13(moteurAgents.CompteursDuLot13);
            if (lot13.Count > 0) sortie.WriteLine();
            foreach (string ligne in lot13)
                sortie.WriteLine(ligne);
            // R198 à R201 (lot 14) : le bloc des compteurs, hors du journal ; rien, lot éteint.
            IReadOnlyList<string> lot14 = LignesDuLot14(moteurAgents.CompteursDuLot14);
            if (lot14.Count > 0) sortie.WriteLine();
            foreach (string ligne in lot14)
                sortie.WriteLine(ligne);
            // R202 à R211 (lot 15) : le bloc des compteurs, hors du journal ; rien, lot éteint.
            IReadOnlyList<string> lot15 = LignesDuLot15(moteurAgents.CompteursDuLot15);
            if (lot15.Count > 0) sortie.WriteLine();
            foreach (string ligne in lot15)
                sortie.WriteLine(ligne);
        }
        Sorties.AvertirSiTropLourd(contexte);
        return Application.CodeReussite;
    }

    /// <summary>
    /// R114 : les deux lignes du bloc de fin. Des signaux, jamais des cibles ; la seconde doit valoir 0 sur toute graine
    /// (test de logique : un tacle ne fait plus de duel quand le porteur frappe au même pas).
    /// </summary>
    public static IReadOnlyList<string> LignesDesTaclesSansObjet(long taclesSansObjet, int duelsAuPasDUneFrappe) => new[]
    {
        $"Tacles sans objet (ballon parti au même pas, R114) : {taclesSansObjet}",
        $"Duels au sol au pas d'une frappe du même porteur : {duelsAuPasDUneFrappe}, attendu 0. {(duelsAuPasDUneFrappe == 0 ? "CORRECT" : "ANORMAL : donne cet écran au CEO")}",
    };

    /// <summary>
    /// R106, R107 et R115 : les lignes du bloc de fin. Des signaux, jamais des cibles ; seul le test 23 de R115 a une valeur
    /// attendue (0 : un test de logique). R115 allumée (toujours dans le jeu ; sa retouche du tour 2, non) : dix lignes sur la désignation du défenseur
    /// qui sort, à la place de celle des relais de R106 (R115 remplace le rang et le cas (e) de R106 : ces deux compteurs
    /// y restent à 0), plus la ligne qui donne le fichier du détail des allers-retours quand il est écrit. R115 éteinte
    /// (tests seulement) : la ligne des relais de R106. Puis la ligne de R107.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaCompensation(Jeu.Match.Agents.Decision.CompteursDeLaCompensation c,
        Jeu.Match.Agents.Decision.CompteursDeLaDesignation? designation = null, string? fichierDesAllersRetours = null)
    {
        var lignes = new List<string>();
        if (designation is { AccesAuPointDeCadrage: true })
        {
            lignes.AddRange(LignesDeLaDesignation(designation));
            if (fichierDesAllersRetours is not null) lignes.Add($"  Détail de chaque aller-retour (j) écrit dans : {fichierDesAllersRetours}");
        }
        else lignes.Add($"Relais de compensation (R106, cas (e)) : {c.Relais} ; désignations où un joueur dépassé a cédé la place : {c.RangDecisif}");
        lignes.Add($"Retours de ligne en course (R107) : {c.JoueursPasDeRetourDeLigne} joueurs-pas ({Virgule((double)c.JoueursPasDeRetourDeLigne / Jeu.Match.Agents.MoteurAgents.PasParSeconde, "0.0")} s de course cumulées)");
        return lignes;
    }

    /// <summary>
    /// R116 à R118 (cycle 2.6, lot 1) : le bloc « Fermeture des lignes ». Lot éteint (par défaut) : une ligne qui le dit et
    /// donne l'option qui l'allume ; rien n'a été compté. Allumé : les compteurs (a) à (d) de la section 4 de la
    /// spécification. Des signaux, jamais des cibles.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaFermeture(Jeu.Match.Agents.Decision.CompteursDeLaFermeture? c)
    {
        if (c is not { Ombre: true })
            return new[] { $"Fermeture des lignes (R116 à R118) : éteinte par défaut ; pour l'allumer : {DrapeauAvecFermetureDesLignes}" };
        string Moyenne(long x) => c.EquipesPas == 0 ? "sans objet" : Virgule((double)x / c.EquipesPas, "0.00");
        return new[]
        {
            $"Fermeture des lignes (R116 à R118) : des signaux, pas des cibles. Règles allumées : R116{(c.Repartition ? ", R117" : "")}{(c.DejaFermees ? ", R118" : "")}.",
            $"  Joueurs-pas (cibles de la décision) en motif ombre : {c.JoueursPasOmbre} ; marquage : {c.JoueursPasMarquage} ; coupe_ligne : {c.JoueursPasCoupeLigne}",
            $"  Équipes-pas où le lot joue (sans ballon, ballon en jeu) : {c.EquipesPas} ; par équipe-pas, menaces vues {Moyenne(c.MenacesVues)}, fermées {Moyenne(c.MenacesFermees)}, dont déjà fermées (R118) {Moyenne(c.MenacesDejaFermees)}",
            $"  Menaces restées ouvertes faute de candidat : {c.MenacesOuvertes} ({Moyenne(c.MenacesOuvertes)} par équipe-pas)",
            $"  Relais (une menace qui passe d'un joueur à un autre d'un pas au suivant) : {c.Relais} ; changements de menace d'un même joueur : {c.ChangementsParJoueur}",
        };
    }

    /// <summary>
    /// R119 à R125 (cycle 2.6, lot 2) : le bloc « Sortir ou tenir », compteurs (a) à (j) de la section 4 de la spécification.
    /// Des signaux, jamais des cibles. Les relevés (b), (d), (e), (g), (h), (i) sont comptés lot éteint aussi, pour comparer
    /// avant et après ; (a), (c), (f), (j) n'ont un sens qu'avec leur règle.
    /// </summary>
    public static IReadOnlyList<string> LignesDeSortirOuTenir(Jeu.Match.Agents.Decision.CompteursDeSortirOuTenir? c)
    {
        if (c == null) return Array.Empty<string>();
        string[] noms = { "R119", "R120", "R121", "R122", "R123", "R124", "R125" };
        string allumees = c.UneRegleAllumee
            ? "règles allumées : " + string.Join(", ", noms.Where((_, i) => c.Regles[i]))
            : $"éteint par défaut ; pour l'allumer : {DrapeauAvecSortirOuTenir}";
        string Part(long x, long sur) => sur == 0 ? "sans objet" : Virgule(100.0 * x / sur, "0.0") + " %";
        string Classes(Jeu.Match.Agents.Decision.Repartition r, string unite)
        {
            if (r.Nombre == 0) return "aucune mesure";
            var morceaux = new List<string>();
            for (int i = 0; i < r.Comptes.Length; i++)
            {
                string classe = i == 0 ? $"{Virgule(r.Bornes[0], "0.#")} {unite} ou moins"
                    : i == r.Bornes.Count ? $"plus de {Virgule(r.Bornes[^1], "0.#")}"
                    : $"{Virgule(r.Bornes[i - 1], "0.#")} à {Virgule(r.Bornes[i], "0.#")}";
                morceaux.Add($"{classe} : {r.Comptes[i]} ({Part(r.Comptes[i], r.Nombre)})");
            }
            return $"{r.Nombre} mesures, moyenne {Virgule(r.Moyenne, "0.00")} {unite}, plus grande {Virgule(r.Plus, "0.00")} ; " + string.Join(" ; ", morceaux);
        }
        return new[]
        {
            $"Sortir ou tenir (R119 à R125) : des signaux, pas des cibles ; {allumees}.",
            $"  (a) Désignations où un défenseur de la ligne a été écarté faute de couverture (R119) : {c.EcartesFauteDeCouverture}, dont sans personne retenu : {c.EcartesFauteDeCouvertureSansPersonne}",
            $"  (b) Pas hors zone avec un porteur sans défenseur désigné : {c.PasSansDesigne} sur {c.PasHorsZoneAvecUnPorteur} ({Part(c.PasSansDesigne, c.PasHorsZoneAvecUnPorteur)})",
            $"  (c) Pas où le sortant cadre en angle (R120) : sur la passe la plus dangereuse {c.PasSurUnePasse} ; tourné vers l'intérieur {c.PasTourneVersLInterieur}",
            $"  (d) Changements de couvreur pour un même sortant : {c.ChangementsDeCouvreur}",
            $"  (e) Pas où deux membres de la ligne marquent le même adversaire (hors zone) : {c.PasAvecUnDoublon}",
            $"  (f) Désignations où un défenseur de la ligne a été écarté par la profondeur (R123) : {c.EcartesParLaProfondeur}",
            $"  (g) Profondeur des sorties de la ligne (point de rencontre devant la ligne, à la désignation) : {Classes(c.Profondeurs, "m")}",
            $"  (h) Vitesse du sortant au premier pas à {Virgule(Jeu.Match.Agents.Decision.CompteursDeSortirOuTenir.DistanceDeLaMesureH, "0")} m ou moins du porteur : {Classes(c.VitessesALApproche, "m/s")}",
            $"  (i) Pendant la sortie d'un membre de la ligne, plus grand intervalle en largeur de la ligne (sortant exclu, positions réelles), par pas : {Classes(c.Intervalles, "m")}",
            $"  (j) Joueurs-pas de la ligne en motif resserrement : centraux {c.ResserrementCentraux}, latéraux {c.ResserrementLateraux} ; en couverture : centraux {c.CouvertureCentraux}, latéraux {c.CouvertureLateraux}",
        };
    }

    /// <summary>
    /// R126 à R130 (chantier 1 de l'audit du 2026-12-20) : le bloc « Pressing sur la passe », compteurs (a) à (f) de la
    /// section 3 de la spécification. Des signaux, jamais des cibles. (a), (c), (e) et (f) sont relevés chantier éteint
    /// aussi, avec la même mesure, pour comparer avant et après ; (b) et (d) n'ont un sens qu'avec R126.
    /// </summary>
    /// <summary>
    /// R131 à R139 (chantier 2) : le bloc « Tir et gardien », compteurs (b) à (e) de la spécification. Des signaux à lire à
    /// côté des sources (fiche recherche/tactique/10), jamais des cibles. Le compteur (a), la conversion par bande à côté
    /// du p estimé, est la section 4 du lot différencié (« ./simu lot --matchs 20 --differencie »).
    /// </summary>
    /// <summary>
    /// R164 à R169 (lot « valeur de la possession ») : le bloc « Valeur de la possession » d'un match, compteurs (a) à (f) de
    /// la section 5 de la spécification ; le même texte que le lot différencié. Des signaux, jamais des cibles. Éteint (par
    /// défaut) : les mêmes mesures, et la ligne qui donne la commande. « valeurDuJeu » : pour le coût (lieux évalués).
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaValeurDeLaPossession(Jeu.Match.Agents.Decision.CompteursDeLaValeurDeLaPossession? c, Jeu.Match.Agents.Decision.CompteursDeLaValeurDuJeu? valeurDuJeu)
    {
        if (c == null) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        long lieux = valeurDuJeu?.LieuxEvalues ?? 0;
        var lignes = new List<string>(Jeu.Lot.RenduDuLotDifferencie.ValeurDeLaPossession(cle => valeurs.GetValueOrDefault(cle), 1, lieux));
        lignes.Add(c.Regles.UneRegleAllumee
            ? $"  Règles allumées : {c.Regles.Noms()}."
            : $"  Pour allumer le lot : {string.Join(" ", OptionsExigeesParLaValeurDeLaPossession)} {DrapeauAvecValeurDeLaPossession}");
        return lignes;
    }

    /// <summary>
    /// R170 à R173 (chantier 5) : le bloc « Contacts et duels » d'un match, compteurs (a) à (d) de la section 5 de la
    /// spécification ; le même texte que le lot différencié. Des signaux, jamais des cibles. Éteint (par défaut) : les mêmes
    /// mesures, et la ligne qui donne la commande.
    /// </summary>
    public static IReadOnlyList<string> LignesDesContactsEtDuels(Jeu.Match.Agents.Etat.CompteursDesContactsEtDuels? c)
    {
        if (c == null) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        var lignes = new List<string>(Jeu.Lot.RenduDuLotDifferencie.ContactsEtDuels(cle => valeurs.GetValueOrDefault(cle), 1));
        lignes.Add(c.Regles.UneRegleAllumee
            ? $"  Règles allumées : {c.Regles.Noms()}."
            : $"  Pour allumer le chantier : {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecContactsEtDuels}");
        return lignes;
    }

    /// <summary>
    /// R158 à R163 (lot de corrections du diagnostic) : le bloc « Corrections du diagnostic » d'un match, compteurs (a) à (d)
    /// de la section 5 de la spécification ; le même texte que le lot différencié. Des signaux, jamais des cibles. Éteint
    /// (par défaut) : les mêmes mesures, et la ligne qui donne la commande.
    /// </summary>
    public static IReadOnlyList<string> LignesDesCorrectionsDuDiagnostic(Jeu.Match.Agents.Etat.CompteursDesCorrectionsDuDiagnostic? c)
    {
        if (c == null) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        var lignes = new List<string>(Jeu.Lot.RenduDuLotDifferencie.CorrectionsDuDiagnostic(cle => valeurs.GetValueOrDefault(cle), 1));
        lignes.Add(c.Regles.UneRegleAllumee
            ? $"  Règles allumées : {c.Regles.Noms()}."
            : $"  Pour allumer le lot : {string.Join(" ", ChantiersExigesParLesCorrections)} {DrapeauAvecCorrectionsDuDiagnostic}");
        return lignes;
    }

    /// <summary>
    /// R149 à R157 (chantier 4) : le bloc « Défense collective » d'un match, compteurs (a) à (e) et (g) de la section 5 de la
    /// spécification ; le même texte que le lot différencié. Des signaux, jamais des cibles. Éteint (par défaut) : les mêmes
    /// mesures, et la ligne qui donne l'option.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaDefenseCollective(Jeu.Match.Agents.Etat.CompteursDeLaDefenseCollective? c)
    {
        if (c == null) return Array.Empty<string>();
        var valeurs = c.EnEntiers().ToDictionary(x => x.Cle, x => x.Valeur);
        var lignes = new List<string>(Jeu.Lot.RenduDuLotDifferencie.DefenseCollective(cle => valeurs.GetValueOrDefault(cle), 1, c.ApresLArret.Keys.ToList()));
        lignes.Add(c.Regles.UneRegleAllumee
            ? $"  Règles allumées : {c.Regles.Noms()}."
            : $"  Pour allumer le chantier : {DrapeauAvecPressingSurLaPasse} {DrapeauAvecDefenseCollective}");
        return lignes;
    }

    /// <summary>
    /// R140 à R148 (chantier 3) : le bloc « Valeur du jeu », compteurs (a), (c) et (e) de la spécification, comptés par la
    /// Décision à chaque décision du porteur, chantier allumé ou non. Des signaux à lire à côté des fiches de la Recherche
    /// (fiches tactiques 06 et 08, fiche statistiques 04), jamais des cibles. Les compteurs (b) (passes par direction,
    /// changements d'aile) et (d) (dribbles réussis) se lisent dans le journal : sections 6 et 7 du lot différencié.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaValeurDuJeu(Jeu.Match.Agents.Decision.CompteursDeLaValeurDuJeu? c, bool allume)
    {
        var lignes = new List<string>
        {
            "Valeur du jeu (R140 à R148), compteurs hors journal (des signaux, jamais des cibles) : "
                + (allume ? $"allumée par l'option {DrapeauAvecValeurDuJeu}" : $"éteinte par défaut ; pour l'allumer : {DrapeauAvecTirEtGardien} {DrapeauAvecValeurDuJeu}"),
        };
        if (c == null) return lignes;
        string ParOption(SortedDictionary<string, long> compte) =>
            compte.Count == 0 ? "aucune" : string.Join(" ; ", compte.Select(k => $"{k.Key} {k.Value}"));
        lignes.Add($"  (a) Décisions du porteur : {c.Decisions}. Options évaluées : {ParOption(c.Evaluees)}.");
        lignes.Add($"      Options choisies : {ParOption(c.Choisies)}. Temporisations « par attente » (R144) : {c.TemporisationsParAttente}.");
        lignes.Add($"  (c) Tirs choisis : {c.Tirs}, dont hors de la surface {c.TirsHorsSurface}, à la première décision après l'obtention {c.TirsALaPremiereDecision}, retenus par R113 (tir de repli) {c.TirsDeRepli}."
            + (c.ComposanteAuTir.Count == 0 ? "" : $" Valeur du lieu du tireur au moment du tir : {ParOption(c.ComposanteAuTir)}."));
        lignes.Add($"  (e) Coût : lieux évalués {c.LieuxEvalues}, chances de tir d'un lieu calculées {c.ChancesDeLieu}, chances de tir offertes à l'adversaire {c.ChancesDeLaPerte} ; "
            + $"lectures de R104 sans candidat (notes non calculées) {c.LecturesSansCandidat}, avec candidat {c.LecturesAvecCandidat}.");
        return lignes;
    }

    public static IReadOnlyList<string> LignesDuTirEtDuGardien(Jeu.Match.Agents.Etat.CompteursDuTirEtDuGardien? c, Jeu.Match.Agents.Etat.ModeleDuTir? modele, bool allume)
    {
        var lignes = new List<string>
        {
            "Tir et gardien (R131 à R139), compteurs hors journal (des signaux, jamais des cibles) : "
                + (allume ? $"allumés par l'option {DrapeauAvecTirEtGardien}" : $"éteints par défaut ; pour les allumer : {DrapeauAvecTirEtGardien}"),
        };
        if (c == null || modele == null) return lignes;
        // (b) Par part de vitesse et par surface : cadrés, non cadrés, contrés.
        var cles = c.TirsParVitesseEtSurface.Keys.Select(k => (k.Part, k.Surface)).Distinct().OrderBy(k => k.Part, StringComparer.Ordinal).ThenBy(k => k.Surface, StringComparer.Ordinal);
        string parVitesse = string.Join(" ; ", cles.Select(k =>
            $"part {k.Part}, {k.Surface} : {c.TirsParVitesseEtSurface.GetValueOrDefault((k.Part, k.Surface, "cadre"))} cadrés, " +
            $"{c.TirsParVitesseEtSurface.GetValueOrDefault((k.Part, k.Surface, "non_cadre"))} non cadrés, {c.TirsParVitesseEtSurface.GetValueOrDefault((k.Part, k.Surface, "contre"))} contrés"));
        lignes.Add($"  (b) Tirs frappés : {c.Tirs}, dont {c.TirsDuPiedFaible} du pied faible. Par part de la vitesse maximale et par surface : {(parVitesse.Length == 0 ? "aucun tir arrivé" : parVitesse)}.");
        // (c) Arrêts par hauteur, sur les tirs cadrés de la même hauteur.
        string[] hauteurs = { $"bas (moins de {Virgule(Jeu.Match.Agents.Etat.CompteursDuTirEtDuGardien.HauteurBasse, "0.0")} m)", "mi-hauteur", $"haut (plus de {Virgule(Jeu.Match.Agents.Etat.CompteursDuTirEtDuGardien.HauteurHaute, "0.0")} m)" };
        lignes.Add("  (c) Arrêts sur tirs cadrés, par hauteur au plan du but : "
            + string.Join(" ; ", Enumerable.Range(0, 3).Select(i => $"{hauteurs[i]} {c.ArretsParHauteur[i]} sur {c.CadresParHauteur[i]}")) + ".");
        // (d) La carte des points visés : une ligne par hauteur, les largeurs de la gauche du tireur à sa droite.
        if (c.CarteDesVisees.Length > 0)
        {
            string[] noms = { "ras de terre", "mi-hauteur", "haut" };
            lignes.Add($"  (d) Points visés (de la gauche du tireur à sa droite, {modele.NombreDePoints} points) : "
                + string.Join(" ; ", Enumerable.Range(0, c.CarteDesVisees.Length).Select(h => $"{noms[h]} [{string.Join(" ", c.CarteDesVisees[h])}]"))
                + $" ; hors de la carte (R134 éteinte, ou tir forcé) : {c.ViseesHorsCarte}.");
        }
        else lignes.Add("  (d) Points visés : aucun tir.");
        // (e) Le gardien : sa distance à sa ligne au pas de chaque tir, ses pas en fermeture et en sortie.
        var tranches = Jeu.Match.Agents.Etat.CompteursDuTirEtDuGardien.TranchesDAvancee;
        var parTranche = new List<string>();
        for (int i = 0; i <= tranches.Count; i++)
        {
            string nom = i == 0 ? $"moins de {Virgule(tranches[0], "0.#")} m"
                : i == tranches.Count ? $"{Virgule(tranches[i - 1], "0.#")} m et plus"
                : $"{Virgule(tranches[i - 1], "0.#")} à {Virgule(tranches[i], "0.#")} m";
            parTranche.Add($"{nom} : {c.AvanceeDuGardien[i]}");
        }
        lignes.Add($"  (e) Distance du gardien à sa ligne au pas du tir : {string.Join(" ; ", parTranche)} ; tirs sans gardien adverse : {c.TirsSansGardien}. "
            + $"Pas en fermeture_gardien : {c.PasEnFermeture} ; en sortie_gardien : {c.PasEnSortie} ; ballons pris en sortie : {c.BallonsPrisEnSortie}.");
        return lignes;
    }

    public static IReadOnlyList<string> LignesDuPressingSurLaPasse(Jeu.Match.Agents.Decision.CompteursDuPressingSurLaPasse? c,
        Jeu.Match.Agents.Decision.CompteursDeLaDesignation? designation = null, Jeu.Match.Agents.Decision.CompteursDeSortirOuTenir? sortir = null)
    {
        if (c == null) return Array.Empty<string>();
        static long M(long[] x) => Jeu.Match.Agents.Decision.CompteursDeLaDesignation.Match(x);
        string[] noms = { "R126", "R127", "R128", "R129", "R130" };
        string allumees = c.UneRegleAllumee
            ? "règles allumées : " + string.Join(", ", noms.Where((_, i) => c.Regles[i]))
            : $"éteint par défaut ; pour l'allumer : {DrapeauAvecPressingSurLaPasse}";
        string Part(long x, long sur) => sur == 0 ? "sans objet" : Virgule(100.0 * x / sur, "0.0") + " %";
        var d = c.DistancesALaPremiereDecision;
        string distances = d.Nombre == 0 ? "aucune mesure"
            : $"{d.Nombre} premières décisions ; adversaire le plus proche à {Virgule(Jeu.Match.Agents.Decision.CompteursDuPressingSurLaPasse.DistanceProche, "0")} m ou moins : {c.PremieresDecisionsProches} ({Part(c.PremieresDecisionsProches, d.Nombre)}) ; pression nulle : {c.PremieresDecisionsSansPression} ({Part(c.PremieresDecisionsSansPression, d.Nombre)}) ; distance moyenne {Virgule(d.Moyenne, "0.00")} m";
        var lignes = new List<string>
        {
            $"Pressing sur la passe (R126 à R130) : des signaux, pas des cibles ; {allumees}.",
            $"  (a) Passes au sol vers un joueur de champ vues en vol : {c.PassesAuSol} ; avec un défenseur désigné pendant le vol (R126) : {c.PassesAvecUnDesigne} ({Part(c.PassesAvecUnDesigne, c.PassesAuSol)})",
            $"  (b) Désignations en vol : {c.DesignationsEnVol} ; signal vrai au choix (R127) : passe lente {c.DesignationsParSignal[0]}, dos au jeu {c.DesignationsParSignal[1]}, passe vers l'arrière {c.DesignationsParSignal[2]}, receveur isolé {c.DesignationsParSignal[3]}, aucun {c.DesignationsSansSignal} ; passages de « ferme » à « presse » : en vol {c.PassagesEnVol}, après la réception par l'isolement {c.PassagesParSigma4}, par le mauvais contrôle {c.PassagesParSigma5}",
            $"  (c) À la première décision du receveur d'une passe au sol : {distances}",
            $"  (d) Changements de désigné pendant un vol : il ne pouvait plus l'être {c.ChangementsEnVolParLeCasC}, il n'était plus à temps {c.ChangementsEnVolFauteDeTemps}, plus à portée ou écarté {c.ChangementsEnVolAutres}",
        };
        string allers = designation is { AccesAuPointDeCadrage: true }
            ? $"allers-retours de la désignation (R115) : {M(designation.AllersRetours)} sur {designation.Changements(0) + designation.Changements(1)} changements"
            : "allers-retours : sans objet (R115 éteinte)";
        lignes.Add($"  (e) Désignations de période où le désigné en place a perdu la sortie faute de couverture (R119 ; 0 avec R128) : {c.ChangementsFauteDeCouverture} ; {allers}");
        if (sortir != null)
        {
            var v = sortir.VitessesALApproche;
            lignes.Add(v.Nombre == 0
                ? "  (f) Vitesse du sortant à l'approche (compteur (h) de « sortir ou tenir ») : aucune mesure"
                : $"  (f) Vitesse du sortant à l'approche (compteur (h) de « sortir ou tenir ») : {v.Nombre} mesures, moyenne {Virgule(v.Moyenne, "0.00")} m/s");
        }
        return lignes;
    }

    /// <summary>
    /// R115 : les compteurs (a) à (g) de la spécification, pour le match puis par équipe. Des signaux : la part des cadreurs
    /// dépassés doit baisser par rapport à la règle d'avant, mais aucune valeur n'est visée.
    /// </summary>
    public static IReadOnlyList<string> LignesDeLaDesignation(Jeu.Match.Agents.Decision.CompteursDeLaDesignation d)
    {
        static long M(long[] x) => Jeu.Match.Agents.Decision.CompteursDeLaDesignation.Match(x);
        static string Equipes(long[] x) => $"(A {x[0]}, B {x[1]})";
        long enCadrage = M(d.PasEnCadrage), depasses = M(d.CadreursDepasses), illogiques = M(d.PasIllogiques);
        long changements = d.Changements(0) + d.Changements(1);
        string taux = changements == 0 ? "sans objet" : Virgule(100.0 * M(d.AllersRetours) / changements, "0.0");
        string part = enCadrage == 0 ? "sans objet" : Virgule(100.0 * depasses / enCadrage, "0.0") + " %";
        return new[]
        {
            "Défenseur qui sort sur le porteur (R115) : des signaux, pas des cibles.",
            $"  Pas avec un défenseur désigné : {M(d.PasAvecUnDesigne)} {Equipes(d.PasAvecUnDesigne)} ; dont en cadrage : {enCadrage} {Equipes(d.PasEnCadrage)}",
            $"  Cadreurs dépassés (plus loin de leur but que le porteur, de plus de compensation.marge) : {depasses} sur {enCadrage} pas en cadrage ({part}) {Equipes(d.CadreursDepasses)} ; dont avec un autre défenseur non dépassé à {Virgule(Jeu.Match.Agents.Decision.CompteursDeLaDesignation.DistanceDeLaMesureDuCeo, "0")} m du ballon ou moins : {M(d.CadreursDepassesAvecUnAutreProche)} {Equipes(d.CadreursDepassesAvecUnAutreProche)}",
            $"  Désignations au rang 2 (faute de mieux) : {M(d.DesignationsAuRang2)} {Equipes(d.DesignationsAuRang2)} ; relais par le cas (e) relu : {M(d.RelaisDuCasE)} {Equipes(d.RelaisDuCasE)}",
            $"  Allers-retours (la place rendue à celui qui l'avait juste avant, même porteur) : {M(d.AllersRetours)} {Equipes(d.AllersRetours)}",
            $"  Pas où le désigné n'est pas de rang 1 alors qu'un autre l'est (test 23) : {illogiques}, attendu 0. {(illogiques == 0 ? "CORRECT" : "ANORMAL : donne cet écran au CEO")}",
            $"  Pas où le désigné, au pas de sa désignation, reçoit une option dont la cible est hors de son rayon (cas limite de la retouche) : {M(d.PasHorsDuRangALaDesignation)} {Equipes(d.PasHorsDuRangALaDesignation)}",
            $"  Changements de désigné, même porteur (h) : {changements} (A {d.Changements(0)}, B {d.Changements(1)}) : cas (e) relu {M(d.ChangementsParLeCasE)}, période {M(d.ChangementsParLaPeriode)}, désigné qui ne peut plus l'être {M(d.ChangementsParLeCasC)}{(d.PressionSurLaPasse ? $", pendant le vol d'une passe (R126) {M(d.ChangementsEnVol)}" : "")} ; allers-retours pour 100 changements : {taux}",
            $"  Allers-retours rangés par le test du porteur figé (i) : porteur {M(d.AllersRetoursPorteur)}, cible {M(d.AllersRetoursCible)}, course {M(d.AllersRetoursCourse)}",
            $"  Retouche du va-et-vient (tour 2) : {(d.RetoucheDuVaEtVient ? "allumée" : $"éteinte par défaut (R115 du 15) ; pour l'allumer : {DrapeauAvecRetoucheDuVaEtVient}")}",
        };
    }

    /// <summary>
    /// R115, compteur (j) : le détail de chaque aller-retour, une ligne chacun, pour le fichier à part (jamais le journal).
    /// Des relevés à lire, pas des cibles.
    /// </summary>
    public static IReadOnlyList<string> LignesDesAllersRetours(Jeu.Match.Agents.Decision.CompteursDeLaDesignation d, long graine)
    {
        var lignes = new List<string>
        {
            $"Allers-retours de la désignation (R115, compteur (j)), graine {graine}, retouche du va-et-vient {(d.RetoucheDuVaEtVient ? "allumée" : "éteinte")}. Hors du journal ; des relevés, pas des cibles.",
            "Colonnes : pas du retour ; équipe ; porteur ; A (qui reprend la place) ; B (qui la rend) ; pas gardés par B ; cause A→B et B→A (e : cas (e) relu, d : période, c : ne pouvait plus l'être) ; option et motif de B ; au retour, course moins rayon pour B (sur sa cible avec la retouche) et pour A (sur K), en mètres ; classe du test du porteur figé (i).",
        };
        foreach (Jeu.Match.Agents.Decision.AllerRetourDetaille a in d.Details)
            lignes.Add($"pas {a.Pas} ; {a.Equipe} ; porteur {a.Porteur} ; A {a.A} ; B {a.B} ; {a.PasGardes} pas ; {a.CauseVersB}→{a.CauseVersA} ; {a.OptionDeB ?? "-"} / {a.MotifDeB ?? "-"} ; B {Metres(a.EcartB)} ; A {Metres(a.EcartA)} ; {a.Classe}");
        if (d.Details.Count == 0) lignes.Add("Aucun aller-retour.");
        return lignes;
    }

    private static string Metres(double x) => double.IsInfinity(x) ? "jamais" : (x >= 0 ? "+" : "") + Virgule(x, "0.00");

    private static string Virgule(double x, string format) =>
        x.ToString(format, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
}

using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Chantier 5 de l'audit du 2026-12-20, « contacts et duels » (R170 à R173 ; spécification
/// specs/moteur-de-match/10-chantier-5-contacts-et-duels.md), ÉTEINT PAR DÉFAUT : quatre règles de la Physique, un
/// interrupteur par règle (<see cref="ContactsEtDuels"/>). Aucun réglage nouveau : les valeurs sont celles de R82 et de R85.
///
/// R170, « on joue de la tête un ballon à sa portée » : la hauteur de tête d'un joueur est le plus petit de
/// « ballon.hauteur_tete » et de sa portée de R85 (<see cref="PlafondDeTete"/>) ; le point de tête de R108 et la fenêtre de
/// R85 et R109 la lisent (JeuDeTete.cs).
/// R171, « on dispute le premier contact » : au premier pas d'un vol disputé, l'envoyé qui arriverait après l'autre prend
/// pour point celui du premier contact, s'il peut y être dans la tolérance (<see cref="DisputerLePremierContact"/>, appelée
/// par ChoisirPourLeBallonDispute, CourseAuBallon.cs).
/// R172, « le dribble peut finir en faute » : un duel né d'un DRIBBLER seul tire d'abord l'arbitre, avec la loi de R82 à
/// agressivité neutre (<see cref="ChanceDeFauteDUnDribble"/>, lue par ResoudreLeDuel, DuelsAuSol.cs).
/// R173, « le duel aérien peut finir en faute » : après le tirage du gagnant, l'arbitre tire ; faute du perdant, pas de tête
/// (<see cref="ChanceDeFauteAerienne"/>, lue par JouerLaTete, JeuDeTete.cs).
///
/// Hasard : R172 et R173 ajoutent chacune un tirage du flux « arbitre » par duel, règle allumée seulement. Éteintes, ce
/// flux n'est tiré que par les tacles (R82), au même rang qu'avant.
/// Ce fichier porte aussi les deux moyens qu'une situation de test a de poser une scène aérienne (S118 à S121) : une frappe
/// déjà en vol au pas 0, réactions écoulées, et les tirages imposés du premier duel aérien.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    private InterrupteursDesContactsEtDuels _contactsEtDuels = InterrupteursDesContactsEtDuels.Eteints;

    /// <summary>R170 à R173 : les quatre interrupteurs, tous éteints dans le jeu. Le moteur les règle (test, option de match, situation).</summary>
    public InterrupteursDesContactsEtDuels ContactsEtDuels
    {
        get => _contactsEtDuels;
        init
        {
            _contactsEtDuels = value;
            CompteursDesContactsEtDuels.Regles = value;
        }
    }

    /// <summary>R170 à R173 : les compteurs hors journal (a) à (d) de la spécification, relevés règles allumées ou éteintes.</summary>
    public CompteursDesContactsEtDuels CompteursDesContactsEtDuels { get; } = new();

    // ------------------------------------------------------------------ R170 : la tête à sa portée

    /// <summary>
    /// R170 : H_J, la hauteur jusqu'à laquelle ce joueur joue le ballon de la tête : le plus petit de « ballon.hauteur_tete »
    /// et de sa portée R_J (R85, <see cref="PorteeDeTete"/>). Règle éteinte : « ballon.hauteur_tete » pour tous.
    /// Une portée au plus égale à « ballon.hauteur_pied » : il ne joue jamais de la tête (sa fenêtre est vide).
    /// </summary>
    public double PlafondDeTete(JoueurVu j) =>
        ContactsEtDuels.TeteASaPortee ? PlusPetit(_hauteurTete, PorteeDeTete(j)) : _hauteurTete;

    /// <summary>Compteur (a) : le vol (trajectoire, retombées) pour lequel un contact refusé par la portée a déjà été compté.</summary>
    private (long Trajectoire, int Retombees)? _volDuRefusCompte;

    /// <summary>
    /// Compteur (a), hors journal, R170 allumée : « sansPortee » est la tête qui aurait lieu sous « ballon.hauteur_tete »
    /// pour tous, « avecPortee » celle que R170 laisse. Si la première n'a pas lieu telle quelle (aucune tête, ou plus
    /// tard sur le tronçon), un contact a été refusé par la portée : compté une fois par vol. Ne change rien au match.
    /// </summary>
    private void CompterLeRefusParLaPortee(EtatDuMatch etat, ContactDeTete? sansPortee, ContactDeTete? avecPortee)
    {
        if (sansPortee == null) return;
        if (avecPortee != null && !(avecPortee.Part > sansPortee.Part)) return;
        (long, int) vol = (_pasDeLaTrajectoire, etat.Ballon.Retombees);
        if (_volDuRefusCompte == vol) return;
        _volDuRefusCompte = vol;
        CompteursDesContactsEtDuels.ContactsRefusesParLaPortee++;
    }

    // ------------------------------------------------------------------ R171 : le premier contact

    /// <summary>Compteur (b) : l'envoyé que R171 a déplacé vers le premier contact, et le vol pour lequel il l'a été.</summary>
    private (long Trajectoire, int Retombees, JoueurSurLeTerrain Joueur)? _deplaceVersLePremierContact;

    /// <summary>
    /// R171, la tolérance de retard d'un envoyé : le temps de couvrir « duel_aerien.rayon » à sa vitesse maximale (point
    /// sans source C5-2). Rien pour un joueur qui ne peut pas courir : il n'est jamais déplacé.
    /// </summary>
    public double? ToleranceDuPremierContact(JoueurVu j)
    {
        double v = VitesseMaximale(j);
        return v > 0.0 ? _duelRayon / v : null;
    }

    /// <summary>
    /// R171, le test : l'envoyé dont le temps d'accès au premier contact (formule de R57, réaction restante comprise) est
    /// « acces » va à ce point si acces ≤ t_c + tolérance, à un milliardième près (la marge de R108).
    /// </summary>
    public static bool PeutDisputerLePremierContact(double acces, double tempsDuContact, double? tolerance) =>
        tolerance is double t && acces <= tempsDuContact + t + MargeDeCalcul;

    /// <summary>
    /// R171, au premier pas d'un vol disputé, une fois les deux envoyés choisis par R108 avec leurs points. Le premier
    /// contact est le point de tête atteint le plus tôt par le ballon (le seul, si un seul envoyé en a un). L'autre envoyé,
    /// partenaire visé compris, prend ce point s'il passe le test de <see cref="PeutDisputerLePremierContact"/> ; sinon il
    /// garde le point de R108. Aucun des deux n'a de point de tête, ou tous deux le même pas : rien ne change.
    /// R171 ne change ni QUI est envoyé, ni le rayon, ni R85. L'entrée est écrite que la réaction de l'envoyé soit écoulée
    /// ou non, comme celle de R108 : tant qu'elle ne l'est pas, R57 ne le fait pas courir.
    /// </summary>
    private (EnvoyeAuBallonDispute DeA, EnvoyeAuBallonDispute DeB) DisputerLePremierContact(EtatDuMatch etat, PhotoDeLInstant photo,
        EnvoyeAuBallonDispute deA, EnvoyeAuBallonDispute deB, Func<int, double, double, double> acces)
    {
        long? pasDeA = deA.PointDeTete ? deA.PasDuBallon : null, pasDeB = deB.PointDeTete ? deB.PasDuBallon : null;
        if (pasDeA == null && pasDeB == null) return (deA, deB);
        if (pasDeA == pasDeB) return (deA, deB);
        bool aLePremier = pasDeB == null || (pasDeA != null && pasDeA < pasDeB);
        EnvoyeAuBallonDispute premier = aLePremier ? deA : deB, autre = aLePremier ? deB : deA;
        long pasDuContact = premier.PasDuBallon!.Value;
        int rang = RangDe(etat, autre.Joueur);
        double tempsDuContact = (pasDuContact - photo.Pas) * DureeDuPas;
        if (!PeutDisputerLePremierContact(acces(rang, premier.X, premier.Y), tempsDuContact, ToleranceDuPremierContact(photo.Joueurs[rang])))
            return (deA, deB);
        var deplace = new EnvoyeAuBallonDispute(autre.Joueur, premier.X, premier.Y, true, pasDuContact);
        CompteursDesContactsEtDuels.EnvoyesDeplaces++;
        _deplaceVersLePremierContact = (_pasDeLaTrajectoire, etat.Ballon.Retombees, autre.Joueur);
        return aLePremier ? (deA, deplace) : (deplace, deB);
    }

    /// <summary>Compteur (b), hors journal : un duel aérien a lieu ; l'envoyé déplacé par R171 sur ce vol y prend-il part ?</summary>
    private void CompterLeDuelDuDeplace(EtatDuMatch etat, JoueurSurLeTerrain deA, JoueurSurLeTerrain deB)
    {
        if (_deplaceVersLePremierContact is not { } d) return;
        if (d.Trajectoire != _pasDeLaTrajectoire || d.Retombees != etat.Ballon.Retombees) return;
        if (!ReferenceEquals(d.Joueur, deA) && !ReferenceEquals(d.Joueur, deB)) return;
        CompteursDesContactsEtDuels.EnvoyesDeplacesEnDuel++;
        _deplaceVersLePremierContact = null;
    }

    // ------------------------------------------------------------------ R172, R173 : la faute sans tacle

    /// <summary>
    /// R172 : la chance de faute d'un duel né d'un dribble seul : borner(faute.base + faute.part_dos si le défenseur est
    /// dans le dos du porteur (a = −1 dans R83) ; faute.min ; faute.max). La loi de R82 sans l'agressivité (A = 0 : le
    /// geste DRIBBLER ne la porte pas ; points sans source C5-3 et C5-4).
    /// </summary>
    public double ChanceDeFauteDUnDribble(int angle) =>
        Maths.Borner(_fauteBase + (angle == EstimationDuDuel.DeDos ? _fautePartDos : 0.0), _fauteMin, _fauteMax);

    /// <summary>R172 avec R183 (lot « jeu ouvert ») : la même loi, la somme multipliée par ρ avant d'être bornée ; « rho » absent : R172 seule, au bit près.</summary>
    public double ChanceDeFauteDUnDribble(int angle, double? rho) =>
        rho is double r
            ? Maths.Borner((_fauteBase + (angle == EstimationDuDuel.DeDos ? _fautePartDos : 0.0)) * r, _fauteMin, _fauteMax)
            : ChanceDeFauteDUnDribble(angle);

    /// <summary>R173 : la chance de faute d'un duel aérien : borner(faute.base ; faute.min ; faute.max) (point sans source C5-5).</summary>
    public double ChanceDeFauteAerienne() => Maths.Borner(_fauteBase, _fauteMin, _fauteMax);

    /// <summary>
    /// Compteur (c), hors journal : une faute en (x ; y), de ce type. La zone est celle du fautif (son tiers défensif est
    /// celui de son but) ; « dans la surface » : celle du fautif, où le coup franc est ramené sur la limite.
    /// </summary>
    private void CompterLaFaute(EtatDuMatch etat, JoueurSurLeTerrain fautif, double x, double y, string type)
    {
        (double lieuX, double lieuY) = LieuDuCoupFranc(etat.Longueur, SensDe(fautif.Equipe), x, y);
        CompteursDesContactsEtDuels.NoterLaFaute(type, CompteursDesContactsEtDuels.Zone(U(etat, fautif.Equipe, x), etat.Longueur),
            fautif.Equipe == Evenement.EquipeA, lieuX != x || lieuY != y);
    }

    // ------------------------------------------------------------------ les scènes aériennes d'une situation de test

    /// <summary>
    /// Situations de test seulement (S121) : les tirages imposés du premier duel aérien de la situation, dans l'ordre de
    /// R173 : U du flux « physique » (le gagnant), U du flux « arbitre » (la faute ; lu seulement si R173 est allumée), z
    /// (la direction de la tête, s'il n'y a pas faute). Un tirage imposé n'est pas pris dans son flux ; « rien » : il l'est.
    /// </summary>
    public sealed record TiragesDUnDuelAerien(double UPhysique, double? UArbitre, double? Z);

    /// <summary>Situations de test seulement : voir <see cref="TiragesDUnDuelAerien"/>. Le jeu ne s'en sert jamais ; consommés au premier duel aérien.</summary>
    public TiragesDUnDuelAerien? TiragesDuPremierDuelAerien { get; set; }

    /// <summary>
    /// Situations de test seulement : l'origine (le pas 0) de la frappe posée déjà en vol par la situation, dont les réactions
    /// sont écoulées pour tous. Rien dans un match.
    /// </summary>
    private long? _origineAuxReactionsEcoulees;

    /// <summary>
    /// Les pas écoulés depuis « origine » (le pas d'une frappe ou d'une déviation), pour le reste de réaction de R57 et de
    /// R58. Toujours « pas − origine », sauf pour la frappe qu'une situation de test pose déjà en vol au pas 0 : ses
    /// réactions sont écoulées pour tous (on ne sait pas quand elle est partie).
    /// </summary>
    private long PasEcoulesDepuis(long pas, long origine) =>
        _origineAuxReactionsEcoulees == origine ? PasPrevusMax : pas - origine;

    /// <summary>
    /// Situations de test seulement (S118 à S121, « les scènes aériennes posent le ballon en vol au pas 0, avec une frappe
    /// en cours dont les réactions sont écoulées pour tous ») : le ballon libre posé par la situation est la passe de
    /// « passeur » vers « vise » (ou vers personne), frappée avant la scène. Elle a le pas 0 dans le journal, part de la
    /// place du passeur, vise la place du visé (sinon la position du ballon) ; personne n'est signalé hors-jeu.
    /// À appeler une fois, avant le premier pas. Le jeu ne s'en sert jamais.
    /// </summary>
    public void PoserUneFrappeEnCours(EtatDuMatch etat, JoueurSurLeTerrain passeur, JoueurSurLeTerrain? vise)
    {
        Initialiser(etat);
        BallonSurLeTerrain b = etat.Ballon;
        if (b.Etat != BallonSurLeTerrain.Libre)
            throw new ErreurDEntree(
                $"Une frappe en cours au départ d'une situation demande un ballon « libre » ; celui-ci est « {b.Etat} ». " +
                "Écris \"etat\": \"libre\" avec sa position, sa hauteur et sa vitesse, ou retire la clé « frappe_en_cours ».");
        bool enLAir = b.Hauteur > 0.0 || b.Vz != 0.0;
        _frappe = new Frappe("passe", passeur, etat.Pas, passeur.X, passeur.Y, vise, vise?.X ?? b.X, vise?.Y ?? b.Y, enLAir ? "lobee" : "sol", "non",
            Array.Empty<(JoueurSurLeTerrain, double, double)>());
        _dernierToucheur = passeur;
        _contactDuDernierToucheur = CompteursDuLot15.ContactFrappe;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        _origineAuxReactionsEcoulees = etat.Pas;
    }
}

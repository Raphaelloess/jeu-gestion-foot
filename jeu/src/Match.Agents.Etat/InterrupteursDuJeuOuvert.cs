namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot « jeu ouvert » du 2026-12-22 (R174 à R185 ; spécification specs/moteur-de-match/11-lot-jeu-ouvert.md) : les douze
/// interrupteurs, un par règle, hors du fichier de réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes
/// d'avant le lot, au bit près. Le moteur (MoteurAgents) les règle et les donne tels quels à la Décision et à la Physique.
/// R174, la réception disputée (le duel d'accueil) ; R175, l'espace devant soi vaut le terrain gagné ; R176, la suite du
/// choc ; R177, le centre vers un partenaire ; R179, les appels dans la surface ; R180, le défenseur qui retarde ralentit ;
/// R181, quand le désigné est battu, le suivant sort ; R182, le tacle se décide sur la situation ; R183, la faute du
/// retard ; R184, le dernier défenseur s'engage.
/// R178 (la tête au but) et R185 (le tir en première touche) ont leur place ici mais NE SONT PAS CODÉES : leurs réglages
/// n'ont pas de valeur tant que la Recherche n'a pas répondu (questions 1 et 2 de la spécification). Les allumer est refusé
/// en clair par le moteur.
/// Lues par la Décision : R174 à R177, R179 à R182, R184, et R183 (pour le duel prévu). Lue par la Physique : R183.
/// </summary>
public sealed record InterrupteursDuJeuOuvert(
    bool ReceptionDisputee = false, bool EspaceQuiVaut = false, bool SuiteDuChoc = false, bool CentreVersUnPartenaire = false,
    bool TeteAuBut = false, bool AppelsDansLaSurface = false, bool RetardQuiRalentit = false, bool SuivantQuiSort = false,
    bool TacleSurLaSituation = false, bool FauteDuRetard = false, bool DernierQuiEngage = false, bool PremiereTouche = false,
    bool DefenseurPrudent = false)
{
    /// <summary>
    /// « DefenseurPrudent » (lot « défenseur dans sa surface », 2026-12-24, fiche recherche/tactique/13) : dans sa propre surface, le
    /// défenseur ne tacle pas, sauf s'il est le dernier ; il retarde. Hors des douze règles du lot : sans nom de règle ni
    /// fichier de situation, il ne se règle que par MoteurAgents.AvecDefenseurPrudent. Éteint : le moteur redonne ses empreintes, au bit près.
    /// </summary>
    public static readonly InterrupteursDuJeuOuvert Eteints = new();

    /// <summary>Les dix règles codées allumées (R178, la tête au but, codée par le lot 15, garde son interrupteur et s'allume avec lui ; R185 n'est pas codée : elles restent éteintes ici).</summary>
    public static readonly InterrupteursDuJeuOuvert Allumes = new(true, true, true, true, false, true, true, true, true, true, true, false);

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => ReceptionDisputee || EspaceQuiVaut || SuiteDuChoc || CentreVersUnPartenaire || TeteAuBut || AppelsDansLaSurface
        || RetardQuiRalentit || SuivantQuiSort || TacleSurLaSituation || FauteDuRetard || DernierQuiEngage || PremiereTouche;

    /// <summary>Les règles, numéro et interrupteur, dans l'ordre.</summary>
    public IReadOnlyList<(string Nom, bool Allumee)> Liste() => new[]
    {
        ("R174", ReceptionDisputee), ("R175", EspaceQuiVaut), ("R176", SuiteDuChoc), ("R177", CentreVersUnPartenaire), ("R178", TeteAuBut),
        ("R179", AppelsDansLaSurface), ("R180", RetardQuiRalentit), ("R181", SuivantQuiSort), ("R182", TacleSurLaSituation),
        ("R183", FauteDuRetard), ("R184", DernierQuiEngage), ("R185", PremiereTouche),
    };

    /// <summary>Les règles allumées, par leur numéro (« R174, R180 »), pour l'écriture des compteurs.</summary>
    public string Noms() => string.Join(", ", Liste().Where(r => r.Allumee).Select(r => r.Nom));
}

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 5 de l'audit du 2026-12-20, « contacts et duels » (R170 à R173 ; spécification
/// specs/moteur-de-match/10-chantier-5-contacts-et-duels.md) : les quatre interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le chantier, au bit près. Le moteur
/// (MoteurAgents) les règle et les donne tels quels à la Physique, seule à les lire (la Décision n'en lit aucun).
/// R170, on ne joue de la tête qu'un ballon à sa portée ; R171, l'envoyé qui arriverait après l'autre va disputer le
/// premier contact ; R172, un dribble seul peut finir en faute du défenseur ; R173, un duel aérien peut finir en faute
/// du perdant.
/// Sans effet seules (aucun refus) : R170 sans R85 ni R109 ; R171 sans R108 ; R172 sans les duels au sol ; R173 sans R85.
/// </summary>
public sealed record InterrupteursDesContactsEtDuels(
    bool TeteASaPortee = false, bool PremierContactDispute = false, bool FauteSurDribble = false, bool FauteAerienne = false)
{
    public static readonly InterrupteursDesContactsEtDuels Eteints = new();
    public static readonly InterrupteursDesContactsEtDuels Allumes = new(true, true, true, true);

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => TeteASaPortee || PremierContactDispute || FauteSurDribble || FauteAerienne;

    /// <summary>Les règles allumées, par leur numéro (« R170, R172 »), pour l'écriture des compteurs.</summary>
    public string Noms()
    {
        (bool Allumee, string Nom)[] regles =
        {
            (TeteASaPortee, "R170"), (PremierContactDispute, "R171"), (FauteSurDribble, "R172"), (FauteAerienne, "R173"),
        };
        return string.Join(", ", regles.Where(r => r.Allumee).Select(r => r.Nom));
    }
}

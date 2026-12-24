namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 16 « défendre sa surface et le tir » (R212 à R217 ; specs/moteur-de-match/16-lot-defendre-sa-surface-et-le-tir.md) : les six
/// interrupteurs, hors du fichier de réglages. Tous faux dans le jeu : le moteur redonne alors ses empreintes d'avant le lot, au bit près.
/// R212, le tacle qui vaut le penalty ; R213, contenir dans sa surface ; R214, le marqueur côté but ; R215, le receveur gardé ;
/// R216, couper vers la ligne de tir ; R217, le tir dévié garde sa vitesse.
/// </summary>
public sealed record InterrupteursDuLot16(
    bool TacleQuiVautLePenalty = false, bool ContenirDansSaSurface = false, bool MarqueurCoteBut = false,
    bool ReceveurGarde = false, bool CoupeVersLaLigneDeTir = false, bool TirDevie = false)
{
    public static readonly InterrupteursDuLot16 Eteints = new();

    public static readonly InterrupteursDuLot16 Allumes = new(true, true, true, true, true, true);

    public bool UneRegleAllumee => TacleQuiVautLePenalty || ContenirDansSaSurface || MarqueurCoteBut || ReceveurGarde || CoupeVersLaLigneDeTir || TirDevie;
}

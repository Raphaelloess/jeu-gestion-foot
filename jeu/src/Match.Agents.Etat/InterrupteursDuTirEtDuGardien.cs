namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Chantier 2 (R131 à R139) : les neuf interrupteurs, un par règle, hors du fichier de réglages. Tous faux dans le jeu :
/// le moteur redonne alors les empreintes d'avant le chantier, au bit près. Le moteur (MoteurAgents) les règle, et les
/// donne tels quels à la Décision et à la Physique, qui règlent chacune leur modèle du tir.
/// Sans effet seules : R132 (sans R131) et R137 (sans R136).
/// </summary>
public sealed record InterrupteursDuTirEtDuGardien(
    bool DispersionDuTir = false, bool PiedDuTir = false, bool ChanceDuTirUnique = false, bool ChoixDeLaVisee = false, bool ArretDuGardien = false,
    bool GardienSurLaBissectrice = false, bool GardienQuiMonte = false, bool GardienSortOuTient = false, bool GardienSelonSesAttributs = false)
{
    public static readonly InterrupteursDuTirEtDuGardien Eteints = new();
    public static readonly InterrupteursDuTirEtDuGardien Allumes = new(true, true, true, true, true, true, true, true, true);

    /// <summary>Règle les quatre interrupteurs que le modèle du tir porte (R131, R132, R135, R139).</summary>
    public void Regler(ModeleDuTir modele)
    {
        modele.AvecDispersionDuTir = DispersionDuTir;
        modele.AvecPiedDuTir = PiedDuTir;
        modele.AvecArretDuGardien = ArretDuGardien;
        modele.AvecGardienSelonSesAttributs = GardienSelonSesAttributs;
    }

    /// <summary>
    /// Vrai si une règle allumée lit un attribut que les fichiers d'équipe peuvent ne pas écrire (« pied » et
    /// « pied_faible » : R132 avec R131 ; « reflexes » : R135) : l'en-tête du journal signale alors ceux qui manquent.
    /// </summary>
    public bool LitLesAttributsNouveaux => (DispersionDuTir && PiedDuTir) || ArretDuGardien;

    /// <summary>Le bandeau « GARDIEN PROVISOIRE » tombe quand R135, R136 et R138 sont allumées (spécification, section 3).</summary>
    public bool GardienEncoreProvisoire => !(ArretDuGardien && GardienSurLaBissectrice && GardienSortOuTient);
}

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 12 « gardien, visée, soutien » du 2026-12-22 (R186 à R192 ; spécification
/// specs/moteur-de-match/12-lot-gardien-soutien-visee.md) : les sept interrupteurs, un par règle, hors du fichier de
/// réglages. Tous faux dans le jeu : le moteur redonne alors les empreintes d'avant le lot, au bit près. Le moteur
/// (MoteurAgents) les règle et les donne tels quels à la Décision et à la Physique.
/// R186, en jeu le gardien réagit au ballon (il ne devine plus : R162 ne joue plus nulle part ; sans effet sans R135 et
/// R162) ; R187, le tireur vise un tiers du but (neuf zones, trois points par zone ; sans effet sans R133 et R134) ; R188,
/// suivre l'action (curseur « soutien ») ; R189, arriver de la deuxième ligne (curseur « entree_surface ») ; R190, se
/// montrer entre les lignes (curseur « entre_les_lignes ») ; R191, décrocher ou prendre la profondeur (curseur
/// « decrochage_profondeur ») ; R192, rentrer ou s'écarter (curseur « interieur_largeur »).
/// Lues par la Décision : R187 à R192, et R186 (par le modèle du tir, pour la chance). Lue par la Physique : R186.
/// </summary>
public sealed record InterrupteursDuLot12(
    bool GardienQuiReagit = false, bool ViseeParZone = false, bool Soutien = false, bool ArriveeDeLaDeuxiemeLigne = false,
    bool EntreLesLignes = false, bool DecrochageOuProfondeur = false, bool InterieurOuLargeur = false)
{
    public static readonly InterrupteursDuLot12 Eteints = new();

    /// <summary>Les sept règles allumées (l'option --avec-lot-12).</summary>
    public static readonly InterrupteursDuLot12 Allumes = new(true, true, true, true, true, true, true);

    /// <summary>Le seul réglage nouveau du lot (R189, R190), demandé au fichier règles allumées ou non.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[] { "appel.course_max" };

    /// <summary>Règle l'interrupteur que le modèle du tir porte (R186).</summary>
    public void Regler(ModeleDuTir modele) => modele.AvecGardienQuiReagit = GardienQuiReagit;

    /// <summary>Vrai si une règle au moins est allumée (pour l'écriture des compteurs).</summary>
    public bool UneRegleAllumee => GardienQuiReagit || ViseeParZone || Soutien || ArriveeDeLaDeuxiemeLigne || EntreLesLignes
        || DecrochageOuProfondeur || InterieurOuLargeur;

    /// <summary>Les règles, numéro et interrupteur, dans l'ordre.</summary>
    public IReadOnlyList<(string Nom, bool Allumee)> Liste() => new[]
    {
        ("R186", GardienQuiReagit), ("R187", ViseeParZone), ("R188", Soutien), ("R189", ArriveeDeLaDeuxiemeLigne),
        ("R190", EntreLesLignes), ("R191", DecrochageOuProfondeur), ("R192", InterieurOuLargeur),
    };

    /// <summary>Les règles allumées, par leur numéro (« R186, R188 »), pour l'écriture des compteurs.</summary>
    public string Noms() => string.Join(", ", Liste().Where(r => r.Allumee).Select(r => r.Nom));

    /// <summary>
    /// R88 : les curseurs de rôle que les règles allumées lisent, avec les rôles où chacun est lu. « soutien »,
    /// « decrochage_profondeur » et « interieur_largeur » : « relance » et « attaque_placee » ; « entree_surface » et
    /// « entre_les_lignes » : « attaque_placee » seulement. Jamais « defense ».
    /// </summary>
    public IReadOnlyList<(string Curseur, bool EnRelance)> CurseursLus()
    {
        var lus = new List<(string, bool)>();
        if (Soutien) lus.Add((CurseurSoutien, true));
        if (ArriveeDeLaDeuxiemeLigne) lus.Add((CurseurEntreeDansLaSurface, false));
        if (EntreLesLignes) lus.Add((CurseurEntreLesLignes, false));
        if (DecrochageOuProfondeur) lus.Add((CurseurDecrochageOuProfondeur, true));
        if (InterieurOuLargeur) lus.Add((CurseurInterieurOuLargeur, true));
        return lus;
    }

    /// <summary>Les cinq curseurs du chapitre 6 que le lot fait lire (les noms du fichier de tactique).</summary>
    public const string CurseurSoutien = "soutien", CurseurEntreeDansLaSurface = "entree_surface", CurseurEntreLesLignes = "entre_les_lignes",
        CurseurDecrochageOuProfondeur = "decrochage_profondeur", CurseurInterieurOuLargeur = "interieur_largeur";
}

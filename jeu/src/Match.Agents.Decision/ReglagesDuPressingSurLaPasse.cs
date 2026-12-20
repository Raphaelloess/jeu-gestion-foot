using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les trois valeurs de réglage du « pressing sur la passe » (chantier 1, R126 à R130, 2026-12-20 ; spécification
/// specs/moteur-de-match/04-chantier-1-pressing-sur-la-passe.md, section 3). Elles ne sont pas écrites dans le code : elles
/// viennent de donnees/reglages/agents.json et se demandent ici, avant l'en-tête, que le chantier soit allumé ou non (une
/// valeur du fichier jamais demandée serait listée « non lue » dans l'en-tête). Éteint, le chantier ne s'en sert pas.
/// SANS SOURCE toutes les trois (points C1-5, C1-6 et C1-11 de la spécification) : des valeurs de départ, jamais réglées sur
/// un nombre de buts, de tirs ou de pressions.
/// </summary>
public sealed class ReglagesDuPressingSurLaPasse
{
    /// <summary>Les noms lus, ceux du tableau de la section 3 de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[]
    {
        "declenchement.demi_angle", "declenchement.rayon_soutien", "designation.marge_maintien",
    };

    /// <summary>R127, Σ2 et Σ3 : l'écart maximal (degrés) entre la direction du ballon et l'axe receveur – but pour qu'une passe soit « vers l'avant » ou « vers l'arrière ».</summary>
    public double DemiAngle { get; }

    /// <summary>R127, Σ4 : la distance (m, borne comprise) en deçà de laquelle un partenaire de champ est un soutien du receveur.</summary>
    public double RayonSoutien { get; }

    /// <summary>R129 : ce que le désigné en place peut dépasser de son rayon de sortie (m) sans perdre le rang 1 ; 0 : R129 sans effet.</summary>
    public double MargeMaintien { get; }

    public ReglagesDuPressingSurLaPasse(LecteurDeReglages r)
    {
        DemiAngle = r.Demander("declenchement.demi_angle");
        RayonSoutien = r.Demander("declenchement.rayon_soutien");
        MargeMaintien = r.Demander("designation.marge_maintien");
        if (!(DemiAngle >= 0.0 && DemiAngle <= 90.0))
            throw LecteurDeReglages.MauvaisReglage("declenchement.demi_angle", "un angle en degrés, de 0 à 90 (0 : seulement une passe exactement dans l'axe ; 90 : toute passe non latérale)");
        if (!(RayonSoutien > 0.0))
            throw LecteurDeReglages.MauvaisReglage("declenchement.rayon_soutien", "une distance en mètres, plus grande que 0");
        if (!(MargeMaintien >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("designation.marge_maintien", "une distance en mètres, positive ou nulle (0 : la marge de maintien est sans effet)");
    }
}

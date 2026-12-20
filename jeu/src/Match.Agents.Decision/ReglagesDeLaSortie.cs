using Jeu.Match.Agents.Etat;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Les sept valeurs de réglage de « sortir ou tenir » (cycle 2.6, lot 2, R119 à R125, 2026-12-16 ; spécification
/// specs/moteur-de-match/03-cycle-2-6-lot-2-declenchement-de-la-pression.md, section 4). Elles ne sont pas écrites dans le
/// code : elles viennent de donnees/reglages/agents.json et se demandent ici, avant l'en-tête, que le lot soit allumé ou non
/// (une valeur du fichier jamais demandée serait listée « non lue » dans l'en-tête). Éteint, le lot ne s'en sert pas.
/// SANS SOURCE toutes les sept (points 1, 11 à 14 de la spécification) : des valeurs de départ, à regarder à l'écran, jamais
/// réglées sur un nombre de buts ou de tirs. Contrôles au chargement : relecture technique, point 2 des choses à coder.
/// </summary>
public sealed class ReglagesDeLaSortie
{
    /// <summary>Les noms lus, ceux du tableau de la section 4 de la spécification.</summary>
    public static readonly IReadOnlyList<string> Lus = new[]
    {
        "sortie.profondeur_ligne", "sortie.angle_max", "sortie.angle_interieur", "sortie.demi_largeur_axe",
        "approche.distance", "approche.allure_min", "ligne.intervalle_max",
    };

    /// <summary>R123 : au cran 3, la profondeur maximale (m) du point de rencontre devant la ligne, pour un défenseur de la ligne.</summary>
    public double ProfondeurLigne { get; }

    /// <summary>R120 : l'écart maximal (degrés) entre la passe que ferme le sortant et la direction du but.</summary>
    public double AngleMax { get; }

    /// <summary>R120 : la rotation vers l'intérieur (degrés) du point de cadrage, porteur sur un côté, sans passe à fermer.</summary>
    public double AngleInterieur { get; }

    /// <summary>R120 : en deçà de ce |v| (m, borne comprise), le porteur est « dans l'axe » et le sortant ne tourne pas.</summary>
    public double DemiLargeurAxe { get; }

    /// <summary>R124 : la distance à sa cible (m) en deçà de laquelle le sortant ralentit ; 0 : allure 1, comme sans la règle.</summary>
    public double ApprocheDistance { get; }

    /// <summary>R124 : l'allure la plus basse du sortant qui approche (part, entre 0 et 1).</summary>
    public double AllureMin { get; }

    /// <summary>R125 : l'écart maximal en largeur (m) entre deux voisins de la ligne pendant la sortie d'un de ses membres.</summary>
    public double IntervalleMax { get; }

    public ReglagesDeLaSortie(LecteurDeReglages r)
    {
        ProfondeurLigne = r.Demander("sortie.profondeur_ligne");
        AngleMax = r.Demander("sortie.angle_max");
        AngleInterieur = r.Demander("sortie.angle_interieur");
        DemiLargeurAxe = r.Demander("sortie.demi_largeur_axe");
        ApprocheDistance = r.Demander("approche.distance");
        AllureMin = r.Demander("approche.allure_min");
        IntervalleMax = r.Demander("ligne.intervalle_max");
        if (!(ProfondeurLigne >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("sortie.profondeur_ligne", "une distance en mètres, positive ou nulle (très grande : R123 sans effet)");
        // Relecture technique, point 2 : les deux angles sont entre 0 et 90 degrés, bornes comprises (refusés au-delà).
        if (!(AngleMax >= 0.0 && AngleMax <= 90.0))
            throw LecteurDeReglages.MauvaisReglage("sortie.angle_max", "un angle en degrés, de 0 à 90 (0 : le sortant ne se pose jamais sur une passe)");
        if (!(AngleInterieur >= 0.0 && AngleInterieur <= 90.0))
            throw LecteurDeReglages.MauvaisReglage("sortie.angle_interieur", "un angle en degrés, de 0 à 90 (0 : le point de cadrage ne tourne pas)");
        if (!(DemiLargeurAxe >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("sortie.demi_largeur_axe", "une distance en mètres, positive ou nulle");
        if (!(ApprocheDistance >= 0.0))
            throw LecteurDeReglages.MauvaisReglage("approche.distance", "une distance en mètres, positive ou nulle (0 : le sortant ne ralentit pas)");
        if (!(AllureMin >= 0.0 && AllureMin <= 1.0))
            throw LecteurDeReglages.MauvaisReglage("approche.allure_min", "une part, de 0 à 1");
        if (!(IntervalleMax > 0.0))
            throw LecteurDeReglages.MauvaisReglage("ligne.intervalle_max", "une distance en mètres, plus grande que 0 (très grande : R125 sans effet)");
    }
}

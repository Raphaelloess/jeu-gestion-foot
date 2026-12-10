namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Ce qui rend une action impossible (règle 5 du contrat) : elle est refusée et comptée, jamais
/// corrigée en silence. Ce contrôle ne regarde que la photo de l'instant et l'intention : il ne tire
/// aucun hasard et ne lit aucun réglage. Ce qui ne peut se juger qu'avec la physique (le ballon est-il
/// à portée de contrôle ?) est jugé par la Physique, quand elle saura le faire (tâche 1.4a).
/// </summary>
public static class ControleDesActions
{
    /// <summary>Ce qui est refusé dans une intention : le déplacement, le geste, les deux ou rien (« null »).</summary>
    public sealed record Refus(string? RaisonDuDeplacement, string? RaisonDuGeste)
    {
        public bool Aucun => RaisonDuDeplacement == null && RaisonDuGeste == null;
    }

    public static Refus Controler(PhotoDeLInstant photo, JoueurVu joueur, Intention intention)
    {
        return new Refus(RaisonDuDeplacement(intention.Deplacement), intention.Geste == null ? null : RaisonDuGeste(photo, joueur, intention.Geste));
    }

    private static string? RaisonDuDeplacement(Deplacement d)
    {
        if (!double.IsFinite(d.CibleX) || !double.IsFinite(d.CibleY))
            return "la cible du déplacement n'est pas un point";
        if (!double.IsFinite(d.Allure) || d.Allure < 0.0 || d.Allure > 1.0)
            return "l'allure doit être entre 0 et 1";
        if (d.Motif == null)
            return d.Allure == 0.0 ? null : "un déplacement sans motif ne peut pas avoir d'allure (seul un joueur qui ne décide rien n'a pas de motif)";
        // « impose » : posé par la situation de test, après la Décision (R87).
        if (d.Motif == ListeDActions.MotifImpose)
            return null;
        if (ListeDActions.MotifsEtape2.Contains(d.Motif))
            return $"le motif « {d.Motif} » appartient à l'étape 2, qui n'est pas construite (R89)";
        if (!ListeDActions.MotifsEtape1.Contains(d.Motif))
            return $"le motif « {d.Motif} » n'est pas dans la liste fermée de R87";
        return null;
    }

    private static string? RaisonDuGeste(PhotoDeLInstant photo, JoueurVu joueur, Geste g)
    {
        if (ListeDActions.GestesEtape2.Contains(g.Nom))
            return $"le geste {g.Nom} appartient à l'étape 2, qui n'est pas construite (R89)";
        if (ListeDActions.GestesDuPorteur.Contains(g.Nom))
            return photo.EstPorteur(joueur) ? null : $"le geste {g.Nom} est réservé au porteur, et ce joueur n'a pas le ballon";
        if (g.Nom == ListeDActions.Controler)
        {
            if (photo.Ballon.Etat == BallonSurLeTerrain.Mort) return "le ballon est mort : il ne se contrôle pas";
            if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu)
                return photo.EstPorteur(joueur) ? "ce joueur a déjà le ballon" : "le ballon est tenu par un autre joueur";
            return null;
        }
        if (g.Nom == ListeDActions.Arreter)
            // À l'étape 1, le gardien de l'équipe est toujours le gardien provisoire (R69 à R73).
            return joueur.EstGardien ? null : "seul le gardien provisoire peut tenter ARRETER";
        return $"« {g.Nom} » n'est pas un geste de la liste de R87";
    }
}

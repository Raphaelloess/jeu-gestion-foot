using Jeu.Noyau;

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
        // « elimine » (R84) : seule la Physique élimine un joueur, par un duel au sol, et elle l'écrit elle-même après ce
        // contrôle. Écrit par une Décision, il ferait lire « éliminé » sur un joueur libre : refusé et compté (CTO, 2026-12-15).
        if (d.Motif == ListeDActions.MotifElimine)
            return $"le motif « {ListeDActions.MotifElimine} » est réservé à la Physique : seul un duel au sol élimine un joueur (R84) ; la Décision ne l'écrit pas";
        // Étape 2 : un motif n'est accepté qu'une fois sa règle construite (R89 ; tâche 2.2a2 : cadrage, coupe_ligne, pressing ; tâche 2.2b : alignement, marquage, couverture).
        if (ListeDActions.MotifsEtape2Construits.Contains(d.Motif))
            return null;
        if (ListeDActions.MotifsEtape2.Contains(d.Motif))
            return $"le motif « {d.Motif} » appartient à une règle de l'étape 2 qui n'est pas encore construite (R89)";
        if (!ListeDActions.MotifsEtape1.Contains(d.Motif))
            return $"le motif « {d.Motif} » n'est pas dans la liste fermée de R87";
        return null;
    }

    private static string? RaisonDuGeste(PhotoDeLInstant photo, JoueurVu joueur, Geste g)
    {
        // Étape 2, tâche 2.1 : les trois gestes sont acceptés ici. Ce qui ne se juge qu'avec la physique (l'adversaire
        // est-il à portée, le joueur est-il dans le délai de R84 ?) est jugé par la Physique (R81, tâche 2.3a).
        if (g.Nom == ListeDActions.Tacler)
            return RaisonDeLAgressivite(g);
        if (g.Nom is ListeDActions.Dribbler or ListeDActions.DisputerDeLaTete)
            return null;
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

    /// <summary>
    /// R80, R87 : le geste TACLER porte l'agressivité, en cran entier de 1 à 5. Sans elle, ou hors de 1 à 5,
    /// il est refusé et compté : la Physique ne pourrait pas calculer la chance de faute (R82), et elle ne
    /// devine jamais une valeur.
    /// </summary>
    private static string? RaisonDeLAgressivite(Geste g)
    {
        Valeur? cran = g.Parametres.Sorte == SorteDeValeur.Objet ? g.Parametres.Chercher(ListeDActions.ParametreAgressivite) : null;
        string attendu = $"un cran entier de {ListeDActions.AgressiviteMin} à {ListeDActions.AgressiviteMax} (R80)";
        if (cran == null || cran.EstNul)
            return $"le geste TACLER ne précise pas son « {ListeDActions.ParametreAgressivite} » : {attendu}";
        if (cran.Sorte != SorteDeValeur.Entier)
            return $"l'« {ListeDActions.ParametreAgressivite} » du geste TACLER n'est pas un nombre entier ; attendu : {attendu}";
        long n = cran.EnEntier();
        if (n < ListeDActions.AgressiviteMin || n > ListeDActions.AgressiviteMax)
            return $"l'« {ListeDActions.ParametreAgressivite} » du geste TACLER vaut {n} ; attendu : {attendu}";
        return null;
    }
}

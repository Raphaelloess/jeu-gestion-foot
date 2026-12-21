namespace Jeu.Progression;

/// <summary>Un créneau d'entraînement (chapitre 9) : thème, intensité, présence du manager (P19), coef du coach (P16, 1 par défaut).</summary>
public sealed record Creneau(Theme Theme, Intensite Intensite, bool ManagerPresent = false, double CoefCoach = 1.0)
{
    /// <summary>Un repos n'est pas une séance : ni exposition, ni charge (P15, P32).</summary>
    public bool EstUneSeance => Theme != Theme.Repos;
}

/// <summary>Un jour du planning : ses créneaux, et s'il y a un match ce jour-là.</summary>
public sealed record JourDePlanning(IReadOnlyList<Creneau> Creneaux, bool Match)
{
    public static JourDePlanning Repos => new(new[] { new Creneau(Theme.Repos, Intensite.Normale) }, false);

    /// <summary>
    /// « La séance du jour est une récupération ou un repos » (P24, P26) : jour sans match dont aucun créneau n'est
    /// autre chose qu'une récupération ou un repos ; un jour sans aucun créneau ni match compte comme repos.
    /// </summary>
    public bool EstUnJourDeRecuperation => !Match && Creneaux.All(c => c.Theme is Theme.Repos or Theme.Recuperation);
}

/// <summary>Un planning refusé à la saisie (P17). Le message est en français et dit quel jour pose problème.</summary>
public sealed class PlanningRefuse : Exception
{
    public PlanningRefuse(string message) : base(message) { }
}

/// <summary>Le planning d'une semaine (lundi à dimanche) et ses contrôles (chapitre 9, P17, ajout V36).</summary>
public sealed class Planning
{
    public static readonly string[] NomsDesJours = { "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi", "dimanche" };

    public IReadOnlyList<JourDePlanning> Jours { get; }

    public Planning(IReadOnlyList<JourDePlanning> jours)
    {
        if (jours.Count != 7) throw new PlanningRefuse("Une semaine a sept jours, du lundi au dimanche.");
        Jours = jours;
    }

    public int NombreDeMatchs => Jours.Count(j => j.Match);

    /// <summary>
    /// Refuse un planning qui dépasse les limites : 14 créneaux, 2 par jour, une opposition ; aucun créneau un jour de
    /// match ; un seul créneau, léger ou récupération, la veille et le lendemain (V36). « matchAvant » : la semaine
    /// d'avant finit par un match (le lundi est alors un lendemain) ; « matchApres » : la suivante commence par un match.
    /// </summary>
    public void Valider(ReglagesDeProgression r, bool matchAvant = false, bool matchApres = false)
    {
        int total = Jours.Sum(j => j.Creneaux.Count(c => c.EstUneSeance));
        if (total > r.MaxCreneauxSemaine)
            throw new PlanningRefuse($"Planning refusé : {total} créneaux dans la semaine, {r.MaxCreneauxSemaine} au plus.");
        int oppositions = Jours.Sum(j => j.Creneaux.Count(c => c.Theme == Theme.Opposition));
        if (oppositions > r.MaxOppositions)
            throw new PlanningRefuse($"Planning refusé : {oppositions} oppositions internes dans la semaine, {r.MaxOppositions} au plus.");
        for (int i = 0; i < 7; i++)
        {
            JourDePlanning j = Jours[i];
            int seances = j.Creneaux.Count(c => c.EstUneSeance);
            string jour = NomsDesJours[i];
            if (j.Creneaux.Count > r.MaxCreneauxJour)
                throw new PlanningRefuse($"Planning refusé : {j.Creneaux.Count} créneaux le {jour}, {r.MaxCreneauxJour} au plus.");
            foreach (Creneau c in j.Creneaux)
                if (c.CoefCoach < r.CoachMin || c.CoefCoach > r.CoachMax)
                    throw new PlanningRefuse($"Planning refusé : le coefficient du coach du {jour} sort de la plage admise.");
            if (j.Match && seances > 0)
                throw new PlanningRefuse($"Planning refusé : le {jour} est un jour de match, il n'a aucun créneau (V36).");
            bool veilleOuLendemain = (i > 0 ? Jours[i - 1].Match : matchAvant) || (i < 6 ? Jours[i + 1].Match : matchApres);
            if (!j.Match && veilleOuLendemain)
            {
                if (seances > 1)
                    throw new PlanningRefuse($"Planning refusé : le {jour} est la veille ou le lendemain d'un match, un seul créneau (V36).");
                if (j.Creneaux.Any(c => c.EstUneSeance && c.Intensite != Intensite.Legere && c.Theme != Theme.Recuperation))
                    throw new PlanningRefuse($"Planning refusé : le {jour} est la veille ou le lendemain d'un match, son créneau est léger ou de récupération (V36).");
            }
        }
    }

    /// <summary>La semaine de référence des réglages (P16) : tout à intensité normale, coef_coach 1, manager absent.</summary>
    public static Planning DeReference(ReglagesDeProgression r) =>
        new(r.SemaineDeReference.Select(j => new JourDePlanning(
            j.Where(t => t != "match").Select(t => new Creneau(ReglagesDeProgression.ThemeParNom(t), Intensite.Normale)).ToArray(),
            j.Contains("match"))).ToArray());

    /// <summary>Part journalière de la charge du travail individuel (P18) : répartie sur les jours qui ont au moins un créneau.</summary>
    public double PartDeLAxeParJour(ReglagesDeProgression r, int jour)
    {
        int jours = Jours.Count(j => j.Creneaux.Any(c => c.EstUneSeance));
        return jours == 0 || !Jours[jour].Creneaux.Any(c => c.EstUneSeance) ? 0.0 : r.AxeChargeSemaine / jours;
    }
}

/// <summary>Le taux d'entraînement E de chaque attribut (P16, P18, P19, P40).</summary>
public static class TauxDEntrainement
{
    /// <summary>Charge d'un créneau en UA (P15).</summary>
    public static double Charge(ReglagesDeProgression r, Creneau c) =>
        r.ChargeTheme[(int)c.Theme] * r.ChargeIntensite[(int)c.Intensite];

    /// <summary>Poids d'un thème sur un attribut (tableau de P16 ; coups de pied arrêtés : passe, tir et timing seulement).</summary>
    public static double Poids(ReglagesDeProgression r, Theme t, int attribut)
    {
        string nom = Attributs.Tous[attribut];
        if (t == Theme.CoupsDePiedArretes && Attributs.FamilleDe(attribut) == Famille.Tech && !Attributs.EntrainesParLesCoupsDePiedArretes.Contains(nom))
            return 0.0;
        return r.PoidsTheme[(int)t, ReglagesDeProgression.Groupe(Attributs.FamilleDe(attribut))];
    }

    /// <summary>Le terme d'un créneau dans la somme de P16, présence du manager comprise (P19).</summary>
    public static double Terme(ReglagesDeProgression r, Creneau c, int attribut, bool referenceNeutre = false) =>
        Poids(r, c.Theme, attribut) * r.ChargeIntensite[(int)c.Intensite]
        * (referenceNeutre ? 1.0 : c.CoefCoach * (c.ManagerPresent ? r.PresenceManager : 1.0));

    /// <summary>REF_g : la somme de la semaine de référence, coef_coach = 1 partout (P16), calculée et non saisie.</summary>
    public static double Reference(ReglagesDeProgression r, int attribut) =>
        Planning.DeReference(r).Jours.SelectMany(j => j.Creneaux).Sum(c => Terme(r, c, attribut, referenceNeutre: true));

    /// <summary>
    /// E de chaque attribut pour les créneaux réellement suivis par le joueur dans la semaine (un blessé absent n'en suit
    /// aucun : E = plancher, P40). Interrupteur p_entrainement éteint : E = 1, la semaine de référence (neutre).
    /// </summary>
    public static double[] Calculer(ReglagesDeProgression r, IReadOnlyList<Creneau> suivis, string? axe)
    {
        var e = new double[Attributs.Nombre];
        for (int a = 0; a < e.Length; a++)
        {
            if (!r.Interrupteurs.Entrainement) { e[a] = 1.0; continue; }
            double somme = 0.0;
            foreach (Creneau c in suivis) somme += Terme(r, c, a);
            double reference = r.ReferencesParAttribut()[a];
            double brut = reference > 0.0 ? somme / reference : 0.0;
            bool axeSurLui = axe == Attributs.Tous[a];
            e[a] = axeSurLui
                ? Noyau.Maths.Borner(brut + r.AxeBonus, r.EPlancher, r.AxePlafond)
                : Noyau.Maths.Borner(brut, r.EPlancher, r.EPlafond);
        }
        return e;
    }
}

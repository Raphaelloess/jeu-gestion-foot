using Jeu.Progression;

namespace Jeu.Tests.Progression;

/// <summary>Ce dont les tests de la progression ont besoin : les vrais réglages, avec les blocs voulus allumés.</summary>
public static class Outils
{
    private static readonly Lazy<ReglagesDeProgression> _reglages = new(() => ReglagesDeProgression.Lire(Depot.Racine));
    private static readonly Lazy<EssaiDeProgression> _essai = new(() => EssaiDeProgression.Lire(Depot.Racine, _reglages.Value));

    public static ReglagesDeProgression Fichier => _reglages.Value;
    public static EssaiDeProgression Essai => _essai.Value;

    public static ReglagesDeProgression Avec(params string[] blocs) => Fichier.AvecInterrupteurs(Interrupteurs.ToutEteint.Avec(blocs));

    public static ReglagesDeProgression Tout() => Avec(Interrupteurs.Noms);

    public static Joueur Joueur(int age = 21, double valeur = 50.0, double plafond = 90.0)
    {
        var j = new Joueur { Age = age, Plafond = plafond, VitesseProgression = 1.0, AleaAnnuel = 1.0, Fragilite = 1.0, Professionnalisme = 50 };
        for (int a = 0; a < Attributs.Nombre; a++) j.Valeurs[a] = valeur;
        j.PiedFaible = valeur;
        return j;
    }

    public static int I(string nom) => Attributs.Indice(nom);

    /// <summary>Les créneaux de la semaine de référence (tout ce qui n'est pas le match).</summary>
    public static Creneau[] CreneauxDe(Planning p) => p.Jours.SelectMany(j => j.Creneaux).ToArray();
}

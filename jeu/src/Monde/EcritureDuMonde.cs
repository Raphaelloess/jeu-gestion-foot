using System.Text;
using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>
/// L'écriture des trois fichiers d'un monde (clubs.json, joueurs.json, histoire.json ; spécification, « Données »).
/// Un enregistrement par ligne, pour qu'on puisse ouvrir le fichier et le lire. Nombres avec un point, toujours le même
/// nombre de décimales : même monde, mêmes octets (M1). Ce module rend du texte ; c'est la commande qui l'écrit sur le disque.
/// </summary>
public static class EcritureDuMonde
{
    public const int VersionFormat = 1;
    public const string FichierClubs = "clubs.json";
    public const string FichierJoueurs = "joueurs.json";
    public const string FichierHistoire = "histoire.json";

    // Décimales écrites : assez pour que relire puis réécrire redonne les mêmes octets.
    private const int DecimalesRevenus = 4;
    private const int DecimalesNiveau = 2;
    private const int DecimalesPrestige = 2;
    private const int DecimalesCaches = 2;

    public static Valeur Decimal(double x, int decimales)
    {
        double puissance = 1.0;
        for (int i = 0; i < decimales; i++) puissance *= 10.0;
        return Valeur.Fixe(Maths.Arrondir(x * puissance), decimales);
    }

    private static string Fichier(long graine, int version, string cle, IEnumerable<Valeur> elements)
    {
        var sb = new StringBuilder();
        sb.Append("{\"version_format\":");
        Valeur.EcrireEntier(sb, VersionFormat);
        sb.Append(",\"graine\":");
        Valeur.EcrireEntier(sb, graine);
        sb.Append(",\"version_generateur\":");
        Valeur.EcrireEntier(sb, version);
        sb.Append(",\"").Append(cle).Append("\":[");
        bool premier = true;
        foreach (Valeur e in elements)
        {
            sb.Append(premier ? "\n" : ",\n");
            e.EcrireJson(sb);
            premier = false;
        }
        sb.Append("\n]}\n");
        return sb.ToString();
    }

    private static Champ C(string nom, Valeur v) => new(nom, v);

    public static string Clubs(long graine, int version, IEnumerable<Club> clubs) =>
        Fichier(graine, version, "clubs", clubs.Select(c => Valeur.Objet(new[]
        {
            C("id", Valeur.De(c.Id)),
            C("nom", Valeur.De(c.Nom)),
            C("pays", Valeur.De(c.Pays)),
            C("division", Valeur.De(c.Division)),
            C("ville", Valeur.Objet(new[] { C("nom", Valeur.De(c.Ville)), C("habitants", Valeur.De(c.Habitants)) })),
            C("fondation", Valeur.EntierOuNul(c.Fondation)),
            C("revenus", Decimal(c.Revenus, DecimalesRevenus)),
            C("masse_salariale", Decimal(c.MasseSalariale, DecimalesRevenus)),
            C("prestige", Decimal(c.Prestige, DecimalesPrestige)),
            C("niveau_cible", Decimal(c.NiveauCible, DecimalesNiveau)),
            C("strategie", Valeur.De(c.Strategie)),
            C("stade", Valeur.Objet(new[] { C("nom", Valeur.De(c.Stade)), C("capacite", Valeur.De(c.Capacite)) })),
        })));

    public static string Joueurs(long graine, int version, IEnumerable<Joueur> joueurs) =>
        Fichier(graine, version, "joueurs", joueurs.Select(j => Valeur.Objet(new[]
        {
            C("id", Valeur.De(j.Id)),
            C("club", Valeur.De(j.Club)),
            C("nom", Valeur.De(j.Nom)),
            C("prenom", Valeur.De(j.Prenom)),
            C("nationalite", Valeur.De(j.Nationalite)),
            C("poste_origine", Valeur.De(j.PosteOrigine)),
            C("jeune", Valeur.De(j.Jeune)),
            C("age", Valeur.De(j.Age)),
            C("taille", Valeur.De(j.Taille)),
            C("pied", Valeur.De(j.Pied)),
            C("pied_faible", Valeur.De(j.PiedFaible)),
            C("attributs", Valeur.Objet(j.Attributs.Select(a => C(a.Nom, Valeur.De(a.Valeur))))),
            C("plafond", Valeur.De(j.Plafond)),
            C("vitesse_progression", Decimal(j.VitesseProgression, DecimalesCaches)),
            C("alea_annuel", Decimal(j.AleaAnnuel, DecimalesCaches)),
            C("fragilite", Valeur.De(j.Fragilite)),
            C("professionnalisme", Valeur.De(j.Professionnalisme)),
            C("ambition", Valeur.De(j.Ambition)),
        })));

    public static string Histoire(long graine, int version, IEnumerable<SaisonPassee> saisons) =>
        Fichier(graine, version, "saisons", saisons.Select(s => Valeur.Objet(new[]
        {
            C("saison", Valeur.De(s.Saison)),
            C("pays", Valeur.De(s.Pays)),
            C("champion", Valeur.De(s.Champion)),
            C("vainqueur_coupe", Valeur.De(s.VainqueurDeCoupe)),
            C("promus", Valeur.Liste(s.Promus.Select(x => Valeur.De(x)))),
            C("relegues", Valeur.Liste(s.Relegues.Select(x => Valeur.De(x)))),
        })));

    /// <summary>Les trois fichiers d'un monde, nom et contenu, dans l'ordre où ils s'écrivent.</summary>
    public static IReadOnlyList<(string Nom, string Contenu)> Fichiers(MondeGenere m) => new[]
    {
        (FichierClubs, Clubs(m.Graine, m.VersionGenerateur, m.Clubs)),
        (FichierJoueurs, Joueurs(m.Graine, m.VersionGenerateur, m.Joueurs)),
        (FichierHistoire, Histoire(m.Graine, m.VersionGenerateur, m.Histoire)),
    };

    /// <summary>L'empreinte du monde : celle des trois fichiers, dans l'ordre. Même graine, mêmes données : même empreinte (M1, T1).</summary>
    public static string Empreinte(MondeGenere m)
    {
        using var calcul = new CalculDEmpreinte();
        foreach (var (_, contenu) in Fichiers(m)) calcul.AjouterTexte(contenu);
        return calcul.Terminer();
    }
}

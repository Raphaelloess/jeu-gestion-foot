using Jeu.Donnees;
using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>Un monde relu depuis ses trois fichiers : ce qui est écrit, et rien d'autre (les coulisses ne s'écrivent pas).</summary>
public sealed record MondeLu(long Graine, int VersionGenerateur, IReadOnlyList<Club> Clubs, IReadOnlyList<Joueur> Joueurs, IReadOnlyList<SaisonPassee> Histoire);

/// <summary>
/// La lecture stricte des fichiers d'un monde. Elle sert à vérifier que chaque champ traverse l'écriture et la lecture
/// (écrire, relire, réécrire, comparer), et servira à la Saison et à la Sauvegarde.
/// </summary>
public static class LectureDuMonde
{
    /// <summary>« dossier » : relatif au dossier jeu/ (par exemple sorties/monde/42).</summary>
    public static MondeLu Lire(string racineDuJeu, string dossier)
    {
        var (gc, vc, clubs) = Entete(racineDuJeu, dossier + "/" + EcritureDuMonde.FichierClubs, "clubs", "les clubs d'un monde généré", LireClub);
        var (gj, vj, joueurs) = Entete(racineDuJeu, dossier + "/" + EcritureDuMonde.FichierJoueurs, "joueurs", "les joueurs d'un monde généré", LireJoueur);
        var (gh, vh, histoire) = Entete(racineDuJeu, dossier + "/" + EcritureDuMonde.FichierHistoire, "saisons", "l'histoire d'un monde généré", LireSaison);
        if (gc != gj || gc != gh || vc != vj || vc != vh)
            throw new ErreurDeDonnees($"Les trois fichiers de {dossier} ne viennent pas du même monde (graines {gc}, {gj}, {gh}). Refabrique-les : ./simu monde --graine {gc}");
        return new MondeLu(gc, vc, clubs, joueurs, histoire);
    }

    private static (long, int, List<T>) Entete<T>(string racine, string chemin, string cle, string role, Func<ObjetStrict, T> lire)
    {
        ObjetStrict f = ObjetStrict.LireFichier(racine, chemin, role);
        f.ExigerVersion(EcritureDuMonde.VersionFormat);
        long graine = f.Entier("graine");
        int version = (int)f.Entier("version_generateur");
        var liste = new List<T>();
        foreach (ObjetStrict o in f.ListeDObjets(cle)) { liste.Add(lire(o)); o.Fermer(); }
        f.Fermer();
        return (graine, version, liste);
    }

    private static IReadOnlyList<string> Textes(ObjetStrict o, string cle)
    {
        Valeur v = o.Brut(cle);
        if (v.Sorte != SorteDeValeur.Liste || v.Elements.Any(e => e.Sorte != SorteDeValeur.Texte))
            throw o.Erreur(cle, "Attendu : une liste de textes entre crochets.");
        return v.Elements.Select(e => e.EnTexte()).ToArray();
    }

    private static Club LireClub(ObjetStrict o)
    {
        string id = o.Texte("id"), nom = o.Texte("nom"), pays = o.Texte("pays");
        int division = (int)o.Entier("division");
        ObjetStrict ville = o.Objet("ville");
        string nomVille = ville.Texte("nom"); long habitants = ville.Entier("habitants"); ville.Fermer();
        int? fondation = o.EstNul("fondation") ? null : (int)o.Entier("fondation");
        double revenus = o.Nombre("revenus"), masse = o.Nombre("masse_salariale"), prestige = o.Nombre("prestige"), niveau = o.Nombre("niveau_cible");
        string strategie = o.TexteParmi("strategie", new[] { "acheteur", "equilibre", "formateur" });
        ObjetStrict stade = o.Objet("stade");
        string nomStade = stade.Texte("nom"); long capacite = stade.Entier("capacite"); stade.Fermer();
        return new Club(id, nom, pays, division, nomVille, habitants, fondation, revenus, masse, prestige, niveau, strategie, nomStade, capacite);
    }

    private static Joueur LireJoueur(ObjetStrict o)
    {
        string id = o.Texte("id"), club = o.Texte("club"), nom = o.Texte("nom"), prenom = o.Texte("prenom"), nat = o.Texte("nationalite");
        string poste = o.TexteParmi("poste_origine", new[] { "G", "DC", "LAT", "MDEF", "MC", "MOFF", "AIL", "AC" });
        bool jeune = o.Booleen("jeune");
        int age = (int)o.Entier("age"), taille = (int)o.Entier("taille");
        string pied = o.TexteParmi("pied", new[] { "droit", "gauche" });
        int piedFaible = (int)o.Entier("pied_faible");
        ObjetStrict at = o.Objet("attributs");
        var attributs = new List<(string, int)>();
        foreach (string a in at.Cles) attributs.Add((a, (int)at.Entier(a)));
        at.Fermer();
        int plafond = (int)o.Entier("plafond");
        double vitesse = o.Nombre("vitesse_progression"), alea = o.Nombre("alea_annuel");
        int fragilite = (int)o.Entier("fragilite"), pro = (int)o.Entier("professionnalisme"), ambition = (int)o.Entier("ambition");
        return new Joueur(id, club, nom, prenom, nat, poste, jeune, age, taille, pied, piedFaible, attributs, plafond, vitesse, alea, fragilite, pro, ambition);
    }

    private static SaisonPassee LireSaison(ObjetStrict o) =>
        new((int)o.Entier("saison"), o.Texte("pays"), o.Texte("champion"), o.Texte("vainqueur_coupe"), Textes(o, "promus"), Textes(o, "relegues"));
}

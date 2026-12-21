using System.Text;
using Jeu.Donnees;
using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>
/// L'écriture et la relecture de l'état d'un joueur (champs demandés au contrat), pour la future sauvegarde.
/// Un réel s'écrit au plus court qui se relit au même bit près (format « R » ; le programme fige la langue des nombres,
/// InvariantGlobalization) : écrire, relire, réécrire donne le même texte.
/// </summary>
public static class EcritureDuJoueur
{
    private static readonly string[] Cles =
    {
        "gardien", "age", "attributs", "pied_faible", "plafond", "vitesse_progression", "alea_annuel", "fragilite", "maturite",
        "professionnalisme", "fatigue", "fatigue_fond", "forme", "minutes_52s", "minutes_28j", "axe_individuel", "aisance",
        "blessure", "historique_blessures",
    };

    public static string EnJson(Joueur j)
    {
        var sb = new StringBuilder();
        sb.Append('{');
        Cle(sb, "gardien", false); sb.Append(j.Gardien ? "true" : "false");
        Cle(sb, "age"); sb.Append(j.Age.ToString());
        Cle(sb, "attributs"); sb.Append('{');
        for (int a = 0; a < Attributs.Nombre; a++)
        {
            if (a > 0) sb.Append(',');
            Valeur.EcrireTexte(sb, Attributs.Tous[a]); sb.Append(':'); Reel(sb, j.Valeurs[a]);
        }
        sb.Append('}');
        Cle(sb, "pied_faible"); Reel(sb, j.PiedFaible);
        Cle(sb, "plafond"); Reel(sb, j.Plafond);
        Cle(sb, "vitesse_progression"); Reel(sb, j.VitesseProgression);
        Cle(sb, "alea_annuel"); Reel(sb, j.AleaAnnuel);
        Cle(sb, "fragilite"); if (j.Fragilite is double fr) Reel(sb, fr); else sb.Append("null");
        Cle(sb, "maturite"); sb.Append(j.Maturite.ToString());
        Cle(sb, "professionnalisme"); sb.Append(j.Professionnalisme is int p ? p.ToString() : "null");
        Cle(sb, "fatigue"); Reel(sb, j.Fatigue);
        Cle(sb, "fatigue_fond"); Reel(sb, j.FatigueFond);
        Cle(sb, "forme"); Reel(sb, j.Forme);
        Cle(sb, "minutes_52s"); sb.Append(j.Minutes52s.ToString());
        Cle(sb, "minutes_28j"); sb.Append(j.Minutes28j.ToString());
        Cle(sb, "axe_individuel"); if (j.AxeIndividuel == null) sb.Append("null"); else Valeur.EcrireTexte(sb, j.AxeIndividuel);
        Cle(sb, "aisance"); sb.Append('[');
        for (int z = 0; z < j.Aisance.Length; z++) { if (z > 0) sb.Append(','); Reel(sb, j.Aisance[z]); }
        sb.Append(']');
        Cle(sb, "blessure");
        if (j.Blessure is Blessure b)
        {
            sb.Append("{\"type\":"); Valeur.EcrireTexte(sb, b.Type);
            sb.Append(",\"D\":").Append(b.D.ToString());
            sb.Append(",\"E\":"); Reel(sb, b.E);
            sb.Append(",\"jours_restants\":").Append(b.JoursRestants.ToString());
            sb.Append(",\"f_retour\":"); Reel(sb, b.FRetour);
            sb.Append('}');
        }
        else sb.Append("null");
        Cle(sb, "historique_blessures"); sb.Append('[');
        for (int i = 0; i < j.Historique.Count; i++)
        {
            AntecedentDeBlessure h = j.Historique[i];
            if (i > 0) sb.Append(',');
            sb.Append("{\"type\":"); Valeur.EcrireTexte(sb, h.Type);
            sb.Append(",\"date_retour\":").Append(h.DateRetour.ToString());
            sb.Append(",\"grave\":").Append(h.Grave ? "true" : "false").Append('}');
        }
        sb.Append("]}");
        return sb.ToString();
    }

    private static void Cle(StringBuilder sb, string nom, bool virgule = true)
    {
        if (virgule) sb.Append(',');
        Valeur.EcrireTexte(sb, nom);
        sb.Append(':');
    }

    private static void Reel(StringBuilder sb, double r)
    {
        if (double.IsNaN(r) || double.IsInfinity(r)) throw new InvalidOperationException("Un état de joueur ne contient jamais de nombre infini ou indéfini.");
        sb.Append((r == 0.0 ? 0.0 : r).ToString("R"));
    }

    /// <summary>
    /// Relit un joueur. Lecture stricte : clé inconnue ou manquante, blessure absente du catalogue (cas limites) : refus.
    /// « parDefaut » reçoit les noms des champs absents (null) remplacés par leur valeur par défaut, à signaler dans
    /// l'en-tête du journal (cas limites : professionnalisme 50, fragilité 1,0).
    /// </summary>
    public static Joueur DepuisJson(string texte, ReglagesDeProgression r, List<string>? parDefaut = null)
    {
        Valeur v;
        try { v = Valeur.LireJson(texte); }
        catch (ErreurDeJson e) { throw new ErreurDeDonnees($"État de joueur illisible, ligne {e.Ligne} : {e.Defaut}."); }
        if (v.Sorte != SorteDeValeur.Objet) throw new ErreurDeDonnees("État de joueur illisible : un objet était attendu.");
        foreach (Champ c in v.Champs)
            if (!Cles.Contains(c.Nom)) throw new ErreurDeDonnees($"État de joueur : clé inconnue « {c.Nom} ».");
        Valeur Lire(Valeur o, string cle) => o.Chercher(cle) ?? throw new ErreurDeDonnees($"État de joueur : clé manquante « {cle} ».");

        var j = new Joueur
        {
            Gardien = Lire(v, "gardien").EnBooleen(),
            Age = (int)Lire(v, "age").EnEntier(),
            PiedFaible = Lire(v, "pied_faible").EnReel(),
            Plafond = Lire(v, "plafond").EnReel(),
            VitesseProgression = Lire(v, "vitesse_progression").EnReel(),
            AleaAnnuel = Lire(v, "alea_annuel").EnReel(),
            Maturite = (int)Lire(v, "maturite").EnEntier(),
            Fatigue = Lire(v, "fatigue").EnReel(),
            FatigueFond = Lire(v, "fatigue_fond").EnReel(),
            Forme = Lire(v, "forme").EnReel(),
            Minutes52s = (int)Lire(v, "minutes_52s").EnEntier(),
            Minutes28j = (int)Lire(v, "minutes_28j").EnEntier(),
        };
        Valeur fr = Lire(v, "fragilite");
        if (fr.EstNul) parDefaut?.Add("fragilite"); else j.Fragilite = fr.EnReel();
        Valeur pro = Lire(v, "professionnalisme");
        if (pro.EstNul) parDefaut?.Add("professionnalisme"); else j.Professionnalisme = (int)pro.EnEntier();
        Valeur axe = Lire(v, "axe_individuel");
        j.AxeIndividuel = axe.EstNul ? null : axe.EnTexte();

        Valeur attributs = Lire(v, "attributs");
        if (attributs.Champs.Count != Attributs.Nombre) throw new ErreurDeDonnees($"État de joueur : « attributs » doit avoir les {Attributs.Nombre} attributs des familles.");
        for (int a = 0; a < Attributs.Nombre; a++) j.Valeurs[a] = Lire(attributs, Attributs.Tous[a]).EnReel();
        IReadOnlyList<Valeur> aisance = Lire(v, "aisance").Elements;
        if (aisance.Count != j.Aisance.Length) throw new ErreurDeDonnees("État de joueur : « aisance » doit avoir quinze zones.");
        for (int z = 0; z < aisance.Count; z++) j.Aisance[z] = aisance[z].EnReel();

        Valeur b = Lire(v, "blessure");
        if (!b.EstNul)
        {
            string type = Lire(b, "type").EnTexte();
            r.Type(type); // refuse un type absent du catalogue
            j.Blessure = new Blessure
            {
                Type = type, D = (int)Lire(b, "D").EnEntier(), E = Lire(b, "E").EnReel(),
                JoursRestants = (int)Lire(b, "jours_restants").EnEntier(), FRetour = Lire(b, "f_retour").EnReel(),
            };
        }
        foreach (Valeur h in Lire(v, "historique_blessures").Elements)
        {
            string type = Lire(h, "type").EnTexte();
            r.Type(type);
            j.Historique.Add(new AntecedentDeBlessure(type, (int)Lire(h, "date_retour").EnEntier(), Lire(h, "grave").EnBooleen()));
        }
        return j;
    }

    /// <summary>L'empreinte d'un effectif : même graine, mêmes réglages, même empreinte.</summary>
    public static string EmpreinteDe(IEnumerable<Joueur> joueurs) => Empreinte.DeLignes(joueurs.Select(EnJson));
}

using System.Text;
using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>
/// Un journal que le moteur demande d'écrire hors du contrat (un champ ajouté qui prend un nom réservé,
/// ou donné deux fois). Le défaut vient du moteur, pas des fichiers de Raphaël : le message le dit, en
/// français, et la commande l'affiche sans trace technique.
/// </summary>
public sealed class ErreurDeJournal : Exception
{
    public ErreurDeJournal(string defaut)
        : base("Journal refusé : " + defaut + "\nCe défaut vient du moteur de match, pas de tes fichiers. Copie ce message et donne-le au CEO.") { }
}

/// <summary>
/// L'unique écrivain du journal : la seule fonction qui transforme une ligne en texte.
/// Le fichier, l'empreinte du match et les références passent tous par elle.
/// Tous les nombres sont écrits à partir d'entiers : le texte est le même sur toute machine.
/// </summary>
public static class EcritureDuJournal
{
    private static readonly string[] ReservesEntete =
    {
        "type", "format", "version_format", "moteur", "graine", "pas_par_seconde", "terrain", "equipes",
        "fournit", "reglages_tactiques_non_lus", "empreintes",
        // Les champs facultatifs du plan 0.4 : écrits à leur place, jamais comme champs ajoutés.
        "carte_de_valeur", "gardien_provisoire", "zones", "reglages_moteur_non_lus", "situation",
    };
    private static readonly string[] ReservesEquipe = { "nom", "joueurs", "gardien", "ligne_defensive", "meneur_ligne", "ligne_du_milieu" };
    private static readonly string[] ReservesJoueurEntete = { "numero" };
    private static readonly string[] ReservesTrame = { "type", "pas", "ballon", "joueurs" };
    private static readonly string[] ReservesBallon = { "position", "hauteur" };
    private static readonly string[] ReservesJoueurTrame = { "numero", "position" };
    private static readonly string[] ReservesEvenement = { "type", "pas", "genre", "joueur", "equipe", "position", "issue" };

    public static string Ecrire(LigneDuJournal ligne)
    {
        var sb = new StringBuilder(1024);
        switch (ligne)
        {
            case Entete e: EcrireEntete(sb, e); break;
            case Trame t: EcrireTrame(sb, t); break;
            case Evenement ev: EcrireEvenement(sb, ev); break;
            case Fin f: EcrireFin(sb, f); break;
            default: throw new InvalidOperationException("Sorte de ligne inconnue de l'écrivain du journal.");
        }
        return sb.ToString();
    }

    private static void EcrireEntete(StringBuilder sb, Entete e)
    {
        sb.Append("{\"type\":\"entete\",\"format\":");
        Valeur.EcrireTexte(sb, e.Format);
        sb.Append(",\"version_format\":");
        Valeur.EcrireEntier(sb, e.VersionFormat);
        sb.Append(",\"moteur\":{\"nom\":");
        Valeur.EcrireTexte(sb, e.Moteur.Nom);
        sb.Append(",\"version\":");
        Valeur.EcrireEntier(sb, e.Moteur.Version);
        sb.Append("},\"graine\":");
        Valeur.EcrireEntier(sb, e.Graine);
        sb.Append(",\"pas_par_seconde\":");
        Valeur.EcrireEntier(sb, e.PasParSeconde);
        sb.Append(",\"terrain\":{\"longueur\":");
        Geometrie.EcrireEnMetres(sb, e.Terrain.LongueurCm);
        sb.Append(",\"largeur\":");
        Geometrie.EcrireEnMetres(sb, e.Terrain.LargeurCm);
        sb.Append("},\"equipes\":{\"A\":");
        EcrireEquipe(sb, e.EquipeA);
        sb.Append(",\"B\":");
        EcrireEquipe(sb, e.EquipeB);
        sb.Append("},\"fournit\":");
        Valeur.EcrireTexte(sb, e.Fournit);
        sb.Append(",\"reglages_tactiques_non_lus\":[");
        for (int i = 0; i < e.ReglagesTactiquesNonLus.Count; i++)
        {
            if (i > 0) sb.Append(',');
            Valeur.EcrireTexte(sb, e.ReglagesTactiquesNonLus[i]);
        }
        sb.Append("],\"empreintes\":{\"reglages\":");
        Valeur.EcrireTexte(sb, e.Empreintes.Reglages);
        sb.Append(",\"equipes\":");
        Valeur.EcrireTexte(sb, e.Empreintes.Equipes);
        sb.Append(",\"tactiques\":");
        Valeur.EcrireTexte(sb, e.Empreintes.Tactiques);
        sb.Append(",\"conditions\":");
        Valeur.EcrireTexte(sb, e.Empreintes.Conditions);
        sb.Append('}');
        EcrireFacultatifs(sb, e.Facultatifs);
        EcrireAjoutes(sb, e.ChampsAjoutes, ReservesEntete, "l'en-tête");
        sb.Append('}');
    }

    private static void EcrireEquipe(StringBuilder sb, EquipeDEntete equipe)
    {
        sb.Append("{\"nom\":");
        Valeur.EcrireTexte(sb, equipe.Nom);
        sb.Append(",\"joueurs\":[");
        for (int i = 0; i < equipe.Joueurs.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append("{\"numero\":");
            Valeur.EcrireEntier(sb, equipe.Joueurs[i].Numero);
            EcrireAjoutes(sb, equipe.Joueurs[i].ChampsAjoutes, ReservesJoueurEntete, "un joueur de l'en-tête");
            sb.Append('}');
        }
        sb.Append(']');
        EcrireFacultatifs(sb, equipe.Facultatifs);
        EcrireAjoutes(sb, equipe.ChampsAjoutes, ReservesEquipe, "une équipe de l'en-tête");
        sb.Append('}');
    }

    /// <summary>
    /// Les champs facultatifs de l'en-tête (plan 0.4), dans un ordre fixe. Un champ qui vaut « null »
    /// n'est pas écrit du tout : l'en-tête d'un moteur qui n'en fournit aucun reste celui du socle.
    /// </summary>
    private static void EcrireFacultatifs(StringBuilder sb, FacultatifsDEntete f)
    {
        if (f.CarteDeValeur is CarteDeValeur carte)
        {
            foreach (Valeur v in new[] { carte.Max, carte.Portee, carte.Plancher })
                if (v.Sorte is not (SorteDeValeur.Entier or SorteDeValeur.Fixe))
                    throw new InvalidOperationException("« carte_de_valeur » ne porte que des nombres entiers ou fixes.");
            sb.Append(",\"carte_de_valeur\":{\"max\":");
            carte.Max.EcrireJson(sb);
            sb.Append(",\"portee\":");
            carte.Portee.EcrireJson(sb);
            sb.Append(",\"plancher\":");
            carte.Plancher.EcrireJson(sb);
            sb.Append('}');
        }
        if (f.GardienProvisoire is bool provisoire)
            sb.Append(",\"gardien_provisoire\":").Append(provisoire ? "true" : "false");
        if (f.Zones is ZonesDEntete zones)
        {
            sb.Append(",\"zones\":{\"x\":");
            EcrireListeEnMetres(sb, zones.LimitesXCm);
            sb.Append(",\"y\":");
            EcrireListeEnMetres(sb, zones.LimitesYCm);
            sb.Append(",\"limite_relance\":");
            Geometrie.EcrireEnMetres(sb, zones.LimiteRelanceCm);
            sb.Append('}');
        }
        if (f.ReglagesMoteurNonLus is IReadOnlyList<string> nonLus)
        {
            // Même forme que « reglages_tactiques_non_lus » (R88) : triée, sans doublon. Une liste mal rangée est un défaut du moteur.
            for (int i = 1; i < nonLus.Count; i++)
                if (string.CompareOrdinal(nonLus[i - 1], nonLus[i]) >= 0)
                    throw new InvalidOperationException(
                        $"« reglages_moteur_non_lus » doit être triée et sans doublon : « {nonLus[i - 1]} » puis « {nonLus[i]} ».");
            sb.Append(",\"reglages_moteur_non_lus\":");
            EcrireListeDeTextes(sb, nonLus);
        }
        if (f.Situation is SituationDEntete situation)
        {
            if (situation.Affichage.Sorte != SorteDeValeur.Objet)
                throw new InvalidOperationException("« situation → affichage » est un objet.");
            sb.Append(",\"situation\":{\"nom\":");
            Valeur.EcrireTexte(sb, situation.Nom);
            sb.Append(",\"empreinte\":");
            Valeur.EcrireTexte(sb, situation.Empreinte);
            sb.Append(",\"affichage\":");
            situation.Affichage.EcrireJson(sb);
            sb.Append('}');
        }
    }

    private static void EcrireFacultatifs(StringBuilder sb, FacultatifsDEquipe f)
    {
        if (f.Gardien is int gardien)
        {
            sb.Append(",\"gardien\":");
            Valeur.EcrireEntier(sb, gardien);
        }
        if (f.LigneDefensive is IReadOnlyList<int> ligne)
        {
            sb.Append(",\"ligne_defensive\":");
            EcrireListeDEntiers(sb, ligne);
        }
        if (f.MeneurLigne is int meneur)
        {
            sb.Append(",\"meneur_ligne\":");
            Valeur.EcrireEntier(sb, meneur);
        }
        if (f.LigneDuMilieu is IReadOnlyList<int> milieu)
        {
            sb.Append(",\"ligne_du_milieu\":");
            EcrireListeDEntiers(sb, milieu);
        }
    }

    private static void EcrireListeDEntiers(StringBuilder sb, IReadOnlyList<int> nombres)
    {
        sb.Append('[');
        for (int i = 0; i < nombres.Count; i++)
        {
            if (i > 0) sb.Append(',');
            Valeur.EcrireEntier(sb, nombres[i]);
        }
        sb.Append(']');
    }

    private static void EcrireListeEnMetres(StringBuilder sb, IReadOnlyList<long> centimetres)
    {
        sb.Append('[');
        for (int i = 0; i < centimetres.Count; i++)
        {
            if (i > 0) sb.Append(',');
            Geometrie.EcrireEnMetres(sb, centimetres[i]);
        }
        sb.Append(']');
    }

    private static void EcrireListeDeTextes(StringBuilder sb, IReadOnlyList<string> textes)
    {
        sb.Append('[');
        for (int i = 0; i < textes.Count; i++)
        {
            if (i > 0) sb.Append(',');
            Valeur.EcrireTexte(sb, textes[i]);
        }
        sb.Append(']');
    }

    private static void EcrireTrame(StringBuilder sb, Trame t)
    {
        sb.Append("{\"type\":\"trame\",\"pas\":");
        Valeur.EcrireEntier(sb, t.Pas);
        sb.Append(",\"ballon\":{\"position\":");
        EcrirePoint(sb, t.Ballon.Position);
        sb.Append(",\"hauteur\":");
        Geometrie.EcrireEnMetres(sb, t.Ballon.HauteurCm);
        EcrireAjoutes(sb, t.Ballon.ChampsAjoutes, ReservesBallon, "le ballon d'une trame");
        sb.Append("},\"joueurs\":{\"A\":");
        EcrireJoueurs(sb, t.JoueursA);
        sb.Append(",\"B\":");
        EcrireJoueurs(sb, t.JoueursB);
        sb.Append('}');
        // Sans champ ajouté, le texte est celui d'avant, au caractère près : les empreintes ne bougent pas.
        EcrireAjoutes(sb, t.ChampsAjoutes, ReservesTrame, "une trame");
        sb.Append('}');
    }

    private static void EcrireJoueurs(StringBuilder sb, IReadOnlyList<JoueurDeTrame> joueurs)
    {
        sb.Append('[');
        for (int i = 0; i < joueurs.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append("{\"numero\":");
            Valeur.EcrireEntier(sb, joueurs[i].Numero);
            sb.Append(",\"position\":");
            EcrirePoint(sb, joueurs[i].Position);
            EcrireAjoutes(sb, joueurs[i].ChampsAjoutes, ReservesJoueurTrame, "un joueur d'une trame");
            sb.Append('}');
        }
        sb.Append(']');
    }

    private static void EcrireEvenement(StringBuilder sb, Evenement e)
    {
        if (e.Equipe != null && e.Equipe != Evenement.EquipeA && e.Equipe != Evenement.EquipeB)
            throw new InvalidOperationException($"Événement « {e.Genre} » : l'équipe vaut « A », « B » ou rien, pas « {e.Equipe} ».");
        sb.Append("{\"type\":\"evenement\",\"pas\":");
        Valeur.EcrireEntier(sb, e.Pas);
        sb.Append(",\"genre\":");
        Valeur.EcrireTexte(sb, e.Genre);
        sb.Append(",\"joueur\":");
        if (e.Joueur is int numero) Valeur.EcrireEntier(sb, numero); else sb.Append("null");
        sb.Append(",\"equipe\":");
        if (e.Equipe != null) Valeur.EcrireTexte(sb, e.Equipe); else sb.Append("null");
        sb.Append(",\"position\":");
        if (e.Position is PointCm p) EcrirePoint(sb, p); else sb.Append("null");
        sb.Append(",\"issue\":");
        if (e.Issue != null) Valeur.EcrireTexte(sb, e.Issue); else sb.Append("null");
        EcrireAjoutes(sb, e.ChampsPropres, ReservesEvenement, $"l'événement « {e.Genre} »");
        sb.Append('}');
    }

    private static void EcrireFin(StringBuilder sb, Fin f)
    {
        sb.Append("{\"type\":\"fin\",\"pas\":");
        Valeur.EcrireEntier(sb, f.Pas);
        sb.Append(",\"trames\":");
        Valeur.EcrireEntier(sb, f.Trames);
        sb.Append(",\"evenements\":");
        Valeur.EcrireEntier(sb, f.Evenements);
        sb.Append(",\"empreinte\":");
        Valeur.EcrireTexte(sb, f.Empreinte);
        sb.Append('}');
    }

    private static void EcrirePoint(StringBuilder sb, PointCm p)
    {
        sb.Append('[');
        Geometrie.EcrireEnMetres(sb, p.X);
        sb.Append(',');
        Geometrie.EcrireEnMetres(sb, p.Y);
        sb.Append(']');
    }

    private static void EcrireAjoutes(StringBuilder sb, IReadOnlyList<Champ> champs, string[] reserves, string ou)
    {
        for (int i = 0; i < champs.Count; i++)
        {
            string nom = champs[i].Nom;
            if (Array.IndexOf(reserves, nom) >= 0)
                throw new ErreurDeJournal($"Le champ « {nom} » est réservé par le contrat dans {ou} : le moteur doit choisir un autre nom.");
            for (int j = 0; j < i; j++)
                if (string.Equals(champs[j].Nom, nom, StringComparison.Ordinal))
                    throw new ErreurDeJournal($"Le champ « {nom} » est donné deux fois dans {ou}.");
            sb.Append(',');
            Valeur.EcrireTexte(sb, nom);
            sb.Append(':');
            champs[i].Valeur.EcrireJson(sb);
        }
    }
}

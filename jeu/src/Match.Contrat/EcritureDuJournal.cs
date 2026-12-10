using System.Text;
using Jeu.Noyau;

namespace Jeu.Match.Contrat;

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
    };
    private static readonly string[] ReservesEquipe = { "nom", "joueurs" };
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
        EcrireAjoutes(sb, equipe.ChampsAjoutes, ReservesEquipe, "une équipe de l'en-tête");
        sb.Append('}');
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
                throw new InvalidOperationException($"Le champ « {nom} » est réservé par le contrat dans {ou} : choisis un autre nom.");
            for (int j = 0; j < i; j++)
                if (string.Equals(champs[j].Nom, nom, StringComparison.Ordinal))
                    throw new InvalidOperationException($"Le champ « {nom} » est donné deux fois dans {ou}.");
            sb.Append(',');
            Valeur.EcrireTexte(sb, nom);
            sb.Append(':');
            champs[i].Valeur.EcrireJson(sb);
        }
    }
}

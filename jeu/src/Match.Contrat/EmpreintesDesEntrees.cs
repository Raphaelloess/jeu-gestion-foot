using System.Text;
using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>
/// Les empreintes de ce qui entre dans un match. Elles se calculent sur les valeurs lues, pas sur
/// les octets des fichiers : une fin de ligne, un espace ou un commentaire d'unité changés ne les changent pas.
/// </summary>
public static class EmpreintesDesEntrees
{
    public static EmpreintesDEntete Calculer(EntreeDuMatch entree)
    {
        var reglages = new StringBuilder();
        foreach (var paire in entree.ReglagesMoteur.ParNom)
        {
            Valeur.EcrireTexte(reglages, paire.Key);
            reglages.Append('=');
            Valeur.EcrireBitsDUnReel(reglages, paire.Value);
            reglages.Append('\n');
        }

        var equipes = new StringBuilder();
        EcrireEquipe(equipes, "A", entree.Equipes.A);
        EcrireEquipe(equipes, "B", entree.Equipes.B);

        var tactiques = new StringBuilder();
        tactiques.Append("A=");
        entree.Equipes.A.Tactique.EcrireCanonique(tactiques);
        tactiques.Append("\nB=");
        entree.Equipes.B.Tactique.EcrireCanonique(tactiques);
        tactiques.Append('\n');

        var conditions = new StringBuilder();
        conditions.Append("terrain=");
        Valeur.EcrireEntier(conditions, entree.Conditions.Terrain.LongueurCm);
        conditions.Append('x');
        Valeur.EcrireEntier(conditions, entree.Conditions.Terrain.LargeurCm);
        conditions.Append("\nautres=");
        entree.Conditions.Autres.EcrireCanonique(conditions);
        conditions.Append('\n');

        return new EmpreintesDEntete(
            Empreinte.DeTexte(reglages.ToString()),
            Empreinte.DeTexte(equipes.ToString()),
            Empreinte.DeTexte(tactiques.ToString()),
            Empreinte.DeTexte(conditions.ToString()));
    }

    private static void EcrireEquipe(StringBuilder sb, string cote, EquipeDuMatch equipe)
    {
        sb.Append(cote).Append('=');
        Valeur.EcrireTexte(sb, equipe.Nom);
        sb.Append('\n');
        foreach (JoueurDuMatch j in equipe.Joueurs)
        {
            Valeur.EcrireEntier(sb, j.Numero);
            sb.Append(':');
            j.Qualites.EcrireCanonique(sb);
            sb.Append('\n');
        }
        // Écrite seulement quand elle existe : l'empreinte des équipes du moteur factice ne bouge pas.
        if (equipe.Composition != null)
        {
            sb.Append("composition=");
            foreach (int numero in equipe.Composition)
            {
                Valeur.EcrireEntier(sb, numero);
                sb.Append(',');
            }
            sb.Append('\n');
        }
    }
}

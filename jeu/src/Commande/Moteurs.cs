using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Contrat;
using Jeu.Match.Factice;

namespace Jeu.Commande;

/// <summary>Les moteurs de match que la commande connaît. Pour en brancher un : l'ajouter dans « Trouver ».</summary>
public static class Moteurs
{
    private static readonly string[] Construits = { MoteurFactice.NomDuMoteur, MoteurAgents.NomDuMoteur };
    private static readonly string[] PasEncoreConstruits = { "zones" };

    public static string Liste =>
        "Moteurs construits : " + string.Join(", ", Construits) +
        ". Prévus, pas encore construits : " + string.Join(", ", PasEncoreConstruits) + ".";

    /// <summary>
    /// « dOu » dit d'où vient le nom (une option ou le fichier par défaut), pour que le message dise où corriger.
    /// « exemple » est la ligne d'exemple de la commande tapée : le message ne doit jamais citer une autre commande (reprise R3).
    /// </summary>
    public static IMoteurDeMatch Trouver(string nom, string dOu, string exemple)
    {
        if (nom == MoteurFactice.NomDuMoteur) return new MoteurFactice();
        if (nom == MoteurAgents.NomDuMoteur) return new MoteurAgents(ReglagesTactiquesNonLus);
        if (Array.IndexOf(PasEncoreConstruits, nom) >= 0)
            throw new ErreurDeCommande(
                $"Le moteur « {nom} » ({dOu}) n'est pas encore construit.\n" + Liste + "\n" +
                $"Exemple : {exemple} --moteur factice");
        throw new ErreurDeCommande(
            $"Moteur inconnu : « {nom} » ({dOu}).\n" + Liste + "\n" +
            $"Exemple : {exemple} --moteur factice");
    }

    /// <summary>
    /// R88 (tâche 1.0c, module Données), passée au moteur à agents : lui n'a pas le droit d'appeler Données.
    /// « reglages » est l'objet « reglages » de la tactique, tel que Données l'a lu.
    /// </summary>
    public static IReadOnlyList<string> ReglagesTactiquesNonLus(Jeu.Noyau.Valeur reglages, IReadOnlyCollection<string> curseurs, IReadOnlyCollection<string> consignes) =>
        LectureDesTactiques.NonLus(new TactiqueLue("", "", reglages), new ReglagesTactiquesLus(curseurs, consignes));

    /// <summary>Le nom à afficher pour que personne ne prenne un moteur d'essai pour le jeu.</summary>
    public static string Mention(IMoteurDeMatch moteur) =>
        moteur.Nom == MoteurFactice.NomDuMoteur
            ? MoteurFactice.NomAffiche + " : ce n'est pas encore du football"
            : "";
}

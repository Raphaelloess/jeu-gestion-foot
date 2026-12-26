namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 36 (R246) : les compteurs hors journal de la règle, des signaux, jamais des cibles. Rien n'est compté règle éteinte.
/// « Tires » : les contacts d'un défenseur de champ avec une passe au sol qui ont tiré leur chance ; « Manques » : ceux où il a laissé filer la passe.
/// </summary>
public sealed class CompteursDuLot36
{
    public long Tires { get; set; }
    public long Manques { get; set; }
}

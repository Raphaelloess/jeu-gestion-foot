using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Ce qu'on garde d'un match une fois son journal lu : sa graine, son empreinte, et ses quantités
/// élémentaires, toutes entières. Rien n'est résumé ici : c'est le Lot qui résume.
/// </summary>
public sealed class MesuresDUnMatch
{
    private readonly long[] _quantites;

    public MesuresDUnMatch(long graine, string empreinte, bool positionsFournies, long[] quantites)
    {
        if (quantites.Length != Catalogue.Quantites.Count)
            throw new ArgumentException("Il faut une valeur par quantité du catalogue, dans son ordre.", nameof(quantites));
        Graine = graine;
        Empreinte = empreinte;
        PositionsFournies = positionsFournies;
        _quantites = quantites;
    }

    public long Graine { get; }

    /// <summary>L'empreinte écrite sur la ligne de fin du journal.</summary>
    public string Empreinte { get; }

    /// <summary>Faux si le journal ne contient pas de positions continues : les quantités tirées des positions ne valent alors rien.</summary>
    public bool PositionsFournies { get; }

    /// <summary>Les quantités, dans l'ordre du catalogue.</summary>
    public IReadOnlyList<long> Quantites => _quantites;

    public long Valeur(string quantite)
    {
        int rang = Catalogue.Rang(quantite);
        if (rang < 0) throw new ArgumentException($"Quantité inconnue : « {quantite} ».", nameof(quantite));
        return _quantites[rang];
    }
}

/// <summary>
/// Le calcul des mesures d'un match. Il lit les lignes du journal une à une, dans l'ordre où elles
/// arrivent, et ne garde que la trame précédente : un match complet ne tient pas à garder en mémoire.
/// Il ne suppose pas que les événements arrivent dans l'ordre des pas. Tous les comptes sont entiers,
/// pour que le même journal donne les mêmes mesures sur toute machine.
/// </summary>
public static class CalculDesMesures
{
    public const string PositionsContinues = "continues";

    public static MesuresDUnMatch Mesurer(IEnumerable<LigneDuJournal> journal)
    {
        var q = new long[Catalogue.Quantites.Count];
        int rangPas = Catalogue.Rang(Catalogue.Pas);
        int rangTrames = Catalogue.Rang(Catalogue.Trames);
        int rangEvenements = Catalogue.Rang(Catalogue.Evenements);
        int rangAnomalies = Catalogue.Rang(Catalogue.AnomaliesTechniques);
        int rangRebonds = Catalogue.Rang(Catalogue.Rebonds);
        int rangContacts = Catalogue.Rang(Catalogue.Contacts);
        int rangContactsA = Catalogue.Rang(Catalogue.ContactsA);
        int rangContactsB = Catalogue.Rang(Catalogue.ContactsB);
        int rangSignaux = Catalogue.Rang(Catalogue.Signaux);
        int rangSignauxA = Catalogue.Rang(Catalogue.SignauxA);
        int rangSignauxB = Catalogue.Rang(Catalogue.SignauxB);
        int rangBallon = Catalogue.Rang(Catalogue.DistanceDuBallonCm);
        int rangHauteur = Catalogue.Rang(Catalogue.HauteurDuBallonCumuleeCm);
        int rangJoueursA = Catalogue.Rang(Catalogue.DistanceDesJoueursCmA);
        int rangJoueursB = Catalogue.Rang(Catalogue.DistanceDesJoueursCmB);

        Entete? entete = null;
        Fin? fin = null;
        Trame? precedente = null;
        long dernierPas = 0;

        foreach (LigneDuJournal ligne in journal)
        {
            switch (ligne)
            {
                case Entete e:
                    entete = e;
                    break;

                case Trame t:
                    q[rangTrames]++;
                    if (t.Pas > dernierPas) dernierPas = t.Pas;
                    q[rangHauteur] += t.Ballon.HauteurCm;
                    if (precedente != null)
                    {
                        q[rangBallon] += Chemin(precedente.Ballon.Position, t.Ballon.Position);
                        q[rangJoueursA] += CheminDUneEquipe(precedente.JoueursA, t.JoueursA);
                        q[rangJoueursB] += CheminDUneEquipe(precedente.JoueursB, t.JoueursB);
                    }
                    precedente = t;
                    break;

                case Evenement ev:
                    q[rangEvenements]++;
                    if (ev.Pas > dernierPas) dernierPas = ev.Pas;
                    bool equipeA = string.Equals(ev.Equipe, Evenement.EquipeA, StringComparison.Ordinal);
                    bool equipeB = string.Equals(ev.Equipe, Evenement.EquipeB, StringComparison.Ordinal);
                    switch (ev.Genre)
                    {
                        case Catalogue.GenreAnomalieTechnique:
                            q[rangAnomalies]++;
                            break;
                        case Catalogue.GenreRebond:
                            q[rangRebonds]++;
                            break;
                        case Catalogue.GenreContact:
                            q[rangContacts]++;
                            if (equipeA) q[rangContactsA]++;
                            if (equipeB) q[rangContactsB]++;
                            break;
                        case Catalogue.GenreSignal:
                            q[rangSignaux]++;
                            if (equipeA) q[rangSignauxA]++;
                            if (equipeB) q[rangSignauxB]++;
                            break;
                    }
                    break;

                case Fin f:
                    fin = f;
                    break;
            }
        }

        if (entete == null)
            throw new JournalIllisible("Journal illisible : il n'a pas d'en-tête, on ne peut pas le mesurer.");
        if (fin == null)
            throw new JournalIllisible("Journal illisible : il n'a pas de ligne de fin (fichier coupé ?), on ne peut pas le mesurer. Rejoue le match pour le refabriquer.");

        q[rangPas] = fin.Pas > dernierPas ? fin.Pas : dernierPas;
        bool positions = string.Equals(entete.Fournit, PositionsContinues, StringComparison.Ordinal) && q[rangTrames] > 0;
        return new MesuresDUnMatch(entete.Graine, fin.Empreinte, positions, q);
    }

    /// <summary>La longueur du segment entre deux points, arrondie au centimètre.</summary>
    private static long Chemin(PointCm de, PointCm vers)
    {
        double dx = vers.X - de.X, dy = vers.Y - de.Y;
        return Maths.Arrondir(Maths.Racine(dx * dx + dy * dy));
    }

    /// <summary>Chaque joueur est retrouvé par son numéro : le journal ne promet pas l'ordre des joueurs dans une trame.</summary>
    private static long CheminDUneEquipe(IReadOnlyList<JoueurDeTrame> avant, IReadOnlyList<JoueurDeTrame> apres)
    {
        long total = 0;
        for (int i = 0; i < apres.Count; i++)
        {
            JoueurDeTrame j = apres[i];
            JoueurDeTrame? ancien = null;
            if (i < avant.Count && avant[i].Numero == j.Numero) ancien = avant[i];
            else
                foreach (JoueurDeTrame a in avant)
                    if (a.Numero == j.Numero) { ancien = a; break; }
            // Un joueur absent de la trame d'avant n'a pas de chemin à compter.
            if (ancien != null) total += Chemin(ancien.Position, j.Position);
        }
        return total;
    }
}

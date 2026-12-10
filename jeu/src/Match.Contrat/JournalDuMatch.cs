using System.Text;
using Jeu.Noyau;

namespace Jeu.Match.Contrat;

/// <summary>Une ligne du journal, avec son texte tel que l'unique écrivain l'a produit.</summary>
public sealed record LigneEcrite(LigneDuJournal Ligne, string Texte);

/// <summary>
/// Le journal d'un match : la suite ordonnée de ses lignes, dans l'ordre où le moteur les émet.
/// C'est ici que tout appelant passe pour jouer un match, quel que soit le moteur.
/// </summary>
public static class JournalDuMatch
{
    /// <summary>
    /// Joue le match. Les lignes arrivent au fur et à mesure ; la dernière est la ligne de fin,
    /// qui porte l'empreinte du match. L'empreinte porte sur les lignes « trame » et « evenement »,
    /// dans l'ordre, qu'elles soient ensuite écrites dans un fichier ou non. Elle ne porte pas sur
    /// l'en-tête : un réglage reçu mais non lu ne change donc pas l'empreinte du match.
    /// </summary>
    public static IEnumerable<LigneEcrite> Jouer(IMoteurDeMatch moteur, EntreeDuMatch entree)
    {
        using var calcul = new CalculDEmpreinte();
        long trames = 0, evenements = 0, dernierPas = 0;
        bool enteteVu = false;

        foreach (LigneDuJournal ligne in moteur.Jouer(entree))
        {
            switch (ligne)
            {
                case Entete e:
                    if (enteteVu) throw new InvalidOperationException("Le moteur a émis deux en-têtes.");
                    if (e.Moteur.Nom != moteur.Nom || e.Moteur.Version != moteur.Version)
                        throw new InvalidOperationException("L'en-tête ne porte pas le nom et la version du moteur qui joue.");
                    enteteVu = true;
                    yield return new LigneEcrite(e, EcritureDuJournal.Ecrire(e));
                    break;

                case Trame t:
                    ExigerEntete(enteteVu);
                    string texteTrame = EcritureDuJournal.Ecrire(t);
                    calcul.AjouterLigne(texteTrame);
                    trames++;
                    if (t.Pas > dernierPas) dernierPas = t.Pas;
                    yield return new LigneEcrite(t, texteTrame);
                    break;

                case Evenement ev:
                    ExigerEntete(enteteVu);
                    string texteEvenement = EcritureDuJournal.Ecrire(ev);
                    calcul.AjouterLigne(texteEvenement);
                    evenements++;
                    if (ev.Pas > dernierPas) dernierPas = ev.Pas;
                    yield return new LigneEcrite(ev, texteEvenement);
                    break;

                default:
                    throw new InvalidOperationException("Un moteur n'émet que l'en-tête, des trames et des événements : la ligne de fin est écrite par le contrat.");
            }
        }

        ExigerEntete(enteteVu);
        var fin = new Fin { Pas = dernierPas, Trames = trames, Evenements = evenements, Empreinte = calcul.Terminer() };
        yield return new LigneEcrite(fin, EcritureDuJournal.Ecrire(fin));
    }

    private static void ExigerEntete(bool enteteVu)
    {
        if (!enteteVu) throw new InvalidOperationException("Le moteur doit émettre l'en-tête avant toute autre ligne.");
    }

    /// <summary>Déroule un journal jusqu'au bout sans rien en garder, et rend sa ligne de fin.</summary>
    public static Fin Derouler(IEnumerable<LigneEcrite> journal)
    {
        Fin? fin = null;
        foreach (LigneEcrite ligne in journal)
            if (ligne.Ligne is Fin f) fin = f;
        return fin ?? throw new InvalidOperationException("Journal sans ligne de fin.");
    }

    /// <summary>
    /// Déroule un journal en l'écrivant dans un fichier, et rend sa ligne de fin.
    /// Avec l'option « ne pas écrire les positions », les trames ne sont pas écrites ; l'empreinte est la même.
    /// </summary>
    public static Fin Enregistrer(IEnumerable<LigneEcrite> journal, Stream destination, OptionsDuMatch options)
    {
        using var ecrivain = new EcrivainDeFichierDeJournal(destination, options);
        Fin? fin = null;
        foreach (LigneEcrite ligne in journal)
        {
            ecrivain.Recevoir(ligne);
            if (ligne.Ligne is Fin f) fin = f;
        }
        return fin ?? throw new InvalidOperationException("Journal sans ligne de fin.");
    }
}

/// <summary>
/// Écrit les lignes dans un flux d'octets fourni par l'appelant : UTF-8 sans marque de début,
/// une ligne par objet, fin de ligne « saut de ligne » seul, sur tous les systèmes.
/// </summary>
public sealed class EcrivainDeFichierDeJournal : IDisposable
{
    private readonly StreamWriter _sortie;
    private readonly bool _ecrireLesPositions;

    public EcrivainDeFichierDeJournal(Stream destination, OptionsDuMatch options)
    {
        _sortie = new StreamWriter(destination, new UTF8Encoding(false), 1 << 16, leaveOpen: true) { NewLine = "\n" };
        _ecrireLesPositions = options.EcrireLesPositions;
    }

    public void Recevoir(LigneEcrite ligne)
    {
        if (ligne.Ligne is Trame && !_ecrireLesPositions) return;
        _sortie.Write(ligne.Texte);
        _sortie.Write('\n');
    }

    public void Dispose() => _sortie.Dispose();
}

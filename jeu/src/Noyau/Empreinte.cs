using System.Security.Cryptography;
using System.Text;

namespace Jeu.Noyau;

/// <summary>
/// L'empreinte : une courte suite de caractères qui change dès que le contenu change.
/// Calcul : SHA-256 (norme publique FIPS 180-4, fournie par .NET) sur le texte en UTF-8 ;
/// on garde les 6 premiers octets, écrits en trois groupes de quatre chiffres hexadécimaux.
/// Une seule forme, la même à l'écran, dans le journal et dans les références.
/// </summary>
public static class Empreinte
{
    /// <summary>La seule fonction qui donne sa forme à une empreinte.</summary>
    public static string FormeCourte(ReadOnlySpan<byte> condense)
    {
        const string chiffres = "0123456789abcdef";
        var sb = new StringBuilder(14);
        for (int i = 0; i < 6; i++)
        {
            if (i > 0 && i % 2 == 0) sb.Append('.');
            sb.Append(chiffres[condense[i] >> 4]);
            sb.Append(chiffres[condense[i] & 15]);
        }
        return sb.ToString();
    }

    public static string DeTexte(string texte)
    {
        using var calcul = new CalculDEmpreinte();
        calcul.AjouterTexte(texte);
        return calcul.Terminer();
    }

    /// <summary>Chaque ligne compte avec sa fin de ligne (un seul octet, le saut de ligne), quel que soit le système.</summary>
    public static string DeLignes(IEnumerable<string> lignes)
    {
        using var calcul = new CalculDEmpreinte();
        foreach (string ligne in lignes) calcul.AjouterLigne(ligne);
        return calcul.Terminer();
    }
}

/// <summary>Le même calcul, nourri morceau par morceau : un match complet ne tient pas à garder en mémoire.</summary>
public sealed class CalculDEmpreinte : IDisposable
{
    private static readonly byte[] SautDeLigne = { 0x0A };
    private readonly IncrementalHash _condenseur = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    private byte[] _tampon = new byte[4096];

    public void AjouterTexte(string texte)
    {
        int besoin = Encoding.UTF8.GetMaxByteCount(texte.Length);
        if (_tampon.Length < besoin) _tampon = new byte[besoin];
        int ecrits = Encoding.UTF8.GetBytes(texte, 0, texte.Length, _tampon, 0);
        _condenseur.AppendData(_tampon, 0, ecrits);
    }

    public void AjouterLigne(string ligne)
    {
        AjouterTexte(ligne);
        _condenseur.AppendData(SautDeLigne);
    }

    public string Terminer() => Empreinte.FormeCourte(_condenseur.GetHashAndReset());

    public void Dispose() => _condenseur.Dispose();
}

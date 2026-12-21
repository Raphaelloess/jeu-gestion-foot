using System.Text.RegularExpressions;
using Xunit;

namespace Jeu.Tests.Architecture;

/// <summary>
/// Ce test parcourt le code du Noyau, de Match.Contrat, de Match.Factice, de Mesures et du moteur à agents et échoue s'il y trouve
/// un nom interdit : tout ce qui peut donner un résultat différent d'une machine à l'autre, ou d'un
/// lancement à l'autre. Il lit le texte entier, commentaires compris : c'est voulu, c'est plus sûr.
/// </summary>
public class TestsDesInterdits
{
    private static readonly string[] ModulesSurveilles = { "Noyau", "Match.Contrat", "Match.Factice", "Mesures", "Match.Agents.Etat", "Match.Agents.Decision", "Match.Agents.Physique", "Match.Agents", "Progression" };

    private static readonly (string Motif, string Pourquoi)[] Interdits =
    {
        (@"\bMath\s*\.\s*(?!Sqrt\b)\w+", "seule la racine carrée du langage est admise ; le reste passe par les mathématiques du Noyau"),
        (@"\bMathF\b", "les mathématiques en simple précision sont interdites"),
        (@"\bFusedMultiplyAdd\b", "la multiplication-addition fusionnée change le dernier bit selon le processeur"),
        (@"\bfloat\b|\bSingle\b|\bHalf\b", "le type à virgule en simple précision est interdit"),
        (@"\bdecimal\b", "un seul type de nombre à virgule dans la simulation"),
        (@"System\.Numerics|\bVector\d*\b|\bVector<|System\.Runtime\.Intrinsics|\bSse\d*\b|\bAvx\d*\b|\bAdvSimd\b", "les vecteurs du processeur sont interdits"),
        (@"\bDateTime\w*\b|\bStopwatch\b|\bTimeProvider\b|\bEnvironment\s*\.\s*Tick\w*", "l'horloge est interdite"),
        (@"\bCultureInfo\b|\bCurrentCulture\b|\bRegionInfo\b|System\.Globalization", "la langue de la machine est interdite"),
        (@"\bParallel\b|\bTask\b|\bThread\w*\b|\basync\b|\bawait\b|\bAsParallel\b", "le parallélisme est interdit : un match se calcule sur un seul fil"),
        (@"(?<!Sorted)Dictionary<|\bHashSet<|\bHashtable\b|\bLookup<|\bGroupBy\b|\bToDictionary\b|\bToHashSet\b|\bDistinct\b", "l'ordre de parcours d'un dictionnaire ne doit jamais produire une sortie : utiliser une liste ou un dictionnaire trié"),
        (@"\bGetHashCode\b|\bHashCode\b", "l'empreinte de chaîne du langage change à chaque lancement"),
        (@"\bSystem\s*\.\s*Random\b|\bnew\s+Random\b|\bRandom\s*\.\s*Shared\b|\bGuid\b|\bRandomNumberGenerator\b", "le hasard du langage est interdit : tout passe par le hasard du Noyau"),
        (@"\bMath\s*\.\s*(Sin|Cos|Tan|Atan|Atan2|Pow|Exp|Log|Log10|Log2)\b", "fonction mathématique du langage interdite"),
    };

    private static readonly (string Motif, string Pourquoi)[] InterditsAuxMoteurs =
    {
        (@"\bFile\b|\bFileStream\b|\bStreamReader\b|\bStreamWriter\b|\bDirectory\b|\bPath\b", "un moteur ne lit ni n'écrit aucun fichier"),
        (@"\bConsole\b", "un moteur n'affiche rien"),
        (@"\bEnvironment\b", "rien d'extérieur n'entre dans un match"),
    };

    public static IEnumerable<object[]> Fichiers()
    {
        foreach (string module in ModulesSurveilles)
            foreach (string f in Directory.GetFiles(Depot.Chemin("src", module), "*.cs", SearchOption.AllDirectories)
                         .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                                     && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
                         .OrderBy(f => f, StringComparer.Ordinal))
                yield return new object[] { Path.GetRelativePath(Depot.Racine, f).Replace('\\', '/') };
    }

    [Theory(DisplayName = "Interdits : aucun nom interdit dans le Noyau, Match.Contrat, Match.Factice, Mesures et les modules du moteur à agents")]
    [MemberData(nameof(Fichiers))]
    public void AucunNomInterdit(string fichier)
    {
        string texte = File.ReadAllText(Path.Combine(Depot.Racine, fichier));
        foreach (var (motif, pourquoi) in Interdits)
        {
            System.Text.RegularExpressions.Match trouve = Regex.Match(texte, motif);
            Assert.False(trouve.Success, $"{fichier} contient « {trouve.Value} » : {pourquoi}.");
        }
        // Les moteurs (le factice et les quatre modules du moteur à agents, tâche 1.1) : ni fichier, ni écran, ni machine.
        if (fichier.StartsWith("src/Match.Factice/", StringComparison.Ordinal) || fichier.StartsWith("src/Match.Agents", StringComparison.Ordinal))
        {
            foreach (var (motif, pourquoi) in InterditsAuxMoteurs)
            {
                System.Text.RegularExpressions.Match trouve = Regex.Match(texte, motif);
                Assert.False(trouve.Success, $"{fichier} contient « {trouve.Value} » : {pourquoi}.");
            }
        }
    }

    [Fact(DisplayName = "Interdits : le test surveille bien des fichiers, dont le moteur factice")]
    public void LeTestVoitDesFichiers()
    {
        string[] fichiers = Fichiers().Select(f => (string)f[0]).ToArray();
        Assert.Contains("src/Noyau/Hasard.cs", fichiers);
        Assert.Contains("src/Noyau/Maths.cs", fichiers);
        Assert.Contains("src/Match.Contrat/EcritureDuJournal.cs", fichiers);
        Assert.Contains("src/Match.Factice/MoteurFactice.cs", fichiers);
        Assert.Contains("src/Mesures/MesuresDUnMatch.cs", fichiers);
        Assert.Contains("src/Match.Agents/MoteurAgents.cs", fichiers);
        Assert.Contains("src/Match.Agents.Etat/EtatDuMatch.cs", fichiers);
        Assert.Contains("src/Match.Agents.Decision/DecisionDesJoueurs.cs", fichiers);
        Assert.Contains("src/Match.Agents.Physique/PhysiqueDuPas.cs", fichiers);
    }

    [Theory(DisplayName = "Interdits : le test reconnaît bien les noms interdits")]
    [InlineData("double x = Math.Sin(a);")]
    [InlineData("var y = Math.Pow(a, 2);")]
    [InlineData("float z = 1;")]
    [InlineData("var d = new Dictionary<string, int>();")]
    [InlineData("var t = DateTime.Now;")]
    [InlineData("var r = new Random(42);")]
    [InlineData("int h = nom.GetHashCode();")]
    [InlineData("Parallel.For(0, 10, i => { });")]
    [InlineData("var c = CultureInfo.CurrentCulture;")]
    [InlineData("double m = Math.FusedMultiplyAdd(a, b, c);")]
    public void LeTestReconnaitLesInterdits(string ligne)
    {
        Assert.Contains(Interdits, i => Regex.IsMatch(ligne, i.Motif));
    }

    [Theory(DisplayName = "Interdits : le test laisse passer ce qui est permis")]
    [InlineData("return Math.Sqrt(x);")]
    [InlineData("var d = new SortedDictionary<string, double>(StringComparer.Ordinal);")]
    public void LeTestLaissePasserLePermis(string ligne)
    {
        Assert.DoesNotContain(Interdits, i => Regex.IsMatch(ligne, i.Motif));
    }
}

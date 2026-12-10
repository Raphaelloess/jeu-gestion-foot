using Jeu.Match.Contrat;
using Jeu.Mesures;

namespace Jeu.Tests.Mesures;

/// <summary>
/// Un petit journal écrit à la main, ligne par ligne, sans aucun moteur : trois trames, deux joueurs
/// contre un. Les distances tombent juste (triangles 3-4-5), pour que les mesures se vérifient de tête.
/// </summary>
public static class JournalALaMain
{
    public static string Entete(long graine = 5, string fournit = "continues") =>
        "{\"type\":\"entete\",\"format\":\"journal-de-match\",\"version_format\":1,\"moteur\":{\"nom\":\"ecrit_a_la_main\",\"version\":1},\"graine\":" + graine + "," +
        "\"pas_par_seconde\":10,\"terrain\":{\"longueur\":30,\"largeur\":20}," +
        "\"equipes\":{\"A\":{\"nom\":\"a\",\"joueurs\":[{\"numero\":4},{\"numero\":7}]},\"B\":{\"nom\":\"b\",\"joueurs\":[{\"numero\":1}]}}," +
        "\"fournit\":\"" + fournit + "\",\"reglages_tactiques_non_lus\":[],\"empreintes\":{\"reglages\":\"r\",\"equipes\":\"e\",\"tactiques\":\"t\",\"conditions\":\"c\"}}";

    public static readonly string[] Trames =
    {
        "{\"type\":\"trame\",\"pas\":0,\"ballon\":{\"position\":[0.00,0.00],\"hauteur\":0.00},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[0.00,0.00]},{\"numero\":7,\"position\":[10.00,0.00]}],\"B\":[{\"numero\":1,\"position\":[-5.00,-5.00]}]}}",
        // Les joueurs de A sont écrits dans l'autre ordre : le calcul doit les retrouver par leur numéro.
        "{\"type\":\"trame\",\"pas\":1,\"ballon\":{\"position\":[3.00,4.00],\"hauteur\":1.50},\"joueurs\":{\"A\":[{\"numero\":7,\"position\":[10.00,3.00]},{\"numero\":4,\"position\":[0.00,0.00]}],\"B\":[{\"numero\":1,\"position\":[-5.00,-5.00]}]}}",
        "{\"type\":\"trame\",\"pas\":2,\"ballon\":{\"position\":[3.00,4.00],\"hauteur\":0.50},\"joueurs\":{\"A\":[{\"numero\":4,\"position\":[6.00,8.00]},{\"numero\":7,\"position\":[10.00,3.00]}],\"B\":[{\"numero\":1,\"position\":[-2.00,-1.00]}]}}",
    };

    public static readonly string[] Evenements =
    {
        "{\"type\":\"evenement\",\"pas\":2,\"genre\":\"essai_rebond\",\"joueur\":null,\"equipe\":null,\"position\":[3.00,4.00],\"issue\":\"bord_de_largeur\"}",
        "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"essai_contact\",\"joueur\":4,\"equipe\":\"A\",\"position\":[3.00,4.00],\"issue\":\"devie\"}",
        "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"essai_contact\",\"joueur\":1,\"equipe\":\"B\",\"position\":[3.00,4.00],\"issue\":\"devie\"}",
        "{\"type\":\"evenement\",\"pas\":2,\"genre\":\"essai_contact\",\"joueur\":1,\"equipe\":\"B\",\"position\":[3.00,4.00],\"issue\":\"devie\"}",
        // Un événement à issue différée, écrit après les autres avec le pas de son début.
        "{\"type\":\"evenement\",\"pas\":0,\"genre\":\"essai_signal\",\"joueur\":7,\"equipe\":\"A\",\"position\":[10.00,0.00],\"issue\":\"court\",\"pas_fin\":2}",
    };

    public const string Anomalie =
        "{\"type\":\"evenement\",\"pas\":1,\"genre\":\"anomalie_technique\",\"joueur\":null,\"equipe\":null,\"position\":null,\"issue\":\"ballon_hors_du_terrain\"}";

    public static string Fin(int evenements, int trames = 3) =>
        "{\"type\":\"fin\",\"pas\":2,\"trames\":" + trames + ",\"evenements\":" + evenements + ",\"empreinte\":\"aaaa.bbbb.cccc\"}";

    /// <summary>Le journal complet. « enPlus » s'ajoute aux cinq événements (une anomalie, par exemple).</summary>
    public static string Texte(long graine = 5, params string[] enPlus) =>
        string.Join("\n", new[] { Entete(graine) }.Concat(Trames).Concat(Evenements).Concat(enPlus).Append(Fin(Evenements.Length + enPlus.Length))) + "\n";

    public static MesuresDUnMatch Mesurer(string texte) =>
        CalculDesMesures.Mesurer(LectureDuJournal.Lire(new StringReader(texte)));
}

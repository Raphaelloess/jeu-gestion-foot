using Jeu.Commande;
using Jeu.Donnees;
using Jeu.Progression;
using Xunit;
using static Jeu.Tests.Progression.Outils;

namespace Jeu.Tests.Progression;

/// <summary>L'écriture de l'état du joueur, la lecture stricte des réglages, et la commande « ./simu progression ».</summary>
public class TestsDeLEcritureEtDeLaCommande
{
    [Fact(DisplayName = "Écriture : chaque champ du contrat traverse l'écriture et la relecture (écrire, relire, réécrire, comparer)")]
    public void EcrireRelireReecrire()
    {
        ReglagesDeProgression r = Fichier;
        ReleveDeSimulation s = SimulationDEssai.Simuler(Avec(ConstatsDeProgression.BlocsDeLaSimulationComplete), Essai, 40, 2, 7);
        var joueurs = s.Final.ToList();
        Joueur special = Joueur(19, 33.123456789012345, 77.7);
        special.AxeIndividuel = "zone_4"; special.Aisance[3] = 12.25; special.Forme = -3.5; special.Minutes52s = 1234; special.Minutes28j = 270;
        special.Blessure = new Blessure { Type = "croise", D = 201, E = 187.5, JoursRestants = 20, FRetour = 0.9 };
        special.Historique.Add(new AntecedentDeBlessure("mollet", 400, false));
        special.Historique.Add(new AntecedentDeBlessure("croise", 777, true));
        special.Gardien = true; special.Maturite = -2; special.PiedFaible = 61.5;
        joueurs.Add(special);
        Assert.Contains(joueurs, j => j.Historique.Count > 0);
        foreach (Joueur j in joueurs)
        {
            string un = EcritureDuJoueur.EnJson(j);
            Joueur relu = EcritureDuJoueur.DepuisJson(un, r);
            string deux = EcritureDuJoueur.EnJson(relu);
            Assert.Equal(un, deux);
            for (int a = 0; a < Attributs.Nombre; a++)
                Assert.Equal(BitConverter.DoubleToInt64Bits(j.Valeurs[a]), BitConverter.DoubleToInt64Bits(relu.Valeurs[a]));
            Assert.Equal(j.Fatigue, relu.Fatigue);
            Assert.Equal(j.FatigueFond, relu.FatigueFond);
            Assert.Equal(j.Forme, relu.Forme);
            Assert.Equal(j.Historique, relu.Historique);
        }
        foreach (string champ in new[] { "\"age\"", "\"plafond\"", "\"vitesse_progression\"", "\"alea_annuel\"", "\"fragilite\"", "\"maturite\"", "\"professionnalisme\"",
                     "\"fatigue\"", "\"fatigue_fond\"", "\"forme\"", "\"minutes_52s\"", "\"minutes_28j\"", "\"axe_individuel\"", "\"aisance\"", "\"blessure\"",
                     "\"historique_blessures\"", "\"f_retour\"", "\"date_retour\"", "\"grave\"", "\"jours_restants\"", "\"pied_faible\"" })
            Assert.Contains(champ, EcritureDuJoueur.EnJson(special));
        Assert.Throws<ErreurDeDonnees>(() => EcritureDuJoueur.DepuisJson(EcritureDuJoueur.EnJson(special).Replace("\"forme\"", "\"moral\""), r));
    }

    [Fact(DisplayName = "Réglages : lecture stricte, une clé inconnue, manquante ou mal écrite arrête tout avec un message qui la nomme")]
    public void LectureStricte()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "reglages", "progression.json");
        string texte = File.ReadAllText(chemin);
        File.WriteAllText(chemin, texte.Replace("\"forme.borne\"", "\"forme.bornee\""));
        ErreurDeDonnees e = Assert.Throws<ErreurDeDonnees>(() => ReglagesDeProgression.Lire(racine));
        Assert.Contains("forme.borne", e.Message);
        File.WriteAllText(chemin, texte.Replace("\"p_forme\": false", "\"p_forme\": 0"));
        Assert.Contains("p_forme", Assert.Throws<ErreurDeDonnees>(() => ReglagesDeProgression.Lire(racine)).Message);
        File.WriteAllText(chemin, texte.Replace("\"part\": 16.0", "\"part\": 17.0"));
        Assert.Contains("100", Assert.Throws<ErreurDeDonnees>(() => ReglagesDeProgression.Lire(racine)).Message);
        File.WriteAllText(chemin, texte);
        Assert.Equal(152, File.ReadAllText(chemin).Split("\"mecanisme\"").Length - 1);
        ReglagesDeProgression.Lire(racine);
    }

    private static (int Code, string Sortie, string Erreurs) Lancer(params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, Depot.Racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Commande progression : constats des huit sections et empreinte, la même deux fois de suite")]
    public void Commande()
    {
        var a = Lancer("progression", "--joueurs", "30", "--saisons", "3", "--graine", "5");
        Assert.Equal(0, a.Code);
        foreach (string morceau in new[] { "1. Courbes moyennes par âge", "2. Les mêmes courbes", "3. Fatigue et entraînement", "4. Tardifs", "5. Blessures",
                     "pour 1 000 h de match", "6. Diagnostic du soigneur", "7. Retour anticipé", "8. Tout éteint", "Empreinte : " })
            Assert.Contains(morceau, a.Sortie);
        Assert.Equal(a.Sortie, Lancer("progression", "--joueurs", "30", "--saisons", "3", "--graine", "5").Sortie);
        Assert.Contains("./simu progression", Lancer("aide").Sortie);
    }

    [Fact(DisplayName = "Commande progression : une option fausse donne une erreur en français avec un exemple qui marche")]
    public void CommandeErreur()
    {
        var r = Lancer("progression", "--saisons", "zero");
        Assert.Equal(Application.CodeErreur, r.Code);
        Assert.Contains("Exemple : ./simu progression --saisons 20", r.Erreurs);
        r = Lancer("progression", "--joueurs", "0");
        Assert.Contains("Exemple : ./simu progression --joueurs 1000", r.Erreurs);
        r = Lancer("progression", "--graine", "-3");
        Assert.Contains("Exemple : ./simu progression --graine 42", r.Erreurs);
    }
}

using System.Globalization;
using Jeu.Donnees;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « banc » (tâche 2.2g, spécification sous R59, « Le banc d'essai : la même passe jouée 1 000 fois ») :
/// joue les cinq situations S44 à S48 sur les graines 1 à 1 000 et écrit un tableau, une ligne par situation. La même
/// passe sans erreur, tous attributs à 50 ; une seule cause de contrôle raté change d'une situation à l'autre.
/// Ce qu'on y lit : la référence a le moins de ratés, chacune des quatre autres en a au moins autant, et la cause
/// affichée est celle du titre. Aucun nombre n'est une cible : ce sont des repères de lecture.
/// Rien n'est écrit sur le disque : les matchs sont joués en mémoire, par le même moteur que « situation ».
/// </summary>
public sealed class CommandeBanc : ICommande
{
    public const string BancDuControle = "controle";
    private const string OptionGraines = "--graines";
    public const int GrainesParDefaut = 1000;

    /// <summary>Le nombre de pas pendant lesquels on suit le ballon après un raté : le délai avant que le fautif puisse retenter, plus un.</summary>
    public const int PasSuivisApresUnRate = 6;

    /// <summary>Les cinq situations du banc, dans l'ordre de la spécification : le fichier, le nom, la cause qui change.</summary>
    public static readonly IReadOnlyList<(string Situation, string Nom, string Cause)> Situations = new[]
    {
        ("s44", "banc-reference", "aucune"),
        ("s45", "banc-rapide", "vitesse"),
        ("s46", "banc-haut", "hauteur"),
        ("s47", "banc-presse", "pression"),
        ("s48", "banc-surpris", "surprise"),
    };

    public string Nom => "banc";
    public string Exemple => "./simu banc controle";
    public string Resume => "Joue 1 000 fois la même passe dans cinq situations et compte les contrôles ratés, cause par cause.";

    /// <summary>Ce que le banc retient d'une situation jouée sur toutes ses graines.</summary>
    public sealed record Ligne(string Situation, string Nom, string CauseDuTitre, int Graines, int Controles, int Rates,
        string CauseDesRates, double VitesseMoyenne, double? DistanceMoyenneApresUnRate, int BallonsRepartisEnArriere, int ReprisParLeFautif);

    public int Executer(Contexte contexte, string[] arguments)
    {
        string exemple = Exemple;
        string? banc = arguments.Length > 0 && !arguments[0].StartsWith("--", StringComparison.Ordinal) ? arguments[0] : null;
        if (banc == null)
            throw new ErreurDeCommande($"Il manque le nom du banc d'essai. Un seul existe : « {BancDuControle} ».\nExemple : {exemple}");
        if (banc != BancDuControle)
            throw new ErreurDeCommande($"Banc d'essai inconnu : « {banc} ». Un seul existe : « {BancDuControle} ».\nExemple : {exemple}");
        Arguments lus = Arguments.Lire(Nom, arguments.Skip(1).ToArray(), new[] { OptionGraines }, Array.Empty<string>());
        int graines = GrainesParDefaut;
        if (lus.Valeur(OptionGraines) is string texte
            && (!int.TryParse(texte, NumberStyles.None, CultureInfo.InvariantCulture, out graines) || graines < 1 || graines > 100000))
            throw new ErreurDeCommande($"L'option {OptionGraines} attend un nombre entier de 1 à 100000 ; reçu « {texte} ».\nExemple : ./simu banc controle {OptionGraines} 200");

        TextWriter sortie = contexte.Sortie;
        sortie.WriteLine($"Banc d'essai du contrôle (R59) : la même passe, sans erreur, jouée sur les graines 1 à {graines} dans cinq situations.");
        sortie.WriteLine("Une seule cause de raté change d'une situation à l'autre. Les nombres sont des repères de lecture, pas des cibles.");
        sortie.WriteLine();
        sortie.Flush();
        var donnees = new DonneesDuJeu(contexte.Racine);
        var lignes = new List<Ligne>();
        foreach ((string situation, string nom, string cause) in Situations)
            lignes.Add(Mesurer(donnees, situation, nom, cause, graines));
        Ecrire(sortie, lignes);
        return Application.CodeReussite;
    }

    /// <summary>Joue une situation du banc sur les graines 1 à « graines » et compte son premier contrôle.</summary>
    public static Ligne Mesurer(DonneesDuJeu donnees, string situation, string nom, string cause, int graines)
    {
        SituationLue lue = donnees.LireSituation(situation);
        IMoteurDeMatch moteur = Moteurs.Trouver(lue.Moteur, $"écrit dans la situation {situation}", "./simu banc controle");
        int controles = 0, rates = 0, enArriere = 0, suivis = 0, reprisParLeFautif = 0;
        double sommeDesVitesses = 0.0, sommeDesDistances = 0.0;
        var causes = new List<(string Cause, int Nombre)>();
        for (long graine = 1; graine <= graines; graine++)
        {
            EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, lue, graine);
            var trames = new List<Trame>();
            Evenement? premier = null, suivant = null;
            foreach (LigneEcrite ecrite in JournalDuMatch.Jouer(moteur, entree))
            {
                if (ecrite.Ligne is Trame t) trames.Add(t);
                else if (ecrite.Ligne is Evenement { Genre: "controle" } e)
                {
                    if (premier == null) premier = e;
                    else suivant ??= e;
                }
            }
            if (premier == null) continue;
            controles++;
            sommeDesVitesses += premier.ChampPropre("vitesse")!.EnReel();
            if (premier.Issue != "rate") continue;
            rates++;
            string laCause = premier.ChampPropre("cause")!.EnTexte();
            int rang = causes.FindIndex(c => c.Cause == laCause);
            if (rang < 0) causes.Add((laCause, 1));
            else causes[rang] = (laCause, causes[rang].Nombre + 1);

            // Le ballon raté : sa course pendant les six pas suivants, et son sens par rapport à son arrivée.
            int k = (int)premier.Pas;
            if (k < 1 || k + 1 >= trames.Count) continue;
            (double avantX, double avantY) = Ecart(trames[k - 1], trames[k]);
            (double apresX, double apresY) = Ecart(trames[k], trames[k + 1]);
            if (avantX * apresX + avantY * apresY < 0.0) enArriere++;
            if (k + PasSuivisApresUnRate >= trames.Count) continue;
            // Si un joueur reprend le ballon avant la fin des six pas, on s'arrête au pas d'avant : au pas de la reprise,
            // le ballon saute dans ses pieds, ce n'est plus sa course.
            int fin = k + PasSuivisApresUnRate;
            if (suivant != null && suivant.Pas <= fin)
            {
                fin = (int)suivant.Pas - 1;
                if (suivant.Issue == "reussi" && suivant.Joueur == premier.Joueur && suivant.Equipe == premier.Equipe) reprisParLeFautif++;
            }
            double chemin = 0.0;
            for (int p = k; p < fin; p++)
            {
                (double dx, double dy) = Ecart(trames[p], trames[p + 1]);
                chemin += Maths.Racine(dx * dx + dy * dy);
            }
            sommeDesDistances += chemin;
            suivis++;
        }
        // La cause la plus fréquente des ratés ; à égalité, la première rencontrée.
        string frequente = "—";
        int max = 0;
        foreach ((string c, int nombre) in causes)
            if (nombre > max) { max = nombre; frequente = c; }
        return new Ligne(situation, nom, cause, graines, controles, rates, frequente,
            controles > 0 ? sommeDesVitesses / controles : 0.0, suivis > 0 ? sommeDesDistances / suivis : null, enArriere, reprisParLeFautif);
    }

    /// <summary>Le déplacement du ballon d'une trame à la suivante, en mètres.</summary>
    private static (double X, double Y) Ecart(Trame de, Trame a) =>
        ((a.Ballon.Position.X - de.Ballon.Position.X) / 100.0, (a.Ballon.Position.Y - de.Ballon.Position.Y) / 100.0);

    public static void Ecrire(TextWriter sortie, IReadOnlyList<Ligne> lignes)
    {
        // La virgule française, écrite à la main : rien ne dépend de la langue de la machine.
        static string Nombre(double x, string forme) => x.ToString(forme, CultureInfo.InvariantCulture).Replace('.', ',');
        sortie.WriteLine($"{"Situation",-21}{"Cause du titre",-16}{"Contrôles",10}{"Ratés",8}{"Pour mille",12}  {"Cause des ratés",-17}{"Vitesse au contact",20}{"Ballon raté, 6 pas",20}{"Repris par le fautif",22}");
        foreach (Ligne l in lignes)
        {
            string pourMille = l.Controles > 0 ? Nombre(1000.0 * l.Rates / l.Controles, "0.0") : "—";
            string distance = l.DistanceMoyenneApresUnRate is double d ? Nombre(d, "0.00") + " m" : "aucun raté";
            sortie.WriteLine($"{l.Situation.ToUpperInvariant() + " " + l.Nom,-21}{l.CauseDuTitre,-16}{l.Controles,10}{l.Rates,8}{pourMille,12}  {l.CauseDesRates,-17}{Nombre(l.VitesseMoyenne, "0.00") + " m/s",20}{distance,20}{l.ReprisParLeFautif,22}");
        }
        sortie.WriteLine();
        Ligne reference = lignes[0];
        bool sens = lignes.Skip(1).All(l => l.Rates >= reference.Rates);
        bool causes = lignes.Skip(1).All(l => l.Rates == 0 || l.CauseDesRates == l.CauseDuTitre);
        int enArriere = lignes.Sum(l => l.BallonsRepartisEnArriere);
        sortie.WriteLine(sens
            ? $"SENS : conforme. La référence ({reference.Situation.ToUpperInvariant()}) a le moins de ratés ({reference.Rates}) ; chacune des quatre autres en a au moins autant."
            : $"SENS : ÉCART. Une situation a moins de ratés que la référence ({reference.Rates}). Copie ce tableau et donne-le au CEO.");
        sortie.WriteLine(causes
            ? "CAUSES : conforme. Dans chaque situation, la cause la plus fréquente des ratés est celle du titre."
            : "CAUSES : ÉCART. Une situation rate pour une autre cause que celle de son titre. Copie ce tableau et donne-le au CEO.");
        sortie.WriteLine(enArriere == 0
            ? "BALLON RATÉ : conforme. Aucun ballon raté n'est reparti en arrière : il continue devant le joueur, ralenti et dévié."
            : $"BALLON RATÉ : ÉCART. {enArriere} ballon(s) raté(s) reparti(s) en arrière. Copie ce tableau et donne-le au CEO.");
        sortie.WriteLine("« Ballon raté, 6 pas » : le chemin moyen du ballon dans les six dixièmes de seconde qui suivent un raté (ou jusqu'à sa reprise).");
        sortie.WriteLine("« Repris par le fautif » : les ratés où le joueur qui a raté reprend lui-même le ballon dès le sixième pas (un contrôle lourd rattrapé).");
        sortie.WriteLine("Pour voir un raté : ./simu situation s23 --graine 1 (contrôle raté imposé au pas 4, le ballon file devant le 10).");
    }
}

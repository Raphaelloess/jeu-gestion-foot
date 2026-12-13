using System.Globalization;
using System.Text;
using Jeu.Mesures;

namespace Jeu.Lot;

/// <summary>
/// Le texte du tableau du lot et le détail par match. Rien ici ne dépend de l'heure ni de la
/// machine : deux lots identiques donnent deux textes identiques, au caractère près.
/// </summary>
public static class RenduDuLot
{
    public const string ControleCorrect = "CORRECT";
    public const string ControleDefaut = "DÉFAUT";

    /// <summary>Le tableau : une ligne de titres, puis une ligne par test, qui finit par le verdict en toutes lettres.</summary>
    public static IReadOnlyList<string> Tableau(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        var rangees = new List<string[]> { new[] { "Test", "Grandeur", "Mesuré", "Attendu", "Verdict" } };
        foreach (LigneDeVerdict v in verdicts)
            rangees.Add(new[]
            {
                v.Seuil.Test,
                v.Seuil.Grandeur,
                v.TexteDeLaMesure,
                v.TexteDeLAttendu,
                v.TexteDuVerdict,
            });

        var largeurs = new int[5];
        foreach (string[] r in rangees)
            for (int c = 0; c < 5; c++)
                if (r[c].Length > largeurs[c]) largeurs[c] = r[c].Length;

        var lignes = new List<string>();
        foreach (string[] r in rangees)
        {
            var sb = new StringBuilder();
            for (int c = 0; c < 4; c++) sb.Append(r[c].PadRight(largeurs[c] + 3));
            sb.Append(r[4]);
            lignes.Add(sb.ToString());
        }
        return lignes;
    }

    /// <summary>« 2 verts sur 3. 1 rouge. » Un test non mesuré n'est jamais compté comme vert.</summary>
    public static string Compte(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        // Un test dont l'étape n'est pas atteinte s'affiche mais ne compte ici ni en vert, ni en rouge, ni en non mesuré.
        IReadOnlyList<LigneDeVerdict> comptes = verdicts.Where(v => v.CompteDansLeTotal).ToArray();
        int horsCompte = verdicts.Count - comptes.Count;
        int verts = comptes.Count(v => v.Verdict == Verdict.Vert);
        int rouges = comptes.Count(v => v.Verdict == Verdict.Rouge);
        int nonMesures = comptes.Count(v => v.Verdict == Verdict.NonMesure);
        var sb = new StringBuilder();
        sb.Append(verts).Append(verts > 1 ? " verts sur " : " vert sur ").Append(comptes.Count).Append('.');
        if (rouges > 0) sb.Append(' ').Append(rouges).Append(rouges > 1 ? " rouges." : " rouge.");
        if (nonMesures > 0) sb.Append(' ').Append(nonMesures).Append(nonMesures > 1 ? " non mesurés." : " non mesuré.");
        if (horsCompte > 0)
            sb.Append(" Affichés mais hors compte (leur étape n'est pas atteinte) : ").Append(horsCompte).Append(horsCompte > 1 ? " lignes." : " ligne.");
        return sb.ToString();
    }

    /// <summary>La ligne du contrôle du code. Elle ne compte pas dans « N verts sur M ».</summary>
    public static string Controle(long anomalies) =>
        $"Contrôle du code (hors compte) : anomalies techniques {anomalies}, attendu 0. " +
        (anomalies == 0
            ? ControleCorrect
            : ControleDefaut + " : c'est un défaut du code, le tableau n'est pas à lire. Copie tout cet affichage et donne-le au CEO.");

    /// <summary>
    /// Le critère « porteur bloqué » (spécification, sous R45, 2026-12-12), sur tous les matchs de tous les scénarios :
    /// une ligne de contrôle (hors compte, comme les anomalies), la plus longue possession du lot, puis les graines
    /// concernées, avec pour chacune son scénario, son nombre de porteurs bloqués et sa plus longue possession.
    /// Le détail de chaque match est dans le tableur (colonnes porteurs_bloques et plus_longue_possession_pas).
    /// </summary>
    public static IReadOnlyList<string> PorteursBloques(ResultatDuLot lot)
    {
        var concernes = new List<(string Scenario, MesuresDUnMatch Match)>();
        long matchs = 0;
        (string Scenario, long Graine, long Pas)? plusLongue = null;
        foreach (MesuresDUnScenario s in lot.Scenarios)
            foreach (MesuresDUnMatch m in s.Matchs)
            {
                matchs++;
                if (m.Valeur(Catalogue.PorteursBloques) > 0) concernes.Add((s.Scenario, m));
                long pas = m.Valeur(Catalogue.PlusLonguePossessionPas);
                if (plusLongue == null || pas > plusLongue.Value.Pas) plusLongue = (s.Scenario, m.Graine, pas);
            }
        // Les milliers séparés par une espace, comme dans le reste des affichages, sans dépendre de la langue de la machine.
        static string N(long n)
        {
            string chiffres = n.ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder();
            for (int i = 0; i < chiffres.Length; i++)
            {
                if (i > 0 && (chiffres.Length - i) % 3 == 0) sb.Append(' ');
                sb.Append(chiffres[i]);
            }
            return sb.ToString();
        }
        var lignes = new List<string>
        {
            $"Contrôle du code (hors compte) : matchs avec un porteur bloqué (possession de plus de {CalculDesMesures.PorteurBloquePas} pas) " +
            $"{concernes.Count} sur {matchs}, attendu 0. {(concernes.Count == 0 ? ControleCorrect : ControleDefaut)}",
        };
        if (plusLongue is { } p)
            lignes.Add($"  Plus longue possession du lot : {N(p.Pas)} pas (graine {p.Graine}, scénario {p.Scenario}).");
        lignes.Add(concernes.Count == 0
            ? "  Graines concernées : aucune."
            : "  Graines concernées : " + string.Join(" ; ", concernes.Select(c =>
                $"{c.Match.Graine} ({c.Scenario}, {c.Match.Valeur(Catalogue.PorteursBloques)} porteur(s) bloqué(s), plus longue possession {N(c.Match.Valeur(Catalogue.PlusLonguePossessionPas))} pas)")) + ".");
        return lignes;
    }

    /// <summary>
    /// Le détail par paquet de chaque test de sens, pour un tableur : une ligne par test et par paquet de graines.
    /// Les nombres sont écrits avec un point, à six décimales, quelle que soit la langue de l'ordinateur.
    /// </summary>
    public static string DetailDesPaquets(IReadOnlyList<LigneDeVerdict> verdicts)
    {
        string Nombre(double? v) => v == null ? "" : v.Value.ToString("F6", CultureInfo.InvariantCulture);
        var sb = new StringBuilder();
        sb.Append("test;grandeur;paquet;premiere_graine;derniere_graine;premier_scenario;second_scenario;valeur_premier;valeur_second;ecart;dans_le_sens\n");
        foreach (LigneDeVerdict v in verdicts.Where(v => v.Seuil.EstUnTestDeSens))
            foreach (DetailDePaquet d in v.Paquets)
                sb.Append(v.Seuil.Test).Append(';').Append(v.Seuil.Grandeur).Append(';').Append(d.Numero).Append(';')
                  .Append(d.PremiereGraine).Append(';').Append(d.DerniereGraine).Append(';')
                  .Append(v.Seuil.Scenario).Append(';').Append(v.Seuil.ScenarioSecond).Append(';')
                  .Append(Nombre(d.Premier)).Append(';').Append(Nombre(d.Second)).Append(';').Append(Nombre(d.Ecart)).Append(';')
                  .Append(d.DansLeSens == null ? "incalculable" : d.DansLeSens == true ? "oui" : "non").Append('\n');
        return sb.ToString();
    }

    /// <summary>
    /// Le détail par match de plusieurs scénarios dans un seul fichier : une colonne « scenario » en tête, puis les colonnes
    /// du détail d'un scénario. Les lignes suivent l'ordre des scénarios, puis celui des graines.
    /// </summary>
    public static string DetailParMatchDeTousLesScenarios(IReadOnlyList<MesuresDUnScenario> scenarios)
    {
        var sb = new StringBuilder();
        bool premiereLigne = true;
        foreach (MesuresDUnScenario s in scenarios)
        {
            string[] lignes = DetailParMatch(s).TrimEnd('\n').Split('\n');
            for (int i = premiereLigne ? 0 : 1; i < lignes.Length; i++)
                sb.Append(i == 0 ? "scenario" : s.Scenario).Append(';').Append(lignes[i]).Append('\n');
            premiereLigne = false;
        }
        return sb.ToString();
    }

    /// <summary>
    /// Le détail par match, pour un tableur : la graine, l'empreinte, puis chaque quantité élémentaire.
    /// Séparateur : le point-virgule. Que des nombres entiers : aucune question de point ou de virgule.
    /// </summary>
    public static string DetailParMatch(MesuresDUnScenario scenario)
    {
        var sb = new StringBuilder();
        sb.Append("graine;empreinte");
        foreach (Quantite q in Catalogue.Quantites) sb.Append(';').Append(q.Nom);
        sb.Append('\n');
        foreach (MesuresDUnMatch m in scenario.Matchs)
        {
            sb.Append(m.Graine).Append(';').Append(m.Empreinte);
            foreach (long valeur in m.Quantites) sb.Append(';').Append(valeur);
            sb.Append('\n');
        }
        return sb.ToString();
    }

    /// <summary>
    /// Les compteurs de la tâche 2.2, étape 3 (spécification, sous R57 « Au plus k adversaires » et sous R58 « Contact d'un
    /// joueur surpris »), sur tous les matchs de tous les scénarios. Des constats, jamais des cibles : les repères réels
    /// (recherche/tactique/02-comportements-defensifs.md) sont rappelés à côté, sans verdict.
    /// </summary>
    public static IReadOnlyList<string> JoueursAuBallon(ResultatDuLot lot)
    {
        long matchs = 0;
        var t = new long[Catalogue.Quantites.Count];
        long maxEnvoyes = 0, maxSimultanes = 0;
        foreach (MesuresDUnScenario s in lot.Scenarios)
            foreach (MesuresDUnMatch m in s.Matchs)
            {
                matchs++;
                for (int i = 0; i < t.Length; i++) t[i] += m.Quantites[i];
                maxEnvoyes = Math.Max(maxEnvoyes, m.Valeur(Catalogue.BallonEnvoyesMax));
                maxSimultanes = Math.Max(maxSimultanes, m.Valeur(Catalogue.BallonSimultanesMax));
            }
        long V(string q) => t[Catalogue.Rang(q)];
        static string F(double x, int d = 2) => x.ToString("F" + d, CultureInfo.InvariantCulture).Replace('.', ',');
        string P(long n, long sur) => sur == 0 ? "—" : F(100.0 * n / sur, 1) + " %";
        string Taux(long tirs, long passes) => passes == 0 ? $"{tirs} tirs / 0 passe" : $"{F(100.0 * tirs / passes, 1)} ({tirs} tirs / {passes} passes)";
        string[] cases = { "0", "1", "2", "3-4", "5 et plus" };
        long sol = V(Catalogue.BallonPassesSol), lobees = V(Catalogue.BallonPassesLobees);
        double parMatch(long n) => matchs == 0 ? 0.0 : n / (double)matchs;
        var lignes = new List<string>
        {
            $"Compteurs des joueurs au ballon et des passes coupées (sous R57 et R58), sur {matchs} matchs (des constats, pas des cibles) :",
            $"  tirs par match : {F(parMatch(V(Catalogue.Tirs)))} ; buts par match : {F(parMatch(V(Catalogue.Buts)))}",
            $"  1. Adversaires envoyés au ballon (motif interception) par passe au sol ({sol} passes) : moyenne {F(sol == 0 ? 0.0 : V(Catalogue.BallonEnvoyesSomme) / (double)sol)}, maximum {maxEnvoyes}",
            "     distincts sur la passe : " + string.Join(" ; ", Enumerable.Range(0, 5).Select(c => $"{cases[c]} : {V(Catalogue.BallonEnvoyes[c])} ({P(V(Catalogue.BallonEnvoyes[c]), sol)})")),
            $"     au même pas (le plus grand nombre sur la passe ; repère réel : un seul défenseur part au ballon), maximum {maxSimultanes} : " +
                string.Join(" ; ", Enumerable.Range(0, 5).Select(c => $"{cases[c]} : {V(Catalogue.BallonSimultanes[c])} ({P(V(Catalogue.BallonSimultanes[c]), sol)})")),
            "  2. Tirs dans les 10 s pour 100 passes au sol reçues, selon les adversaires envoyés (dès 1 : coupe ratée) :",
            "     " + string.Join(" ; ", Enumerable.Range(0, 5).Select(c => $"{cases[c]} : {Taux(V(Catalogue.BallonTirs10s[c]), V(Catalogue.BallonRecuesSol[c]))}")),
            $"     toutes les coupes ratées (1 et plus) : {Taux(Enumerable.Range(1, 4).Sum(c => V(Catalogue.BallonTirs10s[c])), Enumerable.Range(1, 4).Sum(c => V(Catalogue.BallonRecuesSol[c])))}",
            "  3. Passes touchées au départ (premier contact dans les 0,4 s) :",
        };
        foreach (bool auSol in new[] { true, false })
        {
            long n = auSol ? sol : lobees;
            long a = V(Catalogue.BallonDepart(auSol, "adversaire")), p = V(Catalogue.BallonDepart(auSol, "partenaire")), v = V(Catalogue.BallonDepart(auSol, "vise"));
            lignes.Add($"     {(auSol ? "au sol " : "lobées ")} ({n} passes) : par un adversaire {a} ({P(a, n)}) ; par un partenaire non visé {p} ({P(p, n)}) ; par le visé {v} ({P(v, n)})");
        }
        long adv = V(Catalogue.BallonDepart(true, "adversaire")) + V(Catalogue.BallonDepart(false, "adversaire"));
        lignes.Add($"     toutes : par un adversaire {adv} sur {sol + lobees} ({P(adv, sol + lobees)} ; repère réel : environ 3 % touchées par un adversaire en 0,4 s)");
        string[] distances = { "moins de 0,5 m", "0,5 à 1 m", "1 à 2 m", "2 m et plus" };
        string[] angles = { "0-45°", "45-90°", "90-135°", "135-180°" };
        lignes.Add("     par un adversaire, distance au passeur : " + string.Join(" ; ", Enumerable.Range(0, 4).Select(i => $"{distances[i]} : {V(Catalogue.BallonDepartAdversaireDistance[i])}"))
            + $" ; inconnue : {V(Catalogue.BallonDepartAdversairePositionInconnue)}");
        lignes.Add("     par un adversaire, angle à l'axe de la passe (0 = devant) : " + string.Join(" ; ", Enumerable.Range(0, 4).Select(i => $"{angles[i]} : {V(Catalogue.BallonDepartAdversaireAngle[i])}")));
        lignes.Add("     dont adversaire à moins d'1 m du passeur : " + string.Join(" ; ", Enumerable.Range(0, 4).Select(i => $"{angles[i]} : {V(Catalogue.BallonDepartAdversaireColleAngle[i])}")));
        return lignes;
    }

    /// <summary>
    /// Les mesures P12 (décision du board du 2026-12-13) sur un ou plusieurs matchs : défenseurs dans le triangle tireur-poteaux,
    /// tirs contrés, tirs hors de la surface. Des signaux à lire, sans seuil ni verdict (repères : recherche/tactique/04-proteger-l-axe.md).
    /// Le même texte sert à « ./simu match » (un match) et à « ./simu lot » (tous les matchs).
    /// </summary>
    public static IReadOnlyList<string> DefenseDesTirs(IEnumerable<MesuresDUnMatch> matchs)
    {
        var t = new long[Catalogue.Quantites.Count];
        int n = 0, sansEntete = 0;
        foreach (MesuresDUnMatch m in matchs)
        {
            n++;
            if (!m.EnteteComplet) sansEntete++;
            for (int i = 0; i < t.Length; i++) t[i] += m.Quantites[i];
        }
        long V(string q) => t[Catalogue.Rang(q)];
        static string F(double x, int d = 1) => x.ToString("F" + d, CultureInfo.InvariantCulture).Replace('.', ',');
        string P(long k, long sur) => sur == 0 ? "—" : F(100.0 * k / sur) + " %";
        long tirs = V(Catalogue.Tirs), mesures = V(Catalogue.TirsMesuresDuTriangle);
        var lignes = new List<string>
        {
            $"Défense des tirs, sur {n} {(n > 1 ? "matchs" : "match")} ({tirs} tirs) : des signaux à lire, pas des seuils.",
        };
        if (tirs == 0)
        {
            lignes.Add("  Aucun tir : rien à mesurer.");
            return lignes;
        }
        if (mesures == 0)
            lignes.Add("  Défenseurs dans le triangle tireur-poteaux : non mesurable (le journal n'a pas les positions, ou pas le sens d'attaque).");
        else
        {
            string[] noms = { "0", "1", "2", "3 et plus" };
            lignes.Add($"  Défenseurs de champ dans le triangle tireur-poteaux (état du pas d'avant le tir), sur {mesures} tirs : " +
                string.Join(" ; ", Enumerable.Range(0, 4).Select(i => $"{noms[i]} : {V(Catalogue.TirsTriangle[i])}")));
            lignes.Add($"  Tirs ouverts (aucun défenseur de champ dans le triangle) : {V(Catalogue.TirsTriangle[0])} sur {mesures} ({P(V(Catalogue.TirsTriangle[0]), mesures)}) ; " +
                $"moyenne {F(V(Catalogue.TirsTriangleSomme) / (double)mesures, 2)} défenseur par tir");
        }
        lignes.Add($"  Tirs contrés : {V(Catalogue.TirsContres)} sur {tirs} ({P(V(Catalogue.TirsContres), tirs)})");
        lignes.Add(sansEntete > 0
            ? "  Tirs pris hors de la surface : non mesurable (un journal n'a pas le sens d'attaque)."
            : $"  Tirs pris hors de la surface : {V(Catalogue.TirsHorsSurface)} sur {tirs} ({P(V(Catalogue.TirsHorsSurface), tirs)})");
        return lignes;
    }
}

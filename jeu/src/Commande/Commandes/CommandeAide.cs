using Jeu.Match.Factice;

namespace Jeu.Commande.Commandes;

/// <summary>La commande « aide » : la liste des commandes, en français.</summary>
public sealed class CommandeAide : ICommande
{
    public string Nom => "aide";
    public string Exemple => "./simu aide";
    public string Resume => "Affiche cette liste.";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments.Lire(Nom, arguments, Array.Empty<string>(), Array.Empty<string>());
        Afficher(contexte.Sortie);
        return Application.CodeReussite;
    }

    public static void Afficher(TextWriter sortie)
    {
        sortie.WriteLine("simu : le banc d'essai du moteur de match.");
        // Tâche 1.4c2 : le fichier par défaut nomme le moteur à agents. Le lot n'a pas encore ses seuils (tâche 1.5b).
        sortie.WriteLine("Sans option, match et rejouer jouent le moteur et le scénario écrits dans donnees/par-defaut.json : le moteur à agents, scénario base.");
        sortie.WriteLine($"L'ancien {MoteurFactice.NomAffiche} (ce n'est pas du football) reste appelable : ajoute --moteur factice --scenario essai à la commande.");
        sortie.WriteLine("La commande lot ne sait encore mesurer que lui : ./simu lot --matchs 1000 --moteur factice --scenario essai");
        sortie.WriteLine();
        sortie.WriteLine("Commandes (à taper depuis le dossier jeu/) :");
        foreach (ICommande c in Application.Commandes)
            sortie.WriteLine($"  {c.Exemple.PadRight(38)}{c.Resume}");
        sortie.WriteLine();
        sortie.WriteLine("Options des commandes match, rejouer et lot :");
        sortie.WriteLine($"  {"--moteur <nom>".PadRight(38)}Le moteur à utiliser, à la place de celui de donnees/par-defaut.json.");
        sortie.WriteLine($"  {"".PadRight(38)}{Moteurs.Liste}");
        sortie.WriteLine($"  {"--scenario <nom>".PadRight(38)}Le scénario à utiliser (qui joue contre qui), à la place de celui par défaut.");
        sortie.WriteLine("Options de la commande lot :");
        sortie.WriteLine($"  {"--matchs <nombre>".PadRight(38)}Le nombre de matchs à jouer. Sans autre option, ce sont les graines 1 à <nombre>.");
        sortie.WriteLine($"  {"--premiere-graine <numéro>".PadRight(38)}La première graine du lot, à la place de 1. Exemple : 2001 pour les graines 2001 à 3000.");
        sortie.WriteLine($"  {"--seulement <test>".PadRight(38)}Ne joue et ne juge que ce test du fichier des seuils (par exemple SOU-C5b), avec les seuls scénarios dont il a besoin. Lot partiel.");
        sortie.WriteLine($"  {CommandeLot.DrapeauDifferencie.PadRight(38)}Joue le scénario de mesure « differencie » (équipe forte au pressing haut contre équipe faible en bloc bas) et affiche le tableau de bord du chantier 0 : possessions, première touche, tirs, passes, duels, avec écarts-types et intervalles de Wilson. Moteur à agents ; ne change aucune règle.");
        sortie.WriteLine($"  {"".PadRight(38)}Avec {CommandeLot.DrapeauDifferencie} seulement : accepte aussi {CommandeMatch.DrapeauAvecFermetureDesLignes}, {CommandeMatch.DrapeauAvecSortirOuTenir}, {CommandeMatch.DrapeauAvecPressingSurLaPasse}, {CommandeMatch.DrapeauAvecTirEtGardien}, {CommandeMatch.DrapeauAvecValeurDuJeu}, {CommandeMatch.DrapeauAvecDefenseCollective}, {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic}, {CommandeMatch.DrapeauAvecSortieGardee}, {CommandeMatch.DrapeauAvecValeurDeLaPossession}, {CommandeMatch.DrapeauAvecContactsEtDuels}, {CommandeMatch.DrapeauAvecJeuOuvert}, {CommandeMatch.DrapeauAvecLot12}, {CommandeMatch.DrapeauAvecLot13}, {CommandeMatch.DrapeauAvecLot14}, {CommandeMatch.DrapeauAvecLot14b} et {CommandeMatch.DrapeauAvecLot15}, comme match, pour mesurer les mêmes matchs avec ces règles allumées (autre dossier de sortie).");
        sortie.WriteLine("Option de la commande situation (nom de la situation en premier mot) :");
        sortie.WriteLine($"  {"--graine <numéro>".PadRight(38)}La graine du match. Accepte aussi --sans-ouvrir, comme rejouer.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauNotesDuPorteur.PadRight(38)}Affiche, pour chaque décision du porteur, ce qu'il a donné à chaque option : réussite, note et, valeur du jeu allumée (R140), Q, le moment t, la composante retenue, la course libre, le presseur imaginé. La situation et son empreinte ne changent pas.");
        sortie.WriteLine("Option de la commande rejouer :");
        sortie.WriteLine($"  {CommandeRejouer.DrapeauSansOuvrir.PadRight(38)}Fabrique la page sans ouvrir le navigateur, et donne son chemin.");
        sortie.WriteLine($"  {"".PadRight(38)}Accepte aussi {CommandeMatch.DrapeauAvecFermetureDesLignes}, {CommandeMatch.DrapeauAvecSortirOuTenir}, {CommandeMatch.DrapeauAvecPressingSurLaPasse}, {CommandeMatch.DrapeauAvecTirEtGardien}, {CommandeMatch.DrapeauAvecValeurDuJeu}, {CommandeMatch.DrapeauAvecDefenseCollective}, {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic}, {CommandeMatch.DrapeauAvecSortieGardee}, {CommandeMatch.DrapeauAvecValeurDeLaPossession}, {CommandeMatch.DrapeauAvecContactsEtDuels}, {CommandeMatch.DrapeauAvecJeuOuvert}, {CommandeMatch.DrapeauAvecLot12}, {CommandeMatch.DrapeauAvecLot13}, {CommandeMatch.DrapeauAvecLot14}, {CommandeMatch.DrapeauAvecLot14b} et {CommandeMatch.DrapeauAvecLot15}, comme match : à redire pour rejouer un match joué avec (le journal ne les garde pas).");
        sortie.WriteLine("Option de la commande match :");
        sortie.WriteLine($"  {"--sans-positions".PadRight(38)}N'écrit pas les positions dans le fichier du journal. Le match et son empreinte ne changent pas.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauNotesDuPorteur.PadRight(38)}Écrit aussi, à part, les notes du porteur à chaque décision : sorties/matchs/match-N.decisions.jsonl. Moteur à agents seulement ; le match et son empreinte ne changent pas.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecRetoucheDuVaEtVient.PadRight(38)}Allume, pour ce match seulement, la retouche du va-et-vient de R115 (tour 2), éteinte dans le jeu. Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecFermetureDesLignes.PadRight(38)}Allume, pour ce match seulement, la fermeture des lignes (R116 à R118, cycle 2.6, lot 1), éteinte dans le jeu. Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecSortirOuTenir.PadRight(38)}Allume, pour ce match seulement, « sortir ou tenir » (R119 à R125, cycle 2.6, lot 2), éteint dans le jeu. Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecPressingSurLaPasse.PadRight(38)}Allume, pour ce match seulement, le pressing sur la passe (R126 à R130, chantier 1 de l'audit), éteint dans le jeu. Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecTirEtGardien.PadRight(38)}Allume, pour ce match seulement, le tir et le gardien (R131 à R139, chantier 2 de l'audit), éteints dans le jeu. Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecValeurDuJeu.PadRight(38)}Allume, pour ce match seulement, la valeur du jeu du porteur (R140 à R148, chantier 3 de l'audit), éteinte dans le jeu. À employer avec {CommandeMatch.DrapeauAvecTirEtGardien} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecDefenseCollective.PadRight(38)}Allume, pour ce match seulement, la défense collective (R149 à R157, chantier 4 de l'audit) et, avec elle, les lots 1 et 2 (R116 à R125), éteints dans le jeu. À employer avec {CommandeMatch.DrapeauAvecPressingSurLaPasse} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic.PadRight(38)}Allume, pour ce match seulement, le lot de corrections du diagnostic (R158, R159, R160, R162, R163 : le tireur qui ne connaît pas le gardien, la frappe forte qui monte, la fermeture du porteur libre, le gardien qui anticipe et qui ferme l'angle ; sans R161), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.ChantiersExigesParLesCorrections)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecSortieGardee.PadRight(38)}Allume, pour ce match seulement, R161 (le sortant garde la sortie), sortie du lot de corrections : {CommandeMatch.PourquoiLaSortieGardeeEstAPart}. À employer avec {CommandeMatch.DrapeauAvecCorrectionsDuDiagnostic} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecValeurDeLaPossession.PadRight(38)}Allume, pour ce match seulement, le lot « valeur de la possession » (R164 à R169 : un lieu vaut aussi la passe qu'on y fera ensuite, le même tir partout, la conduite et l'attente lues dans le duel prévu, déroulé pas à pas comme le moteur le joue, le tir qui écrit ce qui reste après lui, attendre ne vaut pas le même tir), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLaValeurDeLaPossession)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecContactsEtDuels.PadRight(38)}Allume, pour ce match seulement, le chantier « contacts et duels » (R170 à R173 : chacun joue la tête à sa portée, le premier contact d'un ballon aérien se dispute, une faute peut naître d'un dribble sans tacle et d'un duel aérien), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.ChantiersExigesParLesCorrections)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecJeuOuvert.PadRight(38)}Allume, pour ce match seulement, le lot « jeu ouvert » (R174 à R177 et R179 à R184 : recevoir n'est pas garder, l'espace devant soi vaut le terrain gagné, conduire dans un corps coûte, le centre vise un partenaire, trois joueurs attaquent la surface, le défenseur qui retarde ralentit, le suivant sort quand le désigné est battu, on tacle sur la situation, la faute est à celui qui est en retard, le dernier défenseur s'engage ; R178, la tête au but, s'allume avec le lot 15 ; R185 n'est pas encore codée), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeJeuOuvert)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecLot12.PadRight(38)}Allume, pour ce match seulement, le lot 12 (R186 à R192 : en jeu le gardien réagit au ballon au lieu de deviner, le tireur vise un tiers du but et non un point, les milieux suivent l'action, l'un arrive dans la surface, un autre se montre entre les lignes, et deux curseurs décalent la place de photo), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeLot12)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecLot13.PadRight(38)}Allume, pour ce match seulement, le lot 13 (R193 à R197 : pendant la passe le gardien se place face à l'endroit où elle arrive, il recule quand la passe suivante est le plus grand danger, il est posé quand le ballon arrive, le gardien en course part de sa vitesse au lieu de l'arrêt, et la pause efface les duels de la période d'avant), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeLot13)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecLot14.PadRight(38)}Allume, pour ce match seulement, le lot 14 (R198 à R201 : pendant la passe la défense se place face à l'endroit où elle arrive, près du but le premier arrivé sort dès la frappe, seul un défenseur placé devant le tireur le gêne, et les milieux dépassés reviennent en courant), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeLot14)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecLot14b.PadRight(38)}Allume, pour ce match seulement, le lot 14b (étalonnage de la précision : la dispersion de chaque tir est multipliée par un coefficient unique, {Jeu.Match.Agents.Etat.ModeleDuTir.ReglageDuCoefficientDeDispersion}, étalonné sur la part de tirs cadrés réelle, pas sur les buts ; valeur sans source publiée), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeLot14b)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine($"  {CommandeMatch.DrapeauAvecLot15.PadRight(38)}Allume, pour ce match seulement, le lot 15 (R202 à R211, coups de pied arrêtés et cartons : penalty, corner, arrêt repoussé, placement et centre sur corner, tête au but, coup franc direct et mur, coup franc envoyé dans la surface, cartons, exclusion), éteint dans le jeu. À employer avec {string.Join(", ", CommandeMatch.OptionsExigeesParLeLot15)} (refusée sinon). Moteur à agents seulement ; l'empreinte change.");
        sortie.WriteLine();
        sortie.WriteLine("Si une commande affiche autre chose que prévu : copie le message et donne-le au CEO.");
    }
}

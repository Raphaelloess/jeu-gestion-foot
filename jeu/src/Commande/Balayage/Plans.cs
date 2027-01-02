using System.Globalization;
using System.Text.Json;

namespace Jeu.Commande.Balayage;

/// <summary>Les plans de balayage décidés par le board du 2026-12-23 : ce qu'on joue, jamais ce qu'on vise.</summary>
public static class Plans
{
    public static readonly string[] Noms = { "base", "candidate", "seuls", "tous-sauf-un", "paires", "bissection", "possession", "jeu-ouvert", "lot-16", "lot-17", "lot-18", "lot-19", "lot-20", "lot-21", "lot-22", "lot-23", "lot-24", "lot-25", "lot-26", "lot-27", "lot-28", "lot-29", "lot-30", "lot-31", "lot-32", "lot-33", "lot-34", "lot-35", "lot-36", "lot-37", "lot-38", "lot-39", "lot-40", "lot-41", "lot-42", "lot-43", "lot-44", "lot-45", "lot-46", "lot-47", "lot-48", "lot-49", "lot-50", "lot-51", "lot-52", "lot-53", "lot-54", "lot-55", "lot-56", "lot-57", "lot-58", "lot-59", "lot-60", "lot-61", "lot-62", "lot-63", "lot-64", "calibrage", "sans-source", "lots" };

    /// <summary>
    /// K14, la configuration d'ensemble n°3 retenue (53 lots ; graine 1 : 4aca.4d75.32b2) : F (la configuration d'ensemble n°2, 46 lots) + R276 + R277 + R282 + R283 (G) + R286 + R287 + R288.
    /// Les lots 60 et 61 se mesurent au-dessus d'elle ; un seul exemplaire de la liste (le lot 60 en avait la copie, même ordre, mêmes clés).
    /// </summary>
    private static string[] LesLotsDeK14(string[] candidate)
    {
        string[] f = candidate.Concat(new[]
        {
            "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
            "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
            "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
            "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
            "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
        }).ToArray();
        return f.Concat(new[]
        {
            "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant",
            "r286-le-ballon-vite-et-haut-ne-se-controle-pas", "r287-le-geste-suivant-n-est-pas-parfait", "r288-le-bonus-ne-fait-pas-gagner-le-pari",
        }).ToArray();
    }

    public static IReadOnlyList<Configuration> Construire(string plan, Arguments lus, PreparationDuMatch prep)
    {
        string[] candidate = Interrupteurs.Candidate.ToArray();
        string[] seize = Interrupteurs.Lots.Select(l => l.Cle).ToArray();
        switch (plan)
        {
            case "base": return new[] { Configuration.De(Array.Empty<string>()) };
            case "candidate": return new[] { Configuration.De(candidate) };
            case "seuls":
                // R140 (valeur du jeu) note le tir sur la chance de R133 : le moteur la refuse sans « tir-et-gardien » ; « seul » veut dire ici avec ce seul prérequis du moteur.
                return seize.Select(c => Configuration.De(c == "valeur-du-jeu" ? new[] { "tir-et-gardien", c } : new[] { c })).Prepend(Configuration.De(Array.Empty<string>())).ToList();
            case "tous-sauf-un":
                return candidate.Select(c => Configuration.De(candidate.Where(x => x != c))).Prepend(Configuration.De(candidate)).ToList();
            case "paires":
            {
                var l = new List<Configuration>();
                for (int i = 0; i < candidate.Length; i++)
                    for (int j = i + 1; j < candidate.Length; j++)
                        l.Add(Configuration.De(new[] { candidate[i], candidate[j] }));
                return l;
            }
            case "bissection":
            {
                // Les lots rangés dans l'ordre où ils ont été codés ; on allume les n premiers (n = 0 à 15).
                string[] ordre = seize.Where(c => candidate.Contains(c)).ToArray();
                return Enumerable.Range(0, ordre.Length + 1).Select(n => Configuration.De(ordre.Take(n))).ToList();
            }
            case "possession":
            {
                // Le lot « valeur de la possession » règle par règle, au-dessus des lots qu'il exige (les cinq du socle).
                string[] socle = { "pressing-sur-la-passe", "tir-et-gardien", "valeur-du-jeu", "defense-collective", "corrections-du-diagnostic" };
                var l = new List<Configuration> { Configuration.De(socle) };
                foreach (Lot s in Interrupteurs.SousLotsDeLaPossession) l.Add(Configuration.De(socle.Append(s.Cle)));
                l.Add(Configuration.De(socle.Append("valeur-de-la-possession")));
                return l;
            }
            case "jeu-ouvert":
            {
                // La candidate dont le lot jeu ouvert est remplacé par ses dix règles ; une configuration par règle retirée, et la référence (les dix).
                string[] hors = candidate.Where(c => c != "jeu-ouvert").ToArray();
                string[] regles = Interrupteurs.SousLotsDuJeuOuvert.Select(r => r.Cle).ToArray();
                var l = new List<Configuration> { Configuration.De(hors.Concat(regles)) };
                foreach (string retiree in regles) l.Add(Configuration.De(hors.Concat(regles.Where(r => r != retiree))));
                return l;
            }
            case "lot-16":
            {
                // La candidate seule, avec le lot 16 en entier, avec chacune de ses six règles seule, puis avec le lot 16 privé d'une règle.
                string[] regles = Interrupteurs.LotsAjoutes.Where(r => r.Cle.StartsWith("r21") && r.Cle != "r218-passe-qui-etire" && r.Cle != "r219-valeur-du-centre").Select(r => r.Cle).ToArray();
                var l = new List<Configuration> { Configuration.De(candidate) };
                l.Add(Configuration.De(candidate.Concat(regles)));
                foreach (string r in regles) l.Add(Configuration.De(candidate.Append(r)));
                foreach (string r in regles) l.Add(Configuration.De(candidate.Concat(regles.Where(x => x != r))));
                return l;
            }
            case "lot-17":
                return new[] { Configuration.De(candidate), Configuration.De(candidate.Append("r218-passe-qui-etire")) };
            case "lot-18":
                return new[] { Configuration.De(candidate), Configuration.De(candidate.Append("r219-valeur-du-centre")) };
            case "lot-19":
                return new[] { Configuration.De(candidate), Configuration.De(candidate.Append("r220-garde-serree")) };
            case "lot-20":
                // R221 se mesure au-dessus de la garde serrée (R220) : la candidate avec R220, puis la même avec R221.
                return new[] { Configuration.De(candidate.Append("r220-garde-serree")), Configuration.De(candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface")) };
            case "lot-21":
            {
                // R222 se mesure au-dessus de la configuration de référence du 25/12 (« candidate-plus » : la candidate avec R220 et R221) : elle seule, puis avec R222.
                string[] plus = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").ToArray();
                return new[] { Configuration.De(plus), Configuration.De(plus.Append("r222-jeu-sur-les-ailes")) };
            }
            case "lot-22":
            {
                // R223 se mesure au-dessus de la configuration de référence du 25/12 (« candidate-plus2 » : la candidate avec R220, R221 et R222) : elle seule, puis avec R223.
                string[] plus2 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").ToArray();
                return new[] { Configuration.De(plus2), Configuration.De(plus2.Append("r223-centres-de-l-ailier")) };
            }
            case "lot-23":
            {
                // R224 se mesure au-dessus de la configuration de référence du 25/12 (« candidate-plus3 » : la candidate avec R220 à R223) : elle seule, puis avec R224.
                string[] plus3 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier").ToArray();
                return new[] { Configuration.De(plus3), Configuration.De(plus3.Append("r224-sorties-de-la-defense")) };
            }
            case "lot-24":
            {
                // R225 et R226 se mesurent au-dessus de la configuration de référence du 25/12 (« candidate-plus3 » : la candidate avec R220 à R223) : elle seule, puis avec les deux règles.
                string[] plus3 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier").ToArray();
                return new[] { Configuration.De(plus3), Configuration.De(plus3.Append("r225-hors-jeu").Append("r226-fautes")) };
            }
            case "lot-25":
            {
                // R227 et R228 se mesurent au-dessus de la configuration de référence du 25/12 (« candidate-plus5 » : la candidate avec R220 à R226) : elle seule, puis avec les deux règles.
                string[] plus5 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").ToArray();
                return new[] { Configuration.De(plus5), Configuration.De(plus5.Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")) };
            }
            case "lot-26":
            {
                // R229 et R230 se mesurent au-dessus de la configuration de référence du 25/12 (« candidate-plus6 » : la candidate avec R220 à R228) : elle seule, avec chaque règle seule, puis avec les deux.
                string[] plus6 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures").ToArray();
                return new[]
                {
                    Configuration.De(plus6), Configuration.De(plus6.Append("r229-gardien-de-pres")), Configuration.De(plus6.Append("r230-tirs-de-loin")),
                    Configuration.De(plus6.Append("r229-gardien-de-pres").Append("r230-tirs-de-loin")),
                };
            }
            case "lot-27":
            {
                // Le lot 27 se mesure au-dessus de la configuration de référence du 25/12 (« candidate-plus7 » : la candidate avec R220 à R230) : elle seule, avec R217 (le tir dévié, hors de la référence), avec chaque règle du lot seule, puis avec toutes.
                string[] plus7 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").ToArray();
                return new[]
                {
                    Configuration.De(plus7), Configuration.De(plus7.Append("r217-tir-devie")),
                    Configuration.De(plus7.Append("r231-gardien-lit-le-tireur")), Configuration.De(plus7.Append("r232-dispersion-par-distance")),
                    Configuration.De(plus7.Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")),
                };
            }
            case "lot-28":
            {
                // Le lot 28 se mesure au-dessus de la configuration de référence du 26/12 (« candidate-plus8 » : la candidate avec R220 à R232) : elle seule, avec chaque règle seule, puis avec les deux.
                string[] plus8 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance").ToArray();
                return new[]
                {
                    Configuration.De(plus8), Configuration.De(plus8.Append("r233-pression-de-construction")), Configuration.De(plus8.Append("r234-ailier-jusqu-a-la-ligne")),
                    Configuration.De(plus8.Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne")),
                };
            }
            case "lot-29":
            {
                // Le lot 29 se mesure au-dessus de la même référence « candidate-plus8 » : elle seule, avec chaque règle seule, puis avec les deux.
                string[] plus8 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance").ToArray();
                return new[]
                {
                    Configuration.De(plus8), Configuration.De(plus8.Append("r235-passe-sure")), Configuration.De(plus8.Append("r236-choix-du-lob")),
                    Configuration.De(plus8.Append("r235-passe-sure").Append("r236-choix-du-lob")),
                };
            }
            case "lot-30":
            {
                // Le lot 30 se mesure au-dessus de la configuration de référence du 26/12 « candidate-plus10 » (la candidate avec R220 à R236, fichier
                // qualite/balayage/2026-12-23/candidate-plus10.txt) : elle seule, puis avec la passe de retrait.
                string[] plus10 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob").ToArray();
                return new[] { Configuration.De(plus10), Configuration.De(plus10.Append("r237-passe-de-retrait")) };
            }
            case "lot-31":
            {
                // Le lot 31 se mesure au-dessus de la configuration de référence du 26/12 « candidate-plus11 » (plus10 et la passe de retrait R237, fichier
                // qualite/balayage/2026-12-23/candidate-plus11.txt) : elle seule, avec le coût d'une perte (R238), avec R238 et le retrait hors du tiers
                // offensif (R240, qui remplace R237 : plus11 sans r237), puis R240 seule à la place de R237.
                string[] plus10 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob").ToArray();
                string[] plus11 = plus10.Append("r237-passe-de-retrait").ToArray();
                return new[]
                {
                    Configuration.De(plus11), Configuration.De(plus11.Append("r238-cout-d-une-perte")),
                    Configuration.De(plus10.Append("r238-cout-d-une-perte").Append("r240-retrait-hors-tiers-offensif")),
                    Configuration.De(plus10.Append("r240-retrait-hors-tiers-offensif")),
                };
            }
            case "lot-32":
            {
                // Le lot 32 se mesure au-dessus de la même référence « candidate-plus11 » (fichier qualite/balayage/2026-12-23/candidate-plus11.txt) :
                // elle seule, puis avec la retenue du défenseur proche (R241).
                string[] plus11 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").ToArray();
                return new[] { Configuration.De(plus11), Configuration.De(plus11.Append("r241-retenue")) };
            }
            case "lot-33":
            {
                // Le lot 33 se mesure au-dessus de la référence « candidate-plus12 » (qualite/balayage/2026-12-23/candidate-plus12.txt : plus11 et R241) :
                // elle seule, avec R217 (le tir dévié du lot 16, le modèle d'avant), puis avec le ballon contré dévié (R242).
                string[] plus12 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").ToArray();
                return new[] { Configuration.De(plus12), Configuration.De(plus12.Append("r217-tir-devie")), Configuration.De(plus12.Append("r242-ballon-contre-devie")) };
            }
            case "lot-34":
            {
                // Le lot 34 se mesure au-dessus de la référence « candidate-plus13 » (qualite/balayage/2026-12-23/candidate-plus13.txt : plus12 et R242) :
                // elle seule, puis avec les têtes de dégagement (R243).
                string[] plus13 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").ToArray();
                return new[] { Configuration.De(plus13), Configuration.De(plus13.Append("r243-tetes-de-degagement")) };
            }
            case "lot-35":
            {
                // Le lot 35 se mesure au-dessus de la référence « candidate-plus14 » (qualite/balayage/2026-12-23/candidate-plus14.txt : plus13 et R243) :
                // elle seule, avec la passe sûre devant sans attendre (R244), avec le tir sans attendre (R245), puis avec les deux.
                string[] plus14 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement").ToArray();
                return new[]
                {
                    Configuration.De(plus14), Configuration.De(plus14.Append("r244-passe-devant-sans-attendre")),
                    Configuration.De(plus14.Append("r245-tir-devant-sans-attendre")),
                    Configuration.De(plus14.Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")),
                };
            }
            case "lot-36":
            {
                // Le lot 36 se mesure au-dessus de la référence « candidate-plus15 » (qualite/balayage/2026-12-23/candidate-plus15.txt : plus14, R244 et R245) :
                // elle seule, puis avec le défenseur qui ne touche pas à coup sûr la passe au sol (R246).
                string[] plus15 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre").ToArray();
                return new[] { Configuration.De(plus15), Configuration.De(plus15.Append("r246-interceptions-manquees")) };
            }
            case "lot-37":
            {
                // Le lot 37 se mesure au-dessus de la référence « candidate-plus16-r246 » (qualite/balayage/2026-12-23/candidate-plus16-r246.txt : plus15 et R246) :
                // elle seule, puis avec le tir de loin qui est un repli, la surface encombrée (R247).
                string[] plus16 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre").Append("r246-interceptions-manquees").ToArray();
                return new[] { Configuration.De(plus16), Configuration.De(plus16.Append("r247-tir-de-loin-surface-encombree")) };
            }
            case "lot-38":
            {
                // Le lot 38 se mesure au-dessus de la même référence que le lot 37, « candidate-plus16-r246 » : elle seule, puis avec le geste de la frappe (R248).
                string[] plus16 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre").Append("r246-interceptions-manquees").ToArray();
                return new[] { Configuration.De(plus16), Configuration.De(plus16.Append("r248-geste-de-frappe")) };
            }
            case "lot-39":
            {
                // Le lot 39 se mesure au-dessus de « candidate-plus17-r247 » (plus16 + R247) : elle seule, puis avec chaque règle seule, puis les deux.
                string[] plus17 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre").Append("r246-interceptions-manquees")
                    .Append("r247-tir-de-loin-surface-encombree").ToArray();
                return new[]
                {
                    Configuration.De(plus17), Configuration.De(plus17.Append("r249-elan-du-defenseur")), Configuration.De(plus17.Append("r250-ecran-sur-la-lobee")),
                    Configuration.De(plus17.Append("r249-elan-du-defenseur").Append("r250-ecran-sur-la-lobee")),
                };
            }
            case "lot-40":
            {
                // Le lot 40 se mesure au-dessus de « candidate-plus19-r249-r250 » (plus17 + R249 + R250) : elle seule, puis avec chaque règle seule, puis les deux.
                string[] plus19 = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre").Append("r246-interceptions-manquees")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r249-elan-du-defenseur").Append("r250-ecran-sur-la-lobee").ToArray();
                return new[]
                {
                    Configuration.De(plus19), Configuration.De(plus19.Append("r251-passe-risquee-rare")), Configuration.De(plus19.Append("r252-marqueur-du-receveur")),
                    Configuration.De(plus19.Append("r251-passe-risquee-rare").Append("r252-marqueur-du-receveur")),
                };
            }
            case "lot-41":
            {
                // Le lot 41 se mesure au-dessus de la configuration d'ensemble (candidate-ensemble.txt : plus15 + R247 + R248, sans R246) : chaque règle seule, les deux, puis la
                // configuration avec le défenseur réaliste (R246 + R252) sans, puis avec les deux règles. La configuration d'ensemble seule est celle de « ens-b-r247-r248.csv ».
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                return new[]
                {
                    Configuration.De(ensemble.Append("r253-centre-estime-comme-un-centre")), Configuration.De(ensemble.Append("r254-relance-du-defenseur")),
                    Configuration.De(ensemble.Append("r253-centre-estime-comme-un-centre").Append("r254-relance-du-defenseur")),
                    Configuration.De(defenseur), Configuration.De(defenseur.Append("r253-centre-estime-comme-un-centre").Append("r254-relance-du-defenseur")),
                };
            }
            case "lot-42":
            {
                // Le lot 42 se mesure au-dessus de la configuration d'ensemble (la même liste que le lot 41) : R255 seule, puis la configuration avec le défenseur réaliste
                // (R246 + R252) avec R255. Les références sont « ens-b-r247-r248.csv » (ensemble) et la ligne « + R246 + R252 » de « lot-41.csv ».
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                return new[]
                {
                    Configuration.De(ensemble.Append("r255-appels-anticipes")), Configuration.De(defenseur.Append("r255-appels-anticipes")),
                };
            }
            case "lot-43":
            {
                // Le lot 43 se mesure au-dessus de la configuration d'ensemble (la même liste que les lots 41 et 42) : R256 seule, R256 + R257, puis la configuration avec le défenseur
                // réaliste (R246 + R252) sans, puis avec les deux règles. Les références sont « ens-b-r247-r248.csv » (ensemble) et la ligne « + R246 + R252 » de « lot-41.csv ».
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                return new[]
                {
                    Configuration.De(ensemble.Append("r256-repli-de-la-ligne")), Configuration.De(ensemble.Append("r256-repli-de-la-ligne").Append("r257-les-milieux-suivent")),
                    Configuration.De(defenseur.Append("r256-repli-de-la-ligne")), Configuration.De(defenseur.Append("r256-repli-de-la-ligne").Append("r257-les-milieux-suivent")),
                };
            }
            case "lot-44":
            {
                // Le lot 44 se mesure au-dessus de la configuration d'ensemble (la même liste que les lots 41 à 43) : chaque règle seule, les trois ensemble, puis la configuration avec le
                // défenseur réaliste (R246 + R252) sans, puis avec les trois règles. Les références sont « ens-b-r247-r248.csv » (ensemble) et la ligne « + R246 + R252 » de « lot-41.csv ».
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] trois = { "r258-contre-pressing", "r259-ferme-la-course", "r260-porteur-libre-avance" };
                return new[]
                {
                    Configuration.De(ensemble.Append(trois[0])), Configuration.De(ensemble.Append(trois[1])), Configuration.De(ensemble.Append(trois[2])),
                    Configuration.De(ensemble.Concat(trois)), Configuration.De(defenseur.Concat(trois)),
                };
            }
            case "lot-45":
            {
                // Le lot 45 se mesure au-dessus de la configuration d'ensemble (la même liste que les lots 41 à 44) : chaque règle seule, les trois ensemble, puis la configuration avec le contre-pressing et
                // le porteur libre (R258 et R260) sans, puis avec les trois règles, puis la configuration avec le défenseur réaliste (R246 + R252) et R258 + R260 avec les trois règles.
                // Les références sont « ens-b-r247-r248.csv » (ensemble, graines 1 à 8), « lot-41-graines-9-16.csv » (ensemble, graines 9 à 16) et la première ligne de ce plan.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] pressing = ensemble.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").ToArray();
                string[] defenseur = pressing.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] trois = { "r261-degagement-dernier-recours", "r262-degagement-vers-la-touche", "r263-deuxieme-defenseur-tacle" };
                return new[]
                {
                    Configuration.De(ensemble.Append(trois[0])), Configuration.De(ensemble.Append(trois[1])), Configuration.De(ensemble.Append(trois[2])),
                    Configuration.De(ensemble.Concat(trois)), Configuration.De(pressing), Configuration.De(pressing.Concat(trois)), Configuration.De(defenseur.Concat(trois)),
                };
            }
            case "lot-46":
            {
                // Le lot 46 se mesure au-dessus de trois bases : la configuration d'ensemble (la même liste que les lots 41 à 45), la configuration avec le défenseur réaliste
                // (R246 + R252), et celle-ci avec le contre-pressing, le porteur libre et le dégagement en dernier recours (R258, R260, R261). Pour chaque base : la base seule, la
                // base avec les deux règles du lot ; pour la configuration d'ensemble : chaque règle seule en plus.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] dix = defenseur.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").Append("r261-degagement-dernier-recours").ToArray();
                string[] deux = { "r264-dispersion-selon-la-vitesse", "r265-presseur-non-surpris" };
                return new[]
                {
                    Configuration.De(ensemble), Configuration.De(ensemble.Append(deux[0])), Configuration.De(ensemble.Append(deux[1])), Configuration.De(ensemble.Concat(deux)),
                    Configuration.De(defenseur), Configuration.De(defenseur.Concat(deux)),
                    Configuration.De(dix), Configuration.De(dix.Concat(deux)),
                };
            }
            case "lot-47":
            {
                // Le lot 47 se mesure au-dessus de deux bases : la configuration d'ensemble (la même liste que les lots 41 à 46) et la base du défenseur réaliste avec le contre-pressing, le porteur
                // libre et le dégagement en dernier recours (R246, R252, R258, R260, R261). Pour la base du défenseur réaliste : la base seule, chaque règle seule, les deux ; pour la configuration
                // d'ensemble : la base seule et les deux règles.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] dix = defenseur.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").Append("r261-degagement-dernier-recours").ToArray();
                string[] deux = { "r266-pas-de-retour-sans-appel", "r267-pas-de-passe-de-contact" };
                return new[]
                {
                    Configuration.De(dix), Configuration.De(dix.Append(deux[0])), Configuration.De(dix.Append(deux[1])), Configuration.De(dix.Concat(deux)),
                    Configuration.De(ensemble), Configuration.De(ensemble.Concat(deux)),
                };
            }
            case "lot-48":
            {
                // Le lot 48 se mesure au-dessus de la base du défenseur réaliste avec le contre-pressing, le porteur libre et le dégagement en dernier recours (R246, R252, R258, R260, R261 : la même
                // base que les lots 46 et 47) : la base seule, chaque règle seule, les deux.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] dix = defenseur.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").Append("r261-degagement-dernier-recours").ToArray();
                string[] deux = { "r268-le-centre-part-de-pres", "r269-pas-d-entree-sur-un-receveur-marque" };
                return new[]
                {
                    Configuration.De(dix), Configuration.De(dix.Append(deux[0])), Configuration.De(dix.Append(deux[1])), Configuration.De(dix.Concat(deux)),
                };
            }
            case "lot-49":
            {
                // Le lot 49 se mesure au-dessus de la même base que le lot 48 (ensemble + R246 + R252 + R258 + R260 + R261) : la base seule, puis la base avec R270.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] dix = defenseur.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").Append("r261-degagement-dernier-recours").ToArray();
                return new[] { Configuration.De(dix), Configuration.De(dix.Append("r270-la-relance-ne-s-eternise-pas")) };
            }
            case "lot-50":
            {
                // Le lot 50 se mesure au-dessus de la même base que les lots 48 et 49 (ensemble + R246 + R252 + R258 + R260 + R261) : la base seule, puis la base avec R271.
                string[] ensemble = candidate.Append("r220-garde-serree").Append("r221-reception-disputee-surface").Append("r222-jeu-sur-les-ailes").Append("r223-centres-de-l-ailier")
                    .Append("r224-sorties-de-la-defense").Append("r225-hors-jeu").Append("r226-fautes").Append("r227-degagement-de-premiere").Append("r228-tacles-mesures")
                    .Append("r229-gardien-de-pres").Append("r230-tirs-de-loin").Append("r231-gardien-lit-le-tireur").Append("r232-dispersion-par-distance")
                    .Append("r233-pression-de-construction").Append("r234-ailier-jusqu-a-la-ligne").Append("r235-passe-sure").Append("r236-choix-du-lob")
                    .Append("r237-passe-de-retrait").Append("r241-retenue").Append("r242-ballon-contre-devie").Append("r243-tetes-de-degagement")
                    .Append("r244-passe-devant-sans-attendre").Append("r245-tir-devant-sans-attendre")
                    .Append("r247-tir-de-loin-surface-encombree").Append("r248-geste-de-frappe").ToArray();
                string[] defenseur = ensemble.Append("r246-interceptions-manquees").Append("r252-marqueur-du-receveur").ToArray();
                string[] dix = defenseur.Append("r258-contre-pressing").Append("r260-porteur-libre-avance").Append("r261-degagement-dernier-recours").ToArray();
                return new[] { Configuration.De(dix), Configuration.De(dix.Append("r271-le-dribble-s-engage")) };
            }
            case "lot-51":
            {
                // Le lot 51 se mesure au-dessus de la configuration d'ensemble n°2, F (qualite/balayage/2026-12-23/candidate-ensemble-2.txt : 46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R272, F + R273, F + les deux.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] deux = { "r272-arret-devie-par-la-main", "r273-corps-en-mouvement" };
                return new[] { Configuration.De(f), Configuration.De(f.Append(deux[0])), Configuration.De(f.Append(deux[1])), Configuration.De(f.Concat(deux)) };
            }
            case "lot-52":
            {
                // Le lot 52 se mesure au-dessus de la configuration d'ensemble n°2, F (qualite/balayage/2026-12-23/candidate-ensemble-2.txt : 46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R274, F + R275, F + les deux.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] deux = { "r274-le-porteur-libre-regarde", "r275-la-passe-qui-ne-rapporte-rien" };
                return new[] { Configuration.De(f), Configuration.De(f.Append(deux[0])), Configuration.De(f.Append(deux[1])), Configuration.De(f.Concat(deux)) };
            }
            case "lot-53":
            {
                // Le lot 53 se mesure au-dessus de la configuration d'ensemble n°2, F (46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R276, F + R277, F + les deux.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] deux = { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap" };
                return new[] { Configuration.De(f), Configuration.De(f.Append(deux[0])), Configuration.De(f.Append(deux[1])), Configuration.De(f.Concat(deux)) };
            }
            case "lot-54":
            {
                // Le lot 54 se mesure au-dessus de la configuration d'ensemble n°2, F (46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R278, F + R279, F + R278 + R279 (le lot 54), F + R276 + R277 (le lot 53), F + les lots 53 et 54.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] lot53 = { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap" };
                string[] lot54 = { "r278-la-course-avec-le-ballon", "r279-le-porteur-ne-freine-pas-pour-son-point-vise" };
                return new[]
                {
                    Configuration.De(f), Configuration.De(f.Append(lot54[0])), Configuration.De(f.Append(lot54[1])), Configuration.De(f.Concat(lot54)),
                    Configuration.De(f.Concat(lot53)), Configuration.De(f.Concat(lot53).Concat(lot54)),
                };
            }
            case "lot-55":
            {
                // Le lot 55 se mesure au-dessus de la configuration d'ensemble n°2, F (46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R280, F + R281, F + R280 + R281 (le lot 55), F + R276 + R277 (le lot 53), F + les lots 53 et 55.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] lot53 = { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap" };
                string[] lot55 = { "r280-le-porteur-garde-son-axe", "r281-le-defenseur-de-devant-sort" };
                return new[]
                {
                    Configuration.De(f), Configuration.De(f.Append(lot55[0])), Configuration.De(f.Append(lot55[1])), Configuration.De(f.Concat(lot55)),
                    Configuration.De(f.Concat(lot53)), Configuration.De(f.Concat(lot53).Concat(lot55)),
                };
            }
            case "lot-56":
            {
                // Le lot 56 se mesure au-dessus de la configuration d'ensemble n°2, F (46 lots, graine 1 : ebe4.e6ed.25ba) : F seule, F + R282, F + R283, F + R282 + R283 (le lot 56), F + R276 + R277 (le lot 53), F + les lots 53 et 56.
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] lot53 = { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap" };
                string[] lot56 = { "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" };
                return new[]
                {
                    Configuration.De(f), Configuration.De(f.Append(lot56[0])), Configuration.De(f.Append(lot56[1])), Configuration.De(f.Concat(lot56)),
                    Configuration.De(f.Concat(lot53)), Configuration.De(f.Concat(lot53).Concat(lot56)),
                };
            }
            case "lot-57":
            {
                // Le lot 57 se mesure au-dessus de G = F + R276 + R277 + R282 + R283 (F : la configuration d'ensemble n°2, 46 lots ; graine 1 de G : 0d1f.71c5.7d19) : G seule, G + R284, G + R285, G + R284 + R285 (le lot 57).
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
                string[] lot57 = { "r284-le-defenseur-de-devant-engage", "r285-le-defenseur-cadre-sur-la-trajectoire" };
                return new[]
                {
                    Configuration.De(g), Configuration.De(g.Append(lot57[0])), Configuration.De(g.Append(lot57[1])), Configuration.De(g.Concat(lot57)),
                };
            }
            case "lot-58":
            {
                // Le lot 58 se mesure au-dessus de G = F + R276 + R277 + R282 + R283 (F : la configuration d'ensemble n°2, 46 lots ; graine 1 de G : 0d1f.71c5.7d19) : G seule, G + R286, G + R287, G + R286 + R287 (le lot 58).
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
                string[] lot58 = { "r286-le-ballon-vite-et-haut-ne-se-controle-pas", "r287-le-geste-suivant-n-est-pas-parfait" };
                return new[]
                {
                    Configuration.De(g), Configuration.De(g.Append(lot58[0])), Configuration.De(g.Append(lot58[1])), Configuration.De(g.Concat(lot58)),
                };
            }
            case "lot-59":
            {
                // Le lot 59 se mesure au-dessus de G = F + R276 + R277 + R282 + R283 (F : la configuration d'ensemble n°2, 46 lots ; graine 1 de G : 0d1f.71c5.7d19) : G seule, G + R288, G + R289, G + R288 + R289 (le lot 59).
                string[] f = candidate.Concat(new[]
                {
                    "r220-garde-serree", "r221-reception-disputee-surface", "r222-jeu-sur-les-ailes", "r223-centres-de-l-ailier", "r224-sorties-de-la-defense", "r225-hors-jeu", "r226-fautes",
                    "r227-degagement-de-premiere", "r228-tacles-mesures", "r229-gardien-de-pres", "r230-tirs-de-loin", "r231-gardien-lit-le-tireur", "r232-dispersion-par-distance",
                    "r233-pression-de-construction", "r234-ailier-jusqu-a-la-ligne", "r235-passe-sure", "r236-choix-du-lob", "r237-passe-de-retrait", "r241-retenue", "r242-ballon-contre-devie",
                    "r243-tetes-de-degagement", "r244-passe-devant-sans-attendre", "r245-tir-devant-sans-attendre", "r247-tir-de-loin-surface-encombree", "r253-centre-estime-comme-un-centre",
                    "r254-relance-du-defenseur", "r258-contre-pressing", "r260-porteur-libre-avance", "r261-degagement-dernier-recours", "r263-deuxieme-defenseur-tacle", "r271-le-dribble-s-engage",
                }).ToArray();
                string[] g = f.Concat(new[] { "r276-l-attente-ne-dure-pas", "r277-le-porteur-lance-garde-son-cap", "r282-le-receveur-lance-garde-sa-vitesse", "r283-la-reprise-part-deja-vers-l-avant" }).ToArray();
                string[] lot59 = { "r288-le-bonus-ne-fait-pas-gagner-le-pari", "r289-la-contre-attaque-se-conduit" };
                return new[]
                {
                    Configuration.De(g), Configuration.De(g.Append(lot59[0])), Configuration.De(g.Append(lot59[1])), Configuration.De(g.Concat(lot59)),
                };
            }
            case "lot-60":
            {
                // Le lot 60 se mesure au-dessus de K14 = G + R286 + R287 + R288 (G = F + R276 + R277 + R282 + R283 ; F : la configuration d'ensemble n°2, 46 lots ; K14 : 53 lots, graine 1 : 4aca.4d75.32b2) :
                // K14 seule, K14 + R290, K14 + R291, K14 + R290 + R291 (le lot 60).
                string[] k14 = LesLotsDeK14(candidate);
                string[] lot60 = { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" };
                return new[]
                {
                    Configuration.De(k14), Configuration.De(k14.Append(lot60[0])), Configuration.De(k14.Append(lot60[1])), Configuration.De(k14.Concat(lot60)),
                };
            }
            case "lot-61":
            {
                // Le lot 61 se mesure au-dessus de K15 = K14 + R290 + R291 (55 lots, graine 1 : 85f2.4d41.9574) :
                // K15 seule, K15 + R292, K15 + R293, K15 + R292 + R293 (le lot 61).
                string[] k15 = LesLotsDeK14(candidate).Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
                string[] lot61 = { "r292-le-porteur-que-rien-ne-presse-avance", "r293-l-attente-sert-a-proteger" };
                return new[]
                {
                    Configuration.De(k15), Configuration.De(k15.Append(lot61[0])), Configuration.De(k15.Append(lot61[1])), Configuration.De(k15.Concat(lot61)),
                };
            }
            case "lot-62":
            {
                // Le lot 62 se mesure au-dessus de K15 = K14 + R290 + R291 (55 lots, graine 1 : 85f2.4d41.9574) et au-dessus de K15 + R292 + R293 (le lot 61) :
                // K15, K15 + R294, K15 + R295, K15 + R294 + R295 (le lot 62), K15 + lot 61, K15 + lot 61 + lot 62.
                string[] k15 = LesLotsDeK14(candidate).Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
                string[] lot61 = { "r292-le-porteur-que-rien-ne-presse-avance", "r293-l-attente-sert-a-proteger" };
                string[] lot62 = { "r294-le-duel-prevu-ne-juge-que-l-engagement", "r295-le-duel-prevu-juge-la-duree-jusqu-a-d" };
                string[] avec61 = k15.Concat(lot61).ToArray();
                return new[]
                {
                    Configuration.De(k15), Configuration.De(k15.Append(lot62[0])), Configuration.De(k15.Append(lot62[1])), Configuration.De(k15.Concat(lot62)),
                    Configuration.De(avec61), Configuration.De(avec61.Concat(lot62)),
                };
            }
            case "lot-63":
            {
                // Le lot 63 se mesure au-dessus de K15 = K14 + R290 + R291 (55 lots, graine 1 : 85f2.4d41.9574) :
                // K15, K15 + R296, K15 + R297, K15 + R296 + R297 (le lot 63).
                string[] k15 = LesLotsDeK14(candidate).Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
                string[] lot63 = { "r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", "r297-chaque-attaquant-du-coup-franc-a-son-marqueur" };
                return new[]
                {
                    Configuration.De(k15), Configuration.De(k15.Append(lot63[0])), Configuration.De(k15.Append(lot63[1])), Configuration.De(k15.Concat(lot63)),
                };
            }
            case "lot-64":
            {
                // Le lot 64 se mesure au-dessus de L63 = K15 + R296 + R297 (57 lots, graine 11 : 236e.f648.b076) : L63, L63 + R298, L63 + R299, L63 + R298 + R299 (le lot 64).
                string[] k15 = LesLotsDeK14(candidate).Concat(new[] { "r290-l-attente-en-course-ne-s-arrete-pas", "r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon" }).ToArray();
                string[] l63 = k15.Concat(new[] { "r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", "r297-chaque-attaquant-du-coup-franc-a-son-marqueur" }).ToArray();
                string[] lot64 = { "r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur", "r299-le-coup-franc-proche-attend-ses-marqueurs" };
                return new[]
                {
                    Configuration.De(l63), Configuration.De(l63.Append(lot64[0])), Configuration.De(l63.Append(lot64[1])), Configuration.De(l63.Concat(lot64)),
                };
            }
            case "calibrage":
            {
                // Chaque jeu de réglages (a=1,b=2 ; séparés par « ; » dans --valeurs) joué au-dessus de la candidate (ou de --lots) ; le premier jeu vide = la candidate seule.
                string[] socle = lus.Valeur(CommandeBalayage_Lots) is { } s2 ? s2.Split(',') : candidate;
                var l = new List<Configuration> { Configuration.De(socle) };
                foreach (string jeu in (lus.Valeur("--valeurs") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    var d = new Dictionary<string, double>();
                    foreach (string kv in jeu.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        string[] t = kv.Split('=');
                        d[t[0]] = double.Parse(t[1], CultureInfo.InvariantCulture);
                    }
                    l.Add(new Configuration("reglages:" + jeu, socle, d));
                }
                return l;
            }
            case "lots":
            {
                string liste = lus.Valeur(CommandeBalayage_Lots) ?? throw new ErreurDeCommande("Le plan « lots » veut --lots a,b,c (les clés des lots, ou « candidate »).");
                string[] cles = liste == "candidate" ? candidate : liste.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                return new[] { Configuration.De(cles) };
            }
            case "sans-source":
            {
                // Chaque réglage marqué « SANS SOURCE » dans donnees/reglages/agents.json, joué à la moitié et au double de sa valeur,
                // au-dessus de la configuration candidate (ou de celle de --lots). Le but : voir lesquels déplacent le match, pas en choisir.
                string[] socle = lus.Valeur(CommandeBalayage_Lots) is { } s ? s.Split(',') : candidate;
                var l = new List<Configuration> { Configuration.De(socle) };
                foreach ((string nom, double valeur) in ReglagesSansSource())
                {
                    foreach (double facteur in new[] { 0.5, 2.0 })
                    {
                        double v = valeur * facteur;
                        if (Math.Abs(valeur - Math.Round(valeur)) < 1e-9) v = Math.Max(1, Math.Round(v));
                        v = Math.Round(v, 6);
                        if (Math.Abs(v - valeur) < 1e-12) continue;
                        l.Add(new Configuration($"reglage:{nom}={v.ToString("0.######", CultureInfo.InvariantCulture)}", socle, new Dictionary<string, double> { [nom] = v }));
                    }
                }
                return l;
            }
        }
        throw new ErreurDeCommande($"Plan inconnu : « {plan} ». Plans : {string.Join(", ", Noms)}.");
    }

    private const string CommandeBalayage_Lots = "--lots";

    /// <summary>Les réglages que le fichier de réglages marque « SANS SOURCE », avec leur valeur ; la lecture se fait depuis le dossier jeu/.</summary>
    public static IReadOnlyList<(string, double)> ReglagesSansSource()
    {
        string racine = TrouverLaRacine();
        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(racine, "donnees", "reglages", "agents.json")));
        var sortie = new List<(string, double)>();
        foreach (JsonProperty p in doc.RootElement.GetProperty("valeurs").EnumerateObject())
        {
            string mecanisme = p.Value.GetProperty("mecanisme").GetString() ?? "";
            if (!mecanisme.Contains("SANS SOURCE", StringComparison.OrdinalIgnoreCase)) continue;
            if (p.Value.GetProperty("valeur").ValueKind != JsonValueKind.Number) continue;
            double v = p.Value.GetProperty("valeur").GetDouble();
            if (v == 0) continue;
            sortie.Add((p.Name, v));
        }
        return sortie;
    }

    private static string TrouverLaRacine()
    {
        string? d = AppContext.BaseDirectory;
        while (d != null && !File.Exists(Path.Combine(d, "donnees", "par-defaut.json"))) d = Path.GetDirectoryName(d);
        return d ?? throw new ErreurDeCommande("Le dossier jeu/ (avec donnees/par-defaut.json) est introuvable.");
    }
}

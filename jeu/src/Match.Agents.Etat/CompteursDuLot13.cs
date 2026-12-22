namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 13 « le gardien au moment du tir » (R193 à R197 ; spécification specs/moteur-de-match/13-lot-gardien-au-tir.md,
/// section 5) : les compteurs hors journal « Lot 13 » d'un match ou d'une situation. Un seul objet, que le moteur donne à
/// la Décision et à la Physique ; aucun ne change le jeu (les empreintes sont les mêmes qu'on les lise ou non).
///
/// CE QUI EST COMPTÉ ICI, lot allumé OU ÉTEINT (c'est ce qui donne l'« avant / après ») :
/// (a) au pas de chaque frappe, par bande de distance du tireur au but : l'avancée du gardien adverse devant sa ligne, son
///     écart à la ligne « tireur → centre du but » (mesuré dans son plan), son écart à sa place (la cible que la Décision
///     lui donne à ce pas), sa vitesse, la part où il est à s ou moins (il s'arrête en un pas) ;
/// (b) les tirs cadrés qu'il juge, et leurs buts, selon qu'il est prêt (x = 0 : sa vitesse en largeur ne dépasse pas s) ou
///     non, et selon qu'il est à 0,5 m ou moins de cette ligne ou plus loin ;
/// (c) R194 : les avancées choisies (neuf rangs), et la part où le danger retenu est la passe suivante ;
/// (d) R195 : les arrivées d'une passe attendue à portée de tir, la part où le gardien est arrêté, la distance qui lui
///     manquait jusqu'à sa place ;
/// (e) R196 : les tirs cadrés où il est pris à contre-pied, et leurs buts ;
/// et, pour R197, les joueurs encore éliminés (ou encore dans le délai d'un duel) à l'ouverture de la seconde période.
/// </summary>
public sealed class CompteursDuLot13
{
    public InterrupteursDuLot13 Regles { get; set; } = InterrupteursDuLot13.Eteints;

    /// <summary>Les bandes de distance du tireur au centre du but : celles du lot 12 (0-6, 6-12, 12-18, 18-25, 25 m et plus). Des bornes de lecture, pas des réglages.</summary>
    public const int Bandes = 5;

    /// <summary>(b) : la distance à la ligne « tireur → centre du but » en deçà de laquelle le gardien est dit « sur la ligne » : 0,5 m, la borne de lecture du diagnostic du lot 12. Pas un réglage.</summary>
    public const double PresDeLaLigne = 0.5;

    // ---- (a) au pas de chaque frappe (un gardien adverse sur le terrain, le tireur devant son plan)
    public long[] Frappes { get; } = new long[Bandes];
    /// <summary>Sommes, en centimètres : l'avancée du gardien, son écart à la ligne tireur–centre du but, son écart à sa place.</summary>
    public long[] SommeDesAvancees { get; } = new long[Bandes];
    public long[] SommeDesEcartsALaLigne { get; } = new long[Bandes];
    public long[] FrappesAvecUnePlace { get; } = new long[Bandes];
    public long[] SommeDesEcartsALaPlace { get; } = new long[Bandes];
    /// <summary>Somme des vitesses du gardien, en centimètres par seconde ; frappes où elle est à s ou moins ; frappes où il est prêt (x = 0, en largeur).</summary>
    public long[] SommeDesVitesses { get; } = new long[Bandes];
    public long[] FrappesGardienArrete { get; } = new long[Bandes];
    public long[] FrappesGardienPret { get; } = new long[Bandes];

    // ---- (b) tirs cadrés jugés par le gardien : rang = bande × 4 + (prêt ? 0 : 2) + (près de la ligne ? 0 : 1)
    public long[] CadresJuges { get; } = new long[Bandes * 4];
    public long[] ButsJuges { get; } = new long[Bandes * 4];

    public static int Rang(int bande, bool pret, bool pres) => bande * 4 + (pret ? 0 : 2) + (pres ? 0 : 1);

    // ---- (c) R194
    /// <summary>Le nombre d'avancées essayées par R194 : une finesse de calcul (spécification, section 4), pas un réglage.</summary>
    public const int AvanceesEssayees = 9;
    /// <summary>Gardiens-pas où R194 choisit (un ballon tenu par un adversaire, ou une passe attendue lue par R193), par rang de l'avancée choisie (0 : « gardien.avancee_tir » ; 8 : le plafond de R163 et R137).</summary>
    public long[] AvanceesChoisies { get; } = new long[AvanceesEssayees];
    /// <summary>Sommes, en centimètres : l'avancée choisie, et le plafond (ce que R163 et R137 auraient donné).</summary>
    public long SommeDesAvanceesChoisies { get; set; }
    public long SommeDesPlafonds { get; set; }
    /// <summary>Gardiens-pas où le plus grand danger, à l'avancée choisie, est celui d'une passe suivante ; ceux où aucun danger n'est calculé (0 partout : il garde le plafond).</summary>
    public long PasOuLaPasseDecide { get; set; }
    public long PasSansDanger { get; set; }

    // ---- (d) R195
    /// <summary>Arrivées d'une passe attendue dont le point de rencontre est à portée de tir du but gardé ; celles où le gardien est à l'arrêt (vitesse nulle) ; celles où il est à s ou moins.</summary>
    public long ArriveesAPorteeDeTir { get; set; }
    public long ArriveesGardienALArret { get; set; }
    public long ArriveesGardienPret { get; set; }
    /// <summary>Somme, en centimètres, de la distance qui lui manquait jusqu'à sa place à l'arrivée du ballon.</summary>
    public long SommeDesDistancesManquantes { get; set; }
    /// <summary>R195 : gardiens-pas où il freine pendant la passe (allure 0), et où il s'ajuste en pas chassés.</summary>
    public long PasDeFreinage { get; set; }
    public long PasChasses { get; set; }

    // ---- (e) R196
    public long TirsAContrePied { get; set; }
    public long ButsAContrePied { get; set; }

    // ---- R197
    /// <summary>À l'ouverture d'une période (hors la première) : joueurs encore « éliminés » par un duel de la période d'avant, et joueurs encore dans le délai entre deux duels. Comptés règle allumée ou non.</summary>
    public long ElimesALaPause { get; set; }
    public long EnDelaiDeDuelALaPause { get; set; }

    // ---- De passage (jamais écrit) : ce que la Décision dit à la Physique pour le compteur (a).
    /// <summary>Par équipe (A puis B) : le pas joué, et la distance du gardien de cette équipe à la cible que la Décision lui donne à ce pas. Rien avant le premier pas.</summary>
    public long[] PasDeLEcartALaPlace { get; } = { -1, -1 };
    public double[] EcartALaPlace { get; } = new double[2];

    public const string Prefixe = "lot_13.";

    private static readonly string[] NomsDesBandes = { "0_6", "6_12", "12_18", "18_25", "25_et_plus" };

    /// <summary>Tous les compteurs en entiers, pour le lot (clés sans préfixe).</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((string nom, bool allumee) in Regles.Liste()) yield return ("regle." + nom.ToLowerInvariant(), allumee ? 1 : 0);
        for (int b = 0; b < Bandes; b++)
        {
            string n = NomsDesBandes[b];
            yield return ("frappes." + n, Frappes[b]);
            yield return ("avancee_cm." + n, SommeDesAvancees[b]);
            yield return ("ecart_a_la_ligne_cm." + n, SommeDesEcartsALaLigne[b]);
            yield return ("frappes_avec_une_place." + n, FrappesAvecUnePlace[b]);
            yield return ("ecart_a_la_place_cm." + n, SommeDesEcartsALaPlace[b]);
            yield return ("vitesse_cm_par_s." + n, SommeDesVitesses[b]);
            yield return ("gardien_arrete." + n, FrappesGardienArrete[b]);
            yield return ("gardien_pret." + n, FrappesGardienPret[b]);
            foreach (bool pret in new[] { true, false })
                foreach (bool pres in new[] { true, false })
                {
                    string suite = $"{(pret ? "pret" : "en_course")}.{(pres ? "pres" : "loin")}.{n}";
                    yield return ("cadres." + suite, CadresJuges[Rang(b, pret, pres)]);
                    yield return ("buts." + suite, ButsJuges[Rang(b, pret, pres)]);
                }
        }
        for (int a = 0; a < AvanceesEssayees; a++) yield return ($"avancee_choisie.{a}", AvanceesChoisies[a]);
        yield return ("avancees_choisies_cm", SommeDesAvanceesChoisies);
        yield return ("plafonds_cm", SommeDesPlafonds);
        yield return ("pas_ou_la_passe_decide", PasOuLaPasseDecide);
        yield return ("pas_sans_danger", PasSansDanger);
        yield return ("arrivees_a_portee_de_tir", ArriveesAPorteeDeTir);
        yield return ("arrivees_gardien_a_l_arret", ArriveesGardienALArret);
        yield return ("arrivees_gardien_pret", ArriveesGardienPret);
        yield return ("distances_manquantes_cm", SommeDesDistancesManquantes);
        yield return ("pas_de_freinage", PasDeFreinage);
        yield return ("pas_chasses", PasChasses);
        yield return ("tirs_a_contre_pied", TirsAContrePied);
        yield return ("buts_a_contre_pied", ButsAContrePied);
        yield return ("elimines_a_la_pause", ElimesALaPause);
        yield return ("en_delai_de_duel_a_la_pause", EnDelaiDeDuelALaPause);
    }
}

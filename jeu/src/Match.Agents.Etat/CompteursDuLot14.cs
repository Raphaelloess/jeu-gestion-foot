namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Lot 14 « fermer le tireur » (R198 à R201 ; spécification specs/moteur-de-match/14-lot-fermer-le-tireur.md, section 5) :
/// les compteurs hors journal « Lot 14 » d'un match ou d'une situation. Un seul objet, que le moteur donne à la Décision
/// et à la Physique ; aucun ne change le jeu (les empreintes sont les mêmes qu'on les lise ou non).
///
/// CE QUI EST COMPTÉ ICI, lot allumé OU ÉTEINT (ils mesurent d'abord les causes du diagnostic, section 1) :
/// au pas de chaque frappe, par bande de distance du tireur au but (0-6, 6-12, 12-18, 18-25, 25 m et plus) :
/// (a) la distance du défenseur de champ le plus proche du tireur, et du plus proche DEVANT lui (du côté du but qu'il
///     vise : le filtre de R200) ; la part à 2 m et à 4 m ou moins ;
/// (b) les défenseurs de champ dans le triangle tireur–poteaux (0, 1, 2 et plus) ; pour chaque cas : tirs, buts, contrés ;
/// (c) le délai entre l'obtention du ballon et le tir ; pour les tirs à 0,3 s ou moins après l'arrivée d'une passe au sol
///     attendue : y avait-il un désigné pendant le vol ? sinon, ce qui manquait au choix de R126 ; et un couvreur ?
/// (d) la pression lue par le tir, avec R35 et avec R200 ;
/// pendant le jeu :
/// (e) à l'arrivée d'une passe attendue près du but : la distance du désigné à K*, du couvreur à K, la part où un corps
///     est dans le triangle vu du point d'arrivée ;
/// (f) R199 : les désignations faites, dont celles que R126 aurait refusées ; les changements de désigné pendant un vol ;
/// (g) R201 : les joueurs-pas où la règle joue (éteinte : où elle jouerait) ; au pas de la frappe, les joueurs de champ
///     hors de la ligne défensive qui sont plus près de leur but que le ballon.
/// </summary>
public sealed class CompteursDuLot14
{
    public InterrupteursDuLot14 Regles { get; set; } = InterrupteursDuLot14.Eteints;

    /// <summary>Les bandes de distance du tireur au centre du but : celles des lots 12 et 13. Des bornes de lecture, pas des réglages.</summary>
    public const int Bandes = 5;

    /// <summary>(a) : les deux distances de lecture de la spécification (2 m et 4 m ; 4 m est aussi « pression.rayon » dans le réglage du jour). Pas des réglages.</summary>
    public const double TresPres = 2.0, Pres = 4.0;

    /// <summary>(c) : « 0,3 s ou moins », en pas ; et la borne de lecture suivante (1 s). Pas des réglages.</summary>
    public const long PasDUnTirImmediat = 3, PasDUneSeconde = 10;

    // ---- (a) au pas de chaque frappe
    public long[] Frappes { get; } = new long[Bandes];
    /// <summary>Frappes avec au moins un défenseur de champ sur le terrain ; somme, en centimètres, de la distance du plus proche ; frappes où il est à 2 m, à 4 m ou moins.</summary>
    public long[] FrappesAvecUnDefenseur { get; } = new long[Bandes];
    public long[] SommeDuPlusProche { get; } = new long[Bandes];
    public long[] PlusProcheTresPres { get; } = new long[Bandes];
    public long[] PlusProchePres { get; } = new long[Bandes];
    /// <summary>De même pour le plus proche parmi ceux qui sont devant le tireur (cos φ > 0 : le filtre de R200).</summary>
    public long[] FrappesAvecUnDefenseurDevant { get; } = new long[Bandes];
    public long[] SommeDuPlusProcheDevant { get; } = new long[Bandes];
    public long[] DevantTresPres { get; } = new long[Bandes];
    public long[] DevantPres { get; } = new long[Bandes];

    // ---- (b) corps dans le triangle tireur–poteaux : rang = bande × 3 + min(corps ; 2)
    public const int CasDeCorps = 3;
    public long[] TirsParCorps { get; } = new long[Bandes * CasDeCorps];
    public long[] ButsParCorps { get; } = new long[Bandes * CasDeCorps];
    public long[] ContresParCorps { get; } = new long[Bandes * CasDeCorps];

    public static int Rang(int bande, int corps) => bande * CasDeCorps + (corps < CasDeCorps - 1 ? corps : CasDeCorps - 1);

    // ---- (c) le délai entre l'obtention et le tir
    /// <summary>Tirs dont le tireur tenait le ballon (une obtention connue) ; somme des délais, en pas ; tirs à 0,3 s ou moins, de 0,4 à 1 s, au-delà.</summary>
    public long TirsAvecObtention { get; set; }
    public long SommeDesDelais { get; set; }
    public long TirsImmediats { get; set; }
    public long TirsDansLaSeconde { get; set; }
    public long TirsPlusTard { get; set; }
    /// <summary>Parmi les tirs à 0,3 s ou moins : ceux qui suivent l'arrivée d'une passe au sol attendue que la Décision a suivie ; avec un désigné pendant le vol ; avec un couvreur (R101) pendant le vol.</summary>
    public long TirsImmediatsApresUnePasse { get; set; }
    public long TirsImmediatsAvecUnDesigne { get; set; }
    public long TirsImmediatsAvecUnCouvreur { get; set; }
    /// <summary>Parmi ceux sans désigné : ce qui manquait au choix de R126 au premier pas du vol (voir <see cref="Raisons"/>) ; et ceux où aucun joueur non dépassé n'était mesurable (R199 ne trouverait personne non plus).</summary>
    public long[] TirsImmediatsSansDesigne { get; } = new long[Raisons];
    public long TirsImmediatsSansNonDepasse { get; set; }

    /// <summary>
    /// Pourquoi R126 ne retient personne, au premier pas du vol, par ordre de lecture : 0, quelqu'un est à portée mais
    /// personne n'est à temps ; 1, quelqu'un est à temps mais personne n'est à temps ET à portée (hors du rayon) ; 2,
    /// quelqu'un est à temps et à portée mais R119 ou R123 l'écarte ; 3, personne n'est ni à temps ni à portée ; 4,
    /// aucun joueur ne peut être désigné ; 5, R126 est éteinte (personne n'est désigné en vol).
    /// </summary>
    public const int Raisons = 6;
    public const int RaisonPasATemps = 0, RaisonHorsDuRayon = 1, RaisonEcarte = 2, RaisonNiLUnNiLAutre = 3, RaisonAucunCandidat = 4, RaisonR126Eteinte = 5;

    // ---- (d) la pression lue par le tir
    /// <summary>Sommes, en millièmes : la pression de R35, et celle de R200 (de face), calculées toutes deux à chaque frappe ; frappes où chacune est plus grande que 0.</summary>
    public long[] SommeDesPressions { get; } = new long[Bandes];
    public long[] SommeDesPressionsDeFace { get; } = new long[Bandes];
    public long[] FrappesSousPression { get; } = new long[Bandes];
    public long[] FrappesSousPressionDeFace { get; } = new long[Bandes];

    // ---- (e) à l'arrivée d'une passe attendue près du but (u de W à 16,5 m + « ligne.ecart_recul » ou moins)
    public long ArriveesPresDuBut { get; set; }
    /// <summary>Parmi elles : avec un désigné pendant le vol ; sans : ce qui manquait (mêmes raisons que (c)) ; sans aucun joueur non dépassé mesurable.</summary>
    public long ArriveesAvecUnDesigneEnVol { get; set; }
    public long[] ArriveesSansDesigne { get; } = new long[Raisons];
    public long ArriveesSansNonDepasse { get; set; }
    /// <summary>À l'arrivée : un désigné sur le receveur, et la somme (cm) de sa distance à K* ; un couvreur, et la somme (cm) de sa distance à K ; un défenseur de champ dans le triangle point d'arrivée–poteaux.</summary>
    public long ArriveesAvecUnDesigne { get; set; }
    public long SommeDuDesigneAKEtoile { get; set; }
    public long ArriveesAvecUnCouvreur { get; set; }
    public long SommeDuCouvreurAK { get; set; }
    public long ArriveesAvecUnCorpsDansLeTriangle { get; set; }

    // ---- (f) R199
    /// <summary>Désignations faites pendant un vol par le choix de R199 ; parmi elles, celles où le désigné n'est pas « retenu » au sens de R126 ; changements de désigné pendant un vol qui arrive près du but.</summary>
    public long DesignationsParR199 { get; set; }
    public long DesignationsQueR126AuraitRefusees { get; set; }
    public long ChangementsEnVolPresDuBut { get; set; }

    // ---- (g) R201
    /// <summary>Joueurs-pas où les conditions de R201 sont vraies et où son allure est plus grande que celle que le joueur a (règle allumée : il court ; éteinte : il trottine).</summary>
    public long JoueursPasDeRetourDefensif { get; set; }
    /// <summary>Au pas de la frappe : les joueurs de champ de l'équipe qui défend hors de sa ligne défensive, et ceux d'entre eux qui sont plus près de leur ligne de but que le ballon.</summary>
    public long[] HorsLigneAuTir { get; } = new long[Bandes];
    public long[] HorsLigneDerriereLeBallon { get; } = new long[Bandes];

    // ---- De passage (jamais écrit) : ce que la Décision dit à la Physique pour les compteurs (c) et (g).
    /// <summary>
    /// Par équipe qui défend (A puis B) : l'arrivée de la dernière passe au sol attendue suivie par la Décision. « PasDeLObtention » :
    /// le pas où le receveur a pris le ballon (−1 : rien) ; « Numero » : ce receveur ; « AvecUnDesigne » : un désigné pendant le vol ;
    /// « Raison » : ce qui manquait (−1 s'il y en avait un) ; « SansNonDepasse » ; « AvecUnCouvreur » : un couvreur (R101) à un pas au moins du vol.
    /// </summary>
    public (long PasDeLObtention, int Numero, bool AvecUnDesigne, int Raison, bool SansNonDepasse, bool AvecUnCouvreur)[] ArriveeSuivie { get; } =
        { (-1, 0, false, -1, false, false), (-1, 0, false, -1, false, false) };

    /// <summary>Par équipe (A puis B) : un bit par numéro pour ses joueurs de champ hors de sa ligne défensive, tels que la Décision les lit à ce pas.</summary>
    public long[] HorsLigne { get; } = new long[2];
    /// <summary>Le pas auquel <see cref="HorsLigne"/> a été écrit (−1 : jamais) : la Physique ne le lit qu'au même pas.</summary>
    public long[] PasDuHorsLigne { get; } = { -1, -1 };

    public const string Prefixe = "lot_14.";

    private static readonly string[] NomsDesBandes = { "0_6", "6_12", "12_18", "18_25", "25_et_plus" };
    public static readonly IReadOnlyList<string> NomsDesRaisons = new[] { "pas_a_temps", "hors_du_rayon", "ecarte", "ni_a_temps_ni_a_portee", "aucun_candidat", "r126_eteinte" };

    /// <summary>Tous les compteurs en entiers, pour le lot (clés sans préfixe).</summary>
    public IEnumerable<(string Cle, long Valeur)> EnEntiers()
    {
        yield return ("regles_allumees", Regles.UneRegleAllumee ? 1 : 0);
        foreach ((string nom, bool allumee) in Regles.Liste()) yield return ("regle." + nom.ToLowerInvariant(), allumee ? 1 : 0);
        for (int b = 0; b < Bandes; b++)
        {
            string n = NomsDesBandes[b];
            yield return ("frappes." + n, Frappes[b]);
            yield return ("frappes_avec_un_defenseur." + n, FrappesAvecUnDefenseur[b]);
            yield return ("plus_proche_cm." + n, SommeDuPlusProche[b]);
            yield return ("plus_proche_a_2_m." + n, PlusProcheTresPres[b]);
            yield return ("plus_proche_a_4_m." + n, PlusProchePres[b]);
            yield return ("frappes_avec_un_defenseur_devant." + n, FrappesAvecUnDefenseurDevant[b]);
            yield return ("devant_cm." + n, SommeDuPlusProcheDevant[b]);
            yield return ("devant_a_2_m." + n, DevantTresPres[b]);
            yield return ("devant_a_4_m." + n, DevantPres[b]);
            for (int c = 0; c < CasDeCorps; c++)
            {
                yield return ($"corps_{c}.tirs.{n}", TirsParCorps[Rang(b, c)]);
                yield return ($"corps_{c}.buts.{n}", ButsParCorps[Rang(b, c)]);
                yield return ($"corps_{c}.contres.{n}", ContresParCorps[Rang(b, c)]);
            }
            yield return ("pression_milliemes." + n, SommeDesPressions[b]);
            yield return ("pression_de_face_milliemes." + n, SommeDesPressionsDeFace[b]);
            yield return ("sous_pression." + n, FrappesSousPression[b]);
            yield return ("sous_pression_de_face." + n, FrappesSousPressionDeFace[b]);
            yield return ("hors_ligne_au_tir." + n, HorsLigneAuTir[b]);
            yield return ("hors_ligne_derriere_le_ballon." + n, HorsLigneDerriereLeBallon[b]);
        }
        yield return ("tirs_avec_obtention", TirsAvecObtention);
        yield return ("delais_en_pas", SommeDesDelais);
        yield return ("tirs_immediats", TirsImmediats);
        yield return ("tirs_dans_la_seconde", TirsDansLaSeconde);
        yield return ("tirs_plus_tard", TirsPlusTard);
        yield return ("tirs_immediats_apres_une_passe", TirsImmediatsApresUnePasse);
        yield return ("tirs_immediats_avec_un_designe", TirsImmediatsAvecUnDesigne);
        yield return ("tirs_immediats_avec_un_couvreur", TirsImmediatsAvecUnCouvreur);
        for (int r = 0; r < Raisons; r++) yield return ("tirs_immediats_sans_designe." + NomsDesRaisons[r], TirsImmediatsSansDesigne[r]);
        yield return ("tirs_immediats_sans_non_depasse", TirsImmediatsSansNonDepasse);
        yield return ("arrivees_pres_du_but", ArriveesPresDuBut);
        yield return ("arrivees_avec_un_designe_en_vol", ArriveesAvecUnDesigneEnVol);
        for (int r = 0; r < Raisons; r++) yield return ("arrivees_sans_designe." + NomsDesRaisons[r], ArriveesSansDesigne[r]);
        yield return ("arrivees_sans_non_depasse", ArriveesSansNonDepasse);
        yield return ("arrivees_avec_un_designe", ArriveesAvecUnDesigne);
        yield return ("designe_a_k_etoile_cm", SommeDuDesigneAKEtoile);
        yield return ("arrivees_avec_un_couvreur", ArriveesAvecUnCouvreur);
        yield return ("couvreur_a_k_cm", SommeDuCouvreurAK);
        yield return ("arrivees_avec_un_corps_dans_le_triangle", ArriveesAvecUnCorpsDansLeTriangle);
        yield return ("designations_par_r199", DesignationsParR199);
        yield return ("designations_que_r126_aurait_refusees", DesignationsQueR126AuraitRefusees);
        yield return ("changements_en_vol_pres_du_but", ChangementsEnVolPresDuBut);
        yield return ("joueurs_pas_de_retour_defensif", JoueursPasDeRetourDefensif);
    }
}

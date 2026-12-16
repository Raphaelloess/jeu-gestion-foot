using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// TIRER DE LOIN, FAUTE DE MIEUX (spécification des étapes 1 et 2, R113, 2026-12-13, avec les précisions de lecture de
/// `design-technique`). À un pas de décision du porteur où le tir est évalué (R40 : le ballon à « tir.distance_max » ou
/// moins du centre du but adverse), si les quatre conditions suivantes sont vraies sur l'état du pas, il retient le tir,
/// quelle que soit la note des autres options (exception à R49, comme R50) :
/// - (a) il a le temps : sa pression (R35) vaut exactement 0 ;
/// - (b) il ne peut plus avancer : la conduite vers le centre du but adverse (R44, première direction) a une fermeture fD
///   strictement positive ; si R44 l'a écartée (son point D sort du terrain), (b) est fausse (proposition de lecture) ;
/// - (c) il n'a personne à servir devant : aucune passe au sol évaluée (partenaire vu, pas hors-jeu : R33, R37) dont le
///   point D est strictement plus près du centre du but adverse que le porteur n'a une ligne ouverte (f = 0) ;
/// - (d) il y croit : p0 > « bornes.probabilite_min » (borne exclue), p0 étant la réussite estimée de R40 sans les termes
///   de pression et de cône et sans bornage.
///
/// POURQUOI : la carte de valeur provisoire (R34) ne lit que la distance au but ; garder le ballon à 20 m y « vaut » trois
/// fois un tir, même devant un bloc fermé : le moteur ne tirait jamais de loin. R113 est une règle locale qui tombera le
/// jour où la carte lira la défense. Comportement réel : le tir hors de la surface est un choix de repli, plus rare et bien
/// moins efficace que le tir dans la surface (fiche recherche/tactique/06, S1 : 31,7 % des tirs, 4,2 % de buts contre
/// 14,7 %), qui vient quand l'espace devant le tireur est libre et la surface encombrée (S4, S5) ; et un tireur tire aussi
/// quand un défenseur est sur la trajectoire, il n'attend pas un tir parfaitement ouvert (fiche 08, sujet 6). Fiabilité :
/// bonne pour les chiffres, faible pour les causes. Sans source : « il tire à chaque fois », le seuil de (d), les deux
/// distances de (a) et (b). Aucun chiffre n'est visé.
///
/// HASARD : aucun tirage nouveau. Les notes et leur bruit (R48) sont calculés comme d'habitude, dans le même ordre, puis
/// R113 passe devant. CE QUE R113 NE LIT PAS : le score, le temps restant, le poste, le curseur de rôle « tir » (il
/// n'agit que par la note de R41). La consigne « dernier_tiers.tirs_de_loin » et l'attribut « tir » agissent par p0.
/// R104 (la lecture d'un défenseur) ne connaît pas R113 : c'est voulu par la spécification.
///
/// LE JOURNAL : avec R113 allumée, tout geste TIRER de la Décision porte le paramètre « repli » (« oui » : retenu par
/// R113 ; « non » : retenu par sa note), que la Physique recopie dans la ligne « tir » (champ « repli », « non » pour un
/// tir forcé par une situation).
///
/// POUR L'ÉTEINDRE : <see cref="SansTirDeRepli"/> (tests), ou le nom « tir_de_repli » dans la clé « regles_eteintes »
/// d'une situation. Éteinte, ni la règle ni le paramètre « repli » n'existent : le moteur redonne les empreintes d'avant
/// R113, au bit près.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Tests et situations seulement (R113, interrupteur de non-régression) : vrai, le porteur ne tire jamais « faute de
    /// mieux », et le geste TIRER ne porte pas de « repli ». Hors du fichier de réglages ; le jeu ne le règle jamais
    /// (MoteurAgents.SansTirDeRepli).
    /// </summary>
    public bool SansTirDeRepli { get; init; }

    /// <summary>
    /// R113 : vrai si les quatre conditions sont vraies à cette décision. « details » : au même rang que chaque option, la
    /// gêne lue (fD de la conduite, f de la passe au sol), tirée de la même évaluation : rien n'est recalculé.
    /// </summary>
    private bool TirDeRepli(Scene s, List<NoteDOption> options, List<DetailDOption> details)
    {
        if (SansTirDeRepli || s.Gardien) return false;
        // Le tir n'est pas évalué (au-delà de « tir.distance_max », remise en jeu : R50) : pas de R113.
        if (!options.Exists(o => o.Option == OptionTir)) return false;
        // (a) Il a le temps : « vaut 0 » est une égalité exacte, la somme de R35 n'ayant aucun terme négatif.
        if (s.Pression != 0.0) return false;
        // (b) Il ne peut plus avancer : la conduite vers le but est fermée (fD > 0) ; écartée par R44, (b) est fausse.
        int conduite = options.FindIndex(o => o.Option == OptionConduiteBut);
        if (conduite < 0 || !(details[conduite].Fermeture is double fd && fd > 0.0)) return false;
        // (c) Personne à servir devant : une passe au sol vers un point D plus près du but que lui, à ligne ouverte, l'en empêche.
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        for (int i = 0; i < options.Count; i++)
            if (options[i].Option == OptionPasseAuSol && Distance(options[i].U, options[i].V, _longueur, 0.0) < dbut && details[i].Fermeture == 0.0)
                return false;
        // (d) Il y croit : p0 au-dessus du plancher, borne exclue.
        return ReussiteSansLaDefense(s) > _p.ProbabiliteMin;
    }

    /// <summary>
    /// R113 (d) : p0 = « tir.reussite_base » − k × dbut − « tir.perte_angle » × (1 − θ / « tir.angle_plein ») +
    /// « tir.gain_technique » × (n(tir) − 0,5), k et θ étant ceux de R40 et R41 : la réussite estimée du tir sans les termes
    /// de pression et de cône, et sans bornage. Calculée à part : la note du tir de R40 garde son expression, au bit près.
    /// </summary>
    private double ReussiteSansLaDefense(Scene s)
    {
        double dbut = Distance(s.U, s.V, _longueur, 0.0);
        double k = _p.TirPerteParMetre * (1.0 - TactiqueDeLEquipe.S(s.Equipe.Tactique.Consigne("dernier_tiers", "tirs_de_loin")) * _p.TirPartTirsDeLoin);
        double theta = AngleDuBut(s.U, s.V);
        if (theta > _p.TirAnglePlein) theta = _p.TirAnglePlein;
        return _p.TirReussiteBase - k * dbut - _p.TirPerteAngle * (1.0 - theta / _p.TirAnglePlein) + _p.TirGainTechnique * (N(s, "tir") - 0.5);
    }

    /// <summary>
    /// R42 : le geste TIRER, « vise_but » = [y ; h], y dans le repère du terrain, comme dans le journal. Avec R113 allumée,
    /// il porte aussi « repli » (« oui » ou « non »), que la Physique recopie dans la ligne « tir » ; éteinte, rien de plus.
    /// </summary>
    private Geste GesteTirer(Scene s, bool repli)
    {
        var champs = new List<Champ> { new("vise_but", Point(Y(s.Sens, s.VDuTir), _p.TirHauteurVisee)) };
        if (!SansTirDeRepli) champs.Add(new Champ(ListeDActions.ParametreRepli, Valeur.De(repli ? ListeDActions.RepliOui : ListeDActions.RepliNon)));
        return new Geste("TIRER", Valeur.Objet(champs));
    }
}

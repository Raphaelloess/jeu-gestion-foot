using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Le duel que le porteur prévoit s'il garde le ballon (lot « valeur de la possession », R166 et R167). « Contact » : le
/// pas (1 à m) où le presseur arrive à « tacle.distance », ou rien ; « Presseur » : son numéro, ou rien ; « Pdef » : la
/// chance du défenseur au contact (R83), ou rien sans contact ; « Perte » : Pdef × (1 − Pfaute) si un tacle est prévu,
/// sinon 0. Pour les tests : la photo de contact (le porteur et le défenseur tels que R83 les lit).
/// </summary>
public readonly record struct DuelPrevu(int? Contact, int? Presseur, double? Pdef, double Perte)
{
    /// <summary>p_garde = 1 − perte, sans bornage (aucun contact : 1, comme dans la Physique).</summary>
    public double PGarde => 1.0 - Perte;
    /// <summary>Vrai si le défenseur était arrivé (à l'arrêt) au contact ; rien sans contact.</summary>
    public bool? Arrive { get; init; }
    /// <summary>La photo de contact : le porteur en X(k) à la vitesse de sa course, le défenseur en Y(k) ; rien sans contact.</summary>
    public JoueurVu? PorteurAuContact { get; init; }
    public JoueurVu? DefenseurAuContact { get; init; }
}

/// <summary>
/// LE DUEL PRÉVU (lot « valeur de la possession », spécification specs/moteur-de-match/09-lot-valeur-de-la-possession.md,
/// section 2, « Le duel prévu » ; une seule fonction, lue par R166, la conduite, et par R167, l'attente).
///
/// COMPORTEMENT RÉEL REPRODUIT (P3) : un porteur ne perd le ballon en le gardant que si un défenseur l'engage et gagne le
/// duel ; le défenseur non couvert retarde, le défenseur couvert ou dernier engage (fiche tactique 05, T1 et point 3 ;
/// fiche 04, G2, G3 ; chapitre 7, « Duels et défense »). Le porteur lit donc ce que la défense fera : qui vient, jusqu'où
/// (R102), s'il tacle (R80), et avec quelle chance (R83, la formule même de la Physique, ChanceDuDuelAuSol).
/// SANS SOURCE : PV-5 (il ne connaît pas l'agressivité adverse, A = 0), PV-6 (le presseur vient à « tacle.distance » s'il
/// est couvert ou dernier, sinon à « defense.distance_cadrage »), PV-7 (sans désigné, le premier arrivé au point de
/// cadrage, avec sa réaction), PV-8 (vitesse nulle du défenseur arrivé et du porteur qui attend), PV-9 (un seul contact).
/// Aucun tirage, aucune lecture de la tactique adverse.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>
    /// Le duel prévu pour le porteur de la scène, qui suit la trajectoire X(k) = P0 + min(vitesse × 0,1 k ; « distanceMax ») ×
    /// (eu ; ev), k = 1 … m, à la vitesse constante vitesse × (eu ; ev) (une attente : vitesse nulle, X(k) = P0).
    /// 1. Le presseur D : le défenseur désigné en place sur le porteur (réaction nulle, sa vitesse de la photo vers le
    ///    porteur) ; sinon l'adversaire de champ au plus petit temps d'accès au point de cadrage (sa réaction, départ arrêté).
    ///    Jamais le gardien, jamais un éliminé (R84), jamais « exclu ». Personne : aucune perte.
    /// 2. δ_k = « tacle.distance » si D est couvert ou dernier (R102, le porteur en X(k)), sinon « defense.distance_cadrage ».
    /// 3. Pas par pas, D avance de d_k (Π, 5) vers X(k), sans s'approcher à moins de δ_k ; il est « arrivé » s'il s'arrête.
    /// 4. Contact : le premier pas où D est à « tacle.distance » ou moins de X(k), ni l'un ni l'autre dans le délai de R84.
    /// 5. Au contact, Pdef = R83 sur la photo de contact ; tacle prévu si Pdef ≥ « tacle.seuil » (A = 0) et D couvert ou
    ///    dernier. 6. Perte = Pdef × (1 − Pfaute) (R82, A = 0). Un seul contact est lu.
    /// </summary>
    private DuelPrevu PrevoirLeDuel(Scene s, double eu, double ev, double vitesse, double distanceMax, int m, JoueurVu? exclu = null)
    {
        CompteursDeLaValeurDeLaPossession.DuelsPrevus++;
        long pasJoue = s.Photo.Pas + 1;
        Projection pr = ProjectionDe(s);

        // 1. Le presseur.
        int rang = -1;
        double reaction = 0.0, v0 = 0.0;
        if (pr.Designe >= 0 && !ReferenceEquals(pr.Adversaires[pr.Designe].Joueur, exclu) && !EstElimine(pr.Adversaires[pr.Designe].Joueur, pasJoue))
        {
            rang = pr.Designe;
            v0 = VitesseVers(pr.Adversaires[rang], s.U, s.V);
        }
        else
        {
            (double ku, double kv) = PointDeCadrage(s.U, s.V);
            double plusTot = double.PositiveInfinity;
            for (int i = 0; i < pr.Adversaires.Length; i++)
            {
                AdversaireProjete a = pr.Adversaires[i];
                if (a.Joueur.EstGardien || ReferenceEquals(a.Joueur, exclu) || EstElimine(a.Joueur, pasJoue)) continue;
                double acces = AccesDe(a, ku, kv, a.Reaction);
                if (acces < plusTot) { plusTot = acces; rang = i; }
            }
            if (rang >= 0) reaction = pr.Adversaires[rang].Reaction;
        }
        if (rang < 0) return new DuelPrevu(null, null, null, 0.0);
        AdversaireProjete d = pr.Adversaires[rang];

        double yu = d.U, yv = d.V;
        double parcouru = 0.0;
        for (int k = 1; k <= m; k++)
        {
            double avance = vitesse * DureeDuPas * k;
            if (avance > distanceMax) avance = distanceMax;
            double xu = s.U + avance * eu, xv = s.V + avance * ev;
            JoueurVu porteurEnX = s.Porteur with { X = X(s.Sens, xu), Y = Y(s.Sens, xv), Vx = s.Sens * vitesse * eu, Vy = -s.Sens * vitesse * ev };

            // 2. Jusqu'où il vient (R102, lue sur la photo, le porteur en X(k)).
            bool couvert = CouvertOuDernier(s.Photo, d.Joueur, porteurEnX);
            double delta = couvert ? _duels.TacleDistance : _d.DistanceCadrage;

            // 3. Son pas.
            double jusquIci = Course(reaction, v0, d.Acceleration, d.VitesseMax, DureeDuPas * k);
            double dk = jusquIci - parcouru;
            parcouru = jusquIci;
            double g = Distance(xu, xv, yu, yv);
            double pas, reste;
            bool arrive;
            if (g - delta <= 0.0) { pas = 0.0; reste = g; arrive = dk > 0.0; }
            else if (g - delta < dk) { pas = g - delta; reste = delta; arrive = true; }
            else { pas = dk; reste = g - dk; arrive = false; }
            double du = 0.0, dv = 0.0;
            if (g > 0.0) { du = (xu - yu) / g; dv = (xv - yv) / g; }
            yu += pas * du;
            yv += pas * dv;

            // 4. Le contact.
            long pasDuContact = pasJoue + k;
            if (!(reste <= _duels.TacleDistance) || DansLeDelai(s.Porteur, pasDuContact) || DansLeDelai(d.Joueur, pasDuContact) || EstElimine(d.Joueur, pasDuContact))
                continue;

            // 5. La photo de contact et la chance du duel (R83, la fonction de la Physique).
            double vd = arrive ? 0.0 : dk / DureeDuPas;
            JoueurVu defenseurEnY = d.Joueur with { X = X(s.Sens, yu), Y = Y(s.Sens, yv), Vx = s.Sens * vd * du, Vy = -s.Sens * vd * dv };
            EstimationDuDuel estimation = _duels.Chance.Estimer(s.Photo, porteurEnX, defenseurEnY);
            double pdef = estimation.ChanceDuDefenseur;
            double perte = 0.0;
            if (pdef >= _duels.TacleSeuil && couvert)
            {
                // 6. R82, A = 0 : une faute laisse le ballon à l'équipe du porteur.
                double pfaute = Maths.Borner(_possession.FauteBase + (estimation.Angle == EstimationDuDuel.DeDos ? _possession.FautePartDos : 0.0),
                    _possession.FauteMin, _possession.FauteMax);
                perte = pdef * (1.0 - pfaute);
            }
            return new DuelPrevu(k, d.Joueur.Numero, pdef, perte) { Arrive = arrive, PorteurAuContact = porteurEnX, DefenseurAuContact = defenseurEnY };
        }
        return new DuelPrevu(null, d.Joueur.Numero, null, 0.0);
    }

    /// <summary>R166 : le duel prévu d'une conduite du porteur de la scène dans la direction (cu ; cv), de longueur 1 : v_c = « conduite.part_vitesse » × sa vitesse maximale, sur « conduite.distance », m = plafond(t_D / 0,1).</summary>
    private DuelPrevu DuelDeLaConduite(Scene s, double cu, double cv)
    {
        double vc = _valeur.PartVitesseDeConduite * _modeleDuTir.VitesseMaximale(s.Porteur);
        if (!(vc > 0.0)) return new DuelPrevu(null, null, null, 0.0);
        // Le nombre de pas entiers qui couvre t_D (à 10⁻⁹ pas près), sans la fonction du langage (résultat égal sur toute machine).
        double pas = _p.ConduiteDistance / vc / DureeDuPas - 1e-9;
        int m = (int)pas;
        if (m < pas) m++;
        return PrevoirLeDuel(s, cu, cv, vc, _p.ConduiteDistance, m);
    }

    /// <summary>R167 : le duel prévu d'une attente : le porteur reste en P0, à l'arrêt, pendant « decision.periode » pas.</summary>
    private DuelPrevu DuelDeLAttente(Scene s) => PrevoirLeDuel(s, 0.0, 0.0, 0.0, 0.0, (int)_p.Periode);

    /// <summary>Tests (S112, S113) : le duel prévu d'une conduite du porteur vers le but (« versLeBut ») ou d'une attente, sur cette photo.</summary>
    public DuelPrevu DuelPrevuPour(PhotoDeLInstant photo, JoueurVu porteur, bool conduiteVersLeBut)
    {
        Preparer(photo);
        Scene s = Regarder(photo, porteur);
        if (!conduiteVersLeBut) return DuelDeLAttente(s);
        (double bu, double bv) = VersLeBut(s.U, s.V);
        return DuelDeLaConduite(s, bu, bv);
    }
}

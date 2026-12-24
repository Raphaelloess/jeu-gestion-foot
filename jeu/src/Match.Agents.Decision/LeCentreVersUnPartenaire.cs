using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// R177, « le centre vise un partenaire » (lot « jeu ouvert » du 2026-12-22 ; spécification
/// specs/moteur-de-match/11-lot-jeu-ouvert.md, section 3). ÉTEINTE DANS LE JEU ; sans effet sans R146 (le centre sur
/// l'aile libre, dans le dernier tiers).
///
/// COMPORTEMENT RÉEL REPRODUIT : un centre est adressé à un joueur qui attaque la surface, pas à un point fixe devant le
/// but ; s'il n'y a personne dans la surface, on ne centre pas (spécification, section 2).
///
/// LA RÈGLE. La condition de R146, 1 (aile, dernier tiers) ne change pas.
/// 1. Candidats : chaque partenaire J de champ, vu (R33), en jeu (R37), dont le point visé Z_J (le point D de R38 : sa
///    place plus sa course pendant la passe) est dans la surface adverse (u ≥ L − 16,5 ; |v| ≤ 20,16) et sur le terrain.
///    L'option reste UNE SEULE (« centre », deux tirages, même rang dans R32) : le meilleur candidat, au plus petit numéro
///    à égalité. Aucun candidat : pas d'option centre (aucun tirage).
/// 2. p = p_vol × p_contact. p_vol = bornerP(« passe.lobee_reussite_base » − « passe.lobee_perte_par_metre » × d −
///    « passe.perte_pression » × π(P0) + technique) : R38 sans son terme de réception. p_contact : A = les adversaires de
///    champ qui, avec leur réaction et leur course de 2.2f (départ arrêté), peuvent être à « duel_aerien.rayon » de Z_J au
///    temps du vol (d / « passe.lobee_vitesse ») ; A vide : 1 ; sinon la chance de R85 (<see cref="ChanceDuDuelAerien"/>,
///    l'exemplaire que la Physique tire) contre celui de A à la plus haute portée (à égalité, le plus petit numéro).
///    Gardien adverse : 0 s'il peut être sur Z_J avant le ballon (LECTURE signalée : « si la Physique lui donnerait ce
///    ballon avant J » est lu « il atteint Z_J, à « controle.rayon » près, avant la fin du vol, avec sa réaction et sa
///    course »).
/// 3. Q = la valeur de la remise de R146, 3 avec J1 = J (R178, la tête au but, n'est pas codée : c_tete n'entre pas).
/// 4. Note = p × Q − w × (1 − p) × Qadv(Z_J) + la préférence « centre », w étant celui des passes. Le geste CENTRER porte
///    « point_vise » = Z_J.
/// 5. Le centre est aussi une suite de S_k (R164) : si le lieu du joueur imaginé remplit R146, 1, son centre s'ajoute à
///    ses passes, sans préférence (ValeurDeLaPossession.cs, LaMeilleureSuite).
/// SANS SOURCE : J11-3 (la réussite d'une passe lobée appliquée au centre).
/// LOT 18 (R219, éteinte dans le jeu ; LaValeurDuCentre.cs) : allumée, les points 2 et 3 sont remplacés ensemble : p est la
/// somme sur les vols possibles (p_tête + p_pied + p_autre), Q ce que fera celui qui reçoit ; les candidats (1), la note
/// (4, avec les quatre parts) et la suite (5) ne changent pas de place.
/// Aucun tirage nouveau, aucun réglage nouveau.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R85 : la chance du duel aérien, l'exemplaire de l'état commun, que la Physique tire.</summary>
    private readonly ChanceDuDuelAerien _chanceDuDuelAerien;

    /// <summary>Un centre évalué vers un partenaire : lui, son point visé, les deux parts de la réussite, la note sans préférence, le détail.</summary>
    private sealed record CentreEvalue(JoueurVu Joueur, double U, double V, double P, double PVol, double PContact, double Note, ValeurNotee Valeur);

    /// <summary>R146, 1 : le lieu (u ; v) est sur l'aile, dans le dernier tiers.</summary>
    private bool SurLAileDansLeDernierTiers(double u, double v) => Maths.Absolu(v) >= _p.CentreLargeurMin && _longueur - u <= _longueur / 3.0;

    /// <summary>
    /// R177, 1 à 4, sans la préférence : le meilleur centre du porteur de la scène vers un partenaire, ou rien sans
    /// candidat. « compter » : les compteurs (e), pour l'option du porteur seulement (pas pour les suites imaginées).
    /// </summary>
    private CentreEvalue? CentreVersUnPartenaire(Scene s, double w, double technique, bool compter)
    {
        CentreEvalue? meilleur = null;
        int candidats = 0;
        // R219 (lot 18, éteinte dans le jeu) : p et Q du centre sont remplacés ENSEMBLE (LaValeurDuCentre.cs) ; p_vol et p_contact ne sont plus lus.
        bool selonR219 = ValeurDuCentreLue;
        double limite = selonR219 ? LimiteDuHorsJeuDeLaPasse(s) : 0.0;
        // CiblesDesPasses range les partenaires par numéro croissant : « > » garde le plus petit numéro à égalité.
        foreach ((JoueurVu j, double ju, double jv, double zu, double zv, double d) in CiblesDesPasses(s))
        {
            if (j.EstGardien) continue;
            if (!(zu >= _longueur - ModeleDuTir.ProfondeurDeLaSurface && zu <= _longueur && Maths.Absolu(zv) <= ModeleDuTir.DemiLargeurDeLaSurface)) continue;
            candidats++;
            if (selonR219)
            {
                (double pLu, double noteLue, ValeurNotee valeurLue) = NoterLeCentreSelonR219(s, j, ju, jv, zu, zv, d, w, limite);
                if (meilleur == null || noteLue > meilleur.Note) meilleur = new CentreEvalue(j, zu, zv, pLu, double.NaN, double.NaN, noteLue, valeurLue);
                continue;
            }
            double pVol = BornerP(_p.LobeeReussiteBase - _p.LobeePerteParMetre * d - _p.PassePertePression * s.Pression + technique);
            double pContact = ChanceDuPremierContact(s, j, zu, zv, d / _valeur.LobeeVitesse);
            double p = pVol * pContact;
            double qadv = ValeurDeLaPerte(s, zu, zv);
            ValeurNotee valeur = ValeurDeLaRemise(s, zu, zv, qadv, (j, ju, jv)) with { CentreVers = j.Numero, ReussiteDuVol = pVol, ReussiteDuContact = pContact };
            double note = p * valeur.Q - w * (1.0 - p) * qadv;
            if (meilleur == null || note > meilleur.Note) meilleur = new CentreEvalue(j, zu, zv, p, pVol, pContact, note, valeur);
        }
        if (compter)
        {
            CompteursDuJeuOuvert c = CompteursDuJeuOuvert;
            c.CentresEvalues++;
            c.CandidatsDesCentres += candidats;
            if (meilleur == null) c.CentresSansCandidat++;
        }
        return meilleur;
    }

    /// <summary>
    /// R177, 2, p_contact : la chance que le partenaire « j » gagne le premier contact en Z, le ballon y arrivant au temps
    /// « tVol ». Tests : c'est la chance que la Physique tire pour ce duel (R85), au bit près.
    /// </summary>
    public double ChanceDuPremierContact(PhotoDeLInstant photo, JoueurVu porteur, JoueurVu j, double zu, double zv, double tVol) =>
        ChanceDuPremierContact(Regarder(photo, porteur), j, zu, zv, tVol);

    private double ChanceDuPremierContact(Scene s, JoueurVu j, double zu, double zv, double tVol)
    {
        JoueurVu? rival = null;
        double porteeDuRival = double.NegativeInfinity;
        int rang = -1;
        foreach (JoueurVu a in s.Photo.Joueurs)
        {
            if (a.Equipe == s.Equipe.Nom) continue;
            rang++;
            AdversaireDeLaLigne lu = s.AdversairesDeLaLigne[rang];
            double distance = Distance(lu.U, lu.V, zu, zv);
            if (a.EstGardien)
            {
                // Le gardien qui peut être sur Z avant le ballon le prend : le centre est perdu.
                double ecart = distance - _d.ControleRayon;
                if (TempsDeCourse(ecart > 0.0 ? ecart : 0.0, lu.Reaction, 0.0, lu.Acceleration, lu.VitesseMax) <= tVol) return 0.0;
                continue;
            }
            double reste = distance - _chanceDuDuelAerien.Rayon;
            if (!(TempsDeCourse(reste > 0.0 ? reste : 0.0, lu.Reaction, 0.0, lu.Acceleration, lu.VitesseMax) <= tVol)) continue;
            double portee = _chanceDuDuelAerien.Portee(a);
            if (portee > porteeDuRival) { porteeDuRival = portee; rival = a; }
        }
        if (rival == null) return 1.0;
        // R85 donne la chance du joueur de l'équipe A ; celle du joueur de B est son complément.
        return j.Equipe == "A" ? _chanceDuDuelAerien.Chance(j, rival) : 1.0 - _chanceDuDuelAerien.Chance(rival, j);
    }
}

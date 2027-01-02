using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// R138, 2 (chantier 2 de l'audit du 2026-12-20) : LE GARDIEN SORT sur un ballon libre qu'il atteint le premier dans sa
/// surface. Spécification : specs/moteur-de-match/05-chantier-2-tir-et-gardien.md.
///
/// COMPORTEMENT RÉEL REPRODUIT (fiche recherche/tactique/10, G7 et G8) : sur un ballon en profondeur, un gardien sort
/// franchement s'il est sûr d'y être le premier, sinon il tient sa place ; jamais entre les deux. Aucun chiffre n'est visé.
/// SANS SOURCE : point C2-25 (sortie seulement s'il est le premier, sans marge).
///
/// POURQUOI ICI : le « temps d'accès de R57 » est un calcul de la Physique (la course au ballon), sur l'état du pas. La
/// Décision donne au gardien sa cible de « tenir » (R136, R137, ou R68) ; la Physique la remplace quand il sort, comme
/// elle remplace celle d'un joueur de champ envoyé au ballon. « Fermer » (R138, 1) est dans la Décision.
///
/// LECTURE RETENUE (la spécification ne tranche pas ; relecture, point 3) : on compare les PAS où le ballon atteint le
/// point d'accès de chacun.
/// - Ballon au sol en mouvement : le point d'accès de R57 (variante 2.1e), le premier point de la trajectoire prévue où
///   le joueur est là, en attaque ou en attente. Un adversaire dont la réaction n'est pas écoulée part après les pas qui
///   lui restent. Le gardien sort si son pas est strictement plus petit que celui de chaque adversaire.
/// - Ballon à l'arrêt, ou en l'air : le point est le même pour tous (le ballon, ou son point de chute) ; on compare les
///   temps d'accès de R57 (réaction restante + durée de course, départ arrêté).
/// Dans les trois cas : le point est dans sa surface de réparation (loi 12), sa propre réaction est écoulée (R57 : un
/// joueur ne change de cible qu'ensuite), le ballon n'est ni un tir ni une passe de son équipe. Rien n'est gardé d'un
/// pas à l'autre : la règle est relue à chaque pas, et le gardien revient à « tenir » dès qu'elle est fausse.
/// La prise est celle de R70, inchangée. Aucun tirage.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>R138 : vrai, le gardien sort sur un ballon libre qu'il atteint le premier dans sa surface. Faux (le jeu) : il tient toujours. Hors du fichier de réglages ; le moteur le règle.</summary>
    public bool AvecGardienSortOuTient { get; set; }

    /// <summary>
    /// La trajectoire prévue d'un ballon au sol en mouvement, pas par pas, jusqu'à l'arrêt ou la sortie (R57) :
    /// points[k − 1] est le point où le ballon est k pas après l'état du pas. « versLaSortie » : le dernier point est celui
    /// où il sort du terrain. Un seul exemplaire, lu par la course au ballon et par la sortie du gardien.
    /// </summary>
    private List<(double X, double Y)> PointsPrevusAuSol(EtatDuMatch etat, Vol ballon, out bool versLaSortie)
    {
        var points = new List<(double X, double Y)>();
        versLaSortie = false;
        Vol v = ballon;
        for (int k = 1; k <= PasPrevusMax && !v.ALArret; k++)
        {
            Vol suivant = Avancer(v, DureeDuPas, null);
            if (ChercherLaSortie(etat.Longueur, etat.Largeur, v.X, v.Y, suivant.X, suivant.Y) is (_, double sx, double sy, _))
            {
                points.Add((sx, sy));
                versLaSortie = true;
                break;
            }
            points.Add((suivant.X, suivant.Y));
            v = suivant;
        }
        return points;
    }

    /// <summary>
    /// R57 sans mémoire : le premier point Q_k de la trajectoire prévue (k ≥ 1) où ce joueur est là, parti de sa place de
    /// la photo après « attente » pas (sa réaction qui reste), en attaque ou en attente. Rend k, le point, et si seule la
    /// course sans freinage l'y met. Ne touche ni l'état ni les points gardés par la course au ballon.
    /// </summary>
    private (int K, double X, double Y, bool EnAttaque)? AccesSansMemoire(EtatDuMatch etat, JoueurVu vu, Vol ballon, List<(double X, double Y)> points, int attente)
    {
        LimitesDeCourse limites = LimitesDe(vu);
        double vitesseBornee = limites.VitesseDeDepart, porteeBornee = 0.0;
        for (int k = attente + 1; k <= points.Count; k++)
        {
            double portee = PorteeResserree(limites, ref vitesseBornee, ref porteeBornee);
            (double x, double y) = points[k - 1];
            (double X, double Y) debut = k == 1 ? (ballon.X, ballon.Y) : points[k - 2];
            bool la = LaEnAttaque(etat, vu, limites, portee, x, y, debut.X, debut.Y, k - attente);
            int? nAttente = NAttente(etat, vu, limites, portee, x, y, k - attente);
            if (EstUnPointDAcces(la, nAttente)) return (k, x, y, nAttente == null);
        }
        return null;
    }

    /// <summary>Loi 12 : le point est dans la surface de réparation du but que ce gardien garde (16,5 m de profondeur, 20,16 m de part et d'autre de l'axe), bords compris.</summary>
    private bool DansSaSurface(EtatDuMatch etat, JoueurVu gardien, double x, double y)
    {
        // Le but qu'il garde est à l'opposé du sens d'attaque de son équipe.
        double profondeur = SensDe(gardien.Equipe) * x + etat.Longueur / 2.0;
        return profondeur >= 0.0 && profondeur <= ModeleDuTir.ProfondeurDeLaSurface && Maths.Absolu(y) <= ModeleDuTir.DemiLargeurDeLaSurface;
    }

    /// <summary>
    /// R138, 2 : après la course au ballon de R57, remplace la cible de chaque gardien qui sort. Appelée seulement quand le
    /// ballon est libre et n'est pas un tir (un tir ne se prend pas : son seul geste est l'arrêt, R69, R135).
    /// </summary>
    private void SortirLeGardien(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements)
    {
        if (!AvecGardienSortOuTient) return;
        int n = photo.Joueurs.Count;
        long pasEcoules = PasEcoulesDepuis(etat.Pas, _pasDeLaTrajectoire);
        Vol ballon = VolDe(photo.Ballon, etat.Ballon.Retombees);
        List<(double X, double Y)>? points = null;
        for (int g = 0; g < n; g++)
        {
            JoueurVu gardien = photo.Joueurs[g];
            if (!gardien.EstGardien || !Decide(intentions[g]) || deplacements[g] == null) continue;
            // Ni une passe de son équipe (une frappe en cours d'un partenaire, ou la sienne) ; le tir est écarté par l'appelant.
            // Lot 63 (R296, éteinte dans le jeu) : sauf un ballon en l'air, que R296 juge aussi quand il va dans son propre but (plus bas).
            bool laSienne = _frappe != null && _frappe.Passeur.Equipe == gardien.Equipe;
            if (laSienne && !(Lot63.LeGardienVaSurLeBallonQuiEntre && ballon.EnLAir)) continue;
            // R57 : il ne change de cible qu'une fois sa réaction écoulée.
            if (ResteDeReaction(gardien, pasEcoules) > 0.0) continue;

            bool AdversaireQuiCourt(int i) => photo.Joueurs[i].Equipe != gardien.Equipe && Decide(intentions[i]);
            double Temps(JoueurVu j, double x, double y) =>
                ResteDeReaction(j, pasEcoules) + DureeDeCourse(PlusGrand(0.0, Distance(j.X, j.Y, x, y) - _controleRayon), AccelerationMaximale(j), VitesseMaximale(j));
            // Le premier au point commun (ballon à l'arrêt, point de chute) : son temps strictement plus petit que celui de chaque adversaire.
            bool PremierAuPoint(double x, double y)
            {
                double sien = Temps(gardien, x, y);
                for (int i = 0; i < n; i++)
                    if (AdversaireQuiCourt(i) && Temps(photo.Joueurs[i], x, y) <= sien) return false;
                return true;
            }

            if (ballon.ALArret)
            {
                if (DansSaSurface(etat, gardien, ballon.X, ballon.Y) && PremierAuPoint(ballon.X, ballon.Y))
                    deplacements[g] = new Deplacement(ballon.X, ballon.Y, 1.0, ModeleDuTir.MotifSortieDuGardien);
                continue;
            }
            if (ballon.EnLAir)
            {
                // Le point de chute (R57). Un ballon qui sort du terrain avant de retomber n'a pas de point d'accès dans la surface.
                double vol = (ballon.Vz + Maths.Racine(ballon.Vz * ballon.Vz + 2.0 * _gravite * PlusGrand(ballon.Hauteur, 0.0))) / _gravite;
                double chuteX = ballon.X + ballon.Vx * vol, chuteY = ballon.Y + ballon.Vy * vol;
                if (ChercherLaSortie(etat.Longueur, etat.Largeur, ballon.X, ballon.Y, chuteX, chuteY) is (string ligne, double sx, double sy, double part))
                {
                    // Lot 63 (R296, éteinte dans le jeu) : un ballon en l'air qui passe la ligne de son but dans le cadre : le gardien va à ce point de la ligne (LeLot63.cs).
                    if (PointOuLeBallonEntreDansLeBut(gardien, ballon, vol, (ligne, sx, sy, part)) is (double ix, double iy))
                        deplacements[g] = new Deplacement(ix, iy, 1.0, ModeleDuTir.MotifSortieDuGardien, SansFreinage: true);
                    continue;
                }
                if (laSienne) continue;
                if (DansSaSurface(etat, gardien, chuteX, chuteY) && PremierAuPoint(chuteX, chuteY))
                    deplacements[g] = new Deplacement(chuteX, chuteY, 1.0, ModeleDuTir.MotifSortieDuGardien);
                continue;
            }

            // Ballon au sol en mouvement : le pas où le ballon est au point d'accès de chacun.
            points ??= PointsPrevusAuSol(etat, ballon, out _);
            if (AccesSansMemoire(etat, gardien, ballon, points, 0) is not (int k, double qx, double qy, bool enAttaque)) continue;
            if (!DansSaSurface(etat, gardien, qx, qy)) continue;
            bool premier = true;
            for (int i = 0; i < n && premier; i++)
            {
                if (!AdversaireQuiCourt(i)) continue;
                int attente = (int)TempsDeReaction.EnPas(ResteDeReaction(photo.Joueurs[i], pasEcoules), DureeDuPas);
                // Un adversaire ne compte que s'il a un point d'accès au pas k ou avant : inutile de chercher plus loin.
                if (attente >= k) continue;
                if (AccesSansMemoire(etat, photo.Joueurs[i], ballon, points.GetRange(0, k), attente) != null) premier = false;
            }
            // Sans freinage quand seule la course en attaque l'y met ; sinon il s'y pose et attend le ballon (R57, variante 2.1e).
            if (premier) deplacements[g] = new Deplacement(qx, qy, 1.0, ModeleDuTir.MotifSortieDuGardien, SansFreinage: enAttaque);
        }
    }
}

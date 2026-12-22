using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 13 « le gardien au moment du tir » du 2026-12-22 (R193 à R195 ; spécification
/// specs/moteur-de-match/13-lot-gardien-au-tir.md), côté Décision. TOUTES ÉTEINTES DANS LE JEU : un interrupteur par règle
/// (<see cref="InterrupteursDuLot13"/>), éteint = le code d'avant, au bit près. AUCUNE valeur de réglage nouvelle.
///
/// COMPORTEMENTS RÉELS REPRODUITS (spécification, section 2) : face au tireur, un gardien est le plus souvent debout, en
/// position (arXiv 2202.12259, 172 cas sur 409 ; fiche recherche/tactique/12, G1, G2) ; si l'attaquant contrôle bien, il
/// garde sa position (FIFA, UEFA ; fiche 10 §2) ; il choisit entre défendre le but et défendre l'espace. Aucun chiffre n'est
/// visé. SANS SOURCE : L13-1 (il part dès la passe, sans temps de réaction, et sait qui la recevra), L13-2 (le compromis
/// entre le tir et la passe, le plus grand danger comme critère, les lignes fermées ignorées, le tir de référence), L13-3
/// (les pas chassés à moins d'un plongeon de sa place).
///
/// Où chaque règle est écrite :
/// - R193, il va où la passe arrive : ce fichier (<see cref="CibleDuGardienAuTir"/>) : pendant le vol d'une passe attendue
///   de l'autre équipe (<see cref="LaPasseAttendue"/>, qui se calcule même si R126 est éteinte), le ballon que lit le
///   gardien est le point de rencontre W, relu à chaque pas sur le vrai ballon ;
/// - R194, il ne s'avance pas plus que la passe suivante ne le permet : ce fichier (<see cref="AvanceeQuiGardeLaPasse"/>) :
///   neuf avancées de « gardien.avancee_tir » au plafond de R137 et R163 ; pour chacune, le but qu'il laisse ouvert au tir
///   immédiat et à chaque passe suivante ; il prend celle dont le plus grand danger est le plus petit (à égalité, la plus
///   grande) ;
/// - R195, il se pose avant la frappe : ce fichier (<see cref="AllureDuGardienPose"/>) : seule son allure change ;
/// - R196 (pris à contre-pied) est dans ModeleDuTir.cs ; R197 (la mi-temps efface les suites d'un duel) dans la boucle du
///   match (MoteurAgents.JouerLeMatch).
/// R138, 1 (fermer) garde la priorité et son allure 1 ; R138, 2 (sortir) reste dans la Physique. La défense projetée du
/// porteur (ValeurDuJeu.cs, l'autre appel de CibleSurLaBissectrice) ne change pas : le porteur ne devine pas ce calcul.
///
/// HASARD : aucun tirage. MÉMOIRE : aucune pour les règles (tout se relit sur la photo) ; les compteurs, eux, retiennent
/// d'un pas à l'autre la passe en vol, pour dire à quel pas elle arrive. MIROIR : tout est écrit dans le repère du but gardé
/// (profondeur depuis la ligne ; largeur y du terrain, poteaux en ±3,66).
///
/// LECTURES SIGNALÉES AU RAPPORT (la spécification ne les tranche pas mot pour mot) :
/// - R193 et R194 ne jouent pas à la mise en place (R194, 6 le dit pour elle ; R193 : le ballon y est mort ou posé) ;
/// - R194, « ballon tenu par un adversaire » : tout ballon tenu, le tireur d'une remise compris (il n'y a alors pas de
///   hors-jeu sur une touche ou un six mètres, comme pour le passeur) ; R195, 2 de même ;
/// - R194, 4 : le partenaire X est lu à sa place de la photo ; pendant une passe attendue, P est le receveur et les
///   partenaires sont tous les autres joueurs de champ de son équipe, le passeur compris ;
/// - R195, 1 : « w » est la grandeur de sa vitesse sur la photo (pas seulement sa composante en largeur).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    private readonly InterrupteursDuLot13 _lot13 = InterrupteursDuLot13.Eteints;

    /// <summary>Les interrupteurs du lot 13, tels que le moteur les règle. Tous éteints dans le jeu. R196 règle le modèle du tir de la Décision.</summary>
    public InterrupteursDuLot13 Lot13
    {
        get => _lot13;
        init
        {
            _lot13 = value;
            value.Regler(_modeleDuTir);
        }
    }

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Physique, si le moteur le donne).</summary>
    public CompteursDuLot13 CompteursDuLot13 { get; init; } = new();

    /// <summary>R193 joue : son interrupteur, avec R136 (la bissectrice) et R157 (entre ses poteaux) ; sans elles, sans effet.</summary>
    private bool GardienQuiSuitLaPasse => _lot13.GardienQuiSuitLaPasse && TirEtGardien.GardienSurLaBissectrice && DefenseCollective.GardienEntreSesPoteaux;

    /// <summary>R194 joue : son interrupteur, avec R163 (qui ne joue elle-même qu'avec R136 et R157) ; sans elle, sans effet.</summary>
    private bool GardienQuiGardeLaPasse => _lot13.GardienQuiGardeLaPasse && _correctionsDuDiagnostic.GardienQuiFermeLAngle
        && TirEtGardien.GardienSurLaBissectrice && DefenseCollective.GardienEntreSesPoteaux;

    /// <summary>R195 joue : son interrupteur, avec R193 ; sans elle, sans effet.</summary>
    private bool GardienPose => _lot13.GardienPose && GardienQuiSuitLaPasse;

    /// <summary>Vrai si une règle du lot change la cible ou l'allure du gardien qui « tient » (R193, R194 ou R195 joue).</summary>
    private bool GardienAuTir => GardienQuiSuitLaPasse || GardienQuiGardeLaPasse || GardienPose;

    /// <summary>« À portée de tir » (notations de la spécification) : à « tir.distance_max » ou moins du centre du but gardé (repère du but).</summary>
    private bool APorteeDeTir(double profondeur, double y) => Maths.Racine(profondeur * profondeur + y * y) <= _modeleDuTir.DistanceMaxDuTir;

    /// <summary>Ce que les compteurs (c) et (d) lisent du calcul du pas pour le gardien d'une équipe (hors journal ; aucune règle ne le lit).</summary>
    private sealed class GardienDuPas
    {
        public int RangDeLAvancee = -1;
        public double Avancee, Plafond;
        public bool LaPasseDecide, SansDanger, Freine, PasChasses;
    }

    private readonly GardienDuPas?[] _gardienDuPas = new GardienDuPas?[2];

    /// <summary>Compteur (d) : par équipe qui défend, la passe attendue du pas d'avant dont le point de rencontre était à portée de tir (le numéro du receveur), ou rien.</summary>
    private readonly int?[] _receveurAttenduAvant = new int?[2];

    /// <summary>Le bilan du pas est celui du dernier calcul des cibles (elles peuvent être refaites après une lecture, R104).</summary>
    private void OublierLeGardienDuPas()
    {
        _gardienDuPas[0] = null;
        _gardienDuPas[1] = null;
    }

    // ------------------------------------------------------------------ la cible et l'allure du gardien qui « tient »

    /// <summary>
    /// La cible « tenir » du gardien « g » quand une règle du lot joue, dans l'ordre de la spécification : le ballon lu
    /// (R193), l'avancée (R194), la cible (R157, avec R137 et R163), l'allure (R195). « allureDeBase » : celle d'avant
    /// (« gardien_provisoire.allure »). (ballonX ; ballonY) : le ballon lu par R66. Jamais à la mise en place.
    /// </summary>
    private Cible CibleDuGardienAuTir(PhotoDeLInstant photo, JoueurVu g, double ballonX, double ballonY, double allureDeBase)
    {
        int sens = photo.SensDe(g.Equipe);
        double Profondeur(double x) => sens * x + _longueur / 2.0;
        double EnX(double profondeur) => sens * (profondeur - _longueur / 2.0);
        GardienDuPas bilan = _gardienDuPas[Rang(g.Equipe)] = new GardienDuPas();

        // R193 : pendant la passe attendue de l'autre équipe, le ballon lu est W. Passe déviée ou coupée : plus de passe
        // attendue sur la photo, il relit le vrai ballon.
        PasseAttendue? passe = GardienQuiSuitLaPasse && LaPasseAttendue(photo) is PasseAttendue p && p.EquipeQuiDefend == g.Equipe ? p : null;
        double zx = passe?.Wx ?? ballonX, zy = passe?.Wy ?? ballonY;
        double profondeur = Profondeur(zx);
        double rp = PorteeDePlongeonDe(g);

        // R194 : Z est le ballon tenu par un adversaire P, ou W (P est alors le receveur). Sinon, ou ballon sur la ligne de
        // but ou derrière : l'avancée de R137 et R163, comme avant.
        JoueurVu? porteur = passe != null ? passe.Receveur
            : photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur is string equipe && equipe != g.Equipe
                ? Chercher(photo, equipe, photo.Ballon.NumeroDuPorteur) : null;
        (double cp, double cy) = GardienQuiGardeLaPasse && porteur != null && profondeur > 0.0
            ? CibleSurLaBissectrice(profondeur, zy, rp, AvanceeQuiGardeLaPasse(photo, g, porteur, sens, profondeur, zy, rp, passe == null, bilan))
            : CibleSurLaBissectrice(profondeur, zy, rp);
        double cx = EnX(cp);

        double allure = GardienPose ? AllureDuGardienPose(photo, g, passe, sens, cx, cy, rp, allureDeBase, bilan) : allureDeBase;
        return new Cible(cx, cy, allure, MotifGardien);
    }

    // ------------------------------------------------------------------ R194 : il ne s'avance pas plus que la passe suivante ne le permet

    /// <summary>
    /// R194, 2 : le but ouvert O(G ; Y), gardien en G = (gp ; gy), tireur en Y = (yp ; yy), repère du but gardé. Pour chaque
    /// poteau, dans le plan du gardien (la parallèle à la ligne de but qui passe par G) : e, l'écart en largeur entre G et la
    /// droite Y–poteau ; t, la distance de Y à ce point / v_réf ; C(t), la couverture de R135, 4 avec ses propres attributs
    /// (demandée au modèle du tir). O = le plus grand des deux (e − C(t)), ramené à 0 s'il est négatif. Y à la profondeur de
    /// G ou plus près de la ligne : 0.
    /// </summary>
    public double ButOuvert(JoueurVu g, double gp, double gy, double yp, double yy)
    {
        if (!(yp > gp)) return 0.0;
        double vitesse = _modeleDuTir.VitesseDeReferenceDuTir;
        double ouvert = 0.0;
        for (int cote = -1; cote <= 1; cote += 2)
        {
            double poteau = cote * ModeleDuTir.DemiLargeurDuBut;
            // La droite Y–poteau à la profondeur du gardien.
            double v = poteau + (yy - poteau) * gp / yp;
            double e = Maths.Absolu(v - gy);
            double t = Maths.Racine((yp - gp) * (yp - gp) + (yy - v) * (yy - v)) / vitesse;
            double o = e - _modeleDuTir.CouvertureDe(g, t);
            if (o > ouvert) ouvert = o;
        }
        return ouvert;
    }

    /// <summary>
    /// R194, 4 : le trajet possible du gardien en « temps » secondes, départ et arrivée arrêtés, avec κ = 1/acc + 1/f :
    /// T² / (2κ) si T / κ ≤ m (il n'atteint pas sa vitesse maximale), sinon m × (T − m × κ / 2). acc ou f nul : 0.
    /// </summary>
    public double TrajetPossible(JoueurVu g, double temps)
    {
        double m = _modeleDuTir.VitesseMaximale(g), acc = _modeleDuTir.AccelerationMaximale(g), f = _modeleDuTir.FreinageMaximal(g);
        if (!(acc > 0.0) || !(f > 0.0) || !(temps > 0.0)) return 0.0;
        double kappa = 1.0 / acc + 1.0 / f;
        return temps / kappa <= m ? temps * temps / (2.0 * kappa) : m * (temps - m * kappa / 2.0);
    }

    /// <summary>
    /// R194, 4 : les partenaires de champ du porteur à qui une passe suivante peut aller, pour un ballon lu en Z =
    /// (profondeur ; zy) : à portée de tir du but gardé et pas hors-jeu (la limite du passeur, la passe partant de Z ; pas de
    /// hors-jeu sur une touche ou un six mètres, ni avec moins de deux défenseurs). Pour chacun : sa place (repère du but),
    /// le temps de la passe T = |ZX| / « passe.vitesse_estimee », et le plafond de l'avancée pour un ballon chez lui.
    /// </summary>
    private List<(double P, double Y, double Temps, double Plafond)> PartenairesAGarder(PhotoDeLInstant photo, JoueurVu g, JoueurVu porteur, int sens,
        double profondeur, double zy, double rp, bool ballonTenu)
    {
        int sensP = -sens;
        bool sansHorsJeu = ballonTenu && photo.RemiseAJouer is RemiseAJouerVue r && r.Sorte is RemiseTouche or RemiseSixMetres;
        double limite = LimiteDuHorsJeuDeLaPasse(_longueur - profondeur, sansHorsJeu, photo.Joueurs.Where(j => j.Equipe == g.Equipe).Select(j => U(sensP, j.X)));
        var partenaires = new List<(double P, double Y, double Temps, double Plafond)>();
        foreach (JoueurVu x in photo.Joueurs)
        {
            if (x.Equipe != porteur.Equipe || x.EstGardien || x.Numero == porteur.Numero) continue;
            double xp = sens * x.X + _longueur / 2.0;
            if (!(xp > 0.0) || !APorteeDeTir(xp, x.Y) || U(sensP, x.X) > limite) continue;
            double temps = Maths.Racine((xp - profondeur) * (xp - profondeur) + (x.Y - zy) * (x.Y - zy)) / _modeleDuTir.VitesseEstimeeDeLaPasse;
            partenaires.Add((xp, x.Y, temps, PlafondDeLAvancee(xp, x.Y, rp)));
        }
        return partenaires;
    }

    /// <summary>
    /// R194, 3 et 4, pour une avancée « a » : le but ouvert au tir immédiat de Z (0 si Z n'est pas à portée de tir), et le
    /// plus grand but ouvert après une passe : le gardien part de Place(Z ; a) vers Place(X ; min(a ; plafond pour X)) et
    /// s'arrête après min(trajet possible ; toute la distance) ; son danger est le but ouvert à X de là.
    /// </summary>
    private (double Tir, double Passe) Dangers(JoueurVu g, double profondeur, double zy, double rp, double a, bool tirPossible,
        List<(double P, double Y, double Temps, double Plafond)> partenaires)
    {
        (double gp, double gy) = CibleSurLaBissectrice(profondeur, zy, rp, a);
        double tir = tirPossible ? ButOuvert(g, gp, gy, profondeur, zy) : 0.0, passe = 0.0;
        foreach ((double xp, double xy, double temps, double plafondDeX) in partenaires)
        {
            (double tp, double ty) = CibleSurLaBissectrice(xp, xy, rp, a < plafondDeX ? a : plafondDeX);
            double dp = tp - gp, dy = ty - gy;
            double distance = Maths.Racine(dp * dp + dy * dy);
            double trajet = TrajetPossible(g, temps);
            double part = distance > 0.0 ? (trajet < distance ? trajet / distance : 1.0) : 0.0;
            double o = ButOuvert(g, gp + part * dp, gy + part * dy, xp, xy);
            if (o > passe) passe = o;
        }
        return (tir, passe);
    }

    /// <summary>
    /// R194, 1 à 5 : l'avancée que prend le gardien « g » pour un ballon lu en Z = (profondeur ; zy), tenu (ou attendu) par
    /// l'adversaire « porteur ». Neuf avancées régulières de « gardien.avancee_tir » au plafond a_max (R137 et R163 pour Z) ;
    /// pour chacune, le plus grand des dangers de <see cref="Dangers"/>. Il prend l'avancée dont ce plus grand danger est le
    /// plus petit ; à égalité, la plus grande (il ferme l'angle quand cela ne coûte rien). « ballonTenu » : faux pendant une
    /// passe attendue. Rien à garder (ni tir ni partenaire à portée) : le plafond.
    /// </summary>
    private double AvanceeQuiGardeLaPasse(PhotoDeLInstant photo, JoueurVu g, JoueurVu porteur, int sens, double profondeur, double zy, double rp,
        bool ballonTenu, GardienDuPas? bilan)
    {
        double plafond = PlafondDeLAvancee(profondeur, zy, rp);
        double plancher = _modeleDuTir.AvanceeTir;
        int dernier = CompteursDuLot13.AvanceesEssayees - 1;
        if (bilan != null) { bilan.Plafond = plafond; bilan.Avancee = plafond; bilan.RangDeLAvancee = dernier; bilan.SansDanger = true; }
        if (!(plafond > plancher)) return plafond;
        List<(double P, double Y, double Temps, double Plafond)> partenaires = PartenairesAGarder(photo, g, porteur, sens, profondeur, zy, rp, ballonTenu);
        bool tirPossible = APorteeDeTir(profondeur, zy);
        if (!tirPossible && partenaires.Count == 0) return plafond;

        // De la plus grande à la plus petite : « strictement plus petit » suffit à garder la plus grande à égalité.
        double choisie = plafond, dangerRetenu = double.PositiveInfinity;
        int rangChoisi = dernier;
        bool passeRetenue = false;
        for (int i = dernier; i >= 0; i--)
        {
            double a = AvanceeEssayee(plancher, plafond, i);
            (double tir, double passe) = Dangers(g, profondeur, zy, rp, a, tirPossible, partenaires);
            double danger = tir > passe ? tir : passe;
            if (!(danger < dangerRetenu)) continue;
            dangerRetenu = danger;
            choisie = a;
            rangChoisi = i;
            passeRetenue = passe > tir;
        }
        if (bilan != null)
        {
            bilan.Avancee = choisie;
            bilan.RangDeLAvancee = rangChoisi;
            bilan.LaPasseDecide = passeRetenue;
            bilan.SansDanger = !(dangerRetenu > 0.0);
        }
        return choisie;
    }

    /// <summary>R194, 1 : l'avancée essayée de rang i (0 à 8), régulière du plancher au plafond ; le dernier rang est le plafond lui-même, au bit près.</summary>
    public static double AvanceeEssayee(double plancher, double plafond, int i)
    {
        int dernier = CompteursDuLot13.AvanceesEssayees - 1;
        return i >= dernier ? plafond : plancher + (plafond - plancher) * i / dernier;
    }

    /// <summary>
    /// R194, pour les tests et les scènes : pour ce gardien et ce porteur qui tient le ballon sur la photo, le but ouvert au
    /// tir immédiat, le plus grand but ouvert après une passe, et le plafond de l'avancée, à l'avancée « a ». Le calcul même
    /// de la règle (<see cref="Dangers"/>).
    /// </summary>
    public (double Tir, double Passe, double Plafond) DangersALAvancee(PhotoDeLInstant photo, JoueurVu g, JoueurVu porteur, double a)
    {
        int sens = photo.SensDe(g.Equipe);
        double profondeur = sens * photo.Ballon.X + _longueur / 2.0, zy = photo.Ballon.Y, rp = PorteeDePlongeonDe(g);
        (double tir, double passe) = Dangers(g, profondeur, zy, rp, a, APorteeDeTir(profondeur, zy), PartenairesAGarder(photo, g, porteur, sens, profondeur, zy, rp, true));
        return (tir, passe, PlafondDeLAvancee(profondeur, zy, rp));
    }

    // ------------------------------------------------------------------ R195 : il se pose avant la frappe

    /// <summary>
    /// R195, 1 : N(x), le nombre de pas qu'il faut pour s'arrêter depuis la vitesse x (R8) : 0 si x = 0 ; 1 si x ≤ s (arrêt
    /// net) ; sinon 1 + plafond((x − s) / b), b ce qu'il perd par pas de freinage. Sans freinage possible : sans fin.
    /// </summary>
    public static long PasPourSArreter(double x, double s, double b)
    {
        if (!(x > 0.0)) return 0;
        if (x <= s) return 1;
        if (!(b > 0.0)) return long.MaxValue;
        double q = (x - s) / b;
        long n = (long)q;
        if (n < q) n++;
        return 1 + n;
    }

    /// <summary>
    /// R195 : l'allure du gardien qui « tient » (la cible, elle, ne change pas).
    /// 1. Pendant la passe attendue, W à portée de tir : allure 1, puis 0 (il freine) dès qu'un pas de course de plus
    ///    l'empêcherait d'être arrêté à l'arrivée du ballon : w' = min(m ; w + acc × (1 + « deplacement.part_demarrage ») ×
    ///    0,1), et il freine si k_W − 1 &lt; N(w'). En retard sur sa place, il s'arrête quand même, là où il est.
    /// 2. Un adversaire de champ tient le ballon à portée de tir : sa place à r_p ou moins (un plongeon), il s'ajuste en pas
    ///    chassés, allure min(1 ; « gardien.vitesse_laterale » / m) ; plus loin, il court (allure 1) pour y revenir.
    /// Sinon : l'allure d'avant.
    /// </summary>
    private double AllureDuGardienPose(PhotoDeLInstant photo, JoueurVu g, PasseAttendue? passe, int sens, double cibleX, double cibleY, double rp,
        double allureDeBase, GardienDuPas? bilan)
    {
        double Profondeur(double x) => sens * x + _longueur / 2.0;
        double m = _modeleDuTir.VitesseMaximale(g);
        if (passe != null)
        {
            if (!APorteeDeTir(Profondeur(passe.Wx), passe.Wy)) return allureDeBase;
            double acc = _modeleDuTir.AccelerationMaximale(g), s = _modeleDuTir.VitesseDArretNet(g);
            double b = _modeleDuTir.FreinageMaximal(g) * DureeDuPas;
            double w = Maths.Racine(g.Vx * g.Vx + g.Vy * g.Vy);
            double apres = w + acc * (1.0 + _modeleDuTir.PartDemarrage) * DureeDuPas;
            if (apres > m) apres = m;
            bool freine = passe.KW - 1 < PasPourSArreter(apres, s, b);
            if (bilan != null) bilan.Freine = freine;
            return freine ? 0.0 : 1.0;
        }
        if (photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur is string equipe && equipe != g.Equipe
            && Chercher(photo, equipe, photo.Ballon.NumeroDuPorteur) is JoueurVu porteur && !porteur.EstGardien
            && APorteeDeTir(Profondeur(photo.Ballon.X), photo.Ballon.Y))
        {
            if (Distance(g.X, g.Y, cibleX, cibleY) > rp) return 1.0;
            if (bilan != null) bilan.PasChasses = true;
            double laterale = m > 0.0 ? _modeleDuTir.VitesseLaterale / m : 1.0;
            return laterale < 1.0 ? laterale : 1.0;
        }
        return allureDeBase;
    }

    // ------------------------------------------------------------------ les compteurs (c) et (d), une fois par pas

    /// <summary>
    /// Compteurs du lot 13, sur les cibles finales du pas, lot allumé ou non : (c) ce que R194 a choisi ; (d) l'arrivée d'une
    /// passe attendue à portée de tir (le gardien est-il arrêté ? que lui manquait-il jusqu'à sa place ?) ; et, pour le
    /// compteur (a) de la Physique, l'écart de chaque gardien à la cible « tenir » de ce pas. Ne change aucun choix.
    /// Le compteur (d) ne se lit que si la passe attendue se calcule déjà (R126 allumée, ou une règle du lot) : dans le jeu
    /// tel qu'il est réglé, rien de plus n'est calculé.
    /// </summary>
    private void CompterLeLot13(PhotoDeLInstant photo)
    {
        CompteursDuLot13 c = CompteursDuLot13;
        c.Regles = _lot13;
        bool passeLue = AvecPressionSurLaPasse || _lot13.UneRegleAllumee;
        PasseAttendue? passe = passeLue ? LaPasseAttendue(photo) : null;
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu g = photo.Joueurs[i];
            if (!g.EstGardien) continue;
            int rang = Rang(g.Equipe);
            // (a) : l'écart à sa place, quand sa cible du pas est celle de « tenir ».
            double? ecart = i < _cibles.Length && _cibles[i] is Cible cible && cible.Motif == MotifGardien ? Distance(g.X, g.Y, cible.X, cible.Y) : null;
            c.PasDeLEcartALaPlace[rang] = ecart == null ? -1 : photo.Pas;
            c.EcartALaPlace[rang] = ecart ?? 0.0;

            // (c) : ce que R194 a choisi à ce pas.
            if (_gardienDuPas[rang] is { RangDeLAvancee: >= 0 } bilan)
            {
                c.AvanceesChoisies[bilan.RangDeLAvancee]++;
                c.SommeDesAvanceesChoisies += Maths.Arrondir(bilan.Avancee * 100.0);
                c.SommeDesPlafonds += Maths.Arrondir(bilan.Plafond * 100.0);
                if (bilan.LaPasseDecide) c.PasOuLaPasseDecide++;
                if (bilan.SansDanger) c.PasSansDanger++;
            }
            if (_gardienDuPas[rang] is { Freine: true }) c.PasDeFreinage++;
            if (_gardienDuPas[rang] is { PasChasses: true }) c.PasChasses++;

            // (d) : la passe attendue du pas d'avant est arrivée si son receveur tient maintenant le ballon.
            if (_receveurAttenduAvant[rang] is int receveur && photo.Ballon.Etat == BallonSurLeTerrain.Tenu
                && photo.Ballon.EquipeDuPorteur != g.Equipe && photo.Ballon.NumeroDuPorteur == receveur)
            {
                double w = Maths.Racine(g.Vx * g.Vx + g.Vy * g.Vy);
                c.ArriveesAPorteeDeTir++;
                if (w == 0.0) c.ArriveesGardienALArret++;
                if (w <= _modeleDuTir.VitesseDArretNet(g)) c.ArriveesGardienPret++;
                if (ecart is double manque) c.SommeDesDistancesManquantes += Maths.Arrondir(manque * 100.0);
            }
            int sens = photo.SensDe(g.Equipe);
            _receveurAttenduAvant[rang] = passe != null && passe.EquipeQuiDefend == g.Equipe && APorteeDeTir(sens * passe.Wx + _longueur / 2.0, passe.Wy)
                ? passe.Receveur.Numero : null;
        }
    }

    /// <summary>R5 : rien de ce que les compteurs retiennent ne passe d'une période à l'autre.</summary>
    private void OublierLeLot13()
    {
        _receveurAttenduAvant[0] = null;
        _receveurAttenduAvant[1] = null;
        OublierLeGardienDuPas();
    }
}

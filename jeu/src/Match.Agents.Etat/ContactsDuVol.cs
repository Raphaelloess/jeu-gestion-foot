using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// Les tests de contact d'un ballon libre le long d'un tronçon de son chemin, EN UN SEUL EXEMPLAIRE (lot 18, R219 ;
/// specs/moteur-de-match/18-lot-valeur-du-centre.md, « Où coder ») : la Physique les joue à l'opération 6 (LeBallonJoue.cs,
/// JeuDeTete.cs, qui ne font plus que les relayer), et le centreur les lit pour juger son centre (Décision,
/// LaValeurDuCentre.cs). La Décision n'appelle pas la Physique : comme la chance du duel aérien
/// (<see cref="ChanceDuDuelAerien"/>), le calcul commun vit dans l'état.
/// Les opérations et leur ordre sont ceux que la Physique faisait avant le lot : mêmes nombres, au bit près.
/// - R15, R58, R70 : <see cref="PremierContact"/> (le pied à « controle.rayon », le gardien provisoire à sa portée) ;
/// - R85, R109, R170 : <see cref="FenetreDeTete"/>, <see cref="DansLeRayon"/>, <see cref="ChercherLaTete"/> ;
/// - R63 : <see cref="Sortie"/> ;
/// - R108 : <see cref="DescendAHauteurDeTete"/>, <see cref="ArriveATemps"/>.
/// Aucun tirage, aucune valeur de réglage : celui qui appelle donne les siennes.
/// </summary>
public static class ContactsDuVol
{
    /// <summary>
    /// Un tronçon droit du chemin du ballon, pour les tests de contact : du point 0 au point 1 en « Duree » secondes ; en
    /// l'air, la hauteur part de « H0 » avec la vitesse verticale « Vz0 ».
    /// </summary>
    public readonly record struct Troncon(double X0, double Y0, double X1, double Y1, double H0, double Vz0, double Duree, bool EnLAir);

    private static double PlusPetit(double a, double b) => a < b ? a : b;
    private static double PlusGrand(double a, double b) => a > b ? a : b;

    /// <summary>
    /// La part du tronçon (de 0 à 1) où le ballon arrive pour la première fois à « rayon » ou moins du
    /// point (px ; py) en étant à « hauteurMax » ou moins : « controle.rayon » et la hauteur du pied pour un
    /// joueur de champ (R15, R58), « gardien_provisoire.portee » et 2,44 m pour le gardien provisoire (R70) ;
    /// rien s'il n'y passe pas. En l'air, la hauteur suit la gravité : trop haut à l'entrée du cercle, le
    /// ballon peut encore y redescendre.
    /// </summary>
    public static double? PremierContact(in Troncon t, double gravite, double px, double py, double rayon, double hauteurMax)
    {
        double dx = t.X1 - t.X0, dy = t.Y1 - t.Y0;
        double fx = t.X0 - px, fy = t.Y0 - py;
        double a = dx * dx + dy * dy;
        double c = fx * fx + fy * fy - rayon * rayon;
        double entree, sortie;
        if (a == 0.0)
        {
            if (c > 0.0) return null;
            entree = 0.0;
            sortie = 1.0;
        }
        else
        {
            double demiB = fx * dx + fy * dy;
            double discriminant = demiB * demiB - a * c;
            if (discriminant < 0.0) return null;
            double racine = Maths.Racine(discriminant);
            entree = (-demiB - racine) / a;
            sortie = (-demiB + racine) / a;
            if (sortie < 0.0 || entree > 1.0) return null;
            if (entree < 0.0) entree = 0.0;
            if (sortie > 1.0) sortie = 1.0;
        }
        if (!t.EnLAir) return entree;

        double instant = entree * t.Duree;
        if (t.H0 + t.Vz0 * instant - gravite * instant * instant / 2.0 <= hauteurMax) return entree;
        // Trop haut à l'entrée : l'instant où il redescend à la hauteur jouable, s'il est encore dans le cercle.
        double sousLaRacine = t.Vz0 * t.Vz0 + 2.0 * gravite * (t.H0 - hauteurMax);
        if (sousLaRacine < 0.0 || !(t.Duree > 0.0)) return null;
        double redescente = (t.Vz0 + Maths.Racine(sousLaRacine)) / gravite / t.Duree;
        return redescente >= entree && redescente <= sortie ? redescente : null;
    }

    /// <summary>
    /// R85 et R109 : la fenêtre du tronçon (en parts, de 0 à 1) où le ballon descend et est à hauteur de tête : au plus
    /// « plafond » et strictement au-dessus de « hauteurPied ». Rien si elle est vide. La fin est exclue
    /// (le ballon y est à hauteur du pied). Un tronçon au sol n'en a pas.
    /// </summary>
    public static (double Debut, double Fin)? FenetreDeTete(in Troncon t, double gravite, double hauteurPied, double plafond)
    {
        if (!t.EnLAir || !(t.Duree > 0.0)) return null;
        double g = gravite;
        // Sous la hauteur du pied pendant tout le vol, ou déjà en dessous en descendant : pas de fenêtre.
        double sousLePied = t.Vz0 * t.Vz0 + 2.0 * g * (t.H0 - hauteurPied);
        if (sousLePied < 0.0) return null;
        double finPied = (t.Vz0 + Maths.Racine(sousLePied)) / g;
        double debut = PlusGrand(0.0, t.Vz0 / g);
        double sousLaTete = t.Vz0 * t.Vz0 + 2.0 * g * (t.H0 - plafond);
        // Le sommet dépasse la hauteur de tête : la fenêtre commence quand il y redescend.
        if (sousLaTete > 0.0 && t.H0 + t.Vz0 * t.Vz0 / (2.0 * g) > plafond) debut = PlusGrand(debut, (t.Vz0 + Maths.Racine(sousLaTete)) / g);
        double fin = PlusPetit(t.Duree, finPied);
        if (!(debut < fin)) return null;
        return (debut / t.Duree, fin / t.Duree);
    }

    /// <summary>Les parts du tronçon (de 0 à 1) où le ballon, au sol, est à « rayon » ou moins du point ; rien s'il n'y passe pas.</summary>
    public static (double Entree, double Sortie)? DansLeRayon(in Troncon t, double px, double py, double rayon)
    {
        double dx = t.X1 - t.X0, dy = t.Y1 - t.Y0;
        double fx = t.X0 - px, fy = t.Y0 - py;
        double a = dx * dx + dy * dy;
        double c = fx * fx + fy * fy - rayon * rayon;
        if (a == 0.0) return c > 0.0 ? null : (0.0, 1.0);
        double demiB = fx * dx + fy * dy;
        double discriminant = demiB * demiB - a * c;
        if (discriminant < 0.0) return null;
        double racine = Maths.Racine(discriminant);
        double entree = (-demiB - racine) / a, sortie = (-demiB + racine) / a;
        if (sortie < 0.0 || entree > 1.0) return null;
        return (PlusGrand(entree, 0.0), PlusPetit(sortie, 1.0));
    }

    /// <summary>
    /// R63 : le point où la position au sol du ballon franchit une ligne, sur le segment qui va de (x0 ; y0) à
    /// (x1 ; y1) ; rien s'il reste sur le terrain. Être sur la ligne n'est pas être sorti. Si le segment
    /// franchit deux lignes (près d'un coin), la première rencontrée compte ; à égalité (le coin exact), la ligne de touche.
    /// « Part » : la part du segment parcourue avant la ligne, de 0 à 1.
    /// </summary>
    public static (bool ParLaLigneDeBut, double X, double Y, double Part)? Sortie(double longueur, double largeur, double x0, double y0, double x1, double y1)
    {
        double demiLongueur = longueur / 2.0, demiLargeur = largeur / 2.0;
        double partBut = double.PositiveInfinity, partTouche = double.PositiveInfinity;
        if (Maths.Absolu(x1) > demiLongueur && x1 != x0)
            partBut = Maths.Borner(((x1 > 0.0 ? demiLongueur : -demiLongueur) - x0) / (x1 - x0), 0.0, 1.0);
        if (Maths.Absolu(y1) > demiLargeur && y1 != y0)
            partTouche = Maths.Borner(((y1 > 0.0 ? demiLargeur : -demiLargeur) - y0) / (y1 - y0), 0.0, 1.0);
        if (double.IsInfinity(partBut) && double.IsInfinity(partTouche)) return null;
        return partBut < partTouche
            ? (true, x1 > 0.0 ? demiLongueur : -demiLongueur, y0 + partBut * (y1 - y0), partBut)
            : (false, x0 + partTouche * (x1 - x0), y1 > 0.0 ? demiLargeur : -demiLargeur, partTouche);
    }

    /// <summary>
    /// R108, « point de tête », première condition : en ce point du vol prévu, le ballon est dans la descente et à hauteur de
    /// tête (au-dessus de « hauteurPied », au plus « plafond »).
    /// </summary>
    public static bool DescendAHauteurDeTete(double hauteur, double vz, double hauteurPied, double plafond) =>
        vz < 0.0 && hauteur > hauteurPied && hauteur <= plafond;

    /// <summary>
    /// R108, « point de tête », seconde condition : le temps d'accès du joueur (formule de R57, réaction comprise) est au
    /// plus le temps que le ballon met à arriver au point, à « marge » près.
    /// </summary>
    public static bool ArriveATemps(double acces, double tempsDuBallon, double marge) => acces <= tempsDuBallon + marge;

    /// <summary>
    /// Un joueur, pour la recherche d'une tête le long d'un tronçon : « Compte », il peut toucher le ballon à ce pas et n'est
    /// pas gardien (R58, R72) ; « DeA », il est de l'équipe A ; (X ; Y) et « Rayon », le cercle au sol dans lequel le ballon
    /// doit passer pour qu'il le joue de la tête (« duel_aerien.rayon » autour de sa place, dans la Physique).
    /// </summary>
    public readonly record struct JoueurDeTete(bool Compte, bool DeA, double X, double Y, double Rayon);

    /// <summary>
    /// Ce que la recherche retient : la part du tronçon où la tête a lieu ; « Duel », un joueur de chaque équipe y est (R85) ;
    /// sinon « Seul », le rang de l'envoyé qui la joue (R109). « Couvre » : ce joueur est dans le rayon, ballon dans sa fenêtre, à cette part.
    /// </summary>
    public sealed class Tete
    {
        private readonly (double Entree, double Sortie)?[] _intervalles;
        public double Part { get; }
        public int Seul { get; }
        public bool Duel => Seul < 0;

        internal Tete(double part, int seul, (double Entree, double Sortie)?[] intervalles)
        {
            Part = part;
            Seul = seul;
            _intervalles = intervalles;
        }

        public bool Couvre(int i, double p) => _intervalles[i] is (double e, double s) && e <= p && p <= s;
    }

    /// <summary>
    /// R85 puis R109, le long du tronçon « t » : le premier point de la descente, à hauteur de tête, où (R85) un joueur de
    /// champ de chaque équipe est dans son rayon, envoyé ou non ; sinon (R109) où un joueur envoyé à ce ballon disputé y est
    /// (« envoyeDeA », « envoyeDeB » : leurs rangs ; −1 pour les deux si le ballon n'est pas disputé ou si ce n'est pas le
    /// premier tronçon du pas).
    /// R85 éteinte et R109 allumée (tests seulement) : la tête sans duel n'a lieu que si aucun joueur de l'autre équipe
    /// n'est dans le rayon à ce point.
    /// R170 (« plafondDe » donné) : la fenêtre se calcule PAR JOUEUR, avec sa hauteur de tête à la place de « hauteurTete » ;
    /// un joueur ne compte en un point que s'il est dans le rayon et si le ballon y est dans sa fenêtre.
    /// </summary>
    public static Tete? ChercherLaTete(in Troncon t, double gravite, double hauteurPied, double hauteurTete, ReadOnlySpan<JoueurDeTete> joueurs,
        Func<int, double>? plafondDe, bool duelAerien, bool teteSansDuel, int envoyeDeA, int envoyeDeB)
    {
        if (!duelAerien && !teteSansDuel) return null;
        // La fenêtre la plus large, celle de « ballon.hauteur_tete » : vide, personne n'a de fenêtre (H_J ne la dépasse jamais).
        if (FenetreDeTete(t, gravite, hauteurPied, hauteurTete) is not (double debut, double fin)) return null;
        bool parJoueur = plafondDe != null;
        int n = joueurs.Length;
        // « Entree » : le début de la part du tronçon où le joueur est dans le rayon ET le ballon dans sa fenêtre.
        var intervalles = new (double Entree, double Sortie)?[n];
        var premiers = new double[n];
        var deA = new bool[n];
        for (int i = 0; i < n; i++)
        {
            premiers[i] = double.PositiveInfinity;
            JoueurDeTete j = joueurs[i];
            deA[i] = j.DeA;
            if (!j.Compte) continue;
            if (DansLeRayon(t, j.X, j.Y, j.Rayon) is not (double e, double s)) continue;
            double debutDuJoueur = debut, finDuJoueur = fin;
            if (parJoueur)
            {
                double plafond = plafondDe!(i);
                // Une portée d'au moins « ballon.hauteur_tete » : la fenêtre de tous, au bit près.
                if (plafond < hauteurTete)
                {
                    // R170, point 4 : une portée au plus égale à la hauteur du pied, il ne joue jamais de la tête.
                    if (!(plafond > hauteurPied) || FenetreDeTete(t, gravite, hauteurPied, plafond) is not (double d, double f)) continue;
                    debutDuJoueur = d;
                    finDuJoueur = f;
                }
            }
            double p = PlusGrand(e, debutDuJoueur);
            if (p > s || !(p < finDuJoueur)) continue;
            // Règle éteinte, « debutDuJoueur » est le même pour tous et aucun point cherché n'est avant lui : même test qu'avant.
            intervalles[i] = (parJoueur ? p : e, s);
            premiers[i] = p;
        }
        bool Couvre(int i, double p) => intervalles[i] is (double e, double s) && e <= p && p <= s;
        bool EquipeCouvre(bool equipeA, double p)
        {
            for (int i = 0; i < n; i++) if (deA[i] == equipeA && Couvre(i, p)) return true;
            return false;
        }

        // R85 : le premier point où les deux équipes sont dans le rayon. Il est le début de l'un des intervalles.
        double pDuel = double.PositiveInfinity;
        if (duelAerien)
            for (int i = 0; i < n; i++)
                if (premiers[i] < pDuel && EquipeCouvre(true, premiers[i]) && EquipeCouvre(false, premiers[i])) pDuel = premiers[i];

        // R109 : les joueurs envoyés à ce ballon disputé, l'équipe A d'abord.
        double pSeul = double.PositiveInfinity;
        int seul = -1;
        if (teteSansDuel && envoyeDeA >= 0 && envoyeDeB >= 0)
            for (int tour = 0; tour < 2; tour++)
            {
                bool equipeA = tour == 0;
                int r = equipeA ? envoyeDeA : envoyeDeB;
                if (!(premiers[r] < pSeul)) continue;
                if (!duelAerien && EquipeCouvre(!equipeA, premiers[r])) continue;
                pSeul = premiers[r];
                seul = r;
            }

        if (double.IsPositiveInfinity(pDuel) && seul < 0) return null;
        return pDuel <= pSeul ? new Tete(pDuel, -1, intervalles) : new Tete(pSeul, seul, intervalles);
    }
}

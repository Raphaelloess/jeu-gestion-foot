using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Ce qui se passe réellement pendant un pas : la Physique reçoit les intentions et décide de leur
/// effet. PHYSIQUE MINIMALE (tâches 1.1 et 1.2a ; course récrite le 2026-12-10, demande 18). Elle sait :
/// 1. Refuser et compter une action impossible (règle 5 du contrat) : un événement
///    « anomalie_technique » par action refusée ; l'action n'a aucun effet, rien n'est corrigé.
/// 2. Déplacer les joueurs (R7, R8 récrite le 2026-12-10 : démarrage plus vif, freinage en pas entiers,
///    arrêt net sur la cible ; R9).
/// 3. Déplacer un ballon libre : au sol (R12), lobé (R13), avec ses rebonds (R14), en ligne droite (R16),
///    une position par pas (R10). Un ballon tenu suit son porteur.
/// 4. Voir qu'un ballon sort du terrain, où et par quelle ligne.
/// Ce qui n'est PAS construit arrête le match avec un message qui dit quelle tâche l'apportera :
/// les gestes (1.4a, 1.4b), les contacts entre le ballon et un joueur (1.4a), le ballon mort et les
/// remises en jeu, donc aussi la suite d'une sortie (1.4a). Rien n'est simulé à moitié.
///
/// Hasard : aucune règle de cette version ne tire. Quand elles tireront, ce sera dans « physique »
/// puis « arbitre », jamais dans « decision » (R3).
/// </summary>
public sealed class PhysiqueDuPas
{
    public const string GenreAnomalie = "anomalie_technique";
    public const string IssueRefusee = "refusee";

    /// <summary>La durée d'un pas, en secondes : un dixième (R1). Une constante du moteur, pas une valeur d'équilibrage.</summary>
    public const double DureeDuPas = 0.1;

    /// <summary>
    /// La marge de calcul de R8 : un milliardième. Elle évite qu'une égalité (« au plus la limite ») dépende
    /// du dernier chiffre d'un nombre à virgule. Une constante de calcul, pas une valeur d'équilibrage.
    /// </summary>
    public const double MargeDeCalcul = 1e-9;

    /// <summary>Les douze valeurs de réglage que cette version lit, dans l'ordre où elle les demande.</summary>
    public static readonly IReadOnlyList<string> ReglagesLus = new[]
    {
        "deplacement.vitesse_plancher", "deplacement.vitesse_etendue",
        "deplacement.acceleration_plancher", "deplacement.acceleration_etendue",
        "deplacement.part_demarrage", "deplacement.part_freinage", "deplacement.vitesse_arret_net",
        "ballon.frottement", "ballon.gravite", "ballon.rebond", "ballon.conservation_rebond", "ballon.rebonds_max",
    };

    private readonly double _vitessePlancher, _vitesseEtendue, _accelerationPlancher, _accelerationEtendue;
    private readonly double _partDemarrage, _partFreinage, _vitesseArretNet;
    private readonly double _frottement, _gravite, _rebond, _conservationRebond;
    private readonly int _rebondsMax;

    /// <summary>
    /// « reglages » : le passage vers les valeurs de réglage. Chaque valeur lue par la Physique se demande
    /// ICI, à la mise en place, avant l'en-tête du journal : la liste « reglages_moteur_non_lus » est donc juste.
    /// </summary>
    public PhysiqueDuPas(LecteurDeReglages reglages)
    {
        _vitessePlancher = reglages.Demander("deplacement.vitesse_plancher");
        _vitesseEtendue = reglages.Demander("deplacement.vitesse_etendue");
        _accelerationPlancher = reglages.Demander("deplacement.acceleration_plancher");
        _accelerationEtendue = reglages.Demander("deplacement.acceleration_etendue");
        _partDemarrage = reglages.Demander("deplacement.part_demarrage");
        _partFreinage = reglages.Demander("deplacement.part_freinage");
        _vitesseArretNet = reglages.Demander("deplacement.vitesse_arret_net");
        _frottement = reglages.Demander("ballon.frottement");
        _gravite = reglages.Demander("ballon.gravite");
        _rebond = reglages.Demander("ballon.rebond");
        _conservationRebond = reglages.Demander("ballon.conservation_rebond");
        double rebondsMax = reglages.Demander("ballon.rebonds_max");

        // Des valeurs avec lesquelles les formules n'ont pas de sens arrêtent le match avant de jouer.
        foreach ((string nom, double valeur) in new[]
        {
            ("deplacement.vitesse_plancher", _vitessePlancher), ("deplacement.vitesse_etendue", _vitesseEtendue),
            ("deplacement.acceleration_plancher", _accelerationPlancher), ("deplacement.acceleration_etendue", _accelerationEtendue),
        })
            if (!(valeur >= 0.0)) throw MauvaisReglage(nom, valeur, "un nombre positif ou nul : une vitesse ou une accélération maximale ne peut pas être négative");
        // R8, « réglages impossibles, refusés avant le match ».
        if (!(_partDemarrage >= 0.0 && _partDemarrage < 1.0))
            throw MauvaisReglage("deplacement.part_demarrage", _partDemarrage, "un nombre de 0 inclus à 1 exclu : à 1 ou plus, un joueur à pleine vitesse n'accélérerait plus, ou reculerait");
        if (!(_partFreinage > 0.0))
            throw MauvaisReglage("deplacement.part_freinage", _partFreinage, "un nombre plus grand que zéro : un joueur doit pouvoir freiner");
        if (!(_vitesseArretNet >= 0.0))
            throw MauvaisReglage("deplacement.vitesse_arret_net", _vitesseArretNet, "un nombre positif ou nul : c'est une vitesse");
        if (!(_frottement > 0.0)) throw MauvaisReglage("ballon.frottement", _frottement, "un nombre plus grand que zéro : le ballon qui roule doit finir par s'arrêter");
        if (!(_gravite > 0.0)) throw MauvaisReglage("ballon.gravite", _gravite, "un nombre plus grand que zéro : le ballon lobé doit retomber");
        if (!(rebondsMax >= 0.0 && rebondsMax <= 100.0 && rebondsMax == (int)rebondsMax))
            throw MauvaisReglage("ballon.rebonds_max", rebondsMax, "un nombre entier entre 0 et 100");
        _rebondsMax = (int)rebondsMax;
        if (!(_rebond >= 0.0)) throw MauvaisReglage("ballon.rebond", _rebond, "un nombre positif ou nul");
        if (!(_conservationRebond >= 0.0)) throw MauvaisReglage("ballon.conservation_rebond", _conservationRebond, "un nombre positif ou nul");
    }

    /// <summary>
    /// Refuse dès la mise en place ce que cette version ne sait pas faire, avant que la moindre ligne
    /// du journal soit écrite.
    /// </summary>
    public static void VerifierLeDepart(EtatDuMatch etat)
    {
        if (etat.Ballon.Etat == BallonSurLeTerrain.Mort)
            throw PasEncoreConstruit("Le ballon est mort", "le traitement du ballon mort (remise en jeu)", "1.4a");
    }

    /// <summary>
    /// Applique les intentions d'un pas (une par joueur, dans l'ordre de <see cref="EtatDuMatch.Joueurs"/>,
    /// décidées sur « photo ») et rend les événements du pas. Ordre des opérations (R1) : les frappes
    /// (pas encore construites), le déplacement des joueurs, puis celui du ballon libre.
    /// Les flux « physique » et « arbitre » sont reçus ici pour que leur ordre de tirage soit fixé par la
    /// boucle (R3) ; aucune règle de cette version n'y tire.
    /// </summary>
    public IReadOnlyList<Evenement> Appliquer(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Hasard physique, Hasard arbitre)
    {
        if (intentions.Count != etat.Joueurs.Count)
            throw new InvalidOperationException("La Physique attend une intention par joueur présent.");
        var evenements = new List<Evenement>();
        var deplacements = new Deplacement?[intentions.Count];

        for (int i = 0; i < intentions.Count; i++)
        {
            JoueurSurLeTerrain joueur = etat.Joueurs[i];
            Intention intention = intentions[i];
            // La trame dit ce que le joueur a TENTÉ, même refusé : l'anomalie dit pourquoi rien ne s'est passé.
            joueur.DernierMotif = intention.Deplacement.Motif;
            joueur.DernierGeste = intention.Geste?.Nom;

            ControleDesActions.Refus refus = ControleDesActions.Controler(photo, photo.Joueurs[i], intention);
            if (refus.RaisonDuDeplacement != null)
                evenements.Add(Anomalie(etat.Pas, joueur, "deplacement", refus.RaisonDuDeplacement));
            if (refus.RaisonDuGeste != null)
                evenements.Add(Anomalie(etat.Pas, joueur, intention.Geste!.Nom, refus.RaisonDuGeste));

            if (refus.RaisonDuGeste == null && intention.Geste != null)
                throw PasEncoreConstruit($"Le joueur {joueur.Equipe}{joueur.Numero} tente {intention.Geste.Nom}",
                    "l'exécution des gestes", intention.Geste.Nom is "TIRER" or "ARRETER" ? "1.4b" : "1.4a");

            // Un déplacement refusé n'a aucun effet : il n'est jamais « corrigé » en un autre. Le joueur
            // ne tente alors rien : il ne vise aucune vitesse, et s'arrête s'il courait.
            deplacements[i] = refus.RaisonDuDeplacement == null ? intention.Deplacement : null;
        }

        // Opération 4 : les joueurs. Les qualités se lisent sur la photo (écart de la situation compris).
        for (int i = 0; i < deplacements.Length; i++)
            DeplacerLeJoueur(etat, etat.Joueurs[i], photo.Joueurs[i], deplacements[i]);

        // Un ballon tenu prend la nouvelle position de son porteur ; un ballon libre avance d'un pas (opération 5).
        BallonSurLeTerrain ballon = etat.Ballon;
        if (ballon.Etat == BallonSurLeTerrain.Tenu && ballon.Porteur != null)
        {
            ballon.X = ballon.Porteur.X;
            ballon.Y = ballon.Porteur.Y;
        }
        else if (ballon.Etat == BallonSurLeTerrain.Libre)
        {
            DeplacerLeBallon(etat);
        }
        else if (ballon.Etat == BallonSurLeTerrain.Mort)
        {
            throw PasEncoreConstruit("Le ballon est mort", "le traitement du ballon mort (remise en jeu)", "1.4a");
        }
        return evenements;
    }

    // ------------------------------------------------------------------ les joueurs (R7, R8, R9)

    /// <summary>R7 : la vitesse maximale d'un joueur, en mètres par seconde, d'après son attribut « vitesse ».</summary>
    public double VitesseMaximale(JoueurVu joueur) => _vitessePlancher + joueur.Attribut("vitesse") / 100.0 * _vitesseEtendue;

    /// <summary>R7 : son accélération maximale, en mètres par seconde par seconde, d'après son attribut « acceleration ».</summary>
    public double AccelerationMaximale(JoueurVu joueur) => _accelerationPlancher + joueur.Attribut("acceleration") / 100.0 * _accelerationEtendue;

    /// <summary>R7 (ajout du 2026-12-10) : son freinage maximal, en mètres par seconde par seconde : son accélération maximale × « deplacement.part_freinage ».</summary>
    public double FreinageMaximal(JoueurVu joueur) => AccelerationMaximale(joueur) * _partFreinage;

    /// <summary>
    /// R8, « vitesse d'approche » : la plus grande vitesse, au plus égale à « plafond », telle qu'en
    /// avançant à cette vitesse pendant ce pas, puis en freinant au plus fort (« baisse » de moins à
    /// chaque pas, et arrêt en un pas dès que la vitesse est à « arretNet » ou moins), le joueur s'arrête
    /// sans avoir parcouru plus que « distance ». Calculée en pas entiers, sans racine : c'est ce qui
    /// garantit qu'il ne dépasse pas sa cible (l'ancienne formule de temps continu la dépassait de 34 cm).
    /// « Arrive » : la vitesse vaut distance / durée du pas, le joueur atteint sa cible à ce pas.
    /// Même ordre de calcul que specs/moteur-de-match/calculs/course.py, « vitesse_d_approche ».
    /// La boucle se termine : « haut » grandit de « baisse » à chaque tour et finit par atteindre le plafond.
    /// </summary>
    public static (double Vitesse, bool Arrive) VitesseDApproche(double distance, double baisse, double arretNet, double plafond)
    {
        // Sans freinage possible (accélération nulle), il ne pourrait pas s'arrêter : il ne part pas.
        if (!(baisse > 0.0)) return (0.0, false);
        double besoin = distance / DureeDuPas;
        double bas = 0.0;
        for (int n = 0; ; n++)
        {
            double haut = arretNet + n * baisse;
            double candidat = (besoin + baisse * n * (n + 1) / 2.0) / (n + 1);
            if (candidat <= haut)
            {
                double v = candidat > bas ? candidat : bas;
                return v > plafond ? (plafond, false) : (v, n == 0);
            }
            if (haut >= plafond) return (plafond, false);
            bas = haut;
        }
    }

    /// <summary>
    /// R8, récrite le 2026-12-10 (demande 18), dans l'ordre de la règle :
    /// 1. les limites du joueur (vitesse, accélération, freinage maximaux ; ce qu'il peut perdre en un pas ;
    ///    la vitesse sous laquelle il s'arrête en un pas) ;
    /// 2. sa vitesse voulue : vers la cible, de la grandeur de la « vitesse d'approche » ;
    /// 3. son changement de vitesse : arrêt net s'il est assez lent et ne veut pas aller plus vite ; sinon
    ///    limité par le freinage s'il ralentit ou tourne, par une accélération plus forte au démarrage et
    ///    plus faible près de sa vitesse maximale s'il accélère ;
    /// 4. sa position : posé exactement sur la cible s'il l'atteint à ce pas, sinon vitesse × durée du pas.
    /// Puis R9 : une position hors du terrain est ramenée sur la ligne.
    /// « deplacement » vaut null quand il a été refusé : le joueur ne vise alors aucune vitesse.
    /// La « course sans freinage » de R8 (course au ballon, R57) n'est PAS construite : la liste d'actions
    /// ne sait pas encore la demander ; elle arrive avec la tâche 1.4a.
    /// </summary>
    private void DeplacerLeJoueur(EtatDuMatch etat, JoueurSurLeTerrain j, JoueurVu vu, Deplacement? deplacement)
    {
        // 1. Les limites.
        double vitesseMax = VitesseMaximale(vu);
        double accelerationMax = AccelerationMaximale(vu);
        double baisse = accelerationMax * _partFreinage * DureeDuPas;
        double arretNet = PlusGrand(_vitesseArretNet, baisse);
        double w = Maths.Racine(j.Vx * j.Vx + j.Vy * j.Vy);

        // 2. La vitesse voulue.
        double voulue = 0.0, voulueX = 0.0, voulueY = 0.0;
        bool arrive = false;
        if (deplacement != null && deplacement.Allure > 0.0)
        {
            double dx = deplacement.CibleX - j.X, dy = deplacement.CibleY - j.Y;
            double distance = Maths.Racine(dx * dx + dy * dy);
            if (distance > 0.0)
            {
                (voulue, arrive) = VitesseDApproche(distance, baisse, arretNet, deplacement.Allure * vitesseMax);
                voulueX = voulue * dx / distance;
                voulueY = voulue * dy / distance;
            }
        }

        // 3. Le changement de vitesse.
        double ecartX = voulueX - j.Vx, ecartY = voulueY - j.Vy;
        double ecart = Maths.Racine(ecartX * ecartX + ecartY * ecartY);
        double limite = 0.0;
        bool atteinte;
        if (w <= arretNet * (1.0 + MargeDeCalcul) && voulue <= w)
        {
            // Arrêt net : il s'arrête, ou finit son dernier pas, d'un coup.
            atteinte = true;
        }
        else
        {
            if (ecartX * j.Vx + ecartY * j.Vy < 0.0)
            {
                // Il ralentit ou il tourne : freinage.
                limite = baisse;
            }
            else
            {
                // Il accélère : plus fort à l'arrêt, moins fort près de sa vitesse maximale.
                double part = 1.0;
                if (vitesseMax > 0.0) part = PlusPetit(w / vitesseMax, 1.0);
                limite = accelerationMax * (1.0 + _partDemarrage * (1.0 - 2.0 * part)) * DureeDuPas;
            }
            atteinte = ecart <= limite * (1.0 + MargeDeCalcul);
        }
        if (atteinte)
        {
            j.Vx = voulueX;
            j.Vy = voulueY;
        }
        else
        {
            j.Vx += ecartX * limite / ecart;
            j.Vy += ecartY * limite / ecart;
        }
        if (j.Vx == 0.0 && j.Vy == 0.0) return;

        // 4. La position. Arrivé à ce pas, il est POSÉ sur la cible : « position + vitesse × durée » en
        // serait à un dernier chiffre près, et il repartirait au pas suivant pour le rattraper.
        double x, y;
        if (atteinte && arrive)
        {
            x = deplacement!.CibleX;
            y = deplacement.CibleY;
        }
        else
        {
            x = j.X + j.Vx * DureeDuPas;
            y = j.Y + j.Vy * DureeDuPas;
        }
        // R9. Le joueur arrêté par une ligne n'a pas la vitesse qu'il visait : sa vitesse, dans ce sens,
        // est ce qu'il a réellement parcouru. Sans cela il garderait une vitesse « fantôme » vers le dehors.
        double demiLongueur = etat.Longueur / 2.0, demiLargeur = etat.Largeur / 2.0;
        double xBorne = Maths.Borner(x, -demiLongueur, demiLongueur), yBorne = Maths.Borner(y, -demiLargeur, demiLargeur);
        if (xBorne != x) j.Vx = (xBorne - j.X) / DureeDuPas;
        if (yBorne != y) j.Vy = (yBorne - j.Y) / DureeDuPas;
        j.X = xBorne;
        j.Y = yBorne;
    }

    // ------------------------------------------------------------------ le ballon libre (R10, R12 à R16)

    /// <summary>
    /// Avance le ballon libre d'un pas. Sa trajectoire au sol est une ligne droite (R16) : le pas est un
    /// segment, même quand le ballon retombe et rebondit pendant ce pas. La retombée est cherchée à son
    /// instant exact dans le pas, pas au pas suivant : le lieu d'un rebond ne dépend donc pas du découpage.
    /// </summary>
    private void DeplacerLeBallon(EtatDuMatch etat)
    {
        BallonSurLeTerrain b = etat.Ballon;
        double reste = DureeDuPas;
        // Au plus une retombée de plus que le nombre de rebonds, puis le ballon roule : la boucle se termine.
        for (int tour = 0; tour <= _rebondsMax + 2 && reste > 0.0; tour++)
        {
            double x0 = b.X, y0 = b.Y, h0 = b.Hauteur, vz0 = b.Vz;
            if (b.Hauteur > 0.0 || b.Vz != 0.0)
            {
                // R13 : en l'air. Vitesse horizontale constante, hauteur soumise à la gravité.
                double hauteurALaFin = b.Hauteur + b.Vz * reste - _gravite * reste * reste / 2.0;
                if (hauteurALaFin > 0.0)
                {
                    b.X += b.Vx * reste;
                    b.Y += b.Vy * reste;
                    b.Hauteur = hauteurALaFin;
                    b.Vz -= _gravite * reste;
                    VerifierLaSortie(etat, x0, y0, reste, h0, vz0);
                    return;
                }
                // R14 : il retombe pendant ce pas, à l'instant où sa hauteur revient à zéro.
                double duree = Maths.Borner((b.Vz + Maths.Racine(b.Vz * b.Vz + 2.0 * _gravite * PlusGrand(b.Hauteur, 0.0))) / _gravite, 0.0, reste);
                double vitesseDArrivee = b.Vz - _gravite * duree;
                b.X += b.Vx * duree;
                b.Y += b.Vy * duree;
                b.Hauteur = 0.0;
                b.Retombees++;
                b.Vx *= _conservationRebond;
                b.Vy *= _conservationRebond;
                // Il rebondit à ses « rebonds_max » premières retombées ; à la suivante il ne remonte plus et roule.
                b.Vz = b.Retombees <= _rebondsMax ? PlusGrand(0.0, -_rebond * vitesseDArrivee) : 0.0;
                VerifierLaSortie(etat, x0, y0, duree, h0, vz0);
                reste -= duree;
            }
            else
            {
                // R12 : au sol. La vitesse baisse du frottement ; le ballon avance de la moyenne de sa
                // vitesse avant et après la baisse. Si la baisse l'amènerait sous zéro, il parcourt
                // vitesse² / (2 × frottement) et s'arrête.
                double vitesse = Maths.Racine(b.Vx * b.Vx + b.Vy * b.Vy);
                if (vitesse == 0.0) return;
                double baisse = _frottement * reste;
                double distance, apres;
                if (baisse >= vitesse)
                {
                    distance = vitesse * vitesse / (2.0 * _frottement);
                    apres = 0.0;
                }
                else
                {
                    apres = vitesse - baisse;
                    distance = reste * (vitesse + apres) / 2.0;
                }
                b.X += distance * b.Vx / vitesse;
                b.Y += distance * b.Vy / vitesse;
                if (apres == 0.0) { b.Vx = 0.0; b.Vy = 0.0; }
                else { b.Vx *= apres / vitesse; b.Vy *= apres / vitesse; }
                VerifierLaSortie(etat, x0, y0, reste, 0.0, 0.0);
                return;
            }
        }
    }

    /// <summary>Où et par quelle ligne un ballon quitte le terrain. « Hauteur » : celle du ballon à cet instant.</summary>
    public sealed record Sortie(string Ligne, double X, double Y, double Hauteur);

    public const string LigneDeTouche = "ligne de touche";
    public const string LigneDeBut = "ligne de but";

    /// <summary>
    /// Le point où la position au sol du ballon franchit une ligne, sur le segment qui va de (x0 ; y0) à
    /// (x1 ; y1) ; rien s'il reste sur le terrain. Être sur la ligne n'est pas être sorti. Si le segment
    /// franchit deux lignes (près d'un coin), la première rencontrée compte.
    /// « part » : la part du segment parcourue avant la ligne, de 0 à 1.
    /// </summary>
    public static (string Ligne, double X, double Y, double Part)? ChercherLaSortie(double longueur, double largeur, double x0, double y0, double x1, double y1)
    {
        double demiLongueur = longueur / 2.0, demiLargeur = largeur / 2.0;
        double partBut = double.PositiveInfinity, partTouche = double.PositiveInfinity;
        if (Maths.Absolu(x1) > demiLongueur && x1 != x0)
            partBut = Maths.Borner(((x1 > 0.0 ? demiLongueur : -demiLongueur) - x0) / (x1 - x0), 0.0, 1.0);
        if (Maths.Absolu(y1) > demiLargeur && y1 != y0)
            partTouche = Maths.Borner(((y1 > 0.0 ? demiLargeur : -demiLargeur) - y0) / (y1 - y0), 0.0, 1.0);
        if (double.IsInfinity(partBut) && double.IsInfinity(partTouche)) return null;
        // À égalité (le coin exact), la ligne de touche : les deux lignes s'y rejoignent, il en faut une.
        return partBut < partTouche
            ? (LigneDeBut, x1 > 0.0 ? demiLongueur : -demiLongueur, y0 + partBut * (y1 - y0), partBut)
            : (LigneDeTouche, x0 + partTouche * (x1 - x0), y1 > 0.0 ? demiLargeur : -demiLargeur, partTouche);
    }

    /// <summary>
    /// La sortie est VUE (lieu, ligne, hauteur), mais sa suite ne se joue pas encore : le ballon mort,
    /// l'événement « ballon_mort » et la remise en jeu arrivent avec la tâche 1.4a (R63 à R67), le but
    /// avec la tâche 1.4b (R64). Le match s'arrête donc ici, en le disant.
    /// </summary>
    private void VerifierLaSortie(EtatDuMatch etat, double x0, double y0, double duree, double h0, double vz0)
    {
        BallonSurLeTerrain b = etat.Ballon;
        if (ChercherLaSortie(etat.Longueur, etat.Largeur, x0, y0, b.X, b.Y) is not (string ligne, double x, double y, double part)) return;
        double t = part * duree;
        double hauteur = PlusGrand(0.0, h0 + vz0 * t - _gravite * t * t / 2.0);
        if (h0 == 0.0 && vz0 == 0.0) hauteur = 0.0;
        var sortie = new Sortie(ligne, x, y, hauteur);
        throw PasEncoreConstruit(
            $"Au pas {etat.Pas}, le ballon sort du terrain par la {sortie.Ligne}, au point ({EnTexte(sortie.X)} ; {EnTexte(sortie.Y)}) du repère du journal, à {EnTexte(sortie.Hauteur)} m de haut",
            "le traitement d'une sortie (ballon mort, remise en jeu)", "1.4a");
    }

    private static double PlusPetit(double a, double b) => a < b ? a : b;
    private static double PlusGrand(double a, double b) => a > b ? a : b;

    /// <summary>Une longueur pour un message, au centimètre, écrite comme dans le journal (jamais selon la langue de la machine).</summary>
    private static string EnTexte(double metres) => Geometrie.TexteEnMetres(Geometrie.EnCentimetres(metres));

    // ------------------------------------------------------------------ anomalies et refus

    private static Evenement Anomalie(long pas, JoueurSurLeTerrain joueur, string action, string raison) => new()
    {
        Pas = pas,
        Genre = GenreAnomalie,
        Joueur = joueur.Numero,
        Equipe = joueur.Equipe,
        Position = Geometrie.EnCentimetres(joueur.X, joueur.Y),
        Issue = IssueRefusee,
        ChampsPropres = new[]
        {
            new Champ("action", Valeur.De(action)),
            new Champ("raison", Valeur.De(raison)),
        },
    };

    private static ErreurDEntree MauvaisReglage(string nom, double valeur, string attendu) =>
        new($"Le réglage « {nom} » du moteur agents a une valeur avec laquelle la physique ne peut pas calculer" +
            (valeur != valeur ? " (ce n'est pas un nombre)" : valeur < 0.0 ? " (elle est négative)" : valeur == 0.0 ? " (elle vaut zéro)" : "") + ". " +
            $"Attendu : {attendu}. Corrige la valeur dans donnees/reglages/agents.json, puis relance.");

    private static ErreurDEntree PasEncoreConstruit(string quoi, string mecanisme, string tache) =>
        new($"{quoi} : {mecanisme} n'est pas encore construit dans le moteur agents, version 1 (il arrive avec la tâche {tache}). " +
            "Rien n'est simulé à moitié : le match s'arrête ici.");
}

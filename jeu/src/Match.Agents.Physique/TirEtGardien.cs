using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4b : le tir (R54 à R56), son contre pendant le vol (R55), l'arrêt du gardien provisoire (R69)
/// et ce que R71 et R72 demandent à la Physique. La prise du ballon par le gardien (R70) est un contact du
/// ballon libre : elle est dans LeBallonJoue.cs.
///
/// Un tir est une « frappe en cours » comme une passe (même mémoire, mêmes sorties), avec en plus ce que
/// la règle fixe au pas de la frappe : sa vitesse dans les trois directions, le point « franchit », la
/// durée du vol et la position du gardien adverse à ce pas.
///
/// Ordre des tirages, tous dans le flux « physique » :
/// - TIRER : z1 (direction) puis z2 (élévation), au pas de la frappe ; aucun si l'erreur est
///   « sans_erreur » ou imposée par une situation ;
/// - contre : un tirage U seulement si deux joueurs d'équipes différentes sont rencontrés exactement au
///   même point (Notations), puis un tirage U pour l'éventail du rebond ;
/// - ARRETER : aucun (R69) ; prise du gardien : aucun (R70).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    private double _tirVitessePlancher, _tirVitesseEtendue, _tirErreurAngle, _tirErreurHauteur;
    private double _tirRayonContre, _tirRebondContre, _tirEventailContre, _hauteurTete;
    private double _gardienPortee, _gardienVitessePlongeon, _gardienReaction, _gardienNiveau;

    private void DemanderLesReglagesDuTir(LecteurDeReglages r)
    {
        _hauteurTete = PositifOuNul(r, "ballon.hauteur_tete");
        _tirVitessePlancher = PositifOuNul(r, "tir.vitesse_plancher");
        _tirVitesseEtendue = PositifOuNul(r, "tir.vitesse_etendue");
        _tirErreurAngle = PositifOuNul(r, "tir.erreur_angle");
        _tirErreurHauteur = PositifOuNul(r, "tir.erreur_hauteur");
        _tirRayonContre = PositifOuNul(r, "tir.rayon_contre");
        _tirRebondContre = PositifOuNul(r, "tir.rebond_contre");
        _tirEventailContre = PositifOuNul(r, "tir.eventail_contre");
        _gardienPortee = PositifOuNul(r, "gardien_provisoire.portee");
        _gardienVitessePlongeon = PositifOuNul(r, "gardien_provisoire.vitesse_plongeon");
        _gardienReaction = PositifOuNul(r, "gardien_provisoire.reaction");
        _gardienNiveau = PositifOuNul(r, "gardien_provisoire.niveau");
        if (_gardienNiveau > 100.0)
            throw MauvaisReglage("gardien_provisoire.niveau", _gardienNiveau, "un niveau de 0 à 100, comme un attribut de joueur");
        if (_tirEventailContre > 360.0)
            throw MauvaisReglage("tir.eventail_contre", _tirEventailContre, "une ouverture de 0 à 360 degrés");
    }

    /// <summary>
    /// Ce que R54 fixe au pas de la frappe d'un tir. Vitesses en mètres par seconde dans le repère du terrain ;
    /// « Franchit » : [y, h] au plan de la ligne de but visée, ou rien si la trajectoire ne le coupe jamais ;
    /// « DureeDuVol » : jusqu'à ce plan, en secondes ; « Gardien » : le gardien adverse et sa largeur (y) au
    /// pas de la frappe (R69), ou rien s'il n'y en a pas sur le terrain.
    /// </summary>
    private sealed record Tir(double ViseY, double ViseH, (double Y, double H)? Franchit, double Vx, double Vy, double Vz,
        double DureeDuVol, double XDuBut, JoueurSurLeTerrain? Gardien, double GardienY, string? Repli);

    /// <summary>
    /// R113 (tests et situations seulement) : vrai, la ligne « tir » porte le champ « repli », recopié du paramètre du geste
    /// TIRER (« oui » ou « non ») ; « non » si le geste n'en porte pas (tir forcé par une situation). Faux, pas de champ :
    /// c'est le journal d'avant R113. La Physique ne tire de ce champ aucun effet : la règle est celle de la Décision.
    /// </summary>
    public bool RepliDuTir { get; set; } = true;

    /// <summary>
    /// R51 : le facteur d'erreur d'un geste, sur l'état du pas. R71, R73 : ballon en main, le gardien
    /// provisoire ne subit aucune pression, et tous ses attributs valent « gardien_provisoire.niveau ».
    /// </summary>
    private double FacteurDErreur(PhotoDeLInstant photo, JoueurVu vu, string attribut)
    {
        double pression = vu.EstGardien
            ? 0.0
            : Pression(vu.Equipe, vu.X, vu.Y, i => (photo.Joueurs[i].Equipe, photo.Joueurs[i].EstGardien, photo.Joueurs[i].X, photo.Joueurs[i].Y), photo.Joueurs.Count);
        double vitesseMax = VitesseMaximale(vu);
        double course = vitesseMax > 0.0 ? Maths.Racine(vu.Vx * vu.Vx + vu.Vy * vu.Vy) / vitesseMax : 0.0;
        double niveau = (vu.EstGardien ? _gardienNiveau : vu.Attribut(attribut)) / 100.0;
        return (1.0 + _partPression * pression) * (1.0 + _partCourse * course) * (_baseTechnique - niveau);
    }

    /// <summary>
    /// R54 : le tir. Trajectoire droite, à vitesse constante, du ballon vers le point visé du but adverse,
    /// l'angle horizontal décalé de z1 × « tir.erreur_angle » × E degrés (positif : vers la gauche du tireur)
    /// et l'élévation de z2 × « tir.erreur_hauteur » × E degrés. Rend faux, avec une anomalie, si le geste ne
    /// peut pas s'exécuter : il n'a alors aucun effet.
    /// </summary>
    private bool Tirer(EtatDuMatch etat, PhotoDeLInstant photo, int rang, Geste geste, Hasard physique, List<Evenement> evenements)
    {
        JoueurSurLeTerrain porteur = etat.Joueurs[rang];
        JoueurVu vu = photo.Joueurs[rang];
        if (LirePoint(geste, "vise_but") is not (double viseY, double viseH))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le geste ne précise pas son « vise_but » (deux nombres : y et h, en mètres)"));
            return false;
        }
        if (!(viseH >= 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "la hauteur visée est négative : le point visé serait sous le terrain"));
            return false;
        }
        double xDuBut = SensDe(porteur.Equipe) * etat.Longueur / 2.0;
        double versX = xDuBut - vu.X, versY = viseY - vu.Y;
        double auSol = Maths.Racine(versX * versX + versY * versY);
        if (!(auSol > 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "le point visé est à la verticale du tireur : le tir n'a pas de direction"));
            return false;
        }

        double vitesse = LireParametre(geste, "vitesse")?.EnReel() ?? _tirVitessePlancher + vu.Attribut("tir") / 100.0 * _tirVitesseEtendue;
        if (!(vitesse > 0.0))
        {
            evenements.Add(Anomalie(etat.Pas, porteur, geste.Nom, "la vitesse du tir doit être plus grande que zéro : le ballon ne partirait pas"));
            return false;
        }

        double e = FacteurDErreur(photo, vu, "tir");
        double z1 = 0.0, z2 = 0.0;
        if (geste.Erreur == ErreurImposee && geste.Tirages is { Count: 2 } imposes)
        {
            z1 = imposes[0];
            z2 = imposes[1];
        }
        else if (geste.Erreur != SansErreur)
        {
            z1 = physique.NormalePlafonnee();
            z2 = physique.NormalePlafonnee();
        }

        // Direction au sol : celle du point visé, tournée dans le sens inverse des aiguilles d'une montre du repère du terrain (Notations).
        double angle = z1 * _tirErreurAngle * e * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        double dirX = (versX * cos - versY * sin) / auSol, dirY = (versX * sin + versY * cos) / auSol;
        // Élévation : celle du point visé (hauteur sur distance au sol), tournée de l'erreur. Par son cosinus
        // et son sinus, sans arc tangente : le Noyau n'en a pas, et il n'en faut pas.
        double enLigne = Maths.Racine(auSol * auSol + viseH * viseH);
        double ecart = z2 * _tirErreurHauteur * e * DegresEnRadians;
        double cosEcart = Maths.Cosinus(ecart), sinEcart = Maths.Sinus(ecart);
        double cosElevation = (auSol * cosEcart - viseH * sinEcart) / enLigne;
        double sinElevation = (viseH * cosEcart + auSol * sinEcart) / enLigne;
        double vx = vitesse * cosElevation * dirX, vy = vitesse * cosElevation * dirY, vz = vitesse * sinElevation;

        // R54 : le point où la trajectoire coupe le plan de la ligne de but ; vide si elle ne le coupe jamais.
        (double, double)? franchit = null;
        double duree = double.PositiveInfinity;
        if (SensDe(porteur.Equipe) * vx > 0.0)
        {
            duree = versX / vx;
            franchit = (vu.Y + vy * duree, PlusGrand(0.0, vz * duree));
        }

        // R69 : la position du gardien adverse au pas de la frappe.
        JoueurSurLeTerrain? gardien = null;
        double gardienY = 0.0;
        for (int i = 0; i < photo.Joueurs.Count && gardien == null; i++)
            if (photo.Joueurs[i].EstGardien && photo.Joueurs[i].Equipe != porteur.Equipe)
            {
                gardien = etat.Joueurs[i];
                gardienY = photo.Joueurs[i].Y;
            }

        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Libre;
        b.Porteur = null;
        b.X = vu.X;
        b.Y = vu.Y;
        b.Hauteur = 0.0;
        b.Vx = vx;
        b.Vy = vy;
        b.Vz = vz;
        b.Retombees = 0;

        _remiseAJouer = null;
        _frappe = new Frappe("tir", porteur, etat.Pas, vu.X, vu.Y, null, xDuBut, viseY, "tir", "non",
            Array.Empty<(JoueurSurLeTerrain, double, double)>(), new Tir(viseY, viseH, franchit, vx, vy, vz, duree, xDuBut, gardien, gardienY,
                RepliDuTir ? (LireParametre(geste, ListeDActions.ParametreRepli)?.EnTexte() == ListeDActions.RepliOui ? ListeDActions.RepliOui : ListeDActions.RepliNon) : null));
        _dernierToucheur = porteur;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        return true;
    }

    /// <summary>
    /// Opérations 5 à 7 pour un tir en vol. Le ballon avance d'un segment droit, à vitesse constante (R54) :
    /// sa position se calcule depuis le lieu du tir, sans cumul d'arrondis. Le long du segment, le premier
    /// fait rencontré a lieu : un joueur de champ à « tir.rayon_contre » ou moins, ballon à hauteur de tête
    /// ou moins (R55), avec les positions d'après l'opération 4 ; ou une ligne franchie. Un tir ne se
    /// contrôle pas (R58) et le gardien ne le « prend » pas (R70) : son seul geste est l'arrêt (R69).
    /// </summary>
    private void JouerLeTir(EtatDuMatch etat, IReadOnlyList<Intention> intentions, Geste?[] gestes, bool[] servis, Hasard physique, List<Evenement> evenements)
    {
        Frappe f = _frappe!;
        Tir t = f.Tir!;
        BallonSurLeTerrain b = etat.Ballon;
        double debut = (etat.Pas - f.Pas) * DureeDuPas, fin = debut + DureeDuPas;
        double x0 = f.X0 + t.Vx * debut, y0 = f.Y0 + t.Vy * debut;
        double x1 = f.X0 + t.Vx * fin, y1 = f.Y0 + t.Vy * fin;
        // Une élévation négative (erreur vers le bas) ne fait pas passer le ballon sous le terrain : il rase le sol.
        double Hauteur(double instant) => PlusGrand(0.0, t.Vz * instant);

        double partDeSortie = double.PositiveInfinity;
        (string Ligne, double X, double Y, double Part)? sortie = ChercherLaSortie(etat.Longueur, etat.Largeur, x0, y0, x1, y1);
        if (sortie != null) partDeSortie = sortie.Value.Part;

        var premiers = new List<int>();
        double partMin = double.PositiveInfinity;
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            // R55 : un joueur de champ autre que le tireur, de l'une ou l'autre équipe, figé ou non.
            if (j.EstGardien || ReferenceEquals(j, f.Passeur)) continue;
            if (EntreeDansLeCercle(x0, y0, x1, y1, j.X, j.Y, _tirRayonContre) is not double part) continue;
            // La hauteur ne fait que monter (ou rester au sol) : trop haut à l'entrée du cercle, il le reste.
            if (Hauteur(debut + part * DureeDuPas) > _hauteurTete) continue;
            if (part < partMin) { premiers.Clear(); partMin = part; }
            if (part == partMin) premiers.Add(i);
        }

        if (premiers.Count > 0 && partMin <= partDeSortie)
        {
            Contrer(etat, f, etat.Joueurs[Departager(etat, premiers, physique)], physique, evenements);
            return;
        }
        if (sortie is (string ligne, double x, double y, double partie))
        {
            // R91 : au pas qui suit le franchissement, le tir devient un ballon en l'air ordinaire. Il part de
            // la fin de ce pas-ci : même position, même hauteur, les parts horizontale et verticale de sa
            // vitesse ; la gravité, les rebonds puis le roulement s'appliquent ensuite. Un tir qui rasait le
            // sol (erreur vers le bas) continue en roulant.
            double hauteurALaFin = Hauteur(fin);
            var suite = new Vol(x1, y1, hauteurALaFin, t.Vx, t.Vy, hauteurALaFin > 0.0 ? t.Vz : PlusGrand(0.0, t.Vz), 0);
            if (ligne == LigneDeBut && x * t.XDuBut > 0.0 && t.Franchit is (double fy, double fh))
                AtteindreLeBut(etat, f, t, fy, fh, intentions, gestes, servis, evenements, suite);
            else
                // Ligne de touche, ou ligne de but derrière le tireur : le tir n'a pas atteint le but visé (R54, R63).
                Sortir(etat, ligne, x, y, Hauteur(debut + partie * DureeDuPas), evenements, suite);
            return;
        }
        b.X = x1;
        b.Y = y1;
        b.Hauteur = Hauteur(fin);
    }

    /// <summary>
    /// La part du segment (de 0 à 1) où il entre à « rayon » ou moins du point (px ; py) ; rien s'il n'y
    /// passe pas. Un segment qui commence déjà dans le cercle y entre à la part 0.
    /// </summary>
    private static double? EntreeDansLeCercle(double x0, double y0, double x1, double y1, double px, double py, double rayon)
    {
        double dx = x1 - x0, dy = y1 - y0;
        double fx = x0 - px, fy = y0 - py;
        double a = dx * dx + dy * dy;
        double c = fx * fx + fy * fy - rayon * rayon;
        if (a == 0.0) return c > 0.0 ? null : 0.0;
        double demiB = fx * dx + fy * dy;
        double discriminant = demiB * demiB - a * c;
        if (discriminant < 0.0) return null;
        double racine = Maths.Racine(discriminant);
        double entree = (-demiB - racine) / a, sortie = (-demiB + racine) / a;
        if (sortie < 0.0 || entree > 1.0) return null;
        return entree < 0.0 ? 0.0 : entree;
    }

    /// <summary>
    /// R55 : le tir est contré. Ligne « tir », issue « contre » ; le ballon devient libre, à l'arrêt, à
    /// « tir.rebond_contre » du contreur, dans la direction du tireur tournée de (U − 0,5) ×
    /// « tir.eventail_contre » degrés. « franchit » reste le point que la trajectoire aurait atteint.
    /// Posé hors du terrain, le ballon est sorti (R63), et le dernier joueur à l'avoir touché est le contreur.
    /// </summary>
    private void Contrer(EtatDuMatch etat, Frappe f, JoueurSurLeTerrain contreur, Hasard physique, List<Evenement> evenements)
    {
        evenements.Add(LigneDuTir(etat, f, "contre", contreur));
        _frappe = null;
        _dernierToucheur = contreur;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;

        // La direction du tireur, vue du contreur ; s'ils sont au même point, l'inverse de la direction du tir.
        double versX = f.Passeur.X - contreur.X, versY = f.Passeur.Y - contreur.Y;
        double distance = Maths.Racine(versX * versX + versY * versY);
        if (!(distance > 0.0))
        {
            versX = -f.Tir!.Vx;
            versY = -f.Tir.Vy;
            distance = Maths.Racine(versX * versX + versY * versY);
        }
        double angle = (physique.Unite() - 0.5) * _tirEventailContre * DegresEnRadians;
        double cos = Maths.Cosinus(angle), sin = Maths.Sinus(angle);
        double dirX = distance > 0.0 ? (versX * cos - versY * sin) / distance : 0.0;
        double dirY = distance > 0.0 ? (versX * sin + versY * cos) / distance : 0.0;
        double x1 = contreur.X + _tirRebondContre * dirX, y1 = contreur.Y + _tirRebondContre * dirY;

        BallonSurLeTerrain b = etat.Ballon;
        b.X = x1;
        b.Y = y1;
        b.Hauteur = 0.0;
        b.Vx = 0.0;
        b.Vy = 0.0;
        b.Vz = 0.0;
        b.Retombees = 0;
        if (ChercherLaSortie(etat.Longueur, etat.Largeur, contreur.X, contreur.Y, x1, y1) is (string ligne, double sx, double sy, _))
            Sortir(etat, ligne, sx, sy, 0.0, evenements);
    }

    /// <summary>
    /// R56, R69, R64 : le ballon atteint le plan de la ligne de but visée. La ligne « tir » est écrite à ce
    /// pas : « cadre » si |y| &lt; 3,66 et h &lt; 2,44, sinon « non_cadre », sans regarder aucun gardien.
    /// Tir cadré : le gardien tente ARRETER s'il décide (ou si son intention porte ce geste) ; sa portée est
    /// « gardien_provisoire.portee » + « vitesse_plongeon » × max(0, durée du vol − « reaction ») ; l'écart
    /// se mesure entre y et sa largeur AU PAS DE LA FRAPPE. Aucun tirage, aucun attribut. Arrêté : « arret »
    /// (capte), le gardien tient le ballon, là où il est à ce pas. Sinon le ballon sort : but, ou sortie de but.
    /// </summary>
    private void AtteindreLeBut(EtatDuMatch etat, Frappe f, Tir t, double y, double h, IReadOnlyList<Intention> intentions, Geste?[] gestes, bool[] servis, List<Evenement> evenements, Vol suite)
    {
        bool cadre = Maths.Absolu(y) < DemiLargeurDuBut && h < HauteurDuBut;
        evenements.Add(LigneDuTir(etat, f, cadre ? "cadre" : "non_cadre", null));
        _frappe = null;
        if (cadre && t.Gardien is JoueurSurLeTerrain gardien)
        {
            int rang = RangDe(etat, gardien);
            if (Decide(intentions[rang]) || gestes[rang]?.Nom == ListeDActions.Arreter)
            {
                servis[rang] = true;
                gardien.DernierGeste = ListeDActions.Arreter;
                double portee = _gardienPortee + _gardienVitessePlongeon * PlusGrand(0.0, t.DureeDuVol - _gardienReaction);
                if (Maths.Absolu(y - t.GardienY) <= portee)
                {
                    evenements.Add(new Evenement
                    {
                        Pas = etat.Pas,
                        Genre = "arret",
                        Joueur = gardien.Numero,
                        Equipe = gardien.Equipe,
                        Position = Geometrie.EnCentimetres(gardien.X, gardien.Y),
                        Issue = "capte",
                    });
                    Obtenir(etat, gardien, "gardien", evenements);
                    return;
                }
            }
        }
        Sortir(etat, LigneDeBut, t.XDuBut, y, h, evenements, suite);
    }

    /// <summary>La ligne « tir », écrite quand son issue est connue (R54 à R56) : au pas de la frappe, avec « pas_fin », puis « repli » (R113) quand RepliDuTir est vrai.</summary>
    private static Evenement LigneDuTir(EtatDuMatch etat, Frappe f, string issue, JoueurSurLeTerrain? contreur)
    {
        Tir t = f.Tir!;
        return new Evenement
        {
            Pas = f.Pas,
            Genre = "tir",
            Joueur = f.Passeur.Numero,
            Equipe = f.Passeur.Equipe,
            Position = Geometrie.EnCentimetres(f.X0, f.Y0),
            Issue = issue,
            ChampsPropres = new[]
            {
                new Champ("vise_but", Valeur.Point(Geometrie.EnCentimetres(t.ViseY, t.ViseH))),
                new Champ("franchit", t.Franchit is (double y, double h) ? Valeur.Point(Geometrie.EnCentimetres(y, h)) : Valeur.Nul),
                new Champ("contre_par", contreur == null
                    ? Valeur.Nul
                    : Valeur.Objet(new[] { new Champ("equipe", Valeur.De(contreur.Equipe)), new Champ("numero", Valeur.De(contreur.Numero)) })),
                new Champ("pas_fin", Valeur.De(etat.Pas)),
            }.Concat(t.Repli == null ? Array.Empty<Champ>() : new[] { new Champ(ListeDActions.ParametreRepli, Valeur.De(t.Repli)) }).ToArray(),
        };
    }

    /// <summary>La ligne d'une frappe en cours qui se termine sans contact : « sortie » ou « sans_suite » pour une passe, « non_cadre » ou « sans_suite » pour un tir.</summary>
    private static Evenement LigneDeFinDeFrappe(EtatDuMatch etat, Frappe f, bool finDePeriode, double x, double y) =>
        f.Tir != null
            ? LigneDuTir(etat, f, finDePeriode ? "sans_suite" : "non_cadre", null)
            : LigneDeLaFrappe(etat, f, finDePeriode ? "sans_suite" : "sortie", x, y, null);
}

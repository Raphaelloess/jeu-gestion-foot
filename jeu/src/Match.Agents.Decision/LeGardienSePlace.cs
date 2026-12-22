using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LE GARDIEN SE PLACE (chantier 2 de l'audit du 2026-12-20 : R136, R137 et R138, 1 ; spécification
/// specs/moteur-de-match/05-chantier-2-tir-et-gardien.md). La cible du gardien se calcule là où R68 se calculait, avant
/// les cibles de champ. Dans l'ordre, la première vraie l'emporte :
/// - R138, 1, FERMER : un adversaire tient le ballon à « gardien.distance_fermeture » ou moins de lui, et aucun de ses
///   partenaires n'est strictement plus près de ce porteur (l'attaquant est « seul »). Cible : le ballon, allure 1,
///   motif « fermeture_gardien ». Il ne prend pas le ballon dans les pieds : il réduit l'angle, posture basse (R135, 3).
/// - R138, 2, SORTIR : dans la Physique (SortieDuGardien.cs), où se calcule le temps d'accès de R57.
/// - R138, 3, TENIR : R136, sur la bissectrice de l'angle poteau – ballon – poteau, à l'avancée a de sa ligne ; R137
///   fait grandir a quand le ballon est loin. Éteintes : R68, la droite centre du but – ballon.
/// Toute cible est bornée à sa surface de réparation (loi 12).
///
/// COMPORTEMENT RÉEL REPRODUIT (fiche recherche/tactique/10, G1 à G8) : un gardien se place sur la bissectrice de l'angle
/// que le ballon fait avec ses poteaux, monte quand le ballon est loin, ferme l'attaquant seul à bout portant, et ne
/// reste jamais entre deux. Aucun chiffre n'est visé. SANS SOURCE : les points C2-20 à C2-25 de la spécification.
///
/// LOT 13 (2026-12-22, R193 à R195, éteintes dans le jeu ; code dans Lot13.cs, appelé par <see cref="CibleDuGardien"/> après
/// « fermer ») : pendant le vol d'une passe attendue, le gardien lit le ballon là où elle arrive (R193) ; il ne s'avance
/// que si cela laisse moins de but ouvert, tir immédiat et passe suivante compris (R194 : R163 devient un plafond) ; il
/// s'arrête quand le ballon arrive au tireur puis s'ajuste en pas chassés (R195 : seule son allure change). Éteintes :
/// tout ce qui est écrit ci-dessus, au bit près.
///
/// LECTURE RETENUE pour l'égalité de R138, 1 (relecture, point 4) : « seul » si aucun partenaire n'est STRICTEMENT plus
/// près du porteur que le gardien. Aucun tirage. Rien n'est gardé d'un pas à l'autre.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>R137 : l'avancée du gardien pour un ballon à « d » mètres du centre de son but. Sans R137 : « gardien.avancee_tir ».</summary>
    public double AvanceeDuGardien(double d)
    {
        ModeleDuTir m = _modeleDuTir;
        if (!TirEtGardien.GardienQuiMonte) return m.AvanceeTir;
        return m.AvanceeTir + (m.AvanceeLoin - m.AvanceeTir) * Maths.Borner((d - m.DistanceMaxDuTir) / (m.DistanceLoin - m.DistanceMaxDuTir), 0.0, 1.0);
    }

    /// <summary>
    /// R136 (et R137) dans le repère du but gardé : « profondeur », la distance du ballon à la ligne de but ; « y », sa
    /// largeur (poteaux en ±3,66). Rend la cible (profondeur ; y), bornée à la surface.
    /// 1. La bissectrice de l'angle poteau – ballon – poteau, au ballon : la somme des deux directions unitaires vers les poteaux.
    /// 2. La cible : le point de cette bissectrice à l'avancée a de la ligne de but.
    /// 3. Ballon à a ou moins de la ligne : le point à a sur la droite centre – ballon (le cas de R68).
    /// R157 (chantier 4, éteinte dans le jeu) corrige le défaut de ce calcul, qui sort le gardien de ses poteaux quand le
    /// ballon est sur un côté : la cible est alors à a du pied I de la bissectrice sur la ligne de but, vers le ballon.
    /// R163 (lot de corrections du diagnostic, éteinte dans le jeu ; sans effet sans R157) : « porteeDePlongeon » est le
    /// r_p du gardien (R135, 5, sa taille) ; a devient max(a de R137 ; borner(|B − I| − x* ; « gardien.avancee_tir » ;
    /// « gardien.avancee_max_tir »)), x* = r_p / tan(α/2), α l'angle sous lequel le ballon voit le but. Sans portée donnée
    /// (les anciens appels), R163 ne joue pas.
    /// R194 (lot 13, éteinte dans le jeu) : « avancee », donnée, remplace l'avancée de R137 et R163 (c'est Place(Z ; a) de
    /// la spécification 13 : la cible de R157 pour une avancée choisie, bornes comprises). Sans R157, elle n'est pas lue.
    /// </summary>
    public (double Profondeur, double Y) CibleSurLaBissectrice(double profondeur, double y, double? porteeDePlongeon = null, double? avancee = null)
    {
        double d = Maths.Racine(profondeur * profondeur + y * y);
        double a = AvanceeDuGardien(d);
        double cp, cy;
        if (DefenseCollective.GardienEntreSesPoteaux)
        {
            // R157 (chantier 4, éteinte dans le jeu) : I, le pied de la bissectrice sur la ligne de but (théorème de la
            // bissectrice : il partage le but dans le rapport des distances du ballon aux poteaux) ; la cible est à
            // min(a ; |B − I|) de I vers le ballon (un arc autour de I), son y borné aux poteaux, puis à la surface.
            double versG = -ModeleDuTir.DemiLargeurDuBut - y, versD = ModeleDuTir.DemiLargeurDuBut - y;
            double nG = Maths.Racine(profondeur * profondeur + versG * versG), nD = Maths.Racine(profondeur * profondeur + versD * versD);
            double yI = -ModeleDuTir.DemiLargeurDuBut + 2.0 * ModeleDuTir.DemiLargeurDuBut * nG / (nG + nD);
            double versB = Maths.Racine(profondeur * profondeur + (y - yI) * (y - yI));
            // R163 : il s'avance jusqu'à ce que son plongeon couvre le demi-angle du tireur, sans quitter sa surface de but.
            if (_correctionsDuDiagnostic.GardienQuiFermeLAngle && porteeDePlongeon is double rp)
                a = AvanceeQuiFermeLAngle(a, profondeur, y, nG, nD, versB, rp);
            // R194 : l'avancée que le gardien a choisie (jamais plus que ce plafond, jamais moins que « gardien.avancee_tir »).
            if (avancee is double choisie) a = choisie;
            double avance = a < versB ? a : versB;
            cp = versB > 0.0 ? avance * profondeur / versB : 0.0;
            cy = versB > 0.0 ? yI + avance * (y - yI) / versB : yI;
            cy = Maths.Borner(cy, -ModeleDuTir.DemiLargeurDuBut, ModeleDuTir.DemiLargeurDuBut);
        }
        else if (profondeur <= a)
        {
            // Ballon sur le centre du but : pas de droite ; il avance dans l'axe, comme R68.
            cp = d > 0.0 ? a * profondeur / d : a;
            cy = d > 0.0 ? a * y / d : 0.0;
        }
        else
        {
            double gy = -ModeleDuTir.DemiLargeurDuBut - y, dy = ModeleDuTir.DemiLargeurDuBut - y;
            double ng = Maths.Racine(profondeur * profondeur + gy * gy), nd = Maths.Racine(profondeur * profondeur + dy * dy);
            double bisP = -profondeur / ng - profondeur / nd, bisY = gy / ng + dy / nd;
            double s = (a - profondeur) / bisP;
            cp = a;
            cy = y + s * bisY;
        }
        return BornerALaSurface(cp, cy);
    }

    /// <summary>
    /// R194, 1 : a_max, l'avancée que R137 et R163 donnent pour un ballon en (profondeur ; y), repère du but gardé : le
    /// plafond des avancées que le gardien essaie. Les mêmes opérations que <see cref="CibleSurLaBissectrice"/> avec R157.
    /// </summary>
    public double PlafondDeLAvancee(double profondeur, double y, double porteeDePlongeon)
    {
        double a = AvanceeDuGardien(Maths.Racine(profondeur * profondeur + y * y));
        if (!_correctionsDuDiagnostic.GardienQuiFermeLAngle) return a;
        double versG = -ModeleDuTir.DemiLargeurDuBut - y, versD = ModeleDuTir.DemiLargeurDuBut - y;
        double nG = Maths.Racine(profondeur * profondeur + versG * versG), nD = Maths.Racine(profondeur * profondeur + versD * versD);
        double yI = -ModeleDuTir.DemiLargeurDuBut + 2.0 * ModeleDuTir.DemiLargeurDuBut * nG / (nG + nD);
        double versB = Maths.Racine(profondeur * profondeur + (y - yI) * (y - yI));
        return AvanceeQuiFermeLAngle(a, profondeur, y, nG, nD, versB, porteeDePlongeon);
    }

    /// <summary>
    /// R163, 1 à 4 : l'avancée qui ferme l'angle. « aDeR137 » : l'avancée de R136 et R137 ; (uB ; vB) le ballon lu, repère du
    /// but gardé ; nG et nD ses distances aux poteaux ; « versB » = |B − I| ; « rp » la portée de plongeon du gardien.
    /// tan(α/2) = 7,32 × u_B / (n_g × n_d + u_B² + v_B² − 3,66²) ; x* = r_p / tan(α/2) ;
    /// a = max(a_R137 ; borner(|B − I| − x* ; avancee_tir ; avancee_max_tir)). Ballon sur la ligne de but ou derrière
    /// (u_B ≤ 0), ou angle nul : a de R137. Le temps de vol n'entre pas dans le placement (point sans source CD-16).
    /// </summary>
    public double AvanceeQuiFermeLAngle(double aDeR137, double uB, double vB, double nG, double nD, double versB, double rp)
    {
        if (!(uB > 0.0)) return aDeR137;
        double denominateur = nG * nD + uB * uB + vB * vB - ModeleDuTir.DemiLargeurDuBut * ModeleDuTir.DemiLargeurDuBut;
        if (!(denominateur > 0.0)) return aDeR137;
        double tangente = 2.0 * ModeleDuTir.DemiLargeurDuBut * uB / denominateur;
        if (!(tangente > 0.0)) return aDeR137;
        double ferme = Maths.Borner(versB - rp / tangente, _modeleDuTir.AvanceeTir, _modeleDuTir.AvanceeMaxTir);
        return aDeR137 > ferme ? aDeR137 : ferme;
    }

    /// <summary>R135, 5 : la portée de plongeon r_p d'un gardien, lue sur sa taille (ce que tout le monde voit de lui).</summary>
    private double PorteeDePlongeonDe(JoueurVu g) =>
        _modeleDuTir.DeplacementPlongeon + _modeleDuTir.PartExtension * (g.Attribut("taille") / 100.0);

    /// <summary>Loi 12 : une cible du gardien reste dans sa surface de réparation (de sa ligne à 16,5 m ; 20,16 m de part et d'autre de l'axe).</summary>
    private static (double Profondeur, double Y) BornerALaSurface(double profondeur, double y) =>
        (Maths.Borner(profondeur, 0.0, ModeleDuTir.ProfondeurDeLaSurface), Maths.Borner(y, -ModeleDuTir.DemiLargeurDeLaSurface, ModeleDuTir.DemiLargeurDeLaSurface));

    /// <summary>
    /// La cible du gardien « g » à ce pas (R138, 1 ; puis R136 et R137 ; sinon « r68 », la cible de R68 déjà calculée).
    /// (ballonX ; ballonY) : le ballon lu (R66). À la mise en place, personne ne ferme : il se pose sur sa cible de « tenir ».
    /// </summary>
    private Cible CibleDuGardien(PhotoDeLInstant photo, JoueurVu g, double ballonX, double ballonY, bool pourLaMiseEnPlace, Cible r68)
    {
        int sens = photo.SensDe(g.Equipe);
        // Le repère du but qu'il garde : profondeur depuis sa ligne (son but est à l'opposé du sens d'attaque de son équipe).
        double Profondeur(double x) => sens * x + _longueur / 2.0;
        double EnX(double profondeur) => sens * (profondeur - _longueur / 2.0);

        if (TirEtGardien.GardienSortOuTient && !pourLaMiseEnPlace && _modeleDuTir.DistanceFermeture > 0.0
            && photo.Ballon.Etat == BallonSurLeTerrain.Tenu && photo.Ballon.EquipeDuPorteur is string equipe && equipe != g.Equipe)
        {
            double versLui = Distance(g.X, g.Y, photo.Ballon.X, photo.Ballon.Y);
            if (versLui <= _modeleDuTir.DistanceFermeture)
            {
                bool seul = true;
                foreach (JoueurVu j in photo.Joueurs)
                    if (j.Equipe == g.Equipe && !j.EstGardien && Distance(j.X, j.Y, photo.Ballon.X, photo.Ballon.Y) < versLui) seul = false;
                if (seul)
                {
                    (double fp, double fy) = BornerALaSurface(Profondeur(photo.Ballon.X), photo.Ballon.Y);
                    return new Cible(EnX(fp), fy, 1.0, ModeleDuTir.MotifFermetureDuGardien);
                }
            }
        }
        if (!TirEtGardien.GardienSurLaBissectrice) return r68;
        // Lot 13 (éteint dans le jeu) : le ballon lu (R193), l'avancée (R194), la cible, l'allure (R195). Jamais à la mise en place.
        if (GardienAuTir && !pourLaMiseEnPlace) return CibleDuGardienAuTir(photo, g, ballonX, ballonY, r68.Allure);
        (double cp, double cy) = CibleSurLaBissectrice(Profondeur(ballonX), ballonY, PorteeDePlongeonDe(g));
        return new Cible(EnX(cp), cy, r68.Allure, MotifGardien);
    }
}

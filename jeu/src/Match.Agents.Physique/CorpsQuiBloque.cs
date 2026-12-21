using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Chantier 4 de l'audit du 2026-12-20, R155 « le porteur ne traverse plus un défenseur » (spécification
/// specs/moteur-de-match/07-chantier-4-defense-collective.md, section 2), ÉTEINTE PAR DÉFAUT, et la part de la Physique
/// des compteurs hors journal « Défense collective » (section 5 : (a), (d), (e), (g)).
///
/// CE QUE LA RÈGLE REPRODUIT : un défenseur debout sur le chemin du porteur l'oblige à l'éviter, à le dribbler ou à
/// s'arrêter ; il « fait écran » de son corps (fiches de la Recherche citées par la spécification, section 1). Avant elle,
/// les joueurs n'avaient pas de corps : le porteur passait au travers d'un défenseur bien placé.
///
/// LA RÈGLE : après le déplacement de tous les joueurs du pas (opération 4) et avant le ballon (opérations 5 à 7), pour
/// le joueur qui tient le ballon (pas le gardien, ballon en main ; pas un joueur que la situation déplace). S : sa place
/// au début du pas ; F : sa place après R8. Un « adversaire devant » : un adversaire, gardien compris, non éliminé (R84),
/// dont la direction depuis S fait avec S→F un angle d'au plus « dribble.angle_devant ». Si le segment [S, F] passe à
/// moins de « corps.rayon » de la place de fin de pas de cet adversaire, le porteur s'arrête au premier point du segment
/// à « corps.rayon » de lui, vitesse nulle. S'il y était déjà en S, tout déplacement qui l'en rapproche est annulé (F = S,
/// vitesse nulle) ; s'en écarter reste permis. La conduite arrêtée se termine : sa ligne « conduite » porte le champ
/// « bloquee_par » (le numéro de l'adversaire), et le porteur décide au pas suivant (l'état le dit à la Décision).
/// Ni faute, ni duel, ni tirage. Éteinte : rien ne se calcule, le journal est celui d'avant.
///
/// POUR L'ÉTEINDRE : <see cref="CorpsQuiBloque"/> à faux (c'est le cas dans le jeu). « corps.rayon » est demandée au
/// fichier de réglages dans tous les cas (une valeur jamais demandée serait listée « non lue » dans l'en-tête).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Le champ propre de la ligne « conduite » qu'ajoute R155 : le numéro de l'adversaire qui a arrêté le porteur.</summary>
    public const string ChampBloqueePar = "bloquee_par";

    /// <summary>R155, éteinte par défaut : vrai, le porteur ne traverse plus un adversaire devant lui.</summary>
    public bool CorpsQuiBloque { get; init; }

    /// <summary>Chantier 4 : les compteurs hors journal « Défense collective (R149 à R157) », les mêmes que ceux de la Décision.</summary>
    public CompteursDeLaDefenseCollective CompteursDeLaDefenseCollective { get; init; } = new();

    // « corps.rayon » (m) et « dribble.angle_devant » (degrés, relue : la Décision la lit pour R47).
    private double _corpsRayon, _cosDevant;

    private void DemanderLesReglagesDuCorps(LecteurDeReglages reglages)
    {
        _corpsRayon = reglages.Demander("corps.rayon");
        if (!(_corpsRayon > 0.0))
            throw MauvaisReglage("corps.rayon", _corpsRayon, "un nombre de mètres plus grand que 0 : la distance sous laquelle le porteur ne passe pas devant un adversaire (R155)");
        double angle = reglages.Demander("dribble.angle_devant");
        _cosDevant = Maths.Cosinus(angle * DegresEnRadians);
    }

    // ---- La mémoire des compteurs (jamais lue par une règle) : qui tenait le ballon, et où, aux derniers pas.
    private readonly int[] _histoRang = new int[CompteursDeLaDefenseCollective.PasDeLaFenetre];
    private readonly long[] _histoPas = Enumerable.Repeat(long.MinValue, CompteursDeLaDefenseCollective.PasDeLaFenetre).ToArray();
    private readonly double[] _histoX = new double[CompteursDeLaDefenseCollective.PasDeLaFenetre];
    private readonly double[] _histoY = new double[CompteursDeLaDefenseCollective.PasDeLaFenetre];
    private readonly Queue<(long Pas, int Rang)> _taclesRecents = new();
    private readonly Queue<(long Pas, int Rang)> _arretsRecents = new();
    // Le porteur arrêté par R155 dont on attend la décision suivante (compteur (e)).
    private (int Rang, long Pas)? _arretEnAttente;

    /// <summary>
    /// R155. « sx, sy » : la place du porteur au début du pas (avant l'opération 4). Rend vrai s'il a été arrêté.
    /// Le premier point de [S, F] à « corps.rayon » de l'adversaire A : |S + t (F − S) − A| = r, la plus petite racine,
    /// gardée si elle est entre 0 et 1.
    /// </summary>
    private bool ArreterLePorteurDevantUnCorps(EtatDuMatch etat, JoueurSurLeTerrain porteur, double sx, double sy, List<Evenement> evenements)
    {
        double dx = porteur.X - sx, dy = porteur.Y - sy;
        double longueur = Maths.Racine(dx * dx + dy * dy);
        if (longueur == 0.0) return false;
        double premier = double.PositiveInfinity;
        JoueurSurLeTerrain? bloqueur = null;
        // Les joueurs sont rangés par équipe puis par numéro : « < » garde le premier à égalité.
        foreach (JoueurSurLeTerrain a in etat.Joueurs)
        {
            if (a.Equipe == porteur.Equipe || EstElimine(a.ElimineJusquAuPas, etat.Pas)) continue;
            double ax = a.X - sx, ay = a.Y - sy;
            double na = Maths.Racine(ax * ax + ay * ay);
            // Devant : l'angle entre S→A et S→F est d'au plus « dribble.angle_devant ». Un adversaire posé sur S est devant.
            if (na > 0.0 && (ax * dx + ay * dy) / (na * longueur) < _cosDevant - MargeDeCalcul) continue;
            double t;
            if (na <= _corpsRayon)
            {
                // Déjà au contact : seul un déplacement qui rapproche est annulé.
                double fx = porteur.X - a.X, fy = porteur.Y - a.Y;
                if (Maths.Racine(fx * fx + fy * fy) < na) t = 0.0;
                else continue;
            }
            else
            {
                double qa = longueur * longueur;
                double qb = -2.0 * (ax * dx + ay * dy);
                double qc = na * na - _corpsRayon * _corpsRayon;
                double discriminant = qb * qb - 4.0 * qa * qc;
                if (discriminant < 0.0) continue;
                t = (-qb - Maths.Racine(discriminant)) / (2.0 * qa);
                if (t < 0.0 || t > 1.0) continue;
            }
            if (t < premier) { premier = t; bloqueur = a; }
        }
        if (bloqueur == null) return false;

        porteur.X = sx + premier * dx;
        porteur.Y = sy + premier * dy;
        porteur.Vx = 0.0;
        porteur.Vy = 0.0;
        CompteursDeLaDefenseCollective c = CompteursDeLaDefenseCollective;
        if (_conduite != null && ReferenceEquals(_conduite.Porteur, porteur))
        {
            FinirLaConduite(etat, porteur.X, porteur.Y, evenements, bloqueur.Numero);
            // Le porteur décide au pas suivant : l'état le dit à la Décision, tant qu'il tient ce ballon.
            etat.ConduiteBloquee = new ConduiteBloquee(porteur, etat.Pas);
            c.ConduitesArretees++;
            int rang = RangDe(etat, porteur);
            _arretsRecents.Enqueue((etat.Pas, rang));
            _arretEnAttente = (rang, etat.Pas);
        }
        else c.PasRetenusSansConduite++;
        return true;
    }

    // ------------------------------------------------------------------ les compteurs (hors journal)

    /// <summary>Compteur (e) : ce que fait, à sa décision suivante, le porteur que R155 a arrêté. Lu sur les gestes acceptés du pas, avant les duels.</summary>
    private void CompterApresLArret(EtatDuMatch etat, Geste?[] gestes)
    {
        if (_arretEnAttente is not (int rang, long pas) || etat.Pas <= pas) return;
        CompteursDeLaDefenseCollective c = CompteursDeLaDefenseCollective;
        if (etat.Ballon.Etat != BallonSurLeTerrain.Tenu || !ReferenceEquals(etat.Ballon.Porteur, etat.Joueurs[rang]))
        {
            c.NoterApresLArret("perte");
            _arretEnAttente = null;
            return;
        }
        string? suite = gestes[rang]?.Nom switch
        {
            ListeDActions.Dribbler => "dribble",
            "PASSER" or "CENTRER" or "DEGAGER" => "passe",
            "TIRER" => "tir",
            "CONDUIRE" => "conduite",
            "TEMPORISER" => "temporisation",
            _ => null,
        };
        if (suite == null) return;
        c.NoterApresLArret(suite);
        _arretEnAttente = null;
    }

    /// <summary>Compteurs (a) et (d) : un tacle qui fait un duel, sur ce porteur, à ce pas ; « gagne » : le défenseur prend le ballon.</summary>
    private void CompterLeTacle(EtatDuMatch etat, PhotoDeLInstant photo, int rangPorteur, bool gagne)
    {
        CompteursDeLaDefenseCollective c = CompteursDeLaDefenseCollective;
        _taclesRecents.Enqueue((etat.Pas, rangPorteur));
        while (_taclesRecents.Count > 0 && _taclesRecents.Peek().Pas <= etat.Pas - CompteursDeLaDefenseCollective.PasDeLaFenetre) _taclesRecents.Dequeue();
        // « En zone » : le porteur est à « axe.distance_danger » ou moins du centre du but qu'il attaque (R97).
        JoueurVu p = photo.Joueurs[rangPorteur];
        double butX = SensDe(p.Equipe) * etat.Longueur / 2.0;
        double dx = p.X - butX;
        bool enZone = c.DistanceDeDanger > 0.0 && Maths.Racine(dx * dx + p.Y * p.Y) <= c.DistanceDeDanger;
        if (enZone) { c.TaclesTentesEnZone++; if (gagne) c.TaclesGagnesEnZone++; }
        else { c.TaclesTentesHorsZone++; if (gagne) c.TaclesGagnesHorsZone++; }
    }

    /// <summary>Compteurs (a) et (g) : au pas d'un tir accepté, sur la photo du pas et les cibles décidées.</summary>
    private void CompterLeTir(EtatDuMatch etat, PhotoDeLInstant photo, int rang, Deplacement?[] deplacements)
    {
        CompteursDeLaDefenseCollective c = CompteursDeLaDefenseCollective;
        JoueurVu tireur = photo.Joueurs[rang];
        double butX = SensDe(tireur.Equipe) * etat.Longueur / 2.0;
        c.Tirs++;
        // (g) : le |v| de la cible du gardien adverse à ce pas (v = ±y : la valeur absolue est la même).
        for (int i = 0; i < photo.Joueurs.Count; i++)
        {
            JoueurVu g = photo.Joueurs[i];
            if (!g.EstGardien || g.Equipe == tireur.Equipe || deplacements[i] is not Deplacement d) continue;
            c.TirsAvecUneCibleDuGardien++;
            double v = Maths.Absolu(d.CibleY);
            c.SommeDesVDeLaCibleDuGardien += v;
            if (v > DemiLargeurDuBut + MargeDeCalcul) c.CiblesDuGardienHorsDesPoteaux++;
            break;
        }
        double versLeBut = Maths.Racine((tireur.X - butX) * (tireur.X - butX) + tireur.Y * tireur.Y);
        if (versLeBut > CompteursDeLaDefenseCollective.DistanceDesTirsProches) return;
        c.TirsProches++;
        // Les mètres parcourus ballon au pied dans la fenêtre : on remonte les pas où il tenait le ballon, sans trou.
        double metres = 0.0, x = tireur.X, y = tireur.Y;
        for (long pas = etat.Pas - 1; pas > etat.Pas - CompteursDeLaDefenseCollective.PasDeLaFenetre; pas--)
        {
            int k = (int)(((pas % _histoPas.Length) + _histoPas.Length) % _histoPas.Length);
            if (_histoPas[k] != pas || _histoRang[k] != rang) break;
            metres += Maths.Racine((x - _histoX[k]) * (x - _histoX[k]) + (y - _histoY[k]) * (y - _histoY[k]));
            x = _histoX[k];
            y = _histoY[k];
        }
        c.MetresConduitsAvantLeTir += metres;
        long tacles = _taclesRecents.Count(t => t.Rang == rang && t.Pas > etat.Pas - CompteursDeLaDefenseCollective.PasDeLaFenetre);
        c.TaclesTentesAvantLeTir += tacles;
        if (tacles > 0) c.TirsProchesApresUnTacle++;
        while (_arretsRecents.Count > 0 && _arretsRecents.Peek().Pas <= etat.Pas - CompteursDeLaDefenseCollective.PasDeLaFenetre) _arretsRecents.Dequeue();
        c.ConduitesArreteesAvantLeTir += _arretsRecents.Count(t => t.Rang == rang);
        // Un défenseur de champ à 2 m ou moins ; les défenseurs de champ dans le triangle tireur-poteaux (mesure P12).
        bool proche = false;
        long dansLeTriangle = 0;
        foreach (JoueurVu a in photo.Joueurs)
        {
            if (a.Equipe == tireur.Equipe || a.EstGardien) continue;
            if (Maths.Racine((a.X - tireur.X) * (a.X - tireur.X) + (a.Y - tireur.Y) * (a.Y - tireur.Y)) <= CompteursDeLaDefenseCollective.DistanceDuDefenseurProche) proche = true;
            if (DansLeTriangle(a.X, a.Y, tireur.X, tireur.Y, butX, -DemiLargeurDuBut, butX, DemiLargeurDuBut)) dansLeTriangle++;
        }
        if (proche) c.TirsProchesAvecUnDefenseurProche++;
        c.DefenseursDansLeTriangle += dansLeTriangle;
        if (dansLeTriangle > 0) c.TirsProchesAvecUnDefenseurDansLeTriangle++;
    }

    /// <summary>Le point P est-il dans le triangle ABC (bords compris) : les trois produits vectoriels ont le même signe.</summary>
    private static bool DansLeTriangle(double px, double py, double ax, double ay, double bx, double by, double cx, double cy)
    {
        double d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
        double d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
        double d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
        bool negatif = d1 < 0.0 || d2 < 0.0 || d3 < 0.0, positif = d1 > 0.0 || d2 > 0.0 || d3 > 0.0;
        return !(negatif && positif);
    }

    /// <summary>La mémoire du compteur (a) : qui tient le ballon à la fin de ce pas, et où.</summary>
    private void NoterLePorteurDuPas(EtatDuMatch etat)
    {
        int k = (int)(((etat.Pas % _histoPas.Length) + _histoPas.Length) % _histoPas.Length);
        BallonSurLeTerrain b = etat.Ballon;
        if (b.Etat != BallonSurLeTerrain.Tenu || b.Porteur == null) { _histoPas[k] = long.MinValue; return; }
        _histoPas[k] = etat.Pas;
        _histoRang[k] = RangDe(etat, b.Porteur);
        _histoX[k] = b.Porteur.X;
        _histoY[k] = b.Porteur.Y;
    }
}

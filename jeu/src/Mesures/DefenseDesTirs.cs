using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Les mesures P12 (décision du board du 2026-12-13) : au moment de chaque tir, combien d'adversaires de champ se
/// trouvent entre le tireur et le but (dans le triangle tireur-poteaux), combien de tirs sont contrés, combien partent
/// de hors de la surface (et, depuis R113, combien sont des tirs de loin « faute de mieux »). Ce sont des signaux pour voir si la défense protège l'axe : jamais des cibles, jamais des seuils.
/// Tout vient du journal : le tir (position, issue) et la trame du pas d'avant (l'état où le tireur décide).
/// Calcul en entiers (centimètres), donc identique sur toute machine. Le moment mesuré est le pas d'avant le départ du
/// tir (l'état où le tireur décide), pas l'état de la fin du tir : ce n'est donc PAS la lecture de
/// specs/moteur-de-match/calculs/tirs_du_match.py, qui lit une trame plus tardive (d'où ses « 146 sur 155 »,
/// là où cette mesure en donne 155). Le triangle, lui, est le même.
/// </summary>
public sealed class DefenseDesTirs
{
    /// <summary>Le poteau est à 3,66 m du centre du but (but de 7,32 m).</summary>
    public const long DemiButCm = 366;
    /// <summary>La surface de réparation : 16,5 m de profondeur, 20,16 m de part et d'autre de l'axe.</summary>
    public const long SurfaceProfondeurCm = 1650, SurfaceDemiLargeurCm = 2016;

    // Conventions de MESURE de la retouche de l'axe du 2026-12-14 (ce ne sont pas des réglages du moteur : elles ne changent
    // rien au match, elles disent seulement où l'on regarde). Un test vérifie que la zone de danger reste celle du réglage
    // « axe.distance_danger » de donnees/reglages/agents.json, pour que les deux ne se séparent pas sans que cela se voie.
    /// <summary>La zone de danger : 25 m ou moins du centre du but, en centimètres.</summary>
    public const long ZoneDeDangerCm = 2500;
    /// <summary>« Sans preneur » : le défenseur de champ le plus proche est à plus de 8 m (le rayon de R78, réemployé par R101).</summary>
    public const long DistancePreneurCm = 800;
    /// <summary>Une passe reçue compte pour un tir si elle finit au plus 10 s avant lui ; « juste après », c'est 3 s au plus.</summary>
    public const long FenetreDeReceptionMs = 10000, JusteApresMs = 3000;

    /// <summary>Un tir : son pas, son équipe, son départ, son issue, et les adversaires de champ de la trame d'avant (rien si elle manque) ; la suite sert aux mesures de la retouche.</summary>
    private readonly record struct TirLu(long Pas, char Equipe, string Issue, PointCm Position, PointCm[]? Adversaires,
        int? Joueur, Trame? Avant, (char Equipe, int Numero)? Contreur, PointCm? Franchi, string? Repli);

    /// <summary>Une passe reçue : son pas de fin, l'équipe, celui qui l'a reçue (le toucheur s'il est de l'équipe, sinon le joueur visé), et où elle est arrivée.</summary>
    private readonly record struct PasseRecue(long PasFin, char Equipe, int Receveur, PointCm? Arrivee);

    private int? _gardienA, _gardienB, _meneurA, _meneurB;
    private int _pasParSeconde = 10;
    private readonly List<PasseRecue> _recues = new();
    // Toutes les trames du match, par pas. Un tir est écrit à sa fin, et un tir au vol long part de loin avant :
    // un tampon de taille fixe perdait la trame d'avant ces tirs (biais sur les tirs lointains). Rien n'annonce
    // le départ d'un tir dans le journal, on garde donc tout ; l'objet vit le temps d'un match.
    private readonly SortedDictionary<long, Trame> _trames = new();
    private readonly List<TirLu> _tirs = new();

    public void LireLEntete(Entete e)
    {
        _gardienA = e.EquipeA.Facultatifs.Gardien;
        _gardienB = e.EquipeB.Facultatifs.Gardien;
        _meneurA = e.EquipeA.Facultatifs.MeneurLigne;
        _meneurB = e.EquipeB.Facultatifs.MeneurLigne;
        _pasParSeconde = e.PasParSeconde;
    }

    private static PointCm? LirePoint(Valeur? v)
    {
        if (v == null || v.Sorte != SorteDeValeur.Liste || v.Elements.Count != 2 || !v.Elements[0].EstNombre || !v.Elements[1].EstNombre) return null;
        return new PointCm(Geometrie.EnCentimetres(v.Elements[0].EnReel()), Geometrie.EnCentimetres(v.Elements[1].EnReel()));
    }

    /// <summary>Une passe d'issue « recue » : on garde de quoi retrouver, pour chaque tir, la dernière passe que son tireur a reçue.</summary>
    public void LireLaPasse(Evenement ev, char equipe)
    {
        if (ev.Issue != "recue" || (equipe != 'A' && equipe != 'B')) return;
        long pasFin = ev.ChampPropre("pas_fin") is Valeur f && f.Sorte == SorteDeValeur.Entier ? f.EnEntier() : ev.Pas;
        int? receveur = ev.ChampPropre("vise") is Valeur v && v.Sorte == SorteDeValeur.Entier ? (int)v.EnEntier() : null;
        // Le toucheur réel prime sur le joueur visé quand il est de l'équipe du passeur (c'est lui qui a le ballon).
        if (ev.ChampPropre("touche_par") is Valeur tp && tp.Sorte == SorteDeValeur.Objet
            && tp.Chercher("equipe") is Valeur te && te.Sorte == SorteDeValeur.Texte && te.EnTexte() == (equipe == 'A' ? Evenement.EquipeA : Evenement.EquipeB)
            && tp.Chercher("numero") is Valeur tn && tn.Sorte == SorteDeValeur.Entier)
            receveur = (int)tn.EnEntier();
        if (receveur == null) return;
        _recues.Add(new PasseRecue(pasFin, equipe, receveur.Value, LirePoint(ev.ChampPropre("arrivee"))));
    }

    public void LireLaTrame(Trame t)
    {
        _trames[t.Pas] = t;
    }

    public void LireLeTir(Evenement ev, char equipe)
    {
        if (ev.Position == null) return;
        // La dernière trame strictement avant le pas du tir : celle du pas d'avant, si le journal l'a écrite.
        // On recule pas à pas : les trames peuvent ne pas être écrites à chaque pas.
        Trame? avant = null;
        for (long p = ev.Pas - 1; p >= 0 && avant == null; p--)
            _trames.TryGetValue(p, out avant);
        PointCm[]? adversaires = null;
        if (avant != null && (equipe == 'A' || equipe == 'B'))
        {
            IReadOnlyList<JoueurDeTrame> joueurs = equipe == 'A' ? avant.JoueursB : avant.JoueursA;
            int? gardien = equipe == 'A' ? _gardienB : _gardienA;
            adversaires = joueurs.Where(j => j.Numero != gardien).Select(j => j.Position).ToArray();
        }
        (char, int)? contreur = null;
        if (ev.ChampPropre("contre_par") is Valeur cp && cp.Sorte == SorteDeValeur.Objet
            && cp.Chercher("equipe") is Valeur ce && ce.Sorte == SorteDeValeur.Texte
            && cp.Chercher("numero") is Valeur cn && cn.Sorte == SorteDeValeur.Entier)
            contreur = (ce.EnTexte() == Evenement.EquipeA ? 'A' : 'B', (int)cn.EnEntier());
        PointCm? franchi = LirePoint(ev.ChampPropre("franchit")) ?? LirePoint(ev.ChampPropre("vise_but"));
        // R113 : « repli » n'est écrit que par le moteur à agents, R113 allumée ; absent, rien n'est compté.
        string? repli = ev.ChampPropre("repli") is Valeur r && r.Sorte == SorteDeValeur.Texte ? r.EnTexte() : null;
        _tirs.Add(new TirLu(ev.Pas, equipe, ev.Issue ?? "", ev.Position.Value, adversaires, ev.Joueur, avant, contreur, franchi, repli));
    }

    /// <summary>Le signe du produit vectoriel (p - c) × (b - c), la brique du test « dans le triangle ».</summary>
    private static long Cote(PointCm p1, PointCm p2, PointCm p3) =>
        (p1.X - p3.X) * (p2.Y - p3.Y) - (p2.X - p3.X) * (p1.Y - p3.Y);

    /// <summary>Dans le triangle, bords compris (même règle que le calcul de référence).</summary>
    public static bool DansLeTriangle(PointCm p, PointCm a, PointCm b, PointCm c)
    {
        long d1 = Cote(p, a, b), d2 = Cote(p, b, c), d3 = Cote(p, c, a);
        bool neg = d1 < 0 || d2 < 0 || d3 < 0;
        bool pos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(neg && pos);
    }

    private static long Absolu(long x) => x < 0 ? -x : x;

    /// <summary>« sens » rend, pour un pas et une équipe, +1 ou -1 : le côté du but attaqué. Sans lui (en-tête incomplet), on ne mesure ni triangle ni surface.</summary>
    public void Finir(long[] q, bool enteteComplet, Func<long, bool, int> sens, long demiLongueurCm)
    {
        foreach (TirLu t in _tirs)
        {
            if (t.Issue == "contre") q[Catalogue.Rang(Catalogue.TirsContres)]++;
            if (t.Repli != null) q[Catalogue.Rang(Catalogue.TirsAvecRepliEcrit)]++;
            if (t.Repli == "oui") q[Catalogue.Rang(Catalogue.TirsDeRepli)]++;
            if (!enteteComplet || (t.Equipe != 'A' && t.Equipe != 'B')) continue;
            long butX = sens(t.Pas, t.Equipe == 'A') * demiLongueurCm;
            bool dansLaSurface = Absolu(butX - t.Position.X) <= SurfaceProfondeurCm && Absolu(t.Position.Y) <= SurfaceDemiLargeurCm;
            if (!dansLaSurface) q[Catalogue.Rang(Catalogue.TirsHorsSurface)]++;
            if (!dansLaSurface && t.Repli == "oui") q[Catalogue.Rang(Catalogue.TirsHorsSurfaceDeRepli)]++;
            MesurerLaRetouche(q, t, butX);
            if (t.Adversaires == null) continue;
            var poteauA = new PointCm(butX, -DemiButCm);
            var poteauB = new PointCm(butX, DemiButCm);
            int dedans = 0;
            foreach (PointCm j in t.Adversaires)
                if (DansLeTriangle(j, t.Position, poteauA, poteauB)) dedans++;
            q[Catalogue.Rang(Catalogue.TirsTriangle[dedans < 3 ? dedans : 3])]++;
            q[Catalogue.Rang(Catalogue.TirsMesuresDuTriangle)]++;
            q[Catalogue.Rang(Catalogue.TirsTriangleSomme)] += dedans;
        }
    }

    // ---- Retouche de l'axe du 2026-12-14 : six familles de mesures, toutes sur les positions réelles du journal. ----

    private static long Carre(PointCm a, PointCm b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);

    private static long Distance(long carre) => (long)(Maths.Racine(carre) + 0.5);

    private Trame? TrameDuPas(long pas) => _trames.TryGetValue(pas, out Trame? t) ? t : null;

    private static JoueurDeTrame? Trouver(Trame t, char equipe, int numero)
    {
        foreach (JoueurDeTrame j in equipe == 'A' ? t.JoueursA : t.JoueursB)
            if (j.Numero == numero) return j;
        return null;
    }

    private static string? Motif(JoueurDeTrame j)
    {
        foreach (Champ c in j.ChampsAjoutes)
            if (c.Nom == "motif" && c.Valeur.Sorte == SorteDeValeur.Texte) return c.Valeur.EnTexte();
        return null;
    }

    private int? Gardien(char equipe) => equipe == 'A' ? _gardienA : _gardienB;

    private static char Autre(char equipe) => equipe == 'A' ? 'B' : 'A';

    private IEnumerable<JoueurDeTrame> DeChamp(Trame t, char equipe) =>
        (equipe == 'A' ? t.JoueursA : t.JoueursB).Where(j => j.Numero != Gardien(equipe));

    /// <summary>Distance (au carré, en cm²) du défenseur de champ le plus proche de p, ou null s'il n'y en a pas.</summary>
    private long? PlusProche(Trame t, char defenseurs, PointCm p)
    {
        long? mini = null;
        foreach (JoueurDeTrame j in DeChamp(t, defenseurs))
        {
            long d = Carre(j.Position, p);
            if (mini == null || d < mini) mini = d;
        }
        return mini;
    }

    /// <summary>Distance d'un point à un segment, en centimètres (calcul en nombres à virgule, arrondi au centimètre).</summary>
    private static long DistanceAuSegment(PointCm p, PointCm a, PointCm b)
    {
        double abx = b.X - a.X, aby = b.Y - a.Y, apx = p.X - a.X, apy = p.Y - a.Y;
        double ab2 = abx * abx + aby * aby;
        double u = ab2 == 0.0 ? 0.0 : (apx * abx + apy * aby) / ab2;
        if (u < 0.0) u = 0.0;
        if (u > 1.0) u = 1.0;
        double dx = p.X - (a.X + u * abx), dy = p.Y - (a.Y + u * aby);
        return (long)(Maths.Racine(dx * dx + dy * dy) + 0.5);
    }

    private void MesurerLaRetouche(long[] q, TirLu t, long butX)
    {
        char att = t.Equipe, def = Autre(att);
        void Plus(string nom, long v = 1) => q[Catalogue.Rang(nom)] += v;
        var but = new PointCm(butX, 0);
        var poteauA = new PointCm(butX, -DemiButCm);
        var poteauB = new PointCm(butX, DemiButCm);
        Trame? avant = t.Avant;

        // 1. Le triangle une seconde avant le départ, depuis la place qu'avait alors le tireur.
        if (t.Joueur is int tireur && TrameDuPas(t.Pas - _pasParSeconde) is Trame uneSeconde && Trouver(uneSeconde, att, tireur) is JoueurDeTrame tireurAvant)
        {
            int dedans = 0;
            foreach (JoueurDeTrame j in DeChamp(uneSeconde, def))
                if (DansLeTriangle(j.Position, tireurAvant.Position, poteauA, poteauB)) dedans++;
            Plus(Catalogue.TirsTriangleAvantMesures);
            if (dedans == 0) Plus(Catalogue.TirsTriangleAvantOuverts);
            Plus(Catalogue.TirsTriangleAvantSomme, dedans);
        }

        // 2. Au tir : les défenseurs de champ par motif, et le chemin qu'ils ont fait pendant la seconde d'avant (la distance
        // qui leur reste jusqu'à leur cible n'est pas écrite dans le journal : le chemin déjà fait est ce qu'on en voit).
        if (avant != null)
        {
            Trame? uneSecondeAvant = TrameDuPas(avant.Pas - _pasParSeconde);
            Plus(Catalogue.TirsRolesMesures);
            foreach (JoueurDeTrame j in DeChamp(avant, def))
            {
                string? rang = Motif(j) switch
                {
                    "cadrage" => Catalogue.TirsRolesCadrage,
                    "couverture" => Catalogue.TirsRolesCouverture,
                    "fermeture_axe" => Catalogue.TirsRolesFermeture,
                    "marquage" => Catalogue.TirsRolesMarquage,
                    _ => null,
                };
                if (rang == null) continue;
                Plus(rang);
                if (uneSecondeAvant != null && Trouver(uneSecondeAvant, def, j.Numero) is JoueurDeTrame avantLui)
                {
                    Plus(Catalogue.TirsRolesCheminMesures);
                    Plus(Catalogue.TirsRolesCheminCm, Distance(Carre(j.Position, avantLui.Position)));
                }
            }

            // 4. Le ballon plus bas que la ligne défensive : plus près de la ligne de but que le meneur de la ligne.
            int? meneur = def == 'A' ? _meneurA : _meneurB;
            if (meneur is int m && Trouver(avant, def, m) is JoueurDeTrame chef)
            {
                Plus(Catalogue.TirsLigneMesures);
                if (Absolu(butX - avant.Ballon.Position.X) < Absolu(butX - chef.Position.X)) Plus(Catalogue.TirsBallonSousLaLigne);
            }

            // 6b. Les attaquants de la zone de danger (le tireur exclu) dont le défenseur de champ le plus proche est à plus de 8 m.
            Plus(Catalogue.TirsAttaquantsMesures);
            int sansPreneur = 0;
            foreach (JoueurDeTrame a in DeChamp(avant, att))
            {
                if (a.Numero == t.Joueur || Carre(a.Position, but) > ZoneDeDangerCm * ZoneDeDangerCm) continue;
                Plus(Catalogue.TirsAttaquantsDeLaZone);
                if (PlusProche(avant, def, a.Position) is long d && d > DistancePreneurCm * DistancePreneurCm)
                {
                    sansPreneur++;
                    Plus(Catalogue.TirsAttaquantsSansPreneur);
                }
            }
            if (sansPreneur > 0) Plus(Catalogue.TirsAvecAttaquantSansPreneur);
        }

        // 3 et 6a. La dernière passe reçue par le tireur, au plus 10 s avant le départ : le délai, la zone, et le défenseur le plus proche une seconde avant.
        if (t.Joueur is int numero)
        {
            PasseRecue? derniere = null;
            foreach (PasseRecue r in _recues)
                if (r.Equipe == att && r.Receveur == numero && r.PasFin <= t.Pas && (derniere == null || r.PasFin > derniere.Value.PasFin)) derniere = r;
            if (derniere is PasseRecue p)
            {
                long delaiMs = (t.Pas - p.PasFin) * 1000 / _pasParSeconde;
                if (delaiMs <= FenetreDeReceptionMs)
                {
                    Plus(Catalogue.TirsApresReception);
                    Plus(Catalogue.TirsReceptionDelaiMs, delaiMs);
                    PointCm? arrivee = p.Arrivee ?? (TrameDuPas(p.PasFin) is Trame fin ? fin.Ballon.Position : null);
                    if (delaiMs <= JusteApresMs && arrivee is PointCm lieu && Carre(lieu, but) <= ZoneDeDangerCm * ZoneDeDangerCm)
                        Plus(Catalogue.TirsJusteApresPasseDansLaZone);
                    if (TrameDuPas(p.PasFin - _pasParSeconde) is Trame avantReception && Trouver(avantReception, att, numero) is JoueurDeTrame lui
                        && PlusProche(avantReception, def, lui.Position) is long carre)
                    {
                        Plus(Catalogue.TirsSeulMesures);
                        Plus(Catalogue.TirsSeulDistanceCm, Distance(carre));
                        if (carre > DistancePreneurCm * DistancePreneurCm) Plus(Catalogue.TirsSeulAPlusDe8m);
                    }
                }
            }
        }

        // 5. Un tir contré : qui l'a contré, avec quel motif, à quelle distance de la trajectoire (départ du tir vers le point franchi de la ligne de but).
        if (t.Issue == "contre" && t.Contreur is (char equipeContreur, int numeroContreur) && avant != null && Trouver(avant, equipeContreur, numeroContreur) is JoueurDeTrame contreur)
        {
            Plus(Catalogue.TirsContresLus);
            Plus(equipeContreur == att ? Catalogue.TirsContresParLEquipeDuTireur : Catalogue.TirsContresParAdversaire);
            Plus(Motif(contreur) switch
            {
                "cadrage" => Catalogue.TirsContresMotifCadrage,
                "couverture" => Catalogue.TirsContresMotifCouverture,
                "fermeture_axe" => Catalogue.TirsContresMotifFermeture,
                "marquage" => Catalogue.TirsContresMotifMarquage,
                _ => Catalogue.TirsContresMotifAutre,
            });
            if (t.Franchi is PointCm f)
            {
                Plus(Catalogue.TirsContresDistanceMesures);
                Plus(Catalogue.TirsContresDistanceCm, DistanceAuSegment(contreur.Position, t.Position, new PointCm(butX, f.X) /* « franchit » s'écrit [y ; hauteur] : f.X est le y */));
            }
        }
    }
}

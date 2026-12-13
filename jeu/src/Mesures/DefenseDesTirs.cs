using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Les mesures P12 (décision du board du 2026-12-13) : au moment de chaque tir, combien d'adversaires de champ se
/// trouvent entre le tireur et le but (dans le triangle tireur-poteaux), combien de tirs sont contrés, combien partent
/// de hors de la surface. Ce sont des signaux pour voir si la défense protège l'axe : jamais des cibles, jamais des seuils.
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

    /// <summary>Un tir : son pas, son équipe, son départ, son issue, et les adversaires de champ de la trame d'avant (rien si elle manque).</summary>
    private readonly record struct TirLu(long Pas, char Equipe, string Issue, PointCm Position, PointCm[]? Adversaires);

    private int? _gardienA, _gardienB;
    // Toutes les trames du match, par pas. Un tir est écrit à sa fin, et un tir au vol long part de loin avant :
    // un tampon de taille fixe perdait la trame d'avant ces tirs (biais sur les tirs lointains). Rien n'annonce
    // le départ d'un tir dans le journal, on garde donc tout ; l'objet vit le temps d'un match.
    private readonly SortedDictionary<long, Trame> _trames = new();
    private readonly List<TirLu> _tirs = new();

    public void LireLEntete(Entete e)
    {
        _gardienA = e.EquipeA.Facultatifs.Gardien;
        _gardienB = e.EquipeB.Facultatifs.Gardien;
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
        _tirs.Add(new TirLu(ev.Pas, equipe, ev.Issue ?? "", ev.Position.Value, adversaires));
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
            if (!enteteComplet || (t.Equipe != 'A' && t.Equipe != 'B')) continue;
            long butX = sens(t.Pas, t.Equipe == 'A') * demiLongueurCm;
            bool dansLaSurface = Absolu(butX - t.Position.X) <= SurfaceProfondeurCm && Absolu(t.Position.Y) <= SurfaceDemiLargeurCm;
            if (!dansLaSurface) q[Catalogue.Rang(Catalogue.TirsHorsSurface)]++;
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
}

using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Les compteurs du lot de la tâche 2.2, étape 3, commit 1 (spécification, sous R57 « Au plus k adversaires » et sous R58
/// « Contact d'un joueur surpris ») : ils mesurent, avant et après les deux règles, combien de joueurs partent vers une
/// passe, ce que coûte une coupe ratée, et combien de passes sont touchées dès leur départ. Tirés du journal seul :
/// motifs des trames, champs « pas », « pas_fin », « trajectoire », « vise », « point_vise », « touche_par » des passes,
/// et les tirs. Aucun ne règle rien : ce sont des constats, comparés à des repères réels (recherche/tactique/02).
/// </summary>
public sealed class JoueursAuBallon
{
    /// <summary>Le motif que la course au ballon (R57) donne à un adversaire envoyé vers une passe.</summary>
    public const string MotifInterception = "interception";

    /// <summary>« Dans les 10 s » après une coupe ratée : 100 pas (spécification, compteur 2). Convention de mesure, pas un réglage.</summary>
    public const long FenetreDesTirsPas = 100;

    /// <summary>« Touchée au départ » : premier contact dans les 4 premiers pas, soit pas_fin − pas ≤ 3 (0,4 s, repère R19).</summary>
    public const long DepartPas = 3;

    /// <summary>Combien de trames on garde pour retrouver la position du toucheur au pas d'avant la frappe (l'état du pas de la frappe).</summary>
    private const int TramesGardees = 16;

    private readonly record struct PasseLue(
        long Pas, long PasFin, char Equipe, int Passeur, bool AuSol, bool Lobee, string Issue, int? Vise,
        char? EquipeDuToucheur, int? NumeroDuToucheur, PointCm Depart, PointCm? PointVise, PointCm? PositionDuToucheur);

    private int? _gardienA, _gardienB;
    // Les trames où au moins un joueur de champ a le motif « interception » : le pas, et les numéros de chaque équipe.
    private readonly List<(long Pas, int[] A, int[] B)> _interceptions = new();
    // Les dernières trames lues : le pas, et les positions de chaque joueur (par équipe, par numéro).
    private readonly Queue<Trame> _dernieresTrames = new();
    private readonly List<PasseLue> _passes = new();
    private readonly List<(long Pas, char Equipe)> _tirs = new();

    public void LireLEntete(Entete e)
    {
        _gardienA = e.EquipeA.Facultatifs.Gardien;
        _gardienB = e.EquipeB.Facultatifs.Gardien;
    }

    public void LireLaTrame(Trame t)
    {
        int[] a = Intercepteurs(t.JoueursA, _gardienA), b = Intercepteurs(t.JoueursB, _gardienB);
        if (a.Length > 0 || b.Length > 0) _interceptions.Add((t.Pas, a, b));
        _dernieresTrames.Enqueue(t);
        if (_dernieresTrames.Count > TramesGardees) _dernieresTrames.Dequeue();
    }

    private static int[] Intercepteurs(IReadOnlyList<JoueurDeTrame> joueurs, int? gardien)
    {
        var numeros = new List<int>();
        foreach (JoueurDeTrame j in joueurs)
        {
            if (j.Numero == gardien) continue;
            foreach (Champ c in j.ChampsAjoutes)
                if (c.Nom == "motif" && c.Valeur.Sorte == SorteDeValeur.Texte && c.Valeur.EnTexte() == MotifInterception) numeros.Add(j.Numero);
        }
        return numeros.ToArray();
    }

    public void LireLaPasse(Evenement ev, char equipe)
    {
        if (ev.Position == null || ev.Joueur == null) return;
        string trajectoire = ev.ChampPropre("trajectoire") is Valeur tr && tr.Sorte == SorteDeValeur.Texte ? tr.EnTexte() : "";
        long pasFin = ev.ChampPropre("pas_fin") is Valeur f && f.Sorte == SorteDeValeur.Entier ? f.EnEntier() : ev.Pas;
        int? vise = ev.ChampPropre("vise") is Valeur v && v.Sorte == SorteDeValeur.Entier ? (int)v.EnEntier() : null;
        char? equipeDuToucheur = null;
        int? numeroDuToucheur = null;
        if (ev.ChampPropre("touche_par") is Valeur tp && tp.Sorte == SorteDeValeur.Objet
            && tp.Chercher("equipe") is Valeur te && te.Sorte == SorteDeValeur.Texte
            && tp.Chercher("numero") is Valeur tn && tn.Sorte == SorteDeValeur.Entier)
        {
            equipeDuToucheur = te.EnTexte() == Evenement.EquipeA ? 'A' : te.EnTexte() == Evenement.EquipeB ? 'B' : '-';
            numeroDuToucheur = (int)tn.EnEntier();
        }
        // La position du toucheur dans l'état du pas de la frappe (la trame du pas d'avant), comme celle du passeur écrite
        // dans l'événement : la passe est écrite à son pas_fin, au plus quelques trames plus tard.
        PointCm? positionDuToucheur = null;
        if (equipeDuToucheur is char et && numeroDuToucheur is int nt && pasFin - ev.Pas <= DepartPas)
            foreach (Trame t in _dernieresTrames)
                if (t.Pas == ev.Pas - 1)
                    foreach (JoueurDeTrame j in et == 'A' ? t.JoueursA : t.JoueursB)
                        if (j.Numero == nt) positionDuToucheur = j.Position;
        _passes.Add(new PasseLue(ev.Pas, pasFin, equipe, ev.Joueur.Value, trajectoire == "sol", trajectoire == "lobee", ev.Issue ?? "", vise,
            equipeDuToucheur, numeroDuToucheur, ev.Position.Value, LirePoint(ev.ChampPropre("point_vise")), positionDuToucheur));
    }

    public void LireLeTir(Evenement ev, char equipe) => _tirs.Add((ev.Pas, equipe));

    private static PointCm? LirePoint(Valeur? v)
    {
        if (v == null || v.Sorte != SorteDeValeur.Liste || v.Elements.Count != 2 || !v.Elements[0].EstNombre || !v.Elements[1].EstNombre) return null;
        return new PointCm(Geometrie.EnCentimetres(v.Elements[0].EnReel()), Geometrie.EnCentimetres(v.Elements[1].EnReel()));
    }

    /// <summary>La case de la répartition « 0 / 1 / 2 / 3-4 / 5 et plus ».</summary>
    public static int Case(int nombre) => nombre <= 2 ? nombre : nombre <= 4 ? 3 : 4;

    public void Finir(long[] q)
    {
        _interceptions.Sort((x, y) => x.Pas.CompareTo(y.Pas));
        long[] pasDesInterceptions = _interceptions.Select(i => i.Pas).ToArray();

        // Par passe au sol : adversaires de champ distincts au motif « interception » entre pas et pas_fin, et leur plus grand nombre au même pas.
        var envoyesParPasse = new int[_passes.Count];
        for (int p = 0; p < _passes.Count; p++)
        {
            PasseLue passe = _passes[p];
            if (passe.AuSol) q[Catalogue.Rang(Catalogue.BallonPassesSol)]++;
            if (passe.Lobee) q[Catalogue.Rang(Catalogue.BallonPassesLobees)]++;
            if (!passe.AuSol) continue;
            int debut = Array.BinarySearch(pasDesInterceptions, passe.Pas);
            if (debut < 0) debut = ~debut;
            else while (debut > 0 && pasDesInterceptions[debut - 1] == passe.Pas) debut--;
            var distincts = new List<int>();
            int simultanesMax = 0;
            for (int k = debut; k < _interceptions.Count && _interceptions[k].Pas <= passe.PasFin; k++)
            {
                int[] adverses = passe.Equipe == 'A' ? _interceptions[k].B : passe.Equipe == 'B' ? _interceptions[k].A : Array.Empty<int>();
                if (adverses.Length > simultanesMax) simultanesMax = adverses.Length;
                foreach (int numero in adverses)
                    if (!distincts.Contains(numero)) distincts.Add(numero);
            }
            envoyesParPasse[p] = distincts.Count;
            q[Catalogue.Rang(Catalogue.BallonEnvoyes[Case(distincts.Count)])]++;
            q[Catalogue.Rang(Catalogue.BallonEnvoyesSomme)] += distincts.Count;
            int rangMax = Catalogue.Rang(Catalogue.BallonEnvoyesMax);
            if (distincts.Count > q[rangMax]) q[rangMax] = distincts.Count;
            q[Catalogue.Rang(Catalogue.BallonSimultanes[Case(simultanesMax)])]++;
            int rangSimMax = Catalogue.Rang(Catalogue.BallonSimultanesMax);
            if (simultanesMax > q[rangSimMax]) q[rangSimMax] = simultanesMax;
        }

        // Coupes ratées : passes au sol « recue », rangées selon le nombre d'adversaires envoyés (0 : sans adversaire envoyé).
        // Chaque tir de l'équipe du passeur est rattaché à la dernière de ses passes au sol reçues qui le précède (pas_fin
        // strictement avant le tir), s'il tombe dans ]pas_fin ; pas_fin + 100].
        var recues = new List<(long PasFin, char Equipe, int Case)>();
        for (int p = 0; p < _passes.Count; p++)
        {
            PasseLue passe = _passes[p];
            if (!passe.AuSol || passe.Issue != "recue") continue;
            int c = Case(envoyesParPasse[p]);
            q[Catalogue.Rang(Catalogue.BallonRecuesSol[c])]++;
            recues.Add((passe.PasFin, passe.Equipe, c));
        }
        recues.Sort((x, y) => x.PasFin.CompareTo(y.PasFin));
        foreach ((long pasDuTir, char equipe) in _tirs)
        {
            (long PasFin, char Equipe, int Case)? derniere = null;
            foreach (var r in recues)
            {
                if (r.PasFin >= pasDuTir) break;
                if (r.Equipe == equipe) derniere = r;
            }
            if (derniere is { } d && pasDuTir <= d.PasFin + FenetreDesTirsPas) q[Catalogue.Rang(Catalogue.BallonTirs10s[d.Case])]++;
        }

        // Passes touchées au départ (premier contact dans les 4 premiers pas), au sol et lobées à part, selon le toucheur.
        foreach (PasseLue passe in _passes)
        {
            if (passe.EquipeDuToucheur is not char et || passe.NumeroDuToucheur is not int nt) continue;
            if (passe.PasFin - passe.Pas > DepartPas || !(passe.AuSol || passe.Lobee)) continue;
            bool adverse = et != passe.Equipe;
            string qui = adverse ? "adversaire" : nt == passe.Vise ? "vise" : nt == passe.Passeur ? "passeur" : "partenaire";
            if (qui == "passeur") continue;
            q[Catalogue.Rang(Catalogue.BallonDepart(passe.AuSol, qui))]++;
            if (!adverse) continue;
            if (passe.PositionDuToucheur is not PointCm t)
            {
                q[Catalogue.Rang(Catalogue.BallonDepartAdversairePositionInconnue)]++;
                continue;
            }
            double bx = t.X - passe.Depart.X, by = t.Y - passe.Depart.Y;
            double d = Maths.Racine(bx * bx + by * by);
            q[Catalogue.Rang(Catalogue.BallonDepartAdversaireDistance[d < 50.0 ? 0 : d < 100.0 ? 1 : d < 200.0 ? 2 : 3])]++;
            // θ : l'angle entre la direction de la passe (vers son point visé) et la direction du passeur vers le toucheur ; 0 = dans l'axe.
            if (passe.PointVise is PointCm v && d > 0.0)
            {
                double ax = v.X - passe.Depart.X, ay = v.Y - passe.Depart.Y;
                double la = Maths.Racine(ax * ax + ay * ay);
                if (la > 0.0)
                {
                    double cos = (ax * bx + ay * by) / (la * d);
                    double c45 = Maths.Racine(0.5);
                    int angle = cos > c45 ? 0 : cos > 0.0 ? 1 : cos > -c45 ? 2 : 3;
                    q[Catalogue.Rang(Catalogue.BallonDepartAdversaireAngle[angle])]++;
                    if (d < 100.0) q[Catalogue.Rang(Catalogue.BallonDepartAdversaireColleAngle[angle])]++;
                }
            }
        }
    }
}

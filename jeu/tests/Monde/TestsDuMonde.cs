using Jeu.Commande;
using Jeu.Donnees;
using Jeu.Monde;
using Xunit;

namespace Jeu.Tests.Monde;

/// <summary>
/// Les mondes générés une fois pour tous les tests (une génération prend environ une seconde).
/// Graines 42, 7 et 18 : celles que la spécification fait passer au programme de contrôle.
/// </summary>
public static class Mondes
{
    public static readonly DonneesDuMonde Donnees = DonneesDuMonde.Lire(Depot.Racine);
    private static readonly SortedDictionary<long, MondeGenere> Cache = new();

    public static MondeGenere De(long graine)
    {
        lock (Cache)
        {
            if (!Cache.TryGetValue(graine, out MondeGenere? m))
                Cache[graine] = m = GenerateurDeMonde.Generer(graine, Donnees);
            return m;
        }
    }

    public static IEnumerable<object[]> Graines() => new[] { new object[] { 42L }, new object[] { 7L }, new object[] { 18L } };
}

/// <summary>Les tests décidables T1 à T14 de specs/monde/01-generation-du-monde.md, sur les graines 42, 7 et 18.</summary>
public class TestsDecidablesDuMonde
{
    private static VerdictDuMonde Verdict(long graine, string code) =>
        ControleDuMonde.VerdictsT2aT14(Mondes.De(graine), Mondes.Donnees).Single(v => v.Code == code);

    private static void Reussi(long graine, string code)
    {
        VerdictDuMonde v = Verdict(graine, code);
        Assert.True(v.Reussi, $"{code}, graine {graine} : {v.Texte}");
    }

    [Theory(DisplayName = "T1 : même graine deux fois, mêmes fichiers octet pour octet (M1)")]
    [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T1(long graine)
    {
        MondeGenere a = Mondes.De(graine);
        MondeGenere b = GenerateurDeMonde.Generer(graine, Mondes.Donnees);
        var fa = EcritureDuMonde.Fichiers(a);
        var fb = EcritureDuMonde.Fichiers(b);
        for (int i = 0; i < fa.Count; i++) Assert.Equal(fa[i].Contenu, fb[i].Contenu);
        Assert.Equal(EcritureDuMonde.Empreinte(a), EcritureDuMonde.Empreinte(b));
    }

    [Fact(DisplayName = "T1b : la graine 43 donne un autre monde que la graine 42")]
    public void T1b() =>
        Assert.NotEqual(EcritureDuMonde.Empreinte(Mondes.De(42)), EcritureDuMonde.Empreinte(GenerateurDeMonde.Generer(43, Mondes.Donnees)));

    [Theory(DisplayName = "T2 : 200 à 400 clubs, 8 000 à 15 000 joueurs")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T2(long graine) => Reussi(graine, "T2");

    [Theory(DisplayName = "T3 : noms de clubs uniques, noms de joueurs uniques")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T3(long graine) => Reussi(graine, "T3");

    [Theory(DisplayName = "T4 : attributs de 1 à 99, tailles de 160 à 205")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T4(long graine) => Reussi(graine, "T4");

    [Theory(DisplayName = "T5 : plafond au moins égal au niveau actuel moins 1")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T5(long graine) => Reussi(graine, "T5");

    [Theory(DisplayName = "T6 : 3 gardiens, 25 joueurs d'effectif (26 en 1re division) par club")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T6(long graine) => Reussi(graine, "T6");

    [Theory(DisplayName = "T7 : âges de 16 à 39, âge moyen d'effectif de 25 à 27")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T7(long graine) => Reussi(graine, "T7");

    [Theory(DisplayName = "T8 : taille moyenne des gardiens de 186 à 191")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T8(long graine) => Reussi(graine, "T8");

    [Theory(DisplayName = "T9 : gauchers de 20 à 28 %")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T9(long graine) => Reussi(graine, "T9");

    [Theory(DisplayName = "T10 : niveau moyen D1 > D2 > D3, dans chaque pays")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T10(long graine) => Reussi(graine, "T10");

    [Theory(DisplayName = "T11 : corrélation niveau du club / niveau de l'effectif au-dessus de 0,9")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T11(long graine) => Reussi(graine, "T11");

    [Theory(DisplayName = "T12 : niveau_cible de 15 à 90")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T12(long graine) => Reussi(graine, "T12");

    [Theory(DisplayName = "T13 : capacités d'au moins 1 000, revenus positifs, prestige de 0 à 100")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T13(long graine) => Reussi(graine, "T13");

    [Theory(DisplayName = "T14 : chaque nom de joueur sort des listes de noms.json")] [MemberData(nameof(Mondes.Graines), MemberType = typeof(Mondes))]
    public void T14(long graine) => Reussi(graine, "T14");

    [Fact(DisplayName = "T5 et T14 savent échouer : un plafond trop bas, un nom hors liste sont vus")]
    public void LesControlesSaventEchouer()
    {
        MondeGenere m = Mondes.De(42);
        Joueur j = m.Joueurs[0];
        var faux = m with { Joueurs = new[] { j with { Plafond = 1, Nom = "Inventehorsliste" } }.Concat(m.Joueurs.Skip(1)).ToArray() };
        var v = ControleDuMonde.VerdictsT2aT14(faux, Mondes.Donnees);
        Assert.False(v.Single(x => x.Code == "T5").Reussi);
        Assert.False(v.Single(x => x.Code == "T14").Reussi);
    }
}

/// <summary>Le programme de contrôle et le code donnent le même monde (critère d'acceptation de la spécification).</summary>
public class TestsDeReferenceDuMonde
{
    /// <summary>
    /// M2 : premiers tirages du flux « pays:AUR », graine 42, calculés par specs/monde/calculs/generation_controle.py.
    /// Les uniformes sont exacts (entiers) ; le z passe par le logarithme et le cosinus du Noyau : écart toléré d'un dernier chiffre.
    /// </summary>
    [Fact(DisplayName = "M2 : le flux du monde redonne les tirages du programme de contrôle (graine 42, pays:AUR)")]
    public void M2()
    {
        Assert.Equal(0x426147324c08b8acUL, Jeu.Noyau.Hasard.Fnv1a64(System.Text.Encoding.UTF8.GetBytes("pays:AUR")));
        var f = new FluxDuMonde(42, "pays:AUR");
        Assert.Equal(0.5544181780613561, f.Uniforme());
        Assert.Equal(0.5834552407424042, f.Uniforme());
        Assert.Equal(0.5174441410507723, f.Uniforme());
        Assert.Equal(0.9750372582386424, f.Normale(), 12);
        Assert.Equal(43, f.Entier(46));
    }

    /// <summary>
    /// Empreintes de contrôle (forme du programme Python) relevées le 2026-12-21. Elles sont celles du programme de
    /// contrôle à une ligne près : M10 choisit les géants parmi les plus grandes villes (texte de la spécification), le
    /// programme les prend parmi les premiers du rangement de départ. Avec cette seule ligne alignée sur le texte, le
    /// programme imprime exactement ces trois empreintes. Une empreinte qui change ici : le monde a changé.
    /// </summary>
    [Theory(DisplayName = "Non-régression : empreintes de contrôle des graines 42, 7 et 18")]
    [InlineData(42L, "b60adc702d8ee420")]
    [InlineData(7L, "1a0da727decf58ee")]
    [InlineData(18L, "5b6c25245f495c16")]
    public void EmpreintesDeControle(long graine, string attendue) =>
        Assert.Equal(attendue, ControleDuMonde.EmpreinteDeControle(Mondes.De(graine)));

    [Fact(DisplayName = "Non-régression : empreinte des fichiers du monde de la graine 42")]
    public void EmpreinteDesFichiers() => Assert.Equal("b68c.9b0a.b94b", EcritureDuMonde.Empreinte(Mondes.De(42)));
}

/// <summary>Les règles M3 à M31, chacune par son numéro, sur le monde de la graine 42.</summary>
public class TestsDesReglesDuMonde
{
    private static MondeGenere M => Mondes.De(42);
    private static DonneesDuMonde D => Mondes.Donnees;

    [Fact(DisplayName = "M3 : les 6 pays viennent de donnees/monde/pays.json, dans son ordre")]
    public void M3()
    {
        Assert.Equal(new[] { "AUR", "CAR", "HES", "MER", "SKA", "DRA" }, D.Pays.Select(p => p.Id).ToArray());
        Assert.Equal(new[] { "Aurelia", "Carrowmoor", "Hessmark", "Meridia", "Skarnholm", "Dravinia" }, D.Pays.Select(p => p.Nom).ToArray());
        Assert.Equal(D.Pays.Select(p => p.Id).ToArray(), M.Clubs.Select(c => c.Pays).Aggregate(new List<string>(), (l, p) => { if (l.Count == 0 || l[^1] != p) l.Add(p); return l; }).ToArray());
    }

    [Fact(DisplayName = "M4 et M6 : chaque division a la taille écrite pour son pays, 334 clubs en tout")]
    public void M4M6()
    {
        Assert.Equal(334, M.Clubs.Count);
        foreach (Pays p in D.Pays)
            for (int d = 0; d < p.Divisions.Count; d++)
                Assert.Equal(p.Divisions[d], M.Clubs.Count(c => c.Pays == p.Id && c.Division == d + 1));
    }

    [Fact(DisplayName = "M5 : chaque saison, autant de montées que de descentes par frontière (montees du pays), sans barrage")]
    public void M5()
    {
        foreach (SaisonPassee s in M.Histoire)
        {
            Pays p = D.PaysDe(s.Pays);
            Assert.Equal(p.Montees * (p.Divisions.Count - 1), s.Promus.Count);
            Assert.Equal(p.Montees * (p.Divisions.Count - 1), s.Relegues.Count);
            Assert.Empty(s.Promus.Intersect(s.Relegues));
        }
    }

    [Fact(DisplayName = "M7 : la ville du club est le lieu de son nom, et le stade porte son nom")]
    public void M7()
    {
        foreach (Club c in M.Clubs)
        {
            Assert.Contains(c.Ville, c.Nom);
            Assert.Equal("Stade de " + c.Ville, c.Stade);
            Assert.True(c.Habitants > 0);
        }
    }

    [Fact(DisplayName = "M8 : la médiane des revenus baisse d'une division à l'autre dans chaque pays")]
    public void M8()
    {
        foreach (Pays p in D.Pays)
        {
            double precedente = double.MaxValue;
            for (int d = 1; d <= p.Divisions.Count; d++)
            {
                double[] r = M.Clubs.Where(c => c.Pays == p.Id && c.Division == d).Select(c => c.Revenus).OrderBy(x => x).ToArray();
                double med = r[r.Length / 2];
                Assert.True(med < precedente, $"{p.Id} D{d}");
                precedente = med;
            }
        }
    }

    [Fact(DisplayName = "M9 : niveau du club = 62 + 4 ln(revenus / 100) à un bruit de sigma 1 près (coupé à 3 sigma)")]
    public void M9()
    {
        foreach (Club c in M.Clubs)
        {
            double attendu = D.Reglages.NiveauBase + D.Reglages.Beta * Jeu.Noyau.Maths.Logarithme(c.Revenus / D.Reglages.RevenuRef);
            Assert.InRange(c.NiveauCible - attendu, -3.0001, 3.0001);
        }
    }

    [Fact(DisplayName = "M10 : dans un pays à géants, le plus riche est très au-dessus de la médiane de D1 ; rien de tel à Carrowmoor")]
    public void M10()
    {
        double Rapport(string pays)
        {
            double[] r = M.Clubs.Where(c => c.Pays == pays && c.Division == 1).Select(c => c.Revenus).OrderBy(x => x).ToArray();
            return r[^1] / r[r.Length / 2];
        }
        Assert.True(Rapport("AUR") > Rapport("CAR"));
        Assert.True(Rapport("MER") > Rapport("CAR"));
    }

    [Fact(DisplayName = "M11 : masse salariale = ratio_salaires du pays × revenus")]
    public void M11()
    {
        foreach (Club c in M.Clubs)
            Assert.Equal(D.PaysDe(c.Pays).RatioSalaires * c.Revenus, c.MasseSalariale, 9);
    }

    [Fact(DisplayName = "M12 : capacité arrondie à la centaine, plancher 3 000 (1 000 à Skarnholm)")]
    public void M12()
    {
        foreach (Club c in M.Clubs)
        {
            Assert.Equal(0, c.Capacite % 100);
            Assert.True(c.Capacite >= (c.Pays == "SKA" ? 1000 : 3000));
        }
    }

    [Fact(DisplayName = "M12 : changer affluence_d1 dans pays.json change les stades sans toucher au code (critère d'acceptation)")]
    public void M12FichierOuvert()
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "monde", "pays.json");
        File.WriteAllText(chemin, File.ReadAllText(chemin).Replace("\"affluence_d1\": 29000", "\"affluence_d1\": 58000"));
        MondeGenere autre = GenerateurDeMonde.Generer(42, DonneesDuMonde.Lire(racine));
        Club avant = M.Clubs.First(c => c.Pays == "AUR" && c.Division == 2);
        Club apres = autre.Clubs.First(c => c.Id == avant.Id);
        Assert.True(apres.Capacite > avant.Capacite * 1.9, $"{avant.Capacite} puis {apres.Capacite}");
        Assert.Equal(avant.Revenus, apres.Revenus);
        Assert.Equal(M.Clubs.First(c => c.Pays == "CAR").Capacite, autre.Clubs.First(c => c.Pays == "CAR").Capacite);
    }

    [Fact(DisplayName = "M13 : stratégie acheteur, équilibre ou formateur, ordonnée par les revenus dans la division")]
    public void M13()
    {
        foreach (var div in M.Clubs.Select(c => c.Pays + c.Division).OrderBy(x => x, StringComparer.Ordinal).Aggregate(new List<string>(), (l, x) => { if (l.Count == 0 || l[^1] != x) l.Add(x); return l; }))
        {
            var clubs = M.Clubs.Where(c => c.Pays + c.Division == div).ToArray();
            double minAcheteur = clubs.Where(c => c.Strategie == "acheteur").Min(c => c.Revenus);
            double maxFormateur = clubs.Where(c => c.Strategie == "formateur").Max(c => c.Revenus);
            Assert.True(clubs.Where(c => c.Strategie == "equilibre").All(c => c.Revenus <= minAcheteur && c.Revenus >= maxFormateur), div);
        }
    }

    [Fact(DisplayName = "M14 à M16 : un identifiant donne la division et le rang de revenus de fin d'histoire")]
    public void M14aM16()
    {
        foreach (Club c in M.Clubs)
            Assert.StartsWith($"{c.Pays}-D{c.Division}-", c.Id);
        foreach (var g in M.Clubs.Where(c => c.Pays == "AUR" && c.Division == 1).Zip(M.Clubs.Where(c => c.Pays == "AUR" && c.Division == 1).Skip(1)))
            Assert.True(g.First.Revenus >= g.Second.Revenus);
    }

    [Fact(DisplayName = "M15 et M17 : le champion est un club de 1re division ; le vainqueur de coupe un club du pays")]
    public void M15M17()
    {
        foreach (SaisonPassee s in M.Histoire)
        {
            Assert.StartsWith(s.Pays + "-", s.Champion);
            Assert.StartsWith(s.Pays + "-", s.VainqueurDeCoupe);
            Assert.DoesNotContain(s.Champion, s.Promus); // un champion ne monte pas
        }
    }

    [Fact(DisplayName = "M18 : prestige de 0 à 100, plus haut en moyenne en 1re division qu'en 2e")]
    public void M18()
    {
        Assert.All(M.Clubs, c => Assert.InRange(c.Prestige, 0, 100));
        Assert.True(M.Clubs.Where(c => c.Division == 1).Average(c => c.Prestige) > M.Clubs.Where(c => c.Division == 2).Average(c => c.Prestige));
    }

    [Fact(DisplayName = "M19 : histoire de la saison -20 à -1 pour chaque pays, avec des identifiants de clubs existants")]
    public void M19()
    {
        var ids = new SortedSet<string>(M.Clubs.Select(c => c.Id), StringComparer.Ordinal);
        foreach (Pays p in D.Pays)
            Assert.Equal(Enumerable.Range(-20, 20).ToArray(), M.Histoire.Where(s => s.Pays == p.Id).Select(s => s.Saison).ToArray());
        foreach (SaisonPassee s in M.Histoire)
            Assert.All(s.Promus.Concat(s.Relegues).Append(s.Champion).Append(s.VainqueurDeCoupe), id => Assert.Contains(id, ids));
    }

    [Fact(DisplayName = "M20 et M21 : composition par sous-poste, 6 jeunes de 16 à 19 ans (1 G, 2 DC, 2 MC, 1 AC)")]
    public void M20M21()
    {
        foreach (Club c in M.Clubs)
        {
            var js = M.Joueurs.Where(j => j.Club == c.Id).ToArray();
            Assert.Equal(c.Division == 1 ? 32 : 31, js.Length);
            var eff = js.Where(j => !j.Jeune).Select(j => j.PosteOrigine).ToArray();
            Assert.Equal(c.Division == 1 ? 5 : 4, eff.Count(p => p == "MC"));
            Assert.Equal(new[] { 3, 4, 4, 2, 2, 3, 3 }, new[] { "G", "DC", "LAT", "MDEF", "MOFF", "AIL", "AC" }.Select(p => eff.Count(x => x == p)).ToArray());
            var jeunes = js.Where(j => j.Jeune).ToArray();
            Assert.Equal(new[] { "G", "DC", "DC", "MC", "MC", "AC" }, jeunes.Select(j => j.PosteOrigine).ToArray());
            Assert.All(jeunes, j => Assert.InRange(j.Age, 16, 19));
        }
    }

    [Fact(DisplayName = "M22 : les joueurs suivent l'ordre des clubs, effectif puis jeunes, numérotés J01, J02…")]
    public void M22()
    {
        int k = 0;
        foreach (Club c in M.Clubs)
        {
            int n = 1;
            bool dejaJeune = false;
            for (; k < M.Joueurs.Count && M.Joueurs[k].Club == c.Id; k++, n++)
            {
                Assert.Equal($"{c.Id}-J{n:00}", M.Joueurs[k].Id);
                if (dejaJeune) Assert.True(M.Joueurs[k].Jeune);
                dejaJeune |= M.Joueurs[k].Jeune;
            }
        }
        Assert.Equal(M.Joueurs.Count, k);
    }

    [Fact(DisplayName = "M23 : âges d'effectif de 18 à 39 ; gardiens plus vieux que les attaquants en moyenne")]
    public void M23()
    {
        var eff = M.Joueurs.Where(j => !j.Jeune).ToArray();
        Assert.All(eff, j => Assert.InRange(j.Age, 18, 39));
        Assert.True(eff.Where(j => j.PosteOrigine == "G").Average(j => j.Age) > eff.Where(j => j.PosteOrigine is "AIL" or "AC").Average(j => j.Age));
    }

    [Fact(DisplayName = "M24 et M25 : un joueur de 27 ans et plus a un plafond égal à son niveau ; un jeune, plafond de 20 à 99")]
    public void M24M25()
    {
        for (int j = 0; j < M.Joueurs.Count; j++)
        {
            Joueur x = M.Joueurs[j];
            double L = M.Coulisses.NiveauxActuels[j];
            if (!x.Jeune && x.Age >= 27) Assert.Equal(Jeu.Noyau.Maths.Arrondir(L), x.Plafond);
            Assert.InRange(x.Plafond, 20, 99);
            Assert.True(x.Plafond >= L - 0.5);
        }
    }

    [Fact(DisplayName = "M26 : la moyenne des 6 attributs clés suit le niveau (à 3 points près en moyenne) ; seul le gardien a des réflexes")]
    public void M26()
    {
        double somme = 0;
        for (int j = 0; j < M.Joueurs.Count; j++)
        {
            Joueur x = M.Joueurs[j];
            Groupe g = D.Reglages.GroupeDe(x.PosteOrigine);
            double cles = g.Cles.Average(c => x.Attributs.Single(a => a.Nom == c).Valeur);
            somme += cles - M.Coulisses.NiveauxActuels[j];
            Assert.Equal(x.PosteOrigine == "G", x.Attributs.Any(a => a.Nom == "reflexes"));
            Assert.Equal(x.PosteOrigine == "G" ? 15 : 14, x.Attributs.Count);
        }
        Assert.InRange(somme / M.Joueurs.Count, -3, 3);
    }

    [Fact(DisplayName = "M27 : gardiens plus grands que les milieux en moyenne")]
    public void M27() =>
        Assert.True(M.Joueurs.Where(j => j.PosteOrigine == "G").Average(j => j.Taille) > M.Joueurs.Where(j => j.PosteOrigine is "MDEF" or "MC" or "MOFF").Average(j => j.Taille) + 5);

    [Fact(DisplayName = "M28 : pied droit ou gauche ; pied faible de 10 à 90, ou 100 (ambidextre, environ 3 %)")]
    public void M28()
    {
        Assert.All(M.Joueurs, j => Assert.True(j.PiedFaible == 100 || (j.PiedFaible >= 10 && j.PiedFaible <= 90)));
        double amb = (double)M.Joueurs.Count(j => j.PiedFaible == 100) / M.Joueurs.Count;
        Assert.InRange(amb, 0.015, 0.045);
    }

    [Fact(DisplayName = "M29 : champs cachés de progression dans leurs plages (noms du contrat joueur)")]
    public void M29()
    {
        foreach (Joueur j in M.Joueurs)
        {
            Assert.InRange(j.VitesseProgression, 0.6, 1.4);
            Assert.InRange(j.AleaAnnuel, 0.5, 3.0);
            Assert.InRange(j.Fragilite, 5, 95);
            Assert.InRange(j.Professionnalisme, 5, 95);
            Assert.InRange(j.Ambition, 5, 95);
        }
    }

    [Fact(DisplayName = "M30 : moins d'étrangers chez les gardiens que chez les attaquants ; nationalité = un pays du monde")]
    public void M30()
    {
        var ids = D.Pays.Select(p => p.Id).ToArray();
        Assert.All(M.Joueurs, j => Assert.Contains(j.Nationalite, ids));
        string Pays(Joueur j) => j.Club.Substring(0, 3);
        double Part(Func<Joueur, bool> filtre) { var l = M.Joueurs.Where(filtre).ToArray(); return (double)l.Count(j => j.Nationalite != Pays(j)) / l.Length; }
        Assert.True(Part(j => j.PosteOrigine == "G") < Part(j => j.PosteOrigine is "AIL" or "AC"));
    }

    [Fact(DisplayName = "M31 : chaque nom de club vient d'une forme de club de la culture de son pays")]
    public void M31()
    {
        foreach (Club c in M.Clubs)
        {
            Culture cu = D.CultureDe(D.PaysDe(c.Pays).Culture);
            Assert.Contains(cu.FormesClub, f =>
                f.Replace("{L}", c.Ville).Replace("{A}", c.Fondation?.ToString() ?? "") == c.Nom);
            if (c.Fondation != null) Assert.InRange(c.Fondation.Value, 1880, 1925);
        }
    }
}

/// <summary>Les fichiers, leur relecture, et les cas limites de la spécification.</summary>
public class TestsDesFichiersDuMonde
{
    [Fact(DisplayName = "Fichiers : écrire, relire, réécrire, comparer (chaque champ traverse l'écriture et la lecture)")]
    public void EcrireRelireReecrire()
    {
        MondeGenere m = Mondes.De(42);
        string racine = Path.Combine(Path.GetTempPath(), "simu-monde-" + Guid.NewGuid().ToString("N"));
        try
        {
            string dossier = Path.Combine(racine, "m");
            Directory.CreateDirectory(dossier);
            var fichiers = EcritureDuMonde.Fichiers(m);
            foreach (var (nom, contenu) in fichiers) File.WriteAllText(Path.Combine(dossier, nom), contenu);
            MondeLu lu = LectureDuMonde.Lire(racine, "m");
            Assert.Equal(42, lu.Graine);
            Assert.Equal(m.Clubs.Count, lu.Clubs.Count);
            Assert.Equal(m.Joueurs.Count, lu.Joueurs.Count);
            Assert.Equal(fichiers[0].Contenu, EcritureDuMonde.Clubs(lu.Graine, lu.VersionGenerateur, lu.Clubs));
            Assert.Equal(fichiers[1].Contenu, EcritureDuMonde.Joueurs(lu.Graine, lu.VersionGenerateur, lu.Joueurs));
            Assert.Equal(fichiers[2].Contenu, EcritureDuMonde.Histoire(lu.Graine, lu.VersionGenerateur, lu.Histoire));
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Fichiers : un joueur écrit porte tous les champs de la spécification, et pas d'autre")]
    public void ChampsDuJoueur()
    {
        string ligne = EcritureDuMonde.Fichiers(Mondes.De(42))[1].Contenu.Split('\n')[1];
        var cles = Jeu.Noyau.Valeur.LireJson(ligne.TrimEnd(',')).Champs.Select(c => c.Nom).ToArray();
        Assert.Equal(new[] { "id", "club", "nom", "prenom", "nationalite", "poste_origine", "jeune", "age", "taille", "pied", "pied_faible",
            "attributs", "plafond", "vitesse_progression", "alea_annuel", "fragilite", "professionnalisme", "ambition" }, cles);
    }

    private static string CopieAvec(string fichier, string ancien, string nouveau)
    {
        string racine = Depot.CopieDesDonnees();
        string chemin = Path.Combine(racine, "donnees", "monde", fichier);
        string texte = File.ReadAllText(chemin);
        Assert.Contains(ancien, texte);
        File.WriteAllText(chemin, texte.Replace(ancien, nouveau));
        return racine;
    }

    [Fact(DisplayName = "Cas limite : une division de moins de 4 clubs est refusée, avec le fichier et la clé")]
    public void DivisionTropPetite()
    {
        string racine = CopieAvec("pays.json", "\"divisions\": [12, 12, 12]", "\"divisions\": [12, 12, 3]");
        var e = Assert.Throws<ErreurDeDonnees>(() => DonneesDuMonde.Lire(racine));
        Assert.Contains("donnees/monde/pays.json", e.Message);
        Assert.Contains("moins de 4 clubs", e.Message);
    }

    [Fact(DisplayName = "Cas limite : un monde de plus de 400 clubs est refusé")]
    public void TropDeClubs()
    {
        // Carrowmoor, Hessmark et Meridia passent à 4 divisions de 24 : 62 + 96 + 96 + 96 + 36 + 52 = 438 clubs.
        string racine = CopieAvec("pays.json", "\"divisions\": [20, 22, 22, 22]", "\"divisions\": [24, 24, 24, 24]");
        string chemin = Path.Combine(racine, "donnees", "monde", "pays.json");
        File.WriteAllText(chemin, File.ReadAllText(chemin)
            .Replace("\"divisions\": [20, 22],", "\"divisions\": [24, 24, 24, 24],")
            .Replace("\"divisions\": [18, 18, 20],", "\"divisions\": [24, 24, 24, 24],"));
        var e = Assert.Throws<ErreurDeDonnees>(() => DonneesDuMonde.Lire(racine));
        Assert.Contains("de 200 à 400", e.Message);
    }

    [Fact(DisplayName = "Cas limite : une clé inconnue dans pays.json arrête la lecture")]
    public void CleInconnue()
    {
        string racine = CopieAvec("pays.json", "\"montees\": 2, \"habitants_ref\": 30000", "\"montees\": 2, \"habitants_ref\": 30000, \"climat\": 3");
        var e = Assert.Throws<ErreurDeDonnees>(() => DonneesDuMonde.Lire(racine));
        Assert.Contains("climat", e.Message);
    }

    [Fact(DisplayName = "Cas limite : faute de noms libres après 60 essais, le générateur échoue en nommant le club, jamais un nom en double")]
    public void NomsEpuises()
    {
        DonneesDuMonde d = Mondes.Donnees;
        // Une seule racine et un seul suffixe de lieu par culture : au plus 6 × 7 noms de clubs possibles par culture.
        var pauvres = d.Cultures.Select(c => c with { RacinesLieux = new[] { c.RacinesLieux[0] }, SuffixesLieux = new[] { c.SuffixesLieux[0] } }).ToArray();
        var e = Assert.Throws<GenerateurDeMonde.ErreurDeNoms>(() => GenerateurDeMonde.Generer(42, new DonneesDuMonde(d.Pays, d.Reglages, pauvres, d.Empreinte)));
        Assert.Contains("après 60 essais", e.Message);
        Assert.Matches("[A-Z]{3}-D[1-4]-[0-9]{2}", e.Message);
    }
}

/// <summary>La commande « ./simu monde ».</summary>
public class TestsDeLaCommandeMonde
{
    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    [Fact(DisplayName = "Commande monde : écrit les trois fichiers, imprime l'empreinte, 15 OK, et les mêmes empreintes à la relance")]
    public void Monde42()
    {
        string racine = Depot.CopieDesDonnees();
        var a = Lancer(racine, "monde", "--graine", "42");
        Assert.Equal(0, a.Code);
        Assert.Contains("Empreinte : b68c.9b0a.b94b", a.Sortie);
        Assert.Contains("b60adc702d8ee420", a.Sortie);
        Assert.Contains("15 OK, 0 ÉCHEC.", a.Sortie);
        foreach (string nom in new[] { "Aurelia", "Carrowmoor", "Hessmark", "Meridia", "Skarnholm", "Dravinia" }) Assert.Contains(nom, a.Sortie);
        foreach (string f in new[] { "clubs.json", "joueurs.json", "histoire.json" })
            Assert.True(File.Exists(Path.Combine(racine, "sorties", "monde", "42", f)), f);
        var b = Lancer(racine, "monde");
        Assert.Contains("graine 42 (par défaut", b.Sortie);
        Assert.Contains("Empreinte : b68c.9b0a.b94b", b.Sortie);
    }

    [Fact(DisplayName = "Commande monde : une graine mal écrite donne un message en français avec un exemple qui marche")]
    public void GraineMalEcrite()
    {
        var r = Lancer(Depot.Racine, "monde", "--graine", "abc");
        Assert.Equal(1, r.Code);
        Assert.Contains("Exemple : ./simu monde --graine 42", r.Erreurs);
    }
}

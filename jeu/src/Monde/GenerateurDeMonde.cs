using Jeu.Noyau;

namespace Jeu.Monde;

/// <summary>
/// Le générateur du monde fictif (specs/monde/01-generation-du-monde.md, règles M1 à M31).
/// Il ne lit que la graine et les données reçues : ni horloge, ni fichier, ni écran.
/// L'ordre des tirages est celui du programme de contrôle (M2) : un tirage déplacé change le monde.
/// </summary>
public static class GenerateurDeMonde
{
    /// <summary>Change à chaque changement qui modifie un monde déjà généré à graine égale.</summary>
    public const int Version = 1;

    /// <summary>Un nom unique introuvable après le nombre d'essais permis (M31, « Cas limites »).</summary>
    public sealed class ErreurDeNoms : Exception
    {
        public ErreurDeNoms(string message) : base(message) { }
    }

    /// <summary>Un club pendant sa fabrication : ce qui ne finit pas dans le fichier reste ici.</summary>
    private sealed class EnCours
    {
        public string Pays = "";
        public double ZVille;          // z de la ville (M7)
        public double TailleVille;     // exp(sigma × z) : « poids de ville »
        public double LnPoids;         // poids_ville × z, plus ln(facteur) pour un géant (M14, M16)
        public double Rang;            // la clé de rangement de départ, ville plus bruit (M7)
        public int Division;
        public int NouvelleDivision = -1;
        public double LnR;
        public double Prestige;
        public double Score;
        public readonly List<int> Trajectoire = new();
        public string Id = "";
    }

    public static MondeGenere Generer(long graine, DonneesDuMonde donnees)
    {
        if (graine < 0 || graine > Hasard.GraineMax)
            throw new ArgumentOutOfRangeException(nameof(graine), $"Une graine est un nombre entier entre 0 et {Hasard.GraineMax}.");
        ReglagesDuMonde r = donnees.Reglages;
        var clubs = new List<Club>();
        var lnR = new List<double>();
        var trajectoires = new List<IReadOnlyList<int>>();
        var histoire = new List<SaisonPassee>();
        var nomsDeClubs = new SortedSet<string>(StringComparer.Ordinal);

        foreach (Pays p in donnees.Pays)
            GenererLePays(graine, p, donnees, clubs, lnR, trajectoires, histoire, nomsDeClubs);

        var joueurs = new List<Joueur>();
        var niveaux = new List<double>();
        var nomsDeJoueurs = new SortedSet<string>(StringComparer.Ordinal);
        foreach (Club c in clubs)
            GenererLEffectif(graine, c, donnees, joueurs, niveaux, nomsDeJoueurs);

        return new MondeGenere(graine, Version, clubs, joueurs, histoire, new Coulisses(lnR, trajectoires, niveaux));
    }

    // ---------------------------------------------------------------- pays, pyramide, histoire (M4 à M19)

    private static void GenererLePays(long graine, Pays p, DonneesDuMonde donnees, List<Club> sortie, List<double> lnRSortie,
        List<IReadOnlyList<int>> trajSortie, List<SaisonPassee> histoire, SortedSet<string> nomsDeClubs)
    {
        ReglagesDuMonde r = donnees.Reglages;
        var f = new FluxDuMonde(graine, "pays:" + p.Id);
        int nDiv = p.Divisions.Count;

        // M8 : médiane de base de chaque division. Un exposant 1 donne le rapport exact, sans passer par la puissance.
        var mediane = new double[nDiv];
        mediane[0] = p.R1;
        for (int d = 1; d < nDiv; d++)
        {
            double e = r.ExposantsDivisions[d - 1];
            mediane[d] = mediane[d - 1] / (e == 1.0 ? p.RapportD1D2 : Maths.Puissance(p.RapportD1D2, e));
        }

        // M7 : une ville par club ; rangement par taille de ville, avec bruit.
        var cl = new List<EnCours>();
        for (int k = 0; k < p.NombreDeClubs; k++)
        {
            double zt = f.Normale();
            var c = new EnCours { Pays = p.Id, ZVille = zt, TailleVille = Maths.Exponentielle(r.SigmaVille * zt), LnPoids = r.PoidsVille * zt };
            c.Rang = r.PoidsVille * zt + r.BruitDeRang * f.Normale();
            cl.Add(c);
        }
        cl = cl.OrderByDescending(c => c.Rang).ToList(); // tri stable

        // M10 : les géants sont les n plus grandes villes ; leur facteur de revenu est permanent.
        foreach (EnCours g in cl.OrderByDescending(c => c.ZVille).Take(p.NombreDeGeants))
            g.LnPoids += Maths.Logarithme(p.FacteurDesGeants);

        // M14 : divisions et revenus de départ.
        int k0 = 0;
        for (int d = 0; d < nDiv; d++)
        {
            for (int i = k0; i < k0 + p.Divisions[d]; i++)
            {
                cl[i].Division = d;
                cl[i].LnR = Maths.Logarithme(mediane[d]) + cl[i].LnPoids + r.BruitInitial * f.Normale();
            }
            k0 += p.Divisions[d];
        }
        // M18 : prestige de départ.
        foreach (EnCours c in cl) c.Prestige = r.PrestigeDepart + r.PrestigePente * (c.LnR - Maths.Logarithme(r.RevenuRef));

        // M15 à M18 : vingt saisons tirées, sans aucun match.
        var saisons = new List<(EnCours Champion, EnCours Coupe, List<EnCours> Promus, List<EnCours> Relegues)>();
        for (int s = 0; s < r.Saisons; s++)
        {
            var classements = new List<List<EnCours>>();
            for (int d = 0; d < nDiv; d++)
            {
                List<EnCours> m = cl.Where(c => c.Division == d).ToList();
                foreach (EnCours c in m) c.Score = c.LnR + r.Eta * f.Normale();
                m = m.OrderByDescending(c => c.Score).ToList();
                classements.Add(m);
                for (int rang = 0; rang < m.Count; rang++)
                {
                    double note = r.PrestigeBase[d] + r.PrestigeAmplitude[d] * (m.Count - 1 - rang) / (m.Count - 1);
                    m[rang].Prestige = r.PrestigeMemoire * m[rang].Prestige + (1.0 - r.PrestigeMemoire) * (note < 100.0 ? note : 100.0);
                    m[rang].Trajectoire.Add(d);
                }
            }
            EnCours champion = classements[0][0];
            // M17 : coupe nationale, tout le pays ; le premier plus grand l'emporte en cas d'égalité.
            EnCours coupe = cl[0];
            double meilleur = double.NegativeInfinity;
            foreach (EnCours c in cl)
            {
                double v = c.LnR + r.BruitCoupe * f.Normale();
                if (v > meilleur) { meilleur = v; coupe = c; }
            }
            // M5 : montées et descentes directes, sans barrage.
            var promus = new List<EnCours>();
            var relegues = new List<EnCours>();
            for (int d = 0; d < nDiv - 1; d++)
            {
                List<EnCours> haut = classements[d], bas = classements[d + 1];
                foreach (EnCours c in haut.Skip(haut.Count - p.Montees)) { c.NouvelleDivision = d + 1; relegues.Add(c); }
                foreach (EnCours c in bas.Take(p.Montees)) { c.NouvelleDivision = d; promus.Add(c); }
            }
            // M16 : les revenus reviennent vers ceux de la nouvelle division et de la ville.
            foreach (EnCours c in cl)
            {
                if (c.NouvelleDivision >= 0) { c.Division = c.NouvelleDivision; c.NouvelleDivision = -1; }
                c.LnR += r.Rappel * (Maths.Logarithme(mediane[c.Division]) + c.LnPoids - c.LnR) + r.BruitAnnuel * f.Normale();
            }
            saisons.Add((champion, coupe, promus, relegues));
        }

        // Fin de l'histoire : numéro dans la division par revenus décroissants.
        cl = cl.OrderBy(c => c.Division).ThenByDescending(c => c.LnR).ToList();

        Culture culture = donnees.CultureDe(p.Culture);
        var fn = new FluxDuMonde(graine, "noms-clubs:" + p.Id);
        var numeros = new int[nDiv];
        var nouveaux = new List<(EnCours C, string Nom, string Lieu, int? Annee, double R, double Niveau)>();
        foreach (EnCours c in cl)
        {
            numeros[c.Division]++;
            c.Id = $"{p.Id}-D{c.Division + 1}-{numeros[c.Division]:00}";
            double revenus = Maths.Exponentielle(c.LnR);
            // M31 : nom de club unique dans le monde.
            string? nom = null, lieu = "";
            int? annee = null;
            for (int essai = 0; essai < r.EssaisDeNoms && nom == null; essai++)
            {
                lieu = Capitaliser(fn.Choisir(culture.RacinesLieux) + fn.Choisir(culture.SuffixesLieux));
                string forme = fn.Choisir(culture.FormesClub);
                int an = r.AnneeMin + fn.Entier(r.AnneeMax - r.AnneeMin + 1);
                string propose = forme.Replace("{L}", lieu).Replace("{A}", EnChiffres(an));
                if (nomsDeClubs.Add(propose)) { nom = propose; annee = forme.Contains("{A}") ? an : null; }
            }
            if (nom == null)
                throw new ErreurDeNoms($"Aucun nom de club libre pour {c.Id} après {r.EssaisDeNoms} essais : la liste de lieux de la culture « {culture.Nom} » est trop courte (donnees/monde/noms.json).");
            // M9 : niveau du club, interne.
            double niveau = r.NiveauBase + r.Beta * Maths.Logarithme(revenus / r.RevenuRef) + r.BruitNiveau * f.Normale();
            nouveaux.Add((c, nom, lieu, annee, revenus, niveau));
        }

        // M13 : stratégie, par centiles de revenus dans la division.
        var centiles = new (double Formateur, double Acheteur)[nDiv];
        for (int d = 0; d < nDiv; d++)
        {
            double[] rev = nouveaux.Where(x => x.C.Division == d).Select(x => x.R).OrderBy(x => x).ToArray();
            centiles[d] = (Centile(rev, r.CentileFormateur), Centile(rev, r.CentileAcheteur));
        }

        foreach (var (c, nom, lieu, annee, revenus, niveau) in nouveaux)
        {
            // M12 : stade.
            double effet = 1.0;
            for (int i = 0; i < c.Division; i++) effet /= r.EffetsDivision[i];
            double affluence = p.AffluenceD1 * Maths.Puissance(c.TailleVille, r.ElasticitePopulation) * effet;
            long capacite = Maths.Arrondir(affluence / p.Remplissage / r.ArrondiCapacite) * r.ArrondiCapacite;
            long plancher = r.PlancherDe(p.Id);
            if (capacite < plancher) capacite = plancher;
            string strategie = revenus > centiles[c.Division].Acheteur ? "acheteur" : revenus < centiles[c.Division].Formateur ? "formateur" : "equilibre";
            sortie.Add(new Club(c.Id, nom, p.Id, c.Division + 1, lieu, Maths.Arrondir(p.HabitantsRef * c.TailleVille / 1000.0) * 1000, annee,
                revenus, p.RatioSalaires * revenus, c.Prestige, niveau, strategie, r.FormeNomStade.Replace("{V}", lieu), capacite));
            lnRSortie.Add(c.LnR);
            trajSortie.Add(c.Trajectoire.ToArray());
        }

        // M19 : palmarès, de la saison -20 à -1.
        for (int s = 0; s < saisons.Count; s++)
        {
            var (champion, coupe, promus, relegues) = saisons[s];
            histoire.Add(new SaisonPassee(s - saisons.Count, p.Id, champion.Id, coupe.Id,
                promus.Select(c => c.Id).ToArray(), relegues.Select(c => c.Id).ToArray()));
        }
    }

    /// <summary>Centile par interpolation entre rangs (position q × (n − 1) dans la liste triée).</summary>
    private static double Centile(double[] tries, double q)
    {
        double pos = q * (tries.Length - 1);
        int bas = (int)pos;
        if (bas >= tries.Length - 1) return tries[tries.Length - 1];
        return tries[bas] + (pos - bas) * (tries[bas + 1] - tries[bas]);
    }

    /// <summary>Un entier écrit chiffre par chiffre : rien ne dépend de la langue de la machine.</summary>
    private static string EnChiffres(long n)
    {
        var sb = new System.Text.StringBuilder();
        Valeur.EcrireEntier(sb, n);
        return sb.ToString();
    }

    /// <summary>Première lettre en majuscule, le reste en minuscules (comme le programme de contrôle).</summary>
    public static string Capitaliser(string s) =>
        s.Length == 0 ? s : s.Substring(0, 1).ToUpperInvariant() + s.Substring(1).ToLowerInvariant();

    // ---------------------------------------------------------------- effectif et joueurs (M20 à M31)

    private static void GenererLEffectif(long graine, Club club, DonneesDuMonde donnees, List<Joueur> joueurs, List<double> niveaux, SortedSet<string> nomsPris)
    {
        ReglagesDuMonde r = donnees.Reglages;
        Pays p = donnees.PaysDe(club.Pays);
        var f = new FluxDuMonde(graine, "joueurs:" + club.Id);
        double ecartClub = f.Normale(0.0, r.SigmaAgeClub);

        var places = new List<string>(r.Effectif);
        if (club.Division == 1) places.Add(r.SupplementPremiereDivision);
        int effectif = places.Count;
        places.AddRange(r.Jeunes);

        for (int j = 0; j < places.Count; j++)
        {
            string sp = places[j];
            bool jeune = j >= effectif;
            Groupe g = r.GroupeDe(sp);

            // M23 : âge.
            int age = jeune
                ? r.AgeJeunesMin + f.Entier(r.AgeJeunesMax - r.AgeJeunesMin + 1)
                : (int)Maths.Borner(Maths.Arrondir(f.Normale(p.AgeMoyen + ecartClub + g.EcartAge, r.SigmaAge)), r.AgeMin, r.AgeMax);

            // M24, M25 : niveau actuel et plafond.
            double v = f.Uniforme();
            double marge = (r.AgePivot - age > 0 ? r.AgePivot - age : 0) * r.PenteMarge * v;
            double niveau, plafond;
            if (jeune)
            {
                plafond = f.Normale(club.NiveauCible + r.PlafondJeunes.Moyenne + p.TalentLocal, r.PlafondJeunes.Sigma, r.PlafondJeunes.Min, r.PlafondJeunes.Max);
                niveau = plafond - marge;
            }
            else
            {
                niveau = f.Normale(club.NiveauCible, r.NiveauJoueur.Sigma, r.NiveauJoueur.Min, r.NiveauJoueur.Max);
                plafond = niveau + marge < r.PlafondMax ? niveau + marge : r.PlafondMax;
            }

            // M26 : attributs, la moyenne des clés vaut le niveau.
            var attributs = new List<(string, int)>();
            for (int k = 0; k < r.Attributs.Count; k++)
            {
                double? decalage = g.Decalages[k];
                if (decalage == null) continue;
                double x = niveau + decalage.Value - g.MoyenneDesCles + f.Normale(0.0, r.BruitAttribut);
                attributs.Add((r.Attributs[k], (int)Maths.Borner(Maths.Arrondir(x), r.AttributMin, r.AttributMax)));
            }

            // M27, M28 : taille et pied.
            int taille = (int)Maths.Arrondir(f.Normale(g.TailleMoyenne + p.TaillePays, g.TailleSigma, r.TailleMin, r.TailleMax));
            bool gaucher = f.Uniforme() < r.PartGauchers;
            bool ambidextre = f.Uniforme() < r.PartAmbidextres;
            int piedFaible = ambidextre ? 100 : (int)Maths.Borner(Maths.Arrondir(f.Normale(r.PiedFaible.Moyenne, r.PiedFaible.Sigma)), r.PiedFaible.Min, r.PiedFaible.Max);

            // M30 : nationalité.
            string nationalite = p.Id;
            if (f.Uniforme() < p.PartEtrangers * g.FacteurEtrangers)
            {
                var poids = new List<(string Id, double Poids)>();
                foreach (Pays q in donnees.Pays)
                    if (q.Id != p.Id) poids.Add((q.Id, q.NombreDeClubs * (q.R1 > p.R1 ? r.FacteurPaysPlusRiche : 1.0)));
                double total = 0.0;
                foreach (var (_, w) in poids) total += w;
                double x = f.Uniforme() * total;
                foreach (var (id, w) in poids)
                {
                    x -= w;
                    if (x <= 0) { nationalite = id; break; }
                }
            }

            // M31 : nom unique dans le monde, de la culture de sa nationalité.
            Culture culture = donnees.CultureDe(donnees.PaysDe(nationalite).Culture);
            string? prenom = null, nom = null;
            for (int essai = 0; essai < r.EssaisDeNoms && nom == null; essai++)
            {
                string pr = f.Choisir(culture.Prenoms);
                string no = Capitaliser(f.Choisir(culture.RacinesNoms) + f.Choisir(culture.SuffixesNoms));
                if (nomsPris.Add(pr + " " + no)) { prenom = pr; nom = no; }
            }
            if (nom == null || prenom == null)
                throw new ErreurDeNoms($"Aucun nom de joueur libre pour le club {club.Id} (joueur {j + 1}) après {r.EssaisDeNoms} essais : les listes de la culture « {culture.Nom} » sont trop courtes (donnees/monde/noms.json).");

            // M29 : champs cachés de progression.
            double vitesse = Maths.Arrondir(f.Normale(r.VitesseProgression.Moyenne, r.VitesseProgression.Sigma, r.VitesseProgression.Min, r.VitesseProgression.Max) * 100.0) / 100.0;
            double alea = Maths.Arrondir(f.Normale(r.AleaAnnuel.Moyenne, r.AleaAnnuel.Sigma, r.AleaAnnuel.Min, r.AleaAnnuel.Max) * 100.0) / 100.0;
            int fragilite = (int)f.Normale(r.Fragilite.Moyenne, r.Fragilite.Sigma, r.Fragilite.Min, r.Fragilite.Max);
            int pro = (int)f.Normale(r.Professionnalisme.Moyenne, r.Professionnalisme.Sigma, r.Professionnalisme.Min, r.Professionnalisme.Max);
            int ambition = (int)f.Normale(r.Ambition.Moyenne, r.Ambition.Sigma, r.Ambition.Min, r.Ambition.Max);

            joueurs.Add(new Joueur($"{club.Id}-J{j + 1:00}", club.Id, nom, prenom, nationalite, sp, jeune, age, taille,
                gaucher ? "gauche" : "droit", piedFaible, attributs, (int)Maths.Arrondir(plafond), vitesse, alea, fragilite, pro, ambition));
            niveaux.Add(niveau);
        }
    }
}

using Jeu.Noyau;

namespace Jeu.Progression;

/// <summary>Ce qu'une simulation de N saisons a relevé. Des constats, jamais des cibles.</summary>
public sealed class ReleveDeSimulation
{
    public int Joueurs, Saisons, AgeDeDepart;
    /// <summary>[rang d'âge, famille] : somme des moyennes de famille des joueurs, au 1er juillet ; rang 0 = âge de départ.</summary>
    public double[,] SommesParAge = new double[0, 4];
    public int[] EffectifsParAge = Array.Empty<int>();
    public int Blessures, Recidives, BlessuresEnMatch;
    public int[] ParGravite = new int[3];
    public List<int>[] DureesParGravite = { new(), new(), new() };
    public double HeuresDeMatch, HeuresDEntrainement;
    /// <summary>Moyenne des quatre familles par maturité (-2 à +2) : [maturité + 2, 0 = âge de départ, 1 = 22 ans].</summary>
    public double[,] MaturiteSommes = new double[5, 2];
    public int[] MaturiteEffectifs = new int[5];
    /// <summary>Moyennes individuelles à 22 ans des tardifs (-2) et des précoces (+2), pour lire « pas toujours ».</summary>
    public List<double> Tardifs22 = new(), Precoces22 = new();
    public string Empreinte = "";
    public List<Joueur> Final = new();

    public double MoyenneParAge(int rang, Famille f) => EffectifsParAge[rang] == 0 ? 0.0 : SommesParAge[rang, (int)f] / EffectifsParAge[rang];
}

/// <summary>
/// La simulation d'essai de « ./simu progression » et les expériences qui lisent les sept critères d'acceptation.
/// Tout tirage vient de la graine, par flux nommés : « generation », « selection », « blessures », « alea », « forme ».
/// </summary>
public static class SimulationDEssai
{
    public const int JoursParSemaine = 7;

    /// <summary>Un joueur de l'effectif d'essai, tiré de la graine (flux « generation »). Le précoce naît plus fort (P9).</summary>
    public static (Joueur Joueur, double Titularisation) Generer(EssaiDeProgression e, Hasard h)
    {
        var j = new Joueur
        {
            Age = e.AgeDeDepart,
            Gardien = h.Unite() < e.PartDeGardiens,
            Maturite = h.Entier(5) - 2,
            Plafond = h.Entre(e.PlafondMin, e.PlafondMax),
            VitesseProgression = h.Entre(e.VitesseMin, e.VitesseMax),
            AleaAnnuel = h.Entre(e.AleaMin, e.AleaMax),
            Fragilite = h.Entre(e.FragiliteMin, e.FragiliteMax),
            Professionnalisme = (int)e.ProMin + h.Entier((int)(e.ProMax - e.ProMin) + 1),
        };
        double niveau = e.AttributMoyen + e.PointsParAnneeDeMaturite * j.Maturite;
        for (int a = 0; a < Attributs.Nombre; a++)
            j.Valeurs[a] = Maths.Borner(niveau + e.AttributEcartType * h.NormalePlafonnee(), 0.0, 100.0);
        j.PiedFaible = Maths.Borner(e.AttributMoyen + e.AttributEcartType * h.NormalePlafonnee(), 0.0, 100.0);
        double titularisation = h.Entre(e.TitularisationMin, e.TitularisationMax);
        return (j, titularisation);
    }

    public static double MoyenneDeFamille(Joueur j, Famille f)
    {
        int[] indices = Attributs.IndicesDe(f);
        double s = 0.0;
        foreach (int i in indices) s += j.Valeurs[i];
        return s / indices.Length;
    }

    public static double MoyenneGenerale(Joueur j) => j.Valeurs.Sum() / j.Valeurs.Length;

    /// <summary>
    /// N joueurs du même âge, S saisons du calendrier d'essai. Retours anticipés : la règle des clubs de l'ordinateur
    /// (f' ≥ 0,85). Minutes : un joueur disponible joue un match entier avec sa probabilité de titularisation.
    /// </summary>
    public static ReleveDeSimulation Simuler(ReglagesDeProgression r, EssaiDeProgression e, int joueurs, int saisons, long graine)
    {
        Hasard hGen = Hasard.Flux(graine, "generation"), hSel = Hasard.Flux(graine, "selection"), hBle = Hasard.Flux(graine, "blessures");
        Hasard hAlea = Hasard.Flux(graine, "alea"), hForme = Hasard.Flux(graine, "forme");
        var effectif = new Joueur[joueurs];
        var titu = new double[joueurs];
        for (int k = 0; k < joueurs; k++) (effectif[k], titu[k]) = Generer(e, hGen);

        int jours28 = (int)r.FormeJoursRythme, semaines52 = (int)r.SemainesParAn;
        var minutesJour = new int[joueurs, jours28];
        var minutesSemaine = new int[joueurs, semaines52];
        var matchsSemaine = new int[semaines52];
        var dernierMatch = new int?[joueurs];
        var suivis = new List<Creneau>[joueurs];
        for (int k = 0; k < joueurs; k++) suivis[k] = new List<Creneau>();

        var releve = new ReleveDeSimulation
        {
            Joueurs = joueurs, Saisons = saisons, AgeDeDepart = e.AgeDeDepart,
            SommesParAge = new double[saisons + 1, 4], EffectifsParAge = new int[saisons + 1],
        };
        int rang22 = 22 - e.AgeDeDepart;
        int semaineAbsolue = 0;
        for (int s = 0; s <= saisons; s++)
        {
            if (s > 0) foreach (Joueur j in effectif) Cycle.PremierJuillet(r, j, hAlea);
            foreach (Joueur j in effectif)
            {
                for (int f = 0; f < 4; f++) releve.SommesParAge[s, f] += MoyenneDeFamille(j, (Famille)f);
                releve.EffectifsParAge[s]++;
                if (s == 0 || s == rang22)
                {
                    releve.MaturiteSommes[j.Maturite + 2, s == 0 ? 0 : 1] += MoyenneGenerale(j);
                    if (s == 0) releve.MaturiteEffectifs[j.Maturite + 2]++;
                    if (s == rang22 && j.Maturite == -2) releve.Tardifs22.Add(MoyenneGenerale(j));
                    if (s == rang22 && j.Maturite == 2) releve.Precoces22.Add(MoyenneGenerale(j));
                }
            }
            if (s == saisons) break;

            for (int w = 0; w < e.Saison.Count; w++, semaineAbsolue++)
            {
                Planning p = e.Saison[w];
                int ws = semaineAbsolue % semaines52;
                matchsSemaine[ws] = p.NombreDeMatchs;
                for (int k = 0; k < joueurs; k++) minutesSemaine[k, ws] = 0;
                for (int d = 0; d < JoursParSemaine; d++)
                {
                    int jour = semaineAbsolue * JoursParSemaine + d;
                    JourDePlanning jp = p.Jours[d];
                    for (int k = 0; k < joueurs; k++)
                    {
                        Joueur j = effectif[k];
                        Blessures.RetourParLOrdinateur(r, j, jour);
                        double minutes = 0.0;
                        // Un tirage de sélection par joueur et par match, qu'il soit disponible ou non : le nombre de tirages ne dépend de rien.
                        if (jp.Match) minutes = hSel.Unite() < titu[k] ? r.MinutesParMatch : 0.0;
                        int? depuis = dernierMatch[k] is int dm ? jour - dm : null;
                        var jj = new JourneeDuJoueur(jour, jp, minutes, StyleDeJeu.Neutre, depuis, p.PartDeLAxeParJour(r, d), e.NiveauDuSoigneur);
                        BilanDuJour b = Cycle.Jour(r, j, jj, hBle);
                        suivis[k].AddRange(b.Suivis);
                        int mj = (int)b.MinutesJouees;
                        if (mj > 0) dernierMatch[k] = jour;
                        minutesJour[k, jour % jours28] = mj;
                        minutesSemaine[k, ws] += mj;
                        int m28 = 0;
                        for (int i = 0; i < jours28; i++) m28 += minutesJour[k, i];
                        j.Minutes28j = m28;
                        releve.HeuresDeMatch += b.HeuresDeMatch;
                        releve.HeuresDEntrainement += b.HeuresDEntrainement;
                        if (b.Blessure is BlessureSurvenue bs)
                        {
                            releve.Blessures++;
                            if (bs.Recidive) releve.Recidives++;
                            if (bs.Exposition.EstUnMatch) releve.BlessuresEnMatch++;
                            releve.ParGravite[(int)bs.Type.Gravite]++;
                            releve.DureesParGravite[(int)bs.Type.Gravite].Add(bs.D);
                        }
                    }
                }
                int matchs52 = 0;
                for (int i = 0; i < semaines52; i++) matchs52 += matchsSemaine[i];
                for (int k = 0; k < joueurs; k++)
                {
                    int m52 = 0;
                    for (int i = 0; i < semaines52; i++) m52 += minutesSemaine[k, i];
                    effectif[k].Minutes52s = m52;
                    Cycle.FinDeSemaine(r, effectif[k], suivis[k], Variation.PartDeMinutes(r, m52, matchs52), hForme);
                    suivis[k].Clear();
                }
            }
        }
        releve.Final = effectif.ToList();
        releve.Empreinte = EcritureDuJoueur.EmpreinteDe(effectif);
        return releve;
    }

    /// <summary>
    /// Critère 2 : Fe le soir de la veille de chaque match de la dernière de 20 semaines du même planning (fatigue seule
    /// allumée, professionnalisme par défaut, matchs entiers, style neutre). Rend Fe la veille du premier et du dernier match.
    /// </summary>
    public static (double VeillePremier, double VeilleDernier) FatigueEnRegime(ReglagesDeProgression r, Planning p, int semaines = 20)
    {
        ReglagesDeProgression rf = r.AvecInterrupteurs(Interrupteurs.ToutEteint.Avec("p_fatigue"));
        var j = new Joueur();
        Hasard h = Hasard.Flux(0, "sans-tirage");
        var veilles = new List<double>();
        for (int w = 0; w < semaines; w++)
        {
            veilles.Clear();
            for (int d = 0; d < JoursParSemaine; d++)
            {
                Cycle.Jour(rf, j, new JourneeDuJoueur(w * JoursParSemaine + d, p.Jours[d], rf.MinutesParMatch, StyleDeJeu.Neutre, null, 0.0, 50), h);
                if (p.Jours[(d + 1) % JoursParSemaine].Match) veilles.Add(FatigueEtForme.Fe(rf, j));
            }
        }
        return veilles.Count == 0 ? (0.0, 0.0) : (veilles[0], veilles[^1]);
    }

    /// <summary>Critère 2 : la moyenne de E sur les 22 attributs pour les créneaux d'un planning (entraînement allumé).</summary>
    public static double MoyenneDeE(ReglagesDeProgression r, Planning p)
    {
        ReglagesDeProgression re = r.AvecInterrupteurs(r.Interrupteurs.Avec("p_entrainement"));
        return TauxDEntrainement.Calculer(re, p.Jours.SelectMany(x => x.Creneaux).ToArray(), null).Average();
    }

    /// <summary>Critère 5 : part des durées vraies dans la fourchette annoncée, et largeur moyenne (jours), par niveau de soigneur.</summary>
    public static (double Dedans, double Largeur) Diagnostic(ReglagesDeProgression r, int niveau, int blessures, long graine)
    {
        Hasard h = Hasard.Flux(graine, "diagnostic-" + niveau);
        var j = new Joueur();
        int dedans = 0;
        double largeur = 0.0;
        for (int i = 0; i < blessures; i++)
        {
            double u = h.Unite() * 100.0, cumul = 0.0;
            TypeDeBlessure t = r.Catalogue[^1];
            foreach (TypeDeBlessure c in r.Catalogue) { cumul += c.Part; if (u < cumul) { t = c; break; } }
            int d = Blessures.DureeVraie(r, j, t, h);
            double e = Blessures.Estimation(r, d, niveau, h);
            (double bas, double haut) = Blessures.Fourchette(r, e, niveau);
            if (d >= bas && d <= haut) dedans++;
            largeur += haut - bas;
        }
        return (dedans / (double)blessures, largeur / blessures);
    }

    /// <summary>Ce que l'expérience du critère 7 a relevé, en parts de joueurs.</summary>
    public sealed record ReblessuresApresLeRetour(double MemeTypeAvantD, double TouteAvantD, double MemeType60, double Toute60);

    /// <summary>
    /// Critère 7 : des joueurs identiques ont la même blessure (mêmes durées vraies dans les deux groupes) ; les uns
    /// rentrent au premier jour où f ≥ 0,6, les autres guéris. On suit les jours qui suivent le retour, avec la semaine
    /// de référence (un match entier le samedi). Deux fenêtres : les jours qui séparaient le retour anticipé de D (la
    /// même durée pour les deux groupes, joueur par joueur), et les jours suivis du fichier d'essai (60).
    /// </summary>
    public static ReblessuresApresLeRetour RetourAnticipeContreComplet(ReglagesDeProgression r, EssaiDeProgression e, bool anticipe, long graine)
    {
        ReglagesDeProgression rr = r.AvecInterrupteurs(Interrupteurs.ToutEteint.Avec("p_fatigue", "p_blessures", "p_recidive", "p_retour_anticipe"));
        Hasard hDuree = Hasard.Flux(graine, "retour-durees");
        Hasard hBle = Hasard.Flux(graine, anticipe ? "retour-anticipe" : "retour-complet");
        Planning p = Planning.DeReference(rr);
        TypeDeBlessure type = rr.Type(e.RetourType);
        int memeAvantD = 0, touteAvantD = 0, meme60 = 0, toute60 = 0;
        for (int k = 0; k < e.RetourJoueurs; k++)
        {
            var j = new Joueur { Age = e.RetourAge, Fragilite = 1.0, Professionnalisme = 50 };
            for (int a = 0; a < Attributs.Nombre; a++) j.Valeurs[a] = 50.0;
            int d = Blessures.DureeVraie(rr, j, type, hDuree);
            int ecoulesAnticipe = 0;
            while ((double)ecoulesAnticipe / d < e.RetourF) ecoulesAnticipe++;
            int fenetre = d - ecoulesAnticipe;
            int jourDuRetour = 1000;
            if (anticipe && fenetre > 0)
            {
                j.Blessure = new Blessure { Type = type.Id, D = d, E = d, JoursRestants = fenetre };
                Blessures.RetourAnticipe(rr, j, jourDuRetour);
            }
            else j.Historique.Add(new AntecedentDeBlessure(type.Id, jourDuRetour, false));
            for (int x = 0; x < e.RetourJoursSuivis; x++)
            {
                JourDePlanning jp = p.Jours[x % 7];
                BilanDuJour b = Cycle.Jour(rr, j, new JourneeDuJoueur(jourDuRetour + x, jp, rr.MinutesParMatch, StyleDeJeu.Neutre, null, 0.0, 50), hBle);
                if (b.Blessure is not BlessureSurvenue bs) continue;
                bool meme = bs.Type.Id == type.Id;
                toute60++;
                if (meme) meme60++;
                if (x < fenetre) { touteAvantD++; if (meme) memeAvantD++; }
                break;
            }
        }
        double n = e.RetourJoueurs;
        return new ReblessuresApresLeRetour(memeAvantD / n, touteAvantD / n, meme60 / n, toute60 / n);
    }

    /// <summary>Critère 6 : tout éteint, S saisons ; vrai si chaque joueur est resté identique (l'âge et les minutes jouées, qui suivent le calendrier, mis à part).</summary>
    public static bool ToutEteintFige(ReglagesDeProgression r, EssaiDeProgression e, int joueurs, int saisons, long graine)
    {
        ReglagesDeProgression r0 = r.AvecInterrupteurs(Interrupteurs.ToutEteint);
        Hasard hGen = Hasard.Flux(graine, "generation");
        var avant = new List<string>();
        for (int k = 0; k < joueurs; k++) avant.Add(EcritureDuJoueur.EnJson(Generer(e, hGen).Joueur));
        ReleveDeSimulation apres = Simuler(r0, e, joueurs, saisons, graine);
        for (int k = 0; k < joueurs; k++)
        {
            Joueur j = apres.Final[k];
            if (j.Age != e.AgeDeDepart + saisons) return false;
            // L'âge et les compteurs de minutes suivent le calendrier, pas un bloc : on les remet avant de comparer.
            j.Age = e.AgeDeDepart;
            j.Minutes28j = 0;
            j.Minutes52s = 0;
            if (EcritureDuJoueur.EnJson(j) != avant[k]) return false;
        }
        return true;
    }
}

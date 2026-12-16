using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Mesures;

/// <summary>
/// Ce qu'on garde d'un match une fois son journal lu : sa graine, son empreinte, et ses quantités
/// élémentaires, toutes entières. Rien n'est résumé ici : c'est le Lot qui résume.
/// </summary>
public sealed class MesuresDUnMatch
{
    private readonly long[] _quantites;

    public MesuresDUnMatch(long graine, string empreinte, bool positionsFournies, long[] quantites, bool enteteComplet = true)
    {
        EnteteComplet = enteteComplet;
        if (quantites.Length != Catalogue.Quantites.Count)
            throw new ArgumentException("Il faut une valeur par quantité du catalogue, dans son ordre.", nameof(quantites));
        Graine = graine;
        Empreinte = empreinte;
        PositionsFournies = positionsFournies;
        _quantites = quantites;
    }

    public long Graine { get; }

    /// <summary>L'empreinte écrite sur la ligne de fin du journal.</summary>
    public string Empreinte { get; }

    /// <summary>Faux si le journal ne contient pas de positions continues : les quantités tirées des positions ne valent alors rien.</summary>
    public bool PositionsFournies { get; }

    /// <summary>
    /// Faux si le journal ne dit pas le sens d'attaque de chaque période, ou ne nomme pas les gardiens et les deux lignes
    /// dans son en-tête : les quantités qui en dépendent ne valent alors rien, et ne sont jamais présentées comme mesurées.
    /// </summary>
    public bool EnteteComplet { get; }

    /// <summary>Les quantités, dans l'ordre du catalogue.</summary>
    public IReadOnlyList<long> Quantites => _quantites;

    public long Valeur(string quantite)
    {
        int rang = Catalogue.Rang(quantite);
        if (rang < 0) throw new ArgumentException($"Quantité inconnue : « {quantite} ».", nameof(quantite));
        return _quantites[rang];
    }
}

/// <summary>
/// Le calcul des mesures d'un match. Il lit les lignes du journal une à une, dans l'ordre où elles
/// arrivent. Il ne suppose pas que les événements arrivent dans l'ordre des pas (un événement à issue
/// différée est écrit après coup) : il garde donc le strict nécessaire de chaque événement et de chaque
/// trame, puis les remet dans l'ordre des pas avant de calculer ce qui dépend du sens d'attaque ou de la
/// possession. Tous les comptes sont entiers, pour que le même journal donne les mêmes mesures sur toute machine.
/// À égalité de pas, l'ordre d'arrivée dans le journal départage : l'état « à un pas donné » est celui
/// après tous les événements écrits à ce pas.
/// </summary>
public static class CalculDesMesures
{
    public const string PositionsContinues = "continues";

    /// <summary>Une passe longue est d'au moins 32 mètres (convention M7 de la liste des tests).</summary>
    public const long PasseLongueCm = 3200;

    /// <summary>Un couloir extérieur : |y| au-dessus de 20,4 mètres (règle R20).</summary>
    public const long CouloirExterieurCm = 2040;

    /// <summary>
    /// Critère « porteur bloqué » (spécification, sous R45, 2026-12-12) : une possession individuelle de plus de
    /// 300 pas (30 s de jeu). C'est un seuil de détection de l'outil, comme une convention de la liste des tests,
    /// pas un réglage du jeu.
    /// </summary>
    public const long PorteurBloquePas = 300;

    private readonly record struct Periode(long Pas, int SensA, int SensB);
    private readonly record struct EvtEtat(long Pas, int Ordre, char Genre, char Equipe, string Issue, long X, long Y);
    private readonly record struct Passe(long Pas, long PasFin, char Equipe, bool Tentee, bool Jugee, bool Reussie, bool RemiseNon, PointCm Depart, PointCm Arrivee);
    private readonly record struct Tir(long Pas, char Equipe, string Issue, PointCm Position);
    private struct ResumeDeTrame
    {
        public long Pas, MinX, MaxX, MinY, MaxY, SommeDefense, SommeMilieu;
    }

    public static MesuresDUnMatch Mesurer(IEnumerable<LigneDuJournal> journal)
    {
        var q = new long[Catalogue.Quantites.Count];
        int rangPas = Catalogue.Rang(Catalogue.Pas);
        int rangTrames = Catalogue.Rang(Catalogue.Trames);
        int rangEvenements = Catalogue.Rang(Catalogue.Evenements);
        int rangAnomalies = Catalogue.Rang(Catalogue.AnomaliesTechniques);
        int rangRebonds = Catalogue.Rang(Catalogue.Rebonds);
        int rangContacts = Catalogue.Rang(Catalogue.Contacts);
        int rangContactsA = Catalogue.Rang(Catalogue.ContactsA);
        int rangContactsB = Catalogue.Rang(Catalogue.ContactsB);
        int rangSignaux = Catalogue.Rang(Catalogue.Signaux);
        int rangSignauxA = Catalogue.Rang(Catalogue.SignauxA);
        int rangSignauxB = Catalogue.Rang(Catalogue.SignauxB);
        int rangBallon = Catalogue.Rang(Catalogue.DistanceDuBallonCm);
        int rangHauteur = Catalogue.Rang(Catalogue.HauteurDuBallonCumuleeCm);
        int rangJoueursA = Catalogue.Rang(Catalogue.DistanceDesJoueursCmA);
        int rangJoueursB = Catalogue.Rang(Catalogue.DistanceDesJoueursCmB);
        int rangBloques = Catalogue.Rang(Catalogue.PorteursBloques);
        int rangPlusLongue = Catalogue.Rang(Catalogue.PlusLonguePossessionPas);
        // La possession individuelle en cours (précision sous R31) : le porteur, lu dans la trame, et le nombre de
        // trames consécutives où il tient le ballon. Elle s'arrête dès que le ballon n'est plus « tenu » ou change de porteur.
        string? porteurEnCours = null;
        long longueurEnCours = 0;
        void FinirLaPossession()
        {
            if (longueurEnCours > PorteurBloquePas) q[rangBloques]++;
            if (longueurEnCours > q[rangPlusLongue]) q[rangPlusLongue] = longueurEnCours;
            porteurEnCours = null;
            longueurEnCours = 0;
        }

        Entete? entete = null;
        Fin? fin = null;
        Trame? precedente = null;
        long dernierPas = 0;

        var periodes = new List<Periode>();
        var etats = new List<EvtEtat>();      // possession, remise_en_jeu, ballon_mort, phase
        var passes = new List<Passe>();
        var tirs = new List<Tir>();
        var resumes = new List<ResumeDeTrame>();
        var auBallon = new JoueursAuBallon();
        var defenseDesTirs = new DefenseDesTirs();
        int ordre = 0;

        foreach (LigneDuJournal ligne in journal)
        {
            switch (ligne)
            {
                case Entete e:
                    entete = e;
                    auBallon.LireLEntete(e);
                    defenseDesTirs.LireLEntete(e);
                    break;

                case Trame t:
                    q[rangTrames]++;
                    if (t.Pas > dernierPas) dernierPas = t.Pas;
                    q[rangHauteur] += t.Ballon.HauteurCm;
                    if (precedente != null)
                    {
                        q[rangBallon] += Chemin(precedente.Ballon.Position, t.Ballon.Position);
                        q[rangJoueursA] += CheminDUneEquipe(precedente.JoueursA, t.JoueursA);
                        q[rangJoueursB] += CheminDUneEquipe(precedente.JoueursB, t.JoueursB);
                    }
                    precedente = t;
                    auBallon.LireLaTrame(t);
                    defenseDesTirs.LireLaTrame(t);
                    if (entete != null) resumes.Add(Resumer(entete, t));
                    string? porteur = PorteurDeLaTrame(t);
                    if (porteur == null || porteur != porteurEnCours) FinirLaPossession();
                    if (porteur != null)
                    {
                        porteurEnCours = porteur;
                        longueurEnCours++;
                    }
                    break;

                case Evenement ev:
                    q[rangEvenements]++;
                    if (ev.Pas > dernierPas) dernierPas = ev.Pas;
                    bool equipeA = string.Equals(ev.Equipe, Evenement.EquipeA, StringComparison.Ordinal);
                    bool equipeB = string.Equals(ev.Equipe, Evenement.EquipeB, StringComparison.Ordinal);
                    char eq = equipeA ? 'A' : equipeB ? 'B' : '-';
                    switch (ev.Genre)
                    {
                        case Catalogue.GenreAnomalieTechnique:
                            q[rangAnomalies]++;
                            break;
                        case Catalogue.GenreRebond:
                            q[rangRebonds]++;
                            break;
                        case Catalogue.GenreContact:
                            q[rangContacts]++;
                            if (equipeA) q[rangContactsA]++;
                            if (equipeB) q[rangContactsB]++;
                            break;
                        case Catalogue.GenreSignal:
                            q[rangSignaux]++;
                            if (equipeA) q[rangSignauxA]++;
                            if (equipeB) q[rangSignauxB]++;
                            break;
                        case "debut_de_periode":
                            Valeur? sens = ev.ChampPropre("sens");
                            if (sens != null && sens.Sorte == SorteDeValeur.Objet)
                            {
                                Valeur? a = sens.Chercher("A"), b = sens.Chercher("B");
                                if (a != null && b != null) periodes.Add(new Periode(ev.Pas, (int)a.EnEntier(), (int)b.EnEntier()));
                            }
                            break;
                        // Une lettre par genre : p = possession, r = remise_en_jeu, b = ballon_mort, h = phase.
                        case "possession":
                            etats.Add(new EvtEtat(ev.Pas, ordre++, 'p', eq, ev.Issue ?? "", ev.Position?.X ?? 0, ev.Position?.Y ?? 0));
                            break;
                        case "remise_en_jeu":
                            etats.Add(new EvtEtat(ev.Pas, ordre++, 'r', eq, ev.Issue ?? "", ev.Position?.X ?? 0, ev.Position?.Y ?? 0));
                            DuelsEtFautes.Lire(ev, eq, q);
                            break;
                        case "ballon_mort":
                            etats.Add(new EvtEtat(ev.Pas, ordre++, 'b', eq, ev.Issue ?? "", ev.Position?.X ?? 0, ev.Position?.Y ?? 0));
                            break;
                        case "phase":
                            etats.Add(new EvtEtat(ev.Pas, ordre++, 'h', eq, ev.Issue ?? "", ev.Position?.X ?? 0, ev.Position?.Y ?? 0));
                            break;
                        case "passe":
                            RangerUnePasse(ev, eq, passes);
                            auBallon.LireLaPasse(ev, eq);
                            defenseDesTirs.LireLaPasse(ev, eq);
                            break;
                        case "centre":
                            if (equipeB) q[Catalogue.Rang(Catalogue.CentresB)]++;
                            break;
                        case "tir":
                            if (ev.Position != null) tirs.Add(new Tir(ev.Pas, eq, ev.Issue ?? "", ev.Position.Value));
                            auBallon.LireLeTir(ev, eq);
                            defenseDesTirs.LireLeTir(ev, eq);
                            break;
                        case "but":
                            q[Catalogue.Rang(Catalogue.Buts)]++;
                            break;
                        // Étape 2.5b : fautes, coups francs, duels, têtes (DuelsEtFautes.cs). « remise_en_jeu » est aussi lu plus haut pour la possession.
                        case DuelsEtFautes.GenreFaute:
                        case DuelsEtFautes.GenreDuel:
                        case DuelsEtFautes.GenreTete:
                            DuelsEtFautes.Lire(ev, eq, q);
                            break;
                    }
                    break;

                case Fin f:
                    fin = f;
                    break;
            }
        }

        if (entete == null)
            throw new JournalIllisible("Journal illisible : il n'a pas d'en-tête, on ne peut pas le mesurer.");
        if (fin == null)
            throw new JournalIllisible("Journal illisible : il n'a pas de ligne de fin (fichier coupé ?), on ne peut pas le mesurer. Rejoue le match pour le refabriquer.");

        FinirLaPossession();
        auBallon.Finir(q);
        q[rangPas] = fin.Pas > dernierPas ? fin.Pas : dernierPas;
        bool positions = string.Equals(entete.Fournit, PositionsContinues, StringComparison.Ordinal) && q[rangTrames] > 0;

        periodes.Sort((x, y) => x.Pas.CompareTo(y.Pas));
        bool enteteComplet = periodes.Count > 0 && LesChampsDeLEnteteSontLa(entete);

        defenseDesTirs.Finir(q, enteteComplet, (pas, equipeA) => Sens(periodes, pas, equipeA), entete.Terrain.LongueurCm / 2);
        MesurerLesEvenements(q, passes, tirs, periodes, enteteComplet, entete.Terrain.LongueurCm / 2);
        MesurerLaPossession(q, etats, fin.Pas > dernierPas ? fin.Pas : dernierPas, periodes, enteteComplet, entete.Terrain.LongueurCm / 2);
        if (enteteComplet) MesurerLesTrames(q, entete, resumes, etats, passes, periodes, entete.Terrain.LongueurCm / 2);
        return new MesuresDUnMatch(entete.Graine, fin.Empreinte, positions, q, enteteComplet);
    }

    /// <summary>
    /// Le porteur (son texte JSON) si la trame montre le ballon « tenu » par ce joueur, sinon rien. Les champs « etat » et « porteur » du
    /// ballon sont ceux du moteur à agents ; un journal qui ne les écrit pas (le factice) n'a jamais de porteur.
    /// </summary>
    private static string? PorteurDeLaTrame(Trame t)
    {
        Valeur? etat = null, porteur = null;
        foreach (Champ c in t.Ballon.ChampsAjoutes)
        {
            if (c.Nom == "etat") etat = c.Valeur;
            else if (c.Nom == "porteur") porteur = c.Valeur;
        }
        if (etat == null || etat.EstNul || etat.EnTexte() != "tenu" || porteur == null || porteur.EstNul) return null;
        // Le porteur tel qu'écrit ({"equipe":…,"numero":…}) sert de clé : deux trames du même joueur l'écrivent pareil.
        return porteur.EnJson();
    }

    private static bool LesChampsDeLEnteteSontLa(Entete e) =>
        e.EquipeA.Facultatifs.Gardien != null && e.EquipeA.Facultatifs.LigneDefensive != null && e.EquipeA.Facultatifs.LigneDuMilieu != null
        && e.EquipeB.Facultatifs.Gardien != null;

    // --- Lecture des champs propres : un journal écrit par le moteur donne des nombres fixes (mètres, deux décimales),
    // --- un journal relu d'un fichier aussi ; on accepte aussi un entier ou un réel pour ne pas dépendre de la forme.
    private static long EnCentimetres(Valeur v)
    {
        switch (v.Sorte)
        {
            case SorteDeValeur.Fixe:
                long m = v.Mantisse;
                for (int d = v.Decimales; d < 2; d++) m *= 10;
                for (int d = v.Decimales; d > 2; d--) m /= 10;
                return m;
            case SorteDeValeur.Entier: return v.EnEntier() * 100;
            default: return Geometrie.EnCentimetres(v.EnReel());
        }
    }

    private static PointCm? LirePoint(Valeur? v)
    {
        if (v == null || v.Sorte != SorteDeValeur.Liste || v.Elements.Count != 2) return null;
        return new PointCm(EnCentimetres(v.Elements[0]), EnCentimetres(v.Elements[1]));
    }

    private static void RangerUnePasse(Evenement ev, char equipe, List<Passe> passes)
    {
        string remise = ev.ChampPropre("remise") is Valeur r && r.Sorte == SorteDeValeur.Texte ? r.EnTexte() : "";
        if (remise == "touche" || ev.Position == null) return; // une touche n'est pas une passe tentée
        PointCm? arrivee = LirePoint(ev.ChampPropre("arrivee"));
        long pasFin = ev.ChampPropre("pas_fin") is Valeur f && f.Sorte == SorteDeValeur.Entier ? f.EnEntier() : ev.Pas;
        bool jugee = ev.Issue != "sans_suite";
        // Sans lieu d'arrivée, une passe compte comme tentée et jugée mais ne sert à aucune mesure de lieu : on la place à son départ.
        passes.Add(new Passe(ev.Pas, pasFin, equipe, true, jugee, jugee && ev.Issue == "recue", remise == "non", ev.Position.Value, arrivee ?? ev.Position.Value));
    }

    private static int Sens(IReadOnlyList<Periode> periodes, long pas, bool equipeA)
    {
        Periode choisie = periodes[0];
        foreach (Periode p in periodes)
        {
            if (p.Pas <= pas) choisie = p; else break;
        }
        return equipeA ? choisie.SensA : choisie.SensB;
    }

    private static long Carre(long x) => x * x;

    private static void MesurerLesEvenements(long[] q, List<Passe> passes, List<Tir> tirs, List<Periode> periodes, bool enteteComplet, long demiLongueurCm)
    {
        foreach (Passe p in passes)
        {
            q[Catalogue.Rang(Catalogue.PassesTentees)]++;
            if (p.Jugee) q[Catalogue.Rang(Catalogue.PassesJugees)]++;
            if (p.Reussie) q[Catalogue.Rang(Catalogue.PassesReussies)]++;
            bool longue = Carre(p.Arrivee.X - p.Depart.X) + Carre(p.Arrivee.Y - p.Depart.Y) >= Carre(PasseLongueCm);
            if (p.Equipe == 'A')
            {
                q[Catalogue.Rang(Catalogue.PassesTenteesA)]++;
                if (p.Jugee) q[Catalogue.Rang(Catalogue.PassesJugeesA)]++;
                if (p.Reussie) q[Catalogue.Rang(Catalogue.PassesReussiesA)]++;
                if (p.Jugee && longue) q[Catalogue.Rang(Catalogue.PassesLonguesJugeesA)]++;
            }
            if (p.Equipe == 'B' && p.RemiseNon)
            {
                q[Catalogue.Rang(Catalogue.PassesRemiseNonTenteesB)]++;
                if (p.Jugee) q[Catalogue.Rang(Catalogue.PassesRemiseNonJugeesB)]++;
                if (p.Reussie)
                {
                    q[Catalogue.Rang(Catalogue.PassesRemiseNonReussiesB)]++;
                    if ((p.Arrivee.Y > CouloirExterieurCm || p.Arrivee.Y < -CouloirExterieurCm)) q[Catalogue.Rang(Catalogue.PassesRemiseNonReussiesCouloirsB)]++;
                }
                if (enteteComplet)
                {
                    // Camp de A : u de A inférieur à 52,5 m, soit sensA × x inférieur à zéro.
                    if (Sens(periodes, p.Pas, true) * p.Depart.X < 0) q[Catalogue.Rang(Catalogue.PassesRemiseNonTenteesBDansLeCampDeA)]++;
                    // Sans gain de terrain, vu de B : l'arrivée n'est pas plus proche de la ligne de but adverse que le départ.
                    if (p.Jugee && Sens(periodes, p.Pas, false) * (p.Arrivee.X - p.Depart.X) <= 0) q[Catalogue.Rang(Catalogue.PassesRemiseNonSansGainB)]++;
                }
            }
        }

        foreach (Tir t in tirs)
        {
            q[Catalogue.Rang(Catalogue.Tirs)]++;
            if (t.Issue != "sans_suite") q[Catalogue.Rang(Catalogue.TirsJuges)]++;
            if (t.Issue == "cadre") q[Catalogue.Rang(Catalogue.TirsCadres)]++;
            if (t.Equipe == 'A')
            {
                q[Catalogue.Rang(Catalogue.TirsA)]++;
                if (enteteComplet)
                {
                    // Le but adverse de A est à u = 105 m, soit x = sensA × 52,5 m ; son centre est à y = 0.
                    long butX = Sens(periodes, t.Pas, true) * demiLongueurCm;
                    q[Catalogue.Rang(Catalogue.TirsDistanceCmA)] += Maths.Arrondir(Maths.Racine(Carre(t.Position.X - butX) + Carre(t.Position.Y)));
                }
            }
        }
    }

    /// <summary>
    /// La possession de A et les séquences de A, d'après les événements remis dans l'ordre des pas.
    /// Le ballon est en jeu entre une remise_en_jeu et le ballon_mort suivant ; l'équipe en possession est
    /// celle du dernier événement possession. Une période finie sans ballon_mort est fermée au dernier pas du match.
    /// </summary>
    private static void MesurerLaPossession(long[] q, List<EvtEtat> etats, long dernierPas, List<Periode> periodes, bool enteteComplet, long demiLongueurCm)
    {
        etats.Sort((x, y) => x.Pas != y.Pas ? x.Pas.CompareTo(y.Pas) : x.Ordre.CompareTo(y.Ordre));
        bool enJeu = false;
        char possede = '-';
        long depuis = 0;
        int rangPossession = Catalogue.Rang(Catalogue.PossessionPasA);
        int rangEnJeu = Catalogue.Rang(Catalogue.BallonEnJeuPas);
        int rangSequences = Catalogue.Rang(Catalogue.SequencesA);
        int rangRecup = Catalogue.Rang(Catalogue.RecuperationsA);
        int rangRecupHauteur = Catalogue.Rang(Catalogue.RecuperationsHauteurCmA);

        void Arreter(long pas)
        {
            if (!enJeu) return;
            q[rangEnJeu] += pas - depuis;
            if (possede == 'A') q[rangPossession] += pas - depuis;
            depuis = pas;
        }

        foreach (EvtEtat e in etats)
        {
            switch (e.Genre)
            {
                case 'r': // remise_en_jeu
                    Arreter(e.Pas);
                    enJeu = true;
                    depuis = e.Pas;
                    if (e.Equipe == 'A') q[rangSequences]++;
                    break;
                case 'b': // ballon_mort
                    Arreter(e.Pas);
                    enJeu = false;
                    break;
                case 'p': // possession
                    Arreter(e.Pas);
                    possede = e.Equipe;
                    if (e.Equipe == 'A' && (e.Issue == "interception" || e.Issue == "tacle" || e.Issue == "ballon_libre" || e.Issue == "gardien"))
                        q[rangSequences]++;
                    if (e.Equipe == 'A' && (e.Issue == "interception" || e.Issue == "tacle" || e.Issue == "ballon_libre"))
                    {
                        q[rangRecup]++;
                        // u = distance à la ligne de but de A = demi-longueur + sens de A × x.
                        if (enteteComplet) q[rangRecupHauteur] += demiLongueurCm + Sens(periodes, e.Pas, true) * e.X;
                    }
                    break;
            }
        }
        Arreter(dernierPas);
    }

    private static ResumeDeTrame Resumer(Entete entete, Trame t)
    {
        var r = new ResumeDeTrame { Pas = t.Pas, MinX = long.MaxValue, MaxX = long.MinValue, MinY = long.MaxValue, MaxY = long.MinValue };
        FacultatifsDEquipe a = entete.EquipeA.Facultatifs;
        if (a.Gardien == null || a.LigneDefensive == null || a.LigneDuMilieu == null) return r;
        foreach (JoueurDeTrame j in t.JoueursA)
        {
            if (a.Gardien != j.Numero)
            {
                if (j.Position.X < r.MinX) r.MinX = j.Position.X;
                if (j.Position.X > r.MaxX) r.MaxX = j.Position.X;
                if (j.Position.Y < r.MinY) r.MinY = j.Position.Y;
                if (j.Position.Y > r.MaxY) r.MaxY = j.Position.Y;
            }
            if (a.LigneDefensive.Contains(j.Numero)) r.SommeDefense += j.Position.X;
            if (a.LigneDuMilieu.Contains(j.Numero)) r.SommeMilieu += j.Position.X;
        }
        return r;
    }

    private static void MesurerLesTrames(long[] q, Entete entete, List<ResumeDeTrame> resumes, List<EvtEtat> etats, List<Passe> passes, List<Periode> periodes, long demiLongueurCm)
    {
        if (resumes.Count == 0) return;
        resumes.Sort((x, y) => x.Pas.CompareTo(y.Pas));
        int rangTrB = Catalogue.Rang(Catalogue.TramesPossessionB);
        int rangDernier = Catalogue.Rang(Catalogue.BlocDernierDefenseurCmA);
        int rangLongueur = Catalogue.Rang(Catalogue.BlocLongueurCmA);
        int rangLargeur = Catalogue.Rang(Catalogue.BlocLargeurCmA);
        int rangTrAtt = Catalogue.Rang(Catalogue.TramesAttaquePlaceeA);
        int rangLargAtt = Catalogue.Rang(Catalogue.BlocLargeurEnAttaqueCmA);

        // « etats » est déjà dans l'ordre des pas (voir MesurerLaPossession) : on avance dedans en même temps que sur les trames.
        int suivant = 0;
        char possede = '-';
        bool phaseAttaquePlaceeDeA = false;
        foreach (ResumeDeTrame r in resumes)
        {
            while (suivant < etats.Count && etats[suivant].Pas <= r.Pas)
            {
                EvtEtat e = etats[suivant++];
                if (e.Genre == 'p') possede = e.Equipe;
                else if (e.Genre == 'h') phaseAttaquePlaceeDeA = e.Equipe == 'A' && e.Issue == "attaque_placee";
            }
            if (r.MinX > r.MaxX) continue; // aucun joueur de champ dans cette trame
            int sensA = Sens(periodes, r.Pas, true);
            long largeur = r.MaxY - r.MinY;
            if (possede == 'B')
            {
                q[rangTrB]++;
                // u = 52,5 m + sens × x : le plus petit u est au plus petit x si le sens est +1, au plus grand x sinon.
                q[rangDernier] += demiLongueurCm + (sensA > 0 ? r.MinX : -r.MaxX);
                q[rangLongueur] += r.MaxX - r.MinX;
                q[rangLargeur] += largeur;
            }
            if (phaseAttaquePlaceeDeA)
            {
                q[rangTrAtt]++;
                q[rangLargAtt] += largeur;
            }
        }

        // Les passes de B reçues entre la ligne défensive et la ligne du milieu de A, lues à la trame du pas de réception.
        int rangEntre = Catalogue.Rang(Catalogue.PassesEntreLesLignesB);
        int nDef = entete.EquipeA.Facultatifs.LigneDefensive!.Count, nMil = entete.EquipeA.Facultatifs.LigneDuMilieu!.Count;
        if (nDef == 0 || nMil == 0) return;
        foreach (Passe p in passes)
        {
            if (p.Equipe != 'B' || !p.RemiseNon || !p.Reussie) continue;
            int i = resumes.BinarySearch(new ResumeDeTrame { Pas = p.PasFin }, Comparer<ResumeDeTrame>.Create((x, y) => x.Pas.CompareTo(y.Pas)));
            if (i < 0) continue; // pas de trame à ce pas : la passe n'est pas comptée
            ResumeDeTrame r = resumes[i];
            long s = Sens(periodes, p.PasFin, true);
            // Comparaisons de moyennes sans diviser : u arrivée > uD  ⇔  s × x > s × sommeD / nD, et ainsi de suite.
            long sx = s * p.Arrivee.X;
            bool apresDefense = sx * nDef > s * r.SommeDefense;
            bool avantMilieu = sx * nMil < s * r.SommeMilieu;
            bool lignesDansLOrdre = s * r.SommeDefense * nMil < s * r.SommeMilieu * nDef;
            if (apresDefense && avantMilieu && lignesDansLOrdre) q[rangEntre]++;
        }
    }

    /// <summary>La longueur du segment entre deux points, arrondie au centimètre.</summary>
    private static long Chemin(PointCm de, PointCm vers)
    {
        double dx = vers.X - de.X, dy = vers.Y - de.Y;
        return Maths.Arrondir(Maths.Racine(dx * dx + dy * dy));
    }

    /// <summary>Chaque joueur est retrouvé par son numéro : le journal ne promet pas l'ordre des joueurs dans une trame.</summary>
    private static long CheminDUneEquipe(IReadOnlyList<JoueurDeTrame> avant, IReadOnlyList<JoueurDeTrame> apres)
    {
        long total = 0;
        for (int i = 0; i < apres.Count; i++)
        {
            JoueurDeTrame j = apres[i];
            JoueurDeTrame? ancien = null;
            if (i < avant.Count && avant[i].Numero == j.Numero) ancien = avant[i];
            else
                foreach (JoueurDeTrame a in avant)
                    if (a.Numero == j.Numero) { ancien = a; break; }
            // Un joueur absent de la trame d'avant n'a pas de chemin à compter.
            if (ancien != null) total += Chemin(ancien.Position, j.Position);
        }
        return total;
    }
}

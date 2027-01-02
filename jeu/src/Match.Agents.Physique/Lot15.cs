using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// LOT 15, « coups de pied arrêtés et cartons » (R202 à R211 ; specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md),
/// la part de la Physique. Tout est éteint dans le jeu : aucune de ces règles ne se calcule, seuls des compteurs hors
/// journal tournent (ceux marqués * dans la spécification), et les empreintes sont celles d'avant.
/// - R202, le penalty : une faute dans la surface du fautif donne la remise « penalty » au point (d = 11 ; v = 0) ; elle
///   n'est jouée que quand chacun est dehors (R202, 3) ; le gardien choisit un côté avant la frappe (un tirage).
/// - R203, le corner : ballon sorti derrière la ligne de but après un joueur de l'équipe qui défend ce but.
/// - R204, l'arrêt au bout des bras repousse le ballon. Sans tirage.
/// - R206 (R178), la tête au but. R207, le vol avec gravité du coup franc direct (dans TirEtGardien, par le modèle du tir).
/// - Le plan de remise (R205, R208, R209) : la Décision le calcule, la boucle l'écrit ; ici, la place d'un joueur du plan
///   n'est pas repoussée, la remise attend ses joueurs (ou « remise.attente_max »), et le plan s'efface au premier
///   contact qui suit la frappe, à un nouveau ballon mort, à la fin de la période.
/// - R210, le carton suit la nature de la faute, sans tirage ; R211, l'exclu sort entre deux pas.
/// LECTURES À VALIDER PAR RAPHAËL (la spécification ne tranche pas) :
/// - R204 : un gardien posé SUR sa ligne (penalty) qui repousse vers l'arrière : la règle 5 fait viser le point à
///   3,66 + 0,5 m du centre sur la ligne ; le ballon longe alors la ligne au lieu de sortir ;
/// - R209 : la remise attend les cinq attaquants à 1 m ou moins de leur place (qui suit la ligne adverse), ou « remise.attente_max » ;
/// - R206 : la tête au but n'écrit pas de ligne « tete », seulement sa ligne « tir » (champ « partie » = « tete ») ;
/// - le champ « remise » de la ligne « tir » est écrit aussi pour un coup franc direct (« coup_franc »), pas seulement pour un penalty.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 15, tels que le moteur les règle. Tous éteints dans le jeu.</summary>
    public InterrupteursDuLot15 Lot15 { get; init; } = InterrupteursDuLot15.Eteints;

    /// <summary>Les interrupteurs du lot 16 (R212 à R217), tels que le moteur les règle. Tous éteints dans le jeu.</summary>
    public InterrupteursDuLot16 Lot16 { get; init; } = InterrupteursDuLot16.Eteints;

    /// <summary>Les interrupteurs du lot 17 (R218), tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot17 Lot17 { get; init; } = InterrupteursDuLot17.Eteints;

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Décision, si le moteur le donne). Ils ne changent rien au match.</summary>
    public CompteursDuLot15 CompteursDuLot15 { get; init; } = new();

    private ReglagesDuLot15 ReglagesDuLot15 => _modele.ReglagesDuLot15;

    /// <summary>Compteur (c), hors journal : la nature du dernier contact avec le ballon (un des rangs « Contact… » de <see cref="CompteursDuLot15"/>).</summary>
    private int _contactDuDernierToucheur = CompteursDuLot15.ContactAutre;

    /// <summary>Les distances des Lois du jeu que le lot emploie : des constantes, pas des réglages (spécification, section 4).</summary>
    public const double DistanceDuPenalty = LoisDuJeu.DistanceDuPenalty, MargeDuPoteauAuRepousse = 0.5, DistanceDeLOccasionNette = 35.0, DernierTiers = 35.0;

    /// <summary>R209 (lecture à valider) : un attaquant dont la place suit la ligne adverse est « en place » à cette distance ou moins de sa cible du pas.</summary>
    public const double ToleranceDePlaceMobile = 1.0;

    public const string GenreCarton = "carton", CartonJaune = "jaune", CartonDeuxiemeJaune = "deuxieme_jaune", CartonRouge = "rouge", IssueRepousse = "repousse", PartieTete = "tete";

    private static long AttributDe(JoueurSurLeTerrain j, string nom)
    {
        Valeur? v = j.Ecarts.Chercher(nom) ?? j.Qualites.Chercher(nom);
        return v?.EnEntier() ?? throw new InvalidOperationException($"Le joueur {j.Numero} de l'équipe {j.Equipe} n'a pas d'attribut « {nom} ».");
    }

    /// <summary>
    /// « Le meilleur tireur » (R202, R203, R207) : le joueur de champ présent de cette équipe qui a le plus grand attribut
    /// nommé ; à égalité le plus proche du lieu ; puis le plus petit numéro (les joueurs sont rangés par numéros
    /// croissants). Choisi au pas du ballon mort. Rien si l'équipe n'a aucun joueur de champ.
    /// </summary>
    private static JoueurSurLeTerrain? MeilleurTireur(EtatDuMatch etat, string equipe, string attribut, double lieuX, double lieuY)
    {
        JoueurSurLeTerrain? meilleur = null;
        long valeur = long.MinValue;
        double distance = double.PositiveInfinity;
        foreach (JoueurSurLeTerrain j in etat.Joueurs)
        {
            if (j.Equipe != equipe || j.EstGardien || etat.ExclusASortir.Contains(j)) continue;
            long a = AttributDe(j, attribut);
            double d = Distance(j.X, j.Y, lieuX, lieuY);
            if (a > valeur || (a == valeur && d < distance)) { meilleur = j; valeur = a; distance = d; }
        }
        return meilleur;
    }

    private bool DansLaSurfaceDe(EtatDuMatch etat, string equipeQuiDefend, double x, double y) =>
        U(etat, equipeQuiDefend, x) <= ProfondeurDeLaSurface && Maths.Absolu(y) <= DemiLargeurDeLaSurface;

    // ------------------------------------------------------------------ R203 : corner ou six mètres

    /// <summary>
    /// R63, R203 : la remise qui suit une sortie derrière la ligne de but de « defend », hors du cadre. Règle éteinte : six
    /// mètres, toujours. Allumée : corner pour l'autre équipe si le dernier toucheur est de l'équipe qui défend ce but,
    /// gardien compris ; lieu (d = 0 ; v = ± la demi-largeur), du côté de la sortie (v positif si v = 0) ; tireur : le
    /// meilleur à la « passe ». Compteur (c), règle allumée ou non : qui a touché le ballon en dernier, et comment.
    /// </summary>
    private (string Sorte, string Equipe, double X, double Y, JoueurSurLeTerrain? Tireur) RemiseApresLaSortieDeBut(EtatDuMatch etat, string defend, double y)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        JoueurSurLeTerrain? t = _dernierToucheur;
        int qui = t == null ? CompteursDuLot15.ToucheurAucun : t.Equipe != defend ? CompteursDuLot15.ToucheurAttaquant
            : t.EstGardien ? CompteursDuLot15.ToucheurGardien : CompteursDuLot15.ToucheurDefenseur;
        c.SortiesDeButPar[qui]++;
        if (qui == CompteursDuLot15.ToucheurDefenseur) c.SortiesDuDefenseurPar[_contactDuDernierToucheur]++;
        if (!Lot15.Corner || qui is CompteursDuLot15.ToucheurAucun or CompteursDuLot15.ToucheurAttaquant)
            return (SortesDeRemise.SixMetres, defend, -SensDe(defend) * (etat.Longueur / 2.0 - PointDuSixMetres), 0.0, null);
        string attaque = Autre(defend);
        int sens = SensDe(attaque);
        // v = −sens × y dans le repère de l'équipe qui attaque ; σ = +1 si v ≥ 0.
        double sigma = -sens * y >= 0.0 ? 1.0 : -1.0;
        double lieuX = sens * etat.Longueur / 2.0, lieuY = -sens * sigma * etat.Largeur / 2.0;
        c.CornersAccordes++;
        c.CornersParEquipe[CompteursDuLot15.Rang(attaque)]++;
        return (SortesDeRemise.Corner, attaque, lieuX, lieuY, MeilleurTireur(etat, attaque, "passe", lieuX, lieuY));
    }

    // ------------------------------------------------------------------ le plan de remise, vu de la Physique

    /// <summary>Vrai si le plan de la remise attendue nomme ce joueur (ou si c'est un penalty : chacun a sa place, R202, 2) : sa cible n'est pas repoussée par CibleDeRemise.</summary>
    private bool EstPlaceParLePlan(EtatDuMatch etat, JoueurSurLeTerrain j) =>
        etat.PlanDeRemise is { } plan && _attente != null && plan.Pas == _attente.Pas && (plan.Sorte == SortesDeRemise.Penalty || plan.De(j) != null);

    /// <summary>
    /// R202, 3 et « Quand » de R205, R208 : les conditions de la remise en plus de R67.
    /// - Penalty : chaque joueur qui décide, hors tireur et gardien adverse, est hors de la surface (lignes comprises dans
    ///   la surface), à 9,15 m ou plus du ballon et derrière lui ; le gardien adverse est sur sa ligne.
    /// - Remise à plan (corner, coup franc) : chaque joueur du plan est à sa place (marqueurs exceptés, leur cible bouge),
    ///   ou « remise.attente_max » pas se sont écoulés depuis le ballon mort.
    /// Sans plan ni penalty : rien de plus (les règles sont éteintes).
    /// </summary>
    private bool RemisePermiseParLeLot15(EtatDuMatch etat, JoueurSurLeTerrain tireur, IReadOnlyList<Intention> intentions)
    {
        RemiseAttendue attente = _attente!;
        bool permise = true;
        PlanDeRemise? plan = etat.PlanDeRemise is { } p && p.Pas == attente.Pas ? p : null;
        if (attente.Sorte == SortesDeRemise.Penalty)
        {
            string attaque = attente.Equipe!;
            for (int i = 0; i < etat.Joueurs.Count && permise; i++)
            {
                JoueurSurLeTerrain j = etat.Joueurs[i];
                if (!Decide(intentions[i]) || ReferenceEquals(j, tireur)) continue;
                double d = etat.Longueur - U(etat, attaque, j.X);
                if (j.EstGardien && j.Equipe != attaque) { if (d > MargeDeLEngagement) permise = false; continue; }
                if ((d <= ProfondeurDeLaSurface && Maths.Absolu(j.Y) <= DemiLargeurDeLaSurface)
                    || Distance(j.X, j.Y, attente.X, attente.Y) < LoisDuJeu.DistanceATenir - MargeDeLEngagement
                    || d < DistanceDuPenalty - MargeDeLEngagement)
                    permise = false;
            }
            // Garde-fou, hors de la lettre de la spécification (qui ne donne pas de limite au penalty) : deux joueurs envoyés au
            // même point de l'arc des 9,15 m (un marqueur et son homme) se gênent sans fin, et le match ne finit pas (lot
            // « differencie », graines 1 et 6, 2026-12-23). Après « remise.attente_max » pas, le penalty est tiré quand même ;
            // le compteur le dit (signalé, À VALIDER PAR RAPHAËL).
            if (!permise && etat.Pas - attente.Pas >= ReglagesDuLot15.AttenteMax)
            {
                permise = true;
                CompteursDuLot15.PenaltysPartisALAttente++;
            }
        }
        else if (plan != null && etat.Pas - attente.Pas < ReglagesDuLot15.AttenteMax)
        {
            for (int i = 0; i < etat.Joueurs.Count && permise; i++)
            {
                JoueurSurLeTerrain j = etat.Joueurs[i];
                if (plan.De(j) is not { } place) continue;
                if (place.Role == PlanDeRemise.RoleMarquage)
                {
                    // Lot 64 (R299, éteinte dans le jeu) : au coup franc, le marqueur est à sa cible (un joueur qui ne décide pas a pour cible sa propre place : il ne bloque rien) (à la tolérance de R209 près) avant la frappe (LeLot64.cs). Éteinte, ou corner : il ne compte pas, comme avant.
                    if (LeMarqueurRetientLaFrappe(Lot64.LeCoupFrancAttendSesMarqueurs, attente.Sorte, Distance(j.X, j.Y, intentions[i].Deplacement.CibleX, intentions[i].Deplacement.CibleY))) permise = false;
                    continue;
                }
                if (place.Role == PlanDeRemise.RoleAppel && Decide(intentions[i]))
                    permise = Distance(j.X, j.Y, intentions[i].Deplacement.CibleX, intentions[i].Deplacement.CibleY) <= ToleranceDePlaceMobile;
                else
                    permise = Maths.Absolu(j.X - place.X) <= MargeDeLEngagement && Maths.Absolu(j.Y - place.Y) <= MargeDeLEngagement;
            }
        }
        else if (plan != null && attente.Sorte == SortesDeRemise.Corner) CompteursDuLot15.CornersPartisALAttente++;
        if (!permise) return false;

        // Compteurs (c), (g), (i), hors journal, au pas où la remise est jouée.
        CompteursDuLot15 c = CompteursDuLot15;
        if (attente.Sorte == SortesDeRemise.Corner) c.CornersJoues++;
        if (plan != null && plan.Places.Count(x => x.Role == PlanDeRemise.RoleMur) is int taille and > 0)
        {
            c.Murs++;
            c.SommeDesTaillesDesMurs += taille;
        }
        if (attente.Sorte is SortesDeRemise.Corner or SortesDeRemise.Penalty)
        {
            c.RemisesRegardees++;
            for (int i = 0; i < etat.Joueurs.Count; i++)
                for (int k = i + 1; k < etat.Joueurs.Count; k++)
                {
                    JoueurSurLeTerrain a = etat.Joueurs[i], b = etat.Joueurs[k];
                    if (plan?.De(a)?.Role == PlanDeRemise.RoleMur || plan?.De(b)?.Role == PlanDeRemise.RoleMur) continue;
                    if (Distance(a.X, a.Y, b.X, b.Y) < CompteursDuLot15.LUnSurLAutre) c.PairesLUnSurLAutre++;
                }
        }
        return true;
    }

    /// <summary>
    /// Au pas où le tireur d'une remise la frappe (passe, centre ou tir) : le plan retient ce pas (les attaquants courent,
    /// le mur tient jusqu'au premier contact) ; compteurs (e) et (g), hors journal.
    /// </summary>
    private void NoterLaFrappeDeLaRemise(EtatDuMatch etat, JoueurSurLeTerrain porteur, string genre)
    {
        if (_remiseAJouer == null || !ReferenceEquals(_remiseAJouer.Tireur, porteur)) return;
        if (etat.PlanDeRemise is { PasDeLaFrappe: null } plan) etat.PlanDeRemise = plan with { PasDeLaFrappe = etat.Pas };
        CompteursDuLot15 c = CompteursDuLot15;
        if (_remiseAJouer.Sorte == SortesDeRemise.Corner)
        {
            _corner = new SuiviDeCorner(etat.Pas, porteur.Equipe);
            if (genre != "centre") c.CornersEnPasse++;
        }
        else if (_remiseAJouer.Sorte == SortesDeRemise.CoupFranc)
        {
            double butX = SensDe(porteur.Equipe) * etat.Longueur / 2.0;
            if (_remiseAJouer.DeFaute && Distance(porteur.X, porteur.Y, butX, 0.0) <= _modele.DistanceMaxDuTir)
            {
                c.CoupsFrancsProches++;
                if (genre == "tir") c.CoupsFrancsTires++;
                else if (genre == "centre") c.CoupsFrancsCentres++;
                else c.CoupsFrancsPasses++;
            }
            else if (genre == "centre") c.CoupsFrancsLointainsCentres++;
        }
    }

    // ------------------------------------------------------------------ R202, R207, R210 : la faute

    /// <summary>R202 : le point de penalty de l'équipe qui le tire : (d = 11 ; v = 0), dans le repère du terrain.</summary>
    private (double X, double Y) PointDePenalty(EtatDuMatch etat, string equipeQuiTire) =>
        (SensDe(equipeQuiTire) * (etat.Longueur / 2.0 - DistanceDuPenalty), 0.0);

    /// <summary>
    /// R65, R207, 1 : le tireur du coup franc d'une faute. Règle éteinte : la victime. R207 allumée (sans effet sans R133),
    /// lieu à « tir.distance_max » ou moins du centre du but : le meilleur, attribut « tir ». Plus loin : la victime.
    /// </summary>
    private JoueurSurLeTerrain TireurDuCoupFranc(EtatDuMatch etat, JoueurSurLeTerrain victime, double lieuX, double lieuY)
    {
        if (!Lot15.CoupFrancDirect || !_tirEtGardien.ChanceDuTirUnique) return victime;
        double butX = SensDe(victime.Equipe) * etat.Longueur / 2.0;
        if (!(Distance(lieuX, lieuY, butX, 0.0) <= _modele.DistanceMaxDuTir)) return victime;
        return MeilleurTireur(etat, victime.Equipe, "tir", lieuX, lieuY) ?? victime;
    }

    /// <summary>
    /// Après la ligne « faute » (spécification, 3.6). Compteurs (a) et (b), règles allumées ou non. R210 (allumée) : le
    /// carton, sans aucun tirage, par le premier cas rempli ; ligne « carton », issue « jaune », « deuxieme_jaune » ou
    /// « rouge », champ « motif » ; R211 (allumée, avec R210) : l'exclu est noté pour sortir à la fin du pas.
    /// Rend vrai si la faute donne un penalty (R202 allumée, sans effet sans R135 : lieu dans la surface du fautif, lignes comprises).
    /// B : les joueurs de champ de l'équipe fautive, hors fautif, plus près de leur but que la victime, au pas de la faute.
    /// R226, 3 (lot 24, éteinte dans le jeu) : « enRetard », la faute d'un tacle lancé quand le ballon partait : elle n'entre
    /// jamais dans le cas 1 (le porteur avait joué : aucune occasion nette n'est détruite) ; « imprudent », ce tacle a été
    /// lancé en pleine course : s'il ne remplit aucun cas, il reçoit quand même un jaune, motif « tacle_en_retard ».
    /// </summary>
    private bool JugerLaFaute(EtatDuMatch etat, JoueurSurLeTerrain victime, JoueurSurLeTerrain fautif, double x, double y, bool aerienne, bool deDos, List<Evenement> evenements,
        bool enRetard = false, bool imprudent = false)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        c.Fautes++;
        bool dansSaSurface = DansLaSurfaceDe(etat, fautif.Equipe, x, y);
        if (dansSaSurface) c.FautesDansLaSurface++;
        bool penalty = dansSaSurface && Lot15.Penalty && _tirEtGardien.ArretDuGardien;
        if (penalty) c.PenaltysAccordes++;

        int b = 0;
        double uDeLaVictime = U(etat, fautif.Equipe, victime.X);
        foreach (JoueurSurLeTerrain j in etat.Joueurs)
            if (j.Equipe == fautif.Equipe && !j.EstGardien && !ReferenceEquals(j, fautif) && U(etat, fautif.Equipe, j.X) < uDeLaVictime) b++;
        double butX = -SensDe(fautif.Equipe) * etat.Longueur / 2.0;
        // R210, 1 : une faute aérienne (R173) n'entre que dans le cas 4 : personne n'a le ballon.
        int cas = aerienne ? CompteursDuLot15.CasReste
            : !enRetard && Distance(x, y, butX, 0.0) <= DistanceDeLOccasionNette && b == 0 ? CompteursDuLot15.CasOccasionNette
            : deDos ? CompteursDuLot15.CasDeDos
            : U(etat, fautif.Equipe, x) <= DernierTiers && b <= 2 ? CompteursDuLot15.CasAttaquePrometteuse
            : CompteursDuLot15.CasReste;
        c.FautesParCas[cas]++;
        if (cas == CompteursDuLot15.CasOccasionNette && dansSaSurface) c.OccasionsNettesDansLaSurface++;
        // R226, 3 : le tacle en retard imprudent qui ne remplit aucun cas est averti quand même.
        bool averti = imprudent && cas == CompteursDuLot15.CasReste;
        if (!Lot15.Cartons || (cas == CompteursDuLot15.CasReste && !averti)) return penalty;

        // R210 : rouge pour l'occasion nette détruite, jaune si la faute donne un penalty ; jaune pour les deux autres cas.
        string issue = cas == CompteursDuLot15.CasOccasionNette && !penalty ? CartonRouge : CartonJaune;
        if (issue == CartonJaune && etat.Cartons.Any(k => ReferenceEquals(k.Joueur, fautif) && k.Issue == CartonJaune)) issue = CartonDeuxiemeJaune;
        string motif = averti ? MotifTacleEnRetard : CompteursDuLot15.NomsDesCas[cas];
        int rang = CompteursDuLot15.Rang(fautif.Equipe);
        if (issue == CartonJaune) { c.Jaunes++; c.JaunesParEquipe[rang]++; }
        else if (issue == CartonDeuxiemeJaune) { c.DeuxiemesJaunes++; c.JaunesParEquipe[rang]++; c.RougesParEquipe[rang]++; }
        else { c.RougesDirects++; c.RougesParEquipe[rang]++; }
        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = GenreCarton,
            Joueur = fautif.Numero,
            Equipe = fautif.Equipe,
            Position = Geometrie.EnCentimetres(x, y),
            Issue = issue,
            ChampsPropres = new[] { new Champ("motif", Valeur.De(motif)) },
        });
        etat.Cartons.Add(new CartonRecu(fautif, etat.Pas, issue, motif));
        // R211 : l'exclu sort à la fin du pas, après toutes les lignes ; il ne peut plus être exclu deux fois.
        if (issue != CartonJaune && Lot15.ExclusionJoue && !etat.ExclusASortir.Contains(fautif)) etat.ExclusASortir.Add(fautif);
        return penalty;
    }

    // ------------------------------------------------------------------ R202, R207 : le tir d'une remise

    /// <summary>
    /// Ce tir est-il la frappe d'un penalty (R202 allumée, avec R135) ou d'un coup franc direct né d'une faute (R207
    /// allumée, avec R133) ? Rend la sorte, ou rien : un tir du jeu, tel qu'avant. Règles éteintes : toujours rien.
    /// </summary>
    private string? RemiseDuTir(JoueurSurLeTerrain porteur)
    {
        if (_remiseAJouer == null || !ReferenceEquals(_remiseAJouer.Tireur, porteur)) return null;
        if (_remiseAJouer.Sorte == SortesDeRemise.Penalty && Lot15.Penalty && _tirEtGardien.ArretDuGardien) return SortesDeRemise.Penalty;
        if (_remiseAJouer.Sorte == SortesDeRemise.CoupFranc && _remiseAJouer.DeFaute && Lot15.CoupFrancDirect && _tirEtGardien.ChanceDuTirUnique) return SortesDeRemise.CoupFranc;
        return null;
    }

    /// <summary>
    /// Compteurs (a), (g) et (i), hors journal, au pas de la frappe d'un penalty ou d'un coup franc direct. Rend, pour un
    /// coup franc avec mur, 0 si le modèle le dit contré par le mur, 1 s'il passe par-dessus, 2 à côté ; −1 sinon.
    /// </summary>
    private int CompterLeTirDeRemise(EtatDuMatch etat, PhotoDeLInstant photo, JoueurVu tireur, string? remise, int sens, double xDuBut, double viseY, double distanceAuBut,
        in TrajectoireDeTir trajectoire)
    {
        if (remise == null) return -1;
        CompteursDuLot15 c = CompteursDuLot15;
        if (remise == SortesDeRemise.Penalty)
        {
            c.PenaltysTires++;
            double v = -sens * viseY, tiers = DemiLargeurDuBut / 3.0;
            c.PenaltysParColonne[v < -tiers ? 0 : v > tiers ? 2 : 1]++;
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe == tireur.Equipe && j.Numero == tireur.Numero) continue;
                if (j.EstGardien && j.Equipe != tireur.Equipe) continue;
                if (sens * (xDuBut - j.X) <= ProfondeurDeLaSurface && Maths.Absolu(j.Y) <= DemiLargeurDeLaSurface) { c.PenaltysAvecUnJoueurDansLaSurface++; break; }
            }
            return -1;
        }
        c.TirsDeCoupFrancParBande[CompteursDuLot15.BandeDeCoupFranc(distanceAuBut)]++;
        var mur = new List<(double, double)>();
        if (etat.PlanDeRemise is { } plan)
            foreach (PlaceDeRemise p in plan.Places)
                if (p.Role == PlanDeRemise.RoleMur) mur.Add((p.Joueur.X, p.Joueur.Y));
        if (mur.Count == 0) return -1;
        if (_modele.ContreSurLaCourbe(mur, tireur.X, tireur.Y, xDuBut, trajectoire, out _)) return 0;
        if (_modele.PasseAuDessus(mur, tireur.X, tireur.Y, xDuBut, trajectoire)) { c.TirsDeCoupFrancParDessus++; return 1; }
        c.TirsDeCoupFrancACote++;
        return 2;
    }

    private void CompterLeTirArrivePourLeLot15(Tir t, bool cadre)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        if (t.Remise == SortesDeRemise.Penalty && !cadre) c.PenaltysACote++;
        if (t.Remise == SortesDeRemise.CoupFranc && cadre) c.TirsDeCoupFrancCadres++;
        if (t.Partie == PartieTete && cadre) c.TetesCadrees++;
    }

    private void CompterLeButPourLeLot15(Tir t)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        if (t.Remise == SortesDeRemise.Penalty) c.PenaltysMarques++;
        if (t.Remise == SortesDeRemise.CoupFranc) c.ButsDeCoupFrancParBande[CompteursDuLot15.BandeDeCoupFranc(t.DistanceAuBut)]++;
        if (t.Partie == PartieTete) c.ButsDeLaTete++;
    }

    private void CompterLeCoteDuPenalty(ModeleDuTir.ArretDePenalty p)
    {
        if (p.Cote == ModeleDuTir.CoteBon) CompteursDuLot15.PenaltysBonCote++;
        else if (p.Cote == ModeleDuTir.CoteMauvais) CompteursDuLot15.PenaltysMauvaisCote++;
        else CompteursDuLot15.PenaltysAuCentre++;
    }

    // ------------------------------------------------------------------ R204 : l'arrêt au bout des bras repousse

    /// <summary>
    /// R204, pour tout arrêt (sans effet sans R135). Compteur (d), règle allumée ou non : Δ ≤ r0 (dans les bras) ou au-delà.
    /// Règle allumée et Δ &gt; r0 : repoussé. e = (Δ − r0) / (C − r0), C la portée qui a décidé l'arrêt ; le ballon part du
    /// point de contact (dans le plan du gardien), à « arret.part_vitesse » × la vitesse du tir, vitesse verticale nulle,
    /// vers l'extérieur du but, du côté signe(v_b − v_G) : 1 en largeur pour (2e − 1) en profondeur vers la ligne de but.
    /// Jamais de but par le gardien : si cette droite coupe la ligne de but à moins de 3,66 + 0,5 m du centre, on vise ce
    /// point-là. Ligne « arret », issue « repousse » ; le gardien devient le dernier toucheur ; aucun tirage.
    /// Rend vrai si le ballon est repoussé (le gardien ne le tient pas).
    /// R224 (lot 23, éteinte dans le jeu ; LesSortiesDeLaDefense.cs) : un arrêt au-delà des bras est capté quand même si e
    /// ne dépasse pas la part captée, qui baisse avec la vitesse du tir ; et la profondeur du ballon repoussé est e, pas 2e − 1.
    /// </summary>
    private bool RepousserSIlLeFaut(EtatDuMatch etat, Frappe f, Tir t, JoueurSurLeTerrain gardien, ModeleDuTir.ArretDePenalty? penalty, List<Evenement> evenements)
    {
        CompteursDuLot15 c = CompteursDuLot15;
        if (t.Remise == SortesDeRemise.Penalty) c.PenaltysArretes++;
        int sens = SensDe(f.Passeur.Equipe);
        double delta, r0, portee, ecartY;
        if (penalty is { } p) (delta, r0, portee, ecartY) = (p.Delta, p.R0, p.Portee, p.EcartY);
        else if (_modele.ArretDetaille(t.GardienVu, f.X0, f.Y0, t.XDuBut, sens, t.Trajectoire, t.BonneLecture) is { } a) (delta, r0, portee, ecartY) = (a.Delta, a.R0, a.Portee, a.EcartY);
        else return false;
        if (delta <= r0)
        {
            c.ArretsDansLesBras++;
            return false;
        }
        c.ArretsAuBoutDesBras++;
        double e = portee > r0 ? Maths.Borner((delta - r0) / (portee - r0), 0.0, 1.0) : 1.0;
        c.SommeDesE += Maths.Arrondir(e * 1000.0);
        if (!Lot15.ArretRepousse) return false;
        // R224, 2 (lot 23, éteinte dans le jeu) : un tir lent, touché près du corps, reste dans ses mains.
        if (CapteAuDelaDesBras(e, t.Vitesse)) return false;

        GardienAuTir g = t.GardienVu!;
        double temps = (g.PlanX - f.X0) / t.Vx;
        double cx = g.PlanX, cy = f.Y0 + t.Vy * temps, ch = ModeleDuTir.HauteurDuVol(t.Trajectoire, temps);
        // Le côté, dans le repère du terrain ; ballon exactement au-dessus de lui : vers les v positifs du tireur (miroir des équipes exact).
        double cote = ecartY > 0.0 ? 1.0 : ecartY < 0.0 ? -1.0 : -sens;
        // R224, 3 (lot 23, éteinte dans le jeu) : le gardien pousse le ballon sur le côté, jamais vers le terrain devant lui.
        double profondeur = ProfondeurDuRepousse(e);
        double dirX = sens * profondeur, dirY = cote;
        if (Lot51.ArretDevieParLaMain)
        {
            // R272 (lot 51, éteinte dans le jeu) : la main renvoie le tir comme une paroi inclinée de e × « arret.angle_main_max » degrés (LeLot51.cs) ; une direction qui irait vers la ligne
            // de but dans le cadre est visée au point du poteau, comme R204, 5.
            (dirX, dirY) = DirectionDeLArretDevie(t.Vx, t.Vy, cote, InclinaisonDeLaMain(e));
            double versLaLigne = sens * dirX;
            if (versLaLigne > 0.0)
            {
                double jusquALigne = sens * (t.XDuBut - cx);
                double limitePoteau = DemiLargeurDuBut + MargeDuPoteauAuRepousse;
                if (Maths.Absolu(cy + dirY * jusquALigne / versLaLigne) < limitePoteau)
                {
                    dirX = t.XDuBut - cx;
                    dirY = cote * limitePoteau - cy;
                }
            }
        }
        else if (profondeur > 0.0)
        {
            // R204, 5 : là où cette droite coupe la ligne de but ; trop près du cadre, on vise le point à 3,66 + 0,5 m du centre.
            double jusquALaLigne = sens * (t.XDuBut - cx);
            double limite = DemiLargeurDuBut + MargeDuPoteauAuRepousse;
            if (Maths.Absolu(cy + cote * jusquALaLigne / profondeur) < limite)
            {
                dirX = t.XDuBut - cx;
                dirY = cote * limite - cy;
            }
        }
        double norme = Maths.Racine(dirX * dirX + dirY * dirY);
        if (!(norme > 0.0)) { dirX = 0.0; dirY = cote; norme = 1.0; }
        double vitesse = ReglagesDuLot15.ArretPartVitesse * t.Vitesse;
        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Libre;
        b.Porteur = null;
        b.X = cx;
        b.Y = cy;
        b.Hauteur = ch;
        b.Vx = vitesse * dirX / norme;
        b.Vy = vitesse * dirY / norme;
        b.Vz = 0.0;
        b.Retombees = 0;
        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = "arret",
            Joueur = gardien.Numero,
            Equipe = gardien.Equipe,
            Position = Geometrie.EnCentimetres(gardien.X, gardien.Y),
            Issue = IssueRepousse,
        });
        _dernierToucheur = gardien;
        _contactDuDernierToucheur = CompteursDuLot15.ContactAutre;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        c.Repousses++;
        _repousse = new SuiviDeRepousse(etat.Pas, f.Passeur.Equipe);
        return true;
    }

    // ------------------------------------------------------------------ R206 (R178) : la tête au but

    /// <summary>
    /// R206 (R178 du lot « jeu ouvert » ; sans effet sans R133), pour une tête jouée hors de la zone de dégagement.
    /// c_tête : la meilleure chance d'une tête au but depuis le point du contact (largeurs et hauteurs de R134, vitesse
    /// « tete_but.vitesse », départ à la hauteur du contact, dispersion × « tete_but.facteur_dispersion », E lu sur
    /// « timing »). c_remise : la chance de tir du partenaire que la remise de R86 viserait (0 s'il n'y en a pas). La tête
    /// va au but si c_tête &gt; c_remise : « z » est son z1, un tirage de plus son z2 ; la frappe en cours est close comme
    /// par toute tête ; le ballon devient un tir (ligne « tir », champ « partie » = « tete »), qui part au pas suivant.
    /// Rend vrai si la tête est partie au but.
    /// </summary>
    private bool TirerDeLaTeteSIlLeFaut(EtatDuMatch etat, PhotoDeLInstant photo, int rang, double cx, double cy, double h, double z1, bool duel, Frappe? frappe,
        Hasard physique, List<Evenement> evenements)
    {
        if (!JeuOuvert.TeteAuBut || !_tirEtGardien.ChanceDuTirUnique) return false;
        CompteursDuLot15 c = CompteursDuLot15;
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        JoueurVu vu = photo.Joueurs[rang];
        c.TetesJugees++;
        ModeleDuTir.FrappeCourbe tete = _modele.MeilleureTete(photo, vu, cx, cy, h, _modele.FacteurDErreur(photo, vu, "timing"));
        if (!(tete.Chance > ChanceDuPartenaireDeLaRemise(etat, photo, j))) return false;
        double z2 = physique.NormalePlafonnee();
        int sens = SensDe(j.Equipe);
        double xDuBut = sens * etat.Longueur / 2.0;
        if (ModeleDuTir.TrajectoireCourbe(cx, cy, h, xDuBut, sens, tete.ViseY, tete.ViseH, tete.Vitesse, tete.Dispersion, z1, z2, 0.0) is not TrajectoireDeTir trajectoire) return false;

        if (frappe != null)
        {
            evenements.Add(LigneDeLaFrappe(etat, frappe, frappe.Passeur.Equipe == j.Equipe ? "recue" : "contree", cx, cy, j));
            _frappe = null;
        }
        JoueurSurLeTerrain? gardien = null;
        double gardienY = 0.0;
        for (int i = 0; i < photo.Joueurs.Count && gardien == null; i++)
            if (photo.Joueurs[i].EstGardien && photo.Joueurs[i].Equipe != j.Equipe)
            {
                gardien = etat.Joueurs[i];
                gardienY = photo.Joueurs[i].Y;
            }
        GardienAuTir? gardienVu = _modele.GardienAdverse(photo, j.Equipe);
        double distanceAuBut = Distance(cx, cy, xDuBut, 0.0);
        CompteursDuTirEtDuGardien.NoterLaFrappe(_modele, vu, sens, xDuBut, tete.ViseY, tete.ViseH, tete.Vitesse, tete.Dispersion.Surface, null, gardienVu);
        int rangDesCorps = CompterLaFrappePourLeLot14(photo, vu, xDuBut, distanceAuBut);

        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Libre;
        b.Porteur = null;
        b.X = cx;
        b.Y = cy;
        b.Hauteur = h;
        b.Vx = trajectoire.Vx;
        b.Vy = trajectoire.Vy;
        b.Vz = trajectoire.Vz;
        b.Retombees = 0;
        (double, double)? franchit = trajectoire.Coupe ? (trajectoire.FranchitY, trajectoire.FranchitH) : null;
        string origine = frappe?.Remise ?? "non";
        _frappe = new Frappe("tir", j, etat.Pas, cx, cy, null, xDuBut, tete.ViseY, "tir", "non",
            Array.Empty<(JoueurSurLeTerrain, double, double)>(),
            new Tir(tete.ViseY, tete.ViseH, franchit, trajectoire.Vx, trajectoire.Vy, trajectoire.Vz, trajectoire.Duree, xDuBut, gardien, gardienY, null)
            {
                Trajectoire = trajectoire, GardienVu = gardienVu, Vitesse = tete.Vitesse, Surface = tete.Dispersion.Surface, PEstime = tete.Chance,
                DistanceAuBut = distanceAuBut, RangDesCorps = rangDesCorps, Partie = PartieTete, Retard = 1,
            });
        _dernierToucheur = j;
        _contactDuDernierToucheur = CompteursDuLot15.ContactTete;
        _pasDuDernierContact = etat.Pas;
        _pasDeLaTrajectoire = etat.Pas;
        etat.BallonDispute = null;

        // Compteurs (f) du lot, et (a) du chantier 5 : une tête jouée, avec ou sans duel, et sa hauteur.
        c.TetesAuBut++;
        c.SommeDesDistancesDesTetes += Maths.Arrondir(distanceAuBut * 100.0);
        c.TetesAuButParOrigine[origine == SortesDeRemise.Corner ? CompteursDuLot15.OrigineCorner
            : origine == SortesDeRemise.CoupFranc ? CompteursDuLot15.OrigineCoupFranc : CompteursDuLot15.OrigineJeu]++;
        if (duel) CompteursDesContactsEtDuels.TetesAvecDuel++;
        else CompteursDesContactsEtDuels.TetesSansDuel++;
        CompteursDesContactsEtDuels.SommeDesHauteurs += h;
        return true;
    }

    /// <summary>R178, 2 : la chance de tir (R133, sa meilleure visée) du partenaire que la remise de R86 viserait : le partenaire de champ le plus proche du joueur, à moins de « duel_aerien.portee_tete » ; 0 s'il n'y en a pas.</summary>
    private double ChanceDuPartenaireDeLaRemise(EtatDuMatch etat, PhotoDeLInstant photo, JoueurSurLeTerrain j)
    {
        int partenaire = -1;
        double plusPres = double.PositiveInfinity;
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            JoueurSurLeTerrain p = etat.Joueurs[i];
            if (ReferenceEquals(p, j) || p.Equipe != j.Equipe || p.EstGardien) continue;
            double d = Distance(j.X, j.Y, p.X, p.Y);
            if (d < _porteeTete && d < plusPres) { plusPres = d; partenaire = i; }
        }
        if (partenaire < 0) return 0.0;
        JoueurVu vu = photo.Joueurs[partenaire];
        return _lot12.ViseeParZone
            ? _modele.ChoisirLaZone(photo, vu).Somme / (double)_modele.UniteDesZones
            : _modele.MeilleureSomme(photo, vu, 0.0, null, out _) / (double)_modele.UniteDesSommes;
    }

    // ------------------------------------------------------------------ la fin du pas : plan, compteurs, exclusion

    private sealed class SuiviDeCorner
    {
        public SuiviDeCorner(long pas, string equipe) { Pas = pas; Equipe = equipe; }
        public long Pas { get; }
        public string Equipe { get; }
        public bool Contact, Tir, But, Recupere;
    }

    private sealed class SuiviDeRepousse
    {
        public SuiviDeRepousse(long pas, string attaque) { Pas = pas; Attaque = attaque; }
        public long Pas { get; }
        public string Attaque { get; }
        public bool Classe;
    }

    private SuiviDeCorner? _corner;
    private SuiviDeRepousse? _repousse;

    /// <summary>Compteurs (d) et (e) : la séquence d'un corner dure 10 s, la suite d'un ballon repoussé 5 s (spécification, section 5).</summary>
    private const long PasDeLaSequenceDeCorner = 100, PasDeLaSuiteDuRepousse = 50;

    /// <summary>
    /// En fin de pas, après toutes les lignes. Le plan de remise s'efface : au premier contact qui suit la frappe, à un
    /// nouveau ballon mort, si la remise a été jouée sans frappe, ou si la période finit. Puis les compteurs (d), (e) et
    /// (i), hors journal. En tout dernier, R211 : l'exclu quitte le terrain (entre deux pas : la photo du pas suivant et
    /// l'état gardent le même ordre).
    /// </summary>
    private void FinirLePasDuLot15(EtatDuMatch etat, List<Evenement> evenements)
    {
        BallonSurLeTerrain ballon = etat.Ballon;
        if (etat.PlanDeRemise is { } plan)
        {
            bool efface = PeriodeFinie
                || (_attente != null && _attente.Pas != plan.Pas)
                || (plan.PasDeLaFrappe == null && _attente == null && _remiseAJouer == null)
                || (plan.PasDeLaFrappe is long frappe && (_pasDuDernierContact > frappe || ballon.Etat == BallonSurLeTerrain.Mort));
            if (efface) etat.PlanDeRemise = null;
        }

        CompteursDuLot15 c = CompteursDuLot15;
        string? butPour = null;
        bool duelAerien = false;
        foreach (Evenement e in evenements)
        {
            if (e.Genre == "but" && e.ChampsPropres != null)
                foreach (Champ champ in e.ChampsPropres)
                    if (champ.Nom == "pour") butPour = champ.Valeur.EnTexte();
            if (e.Genre == LignesDesDuels.GenreDuel && e.Issue == LignesDesDuels.TeteGagnee) duelAerien = true;
        }
        if (_corner is { } k)
        {
            if (!k.Contact)
            {
                if (_pasDuDernierContact > k.Pas && _dernierToucheur != null)
                {
                    k.Contact = true;
                    c.PremierContactDuCorner[_dernierToucheur.EstGardien ? CompteursDuLot15.ContactGardien
                        : _dernierToucheur.Equipe == k.Equipe ? CompteursDuLot15.ContactAttaque : CompteursDuLot15.ContactDefense]++;
                    if (duelAerien) c.CornersDisputes++;
                    if (_frappe?.Tir?.Partie == PartieTete && _frappe.Pas == etat.Pas && _frappe.Passeur.Equipe == k.Equipe) c.CornersAvecTirAuPremierContact++;
                }
                else if (ballon.Etat == BallonSurLeTerrain.Mort)
                {
                    k.Contact = true;
                    c.PremierContactDuCorner[CompteursDuLot15.ContactPersonne]++;
                }
            }
            foreach (Evenement e in evenements)
                if (!k.Tir && e.Genre == "tir" && e.Equipe == k.Equipe && e.Pas > k.Pas) { k.Tir = true; c.CornersAvecTir++; }
            if (!k.But && butPour == k.Equipe) { k.But = true; c.CornersAvecBut++; }
            if (!k.Recupere && ballon.Etat == BallonSurLeTerrain.Tenu && ballon.Porteur is { } porteur && porteur.Equipe != k.Equipe)
            {
                k.Recupere = true;
                c.CornersRecuperesParLaDefense++;
            }
            if (etat.Pas - k.Pas >= PasDeLaSequenceDeCorner || (ballon.Etat == BallonSurLeTerrain.Mort && etat.Pas > k.Pas)) _corner = null;
        }
        if (_repousse is { } r)
        {
            if (butPour == r.Attaque)
            {
                c.ButsApresRepousse++;
                if (!r.Classe) c.RepoussesAutres++;
                _repousse = null;
            }
            else
            {
                if (!r.Classe && ballon.Etat == BallonSurLeTerrain.Mort)
                {
                    r.Classe = true;
                    if (_attente?.Sorte == SortesDeRemise.Corner) c.RepoussesEnCorner++;
                    else c.RepoussesAutres++;
                }
                else if (!r.Classe && _pasDuDernierContact > r.Pas && _dernierToucheur != null)
                {
                    r.Classe = true;
                    if (_dernierToucheur.Equipe == r.Attaque) c.RepoussesReprisParLAttaque++;
                    else c.RepoussesReprisParLaDefense++;
                }
                if (etat.Pas - r.Pas >= PasDeLaSuiteDuRepousse)
                {
                    if (!r.Classe) c.RepoussesAutres++;
                    _repousse = null;
                }
            }
        }
        if (etat.Exclus.Count > 0 && ballon.Etat != BallonSurLeTerrain.Mort) c.PasJouesADix++;
        if (etat.ExclusASortir.Count > 0) SortirLesExclus(etat);
    }

    /// <summary>
    /// R211 : l'exclu quitte le terrain, entre deux pas. Il est retiré de la liste des joueurs ; les tableaux indexés par
    /// rang sont retaillés ; toute mémoire qui le nomme est vidée (désignation, anticipation, ballon disputé, plan de
    /// remise, dernier porteur, marques « en retour »). Le dernier toucheur garde sa référence (journal). Son équipe ne se
    /// réorganise pas : la Décision calcule les places des présents comme avant (R211, 3).
    /// </summary>
    private void SortirLesExclus(EtatDuMatch etat)
    {
        foreach (JoueurSurLeTerrain j in etat.ExclusASortir.ToArray())
        {
            int rang = etat.Retirer(j);
            if (rang < 0) continue;
            _controlesRates = _controlesRates.Where((_, i) => i != rang).ToArray();
            _pointsDAcces = _pointsDAcces.Where((_, i) => i != rang).ToArray();
            // Mémoires par rang de la course au ballon et du compteur des corps : oubliées (elles se refont au pas suivant).
            _pointDuChoixEnLAir = Array.Empty<(double, double)?>();
            _interceptionDe = Array.Empty<long?>();
            Array.Fill(_histoPas, long.MinValue);
            etat.BallonDispute = null;
            if (ReferenceEquals(_dernierPorteurDeA, j)) _dernierPorteurDeA = null;
            if (ReferenceEquals(_dernierPorteurDeB, j)) _dernierPorteurDeB = null;
            foreach (JoueurSurLeTerrain autre in etat.Joueurs)
                if (ReferenceEquals(autre.EnRetourContre, j)) autre.EnRetourContre = null;
            if (etat.DesignationDeA is { } da && (ReferenceEquals(da.Defenseur, j) || ReferenceEquals(da.PorteurVu, j))) etat.DesignationDeA = null;
            if (etat.DesignationDeB is { } db && (ReferenceEquals(db.Defenseur, j) || ReferenceEquals(db.PorteurVu, j))) etat.DesignationDeB = null;
            if (etat.AnticipationDeA is { } aa && (ReferenceEquals(aa.Joueur, j) || ReferenceEquals(aa.Porteur, j) || ReferenceEquals(aa.Receveur, j))) etat.AnticipationDeA = null;
            if (etat.AnticipationDeB is { } ab && (ReferenceEquals(ab.Joueur, j) || ReferenceEquals(ab.Porteur, j) || ReferenceEquals(ab.Receveur, j))) etat.AnticipationDeB = null;
            if (etat.PlanDeRemise is { } plan)
                etat.PlanDeRemise = plan with { Places = plan.Places.Where(p => !ReferenceEquals(p.Joueur, j) && !ReferenceEquals(p.Marque, j)).ToList() };
            if (etat.GesteImpose is { } impose && ReferenceEquals(impose.Porteur, j)) etat.GesteImpose = null;
            etat.Exclus.Add(j);
            CompteursDuLot15.JoueursSortis++;
        }
        etat.ExclusASortir.Clear();
    }
}

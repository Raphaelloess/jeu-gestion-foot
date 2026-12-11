using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a : hors-jeu (R62), sorties et but (R63, R64), ballon mort et remises (R65 à R67), jeu
/// effectif et périodes (R4, R5, R66).
/// </summary>
public sealed partial class PhysiqueDuPas
{
    // ------------------------------------------------------------------ hors-jeu, sorties, but

    /// <summary>
    /// R62 : un joueur signalé est le premier à toucher le ballon. Le jeu s'arrête à ce contact : il n'y a
    /// ni tentative de contrôle ni tirage. Lignes, dans l'ordre de la règle : « hors_jeu », « ballon_mort »,
    /// puis la passe avec son issue « hors_jeu ». Coup franc à l'adversaire, là où était le joueur au pas de la frappe.
    /// </summary>
    private void HorsJeu(EtatDuMatch etat, Frappe frappe, JoueurSurLeTerrain signale, double x, double y, List<Evenement> evenements)
    {
        double contactX = etat.Ballon.X, contactY = etat.Ballon.Y;
        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = "hors_jeu",
            Joueur = signale.Numero,
            Equipe = signale.Equipe,
            Position = Geometrie.EnCentimetres(x, y),
            Issue = "coup_franc",
        });
        string adversaire = Autre(signale.Equipe);
        Mourir(etat, "hors_jeu", x, y, "coup_franc", adversaire, x, y, evenements);
        evenements.Add(LigneDeLaFrappe(etat, frappe, "hors_jeu", contactX, contactY, signale));
        _frappe = null;
        DonnerLaPossession(etat, adversaire, evenements);
    }

    /// <summary>
    /// R63, R64 : la position au sol du ballon franchit une ligne en (x ; y), à « hauteur » du sol. Ligne de
    /// touche : touche pour l'adversaire du dernier joueur à l'avoir touché. Ligne de but dans le cadre : but,
    /// puis coup d'envoi pour l'équipe qui a encaissé. Hors du cadre : six mètres pour l'équipe qui défend ce
    /// but, quel que soit le dernier joueur (pas de corner avant l'étape 6). La frappe en cours reçoit d'abord
    /// son issue « sortie » (« non_cadre » pour un tir).
    /// </summary>
    private void Sortir(EtatDuMatch etat, string ligne, double x, double y, double hauteur, List<Evenement> evenements)
    {
        etat.Ballon.X = x;
        etat.Ballon.Y = y;
        if (_frappe != null)
        {
            // Un tir qui sort sans avoir atteint le but visé est « non_cadre » ; sa ligne est écrite à ce pas (R54).
            evenements.Add(LigneDeFinDeFrappe(etat, _frappe, false, x, y));
            _frappe = null;
        }
        string? equipeDeLaRemise;
        if (ligne == LigneDeTouche)
        {
            // Sans dernier joueur connu (ballon lancé par une situation de test), la touche n'est à personne : nul ne la tire.
            equipeDeLaRemise = _dernierToucheur == null ? null : Autre(_dernierToucheur.Equipe);
            Mourir(etat, "touche", x, y, "touche", equipeDeLaRemise, x, y, evenements);
        }
        else
        {
            // Le but franchi est celui de l'équipe dont la ligne de but est de ce côté : u = 0 pour elle.
            string defend = SensDe(Evenement.EquipeA) * x < 0.0 ? Evenement.EquipeA : Evenement.EquipeB;
            equipeDeLaRemise = defend;
            if (Maths.Absolu(y) < DemiLargeurDuBut && hauteur < HauteurDuBut)
            {
                evenements.Add(new Evenement
                {
                    Pas = etat.Pas,
                    Genre = "but",
                    Joueur = _dernierToucheur?.Numero,
                    Equipe = _dernierToucheur?.Equipe,
                    Position = Geometrie.EnCentimetres(x, y),
                    Issue = "valide",
                    ChampsPropres = new[] { new Champ("pour", Valeur.De(Autre(defend))) },
                });
                Mourir(etat, "but", x, y, "coup_d_envoi", defend, 0.0, 0.0, evenements);
            }
            else
            {
                Mourir(etat, "sortie_de_but", x, y, "six_metres", defend, -SensDe(defend) * (etat.Longueur / 2.0 - PointDuSixMetres), 0.0, evenements);
            }
        }
        if (equipeDeLaRemise != null) DonnerLaPossession(etat, equipeDeLaRemise, evenements);
    }

    // ------------------------------------------------------------------ ballon mort et remise (R65 à R67)

    /// <summary>
    /// R66 : le ballon est mort. Ligne « ballon_mort » au lieu de la sortie ou de l'infraction ; le ballon est
    /// posé au lieu de la remise ; le tireur est choisi à ce pas (R65).
    /// </summary>
    private void Mourir(EtatDuMatch etat, string issue, double x, double y, string sorte, string? equipeDeLaRemise, double lieuX, double lieuY, List<Evenement> evenements)
    {
        evenements.Add(new Evenement
        {
            Pas = etat.Pas,
            Genre = "ballon_mort",
            Joueur = _dernierToucheur?.Numero,
            Equipe = _dernierToucheur?.Equipe,
            Position = Geometrie.EnCentimetres(x, y),
            Issue = issue,
            ChampsPropres = new[] { new Champ("equipe_remise", Valeur.TexteOuNul(equipeDeLaRemise)) },
        });
        PoserLeBallonMort(etat, lieuX, lieuY);
        _attente = new RemiseAttendue(sorte, equipeDeLaRemise, lieuX, lieuY, etat.Pas,
            equipeDeLaRemise == null ? null : ChoisirLeTireur(etat.Joueurs.Select(j => (j, j.X, j.Y)), sorte, equipeDeLaRemise, lieuX, lieuY));
    }

    private static void PoserLeBallonMort(EtatDuMatch etat, double x, double y)
    {
        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Mort;
        b.Porteur = null;
        b.X = x;
        b.Y = y;
        b.Hauteur = 0.0;
        b.Vx = 0.0;
        b.Vy = 0.0;
        b.Vz = 0.0;
        b.Retombees = 0;
    }

    /// <summary>R66 : la possession passe à l'équipe qui remet ; ligne « possession », issue « remise », si elle change.</summary>
    private void DonnerLaPossession(EtatDuMatch etat, string equipe, List<Evenement> evenements, bool toujoursEcrire = false)
    {
        if (etat.Possession != equipe || toujoursEcrire) evenements.Add(LigneDePossession(etat, null, "remise", equipe));
        etat.Possession = equipe;
    }

    /// <summary>
    /// R65, le tireur : sur un six mètres, le gardien de l'équipe ; sinon son joueur de champ le plus proche
    /// du lieu (le centre du terrain pour un coup d'envoi). À égalité, le plus petit numéro (Notations).
    /// Rien si l'équipe n'a pas ce joueur sur le terrain (situation à effectif réduit) : la remise attend.
    /// </summary>
    private static JoueurSurLeTerrain? ChoisirLeTireur(IEnumerable<(JoueurSurLeTerrain Joueur, double X, double Y)> joueurs, string sorte, string equipe, double lieuX, double lieuY)
    {
        JoueurSurLeTerrain? tireur = null;
        double distanceMin = double.PositiveInfinity;
        foreach ((JoueurSurLeTerrain j, double x, double y) in joueurs)
        {
            if (j.Equipe != equipe || j.EstGardien != (sorte == "six_metres")) continue;
            double distance = Distance(x, y, lieuX, lieuY);
            if (distance < distanceMin) { tireur = j; distanceMin = distance; }
        }
        return tireur;
    }

    /// <summary>
    /// R66, pendant le ballon mort, sur l'état du pas. Le tireur marche vers le ballon (allure
    /// « remise.allure », motif « remise »). Les autres gardent la cible de leur Décision, calculée avec le
    /// ballon au lieu de la remise ; sur un coup d'envoi elle est ramenée dans leur camp ; celle d'un
    /// adversaire à moins de « remise.distance_adverse » du ballon est repoussée à cette distance.
    /// Un ballon mort au pas 0 d'une situation (remise écrite dans son fichier) commence ici.
    /// </summary>
    private void OrganiserLaRemise(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements, List<Evenement> evenements)
    {
        BallonSurLeTerrain b = etat.Ballon;
        if (_attente == null && !PeriodeFinie && b.Remise != null)
        {
            string sorte = MiseEnPlace.Champ(b.Remise, "sorte").EnTexte(), equipe = MiseEnPlace.Champ(b.Remise, "equipe").EnTexte();
            b.Remise = null;
            _attente = new RemiseAttendue(sorte, equipe, b.X, b.Y, photo.Pas,
                ChoisirLeTireur(Enumerable.Range(0, etat.Joueurs.Count).Select(i => (etat.Joueurs[i], photo.Joueurs[i].X, photo.Joueurs[i].Y)), sorte, equipe, b.X, b.Y));
            DonnerLaPossession(etat, equipe, evenements);
        }
        if (_attente == null || _attente.Equipe == null) return;

        for (int i = 0; i < deplacements.Length; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (!Decide(intentions[i]) || deplacements[i] is not Deplacement d) continue;
            if (ReferenceEquals(j, _attente.Tireur))
            {
                deplacements[i] = new Deplacement(b.X, b.Y, _remiseAllure, "remise");
                continue;
            }
            (double x, double y) = CibleDeRemise(_attente.Sorte, _attente.Equipe, j.Equipe, SensDe(j.Equipe), d.CibleX, d.CibleY, b.X, b.Y);
            // Une cible déplacée par cette règle doit être rejointe : si la Décision ne demandait aucune allure (le
            // joueur était déjà à sa place), il y va en marchant, à « remise.allure », comme le tireur. (À VALIDER :
            // R66 ne dit pas à quelle allure.)
            if (x != d.CibleX || y != d.CibleY)
                deplacements[i] = d with { CibleX = x, CibleY = y, Allure = d.Allure > 0.0 ? d.Allure : _remiseAllure };
        }
    }

    /// <summary>
    /// R66, la cible d'un joueur qui ne tire pas la remise : la position visée par sa Décision (« x », « y »,
    /// calculée avec le ballon au lieu de la remise), ramenée dans son camp sur un coup d'envoi, puis, s'il
    /// est adversaire de l'équipe qui remet, repoussée à « remise.distance_adverse » du ballon. Un seul
    /// exemplaire de la règle : le ballon mort en cours de jeu (<see cref="OrganiserLaRemise"/>) et la mise
    /// en place d'une période par la boucle (R5, tâche 1.4c2) l'appellent tous les deux.
    /// </summary>
    public (double X, double Y) CibleDeRemise(string sorte, string equipeQuiRemet, string equipeDuJoueur, int sensDuJoueur,
        double x, double y, double ballonX, double ballonY)
    {
        if (sorte == CoupDEnvoi && sensDuJoueur * x > 0.0) x = 0.0;
        if (equipeDuJoueur != equipeQuiRemet)
        {
            double distance = Distance(x, y, ballonX, ballonY);
            if (distance < _remiseDistanceAdverse)
            {
                if (distance > 0.0)
                {
                    x = ballonX + (x - ballonX) * _remiseDistanceAdverse / distance;
                    y = ballonY + (y - ballonY) * _remiseDistanceAdverse / distance;
                }
                else
                {
                    // Cible posée sur le ballon : il recule vers son propre but.
                    x = ballonX - sensDuJoueur * _remiseDistanceAdverse;
                }
            }
        }
        return (x, y);
    }

    public const string CoupDEnvoi = "coup_d_envoi";

    /// <summary>R5 : le sens d'attaque de l'équipe A dans une période. +1 (vers les x croissants) en première, −1 en seconde.</summary>
    public static int SensDeAEnPeriode(int periode) => periode == 1 ? +1 : -1;

    /// <summary>R5 : l'équipe qui donne le coup d'envoi d'une période. A en première, B en seconde.</summary>
    public static string EngagementDeLaPeriode(int periode) => periode == 1 ? Evenement.EquipeA : Evenement.EquipeB;

    /// <summary>
    /// R5 et R66 : la cible de coup d'envoi d'un joueur de champ à l'ouverture d'une période, d'après la
    /// position que sa Décision vise avec le ballon au centre. La boucle l'appelle pour poser les joueurs
    /// d'office, AVANT <see cref="CommencerLaPeriode"/> : le sens est donc celui de la période, pas celui de l'état.
    /// </summary>
    public (double X, double Y) CibleDeCoupDEnvoi(int periode, string equipe, double x, double y)
    {
        int sensDeA = SensDeAEnPeriode(periode);
        return CibleDeRemise(CoupDEnvoi, EngagementDeLaPeriode(periode), equipe, equipe == Evenement.EquipeA ? sensDeA : -sensDeA, x, y, 0.0, 0.0);
    }

    /// <summary>
    /// R5, R65 : le tireur du coup d'envoi d'une période, choisi sur des CIBLES et non sur des positions
    /// (personne n'est encore posé) : le joueur de champ de l'équipe qui engage dont la cible est la plus
    /// proche du centre ; à égalité, le plus petit numéro (« cibles » est donnée dans l'ordre de l'état : A
    /// puis B, numéros croissants). La même règle R65 que pendant le jeu.
    /// </summary>
    public static JoueurSurLeTerrain? TireurDuCoupDEnvoi(int periode, IEnumerable<(JoueurSurLeTerrain Joueur, double X, double Y)> cibles) =>
        ChoisirLeTireur(cibles, CoupDEnvoi, EngagementDeLaPeriode(periode), 0.0, 0.0);

    /// <summary>
    /// R67 : la remise est jouée au premier pas où le tireur est à « controle.rayon » ou moins du ballon et où
    /// « remise.delai » pas au moins se sont écoulés depuis le ballon mort. Le ballon devient « tenu » par le
    /// tireur ; la passe qui suivra portera la sorte de la remise.
    /// </summary>
    private void JouerLaRemise(EtatDuMatch etat, List<Evenement> evenements)
    {
        if (_attente?.Tireur is not JoueurSurLeTerrain tireur) return;
        BallonSurLeTerrain b = etat.Ballon;
        if (etat.Pas - _attente.Pas < _remiseDelai || Distance(tireur.X, tireur.Y, b.X, b.Y) > _controleRayon) return;
        evenements.Add(LigneDeRemise(etat, tireur, _attente.Sorte));
        _remiseAJouer = new RemiseAJouer(_attente.Sorte, tireur);
        _attente = null;
        // L'équipe a déjà la possession depuis le ballon mort : aucune ligne « possession » ici.
        Obtenir(etat, tireur, "remise", evenements);
    }

    private static Evenement LigneDeRemise(EtatDuMatch etat, JoueurSurLeTerrain tireur, string sorte) => new()
    {
        Pas = etat.Pas,
        Genre = "remise_en_jeu",
        Joueur = tireur.Numero,
        Equipe = tireur.Equipe,
        Position = Geometrie.EnCentimetres(etat.Ballon.X, etat.Ballon.Y),
        Issue = "jouee",
        ChampsPropres = new[] { new Champ("sorte", Valeur.De(sorte)) },
    };

    // ------------------------------------------------------------------ périodes (R4, R5, R66)

    /// <summary>
    /// R4, R66 : au pas où le temps de ballon en jeu atteint « match.jeu_effectif_par_periode », la période
    /// s'arrête. Dans cet ordre : l'issue « sans_suite » de la frappe en cours, la fin de la conduite en
    /// cours, « ballon_mort » (issue « fin_de_periode », sauf si le ballon est déjà mort), « fin_de_periode ».
    /// Aucune remise ne suit.
    ///
    /// « dernierPasDeLaSituation » (spécification, Conventions communes, « Fin d'une situation ») : au
    /// dernier pas de sa durée, une situation se ferme de la même façon, quel que soit le jeu effectif.
    /// C'est ce qui donne leur issue aux frappes en vol et leur ligne aux conduites en cours (S15, S18, S20).
    /// Une période déjà finie par R4 ne se ferme pas deux fois.
    /// Sans ballon du tout (S01), rien ne peut mourir : seule « fin_de_periode » est écrite. (À VALIDER :
    /// la spécification ne parle que du ballon déjà mort.)
    /// </summary>
    private void FinirLaPeriodeSIlLeFaut(EtatDuMatch etat, List<Evenement> evenements, bool dernierPasDeLaSituation)
    {
        if (PeriodeFinie || (!dernierPasDeLaSituation && _jeuEffectif < _jeuEffectifParPeriode)) return;
        BallonSurLeTerrain b = etat.Ballon;
        if (_frappe != null)
        {
            // R56 : un tir en vol reçoit aussi « sans_suite » ; « franchit » garde le point que la trajectoire aurait atteint.
            evenements.Add(LigneDeFinDeFrappe(etat, _frappe, true, b.X, b.Y));
            _frappe = null;
        }
        if (_conduite != null) FinirLaConduite(etat, _conduite.Porteur.X, _conduite.Porteur.Y, evenements);
        _temporisation = null;
        bool ilYAUnBallon = b.Etat != BallonSurLeTerrain.Absent;
        if (ilYAUnBallon && b.Etat != BallonSurLeTerrain.Mort)
            evenements.Add(new Evenement
            {
                Pas = etat.Pas,
                Genre = "ballon_mort",
                Position = Geometrie.EnCentimetres(b.X, b.Y),
                Issue = "fin_de_periode",
                ChampsPropres = new[] { new Champ("equipe_remise", Valeur.Nul) },
            });
        evenements.Add(new Evenement { Pas = etat.Pas, Genre = "fin_de_periode", Issue = "periode_" + _periode });
        if (ilYAUnBallon) PoserLeBallonMort(etat, b.X, b.Y);
        _attente = null;
        _remiseAJouer = null;
        PeriodeFinie = true;
    }

    /// <summary>
    /// R5 : ouvre une période. Appelée par la boucle au pas d'ouverture de la période (« etat.Pas » déjà à ce
    /// pas), APRÈS avoir posé d'office les vingt-deux joueurs sur leur cible de coup d'envoi
    /// (<see cref="CibleDeCoupDEnvoi"/>, tâche 1.4c2). La Physique fixe le sens (A attaque
    /// vers les x croissants en première période, vers les x décroissants en seconde), pose le ballon au
    /// centre et écrit, au même pas et sans délai : « debut_de_periode » (avec « sens » et « engagement »),
    /// « possession » (issue « remise », toujours écrite), « remise_en_jeu » (sorte « coup_d_envoi »). Le
    /// tireur est le joueur de champ de l'équipe qui engage le plus proche du centre ; il tient le ballon.
    /// La ligne « phase » est écrite par la boucle, d'après la Décision.
    /// </summary>
    public IReadOnlyList<Evenement> CommencerLaPeriode(EtatDuMatch etat, int periode)
    {
        if (periode is not (1 or 2))
            throw new ArgumentOutOfRangeException(nameof(periode), "Un match a deux périodes (R4) : 1 ou 2.");
        Initialiser(etat);
        _periode = periode;
        _sensDeA = SensDeAEnPeriode(periode);
        string engagement = EngagementDeLaPeriode(periode);
        _jeuEffectif = 0;
        PeriodeFinie = false;
        _frappe = null;
        _conduite = null;
        _temporisation = null;
        OublierLesControlesRates();
        _dernierToucheur = null;

        var evenements = new List<Evenement>
        {
            new()
            {
                Pas = etat.Pas,
                Genre = "debut_de_periode",
                Issue = "periode_" + periode,
                ChampsPropres = new[]
                {
                    new Champ("sens", Valeur.Objet(new[]
                    {
                        new Champ(Evenement.EquipeA, Valeur.De(SensDe(Evenement.EquipeA))),
                        new Champ(Evenement.EquipeB, Valeur.De(SensDe(Evenement.EquipeB))),
                    })),
                    new Champ("engagement", Valeur.De(engagement)),
                },
            },
        };
        PoserLeBallonMort(etat, 0.0, 0.0);
        // Vide au coup d'envoi d'une période : « perdue_par » ne nomme personne.
        _dernierPorteurDeA = null;
        _dernierPorteurDeB = null;
        DonnerLaPossession(etat, engagement, evenements, toujoursEcrire: true);
        JoueurSurLeTerrain? tireur = ChoisirLeTireur(etat.Joueurs.Select(j => (j, j.X, j.Y)), "coup_d_envoi", engagement, 0.0, 0.0);
        if (tireur == null)
        {
            _attente = new RemiseAttendue("coup_d_envoi", engagement, 0.0, 0.0, etat.Pas, null);
            return evenements;
        }
        evenements.Add(LigneDeRemise(etat, tireur, "coup_d_envoi"));
        _attente = null;
        _remiseAJouer = new RemiseAJouer("coup_d_envoi", tireur);
        Obtenir(etat, tireur, "remise", evenements);
        return evenements;
    }
}

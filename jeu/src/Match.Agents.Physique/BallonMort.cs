using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Tâche 1.4a : hors-jeu (R62), sorties et but (R63, R64), ballon mort et remises (R65 à R67), jeu
/// effectif et périodes (R4, R5, R66).
/// Mission « ballon naturel » (2026-12-11) : le ballon mort n'est plus figé ni posé d'un coup. Il finit
/// sa course hors du terrain ou dans le filet (R91, R92), le tireur va le chercher et le rapporte (R93),
/// le gardien le renvoie vers le centre après un but (R94), et l'engagement attend que chacun soit dans
/// son camp (R95). Aucun tirage, aucun événement nouveau.
///
/// Lot 15 (2026-12-23, éteint par défaut ; le code est dans Lot15.cs) : R203, un ballon sorti derrière la ligne de but par
/// un défenseur ou son gardien donne un corner à l'attaque, au coin du même côté (éteinte : six mètres, comme toujours) ;
/// R205, R208, R209, R202 : les joueurs que le plan de remise place (corner, mur, coup franc envoyé dans la surface,
/// penalty) ne reçoivent pas la cible ordinaire d'une remise, et la remise attend qu'ils soient en place, au plus
/// « remise.attente_max » pas (le penalty attend sans limite que la surface soit vide : lettre de la spécification).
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
        // R91 : le joueur signalé arrête le ballon, qui reste au sol, à l'arrêt, au point du contact.
        Mourir(etat, "hors_jeu", x, y, "coup_franc", adversaire, x, y, evenements, null);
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
    /// « suite » (R63, R91) : l'état du ballon à la fin de ce pas, s'il était en mouvement : il le garde et
    /// continue sa course au-delà de la ligne. Sans « suite » (ballon posé dehors par un contrôle raté ou un
    /// tir contré), il reste à l'arrêt sur la ligne.
    /// </summary>
    private void Sortir(EtatDuMatch etat, string ligne, double x, double y, double hauteur, List<Evenement> evenements, Vol? suite = null)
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
            Mourir(etat, "touche", x, y, "touche", equipeDeLaRemise, x, y, evenements, suite);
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
                Mourir(etat, "but", x, y, "coup_d_envoi", defend, 0.0, 0.0, evenements, suite);
            }
            else
            {
                // R63, ou R203 (lot 15, éteinte dans le jeu) : six mètres, ou corner si le dernier toucheur défend ce but.
                (string sorte, string equipe, double lieuX, double lieuY, JoueurSurLeTerrain? tireur) = RemiseApresLaSortieDeBut(etat, defend, y);
                equipeDeLaRemise = equipe;
                Mourir(etat, "sortie_de_but", x, y, sorte, equipe, lieuX, lieuY, evenements, suite, tireur);
            }
        }
        if (equipeDeLaRemise != null) DonnerLaPossession(etat, equipeDeLaRemise, evenements);
    }

    // ------------------------------------------------------------------ ballon mort et remise (R65 à R67)

    /// <summary>
    /// Ce que la Physique retient d'un ballon mort entre le pas où il meurt et sa remise (modèle de données,
    /// « état interne du ballon mort »). Rien de ceci n'entre dans le journal.
    /// </summary>
    private sealed class CourseDuBallonMort
    {
        /// <summary>+1 ou −1 : le côté du but où le ballon d'un but est entré (R92) ; 0 hors de ce cas, ou une fois le ballon sorti du filet.</summary>
        public int CoteDuFilet { get; set; }

        /// <summary>Vrai quand le ballon a « buté » contre la limite ou le filet : il tombe droit, sans rebond ni roulement (R91).</summary>
        public bool ABute { get; set; }

        /// <summary>Celui qui porte le ballon (R93) : le tireur, ou le gardien juste avant son renvoi. Le champ « porteur » de la trame reste vide.</summary>
        public JoueurSurLeTerrain? Porteur { get; set; }

        /// <summary>Vrai tant qu'on n'a pas cherché si un gardien renvoie le ballon (R94) : cela se décide au premier pas qui suit un but.</summary>
        public bool RenvoyeurAChercher { get; set; }

        /// <summary>R94 : le gardien qui va au ballon après un but, jusqu'à son renvoi ; rien sinon.</summary>
        public JoueurSurLeTerrain? Renvoyeur { get; set; }

        /// <summary>Vrai une fois le renvoi parti : tant qu'il roule, le tireur l'attend au lieu de la remise (R94, point 3).</summary>
        public bool RenvoiParti { get; set; }
    }

    private CourseDuBallonMort? _mort;

    /// <summary>
    /// R66, R91 : le ballon est mort. Ligne « ballon_mort » au lieu de la sortie ou de l'infraction ; le
    /// tireur est choisi à ce pas (R65). Le ballon n'est plus posé au lieu de la remise : avec « suite », il
    /// garde l'état de la fin du pas et continuera sa course ; sans elle, il reste au sol, à l'arrêt, là où
    /// il est. Dès ce pas il ne dépasse ni la limite des abords, ni le filet après un but (R91, R92).
    /// </summary>
    private void Mourir(EtatDuMatch etat, string issue, double x, double y, string sorte, string? equipeDeLaRemise, double lieuX, double lieuY, List<Evenement> evenements, Vol? suite,
        JoueurSurLeTerrain? tireur = null)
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
        BallonSurLeTerrain b = etat.Ballon;
        b.Etat = BallonSurLeTerrain.Mort;
        b.Porteur = null;
        if (suite is Vol v) Poser(b, v);
        else PoserLeBallonMort(etat, b.X, b.Y);
        _mort = new CourseDuBallonMort
        {
            CoteDuFilet = issue == "but" ? (x > 0.0 ? +1 : -1) : 0,
            RenvoyeurAChercher = issue == "but",
        };
        // Du point de la ligne franchi à la position de la fin du pas : le filet ou la limite peuvent déjà l'arrêter.
        RetenirLeBallonMort(etat, x, y);
        _attente = new RemiseAttendue(sorte, equipeDeLaRemise, lieuX, lieuY, etat.Pas,
            // R65 : la victime tire le coup franc d'une faute (« tireur ») ; sinon le joueur de champ le plus proche du lieu.
            tireur ?? (equipeDeLaRemise == null ? null : ChoisirLeTireur(etat.Joueurs.Select(j => (j, j.X, j.Y)), sorte, equipeDeLaRemise, lieuX, lieuY)));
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

    /// <summary>
    /// R91, « la limite », et R92, « le filet », après le déplacement du ballon mort. Le ballon ne dépasse pas
    /// le terrain agrandi de « hors_terrain.marge » ; le ballon d'un but reste dans la boîte du filet (de la
    /// ligne de but à « hors_terrain.profondeur_filet » derrière elle, entre les poteaux, sous la barre).
    /// Le ballon qui dépasse est arrêté sur le bord, au point où le chemin du pas (de « x0 ; y0 » à sa
    /// position) le touche : c'est ce que calcule specs/moteur-de-match/calculs/ballon.py, dont les valeurs
    /// font foi (S25 : (111,0 ; 8,2) ; S27 : (107,00 ; 3,33)). Le texte de R91 ramène « chaque coordonnée
    /// qui dépasse » sans dire où placer l'autre : la laisser courir jusqu'à la fin du pas ferait glisser le
    /// ballon le long du panneau (S25 : 8,87 au lieu de 8,2). En profondeur ou en largeur, le ballon a
    /// « buté » : sa vitesse horizontale devient nulle, il tombe droit et ne rebondit plus. Contre le haut
    /// du filet, seule sa vitesse verticale devient nulle.
    /// </summary>
    private void RetenirLeBallonMort(EtatDuMatch etat, double x0, double y0)
    {
        if (_mort == null) return;
        BallonSurLeTerrain b = etat.Ballon;
        double xMin = -etat.Longueur / 2.0 - _margeHorsTerrain, xMax = etat.Longueur / 2.0 + _margeHorsTerrain;
        double yMin = -etat.Largeur / 2.0 - _margeHorsTerrain, yMax = etat.Largeur / 2.0 + _margeHorsTerrain;
        if (_mort.CoteDuFilet != 0)
        {
            double ligne = _mort.CoteDuFilet * etat.Longueur / 2.0, fond = _mort.CoteDuFilet * (etat.Longueur / 2.0 + _profondeurDuFilet);
            xMin = PlusPetit(ligne, fond);
            xMax = PlusGrand(ligne, fond);
            yMin = -DemiLargeurDuBut;
            yMax = DemiLargeurDuBut;
            if (b.Hauteur > HauteurDuBut)
            {
                b.Hauteur = HauteurDuBut;
                b.Vz = 0.0;
            }
        }
        double x = Maths.Borner(b.X, xMin, xMax), y = Maths.Borner(b.Y, yMin, yMax);
        if (x == b.X && y == b.Y) return;
        // La part du chemin du pas parcourue avant le bord : la plus petite des deux coordonnées.
        double part = 1.0;
        if (x != b.X && b.X != x0) part = PlusPetit(part, Maths.Borner((x - x0) / (b.X - x0), 0.0, 1.0));
        if (y != b.Y && b.Y != y0) part = PlusPetit(part, Maths.Borner((y - y0) / (b.Y - y0), 0.0, 1.0));
        b.X = Maths.Borner(x0 + part * (b.X - x0), xMin, xMax);
        b.Y = Maths.Borner(y0 + part * (b.Y - y0), yMin, yMax);
        b.Vx = 0.0;
        b.Vy = 0.0;
        _mort.ABute = true;
        // Buté au sol, il ne repart pas : ni rebond ni roulement.
        if (b.Hauteur <= 0.0) b.Vz = 0.0;
    }

    /// <summary>
    /// Opération 5 pour un ballon mort (R11, R91, R93). Porté, il prend la position de celui qui le porte.
    /// Sinon il se déplace comme un ballon libre (R12 à R14), puis la limite ou le filet le retiennent.
    /// Un ballon mort ne touche personne : aucun contact, aucune sortie, aucun but ne se cherche ici.
    /// </summary>
    private void AvancerLeBallonMort(EtatDuMatch etat)
    {
        if (_mort == null) return;
        BallonSurLeTerrain b = etat.Ballon;
        if (_mort.Porteur is JoueurSurLeTerrain porteur)
        {
            b.X = porteur.X;
            b.Y = porteur.Y;
            return;
        }
        Vol avant = VolDe(b);
        if (avant.ALArret) return;
        Poser(b, Avancer(avant, DureeDuPas, null, sansRebond: _mort.ABute));
        RetenirLeBallonMort(etat, avant.X, avant.Y);
    }

    /// <summary>
    /// R93, point 3 : le ramassage. Au premier pas où, après les opérations 4 et 5, le ballon est à
    /// « controle.rayon » ou moins (distance au sol) de celui qui vient le chercher et à
    /// « ballon.hauteur_pied » ou moins de haut, il le prend : le ballon peut encore rouler. Il est alors
    /// « porté » : position du joueur, hauteur nulle, vitesse nulle, et il reste « mort ». Aucun tirage.
    /// Celui qui vient le chercher : le gardien tant que son renvoi n'est pas parti (R94), sinon le tireur.
    /// </summary>
    private void RamasserLeBallonMort(EtatDuMatch etat)
    {
        if (_mort == null || _mort.Porteur != null) return;
        JoueurSurLeTerrain? j = _mort.Renvoyeur ?? (_mort.RenvoyeurAChercher ? null : _attente?.Tireur);
        if (j == null) return;
        BallonSurLeTerrain b = etat.Ballon;
        if (Distance(j.X, j.Y, b.X, b.Y) > _controleRayon || b.Hauteur > _hauteurPied) return;
        _mort.Porteur = j;
        // Pris dans le filet, il en sort avec celui qui le porte.
        _mort.CoteDuFilet = 0;
        _mort.ABute = false;
        PoserLeBallonMort(etat, j.X, j.Y);
    }

    /// <summary>
    /// R94, point 2 : au pas qui suit son ramassage, le gardien renvoie le ballon. Il part de sa position, au
    /// sol, vers le lieu de la remise (le centre), à la vitesse de frappe de R52 pour cette distance, SANS
    /// erreur ni tirage. Il roule selon R12 et reste « mort » : ce n'est pas une passe, rien n'est écrit au
    /// journal. Le gardien reprend son placement (R68) dès ce pas.
    /// </summary>
    private void RenvoyerLeBallonMort(EtatDuMatch etat)
    {
        if (_mort?.Renvoyeur == null || !ReferenceEquals(_mort.Porteur, _mort.Renvoyeur) || _attente == null) return;
        BallonSurLeTerrain b = etat.Ballon;
        double versX = _attente.X - b.X, versY = _attente.Y - b.Y;
        double d = Maths.Racine(versX * versX + versY * versY);
        _mort.Porteur = null;
        _mort.Renvoyeur = null;
        _mort.RenvoiParti = true;
        // Déjà sur le lieu de la remise (terrain réduit d'une situation) : il le pose à ses pieds.
        if (!(d > 0.0)) return;
        double vitesse = VitesseDeFrappe(d);
        b.Vx = vitesse * versX / d;
        b.Vy = vitesse * versY / d;
    }

    /// <summary>R66 : la possession passe à l'équipe qui remet ; ligne « possession », issue « remise », si elle change.</summary>
    private void DonnerLaPossession(EtatDuMatch etat, string equipe, List<Evenement> evenements, bool toujoursEcrire = false)
    {
        // La ligne garde la position qu'elle a toujours portée, le lieu de la remise : le ballon, lui, n'y est plus posé (R66).
        if (etat.Possession != equipe || toujoursEcrire)
            evenements.Add(LigneDePossession(etat, null, "remise", equipe, _attente == null ? null : (_attente.X, _attente.Y)));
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
    /// R66, R93 à R95, pendant le ballon mort, sur l'état du pas (la photo).
    /// - Le tireur (allure « remise.allure », motif « remise », libre de sortir du terrain) va au ballon là où
    ///   il est dans l'état du pas ; dès qu'il le porte, il va au lieu de la remise. Après un but, tant que
    ///   le gardien n'a pas renvoyé le ballon ou que ce renvoi roule encore, il va au lieu de la remise et
    ///   l'y attend ; si le renvoi s'arrête sans qu'il l'ait pris, il va le chercher (R94, point 3).
    /// - Après un but, le gardien de l'équipe qui a encaissé, s'il décide, va au ballon de la même façon,
    ///   puis le renvoie au pas qui suit son ramassage (R94).
    /// - Les autres gardent la cible de leur Décision, calculée comme si le ballon était au lieu de la
    ///   remise ; sur un coup d'envoi elle est ramenée dans leur camp ; celle d'un adversaire trop près du
    ///   lieu est repoussée (« remise.distance_adverse », ou « engagement.rayon_rond » sur un coup d'envoi).
    ///   Sur un coup d'envoi, tout joueur de champ se replace à « remise.allure », quel que soit son curseur
    ///   « rigueur_replacement » (R95, point 2).
    /// Un ballon mort au pas 0 d'une situation (remise écrite dans son fichier) commence ici.
    /// </summary>
    private void OrganiserLaRemise(EtatDuMatch etat, PhotoDeLInstant photo, IReadOnlyList<Intention> intentions, Deplacement?[] deplacements,
        bool[] vontChercherLeBallon, List<Evenement> evenements)
    {
        BallonSurLeTerrain b = etat.Ballon;
        if (_attente == null && !PeriodeFinie && b.Remise != null)
        {
            string sorte = MiseEnPlace.Champ(b.Remise, "sorte").EnTexte(), equipe = MiseEnPlace.Champ(b.Remise, "equipe").EnTexte();
            b.Remise = null;
            _mort = new CourseDuBallonMort();
            _attente = new RemiseAttendue(sorte, equipe, b.X, b.Y, photo.Pas,
                ChoisirLeTireur(Enumerable.Range(0, etat.Joueurs.Count).Select(i => (etat.Joueurs[i], photo.Joueurs[i].X, photo.Joueurs[i].Y)), sorte, equipe, b.X, b.Y));
            DonnerLaPossession(etat, equipe, evenements);
        }
        if (_attente == null || _attente.Equipe == null || _mort == null) return;

        // R94 : après un but, le gardien de l'équipe qui a encaissé va chercher le ballon, s'il décide.
        if (_mort.RenvoyeurAChercher)
        {
            _mort.RenvoyeurAChercher = false;
            for (int i = 0; i < deplacements.Length; i++)
            {
                JoueurSurLeTerrain g = etat.Joueurs[i];
                if (g.EstGardien && g.Equipe == _attente.Equipe && Decide(intentions[i]) && deplacements[i] != null) { _mort.Renvoyeur = g; break; }
            }
        }
        // Opération 3 d'un ballon mort : le renvoi part avant que les joueurs se déplacent, comme une frappe.
        RenvoyerLeBallonMort(etat);

        bool engagement = _attente.Sorte == CoupDEnvoi;
        bool ballonEnRoute = _mort.Renvoyeur != null || (_mort.RenvoiParti && (photo.Ballon.Vx != 0.0 || photo.Ballon.Vy != 0.0 || b.Vx != 0.0 || b.Vy != 0.0));
        for (int i = 0; i < deplacements.Length; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (!Decide(intentions[i]) || deplacements[i] is not Deplacement d) continue;
            if (ReferenceEquals(j, _mort.Renvoyeur))
            {
                deplacements[i] = new Deplacement(photo.Ballon.X, photo.Ballon.Y, _remiseAllure, "remise");
                vontChercherLeBallon[i] = true;
                continue;
            }
            if (ReferenceEquals(j, _attente.Tireur))
            {
                bool versLeLieu = ReferenceEquals(_mort.Porteur, j) || ballonEnRoute;
                deplacements[i] = versLeLieu
                    ? new Deplacement(_attente.X, _attente.Y, _remiseAllure, "remise")
                    : new Deplacement(photo.Ballon.X, photo.Ballon.Y, _remiseAllure, "remise");
                vontChercherLeBallon[i] = true;
                continue;
            }
            // Lot 15 (plan de remise ; R202, R205, R208, R209) : la place d'un joueur du plan est sa cible, à « remise.allure », sans être repoussée.
            if (EstPlaceParLePlan(etat, j))
            {
                deplacements[i] = d with { Allure = _remiseAllure };
                continue;
            }
            (double x, double y) = CibleDeRemise(_attente.Sorte, _attente.Equipe, j.Equipe, SensDe(j.Equipe), d.CibleX, d.CibleY, _attente.X, _attente.Y);
            // Une cible déplacée par cette règle doit être rejointe : si la Décision ne demandait aucune allure (le
            // joueur était déjà à sa place), il y va à « remise.allure », comme le tireur.
            double allure = d.Allure > 0.0 ? d.Allure : (x != d.CibleX || y != d.CibleY) ? _remiseAllure : 0.0;
            // R95, point 2 : avant un engagement, le replacement se fait au trot pour tous les joueurs de champ.
            if (engagement && !j.EstGardien) allure = _remiseAllure;
            if (x != d.CibleX || y != d.CibleY || allure != d.Allure)
                deplacements[i] = d with { CibleX = x, CibleY = y, Allure = allure };
        }
    }

    /// <summary>
    /// R66, la cible d'un joueur qui ne tire pas la remise : la position visée par sa Décision (« x », « y »,
    /// calculée comme si le ballon était au lieu de la remise), ramenée dans son camp sur un coup d'envoi,
    /// puis, s'il est adversaire de l'équipe qui remet, repoussée à « remise.distance_adverse » du lieu ;
    /// sur un coup d'envoi, à « engagement.rayon_rond » (R5, R95). Un seul exemplaire de la règle : le ballon
    /// mort en cours de jeu (<see cref="OrganiserLaRemise"/>) et la mise en place d'une période par la
    /// boucle (R5, tâche 1.4c2) l'appellent tous les deux.
    /// </summary>
    public (double X, double Y) CibleDeRemise(string sorte, string equipeQuiRemet, string equipeDuJoueur, int sensDuJoueur,
        double x, double y, double lieuX, double lieuY)
    {
        if (sorte == CoupDEnvoi && sensDuJoueur * x > 0.0) x = 0.0;
        if (equipeDuJoueur != equipeQuiRemet)
        {
            double tenue = sorte == CoupDEnvoi ? _rayonDuRond : _remiseDistanceAdverse;
            double distance = Distance(x, y, lieuX, lieuY);
            if (distance < tenue)
            {
                if (distance > 0.0)
                {
                    x = lieuX + (x - lieuX) * tenue / distance;
                    y = lieuY + (y - lieuY) * tenue / distance;
                }
                else
                {
                    // Cible posée sur le lieu : il recule vers son propre but.
                    x = lieuX - sensDuJoueur * tenue;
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
    /// R67, récrite le 2026-12-11 : la remise est jouée au premier pas où le ballon est porté par le tireur,
    /// où celui-ci est posé sur le lieu de la remise (R8 l'y pose exactement), où « remise.delai » pas au
    /// moins se sont écoulés depuis le ballon mort et, pour un coup d'envoi, où les conditions de
    /// l'engagement sont remplies (R95). Le ballon devient « tenu » par le tireur ; la passe qui suivra
    /// portera la sorte de la remise.
    /// </summary>
    private void JouerLaRemise(EtatDuMatch etat, IReadOnlyList<Intention> intentions, List<Evenement> evenements)
    {
        if (_attente?.Tireur is not JoueurSurLeTerrain tireur || _mort == null) return;
        if (!ReferenceEquals(_mort.Porteur, tireur)) return;
        if (tireur.X != _attente.X || tireur.Y != _attente.Y) return;
        if (etat.Pas - _attente.Pas < _remiseDelai) return;
        if (_attente.Sorte == CoupDEnvoi && !EngagementPermis(etat, _attente.Equipe, intentions)) return;
        // Lot 15 : le penalty attend que chacun soit dehors (R202, 3) ; une remise à plan attend ses joueurs placés (R205, R208).
        if (!RemisePermiseParLeLot15(etat, tireur, intentions)) return;
        evenements.Add(LigneDeRemise(etat, tireur, _attente.Sorte));
        _remiseAJouer = new RemiseAJouer(_attente.Sorte, tireur) { DeFaute = _attente.DeFaute };
        _attente = null;
        _mort = null;
        // L'équipe a déjà la possession depuis le ballon mort : aucune ligne « possession » ici.
        Obtenir(etat, tireur, "remise", evenements);
    }

    /// <summary>La marge de R95 sur les distances de l'engagement : un millionième de mètre. Une constante de calcul, pas une valeur d'équilibrage.</summary>
    public const double MargeDeLEngagement = 1e-6;

    /// <summary>
    /// R95, point 3 : la condition du coup d'envoi (demande de Raphaël : « l'équipe engage avant que l'équipe
    /// ayant marqué se soit replacée »). Chaque joueur qui décide est dans sa propre moitié (la ligne médiane
    /// compte pour les deux camps) ; chaque joueur qui décide de l'équipe qui n'engage pas est hors du rond
    /// central. Un joueur figé ou déplacé par une situation de test ne compte pas. Positions d'après
    /// l'opération 4, comme les autres conditions de R67.
    /// </summary>
    private bool EngagementPermis(EtatDuMatch etat, string? equipeQuiEngage, IReadOnlyList<Intention> intentions)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
        {
            JoueurSurLeTerrain j = etat.Joueurs[i];
            if (!Decide(intentions[i])) continue;
            if (U(etat, j.Equipe, j.X) > etat.Longueur / 2.0 + MargeDeLEngagement) return false;
            if (j.Equipe != equipeQuiEngage && Distance(j.X, j.Y, 0.0, 0.0) < _rayonDuRond - MargeDeLEngagement) return false;
        }
        return true;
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
        _mort = null;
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
        _mort = null;
        // Vide au coup d'envoi d'une période : « perdue_par » ne nomme personne.
        _dernierPorteurDeA = null;
        _dernierPorteurDeB = null;
        DonnerLaPossession(etat, engagement, evenements, toujoursEcrire: true);
        JoueurSurLeTerrain? tireur = ChoisirLeTireur(etat.Joueurs.Select(j => (j, j.X, j.Y)), "coup_d_envoi", engagement, 0.0, 0.0);
        if (tireur == null)
        {
            _mort = new CourseDuBallonMort();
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

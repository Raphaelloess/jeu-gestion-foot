using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// LOT DE CORRECTIONS DU DIAGNOSTIC du 2026-12-21 (R158 à R163 ; spécification
/// specs/moteur-de-match/08-lot-de-corrections-du-diagnostic.md), TOUTES ÉTEINTES PAR DÉFAUT, un interrupteur par règle
/// (<see cref="CorrectionsDuDiagnostic"/>). Éteintes, aucune ne se calcule : les empreintes sont celles d'avant, au bit près.
///
/// COMPORTEMENTS RÉELS REPRODUITS (section 1 de la spécification, fiches de la Recherche citées là) :
/// - R158 (X1) : le tireur voit le gardien et sa taille, pas ses réflexes : il juge l'arrêt « entre le plus lent et le
///   plus vif ». Calculée dans ModeleDuTir (la lecture ESTIMÉE des sommes) ; la Physique garde la lecture exacte.
/// - R159 (X2) : la frappe forte monte. Dans ModeleDuTir.Trajectoire (une seule fonction pour la Décision et la Physique).
/// - R160 (X3) : « le dernier défenseur doit engager », étendu à « quelqu'un doit sortir » : quand la ligne de R151 ne
///   peut plus reculer (bord de la surface), le premier défenseur non dépassé qui peut se placer entre le porteur libre
///   et le but sort et le cadre (rang 3 de R115, cas (f) de désignation) ; la ligne tient à 16,5 m pendant qu'il ferme.
/// - R161 (X4) : celui qui est sorti garde la sortie (« sortir avec l'intention de revenir », « l'hésitation coûte ») :
///   il n'est relevé que s'il ne peut plus être désigné, s'il est dépassé, si R123 le rappelle sur sa ligne, ou si un
///   partenaire arrive nettement plus tôt (« designation.marge_relais »). R123 se lit sur la ligne TENUE (u_M avant R151).
///   SORTIE DU GROUPE DU LOT le 2026-12-21 (l'option --avec-corrections-du-diagnostic ne l'allume plus ; elle a la sienne,
///   --avec-sortie-gardee) : codée à la lettre, elle ne tient pas son critère (allers-retours d'environ 72 à 1043 par
///   match). Cause : au point 4, un désigné dépassé est remplacé par « le choix de R115, lui exclu » ; quand tous les
///   candidats sont derrière le porteur, ce choix est un autre dépassé, relevé au pas suivant (1086 remplacements
///   dépassé → dépassé par match). À récrire par la conception ; le code reste tel quel pour pouvoir la remesurer.
/// - R162 (X5) : le gardien lit le tireur et part avant la frappe. Le tirage est dans la Physique (TirEtGardien.cs) ; la
///   chance exacte et la chance estimée sont dans ModeleDuTir.
/// - R163 (X6) : le gardien s'avance jusqu'à ce que son plongeon couvre l'angle du tireur, sans quitter sa surface de but
///   (LeGardienSePlace.cs).
///
/// MÉMOIRE : aucune pour les règles (tout se relit sur la photo, y compris le désigné en place). LE HASARD : aucun tirage
/// dans la Décision (celui de R162 est sur le flux « physique »). AUCUN RÉGLAGE TACTIQUE NOUVEAU : « effort_pressing »
/// garde son effet sur les rangs 1 et 2 ; le rang 3 ne le lit pas (c'est sa raison d'être : près de la surface, même au
/// cran 1, quelqu'un ferme un porteur libre).
///
/// LECTURES RETENUES, SIGNALÉES DANS LE RAPPORT DE LIVRAISON :
/// - R160, 3 : la spécification dit à la fois « comme tout désigné (R76) » et « sa cible n'est jamais le ballon ». La
///   lecture tranchée sur source de sa section 1 (« le défenseur qui ferme vise le point côté but (K), pas le ballon »)
///   est appliquée : une désignation de RANG 3 enregistre l'option « cadrage », sans calculer les trois notes de R76.
/// - R161, 2 : « au test du cas (e) relu » se lit à chaque pas ; le rang de D n'y est plus lu (point 3) : le test du pas
///   est « (ii), (iii) ou (iv) ». R161 ne joue qu'avec R115 ; elle passe avant la retouche du va-et-vient si les deux
///   sont allumées.
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    /// <summary>Les six interrupteurs du lot, tous éteints dans le jeu (le moteur les règle : MoteurAgents). R158, R159 et R162 se règlent dans le modèle du tir.</summary>
    public InterrupteursDesCorrectionsDuDiagnostic CorrectionsDuDiagnostic
    {
        get => _correctionsDuDiagnostic;
        init
        {
            _correctionsDuDiagnostic = value;
            value.Regler(_modeleDuTir);
        }
    }

    private readonly InterrupteursDesCorrectionsDuDiagnostic _correctionsDuDiagnostic = InterrupteursDesCorrectionsDuDiagnostic.Eteints;

    /// <summary>Les compteurs hors journal « Corrections du diagnostic (R158 à R163) » de ce match, partagés avec la Physique. Ils ne changent rien au match.</summary>
    public CompteursDesCorrectionsDuDiagnostic CompteursDesCorrectionsDuDiagnostic { get; init; } = new();

    // « designation.marge_relais » (R161), en pas, demandée au fichier de réglages, règle allumée ou non.
    private long _margeRelais;

    private void DemanderLesReglagesDesCorrectionsDuDiagnostic(LecteurDeReglages reglages)
    {
        double marge = reglages.Demander("designation.marge_relais");
        if (!(marge >= 0.0) || marge != Maths.Arrondir(marge))
            throw LecteurDeReglages.MauvaisReglage("designation.marge_relais", "un nombre entier de pas, positif ou nul (0 : le plus tôt arrivé reprend la sortie)");
        _margeRelais = Maths.Arrondir(marge);
    }

    /// <summary>R161 joue : son interrupteur, et R115 (elle en retouche les cas (d) et (e)).</summary>
    private bool SortieGardee => _correctionsDuDiagnostic.SortieGardee && !AccesAuPointEteint;

    // ------------------------------------------------------------------ R160 : le porteur libre est fermé avant la surface

    /// <summary>
    /// R160, la condition, lue sur la photo : un joueur de champ adverse TIENT le ballon en jeu, il est libre (R151 : aucun
    /// joueur de champ de l'équipe à « pression.rayon » ou moins) et il est à 16,5 m + « ligne.ecart_recul » ou moins de la
    /// ligne de but de l'équipe (là où la ligne de R151 atteint son plancher). Se calcule règle allumée ou non (compteur (b)).
    /// </summary>
    public bool PorteurLibrePresDeLaSurface(PhotoDeLInstant photo, string equipe, JoueurVu porteur)
    {
        Equipe e = Trouver(equipe);
        if (porteur.EstGardien || AdversaireQuiTientLeBallon(photo, e) is not JoueurVu p || p.Numero != porteur.Numero) return false;
        if (!(U(photo.SensDe(equipe), porteur.X) <= ProfondeurDeLaSurface + _ecartRecul)) return false;
        return PorteurLibre(photo, e, porteur);
    }

    /// <summary>
    /// R160, 1, le rang 3 de R115, quand les rangs 1 et 2 sont vides et que la condition est vraie : parmi les joueurs de
    /// champ qui peuvent être désignés (R75), NON DÉPASSÉS, sans rayon de sortie, sans R119 ni R123, sur la mesure de R115 :
    /// le plus petit k ; à égalité, le désigné en place, puis la plus courte course, puis le plus petit numéro. Un candidat
    /// dont la mesure n'aboutit jamais n'est pas retenu. Rien si personne.
    /// </summary>
    private JoueurVu? ChoixDeRang3(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, int? enPlace, int? exclu)
    {
        if (!_correctionsDuDiagnostic.FermetureDuPorteurLibre || !PorteurLibrePresDeLaSurface(photo, equipe, porteur)) return null;
        JoueurVu? retenu = null;
        long kRetenu = long.MaxValue;
        double courseRetenue = double.PositiveInfinity;
        // La photo range les joueurs par numéro croissant : un ex aequo parfait garde le plus petit numéro.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == exclu || !PeutEtreDesigne(j, pasJoue) || EstDepasse(photo, j, porteur)) continue;
            if (AccesMemorise(photo, j, porteur) is not AccesAuPointDeCadrage a) continue;
            bool mieux;
            if (retenu == null) mieux = true;
            else if (a.Pas != kRetenu) mieux = a.Pas < kRetenu;
            else if ((j.Numero == enPlace) != (retenu.Numero == enPlace)) mieux = j.Numero == enPlace;
            else mieux = a.Course < courseRetenue;
            if (!mieux) continue;
            retenu = j;
            kRetenu = a.Pas;
            courseRetenue = a.Course;
        }
        return retenu;
    }

    /// <summary>
    /// R160, 2, le cas (f) : la condition est vraie et la désignation en place ne retient aucun défenseur sur ce porteur :
    /// une désignation est faite (rang 1, 2, sinon 3). Si personne n'est trouvé, rien n'est annoncé et le compte de
    /// « defense.periode » ne repart pas (comme R126, 2) : rend faux, et la suite des cas se lit comme sans la règle.
    /// </summary>
    private bool CasF(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant, long pasJoue, out DesignationVue? faite)
    {
        faite = null;
        if (!_correctionsDuDiagnostic.FermetureDuPorteurLibre || AccesAuPointEteint || avant.NumeroDuDefenseur != null) return false;
        if (!PorteurLibrePresDeLaSurface(photo, equipe, porteur)) return false;
        _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
        (JoueurVu? retenu, int rang) = ChoixDeR115(photo, equipe, porteur, pasJoue, null);
        if (retenu == null)
        {
            // Personne : rien n'est annoncé, rien n'est compté (la désignation de période, si elle tombe à ce pas, comptera).
            _ecarteParLaProfondeur = _ecarteFauteDeCouverture = false;
            return false;
        }
        CompterLeRang(equipe, rang);
        CompterLesEcarts(false);
        faite = OptionSelonLeRang(photo, porteur, pasJoue, retenu, rang);
        return true;
    }

    /// <summary>Compteurs (d) de R115 et (b) du lot, à une désignation faite : son rang, quand il n'est pas le rang 1.</summary>
    private void CompterLeRang(string equipe, int rang)
    {
        if (rang == 2) CompteursDeLaDesignation.DesignationsAuRang2[Rang(equipe)]++;
        if (rang == 3) CompteursDesCorrectionsDuDiagnostic.DesignationsDeRang3++;
    }

    /// <summary>
    /// R160, 3 : l'option d'une désignation selon son rang. Rangs 1 et 2 : R98 ou R76, comme avant. Rang 3 : « cadrage »
    /// (il vise le point côté but, jamais le ballon ; lecture tranchée sur source, section 1 de la spécification), sans
    /// partenaire X ; R98, R152, R120 et R124 font ensuite sa cible et son allure comme pour tout désigné qui cadre.
    /// </summary>
    private DesignationVue OptionSelonLeRang(PhotoDeLInstant photo, JoueurVu porteur, long pasJoue, JoueurVu? retenu, int rang) =>
        rang == 3 && retenu != null
            ? new DesignationVue(pasJoue, porteur.Numero, retenu.Numero, DesignationDuDefenseur.Cadrage, null)
            : OptionDuDesigne(photo, porteur, pasJoue, retenu);

    // ------------------------------------------------------------------ R161 : le sortant garde la sortie
    // (hors du groupe du lot depuis le 2026-12-21, critère non tenu : voir l'en-tête ; rien n'est changé dans ce code.)

    /// <summary>R161, 2 (iv) : « k_J + designation.marge_relais ≤ k_D », k_D infini si D n'atteint jamais son point (mesures de R115, sur K).</summary>
    private bool ArriveNettementPlusTot(PhotoDeLInstant photo, JoueurVu j, JoueurVu d, JoueurVu porteur)
    {
        if (AccesMemorise(photo, j, porteur) is not AccesAuPointDeCadrage aj) return false;
        return AccesMemorise(photo, d, porteur) is not AccesAuPointDeCadrage ad || aj.Pas + _margeRelais <= ad.Pas;
    }

    /// <summary>
    /// R161, 2 (iv) et 4 : parmi les AUTRES joueurs qui peuvent être désignés, de rang 1 (rayon nu) et retenus par R119 et
    /// R123, ceux qui arrivent nettement plus tôt que D ; le plus petit k, puis la plus courte course, puis le plus petit
    /// numéro. Rien si aucun.
    /// </summary>
    private JoueurVu? NettementMieuxPlace(PhotoDeLInstant photo, string equipe, JoueurVu porteur, JoueurVu d, long pasJoue)
    {
        JoueurVu? retenu = null;
        long kRetenu = long.MaxValue;
        double courseRetenue = double.PositiveInfinity;
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == d.Numero || !PeutEtreDesigne(j, pasJoue)) continue;
            if (RangFiltre(photo, j, porteur) != 1 || !ArriveNettementPlusTot(photo, j, d, porteur)) continue;
            AccesAuPointDeCadrage a = AccesMemorise(photo, j, porteur)!.Value;
            if (retenu != null && (a.Pas > kRetenu || (a.Pas == kRetenu && a.Course >= courseRetenue))) continue;
            retenu = j;
            kRetenu = a.Pas;
            courseRetenue = a.Course;
        }
        return retenu;
    }

    /// <summary>
    /// R161, 2 à 4, à chaque pas où un désigné D est en place sur le même porteur (il a passé le test du cas (c), le cas
    /// (i)) : D est-il relevé ? (ii) il est dépassé ; (iii) membre de la ligne, hors zone, R123 l'écarte (u_L = la ligne
    /// tenue) ; (iv) un autre arrive nettement plus tôt. Rend vrai avec la désignation de remplacement : (ii) et (iii), le
    /// choix de R115 (rang 3 compris), D exclu ; (iv), le mieux placé. Faux : D garde la sortie, son rang et R119 ne sont
    /// pas lus.
    /// </summary>
    private bool SortantReleve(PhotoDeLInstant photo, string equipe, JoueurVu porteur, DesignationVue avant, long pasJoue, out DesignationVue? remplacement)
    {
        remplacement = null;
        if (avant.NumeroDuDefenseur is not int n || Chercher(photo, equipe, n) is not JoueurVu d) return false;
        if (EstDepasse(photo, d, porteur) || EcartDeLaSortie(photo, d, porteur) == 'p')
        {
            remplacement = DesignationDeR115(photo, equipe, porteur, pasJoue, n, exclu: n);
            return true;
        }
        if (NettementMieuxPlace(photo, equipe, porteur, d, pasJoue) is not JoueurVu j) return false;
        remplacement = OptionDuDesigne(photo, porteur, pasJoue, j);
        return true;
    }

    /// <summary>
    /// R161, 3, à une désignation de période : le désigné en place D, que le test du pas n'a pas relevé, est redésigné comme
    /// aujourd'hui (le compte repart, R76 refait l'option) ; sans désigné en place, le choix d'une première désignation.
    /// </summary>
    private DesignationVue PeriodeAvecSortieGardee(PhotoDeLInstant photo, string equipe, JoueurVu porteur, long pasJoue, DesignationVue avant) =>
        avant.NumeroDuDefenseur is int n && Chercher(photo, equipe, n) is JoueurVu d
            ? OptionDuDesigne(photo, porteur, pasJoue, d)
            : DesignationDeR115(photo, equipe, porteur, pasJoue, avant.NumeroDuDefenseur, memePorteur: true);

    // ------------------------------------------------------------------ compteur (a) : la cause d'un changement de désigné

    /// <summary>
    /// Compteur (a), hors journal : la cause du changement de désigné « quitte » → « nouveau » sur le même porteur, lue sur
    /// la photo du pas avec les mesures que la règle en vigueur a faites. Une seule cause, cherchée dans cet ordre : pendant
    /// une passe (R126) ; (c) ; dépassé ; R123 ; un autre nettement mieux placé (la marge de R161, mesurée même règle
    /// éteinte) ; puis, R161 éteinte seulement, R119, rang perdu à une période, cas (e), devancé de peu à une période.
    /// « cas » : le cas de désignation ('c', 'e', 'd' ou 't'). Ne change aucun choix.
    /// </summary>
    private void NommerLaCauseDuChangement(PhotoDeLInstant photo, string equipe, JoueurVu? porteur, int quitte, int nouveau, DesignationVue? avant, char cas, long pasJoue)
    {
        CompteursDesCorrectionsDuDiagnostic c = CompteursDesCorrectionsDuDiagnostic;
        JoueurVu? d = Chercher(photo, equipe, quitte), j = Chercher(photo, equipe, nouveau);
        bool depasse = porteur != null && d != null && EstDepasse(photo, d, porteur);
        if (depasse)
        {
            c.ChangementsDUnDepasse++;
            if (j != null && EstDepasse(photo, j, porteur!)) c.ChangementsDUnDepasseVersUnDepasse++;
        }
        if (d != null && j != null && SontVoisinsDansLaLigne(photo, d, j))
        {
            c.ChangementsEntreVoisins++;
            if (pasJoue - CompteursDeLaDesignation.PasDuDesigneSuivi[Rang(equipe)] <= CompteursDesCorrectionsDuDiagnostic.PasDUnEchangeRapide) c.EchangesRapidesEntreVoisins++;
        }
        c.NoterLeChangement(Cause());

        string Cause()
        {
            if (cas == 't') return CompteursDesCorrectionsDuDiagnostic.CauseEnVol;
            if (cas == 'c') return CompteursDesCorrectionsDuDiagnostic.CauseC;
            if (porteur == null || d == null || j == null) return CompteursDesCorrectionsDuDiagnostic.CauseAutre;
            if (depasse) return CompteursDesCorrectionsDuDiagnostic.CauseDepasse;
            char ecart = EcartDeLaSortie(photo, d, porteur);
            if (ecart == 'p') return CompteursDesCorrectionsDuDiagnostic.CauseR123;
            if (!AccesAuPointEteint && RangFiltre(photo, j, porteur) == 1 && ArriveNettementPlusTot(photo, j, d, porteur))
                return CompteursDesCorrectionsDuDiagnostic.CauseMieuxPlace;
            if (SortieGardee || AccesAuPointEteint) return CompteursDesCorrectionsDuDiagnostic.CauseAutre;
            // R128 : allumée, R119 n'écarte plus le désigné en place.
            if (ecart == 'c' && !AvecSortantEngage) return CompteursDesCorrectionsDuDiagnostic.CauseR119;
            if (cas == 'e') return CompteursDesCorrectionsDuDiagnostic.CauseCasE;
            if (cas == 'd')
                return RangDeR115(photo, d, porteur, avant, enPlace: true) != 1
                    ? CompteursDesCorrectionsDuDiagnostic.CauseRangPerdu
                    : CompteursDesCorrectionsDuDiagnostic.CauseDevanceDePeu;
            return CompteursDesCorrectionsDuDiagnostic.CauseAutre;
        }
    }

    /// <summary>
    /// Compteur (a) : deux membres de la ligne défensive de la même équipe sont « voisins » si aucun autre membre de la
    /// ligne présent sur la photo n'a sa largeur strictement entre les leurs. Une mesure, jamais lue par une règle.
    /// </summary>
    private bool SontVoisinsDansLaLigne(PhotoDeLInstant photo, JoueurVu a, JoueurVu b)
    {
        if (!EstMembreDeLaLigne(a) || !EstMembreDeLaLigne(b)) return false;
        double bas = a.Y < b.Y ? a.Y : b.Y, haut = a.Y < b.Y ? b.Y : a.Y;
        foreach (JoueurVu q in photo.Joueurs)
            if (q.Equipe == a.Equipe && q.Numero != a.Numero && q.Numero != b.Numero && EstMembreDeLaLigne(q) && q.Y > bas && q.Y < haut) return false;
        return true;
    }

    // ------------------------------------------------------------------ compteur (b), une fois par pas

    // Pour le compteur (b) seulement, jamais lu par une règle : par équipe, le porteur libre près de la surface au pas d'avant.
    private readonly int?[] _porteurLibreDAvant = new int?[2];

    /// <summary>
    /// Compteur (b), une fois par pas, règle allumée ou non : les pas où la condition de R160 est vraie ; et, au premier pas
    /// où un porteur qui la remplissait cesse d'être libre en gardant le ballon, sa distance à la ligne de but.
    /// </summary>
    private void CompterLesCorrectionsDuDiagnostic(PhotoDeLInstant photo)
    {
        CompteursDesCorrectionsDuDiagnostic c = CompteursDesCorrectionsDuDiagnostic;
        c.Regles = _correctionsDuDiagnostic;
        foreach (Equipe e in _equipes)
        {
            int r = Rang(e.Nom);
            int? avant = _porteurLibreDAvant[r];
            _porteurLibreDAvant[r] = null;
            if (AdversaireQuiTientLeBallon(photo, e) is not JoueurVu p || p.EstGardien) continue;
            if (PorteurLibrePresDeLaSurface(photo, e.Nom, p))
            {
                c.PasAvecUnPorteurLibrePresDeLaSurface++;
                _porteurLibreDAvant[r] = p.Numero;
            }
            else if (avant == p.Numero && !PorteurLibre(photo, e, p))
            {
                double up = U(photo.SensDe(e.Nom), p.X);
                c.PorteursFermes++;
                c.SommeDesDistancesALaFermeture += up;
                if (up <= ProfondeurDeLaSurface) c.PorteursFermesDansLaSurface++;
            }
        }
    }
}

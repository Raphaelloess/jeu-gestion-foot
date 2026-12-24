using Jeu.Match.Agents.Etat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Decision;

/// <summary>
/// Lot 14 « fermer le tireur » du 2026-12-22 (R198, R199, R201 ; spécification
/// specs/moteur-de-match/14-lot-fermer-le-tireur.md), côté Décision. TOUTES ÉTEINTES DANS LE JEU : un interrupteur par règle
/// (<see cref="InterrupteursDuLot14"/>), éteint = le code d'avant, au bit près. AUCUNE valeur de réglage nouvelle : le lot
/// réemploie « axe.distance_danger », « ligne.ecart_recul », « pression.rayon » et « placement.allure_base ».
///
/// COMPORTEMENTS RÉELS REPRODUITS (spécification, section 2) : le bloc se déplace et le défenseur sort pendant que le ballon
/// voyage (fiche recherche/tactique/08, A3, A9) ; les défenseurs restent entre l'attaquant et le but (G1, G4) ; le plus
/// proche vient fermer l'espace (G1, T1) ; dépassés, les joueurs reviennent en sprintant pour marquer, couvrir et défendre
/// leur but (C1, C3). Aucun chiffre n'est visé. SANS SOURCE : L14-1 (personne ne perd de temps de réaction pour lire
/// l'arrivée), L14-2 (le seuil de 24,5 m et l'ordre « premier arrivé »), L14-4 (la moitié de terrain, l'écart entre crans).
///
/// Où chaque règle est écrite :
/// - R198, la défense se place où la passe arrive : ce fichier (<see cref="ArriveeLue"/>), lue par la zone de danger
///   (ProtegerLAxe.cs, Zone), le ballon du bloc (DefenseCollective.cs, BallonQuiGlisse, dans les cibles du pas comme dans
///   UDeLaLigne de SortirOuTenir.cs), le recul de la ligne (LigneQuiRecule) et les menaces (PrendreLesMenaces, Prendre) ;
/// - R199, près du but, le premier arrivé sort dès la frappe : ce fichier (<see cref="PremierArrive"/>), appelé par
///   ChoixEnVol et DesignerEnVol (PresserSurLaPasse.cs) ; R156 (la défense projetée du porteur) passe par ChoixEnVol ;
/// - R201, les dépassés reviennent en courant : ce fichier (<see cref="AllureDuRetourDefensif"/>), appelé par les cibles
///   du pas après R107 ;
/// - R200 (on gêne le tireur de face) est dans ModeleDuTir.cs : la Décision la lit par son modèle du tir, pour la chance
///   que le porteur estime.
///
/// HASARD : aucun tirage. MÉMOIRE : aucune pour les règles (tout se relit sur la photo et sur la désignation en place) ; les
/// compteurs, eux, retiennent d'un pas à l'autre la passe en vol. MIROIR : tout est écrit dans le repère de l'équipe qui défend.
///
/// LECTURES SIGNALÉES AU RAPPORT (la spécification ne les tranche pas mot pour mot) :
/// - R198, 4 : « un désigné sort sur lui » se lit sur la désignation du pas (un défenseur désigné sur le receveur R) ;
/// - R199, 4 : « garder » vaut dès que R199 joue (W près du but), que le désigné ait été choisi par R199 ou par R126 ;
/// - R199, 5 : « retenu au sens de R126 » est le test entier de R126, 1 (à temps, à portée, non écarté) ; en zone de danger
///   entrée de toute la marge (h = 1), R98 garde « cadrer » sans drapeau, comme pour R126 ;
/// - R201 : « ballon en jeu » est le test de R107 (le ballon n'est pas mort) ; « l'allure de R28 » est celle que R28 donne
///   au joueur à ce pas pour sa cible finale (1 au-delà de « placement.distance_sprint »).
/// </summary>
public sealed partial class DecisionDesJoueurs
{
    private readonly InterrupteursDuLot14 _lot14 = InterrupteursDuLot14.Eteints;

    /// <summary>Les interrupteurs du lot 14, tels que le moteur les règle. Tous éteints dans le jeu. R200 règle le modèle du tir de la Décision.</summary>
    public InterrupteursDuLot14 Lot14
    {
        get => _lot14;
        init
        {
            _lot14 = value;
            value.Regler(_modeleDuTir);
        }
    }

    /// <summary>Les compteurs hors journal du lot (le même objet que celui de la Physique, si le moteur le donne).</summary>
    public CompteursDuLot14 CompteursDuLot14 { get; init; } = new();

    // ------------------------------------------------------------------ R198 : la défense se place où la passe arrive

    /// <summary>
    /// R198 : la passe attendue dont l'équipe « equipe » lit le point d'arrivée W à la place du ballon, ou rien. Elle joue si
    /// son interrupteur est allumé, que R97 existe (« axe.distance_danger » > 0, protection de l'axe non éteinte), qu'il y a
    /// une passe attendue pour cette équipe et que W est à « axe.distance_danger » ou moins du centre de son but. Une passe
    /// en retrait hors de la zone, une passe déviée, coupée ou contrôlée, une passe lobée ou un centre : rien, on lit le ballon.
    /// </summary>
    private PasseAttendue? ArriveeLue(PhotoDeLInstant photo, string equipe)
    {
        if (!_lot14.DefenseQuiLitLArrivee || SansProtectionDeLAxe || _axe.DistanceDanger <= 0.0) return null;
        if (LaPasseAttendue(photo) is not PasseAttendue p || p.EquipeQuiDefend != equipe) return null;
        int sens = photo.SensDe(equipe);
        return Distance(U(sens, p.Wx), V(sens, p.Wy), 0.0, 0.0) <= _axe.DistanceDanger ? p : null;
    }

    /// <summary>L'équipe qui attaque dans ce sens sur cette photo (les deux équipes attaquent toujours en sens opposés).</summary>
    private static string EquipeDeSens(PhotoDeLInstant photo, int sens) => photo.SensDe("A") == sens ? "A" : "B";

    /// <summary>
    /// R198, 4 : le receveur de la passe dont l'arrivée est lue n'est plus à garder si un défenseur désigné sort sur lui (il
    /// est déjà pris). Rend son numéro, ou rien (règle éteinte, pas d'arrivée lue, ou personne de désigné sur lui).
    /// </summary>
    private int? ReceveurDejaPris(PhotoDeLInstant photo, Equipe e) =>
        ArriveeLue(photo, e.Nom) is PasseAttendue p && _designationsDuPas[Rang(e.Nom)] is DesignationVue d
        && d.NumeroDuDefenseur != null && d.NumeroDuPorteurVu == p.Receveur.Numero
        && (!Lot16.ReceveurGarde || LeDesigneEstDansLeTriangle(photo, e, p, d.NumeroDuDefenseur.Value))
            ? p.Receveur.Numero
            : null;

    /// <summary>R215 : le désigné qui sort sur le receveur est entre W et son but (dans le triangle de W et des poteaux), sur la photo.</summary>
    private bool LeDesigneEstDansLeTriangle(PhotoDeLInstant photo, Equipe e, PasseAttendue p, int numeroDuDesigne)
    {
        double butX = -photo.SensDe(e.Nom) * _longueur / 2.0;
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == e.Nom && j.Numero == numeroDuDesigne) return DansLeTriangleDuBut(p.Wx, p.Wy, butX, j.X, j.Y);
        return false;
    }

    // ------------------------------------------------------------------ R199 : près du but, le premier arrivé sort dès la frappe

    /// <summary>« Près du but » (notations de la spécification) : le u de W, dans le repère de l'équipe qui défend, à 16,5 m + « ligne.ecart_recul » ou moins : le seuil de R160.</summary>
    private bool ArrivePresDuBut(PhotoDeLInstant photo, PasseAttendue p) =>
        U(photo.SensDe(p.EquipeQuiDefend), p.Wx) <= ProfondeurDeLaSurface + _ecartRecul;

    /// <summary>R199 joue pour cette passe : son interrupteur, avec R126 (sans elle, sans effet), et W près du but.</summary>
    private bool FermetureDesLaFrappe(PhotoDeLInstant photo, PasseAttendue p) =>
        _lot14.FermetureDesLaFrappe && AvecPressionSurLaPasse && ArrivePresDuBut(photo, p);

    /// <summary>
    /// R199, 1 : J est-il candidat ? Il peut être désigné (R75), il n'est pas dépassé par R* (R106), et la mesure de R115 sur
    /// R* aboutit. Ni « à temps », ni rayon de sortie, ni R119, ni R123 : les conditions du rang 3 de R160.
    /// </summary>
    private AccesAuPointDeCadrage? CandidatDeR199(PhotoDeLInstant photo, JoueurVu j, PasseAttendue p, long pasJoue) =>
        PeutEtreDesigne(j, pasJoue) && !EstDepasse(photo, j, p.Attendu) ? AccesMemorise(photo, j, p.Attendu) : null;

    /// <summary>
    /// R199, 1 et 2 : parmi les candidats (sauf « exclu »), le plus petit k ; à égalité, la plus courte course, puis le plus
    /// petit numéro. Rien s'il n'y a aucun candidat : R126 choisit alors comme avant (R199, 3).
    /// </summary>
    private JoueurVu? PremierArrive(PhotoDeLInstant photo, string equipe, PasseAttendue p, long pasJoue, int? exclu)
    {
        JoueurVu? premier = null;
        long kMin = long.MaxValue;
        double courseMin = double.PositiveInfinity;
        // La photo range les joueurs par numéro croissant : une égalité parfaite garde le plus petit numéro.
        foreach (JoueurVu j in photo.Joueurs)
        {
            if (j.Equipe != equipe || j.Numero == exclu) continue;
            if (CandidatDeR199(photo, j, p, pasJoue) is not AccesAuPointDeCadrage a) continue;
            if (a.Pas < kMin || (a.Pas == kMin && a.Course < courseMin)) { premier = j; kMin = a.Pas; courseMin = a.Course; }
        }
        return premier;
    }

    /// <summary>R199, 4 : un autre joueur que « sauf » est candidat (non dépassé, mesurable).</summary>
    private bool UnAutreCandidatDeR199(PhotoDeLInstant photo, string equipe, PasseAttendue p, long pasJoue, int sauf)
    {
        foreach (JoueurVu j in photo.Joueurs)
            if (j.Equipe == equipe && j.Numero != sauf && CandidatDeR199(photo, j, p, pasJoue) != null) return true;
        return false;
    }

    /// <summary>Compteur (f) : vrai si le dernier appel de ChoixEnVol a rendu le choix de R199 (jamais lu par une règle).</summary>
    private bool _choixParR199;

    // ------------------------------------------------------------------ R201 : les dépassés reviennent en courant

    /// <summary>
    /// R201, après R107 : l'allure du retour défensif de ce joueur de champ hors de la ligne, ou rien si la règle ne joue pas
    /// pour lui (les conditions 1 à 4). « cu » : le u de sa cible finale ; « allureDeR28 » : celle que R28 lui donne à ce
    /// pas. L'appelant vérifie que son équipe est sans ballon, hors mise en place, ballon pas mort ; il ne prend cette allure
    /// que si elle dépasse celle que le joueur a (R201, 5), et ne la prend que règle allumée (éteinte : le compteur (g) seul).
    /// </summary>
    private double? AllureDuRetourDefensif(PhotoDeLInstant photo, Equipe e, CibleEnCours c, int sens, double cu, double allureDeR28)
    {
        if (CompensationEteinte || c.MembreDeLaLigne) return null;
        JoueurVu j = c.Joueur;
        long pasJoue = photo.Pas + 1;
        // 1. Il décide et il est libre : les conditions de R107.
        if (_sansDecision.Contains((j.Equipe, j.Numero)) || EstElimine(j, pasJoue) || EstLeDefenseurDesigne(j)) return null;
        if (j.Motif == MotifInterception || j.Motif == MotifBallonLibre) return null;
        if (!SansTacleNiDribble && RetourTient(photo, j)) return null;
        // 4. Le ballon lu est W si R198 joue ; la condition 2 lit le même.
        double ub = ArriveeLue(photo, e.Nom) is PasseAttendue p ? U(sens, p.Wx) : U(sens, photo.Ballon.X);
        // 2. Le ballon est dans la moitié de terrain de son équipe.
        if (ub > _longueur / 2.0) return null;
        // 3. Plus haut que le ballon (borne exclue), et sa place est derrière le ballon (borne comprise).
        if (!(U(sens, j.X) > ub && cu <= ub)) return null;
        // 5. min(1 ; allure de R28 + (1 − « placement.allure_base »)).
        double allure = allureDeR28 + (1.0 - _r.AllureBase);
        return allure < 1.0 ? allure : 1.0;
    }

    /// <summary>R201, compteur (g) : le nombre de joueurs pour qui la règle joue à ce pas (éteinte : jouerait), compté par le dernier calcul des cibles.</summary>
    private int _retoursDefensifsDuPas;

    // ------------------------------------------------------------------ les compteurs (c), (e), (f), (g), une fois par pas

    /// <summary>Compteurs (c) et (e) : ce que la Décision retient du vol d'une passe attendue, par équipe qui défend (jamais lu par une règle).</summary>
    private sealed class VolSuivi
    {
        public int Receveur;
        public long PasDeLaFrappe;
        public bool AvecUnDesigne, AvecUnCouvreur, SansNonDepasse, PresDuBut;
        public int Raison = -1;
        public int? Designe;
        public double Wx, Wy;
    }

    private readonly VolSuivi?[] _volSuivi = new VolSuivi?[2];

    /// <summary>
    /// Compteurs du lot 14 tenus par la Décision, sur la désignation et les cibles finales du pas, lot allumé ou non : le vol
    /// de chaque passe attendue (un désigné ? un couvreur ? sinon, ce qui manquait au choix de R126), son arrivée près du but
    /// (distance du désigné à K*, du couvreur à K, un corps dans le triangle vu de W), les joueurs-pas de R201 ; et, pour la
    /// Physique, les joueurs de champ hors de la ligne défensive. Ne change aucun choix. La passe attendue ne se lit que si
    /// elle se calcule déjà (R126 allumée, ou une règle du lot 13 ou du lot 14) : dans le jeu tel qu'il est réglé, rien de
    /// plus n'est calculé pour elle.
    /// </summary>
    private void CompterLeLot14(PhotoDeLInstant photo)
    {
        CompteursDuLot14 c = CompteursDuLot14;
        c.Regles = _lot14;
        c.JoueursPasDeRetourDefensif += _retoursDefensifsDuPas;
        bool passeLue = AvecPressionSurLaPasse || _lot13.UneRegleAllumee || _lot14.UneRegleAllumee;
        PasseAttendue? passe = passeLue ? LaPasseAttendue(photo) : null;
        long pasJoue = photo.Pas + 1;
        foreach (Equipe e in _equipes)
        {
            int r = Rang(e.Nom), sens = photo.SensDe(e.Nom);
            // (g), pour la Physique : les joueurs de champ hors de la ligne défensive, à ce pas.
            long horsLigne = 0;
            bool unCouvreur = false;
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || j.EstGardien) continue;
                if (j.Emplacement != null && !EstMembreDeLaLigne(j) && j.Numero is >= 0 and < 64) horsLigne |= 1L << j.Numero;
                if (i < _rolesDuPas.Length && _rolesDuPas[i] == RoleEnZone.Couvreur) unCouvreur = true;
            }
            c.HorsLigne[r] = horsLigne;
            c.PasDuHorsLigne[r] = photo.Pas;

            DesignationVue? d = _designationsDuPas[r];
            if (passe != null && passe.EquipeQuiDefend == e.Nom)
            {
                VolSuivi? vol = _volSuivi[r];
                if (vol == null || vol.Receveur != passe.Receveur.Numero || vol.PasDeLaFrappe != passe.PasDeLaFrappe)
                {
                    vol = _volSuivi[r] = new VolSuivi { Receveur = passe.Receveur.Numero, PasDeLaFrappe = passe.PasDeLaFrappe };
                    (vol.Raison, vol.SansNonDepasse) = CeQuiManqueAR126(photo, e.Nom, passe, pasJoue);
                }
                int? designe = d != null && d.NumeroDuPorteurVu == passe.Receveur.Numero ? d.NumeroDuDefenseur : null;
                vol.PresDuBut = ArrivePresDuBut(photo, passe);
                // (f) : un changement de désigné pendant un vol qui arrive près du but.
                if (vol.PresDuBut && vol.Designe is int avant && designe is int maintenant && avant != maintenant) c.ChangementsEnVolPresDuBut++;
                if (designe != null) { vol.AvecUnDesigne = true; vol.Designe = designe; }
                if (unCouvreur) vol.AvecUnCouvreur = true;
                vol.Wx = passe.Wx;
                vol.Wy = passe.Wy;
                continue;
            }
            if (_volSuivi[r] is not VolSuivi fini) continue;
            _volSuivi[r] = null;
            // La passe est arrivée si son receveur tient maintenant le ballon ; coupée, déviée, sortie ou mal contrôlée : rien.
            if (photo.Ballon.Etat != BallonSurLeTerrain.Tenu || photo.Ballon.EquipeDuPorteur == e.Nom || photo.Ballon.NumeroDuPorteur != fini.Receveur
                || photo.Obtention is not ObtentionVue obtention)
                continue;
            // (c), pour la Physique : ce vol, rattaché au pas de l'obtention (le tir qui suit le relira).
            c.ArriveeSuivie[r] = (obtention.Pas, fini.Receveur, fini.AvecUnDesigne, fini.AvecUnDesigne ? -1 : fini.Raison, fini.SansNonDepasse, fini.AvecUnCouvreur);
            if (!fini.PresDuBut) continue;

            // (e) : l'arrivée d'une passe près du but.
            c.ArriveesPresDuBut++;
            if (fini.AvecUnDesigne) c.ArriveesAvecUnDesigneEnVol++;
            else
            {
                if (fini.Raison is >= 0 and < CompteursDuLot14.Raisons) c.ArriveesSansDesigne[fini.Raison]++;
                if (fini.SansNonDepasse) c.ArriveesSansNonDepasse++;
            }
            double butX = -sens * _longueur / 2.0;
            if (d != null && d.NumeroDuPorteurVu == fini.Receveur && Chercher(photo, e.Nom, d.NumeroDuDefenseur) is JoueurVu sortant)
            {
                (double kx, double ky) = PointDeCadrage(fini.Wx, fini.Wy, butX);
                c.ArriveesAvecUnDesigne++;
                c.SommeDuDesigneAKEtoile += Maths.Arrondir(Distance(sortant.X, sortant.Y, kx, ky) * 100.0);
            }
            (double ku, double kv) = PointKDeLaZone(U(sens, fini.Wx), V(sens, fini.Wy));
            bool unCorps = false;
            for (int i = 0; i < photo.Joueurs.Count; i++)
            {
                JoueurVu j = photo.Joueurs[i];
                if (j.Equipe != e.Nom || j.EstGardien) continue;
                if (i < _rolesDuPas.Length && _rolesDuPas[i] == RoleEnZone.Couvreur)
                {
                    c.ArriveesAvecUnCouvreur++;
                    c.SommeDuCouvreurAK += Maths.Arrondir(Distance(U(sens, j.X), V(sens, j.Y), ku, kv) * 100.0);
                }
                if (DansLeTriangleDuBut(fini.Wx, fini.Wy, butX, j.X, j.Y)) unCorps = true;
            }
            if (unCorps) c.ArriveesAvecUnCorpsDansLeTriangle++;
        }
    }

    /// <summary>
    /// Compteur (c), au premier pas d'un vol : pourquoi R126 ne retient personne (voir <see cref="CompteursDuLot14.Raisons"/>),
    /// et s'il n'existe aucun joueur non dépassé mesurable (R199 ne trouverait personne non plus). Les mesures de R115, R119 et
    /// R123 sont gardées par photo : elles sont mises de côté le temps de ce calcul, puis remises (comme pour R156), pour
    /// qu'un compteur ne laisse rien derrière lui.
    /// </summary>
    private (int Raison, bool SansNonDepasse) CeQuiManqueAR126(PhotoDeLInstant photo, string equipe, PasseAttendue p, long pasJoue)
    {
        if (!AvecPressionSurLaPasse || AccesAuPointEteint) return (CompteursDuLot14.RaisonR126Eteinte, false);
        OublierSiNouvellePhoto(photo);
        var acces = _acces;
        var rang1 = _peutEtreDeRang1;
        var ecarts = _ecartsDeLaSortie;
        bool parLaProfondeur = _ecarteParLaProfondeur, fauteDeCouverture = _ecarteFauteDeCouverture;
        _acces = new();
        _peutEtreDeRang1 = new();
        _ecartsDeLaSortie = new();
        try
        {
            bool unCandidat = false, aTempsEtAPortee = false, aTemps = false, aPortee = false, nonDepasse = false;
            foreach (JoueurVu j in photo.Joueurs)
            {
                if (j.Equipe != equipe || !PeutEtreDesigne(j, pasJoue)) continue;
                unCandidat = true;
                CandidatEnVol m = MesurerEnVol(photo, j, p);
                if (m.ATemps && m.APortee) aTempsEtAPortee = true;
                if (m.ATemps) aTemps = true;
                if (m.APortee) aPortee = true;
                if (m.Mesure != null && !EstDepasse(photo, j, p.Attendu)) nonDepasse = true;
            }
            int raison = !unCandidat ? CompteursDuLot14.RaisonAucunCandidat
                : aTempsEtAPortee ? CompteursDuLot14.RaisonEcarte
                : aTemps ? CompteursDuLot14.RaisonHorsDuRayon
                : aPortee ? CompteursDuLot14.RaisonPasATemps
                : CompteursDuLot14.RaisonNiLUnNiLAutre;
            return (raison, !nonDepasse);
        }
        finally
        {
            _acces = acces;
            _peutEtreDeRang1 = rang1;
            _ecartsDeLaSortie = ecarts;
            _ecarteParLaProfondeur = parLaProfondeur;
            _ecarteFauteDeCouverture = fauteDeCouverture;
        }
    }

    /// <summary>
    /// Compteur (e) : le point (jx ; jy) est-il strictement dans le triangle « (tx ; ty) – les deux poteaux du but en butX » ?
    /// Le centre du joueur, sans rayon : la même lecture que le compteur (b) de la Physique.
    /// </summary>
    private static bool DansLeTriangleDuBut(double tx, double ty, double butX, double jx, double jy)
    {
        static double Croix(double ax, double ay, double bx, double by, double px, double py) => (bx - ax) * (py - ay) - (by - ay) * (px - ax);
        double c1 = Croix(tx, ty, butX, -DemiLargeurDuBut, jx, jy);
        double c2 = Croix(butX, -DemiLargeurDuBut, butX, DemiLargeurDuBut, jx, jy);
        double c3 = Croix(butX, DemiLargeurDuBut, tx, ty, jx, jy);
        return (c1 > 0.0 && c2 > 0.0 && c3 > 0.0) || (c1 < 0.0 && c2 < 0.0 && c3 < 0.0);
    }

    /// <summary>R5 : rien de ce que les compteurs retiennent ne passe d'une période à l'autre.</summary>
    private void OublierLeLot14()
    {
        _volSuivi[0] = null;
        _volSuivi[1] = null;
        _retoursDefensifsDuPas = 0;
    }
}

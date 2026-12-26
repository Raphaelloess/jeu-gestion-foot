using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Physique;

/// <summary>
/// Lot 36, R246 « le défenseur ne touche pas à coup sûr la passe qui file » (2026-12-26), ÉTEINTE PAR DÉFAUT (<see cref="InterrupteursDuLot36"/>) :
/// éteinte, le moteur redonne ses empreintes d'avant, au bit près.
///
/// CE QUE LA RÈGLE REPRODUIT. Le contact d'un joueur avec un ballon qui passe dans son rayon n'est pas certain : le joueur contrôle le ballon
/// à un TAUX (par seconde) tant que le ballon est à sa portée, donc sa chance de le toucher est 1 − exp(−taux × temps passé à sa portée).
/// Source : les modèles de contrôle du terrain (Spearman 2017-2018), tels que la fiche recherche/tactique/03-passes-coupees-en-route.md les
/// a lus (« Question 3 » : λ = 4,3 par seconde dans le code public lu, 3,99 chez Rios-Neto : les sources divergent ; niveau « probable »).
/// Le sens de l'expérience de laboratoire de la même fiche (« plus la passe est rapide, moins les défenseurs l'interceptent », 1.2 et 2.6) est dans
/// la formule (à 20 m/s le ballon ne reste que 0,1 s dans un rayon d'un mètre), mais la mesure du lot 36 ne le sépare pas du bruit : à longueur égale (15 à 25 m),
/// 7,5 % à 9,1 % des passes de 12 à 18 m/s sont interceptées avec la règle (graines 1 à 4), plat comme avant (17,7 % à 19,1 %).
///
/// LA RÈGLE. Au premier contact d'un joueur de champ de l'équipe qui défend avec une PASSE AU SOL (frappe de genre « passe », trajectoire
/// « sol » ; ni le partenaire visé, ni le gardien, ni les centres, les dégagements, les tirs ni les ballons en l'air), le moteur tire U dans le
/// flux « physique » ; il touche le ballon si U &lt; p, avec p = 1 − exp(−« interception.taux » × fenêtre), fenêtre = (longueur de la corde
/// du cercle de contact encore devant le ballon) ÷ (vitesse du ballon au contact). Manqué, il ne retente pas cette passe (la liste des
/// manqués vit avec la frappe) et le ballon continue : l'autre défenseur, puis le receveur, ont leur contact comme avant.
/// LE HASARD : un tirage U de plus, par contact de défenseur sur une passe au sol, dans le flux « physique » ; rien n'est tiré règle éteinte.
/// </summary>
public sealed partial class PhysiqueDuPas
{
    /// <summary>Les interrupteurs du lot 36, tels que le moteur les règle. Éteints dans le jeu.</summary>
    public InterrupteursDuLot36 Lot36 { get; init; } = InterrupteursDuLot36.Eteints;

    // R246 : la valeur de donnees/reglages/agents.json, demandée règle allumée ou non.
    private double _interceptionTaux;

    // Les défenseurs qui ont déjà eu leur chance sur la frappe en cours (par rang de joueur : aucun ordre de parcours caché).
    private object? _frappeDesManques;
    private bool[] _manques = Array.Empty<bool>();

    /// <summary>Compteurs hors journal, des signaux : les contacts de défenseur avec une passe au sol tirés, et ceux qui ont été manqués (règle allumée).</summary>
    public CompteursDuLot36 CompteursDuLot36 { get; init; } = new();

    private void DemanderLeReglageDesInterceptionsManquees(LecteurDeReglages r)
    {
        _interceptionTaux = r.Demander("interception.taux");
        if (!(_interceptionTaux >= 0.0 && _interceptionTaux <= 100.0))
            throw MauvaisReglage("interception.taux", _interceptionTaux, "un taux par seconde de 0 à 100 : la chance par seconde qu'un joueur touche le ballon qui passe à sa portée (0 : il ne touche jamais une passe au sol ; 100 : presque toujours) (R246)");
    }

    /// <summary>
    /// R246 : la chance de toucher un ballon qui passe dans le rayon « rayon » d'un joueur, à la vitesse « vitesse » (m/s), le long d'une trajectoire
    /// qui passe à « distance » mètres de lui, « avance » mètres après le point d'entrée dans son cercle au moment du plus près
    /// (« avance » = la distance du point d'entrée au pied de la perpendiculaire : le rayon de la corde quand le ballon entre au bord du cercle,
    /// moins quand il est déjà dedans). 1 − exp(−taux × (avance + demi-corde) ÷ vitesse), de 0 à 1 ; un ballon à l'arrêt, ou qui ne
    /// passe pas dans le cercle (distance au moins égale au rayon), donne 1 : la règle ne le touche pas.
    /// </summary>
    public static double ChanceDeToucherLeBallonQuiFile(double rayon, double distance, double avance, double vitesse, double taux)
    {
        if (!(vitesse > 0.0) || !(distance < rayon)) return 1.0;
        double demiCorde = Maths.Racine(rayon * rayon - distance * distance);
        double longueur = avance + demiCorde;
        if (!(longueur > 0.0)) return 0.0;
        return 1.0 - Maths.Exponentielle(-taux * longueur / vitesse);
    }

    /// <summary>Les défenseurs qui ont déjà manqué la frappe en cours ne peuvent plus la toucher : ils sortent de « peut ».</summary>
    private void RetirerLesManques(bool[] peut)
    {
        if (_frappe == null || !ReferenceEquals(_frappeDesManques, _frappe) || _manques.Length != peut.Length) return;
        for (int i = 0; i < peut.Length; i++)
            if (_manques[i]) peut[i] = false;
    }

    /// <summary>
    /// R246 : vrai si le joueur « rang », au premier contact « partMin » du tronçon « t », laisse filer la passe au sol (il rate sa chance).
    /// Faux pour tout ce que la règle ne touche pas (voir le résumé de la classe). Tire un U du flux « physique » quand elle s'applique.
    /// </summary>
    private bool LeDefenseurLaisseFiler(EtatDuMatch etat, PhotoDeLInstant photo, int rang, Troncon t, double partMin, Hasard physique)
    {
        Frappe? frappe = _frappe;
        JoueurSurLeTerrain j = etat.Joueurs[rang];
        if (frappe == null || frappe.Genre != "passe" || frappe.Trajectoire != "sol" || t.EnLAir) return false;
        if (j.EstGardien || j.Equipe == frappe.Passeur.Equipe || ReferenceEquals(j, frappe.Vise)) return false;
        double longueur = Maths.Racine((t.X1 - t.X0) * (t.X1 - t.X0) + (t.Y1 - t.Y0) * (t.Y1 - t.Y0));
        if (!(longueur > 0.0)) return false;
        double ux = (t.X1 - t.X0) / longueur, uy = (t.Y1 - t.Y0) / longueur;
        double dx = j.X - t.X0, dy = j.Y - t.Y0;
        double pied = dx * ux + dy * uy;
        double distance = Maths.Absolu(dx * uy - dy * ux);
        double chance = ChanceDeToucherLeBallonQuiFile(RayonDeContact(etat, photo, rang), distance, pied - partMin * longueur, t.VitesseA(partMin * longueur), _interceptionTaux);
        CompteursDuLot36.Tires++;
        if (physique.Unite() < chance) return false;
        if (!ReferenceEquals(_frappeDesManques, frappe))
        {
            _frappeDesManques = frappe;
            _manques = new bool[etat.Joueurs.Count];
        }
        _manques[rang] = true;
        CompteursDuLot36.Manques++;
        return true;
    }
}

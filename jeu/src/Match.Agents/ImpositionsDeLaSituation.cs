using Jeu.Match.Agents.Etat;
using Jeu.Match.Agents.Physique;
using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents;

/// <summary>
/// Ce qu'une situation de test impose aux joueurs, appliqué par la boucle ENTRE la Décision et la
/// Physique (plan 0.4, « Les situations de test ») : l'intention d'un joueur figé ou forcé est
/// remplacée par celle du fichier avant d'être remise à la Physique. Rien ne touche à la règle de la
/// Décision ni à celle de la Physique.
///
/// Vocabulaire (spécification, « Conventions communes ») : « figé » ne décide rien, ne bouge pas, ne
/// tente aucun geste ; « forcé » tente au premier pas le geste du fichier ; « forcé puis figé » tente
/// ce geste puis devient figé ; une cible et une allure imposées remplacent le déplacement décidé,
/// et son motif devient « impose » (R87, 2026-12-10).
/// Le premier pas joué est le pas 1 : il décide sur l'état du pas 0, celui de la mise en place. Le geste
/// « imposé au pas 0 » de la spécification est donc tenté au pas 1, sur cet état (lecture de la tâche 1.1).
/// </summary>
public sealed class ImpositionsDeLaSituation
{
    private const string Libre = "libre", Fige = "fige", Force = "force", ForcePuisFige = "force_puis_fige", Deplace = "deplace";

    /// « PasDuGeste » : le pas où le geste imposé est tenté ; 1 sauf clé « au_pas » (variante « passe » de S60, 2026-12-14).
    private sealed record Imposition(string Statut, (double X, double Y, double Allure)? Cible, Geste? Geste, long PasDuGeste = 1);

    /// <summary>La clé facultative d'un geste imposé : le pas où il est tenté (le même nom que dans LectureDesSituations, module Données).</summary>
    public const string CleDuPasDuGeste = "au_pas";

    /// <summary>
    /// Un déplacement daté, par la situation, du ballon ou d'un joueur « deplace » (S04, S08) : du pas
    /// « Du » au pas « Au », en ligne droite et à vitesse constante, du départ à l'arrivée (repère du
    /// terrain, mètres). « Joueur » : son rang dans l'état, ou −1 pour le ballon.
    /// </summary>
    /// « PuisLibre » (R115, retouche du tour 2, demande (i), S64) : au pas « Au », le joueur cesse d'être déplacé par la
    /// situation ; il garde la vitesse de son déplacement et décide dès ce pas.
    private sealed record DeplacementDate(int Joueur, long Du, long Au, double X0, double Y0, double X1, double Y1, bool PuisLibre = false);

    /// <summary>La clé facultative d'un déplacement : « puis_libre » (le même nom que LectureDesSituations.ClePuisLibre, module Données).</summary>
    public const string ClePuisLibre = "puis_libre";

    private Imposition[] _parJoueur;
    private DeplacementDate[] _deplacements;

    /// <summary>Les joueurs « postés en P » (« poste » écrit), dans le repère du terrain : la Décision met P à la place de leur position de photo.</summary>
    public IReadOnlyList<(string Equipe, int Numero, double X, double Y)> Postes { get; }

    private ImpositionsDeLaSituation(Imposition[] parJoueur, DeplacementDate[] deplacements, IReadOnlyList<(string, int, double, double)> postes)
    {
        _parJoueur = parJoueur;
        _deplacements = deplacements;
        Postes = postes;
    }

    private static int Rang(EtatDuMatch etat, string equipe, long numero)
    {
        for (int i = 0; i < etat.Joueurs.Count; i++)
            if (etat.Joueurs[i].Equipe == equipe && etat.Joueurs[i].Numero == numero) return i;
        throw new InvalidOperationException($"Le joueur {equipe}{numero} n'est pas posé : la lecture des situations aurait dû le refuser.");
    }

    /// <summary>Lit les impositions, une par joueur, dans l'ordre de <see cref="EtatDuMatch.Joueurs"/>, et refuse ce qui n'est pas construit.</summary>
    public static ImpositionsDeLaSituation Lire(Valeur depart, EtatDuMatch etat, long longueurCm)
    {
        var repere = new MiseEnPlace.Repere(longueurCm);
        var parJoueur = new Imposition[etat.Joueurs.Count];
        var postes = new List<(string, int, double, double)>();
        foreach (Valeur j in MiseEnPlace.Champ(depart, "joueurs").Elements)
        {
            string equipe = MiseEnPlace.Champ(j, "equipe").EnTexte();
            long numero = MiseEnPlace.Champ(j, "numero").EnEntier();
            int index = Rang(etat, equipe, numero);

            string statut = MiseEnPlace.Champ(j, "statut").EnTexte();
            Valeur poste = MiseEnPlace.Champ(j, "poste");
            if (!poste.EstNul)
            {
                (double px, double py) = repere.Point(poste);
                postes.Add((equipe, (int)numero, px, py));
            }

            (double, double, double)? cible = null;
            Valeur c = MiseEnPlace.Champ(j, "cible");
            if (!c.EstNul)
            {
                if (statut == Fige)
                    throw new ErreurDEntree($"Joueur {equipe}{numero} : il est figé, il ne bouge pas ; une cible imposée n'a pas de sens. Écris null à « cible » et à « allure », ou change son statut.");
                (double x, double y) = repere.Point(c);
                cible = (x, y, MiseEnPlace.Champ(j, "allure").EnReel());
            }

            // Tâche 2.1 : un joueur « deplace » est porté par le fichier. L'état le dit, pour que la Physique
            // ne le déplace pas et lui laisse la vitesse de son déplacement écrit (DeplacerAuDebutDuPas).
            if (statut == Deplace) etat.Joueurs[index].DeplaceParLaSituation = true;

            Valeur g = MiseEnPlace.Champ(j, "geste");
            long pasDuGeste = !g.EstNul && g.Chercher(CleDuPasDuGeste) is { EstNul: false } quand ? quand.EnEntier() : 1;
            parJoueur[index] = new Imposition(statut, cible, g.EstNul ? null : GesteDuFichier(g, repere), pasDuGeste);
        }

        var deplacements = new List<DeplacementDate>();
        foreach (Valeur d in MiseEnPlace.Champ(depart, "deplacements").Elements)
        {
            Valeur qui = MiseEnPlace.Champ(d, "qui");
            int rang = -1;
            if (qui.Sorte == SorteDeValeur.Texte)
            {
                if (etat.Ballon.Etat != BallonSurLeTerrain.Libre)
                    throw new ErreurDEntree(
                        $"La situation déplace le ballon, mais il est « {etat.Ballon.Etat} » : elle ne déplace qu'un ballon libre. Pour un ballon tenu, déplace son porteur (statut « deplace »).");
                // Tâche 1.4a : un ballon glissé par le fichier n'est pas un ballon en jeu, personne ne va le chercher.
                etat.Ballon.PorteParLaSituation = true;
            }
            else
            {
                rang = Rang(etat, MiseEnPlace.Champ(qui, "equipe").EnTexte(), MiseEnPlace.Champ(qui, "numero").EnEntier());
            }
            (double x0, double y0) = repere.Point(MiseEnPlace.Champ(d, "depart"));
            (double x1, double y1) = repere.Point(MiseEnPlace.Champ(d, "arrivee"));
            bool puisLibre = d.Chercher(ClePuisLibre) is { EstNul: false } libre && libre.EnBooleen();
            deplacements.Add(new DeplacementDate(rang, MiseEnPlace.Champ(d, "du_pas").EnEntier(), MiseEnPlace.Champ(d, "au_pas").EnEntier(), x0, y0, x1, y1, puisLibre));
        }
        return new ImpositionsDeLaSituation(parJoueur, deplacements.ToArray(), postes);
    }

    /// <summary>
    /// Les déplacements par la situation, appliqués au DÉBUT du pas, avant la Décision (plan 0.4, « Les
    /// situations de test ») : au pas p d'un déplacement qui va du pas « du » au pas « au », le ballon ou
    /// le joueur est posé au point de la droite départ → arrivée atteint à la part (p − du) / (au − du).
    /// Hors de ses déplacements, il reste où le dernier l'a laissé. Un porteur déplacé emmène le ballon.
    ///
    /// La vitesse d'un JOUEUR déplacé (tâche 2.1, point 5 du CTO) : celle de son déplacement écrit,
    /// (arrivée − départ) / durée, du pas « du » + 1 au pas « au » compris ; zéro hors de ses déplacements, et
    /// pour un déplacement d'un seul pas (« du » = « au » : il est posé, il ne court pas). Au pas « du » lui-même (R115,
    /// cas limite 12, 2026-12-15) : son déplacement du pas d'avant divisé par 0,1 s, nul s'il était déjà au départ (S62,
    /// S63 : le porteur est à l'arrêt au pas 1). Seules S62, S63, S64 et leurs variantes ont un « du » qui se joue
    /// (« du » = 1) : les autres déplacements de joueurs commencent au pas 0, qui n'est pas joué. Un déplacement
    /// « puis_libre » (S64, retouche du va-et-vient de R115) rend le joueur libre au pas « au » : il garde la vitesse de
    /// son dernier pas de déplacement et décide dès ce pas. C'est ce que
    /// lisent, dans l'état du pas, les règles qui ont besoin de sa vitesse (R83 : S31, « un porteur que la
    /// situation fait avancer à 5 m/s »). Jusqu'à la tâche 2.1 elle valait toujours zéro. La Physique ne
    /// déplace pas ce joueur et ne touche pas à sa vitesse (<see cref="JoueurSurLeTerrain.DeplaceParLaSituation"/>).
    /// La vitesse du BALLON déplacé reste mise à zéro, comme avant.
    /// T13 (précision sous R84) : au pas où il prend part à un duel au sol, la Physique lève son statut ; dès lors ce
    /// joueur n'est plus ni posé ni arrêté ici : il court lancé à la vitesse qu'il avait, et décide.
    /// </summary>
    public void DeplacerAuDebutDuPas(long pas, EtatDuMatch etat)
    {
        // Hors de tout déplacement, un joueur porté par le fichier est à l'arrêt.
        foreach (JoueurSurLeTerrain j in etat.Joueurs)
            if (j.DeplaceParLaSituation)
            {
                j.Vx = 0.0;
                j.Vy = 0.0;
            }
        foreach (DeplacementDate d in _deplacements)
        {
            if (pas < d.Du || pas > d.Au) continue;
            // T13 (précision sous R84) : un duel au sol a mis fin à son déplacement imposé ; le fichier ne le porte plus.
            if (d.Joueur >= 0 && !etat.Joueurs[d.Joueur].DeplaceParLaSituation) continue;
            double part = d.Au == d.Du ? 1.0 : (double)(pas - d.Du) / (d.Au - d.Du);
            // Aux deux bouts, le point exact du fichier : aucune erreur d'arrondi sur le départ ni sur l'arrivée.
            double x = pas == d.Au ? d.X1 : d.X0 + part * (d.X1 - d.X0);
            double y = pas == d.Au ? d.Y1 : d.Y0 + part * (d.Y1 - d.Y0);
            if (d.Joueur < 0)
            {
                etat.Ballon.X = x;
                etat.Ballon.Y = y;
                etat.Ballon.Vx = 0.0;
                etat.Ballon.Vy = 0.0;
            }
            else
            {
                JoueurSurLeTerrain j = etat.Joueurs[d.Joueur];
                double duree = (d.Au - d.Du) * PhysiqueDuPas.DureeDuPas;
                if (d.Au == d.Du)
                {
                    j.Vx = 0.0;
                    j.Vy = 0.0;
                }
                else if (pas == d.Du)
                {
                    // R115, cas limite 12 (2026-12-15) : la vitesse est son déplacement du pas d'avant divisé par 0,1 s. Au
                    // premier pas du déplacement, il est posé au départ : depuis l'endroit où il était (nulle s'il y était déjà).
                    j.Vx = (x - j.X) / PhysiqueDuPas.DureeDuPas;
                    j.Vy = (y - j.Y) / PhysiqueDuPas.DureeDuPas;
                }
                else
                {
                    j.Vx = (d.X1 - d.X0) / duree;
                    j.Vy = (d.Y1 - d.Y0) / duree;
                }
                j.X = x;
                j.Y = y;
                if (etat.Ballon.Etat == BallonSurLeTerrain.Tenu && etat.Ballon.Porteur == j)
                {
                    etat.Ballon.X = x;
                    etat.Ballon.Y = y;
                }
                // R115, retouche du tour 2, demande (i) : posé à l'arrivée avec la vitesse de son déplacement, il est libre
                // dès ce pas (la boucle le rend à la Décision avant la photo ; la Physique le déplace ensuite comme les autres).
                if (d.PuisLibre && pas == d.Au) j.DeplaceParLaSituation = false;
            }
        }
    }

    /// <summary>
    /// Lot 15 (R211) : le joueur de ce rang a quitté le terrain (exclu). Son imposition et ses déplacements datés sortent
    /// avec lui ; ceux des joueurs rangés après lui descendent d'un rang, comme eux dans <see cref="EtatDuMatch.Joueurs"/>.
    /// </summary>
    public void OublierLeRang(int rang)
    {
        if (rang < 0 || rang >= _parJoueur.Length) return;
        _parJoueur = _parJoueur.Where((_, i) => i != rang).ToArray();
        _deplacements = _deplacements.Where(d => d.Joueur != rang).Select(d => d.Joueur > rang ? d with { Joueur = d.Joueur - 1 } : d).ToArray();
    }

    /// <summary>
    /// Le rang du joueur qui tient le ballon au départ et choisit lui-même son geste (R31 à R50, décision
    /// du porteur, tâche 1.4c1), ou −1 si le porteur du départ est figé, a une cible imposée, ou s'il n'y a
    /// pas de porteur. Elle servait au refus « le porteur décide lui-même », tombé avec la tâche 1.4c1 :
    /// plus personne ne l'appelle aujourd'hui (signalé au CTO, qui dira si elle se retire).
    /// </summary>
    public int PorteurQuiDecide(EtatDuMatch etat)
    {
        for (int i = 0; i < _parJoueur.Length; i++)
            if (etat.Ballon.Porteur == etat.Joueurs[i] && (_parJoueur[i].Statut == Force || (_parJoueur[i].Statut == Libre && _parJoueur[i].Cible == null)))
                return i;
        return -1;
    }

    /// <summary>
    /// Vrai si ce joueur décide lui-même à ce pas (la Décision est alors interrogée). T13 (précision sous R84) : un joueur
    /// « deplace » dont la Physique a levé le statut, au pas d'un duel au sol, décide comme un joueur ordinaire. Sans
    /// « etat », le statut du fichier seul répond.
    /// </summary>
    public bool Decide(int index, EtatDuMatch? etat = null) =>
        _parJoueur[index].Statut is Libre or Force || (etat != null && RedevenuOrdinaire(index, etat));

    /// <summary>T13 : vrai si ce joueur était « deplace » par le fichier et qu'un duel au sol l'a rendu ordinaire.</summary>
    private bool RedevenuOrdinaire(int index, EtatDuMatch etat) =>
        _parJoueur[index].Statut == Deplace && !etat.Joueurs[index].DeplaceParLaSituation;

    /// <summary>
    /// Vrai si, à ce pas, ce joueur tente le geste écrit dans le fichier (statut « force » ou « force_puis_fige »). La boucle
    /// s'en sert pour dater ce geste quand il vient du porteur : il compte comme sa décision de ce pas (retouche (d), R31).
    /// </summary>
    public bool TenteSonGesteImpose(int index, long pas) =>
        _parJoueur[index] is { Geste: not null, Statut: Force or ForcePuisFige } imp && pas == imp.PasDuGeste;

    /// <summary>
    /// Les joueurs qui ne décident pas eux-mêmes où ils vont : figés, forcés puis figés, déplacés par la
    /// situation, ou à cible imposée. R75 (précisions du 2026-12-11) : ils ne sont jamais désignés.
    /// </summary>
    public IReadOnlyList<(string Equipe, int Numero)> SansDecision(EtatDuMatch etat)
    {
        var liste = new List<(string, int)>();
        for (int i = 0; i < _parJoueur.Length; i++)
            if (_parJoueur[i] == null || _parJoueur[i].Statut is not (Libre or Force) || _parJoueur[i].Cible != null)
                liste.Add((etat.Joueurs[i].Equipe, etat.Joueurs[i].Numero));
        return liste;
    }

    /// <summary>
    /// Les joueurs dont un geste est écrit dans le fichier et qui décident ensuite eux-mêmes (statut « force ») : tant
    /// qu'ils portent le ballon, aucun défenseur ne lit leur passe (R104, précision « Quand » : un porteur à geste
    /// imposé n'a pas de « prochain pas de décision »). Les autres joueurs sans décision sont dans <see cref="SansDecision"/>.
    /// </summary>
    public IReadOnlyList<(string Equipe, int Numero)> AGesteImpose(EtatDuMatch etat)
    {
        var liste = new List<(string, int)>();
        for (int i = 0; i < _parJoueur.Length; i++)
            if (_parJoueur[i] != null && _parJoueur[i].Statut is Force)
                liste.Add((etat.Joueurs[i].Equipe, etat.Joueurs[i].Numero));
        return liste;
    }

    /// <summary>Vrai si au moins un joueur aura besoin de la Décision.</summary>
    public bool QuelquUnDecide => _parJoueur.Any(i => i.Statut is Libre or Force);

    /// <summary>
    /// Vrai si au moins un joueur a besoin d'une Décision CONSTRUITE : un joueur forcé, ou un joueur libre
    /// dont la situation n'impose pas la cible. Un joueur libre à la cible et à l'allure imposées (S01)
    /// n'attend rien de la Décision (son motif est « impose ») : la boucle peut le jouer avant la tâche 1.3.
    /// </summary>
    public bool QuelquUnDecideSansCibleImposee => _parJoueur.Any(i => i.Statut == Force || (i.Statut == Libre && i.Cible == null));

    /// <summary>
    /// L'intention remise à la Physique : celle de la Décision (ou rien), remplacée là où la situation l'impose. « etat » :
    /// pour T13 seulement (un « deplace » rendu ordinaire par un duel garde l'intention de sa Décision) ; sans lui, le
    /// statut du fichier s'applique tel quel.
    /// </summary>
    public Intention Appliquer(int index, long pas, JoueurVu joueur, Intention? decidee, EtatDuMatch? etat = null)
    {
        Imposition imp = _parJoueur[index];
        if (etat != null && RedevenuOrdinaire(index, etat)) return Exiger(decidee, joueur);
        // Le pas du geste imposé : le premier, sauf « au_pas ». Un « forcé puis figé » daté est figé avant comme après.
        bool premierPas = pas == imp.PasDuGeste;
        Intention intention = imp.Statut switch
        {
            Fige => Intention.NeRienFaire(joueur),
            // « Déplacé par la situation » : il ne décide rien, sa position est imposée à chaque pas ; son motif le dit (R87).
            Deplace => new Intention(new Deplacement(joueur.X, joueur.Y, 0.0, ListeDActions.MotifImpose), null),
            ForcePuisFige => premierPas ? Intention.NeRienFaire(joueur) with { Geste = imp.Geste } : Intention.NeRienFaire(joueur),
            Force => premierPas ? Exiger(decidee, joueur) with { Geste = imp.Geste } : Exiger(decidee, joueur),
            _ => Exiger(decidee, joueur),
        };
        if (imp.Cible is (double x, double y, double allure) && imp.Statut != Fige && !(imp.Statut == ForcePuisFige && !premierPas))
            // R87 : le mouvement est dicté par le fichier, pas par une règle. Le motif le dit (« impose »),
            // pour que la trame ne laisse pas croire que le placement (R28) a joué.
            intention = intention with { Deplacement = new Deplacement(x, y, allure, ListeDActions.MotifImpose) };
        return intention;
    }

    private static Intention Exiger(Intention? decidee, JoueurVu joueur) =>
        decidee ?? throw new InvalidOperationException($"Le joueur {joueur.Equipe}{joueur.Numero} décide, mais la Décision n'a rien rendu.");

    /// <summary>Le geste écrit dans le fichier, ses points passés dans le repère du terrain.</summary>
    private static Geste GesteDuFichier(Valeur g, MiseEnPlace.Repere repere)
    {
        var parametres = new List<Champ>();
        foreach (Champ p in MiseEnPlace.Champ(g, "parametres").Champs)
        {
            Valeur v = p.Valeur;
            if (p.Nom == "point_vise")
            {
                (double x, double y) = repere.Point(v);
                v = Valeur.Liste(new[] { Valeur.Reel(x), Valeur.Reel(y) });
            }
            else if (p.Nom == "direction")
            {
                // Une direction (du ; dv) du repère de A : seul le sens de v change, comme pour une vitesse.
                (double dx, double dy) = repere.Vitesse(v);
                v = Valeur.Liste(new[] { Valeur.Reel(dx), Valeur.Reel(dy) });
            }
            parametres.Add(new Champ(p.Nom, v));
        }
        string erreur = MiseEnPlace.Champ(g, "erreur").EnTexte();
        Valeur t = MiseEnPlace.Champ(g, "tirages");
        IReadOnlyList<double>? tirages = t.EstNul ? null : t.Elements.Select(z => z.EnReel()).ToArray();
        return new Geste(MiseEnPlace.Champ(g, "nom").EnTexte(), Valeur.Objet(parametres), erreur, tirages);
    }
}

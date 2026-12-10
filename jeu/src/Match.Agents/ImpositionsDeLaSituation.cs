using Jeu.Match.Agents.Etat;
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

    private sealed record Imposition(string Statut, (double X, double Y, double Allure)? Cible, Geste? Geste);

    private readonly Imposition[] _parJoueur;

    private ImpositionsDeLaSituation(Imposition[] parJoueur) { _parJoueur = parJoueur; }

    /// <summary>Lit les impositions, une par joueur, dans l'ordre de <see cref="EtatDuMatch.Joueurs"/>, et refuse ce qui n'est pas construit.</summary>
    public static ImpositionsDeLaSituation Lire(Valeur depart, EtatDuMatch etat, long longueurCm)
    {
        if (MiseEnPlace.Champ(depart, "deplacements").Elements.Count > 0)
            throw new ErreurDEntree(
                "Les déplacements imposés par la situation (« deplacements ») ne sont pas encore construits dans le moteur agents, version 1 : " +
                "ils arrivent avec la première situation qui s'en sert (S04, tâche 1.3).");

        var repere = new MiseEnPlace.Repere(longueurCm);
        var parJoueur = new Imposition[etat.Joueurs.Count];
        foreach (Valeur j in MiseEnPlace.Champ(depart, "joueurs").Elements)
        {
            string equipe = MiseEnPlace.Champ(j, "equipe").EnTexte();
            long numero = MiseEnPlace.Champ(j, "numero").EnEntier();
            int index = -1;
            for (int i = 0; i < etat.Joueurs.Count; i++)
                if (etat.Joueurs[i].Equipe == equipe && etat.Joueurs[i].Numero == numero) index = i;

            string statut = MiseEnPlace.Champ(j, "statut").EnTexte();
            if (statut == Deplace)
                throw new ErreurDEntree(
                    $"Joueur {equipe}{numero} : le statut « deplace » n'est pas encore construit dans le moteur agents, version 1 (première situation qui s'en sert : S08, tâche 1.3).");

            (double, double, double)? cible = null;
            Valeur c = MiseEnPlace.Champ(j, "cible");
            if (!c.EstNul)
            {
                if (statut == Fige)
                    throw new ErreurDEntree($"Joueur {equipe}{numero} : il est figé, il ne bouge pas ; une cible imposée n'a pas de sens. Écris null à « cible » et à « allure », ou change son statut.");
                (double x, double y) = repere.Point(c);
                cible = (x, y, MiseEnPlace.Champ(j, "allure").EnReel());
            }

            Valeur g = MiseEnPlace.Champ(j, "geste");
            parJoueur[index] = new Imposition(statut, cible, g.EstNul ? null : GesteDuFichier(g, repere));
        }
        return new ImpositionsDeLaSituation(parJoueur);
    }

    /// <summary>Vrai si ce joueur décide lui-même à ce pas (la Décision est alors interrogée).</summary>
    public bool Decide(int index) => _parJoueur[index].Statut is Libre or Force;

    /// <summary>Vrai si au moins un joueur aura besoin de la Décision.</summary>
    public bool QuelquUnDecide => _parJoueur.Any(i => i.Statut is Libre or Force);

    /// <summary>
    /// Vrai si au moins un joueur a besoin d'une Décision CONSTRUITE : un joueur forcé, ou un joueur libre
    /// dont la situation n'impose pas la cible. Un joueur libre à la cible et à l'allure imposées (S01)
    /// n'attend rien de la Décision (son motif est « impose ») : la boucle peut le jouer avant la tâche 1.3.
    /// </summary>
    public bool QuelquUnDecideSansCibleImposee => _parJoueur.Any(i => i.Statut == Force || (i.Statut == Libre && i.Cible == null));

    /// <summary>L'intention remise à la Physique : celle de la Décision (ou rien), remplacée là où la situation l'impose.</summary>
    public Intention Appliquer(int index, long pas, JoueurVu joueur, Intention? decidee)
    {
        Imposition imp = _parJoueur[index];
        bool premierPas = pas == 1;
        Intention intention = imp.Statut switch
        {
            Fige => Intention.NeRienFaire(joueur),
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

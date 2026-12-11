using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Agents.Etat;

/// <summary>
/// L'état de départ d'une situation de test, tiré du champ « depart » de l'entrée (plan 0.4, demande 4).
/// Le fichier a déjà été lu strictement par le module Données : ici, on ne contrôle que ce que le
/// moteur ne sait pas encore faire, et on le refuse en le disant.
///
/// Repère : le fichier écrit (u ; v) en mètres dans le repère de l'équipe A, qui attaque vers les x
/// croissants (spécification, « Notations ») ; le journal est en (x ; y), origine au centre :
/// x = u − longueur / 2, y = −v. Chaque nombre du fichier est converti UNE seule fois en centimètres,
/// par <see cref="Geometrie.EnCentimetres(double)"/> (consigne du CTO) ; le changement de repère se fait
/// ensuite sur ces entiers, sans second arrondi.
/// </summary>
public static class MiseEnPlace
{
    /// <summary>
    /// La mise en place d'une situation dont tous les joueurs ont une position écrite, ou un poste. Un
    /// joueur « sur sa photo » (ni position ni poste) a besoin de la Décision : c'est la boucle qui le pose.
    /// </summary>
    public static EtatDuMatch DepuisLeDepart(EntreeDuMatch entree)
    {
        EtatDuMatch etat = DepuisLeDepart(entree, out IReadOnlyList<JoueurSurLeTerrain> aPoser);
        if (aPoser.Count > 0)
            throw new ErreurDEntree(
                $"Joueur {aPoser[0].Equipe}{aPoser[0].Numero} : ni « position » ni « poste » ne sont écrits. Il doit être posé sur sa photo, ce que seule la boucle du match sait faire, avec la Décision.");
        return etat;
    }

    /// <summary>
    /// La mise en place, tâche 1.3. Trois cas pour un joueur (« Conventions communes ») : « position »
    /// écrite, il y est ; sinon « poste » écrit (« posté en P »), il est en P ; sinon il est « sur sa
    /// photo » : sa position dépend du ballon et de la tactique, donc de la Décision, que ce module ne
    /// connaît pas. Il est alors rendu dans « aPoserSurLeurPhoto », provisoirement au centre : la boucle
    /// le pose avant d'écrire la moindre ligne.
    /// </summary>
    public static EtatDuMatch DepuisLeDepart(EntreeDuMatch entree, out IReadOnlyList<JoueurSurLeTerrain> aPoserSurLeurPhoto)
    {
        var aPoser = new List<JoueurSurLeTerrain>();
        aPoserSurLeurPhoto = aPoser;
        Valeur depart = entree.Depart ?? throw new InvalidOperationException("Mise en place d'une situation sans départ.");
        Terrain terrain = entree.Conditions.Terrain;
        var repere = new Repere(terrain.LongueurCm);

        var joueurs = new List<JoueurSurLeTerrain>();
        foreach (Valeur j in Champ(depart, "joueurs").Elements)
        {
            string equipe = Champ(j, "equipe").EnTexte();
            int numero = (int)Champ(j, "numero").EnEntier();
            EquipeDuMatch effectif = equipe == Evenement.EquipeA ? entree.Equipes.A : entree.Equipes.B;
            JoueurDuMatch? fiche = effectif.Joueurs.FirstOrDefault(x => x.Numero == numero);
            if (fiche == null)
                throw new ErreurDEntree($"La situation pose le joueur {numero} de l'équipe {equipe}, qui n'est pas dans l'effectif de « {effectif.Nom} ».");

            Valeur position = Champ(j, "position");
            Valeur poste = Champ(j, "poste");
            bool surSaPhoto = position.EstNul && poste.EstNul;
            (double x, double y) = surSaPhoto ? (0.0, 0.0) : repere.Point(position.EstNul ? poste : position);
            (double vx, double vy) = repere.Vitesse(Champ(j, "vitesse"));

            int index = effectif.Composition == null ? -1 : IndexDe(effectif.Composition, numero);
            var pose = new JoueurSurLeTerrain
            {
                Equipe = equipe,
                Numero = numero,
                Emplacement = index < 0 ? null : index + 1,
                EstGardien = EstGardien(fiche),
                Qualites = fiche.Qualites,
                Ecarts = Champ(j, "attributs"),
                X = x, Y = y, Vx = vx, Vy = vy,
            };
            joueurs.Add(pose);
            if (surSaPhoto) aPoser.Add(pose);
        }

        Valeur ballonEcrit = Champ(depart, "ballon");
        if (ballonEcrit.EstNul)
        {
            // Une situation sans ballon (S01). La trame du journal exige un ballon : il est écrit « absent »,
            // au centre, immobile. Aucune règle ne le regarde ; la possession est celle du fichier, ou rien.
            var absent = new BallonSurLeTerrain { Etat = BallonSurLeTerrain.Absent };
            Valeur ecrite = Champ(depart, "possession");
            return new EtatDuMatch(terrain.LongueurCm / 100.0, terrain.LargeurCm / 100.0, joueurs, absent, ecrite.EstNul ? null : ecrite.EnTexte()) { Pas = 0 };
        }
        var ballon = new BallonSurLeTerrain { Etat = Champ(ballonEcrit, "etat").EnTexte() };
        if (ballon.Etat == BallonSurLeTerrain.Tenu)
        {
            Valeur p = Champ(ballonEcrit, "porteur");
            string equipe = Champ(p, "equipe").EnTexte();
            long numero = Champ(p, "numero").EnEntier();
            ballon.Porteur = joueurs.First(x => x.Equipe == equipe && x.Numero == numero);
            if (aPoser.Contains(ballon.Porteur))
                throw new ErreurDEntree(
                    $"Joueur {equipe}{numero} : il porte le ballon, et la position visée des autres dépend du ballon. Écris sa « position » dans la situation (ni « position » ni « poste » ne sont écrits).");
            ballon.X = ballon.Porteur.X;
            ballon.Y = ballon.Porteur.Y;
        }
        else
        {
            (ballon.X, ballon.Y) = repere.Point(Champ(ballonEcrit, "position"));
            Valeur remise = Champ(ballonEcrit, "remise");
            ballon.Remise = remise.EstNul ? null : remise;
        }
        ballon.Hauteur = Geometrie.EnCentimetres(Champ(ballonEcrit, "hauteur").EnReel()) / 100.0;
        IReadOnlyList<Valeur> v = Champ(ballonEcrit, "vitesse").Elements;
        // Une vitesse n'est pas une position : elle n'est pas arrondie au centimètre ; seul le sens de v change.
        ballon.Vx = v[0].EnReel();
        ballon.Vy = -v[1].EnReel();
        ballon.Vz = v[2].EnReel();

        Valeur possession = Champ(depart, "possession");
        string? enPossession = possession.EstNul ? (ballon.Porteur?.Equipe) : possession.EnTexte();

        var etat = new EtatDuMatch(terrain.LongueurCm / 100.0, terrain.LargeurCm / 100.0, joueurs, ballon, enPossession) { Pas = 0 };
        // Le porteur du départ a « obtenu » le ballon au pas 0, là où il est (R31) : seul fait que la mise en place écrit.
        if (ballon.Porteur != null) etat.Obtention = new ObtentionDuBallon(ballon.Porteur, 0, ballon.Porteur.X, ballon.Porteur.Y);
        return etat;
    }

    /// <summary>
    /// La mise en place d'un match complet, sans « depart » (tâche 1.4c2, R5) : les vingt-deux joueurs des
    /// deux compositions, à l'arrêt, et le ballon mort au centre. Leur place n'est PAS décidée ici : elle
    /// dépend de la tactique (la Décision) et de R66 (la Physique), que ce module ne connaît pas. Tous sont
    /// provisoirement au centre ; la boucle les pose d'office à l'ouverture de chaque période, avant
    /// d'écrire la moindre trame. Aucun écart de qualité : un match joue les joueurs de leur fichier.
    /// </summary>
    public static EtatDuMatch PourUnMatch(EntreeDuMatch entree)
    {
        Terrain terrain = entree.Conditions.Terrain;
        Valeur sansEcart = Valeur.ObjetVide;
        var joueurs = new List<JoueurSurLeTerrain>();
        foreach ((string cote, EquipeDuMatch equipe) in new[] { (Evenement.EquipeA, entree.Equipes.A), (Evenement.EquipeB, entree.Equipes.B) })
        {
            if (equipe.Composition == null || equipe.Composition.Count != 11)
                throw new ErreurDEntree(
                    $"L'équipe {cote} (« {equipe.Nom} ») n'a pas de composition de onze joueurs : le moteur agents ne sait pas qui poser sur le terrain. " +
                    "Écris « composition » dans son fichier d'équipe (donnees/equipes/), un numéro pour chaque emplacement de 1 à 11.");
            for (int k = 0; k < equipe.Composition.Count; k++)
            {
                int numero = equipe.Composition[k];
                JoueurDuMatch? fiche = equipe.Joueurs.FirstOrDefault(x => x.Numero == numero);
                if (fiche == null)
                    throw new ErreurDEntree($"La composition de l'équipe {cote} (« {equipe.Nom} ») met le numéro {numero} à l'emplacement {k + 1}, mais ce joueur n'est pas dans son effectif.");
                if (joueurs.Any(j => j.Equipe == cote && j.Numero == numero))
                    throw new ErreurDEntree($"La composition de l'équipe {cote} (« {equipe.Nom} ») nomme deux fois le numéro {numero} : un joueur n'occupe qu'un emplacement.");
                bool gardien = EstGardien(fiche);
                // L'emplacement 1 est celui du gardien (spécification, « Entrée : une équipe ») : les photos n'ont pas de place de champ pour lui.
                if (gardien != (k == 0))
                    throw new ErreurDEntree(
                        $"La composition de l'équipe {cote} (« {equipe.Nom} ») met le numéro {numero} à l'emplacement {k + 1} : " +
                        (gardien ? "c'est un gardien, et seul l'emplacement 1 est celui du gardien." : "l'emplacement 1 est celui du gardien, et ce joueur n'est pas marqué « gardien ».") +
                        " Corrige « composition » ou « gardien » dans son fichier d'équipe.");
                joueurs.Add(new JoueurSurLeTerrain
                {
                    Equipe = cote,
                    Numero = numero,
                    Emplacement = k + 1,
                    EstGardien = gardien,
                    Qualites = fiche.Qualites,
                    Ecarts = sansEcart,
                });
            }
        }
        var ballon = new BallonSurLeTerrain { Etat = BallonSurLeTerrain.Mort };
        return new EtatDuMatch(terrain.LongueurCm / 100.0, terrain.LargeurCm / 100.0, joueurs, ballon, null) { Pas = 0 };
    }

    /// <summary>Le gardien d'une équipe : le joueur dont le champ « gardien » vaut oui (spécification, « Notations »).</summary>
    public static bool EstGardien(JoueurDuMatch joueur)
    {
        Valeur? g = joueur.Qualites.Sorte == SorteDeValeur.Objet ? joueur.Qualites.Chercher("gardien") : null;
        return g != null && g.Sorte == SorteDeValeur.Booleen && g.EnBooleen();
    }

    private static int IndexDe(IReadOnlyList<int> composition, int numero)
    {
        for (int i = 0; i < composition.Count; i++)
            if (composition[i] == numero) return i;
        return -1;
    }

    /// <summary>Un champ que Données a déjà exigé : son absence serait un défaut du programme, pas du fichier.</summary>
    public static Valeur Champ(Valeur objet, string nom) =>
        objet.Chercher(nom) ?? throw new InvalidOperationException($"Le départ de la situation n'a pas de champ « {nom} » : la lecture des situations aurait dû le refuser.");

    /// <summary>Le passage du repère de l'équipe A (u ; v) au repère du terrain (x ; y).</summary>
    public readonly struct Repere
    {
        private readonly long _longueurCm;

        public Repere(long longueurCm) { _longueurCm = longueurCm; }

        public (double X, double Y) Point(Valeur uv)
        {
            long u = Geometrie.EnCentimetres(uv.Elements[0].EnReel());
            long v = Geometrie.EnCentimetres(uv.Elements[1].EnReel());
            // x = u − L/2, calculé en demi-centimètres pour rester entier quand la longueur est impaire.
            return ((2 * u - _longueurCm) / 200.0, -v / 100.0);
        }

        public (double X, double Y) Vitesse(Valeur vuv) => (vuv.Elements[0].EnReel(), -vuv.Elements[1].EnReel());
    }
}

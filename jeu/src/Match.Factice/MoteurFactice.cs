using Jeu.Match.Contrat;
using Jeu.Noyau;

namespace Jeu.Match.Factice;

/// <summary>
/// LE MOTEUR FACTICE. Ce n'est pas du football et cela ne cherche pas à y ressembler : des pastilles
/// qui se promènent et un ballon qui rebondit, selon des règles arbitraires tirées de la graine.
/// Il sert à prouver la chaîne (lancer, rejouer à l'identique, voir, mesurer) avant le vrai moteur.
/// Il calcule exprès en nombres à virgule et passe par le hasard et les mathématiques du Noyau,
/// pour que la comparaison entre deux machines éprouve vraiment ces deux pièces.
/// Aucune valeur de réglage n'est écrite ici : toutes viennent de l'entrée du match.
/// </summary>
public sealed class MoteurFactice : IMoteurDeMatch
{
    public const string NomDuMoteur = "factice";

    /// <summary>Le nom à montrer partout où ce moteur s'affiche, pour que personne ne le prenne pour le jeu.</summary>
    public const string NomAffiche = "MOTEUR FACTICE";

    public const string GenreRebond = "essai_rebond";
    public const string GenreContact = "essai_contact";
    public const string GenreSignal = "essai_signal";

    private const string ReglagePasParSeconde = "temps.pas_par_seconde";
    private const string ReglageDuree = "temps.duree_du_match";
    private const string ReglageVitessePastilles = "pastilles.vitesse";
    private const string ReglageVitesseBallon = "ballon.vitesse";
    private const string ReglageRayonDeContact = "ballon.rayon_de_contact";
    private const string ReglageHauteurMax = "ballon.hauteur_max";
    private const string ReglagePeriodeHauteur = "ballon.periode_de_hauteur";
    private const string ReglageSignaux = "signal.nombre_par_minute";
    private const string ReglageDureeSignal = "signal.duree_max";

    private const string TactiqueAgitation = "essai.agitation";
    private const string TactiqueInutilisee = "essai.inutilise";

    private static readonly string[] Demandes =
    {
        ReglagePasParSeconde, ReglageDuree, ReglageVitessePastilles, ReglageVitesseBallon,
        ReglageRayonDeContact, ReglageHauteurMax, ReglagePeriodeHauteur, ReglageSignaux, ReglageDureeSignal,
    };
    private static readonly string[] Lus = { TactiqueAgitation };
    private static readonly string[] ConnusNonLus = { TactiqueInutilisee };

    public string Nom => NomDuMoteur;
    public int Version => 1;
    public IReadOnlyList<string> ReglagesDemandes => Demandes;
    public IReadOnlyList<string> ReglagesTactiquesLus => Lus;
    public IReadOnlyList<string> ReglagesTactiquesConnusNonLus => ConnusNonLus;

    private sealed class Pastille
    {
        public int Numero;
        public string Equipe = "";
        public double X, Y, CibleX, CibleY, PasDeCourse;
    }

    private sealed class SignalEnCours
    {
        public long Debut, Fin;
        public Pastille Pastille = null!;
        public PointCm Position;
        public string Issue = "";
    }

    public IEnumerable<LigneDuJournal> Jouer(EntreeDuMatch entree)
    {
        if (entree.Interventions.Count > 0)
            throw new ErreurDEntree("Le moteur factice ne connaît pas les interventions en cours de match : la liste doit être vide.");
        // Une situation de test impose un départ que seul le moteur à agents sait appliquer (plan 0.4, demande 4).
        if (entree.Depart != null)
            throw new ErreurDEntree(
                "Le moteur factice ne joue pas les situations de test : il ne sait pas appliquer un départ imposé. " +
                "Les situations se jouent avec le moteur à agents, quand il sera construit.");

        // --- Les réglages, tous lus dans l'entrée.
        ReglagesDuMoteur r = entree.ReglagesMoteur;
        int pasParSeconde = EntierPositif(r, ReglagePasParSeconde);
        double duree = Positif(r, ReglageDuree, zeroAdmis: false);
        double vitessePastilles = Positif(r, ReglageVitessePastilles, zeroAdmis: true);
        double vitesseBallon = Positif(r, ReglageVitesseBallon, zeroAdmis: true);
        double rayon = Positif(r, ReglageRayonDeContact, zeroAdmis: true);
        double hauteurMax = Positif(r, ReglageHauteurMax, zeroAdmis: true);
        double periodeHauteur = Positif(r, ReglagePeriodeHauteur, zeroAdmis: false);
        double signauxParMinute = Positif(r, ReglageSignaux, zeroAdmis: true);
        double dureeSignal = Positif(r, ReglageDureeSignal, zeroAdmis: false);

        long nombreDePas = Maths.Arrondir(duree * 60.0 * pasParSeconde);
        if (nombreDePas < 1)
            throw new ErreurDEntree($"Réglage « {ReglageDuree} » : le match doit durer au moins un pas.");
        int pasMaxDUnSignal = (int)Maths.Arrondir(dureeSignal * pasParSeconde);
        if (pasMaxDUnSignal < 1) pasMaxDUnSignal = 1;
        double chanceDeSignalParPas = signauxParMinute / (60.0 * pasParSeconde);

        // --- Le terrain et les équipes viennent de l'entrée, jamais d'une constante.
        double demiLongueur = entree.Conditions.Terrain.LongueurCm / 200.0;
        double demiLargeur = entree.Conditions.Terrain.LargeurCm / 200.0;
        if (!(demiLongueur > 0.0 && demiLargeur > 0.0))
            throw new ErreurDEntree("Le terrain doit avoir une longueur et une largeur plus grandes que zéro.");

        var nonLus = new List<string>();
        double agitationA = LireTactique(entree.Equipes.A, "A", nonLus);
        double agitationB = LireTactique(entree.Equipes.B, "B", nonLus);

        // --- Trois flux de hasard séparés : un tirage de plus dans l'un ne décale pas les autres.
        Hasard decision = Hasard.Flux(entree.Graine, "decision");
        Hasard physique = Hasard.Flux(entree.Graine, "physique");
        Hasard arbitre = Hasard.Flux(entree.Graine, "arbitre");

        var pastillesA = Placer(entree.Equipes.A, Evenement.EquipeA, -1.0, vitessePastilles * agitationA / pasParSeconde,
            demiLongueur, demiLargeur, decision);
        var pastillesB = Placer(entree.Equipes.B, Evenement.EquipeB, +1.0, vitessePastilles * agitationB / pasParSeconde,
            demiLongueur, demiLargeur, decision);
        var toutes = new List<Pastille>(pastillesA.Count + pastillesB.Count);
        toutes.AddRange(pastillesA);
        toutes.AddRange(pastillesB);

        double ballonX = 0.0, ballonY = 0.0;
        double angle = physique.Entre(0.0, Maths.DeuxPi);
        double pasDuBallon = vitesseBallon / pasParSeconde;
        Pastille? dernierContact = null;
        var signaux = new List<SignalEnCours>();

        yield return Entete.PourUnMatch(this, entree, pasParSeconde, "continues", nonLus);
        yield return FaireTrame(0, ballonX, ballonY, 0.0, pastillesA, pastillesB);

        for (long pas = 1; pas <= nombreDePas; pas++)
        {
            // 1. Les pastilles marchent vers leur cible ; arrivées, elles en tirent une autre.
            foreach (Pastille p in toutes)
            {
                double dx = p.CibleX - p.X, dy = p.CibleY - p.Y;
                double distance = Maths.Racine(dx * dx + dy * dy);
                if (distance <= p.PasDeCourse)
                {
                    p.X = p.CibleX;
                    p.Y = p.CibleY;
                    p.CibleX = decision.Entre(-demiLongueur, demiLongueur);
                    p.CibleY = decision.Entre(-demiLargeur, demiLargeur);
                }
                else
                {
                    p.X += dx / distance * p.PasDeCourse;
                    p.Y += dy / distance * p.PasDeCourse;
                }
            }

            // 2. Le ballon avance tout droit et rebondit sur les bords du terrain.
            ballonX += Maths.Cosinus(angle) * pasDuBallon;
            ballonY += Maths.Sinus(angle) * pasDuBallon;
            string? bord = null;
            if (ballonX > demiLongueur || ballonX < -demiLongueur)
            {
                ballonX = Replier(ballonX, demiLongueur);
                angle = Normaliser(Maths.Pi - angle);
                bord = "bord_de_longueur";
            }
            if (ballonY > demiLargeur || ballonY < -demiLargeur)
            {
                ballonY = Replier(ballonY, demiLargeur);
                angle = Normaliser(-angle);
                bord = bord == null ? "bord_de_largeur" : "coin";
            }
            if (bord != null)
            {
                yield return new Evenement
                {
                    Pas = pas, Genre = GenreRebond, Joueur = null, Equipe = null,
                    Position = Geometrie.EnCentimetres(ballonX, ballonY), Issue = bord,
                };
            }

            // 3. Une pastille assez proche dévie le ballon dans une direction tirée au hasard.
            //    La même pastille ne le dévie pas deux fois de suite.
            foreach (Pastille p in toutes)
            {
                if (ReferenceEquals(p, dernierContact)) continue;
                double dx = p.X - ballonX, dy = p.Y - ballonY;
                if (Maths.Racine(dx * dx + dy * dy) >= rayon) continue;
                angle = physique.Entre(0.0, Maths.DeuxPi);
                Valeur precedent = dernierContact == null
                    ? Valeur.Nul
                    : Valeur.Objet(new[]
                    {
                        new Champ("equipe", Valeur.De(dernierContact.Equipe)),
                        new Champ("numero", Valeur.De(dernierContact.Numero)),
                    });
                yield return new Evenement
                {
                    Pas = pas, Genre = GenreContact, Joueur = p.Numero, Equipe = p.Equipe,
                    Position = Geometrie.EnCentimetres(ballonX, ballonY), Issue = "devie",
                    ChampsPropres = new[]
                    {
                        new Champ("precedent", precedent),
                        new Champ("pastille", Valeur.Point(Geometrie.EnCentimetres(p.X, p.Y))),
                    },
                };
                dernierContact = p;
                break;
            }

            // 4. Les signaux : des événements à issue différée. Ils sont écrits quand ils finissent,
            //    avec le pas de leur début : le journal n'est donc pas rangé dans l'ordre des pas.
            for (int i = 0; i < signaux.Count; i++)
            {
                if (signaux[i].Fin != pas) continue;
                yield return FaireSignal(signaux[i], signaux[i].Issue);
                signaux.RemoveAt(i);
                i--;
            }
            if (toutes.Count > 0 && arbitre.Unite() < chanceDeSignalParPas)
            {
                Pastille p = toutes[arbitre.Entier(toutes.Count)];
                signaux.Add(new SignalEnCours
                {
                    Debut = pas,
                    Fin = pas + 1 + arbitre.Entier(pasMaxDUnSignal),
                    Pastille = p,
                    Position = Geometrie.EnCentimetres(p.X, p.Y),
                    Issue = arbitre.Entier(2) == 0 ? "court" : "long",
                });
            }

            // 5. La hauteur du ballon : une vague, pour faire travailler le sinus.
            double hauteur = hauteurMax * Maths.Absolu(Maths.Sinus(Maths.Pi * pas / (periodeHauteur * pasParSeconde)));

            yield return FaireTrame(pas, ballonX, ballonY, hauteur, pastillesA, pastillesB);
        }

        // Les signaux encore en cours à la fin du match sont écrits comme interrompus.
        foreach (SignalEnCours s in signaux)
        {
            s.Fin = nombreDePas;
            yield return FaireSignal(s, "interrompu");
        }
    }

    private static Evenement FaireSignal(SignalEnCours s, string issue) => new()
    {
        Pas = s.Debut, Genre = GenreSignal, Joueur = s.Pastille.Numero, Equipe = s.Pastille.Equipe,
        Position = s.Position, Issue = issue,
        ChampsPropres = new[] { new Champ("pas_fin", Valeur.De(s.Fin)) },
    };

    private static double Positif(ReglagesDuMoteur r, string nom, bool zeroAdmis)
    {
        double v = r.Demander(nom);
        bool correct = zeroAdmis ? v >= 0.0 : v > 0.0;
        if (!correct || v > 1000000.0)
            throw new ErreurDEntree(
                $"Réglage « {nom} » du moteur factice : un nombre {(zeroAdmis ? "positif ou nul" : "plus grand que zéro")} (et au plus un million) est attendu. Corrige la valeur dans donnees/factice/reglages.json.");
        return v;
    }

    private static int EntierPositif(ReglagesDuMoteur r, string nom)
    {
        double v = Positif(r, nom, zeroAdmis: false);
        int n = (int)v;
        if (n != v || n < 1 || n > 1000)
            throw new ErreurDEntree($"Réglage « {nom} » du moteur factice : un nombre entier entre 1 et 1000 est attendu. Corrige la valeur dans donnees/factice/reglages.json.");
        return n;
    }

    /// <summary>Lit le réglage tactique d'essai et note ceux qui sont reçus sans être lus.</summary>
    private static double LireTactique(EquipeDuMatch equipe, string cote, List<string> nonLus)
    {
        if (equipe.Tactique.Sorte != SorteDeValeur.Objet)
            throw new ErreurDEntree($"Équipe {cote} : les réglages tactiques doivent être un objet.");
        Valeur? agitation = null;
        foreach (Champ c in equipe.Tactique.Champs)
        {
            if (c.Nom == TactiqueAgitation) agitation = c.Valeur;
            else if (!nonLus.Contains(c.Nom)) nonLus.Add(c.Nom);
        }
        if (agitation == null || !agitation.EstNombre)
            throw new ErreurDEntree($"Équipe {cote} : le réglage tactique « {TactiqueAgitation} » manque ou n'est pas un nombre.");
        double v = agitation.EnReel();
        if (!(v >= 0.0 && v <= 100.0))
            throw new ErreurDEntree($"Équipe {cote} : le réglage tactique « {TactiqueAgitation} » doit être entre 0 et 100.");
        return v;
    }

    private static List<Pastille> Placer(EquipeDuMatch equipe, string cote, double sens, double pasDeCourse,
        double demiLongueur, double demiLargeur, Hasard decision)
    {
        var liste = new List<Pastille>(equipe.Joueurs.Count);
        foreach (JoueurDuMatch j in equipe.Joueurs)
        {
            liste.Add(new Pastille
            {
                Numero = j.Numero,
                Equipe = cote,
                PasDeCourse = pasDeCourse,
                // Chaque équipe part de sa moitié ; les cibles, elles, sont partout.
                X = sens * decision.Entre(0.0, demiLongueur),
                Y = decision.Entre(-demiLargeur, demiLargeur),
                CibleX = decision.Entre(-demiLongueur, demiLongueur),
                CibleY = decision.Entre(-demiLargeur, demiLargeur),
            });
        }
        return liste;
    }

    /// <summary>Renvoie dans le terrain un ballon qui a dépassé un bord, comme dans un miroir.</summary>
    private static double Replier(double v, double demi)
    {
        if (v > demi) v = 2.0 * demi - v;
        else if (v < -demi) v = -2.0 * demi - v;
        // Un pas de ballon plus long que le terrain : on le pose sur le bord plutôt que de le perdre.
        return Maths.Borner(v, -demi, demi);
    }

    private static double Normaliser(double angle)
    {
        while (angle < 0.0) angle += Maths.DeuxPi;
        while (angle >= Maths.DeuxPi) angle -= Maths.DeuxPi;
        return angle;
    }

    private static Trame FaireTrame(long pas, double ballonX, double ballonY, double hauteur,
        List<Pastille> a, List<Pastille> b) => new()
    {
        Pas = pas,
        Ballon = new BallonDeTrame(Geometrie.EnCentimetres(ballonX, ballonY), Geometrie.EnCentimetres(hauteur),
            LigneDuJournal.AucunChamp),
        JoueursA = EnTrame(a),
        JoueursB = EnTrame(b),
    };

    private static JoueurDeTrame[] EnTrame(List<Pastille> pastilles)
    {
        var t = new JoueurDeTrame[pastilles.Count];
        for (int i = 0; i < t.Length; i++)
            t[i] = new JoueurDeTrame(pastilles[i].Numero, Geometrie.EnCentimetres(pastilles[i].X, pastilles[i].Y),
                LigneDuJournal.AucunChamp);
        return t;
    }
}

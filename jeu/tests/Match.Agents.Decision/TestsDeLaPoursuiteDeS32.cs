using Jeu.Commande;
using Jeu.Commande.Commandes;
using Jeu.Donnees;
using Jeu.Match.Agents;
using Jeu.Match.Agents.Etat;
using Jeu.Match.Contrat;
using Jeu.Noyau;
using Xunit;

namespace Jeu.Tests.Decision;

/// <summary>
/// S32 « agressivite » est une situation de l'étape 2 : le défenseur désigné, le cadrage et le tacle
/// (R75, R76, R80) ne sont pas construits, et la Décision de la tâche 1.3 ne les invente pas. Ce que
/// l'étape 1 peut contrôler, c'est « la poursuite seule » que la spécification a recalculée pas par pas
/// (mise en place de S32, programme specs/moteur-de-match/calculs/course.py) : un porteur déplacé par
/// la situation à 4 m/s, un poursuivant de vitesse 90 qui vise le point situé 2 m devant lui.
/// Le poursuivant est joué ici par une Décision d'essai qui suit les hypothèses de la spécification ;
/// le porteur déplacé, le ballon tenu et la course sont ceux du vrai moteur.
/// </summary>
public class TestsDeLaPoursuiteDeS32
{
    private const string Situation = """
{
  "version_format": 1,
  "format": "situation-de-test",
  "nom": "poursuite",
  "moteur": "agents",
  "description": "La poursuite de S32, seule.",
  "equipes": {
    "A": { "equipe": "equipe-a", "tactique": "base-442" },
    "B": { "equipe": "equipe-b", "tactique": "base-442" }
  },
  "terrain": { "longueur": 105, "largeur": 68 },
  "duree": 60,
  "possession": "A",
  "ballon": { "etat": "tenu", "porteur": { "equipe": "A", "numero": 7 }, "position": null, "hauteur": 0, "vitesse": [0, 0, 0], "remise": null },
  "joueurs": [
    { "equipe": "A", "numero": 7, "statut": "deplace", "position": [55, 0], "poste": null, "vitesse": [0, 0],
      "cible": null, "allure": null, "geste": null, "attributs": {} },
    { "equipe": "B", "numero": 6, "statut": "libre", "position": [50, 0], "poste": null, "vitesse": [0, 0],
      "cible": null, "allure": null, "geste": null, "attributs": { "vitesse": 90 } }
  ],
  "deplacements": [
    { "qui": { "equipe": "A", "numero": 7 }, "du_pas": 0, "au_pas": 60, "depart": [55, 0], "arrivee": [79, 0] }
  ],
  "affichage": { "pastille": null, "hauteur_du_ballon": false }
}
""";

    /// <summary>B6 vise le point situé 2 m devant le porteur, à pleine allure. « Retard » : il lit le porteur avec un pas de retard.</summary>
    private sealed class Poursuivant : IDecision
    {
        private readonly bool _retard;
        private double? _porteurAvant;
        public Poursuivant(bool retard) { _retard = retard; }

        public Intention Decider(PhotoDeLInstant photo, JoueurVu joueur, Hasard flux)
        {
            double vu = photo.Joueurs.Single(j => j.Equipe == "A").X;
            double porteur = _retard ? _porteurAvant ?? 2.5 : vu;
            _porteurAvant = vu;
            return new Intention(new Deplacement(porteur + 2.0, 0.0, 1.0, "placement"), null);
        }
    }

    /// <summary>Pour chaque pas : l'écart porteur − B6 et la vitesse de B6, lus sur les trames (au centimètre).</summary>
    private static (double Ecart, double Vitesse)[] Poursuite(bool retard)
    {
        string racine = Depot.CopieDesDonnees();
        File.WriteAllText(Path.Combine(racine, "donnees", "situations", "poursuite.json"), Situation);
        var donnees = new DonneesDuJeu(racine);
        var moteur = new MoteurAgents(Moteurs.ReglagesTactiquesNonLus, new Poursuivant(retard));
        EntreeDuMatch entree = CommandeSituation.Entree(donnees, moteur, donnees.LireSituation("poursuite"), 1);
        Trame[] t = JournalDuMatch.Jouer(moteur, entree).Select(l => l.Ligne).OfType<Trame>().ToArray();
        var lignes = new (double, double)[t.Length];
        for (int p = 0; p < t.Length; p++)
        {
            long a = t[p].JoueursA.Single().Position.X, b = t[p].JoueursB.Single().Position.X;
            lignes[p] = ((a - b) / 100.0, p == 0 ? 0.0 : (b - t[p - 1].JoueursB.Single().Position.X) / 10.0);
        }
        // Le porteur est déplacé par la situation, à 4 m/s, et le ballon le suit.
        Assert.Equal(new PointCm(250 + 40 * 28, 0), t[28].JoueursA.Single().Position);
        Assert.Equal(t[28].JoueursA.Single().Position, t[28].Ballon.Position);
        Assert.Equal("impose", t[28].JoueursA.Single().ChampsAjoutes.Single(c => c.Nom == "motif").Valeur.EnTexte());
        return lignes;
    }

    [Fact(DisplayName = "S32, la poursuite seule, avec les hypothèses de la spécification (porteur lu avec un pas de retard) : 1,361 m d'écart et 6,290 m/s au pas 28 ; B6 passe devant au pas 39, à 4,682 m/s")]
    public void PoursuiteDeLaSpecification()
    {
        (double Ecart, double Vitesse)[] p = Poursuite(retard: true);
        int aPortee = Array.FindIndex(p, l => l.Ecart <= 1.5);
        int devant = Array.FindIndex(p, l => l.Ecart < 0.0);
        Assert.Equal(28, aPortee);
        Assert.InRange(p[28].Ecart, 1.361 - 0.011, 1.361 + 0.011);
        Assert.InRange(p[28].Vitesse, 6.290 - 0.11, 6.290 + 0.11);
        Assert.Equal(39, devant);
        Assert.InRange(p[39].Vitesse, 4.682 - 0.11, 4.682 + 0.11);
        Assert.InRange(p.Max(l => l.Vitesse), 8.1 - 0.11, 8.1 + 0.11);
        Assert.True(p.Skip(39).Max(l => l.Vitesse) < 6.0, "Une fois devant, B6 ne dépasse jamais 6 m/s.");
    }

    [Fact(DisplayName = "S32 : sans retard de lecture (la boucle applique le déplacement imposé AVANT la décision, plan 0.4), la poursuite n'est plus celle de la spécification ; l'écart est dit dans le rapport de la tâche 1.3, pas corrigé")]
    public void SansRetardLaPoursuiteDiffere()
    {
        // Aucune valeur relevée sur le moteur n'est affirmée ici : seulement que les deux lectures ne donnent pas la même course.
        Assert.NotEqual(Poursuite(retard: true), Poursuite(retard: false));
    }
}

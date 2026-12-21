namespace Jeu.Progression;

/// <summary>
/// La blessure en cours (P36 à P42). « D » : durée vraie, cachée ; « E » : estimation du soigneur, tirée une seule fois
/// (P39) ; « FRetour » : 0 tant que le joueur est absent, sinon la part f = jours écoulés / D à laquelle il est rentré
/// avant la guérison (P41). Un retour à la guérison complète efface la blessure.
/// </summary>
public sealed class Blessure
{
    public string Type { get; set; } = "";
    public int D { get; set; }
    public double E { get; set; }
    public int JoursRestants { get; set; }
    public double FRetour { get; set; }

    /// <summary>Vrai tant que le joueur n'a pas repris : il n'a aucune exposition (P40).</summary>
    public bool Absent => FRetour <= 0.0;

    /// <summary>f = jours écoulés / D (P41).</summary>
    public double F => D <= 0 ? 1.0 : (D - JoursRestants) / (double)D;

    public Blessure Copie() => (Blessure)MemberwiseClone();
}

/// <summary>Une ligne de l'historique des blessures (P37) : le type, le jour du retour (numéro de jour du monde), grave ou non.</summary>
public sealed record AntecedentDeBlessure(string Type, int DateRetour, bool Grave);

/// <summary>
/// Le joueur tel que la progression le lit et l'écrit : les champs de « Champs demandés au contrat joueur » de la spec,
/// et rien d'autre. Tout est caché au joueur humain. Les attributs des quatre familles sont des réels (P3, V40) ;
/// le moteur lit l'entier arrondi (<see cref="AttributPourLeMoteur"/>).
/// </summary>
public sealed class Joueur
{
    public bool Gardien { get; set; }
    public int Age { get; set; }

    /// <summary>Les 22 attributs des familles, dans l'ordre de <see cref="Attributs.Tous"/>.</summary>
    public double[] Valeurs { get; } = new double[Attributs.Nombre];

    /// <summary>
    /// pied_faible : hors des quatre familles (P22). Gardé en réel comme les autres : un gain de 2 points par an se fait
    /// par petites marches hebdomadaires (même raison que P3 ; À VALIDER, le contrat le dit hors du stockage réel).
    /// </summary>
    public double PiedFaible { get; set; }

    public double Plafond { get; set; }
    public double VitesseProgression { get; set; } = 1.0;
    public double AleaAnnuel { get; set; }
    /// <summary>Absente : la valeur par défaut des réglages (cas limites), signalée par le lecteur.</summary>
    public double? Fragilite { get; set; }
    public int Maturite { get; set; }
    /// <summary>Absent : la valeur par défaut des réglages (cas limites), signalée par le lecteur.</summary>
    public int? Professionnalisme { get; set; }

    public double Fatigue { get; set; }
    public double FatigueFond { get; set; }
    public double Forme { get; set; }
    public int Minutes52s { get; set; }
    public int Minutes28j { get; set; }

    /// <summary>Vide, un nom d'attribut des familles, « pied_faible », ou une zone « zone_1 » à « zone_15 » (P18, P21, P22).</summary>
    public string? AxeIndividuel { get; set; }

    /// <summary>La carte d'aisance du chapitre 3, quinze zones (P21).</summary>
    public double[] Aisance { get; } = new double[15];

    public Blessure? Blessure { get; set; }
    public List<AntecedentDeBlessure> Historique { get; } = new();

    public double Attribut(string nom) => Valeurs[Attributs.Indice(nom)];

    /// <summary>Ce que le moteur de match lit : l'entier arrondi (P3).</summary>
    public long AttributPourLeMoteur(string nom) => Noyau.Maths.Arrondir(Attribut(nom));

    public bool Disponible => Blessure == null || !Blessure.Absent;

    public double ProfessionnalismeLu(ReglagesDeProgression r) => Professionnalisme ?? r.DefautProfessionnalisme;
    public double FragiliteLue(ReglagesDeProgression r) => Fragilite ?? r.DefautFragilite;

    public Joueur Copie()
    {
        var c = new Joueur
        {
            Gardien = Gardien, Age = Age, PiedFaible = PiedFaible, Plafond = Plafond, VitesseProgression = VitesseProgression,
            AleaAnnuel = AleaAnnuel, Fragilite = Fragilite, Maturite = Maturite, Professionnalisme = Professionnalisme,
            Fatigue = Fatigue, FatigueFond = FatigueFond, Forme = Forme, Minutes52s = Minutes52s, Minutes28j = Minutes28j,
            AxeIndividuel = AxeIndividuel, Blessure = Blessure?.Copie(),
        };
        Array.Copy(Valeurs, c.Valeurs, Valeurs.Length);
        Array.Copy(Aisance, c.Aisance, Aisance.Length);
        c.Historique.AddRange(Historique);
        return c;
    }
}

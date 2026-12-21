using System.Text;
using Jeu.Monde;

namespace Jeu.Commande.Commandes;

/// <summary>
/// La commande « monde » : génère le monde fictif d'une graine (specs/monde/01-generation-du-monde.md), écrit ses trois
/// fichiers dans sorties/monde/&lt;graine&gt;/, imprime ses empreintes, un résumé lisible, les tests T1 à T14 et les signaux.
/// Elle relie les modules et rien de plus : les règles sont dans le module Monde, les valeurs dans donnees/monde/.
/// </summary>
public sealed class CommandeMonde : ICommande
{
    private const string OptionGraine = "--graine";

    public string Nom => "monde";
    public string Exemple => "./simu monde --graine 42";
    public string Resume => "Génère le monde fictif (pays, clubs, joueurs, vingt saisons d'histoire), l'écrit dans sorties/monde/ et le contrôle.";

    public static string Dossier(long graine) => $"sorties/monde/{graine}";

    public int Executer(Contexte contexte, string[] arguments)
    {
        Arguments lus = Arguments.Lire(Nom, arguments, new[] { OptionGraine }, Array.Empty<string>(), exemple: Exemple);
        DonneesDuMonde donnees = DonneesDuMonde.Lire(contexte.Racine);
        bool parDefaut = lus.Valeur(OptionGraine) == null;
        long graine = parDefaut ? donnees.Reglages.GraineParDefaut : lus.Graine(Nom, Exemple);
        if (graine >= Jeu.Noyau.Hasard.GraineMax)
            throw new ErreurDeCommande($"La graine {graine} est la dernière admise : le test T1b a besoin de la graine suivante. Prends-en une plus petite.\nExemple : {Exemple}");

        MondeGenere monde, encore, suivant;
        try
        {
            monde = GenerateurDeMonde.Generer(graine, donnees);
            encore = GenerateurDeMonde.Generer(graine, donnees);
            suivant = GenerateurDeMonde.Generer(graine + 1, donnees);
        }
        catch (GenerateurDeMonde.ErreurDeNoms e)
        {
            throw new ErreurDeCommande(e.Message + "\nAjoute des noms à la liste, ou reprends le fichier d'origine du dépôt, puis relance.");
        }

        // Les fichiers s'écrivent à côté puis prennent leur place : une commande arrêtée ne laisse pas un monde à moitié écrit.
        string relatif = Dossier(graine);
        string dossier = Path.Combine(contexte.Racine, relatif.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(dossier);
        foreach (var (nom, contenu) in EcritureDuMonde.Fichiers(monde))
        {
            string chemin = Path.Combine(dossier, nom);
            File.WriteAllText(chemin + ".en-cours", contenu, new UTF8Encoding(false));
            File.Move(chemin + ".en-cours", chemin, overwrite: true);
        }

        TextWriter s = contexte.Sortie;
        s.WriteLine($"Monde     : graine {graine}" + (parDefaut ? $" (par défaut, lue dans {DonneesDuMonde.FichierReglages})" : " (option --graine)"));
        s.WriteLine($"Données   : {DonneesDuMonde.FichierPays}, {DonneesDuMonde.FichierReglages}, {DonneesDuMonde.FichierNoms} (empreinte {donnees.Empreinte})");
        s.WriteLine($"Généré    : {donnees.Pays.Count} pays, {monde.Clubs.Count} clubs, {monde.Joueurs.Count} joueurs, {donnees.Reglages.Saisons} saisons d'histoire (générateur version {monde.VersionGenerateur}).");
        s.WriteLine($"Empreinte : {EcritureDuMonde.Empreinte(monde)}");
        s.WriteLine($"Empreinte de contrôle (à comparer au programme specs/monde/calculs/generation_controle.py) : {ControleDuMonde.EmpreinteDeControle(monde)}");
        s.WriteLine($"Fichiers écrits dans : {relatif}/ ({EcritureDuMonde.FichierClubs}, {EcritureDuMonde.FichierJoueurs}, {EcritureDuMonde.FichierHistoire})");
        s.WriteLine();

        s.WriteLine("Les pays (rien de ce qui suit n'est montré au joueur en chiffres) :");
        foreach (Pays p in donnees.Pays)
        {
            var clubs = monde.Clubs.Where(c => c.Pays == p.Id).ToArray();
            var riches = clubs.Where(c => c.Division == 1).OrderByDescending(c => c.Revenus).Take(2).Select(c => c.Nom);
            SaisonPassee derniere = monde.Histoire.Last(h => h.Pays == p.Id);
            string champion = clubs.First(c => c.Id == derniere.Champion).Nom;
            s.WriteLine($"  {p.Nom} ({p.Id}, culture {p.Culture}) : {p.Divisions.Count} divisions ({string.Join("-", p.Divisions)} clubs), {clubs.Length} clubs.");
            s.WriteLine($"      Les deux plus riches : {string.Join(", ", riches)}. Champion de la saison -1 : {champion}.");
        }
        Club exemple = monde.Clubs[0];
        Joueur premier = monde.Joueurs[0];
        s.WriteLine($"  Exemple de club : {exemple.Nom}, ville de {exemple.Ville} ({exemple.Habitants} habitants), {exemple.Stade} ({exemple.Capacite} places).");
        s.WriteLine($"  Exemple de joueur : {premier.Prenom} {premier.Nom} ({premier.Nationalite}), {premier.Age} ans, {premier.Taille} cm, {premier.PosteOrigine}, club {premier.Club}.");
        s.WriteLine();

        s.WriteLine("Contrôles de la spécification (T1 à T14, plus T1b) :");
        IReadOnlyList<VerdictDuMonde> verdicts = ControleDuMonde.Verdicts(monde, encore, suivant, donnees);
        foreach (VerdictDuMonde v in verdicts)
            s.WriteLine($"  {(v.Reussi ? "OK    " : "ÉCHEC ")}{v.Code.PadRight(4)} {v.Texte}");
        int echecs = verdicts.Count(v => !v.Reussi);
        s.WriteLine($"  {verdicts.Count - echecs} OK, {echecs} ÉCHEC.");
        s.WriteLine();

        s.WriteLine("Signaux (jamais des cibles : un signal hors fourchette sert à chercher un défaut) :");
        s.WriteLine("  Pays  étrangers  taille G  âge D1  D1 sur 10 ans  champions/20  part 2 premiers  haut/bas D1  D1/D2");
        s.WriteLine("  repère  42 % moy. 186-191         0.68 env.      3 à 7    40-55 % (concentré)  3.5 à 6 (10)  4 à 11");
        foreach (SignauxDuPays g in ControleDuMonde.SignauxParPays(monde, donnees))
            s.WriteLine($"  {g.Pays}   {ControleDuMonde.Nombre(100 * g.PartEtrangers, 0),6} %  {ControleDuMonde.Nombre(g.TailleGardiens, 1),8}  {ControleDuMonde.Nombre(g.AgeMoyenD1, 1),6}  {ControleDuMonde.Nombre(g.PartDixAnsEnD1, 2),13}  {g.Champions,12}  {ControleDuMonde.Nombre(100 * g.PartDesDeuxPremiers, 0),13} %  {ControleDuMonde.Nombre(g.RapportHautBasD1, 1),11}  {ControleDuMonde.Nombre(g.RapportD1D2, 1),5}");
        foreach (string ligne in ControleDuMonde.SignauxGeneraux(monde))
            s.WriteLine("  " + ligne);
        Sorties.AvertirSiTropLourd(contexte);
        return echecs == 0 ? Application.CodeReussite : Application.CodeErreur;
    }
}

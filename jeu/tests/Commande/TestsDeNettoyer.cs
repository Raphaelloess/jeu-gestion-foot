using Jeu.Commande;
using Xunit;

namespace Jeu.Tests.LigneDeCommande;

public class TestsDeNettoyer
{
    private static (int Code, string Sortie, string Erreurs) Lancer(string racine, params string[] args)
    {
        var sortie = new StringWriter { NewLine = "\n" };
        var erreurs = new StringWriter { NewLine = "\n" };
        int code = Application.Lancer(args, sortie, erreurs, racine);
        return (code, sortie.ToString(), erreurs.ToString());
    }

    /// <summary>Un faux jeu/ : un dossier sorties/ rempli, et des fichiers voisins qui ne doivent jamais bouger.</summary>
    private static string FauxJeu()
    {
        string racine = Path.Combine(Path.GetTempPath(), "simu-nettoyer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(racine, "sorties", "matchs"));
        Directory.CreateDirectory(Path.Combine(racine, "donnees"));
        File.WriteAllText(Path.Combine(racine, "sorties", "matchs", "match-1.journal.jsonl"), new string('x', 3000));
        File.WriteAllText(Path.Combine(racine, "sorties", "matchs", "match-1.journal.ancien.jsonl"), "ancien");
        File.WriteAllText(Path.Combine(racine, "sorties", "page.html"), "page");
        File.WriteAllText(Path.Combine(racine, "LISEZMOI.md"), "voisin");
        File.WriteAllText(Path.Combine(racine, "donnees", "reglages.json"), "{}");
        return racine;
    }

    [Fact(DisplayName = "Nettoyer : vide sorties/, dit ce qui est libéré, et ne touche à aucun fichier voisin")]
    public void VideSeulementSorties()
    {
        string racine = FauxJeu();
        try
        {
            var r = Lancer(racine, "nettoyer");
            Assert.Equal(0, r.Code);
            Assert.Contains("sorties/ vidé : 2.9 Ko libérés (3 fichiers). Tout se refabrique par ./simu rejouer.", r.Sortie);
            Assert.Contains("1 journal(aux) ancien(s)", r.Sortie);
            Assert.True(Directory.Exists(Path.Combine(racine, "sorties")));
            Assert.Empty(Directory.GetFileSystemEntries(Path.Combine(racine, "sorties")));
            Assert.Equal("voisin", File.ReadAllText(Path.Combine(racine, "LISEZMOI.md")));
            Assert.Equal("{}", File.ReadAllText(Path.Combine(racine, "donnees", "reglages.json")));
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Nettoyer : un lien dans sorties/ est retiré, sa cible hors de sorties/ survit")]
    public void UnLienNEstPasSuivi()
    {
        string racine = FauxJeu();
        try
        {
            string cible = Path.Combine(racine, "donnees");
            try { Directory.CreateSymbolicLink(Path.Combine(racine, "sorties", "lien"), cible); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or PlatformNotSupportedException) { return; }
            Lancer(racine, "nettoyer");
            Assert.True(File.Exists(Path.Combine(cible, "reglages.json")));
            Assert.Empty(Directory.GetFileSystemEntries(Path.Combine(racine, "sorties")));
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Nettoyer : refuse tout dossier qui ne s'appelle pas sorties, et n'efface rien")]
    public void RefuseUnAutreDossier()
    {
        string racine = FauxJeu();
        try
        {
            string autre = Path.Combine(racine, "donnees");
            var e = Assert.Throws<ErreurDeCommande>(() => Sorties.Vider(autre));
            Assert.Contains("ne s'appelle pas « sorties »", e.Message);
            Assert.Throws<ErreurDeCommande>(() => Sorties.Vider(racine));
            Assert.Throws<ErreurDeCommande>(() => Sorties.Vider(Path.Combine(racine, "sorties", "matchs")));
            Assert.True(File.Exists(Path.Combine(autre, "reglages.json")));
            Assert.True(File.Exists(Path.Combine(racine, "sorties", "page.html")));
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Nettoyer : sorties/ absent ou déjà vide, message clair et code 0")]
    public void AbsentOuVide()
    {
        string racine = FauxJeu();
        try
        {
            Lancer(racine, "nettoyer");
            var vide = Lancer(racine, "nettoyer");
            Assert.Equal(0, vide.Code);
            Assert.Contains("sorties/ était déjà vide", vide.Sortie);
            Directory.Delete(Path.Combine(racine, "sorties"));
            Assert.Contains("sorties/ n'existe pas encore", Lancer(racine, "nettoyer").Sortie);
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Nettoyer : une option en trop est refusée en français, et rien n'est effacé")]
    public void OptionEnTrop()
    {
        string racine = FauxJeu();
        try
        {
            var r = Lancer(racine, "nettoyer", "--tout");
            Assert.Equal(1, r.Code);
            Assert.StartsWith("ERREUR : Option inconnue", r.Erreurs);
            Assert.True(File.Exists(Path.Combine(racine, "sorties", "page.html")));
        }
        finally { Directory.Delete(racine, true); }
    }

    [Theory(DisplayName = "Taille : les tailles s'écrivent avec un point et la bonne unité")]
    [InlineData(800L, "800 o")]
    [InlineData(2048L, "2.0 Ko")]
    [InlineData(51_605_922L, "49.2 Mo")]
    [InlineData(1_288_490_189L, "1.2 Go")]
    public void Tailles(long octets, string attendu) => Assert.Equal(attendu, Sorties.Taille(octets));

    [Fact(DisplayName = "Avertissement : seulement au-delà du seuil, et il dit de lancer nettoyer")]
    public void AvertissementAuDela()
    {
        string racine = FauxJeu();
        try
        {
            string dossier = Sorties.Dossier(racine);
            Assert.Null(Sorties.Avertissement(dossier, 100_000));
            string? phrase = Sorties.Avertissement(dossier, 1000);
            Assert.Equal("sorties/ pèse 2.9 Ko. ./simu nettoyer le vide sans rien perdre.", phrase);
            Assert.Equal(2L * 1024 * 1024 * 1024, Sorties.SeuilDAvertissement);
        }
        finally { Directory.Delete(racine, true); }
    }

    [Fact(DisplayName = "Situation : un nom inconnu est refusé en français sans rien écrire, avec la liste des situations écrites et un exemple qui marche")]
    public void SituationInconnue()
    {
        var r = Lancer(Depot.Racine, "situation", "S999", "--graine", "1");
        Assert.Equal(1, r.Code);
        // « S99 » existe depuis le chantier 4 (2026-12-21) : le nom inconnu de ces tests est « S999 ».
        Assert.StartsWith("ERREUR : Situation inconnue : « S999 ».", r.Erreurs);
        // « banc-tir-essai » (lot 26) est la première situation par ordre alphabétique.
        Assert.Contains("Situations écrites : banc-tir-essai, immobile, s01, s01-cible-dehors, s01-vitesse-90, s02, s03, s03-b, s04, s05-hauteur-1, s05-hauteur-5, s05-ligne-1, s05-ligne-5, s06-compacite-1, s06-compacite-5, s07-largeur-1, s07-largeur-5, s08, s09-rayon-1, s09-rayon-5, s10-rigueur-1, s10-rigueur-5, s100, s100-passe, s100-sans-regle, s101, s101-axe, s101-ligne, s101-loin, s101-sans-regle, s102, s102-retour, s102-sans-regle, s103, s103-reflexes-20, s103-reflexes-80, s104, s104-haut, s104-haut-sans-regle, s104-sans-regle, s104-vitesse-18, s104-vitesse-18-sans-regle, s104-z2, s104-z2-sans-regle, s105, s105-aile, s105-aile-sans-regle, s105-cran-5, s105-sans-regle, s106, s106-il-file, s106-il-file-sans-regle, s106-ligne, s106-ligne-sans-regle, s106-sans-regle, s107-bon, s107-mauvais, s107-sans-regle, s108, s108-11, s108-4, s108-8, s108-cote, s108-il-avance, s108-loin, s109, s109-gardien-fort, s11, s110, s110-aile-fermee, s110-sans-suite, s111-attendre, s111-ressortir, s112, s112-dribbleur, s112-il-arrive, s112-pas-couvert, s112-sans-regle, s113, s113-pas-couvert, s113-sans-regle, s114, s114-sans-regle, s115, s115-sans-mur, s115-sans-regle, s116, s116-sans-regle, s117, s117-ancien-duel, s117-seul, s118, s118-grand, s118-petit, s118-sans-regle, s118-tous-grands, s118-tous-grands-sans-regle, s119, s119-miroir, s119-sans-regle, s119-trop-loin, s119-trop-loin-sans-regle, s12-qualite-10, s12-qualite-90, s120, s120-de-dos, s120-de-face, s120-il-arrive, s120-pas-de-faute, s120-sans-regle, s120-surface, s121, s121-dans-sa-surface, s121-pas-de-faute, s121-sans-regle, s122, s122-demarque, s122-loin, s122-sans-regle, s123, s123-ferme, s123-sans-regle, s124, s124-sans-regle, s125, s125-personne, s125-sans-regle, s125-seul, s127, s127-au-centre, s127-sans-regle, s128, s128-couvert, s128-sans-regle, s129, s129-contact, s129-contact-sans-regle, s129-sans-regle, s13-risque-1, s13-risque-5, s130, s130-dernier, s130-dernier-sans-regle, s130-egaux, s130-egaux-sans-regle, s130-fort, s130-fort-de-dos, s130-fort-de-dos-sans-regle, s130-fort-sans-regle, s130-sans-regle, s131-s110, s131-s112, s131-s115, s131-s117, s131-s88, s131-s90, s132, s132-sans-regle, s133, s133-exterieur, s133-sans-regle, s134, s134-gardien-decale, s134-impose, s134-sans-regle, s135, s135-cran-1, s135-cran-5, s135-sans-regle, s136, s136-aile, s136-cran-1, s136-il-le-suit, s136-sans-regle, s137, s137-ballon-passe, s137-cran-1, s137-sans-regle, s137-seul, s138, s138-decrochage, s138-defense, s138-interieur, s138-largeur, s138-profondeur, s138-sans-regle, s139-s108, s139-s122, s139-s123, s139-s127, s139-s85, s14-courte, s14-longue, s140, s140-en-retrait, s140-sans-regle, s140-seul, s141, s141-coupee, s141-r193-seule, s141-sans-regle, s142, s142-sans-regle, s143, s143-pret, s143-sans-regle, s143-vers-le-ballon, s144, s144-sans-regle, s146-s101, s146-s108, s146-s132, s146-s133, s146-s85, s146-s86, s146-s87, s147, s147-coupee, s147-en-retrait, s147-en-retrait-sans-regle, s147-sans-regle, s148, s148-depasse, s148-depasse-sans-regle, s148-loin-du-but, s148-sans-regle, s149, s149-sans-regle, s15-vision-10, s15-vision-90, s151, s151-camp-adverse, s151-cran-1, s151-cran-1-sans-regle, s151-cran-5, s151-cran-5-sans-regle, s151-reste-devant, s151-sans-regle, s152-s100, s152-s101, s152-s102, s152-s105, s152-s127, s152-s128, s152-s129, s152-s140, s152-s141, s152-s142, s152-s50, s152-s79, s152-s85, s152-s86, s152-s87, s152-s95, s152-s96, s152-s97, s152-s98, s152-s99, s153, s153-dehors, s153-limite, s153-sans-regle, s154, s154-attaquant, s154-autre-cote, s154-gardien, s154-personne, s154-sans-regle, s155, s155-repousse, s155-repousse-sans-regle, s155-revient, s156, s156-presse, s156-sans-regle, s157, s157-loin, s157-sa-surface, s157-sans-regle, s158, s158-hors-jeu, s158-loin, s158-partenaires, s158-sans-mur, s158-sans-regle, s159, s159-hors-jeu, s159-sans-regle, s16, s160, s160-de-dos, s160-deuxieme, s160-prometteuse, s160-rien, s160-sans-regle, s160-surface, s161, s161-sans-regle, s17, s18-tirs-de-loin-1, s18-tirs-de-loin-5, s19-centre-1, s19-centre-5, s20, s20-adversaire, s21, s21-un-adversaire, s22, s23, s24, s25, s25-passe, s26, s27, s27-engagement, s28, s29, s29-loin, s30-coupe, s30-pressing-1, s30-pressing-5, s31, s31-force, s31-force-gagne, s32-agressivite-1, s32-agressivite-5, s33, s33-force, s33-force-perdu, s34, s34-force, s34-force-surface, s34-surface, s35, s35-30m, s35-gardien, s35-gardien-duel, s35-sans-b, s36, s37-serrage-1, s37-serrage-5, s38, s40, s41, s42, s42-arret, s42-non-cadre, s42-pression, s43, s43-blocage-sans-usure, s44, s45, s46, s47, s48, s49, s50, s50-ballon-bas, s50-cran-3, s50-sans-axe, s51, s53, s53-couvert, s53-dernier, s54, s54-sans-retour, s55, s55-derriere, s55-fort, s55-sans-anticipation, s56, s56-fort, s56-part, s57, s57-ligne, s57-ligne-sans-compensation, s57-sans-compensation, s58, s58-duel, s58-sans-regle, s59, s59-axe-ouvert, s59-cran-1, s59-sans-regle, s60, s60-passe, s60-passe-sans-prise, s60-sans-prise, s61, s61-avant, s61-avant-faute, s61-centre, s61-conduite, s61-degagement, s61-jambes, s61-sans-tacle, s61-tir, s62, s62-sans-compensation, s62-seul, s63, s63-arret, s63-arret-sans-regle, s63-miroir, s63-sans-regle, s64, s64-regle-du-15, s65, s65-appel, s65-sans-regle, s65-serrage-1, s65-serrage-5, s66, s66-chacun-pour-soi, s66-sans-regle, s67, s67-doublon, s67-sans-regle, s68, s68-sans-regle, s69, s69-seul, s70, s70-sans-regle, s71, s71-seul, s71-seul-sans-regle, s72, s72-appel, s72-cote, s72-cote-sans-regle, s72-deux-menaces, s72-sans-regle, s73, s73-conduite, s73-sans-regle, s74, s74-appel, s74-appel-sans-regle, s74-sans-regle, s75, s75-lot-1-seul, s75-sans-profondeur, s76, s76-effort-5, s76-il-avance, s76-il-avance-engage, s76-il-avance-sans-regle, s76-sans-regle, s76-sans-regle-engage, s77, s77-il-fuit, s77-il-fuit-sans-regle, s77-sans-regle, s78, s78-ailier, s78-ailier-sans-regle, s78-conduite, s78-conduite-engage, s78-cote, s78-cote-sans-regle, s78-sans-regle, s79, s79-en-retard, s79-isolee, s79-laterale, s79-loin, s79-loin-cran-5, s79-retrait, s79-sans-regle, s80, s80-il-fuit, s80-sans-regle, s81, s81-pression, s81-sans-regle, s81-vitesse-23, s81-vitesse-23-sans-regle, s82, s82-ambidextre, s82-gauche, s83, s83-defenseur, s83-gardien-decale, s83-reflexes-20, s83-reflexes-80, s84, s84-entre-poteaux, s84-sans-regle, s85, s85-pas-seul, s85-sans-regle, s86, s86-attaquant-devant, s86-sans-regle, s87, s87-loin, s87-sans-monter, s88, s88-sans-regle, s88-unite-seule, s89, s89-cote-ouvert, s89-sans-course, s90, s90-immobile, s90-sans-attente, s91, s91-rapide, s91-sans-course, s92, s92-couvert, s92-couvert-sans-regle, s92-sans-regle, s93, s93-presse, s93-sans-regle, s93-seul, s94-il-arrive, s94-il-reste, s94-sans-regle, s95, s95-presse, s95-sans-regle, s96, s96-dernier, s96-il-conduit, s96-il-conduit-vite, s96-sans-regle, s96-seul, s97, s97-il-repart, s97-sans-regle, s98, s98-sans-regle, s99, s99-de-cote, s99-elimine, s99-sans-regle.", r.Erreurs);
        Assert.Contains("Exemple : ./simu situation banc-tir-essai --graine 1", r.Erreurs);
        Assert.DoesNotContain("   at ", r.Erreurs);
        Assert.Equal("", r.Sortie);
    }

    [Fact(DisplayName = "Situation (1.0c) : sans aucune situation écrite, le message ne donne aucun exemple (il échouerait lui aussi)")]
    public void SituationInconnueSansSituation()
    {
        string racine = Depot.CopieDesDonnees();
        Directory.Delete(Path.Combine(racine, "donnees", "situations"), true);
        var r = Lancer(racine, "situation", "S999", "--graine", "1");
        Assert.Equal(1, r.Code);
        Assert.Contains("les situations arrivent avec le moteur à agents", r.Erreurs);
        Assert.DoesNotContain("Exemple", r.Erreurs);
        Assert.DoesNotContain("Exemple", Lancer(racine, "situation").Erreurs);
    }

    [Fact(DisplayName = "Situation (1.0c) : l'exemple d'un nom inconnu nomme une situation qui existe, la première par ordre alphabétique (banc-tir-essai depuis le lot 26)")]
    public void SituationInconnueExempleQuiExiste()
    {
        string racine = Depot.CopieDesDonnees();
        string dossier = Path.Combine(racine, "donnees", "situations");
        File.WriteAllText(Path.Combine(dossier, "course.json"), Jeu.Tests.LectureDesDonnees.TestsDesSituations.Course);
        var r = Lancer(racine, "situation", "S999", "--graine", "1");
        Assert.Equal(1, r.Code);
        Assert.Contains("Situations écrites : banc-tir-essai, course, immobile, s01, ", r.Erreurs);
        Assert.Contains("Exemple : ./simu situation banc-tir-essai --graine 1", r.Erreurs);
    }

    [Fact(DisplayName = "Situation : sans nom, le message dit quoi écrire")]
    public void SituationSansNom()
    {
        var r = Lancer(Depot.Racine, "situation");
        Assert.Equal(1, r.Code);
        Assert.Contains("Il manque le nom de la situation.", r.Erreurs);
    }

    [Fact(DisplayName = "Situation : une situation qui nomme un moteur pas encore construit est refusée avec la liste des moteurs, sans rien écrire")]
    public void SituationMoteurPasConstruit()
    {
        string racine = Depot.CopieDesDonnees();
        Depot.Remplacer(racine, "donnees/situations/immobile.json", "\"moteur\": \"agents\"", "\"moteur\": \"zones\"");
        var r = Lancer(racine, "situation", "immobile", "--graine", "1");
        Assert.Equal(1, r.Code);
        Assert.Contains("Le moteur « zones » (écrit dans la situation immobile) n'est pas encore construit", r.Erreurs);
        Assert.Contains("Moteurs construits : factice, agents.", r.Erreurs);
        Assert.Equal("", r.Sortie);
        Assert.False(Directory.Exists(Path.Combine(racine, "sorties", "situations")));
    }

    [Fact(DisplayName = "Moteur inconnu (reprise R3) : l'exemple affiché est celui de la commande tapée, y compris pour lot")]
    public void ExempleDuMoteurInconnu()
    {
        var r = Lancer(Depot.Racine, "lot", "--matchs", "10", "--moteur", "turbo");
        Assert.Contains("Exemple : ./simu lot --matchs 1000 --moteur factice", r.Erreurs);
        Assert.DoesNotContain("./simu match", r.Erreurs);
        var m = Lancer(Depot.Racine, "match", "--graine", "42", "--moteur", "turbo");
        Assert.Contains("Exemple : ./simu match --graine 42 --moteur factice", m.Erreurs);
    }
}

using System.Globalization;
using System.Text;
using Jeu.Match.Agents.Decision;

namespace Jeu.Commande;

/// <summary>
/// Le fichier des notes du porteur (option « --notes-du-porteur » de « match », outil de mesure du 2026-12-15) :
/// sorties/matchs/match-N.decisions.jsonl, à côté du journal et jamais dedans. Une ligne JSON par ligne :
/// - la première : {"genre":"entete","format":"notes-du-porteur","version_format":1,"graine":N,"journal":"match-N.journal.jsonl"} ;
/// - puis une ligne « decision » par décision du porteur (tous les « decision.periode » pas tant qu'il garde le ballon) ;
/// - la dernière : {"genre":"fin","decisions":nombre,"empreinte":"…"}, l'empreinte du journal joué en même temps. Un
///   programme qui relit les deux fichiers vérifie ainsi qu'ils viennent du même match.
/// Les nombres s'écrivent avec un point : positions et distances au centimètre, notes avec six décimales, p, pression et gênes avec quatre.
/// </summary>
public sealed class NotesDuPorteurEnFichier : IDisposable
{
    public const string Format = "notes-du-porteur";
    public const int VersionDuFormat = 1;

    private readonly StreamWriter _ecrivain;
    private long _decisions;

    /// <summary>Le nom du fichier des notes d'une graine, relatif au dossier jeu/.</summary>
    public static string Fichier(long graine) => $"sorties/matchs/match-{graine}.decisions.jsonl";

    public NotesDuPorteurEnFichier(string chemin, long graine, string nomDuJournal)
    {
        _ecrivain = new StreamWriter(new FileStream(chemin, FileMode.Create, FileAccess.Write), new UTF8Encoding(false)) { NewLine = "\n" };
        _ecrivain.WriteLine($"{{\"genre\":\"entete\",\"format\":\"{Format}\",\"version_format\":{VersionDuFormat},\"graine\":{graine},\"journal\":{Texte(nomDuJournal)}}}");
    }

    public long Decisions => _decisions;

    /// <summary>L'observateur à poser sur le moteur : une ligne par décision, dans l'ordre du match.</summary>
    public void Ecrire(DecisionNotee d)
    {
        _decisions++;
        _ecrivain.WriteLine(Ligne(d));
    }

    /// <summary>La ligne de fin, une fois le match joué.</summary>
    public void Terminer(string empreinte)
    {
        _ecrivain.WriteLine($"{{\"genre\":\"fin\",\"decisions\":{_decisions},\"empreinte\":{Texte(empreinte)}}}");
        _ecrivain.Flush();
    }

    public void Dispose() => _ecrivain.Dispose();

    /// <summary>
    /// Une décision en une ligne JSON. Champs : pas, equipe, numero, position [x, y], phase, pression, adv_proche_m
    /// (distance du porteur à l'adversaire le plus proche), possession_pas, cas, choix, choix_cible, puis, seulement R251 allumée et la décision concernée, pari_risque (« tente » ou « refuse »), puis « options » : pour
    /// chacune, option, cible, point [x, y], p, note_sans_bruit, note, fermeture, reception, longueur_m, adv_receveur_m.
    /// Un champ sans objet vaut null. Chantier 3, quand R140 est allumée (sauf pour le tir et le dégagement) : q (la valeur du
    /// lieu, six décimales), t_d (secondes), composante (« tir », « course », « fond »), course_libre (mètres), presseur (le
    /// numéro de l'adversaire imaginé qui sort), q_adv ; pour la temporisation, n_etoile et attente_de ; pour le centre, remise.
    /// Lot « valeur de la possession », écrits seulement quand la règle joue (éteinte : la ligne d'avant) : R164, pour chaque
    /// option qui lit V_n, v0 (la valeur de R141 ; « q » est alors V_n) et, quand la suite dépasse v0 (composante « suite »),
    /// suite et suite_de (« passe_lobee 7 ») ; R166 et R167, pour les conduites et la temporisation, le duel prévu :
    /// presseur_du_duel, contact (le pas, de 1 à m, ou null), pdef (null sans contact) et perte.
    /// </summary>
    public static string Ligne(DecisionNotee d)
    {
        var sb = new StringBuilder(160 + 200 * d.Options.Count);
        sb.Append("{\"genre\":\"decision\",\"pas\":").Append(d.Pas.ToString(CultureInfo.InvariantCulture))
            .Append(",\"equipe\":").Append(Texte(d.Equipe))
            .Append(",\"numero\":").Append(d.Numero.ToString(CultureInfo.InvariantCulture))
            .Append(",\"position\":[").Append(Nombre(d.X, 2)).Append(',').Append(Nombre(d.Y, 2)).Append(']')
            .Append(",\"phase\":").Append(Texte(d.Phase))
            .Append(",\"pression\":").Append(Nombre(d.Pression, 4))
            .Append(",\"adv_proche_m\":").Append(Nombre(d.AdversaireLePlusProche, 2))
            .Append(",\"possession_pas\":").Append(d.Possession.ToString(CultureInfo.InvariantCulture))
            .Append(",\"cas\":").Append(Texte(d.Cas))
            .Append(",\"choix\":").Append(d.Choix == null ? "null" : Texte(d.Choix))
            .Append(",\"choix_cible\":").Append(Entier(d.CibleDuChoix));
        // Lot 40 (R251 allumée seulement) : la passe risquée tentée ou refusée ; éteinte, la ligne d'avant.
        if (d.PariRisque != null) sb.Append(",\"pari_risque\":").Append(Texte(d.PariRisque));
        if (d.RegleDuLot59 != null) sb.Append(",\"regle_lot59\":").Append(Texte(d.RegleDuLot59));
        if (d.RegleDuLot61 != null) sb.Append(",\"regle_lot61\":").Append(Texte(d.RegleDuLot61));
        sb.Append(",\"options\":[");
        for (int i = 0; i < d.Options.Count; i++)
        {
            OptionNotee o = d.Options[i];
            if (i > 0) sb.Append(',');
            sb.Append("{\"option\":").Append(Texte(o.Option))
                .Append(",\"cible\":").Append(Entier(o.Cible))
                .Append(",\"point\":[").Append(Nombre(o.X, 2)).Append(',').Append(Nombre(o.Y, 2)).Append(']')
                .Append(",\"p\":").Append(Nombre(o.Reussite, 4))
                .Append(",\"note_sans_bruit\":").Append(Nombre(o.NoteSansBruit, 6))
                .Append(",\"note\":").Append(Nombre(o.Note, 6))
                .Append(",\"fermeture\":").Append(Nombre(o.Fermeture, 4))
                .Append(",\"reception\":").Append(Nombre(o.Reception, 4))
                .Append(",\"longueur_m\":").Append(Nombre(o.Longueur, 2))
                .Append(",\"adv_receveur_m\":").Append(Nombre(o.AdversaireDuReceveur, 2));
            // Chantier 3 (R140 allumée seulement : éteinte, la ligne est celle d'avant) : la valeur en probabilité de but.
            if (o.Valeur is ValeurNotee v)
            {
                sb.Append(",\"q\":").Append(Nombre(v.Q, 6))
                    .Append(",\"t_d\":").Append(Nombre(v.T, 3))
                    .Append(",\"composante\":").Append(Texte(v.Composante))
                    .Append(",\"course_libre\":").Append(v.CourseLibre.ToString(CultureInfo.InvariantCulture))
                    .Append(",\"presseur\":").Append(Entier(v.Presseur))
                    // R156 (chantier 4) : le couvreur de Π, écrit seulement quand il y en a un (règle éteinte : le fichier d'avant).
                    .Append(v.CouvreurDePi is int couvreur ? ",\"couvreur\":" + couvreur.ToString(CultureInfo.InvariantCulture) : "")
                    // R156, 3 : le recul de la ligne dans Π, écrit seulement quand elle y recule.
                    .Append(v.ReculDeLaLigneDePi is double recul ? ",\"recul_ligne\":" + Nombre(recul, 2) : "")
                    .Append(",\"q_adv\":").Append(Nombre(v.QAdv, 6));
                if (o.Option == DecisionDesJoueurs.OptionTemporisation)
                    sb.Append(",\"n_etoile\":").Append(Nombre(v.NEtoile, 6)).Append(",\"attente_de\":").Append(v.AttenteDe == null ? "null" : Texte(v.AttenteDe));
                if (o.Option == DecisionDesJoueurs.OptionCentre)
                    sb.Append(",\"remise\":").Append(v.Remise == null ? "null" : Texte(v.Remise));
                // Lot « jeu ouvert » (règles éteintes : le fichier d'avant). R174 : g0 et g1 du duel d'accueil, quand la réception
                // est disputée. R177 : le partenaire visé par le centre et les deux parts de sa réussite.
                if (v.GardeAuControle is double g0 && v.GardeALaDecision is double g1)
                    sb.Append(",\"garde_au_controle\":").Append(Nombre(g0, 4)).Append(",\"garde_a_la_decision\":").Append(Nombre(g1, 4));
                if (v.CentreVers is int vers)
                    sb.Append(",\"centre_vers\":").Append(vers.ToString(CultureInfo.InvariantCulture)).Append(",\"p_vol\":").Append(Nombre(v.ReussiteDuVol, 4)).Append(",\"p_contact\":").Append(Nombre(v.ReussiteDuContact, 4));
                // R219 (lot 18 ; règle éteinte : le fichier d'avant) : les quatre parts du centre, les deux chances, les deux valeurs.
                if (v.CentreLu is { } lu)
                    sb.Append(",\"p_tete\":").Append(Nombre(lu.Parts.Tete, 4)).Append(",\"p_pied\":").Append(Nombre(lu.Parts.Pied, 4))
                        .Append(",\"p_autre\":").Append(Nombre(lu.Parts.Autre, 4)).Append(",\"p_perdu\":").Append(Nombre(lu.Parts.Perdu, 4))
                        .Append(",\"c_tete\":").Append(Nombre(lu.ChanceDeTete, 6)).Append(",\"c_remise\":").Append(Nombre(lu.ChanceDeRemise, 6))
                        .Append(",\"q_tete\":").Append(Nombre(lu.QTete, 6)).Append(",\"q_pied\":").Append(Nombre(lu.QPied, 6));
                // R222 (lot 21 ; règle éteinte : le fichier d'avant) : la préférence d'une passe vers un partenaire large et libre.
                if (v.PreferenceDAile is double aile) sb.Append(",\"aile\":").Append(Nombre(aile, 6));
                // R164 (lot « valeur de la possession ») : V_0, et la suite quand elle le dépasse.
                if (v.V0 is double v0)
                {
                    sb.Append(",\"v0\":").Append(Nombre(v0, 6));
                    if (v.Suite is double suite) sb.Append(",\"suite\":").Append(Nombre(suite, 6)).Append(",\"suite_de\":").Append(v.SuiteDe == null ? "null" : Texte(v.SuiteDe));
                }
                // R166, R167 : le duel prévu d'une conduite ou d'une attente.
                // Reprise du 2026-12-21 (DP4) : le duel prévu « comme le moteur » écrit le pas du tacle et l'adversaire dont le
                // corps arrête la conduite (R155) à la place du contact ; interrupteur éteint, le fichier d'avant.
                if (v.Duel is DuelPrevu duel)
                {
                    sb.Append(",\"presseur_du_duel\":").Append(Entier(duel.Presseur));
                    if (duel.CommeLeMoteur) sb.Append(",\"tacle_au_pas\":").Append(Entier(duel.TacleAuPas));
                    else sb.Append(",\"contact\":").Append(Entier(duel.Contact));
                    sb.Append(",\"pdef\":").Append(Nombre(duel.Pdef, 4)).Append(",\"perte\":").Append(Nombre(duel.Perte, 4));
                    if (duel.CommeLeMoteur) sb.Append(",\"arret_par\":").Append(Entier(duel.ArretPar));
                    // Lot 62 (R294 ou R295 allumée, un tacle écarté par la fenêtre seulement : sinon la ligne d'avant) : ce que le duel prévu aurait donné sans la règle.
                    if (duel.LongTacleAuPas is int longPas)
                        sb.Append(",\"long_tacle_au_pas\":").Append(longPas.ToString(CultureInfo.InvariantCulture)).Append(",\"long_pdef\":").Append(Nombre(duel.LongPdef, 4)).Append(",\"long_perte\":").Append(Nombre(duel.LongPerte, 4));
                }
            }
            sb.Append('}');
        }
        return sb.Append("]}").ToString();
    }

    /// <summary>
    /// Une décision en clair, pour l'écran (« ./simu situation NOM --notes-du-porteur ») : une ligne de titre, puis une ligne
    /// par option. Les nombres s'écrivent à la française. Valeur du jeu allumée (R140) : Q, t, la composante, la course
    /// libre, le presseur imaginé et la valeur de la perte ; pour la temporisation, N* et le partenaire attendu.
    /// </summary>
    public static IReadOnlyList<string> EnClair(DecisionNotee d)
    {
        static string F(double? x, int decimales) => x is double v ? v.ToString("F" + decimales, CultureInfo.InvariantCulture).Replace('.', ',') : "—";
        var lignes = new List<string>
        {
            $"Pas {d.Pas} : {d.Equipe}{d.Numero} décide (cas « {d.Cas} », phase {d.Phase}, pression {F(d.Pression, 3)}, possession {d.Possession} pas). "
                + $"Choix : {d.Choix ?? "rien"}{(d.CibleDuChoix is int c ? " " + c.ToString(CultureInfo.InvariantCulture) : "")}.",
        };
        foreach (OptionNotee o in d.Options)
        {
            var sb = new StringBuilder("  ");
            sb.Append((o.Option + (o.Cible is int n ? " " + n.ToString(CultureInfo.InvariantCulture) : "")).PadRight(19))
                .Append("p ").Append(F(o.Reussite, 4)).Append("  note ").Append(F(o.NoteSansBruit, 5)).Append(" (avec bruit ").Append(F(o.Note, 5)).Append(')');
            if (o.Valeur is ValeurNotee v)
            {
                sb.Append("  Q ").Append(F(v.Q, 5)).Append(" (").Append(v.Composante).Append(", course libre ").Append(v.CourseLibre.ToString(CultureInfo.InvariantCulture)).Append(" m, presseur ")
                    .Append(v.Presseur is int p ? p.ToString(CultureInfo.InvariantCulture) : "aucun")
                    .Append(v.CouvreurDePi is int cv ? ", couvreur " + cv.ToString(CultureInfo.InvariantCulture) : "")
                    .Append(v.ReculDeLaLigneDePi is double rl ? ", ligne reculée de " + F(rl, 2) + " m" : "").Append(")  t ").Append(F(v.T, 3)).Append(" s  Qadv ").Append(F(v.QAdv, 5));
                if (v.NEtoile != null) sb.Append("  N* ").Append(F(v.NEtoile, 5)).Append(" (").Append(v.AttenteDe).Append(v.ParAttente ? ", par attente" : "").Append(')');
                if (v.Remise != null) sb.Append("  remise ").Append(v.Remise);
                // R222 (lot 21 ; règle éteinte : l'affichage d'avant) : la préférence d'une passe vers un partenaire large et libre.
                if (v.PreferenceDAile is double aile) sb.Append("  préférence d'aile ").Append(F(aile, 5));
                if (v.GardeAuControle is double g0 && v.GardeALaDecision is double g1) sb.Append("  réception disputée : g0 ").Append(F(g0, 4)).Append(", g1 ").Append(F(g1, 4));
                if (v.CentreVers is int versJ && v.CentreLu is { } lu)
                    sb.Append("  centre vers ").Append(versJ.ToString(CultureInfo.InvariantCulture)).Append(" (R219 : tête ").Append(F(lu.Parts.Tete, 4)).Append(", pied ").Append(F(lu.Parts.Pied, 4))
                        .Append(", autre ").Append(F(lu.Parts.Autre, 4)).Append(", perdu ").Append(F(lu.Parts.Perdu, 4)).Append(" ; c_tête ").Append(F(lu.ChanceDeTete, 4))
                        .Append(", c_remise ").Append(F(lu.ChanceDeRemise, 4)).Append(", Q_tête ").Append(F(lu.QTete, 5)).Append(", Q_pied ").Append(F(lu.QPied, 5)).Append(')');
                else if (v.CentreVers is int vers) sb.Append("  centre vers ").Append(vers.ToString(CultureInfo.InvariantCulture)).Append(" (vol ").Append(F(v.ReussiteDuVol, 4)).Append(" × contact ").Append(F(v.ReussiteDuContact, 4)).Append(')');
                // R164 : V_0 et la suite ; R166, R167 : le duel prévu.
                if (v.V0 is double v0)
                {
                    sb.Append("  V0 ").Append(F(v0, 5));
                    if (v.Suite is double suite) sb.Append("  suite ").Append(F(suite, 5)).Append(" (").Append(v.SuiteDe).Append(')');
                }
                if (v.Duel is DuelPrevu duel)
                {
                    sb.Append("  duel prévu : ").Append(duel.Presseur is int pd ? "presseur " + pd.ToString(CultureInfo.InvariantCulture) : "personne");
                    if (duel.CommeLeMoteur)
                        sb.Append(duel.TacleAuPas is int j ? ", tacle au pas " + j.ToString(CultureInfo.InvariantCulture) + ", Pdef " + F(duel.Pdef, 4) : ", aucun tacle")
                            .Append(duel.ArretPar is int b ? ", arrêté par le corps du " + b.ToString(CultureInfo.InvariantCulture) + " au pas " + (duel.ArretAuPas ?? 0).ToString(CultureInfo.InvariantCulture) : "");
                    else
                        sb.Append(duel.Contact is int k ? ", contact au pas " + k.ToString(CultureInfo.InvariantCulture) + ", Pdef " + F(duel.Pdef, 4) : ", aucun contact");
                    sb.Append(", perte ").Append(F(duel.Perte, 4));
                }
            }
            lignes.Add(sb.ToString());
        }
        return lignes;
    }

    private static string Entier(int? n) => n == null ? "null" : n.Value.ToString(CultureInfo.InvariantCulture);

    private static string Nombre(double? x, int decimales)
    {
        if (x is not double v || double.IsNaN(v) || double.IsInfinity(v)) return "null";
        string texte = Math.Round(v, decimales, MidpointRounding.AwayFromZero).ToString("F" + decimales, CultureInfo.InvariantCulture);
        // « -0.00 » s'écrit « 0.00 » : un zéro n'a pas de signe dans ce fichier.
        return texte.TrimStart('-').Trim('0', '.').Length == 0 ? texte.TrimStart('-') : texte;
    }

    private static string Texte(string t)
    {
        var sb = new StringBuilder(t.Length + 2).Append('"');
        foreach (char c in t)
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }
}

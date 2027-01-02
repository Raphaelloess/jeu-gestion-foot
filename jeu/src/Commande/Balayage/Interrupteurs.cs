using Jeu.Match.Agents;

namespace Jeu.Commande.Balayage;

/// <summary>Un lot du moteur : son nom court (celui des tableaux), l'option de « ./simu match » qui l'allume, et ce qu'il règle sur un moteur.</summary>
public sealed record Lot(string Cle, string Option, string Libelle, Action<MoteurAgents, bool> Regler);

/// <summary>
/// La liste unique des interrupteurs des lots du moteur à agents (R115 à R211). Avant elle, chaque commande
/// recopiait la liste des seize options ; ici, une seule liste dit ce que chaque lot allume, et l'outil de balayage,
/// l'outil « choisir les cas » et la configuration candidate la lisent tous. Rien ici ne change une règle du moteur :
/// chaque ligne ne fait que ce que faisait déjà l'option du même nom.
/// </summary>
public static class Interrupteurs
{
    /// <summary>Les seize lots, dans l'ordre historique de leur codage.</summary>
    public static IReadOnlyList<Lot> Lots { get; } = new[]
    {
        new Lot("retouche-va-et-vient", "--avec-retouche-du-va-et-vient", "R115 retouche du va-et-vient (éteinte par décision du 15/12)", (m, v) => m.AvecRetoucheDuVaEtVient = v),
        new Lot("fermeture-des-lignes", "--avec-fermeture-des-lignes", "R116 à R118 fermeture des lignes", (m, v) => m.AvecFermetureDesLignes = v),
        new Lot("sortir-ou-tenir", "--avec-sortir-ou-tenir", "R119 à R125 sortir ou tenir", (m, v) => m.AvecSortirOuTenir = v),
        new Lot("pressing-sur-la-passe", "--avec-pressing-sur-la-passe", "R126 à R130 pressing sur la passe", (m, v) => m.AvecPressingSurLaPasse = v),
        new Lot("tir-et-gardien", "--avec-tir-et-gardien", "R131 à R139 le tir et le gardien", (m, v) => m.AvecTirEtGardien = v),
        new Lot("valeur-du-jeu", "--avec-valeur-du-jeu", "R140 à R148 la valeur du jeu", (m, v) => m.AvecValeurDuJeu = v),
        new Lot("defense-collective", "--avec-defense-collective", "R149 à R157 la défense collective", (m, v) => m.AvecDefenseCollective = v),
        new Lot("corrections-du-diagnostic", "--avec-corrections-du-diagnostic", "R158 à R163 corrections du diagnostic", (m, v) => m.AvecCorrectionsDuDiagnostic = v),
        new Lot("valeur-de-la-possession", "--avec-valeur-de-la-possession", "R164 à R169 valeur de la possession", (m, v) => m.AvecValeurDeLaPossession = v),
        new Lot("contacts-et-duels", "--avec-contacts-et-duels", "R170 à R173 contacts et duels", (m, v) => m.AvecContactsEtDuels = v),
        new Lot("jeu-ouvert", "--avec-jeu-ouvert", "R174 à R184 jeu ouvert", (m, v) => m.AvecJeuOuvert = v),
        new Lot("lot-12", "--avec-lot-12", "R186 à R192 gardien qui réagit, visée, soutien", (m, v) => m.AvecLot12 = v),
        new Lot("lot-13", "--avec-lot-13", "R193 à R197 gardien posé au tir", (m, v) => m.AvecLot13 = v),
        new Lot("lot-14", "--avec-lot-14", "R198 à R201 fermer le tireur", (m, v) => m.AvecLot14 = v),
        new Lot("lot-14b", "--avec-lot-14b", "étalonnage de la précision du tireur (coefficient 4)", (m, v) => m.AvecPrecisionEtalonnee = v),
        new Lot("lot-15", "--avec-lot-15", "R202 à R211 coups de pied arrêtés et cartons", (m, v) => m.AvecLot15 = v),
    };

    /// <summary>
    /// Les six règles du lot « valeur de la possession » une à une (R164 à R169) et le duel prévu : pour trouver ce qui coûte
    /// ou ce qui fait osciller le lot. Chacune garde son interrupteur dans le moteur.
    /// </summary>
    public static IReadOnlyList<Lot> SousLotsDeLaPossession { get; } = new[]
    {
        new Lot("r164-possession-a-plusieurs-coups", "", "R164", (m, v) => m.AvecPossessionAPlusieursCoups = v),
        new Lot("r165-meme-tir-partout", "", "R165", (m, v) => m.AvecMemeTirPartout = v),
        new Lot("r166-conduite-comme-le-duel", "", "R166", (m, v) => m.AvecConduiteCommeLeDuel = v),
        new Lot("r167-attente-comme-le-duel", "", "R167", (m, v) => m.AvecAttenteCommeLeDuel = v),
        new Lot("r168-tir-consomme-la-possession", "", "R168", (m, v) => m.AvecTirQuiConsommeLaPossession = v),
        new Lot("r169-attente-sans-le-meme-tir", "", "R169", (m, v) => m.AvecAttenteSansLeMemeTir = v),
        new Lot("dp-duel-prevu-comme-le-moteur", "", "duel prévu comme le moteur", (m, v) => m.AvecDuelPrevuCommeLeMoteur = v),
    };

    /// <summary>Les lots ajoutés après les seize (2026-12-24), hors des plans « seuls », « tous sauf un » et « paires » : on les demande par --lots.</summary>
    public static IReadOnlyList<Lot> LotsAjoutes { get; } = new[]
    {
        new Lot("r212-tacle-qui-vaut-le-penalty", "", "R212", (m, v) => m.AvecTacleQuiVautLePenalty = v),
        new Lot("r213-contenir-dans-sa-surface", "", "R213", (m, v) => m.AvecContenirDansSaSurface = v),
        new Lot("r214-marqueur-cote-but", "", "R214", (m, v) => m.AvecMarqueurCoteBut = v),
        new Lot("r215-receveur-garde", "", "R215", (m, v) => m.AvecReceveurGarde = v),
        new Lot("r216-coupe-vers-la-ligne-de-tir", "", "R216", (m, v) => m.AvecCoupeVersLaLigneDeTir = v),
        new Lot("r217-tir-devie", "", "R217", (m, v) => m.AvecTirDevie = v),
        new Lot("r218-passe-qui-etire", "", "R218 la passe qui étire (lot 17)", (m, v) => m.AvecPasseQuiEtire = v),
        new Lot("r219-valeur-du-centre", "", "R219 la valeur du centre (lot 18)", (m, v) => m.AvecValeurDuCentre = v),
        new Lot("r220-garde-serree", "", "R220 la garde serrée dans la surface (lot 19)", (m, v) => m.AvecGardeSerree = v),
        new Lot("r221-reception-disputee-surface", "", "R221 disputer la réception dans la surface (lot 20)", (m, v) => m.AvecReceptionDisputeeSurface = v),
        new Lot("r222-jeu-sur-les-ailes", "", "R222 le jeu sur les ailes (lot 21)", (m, v) => m.AvecJeuSurLesAiles = v),
        new Lot("r223-centres-de-l-ailier", "", "R223 les centres de l'ailier (lot 22)", (m, v) => m.AvecCentresDeLAilier = v),
        new Lot("r224-sorties-de-la-defense", "", "R224 les sorties de la défense (lot 23)", (m, v) => m.AvecSortiesDeLaDefense = v),
        new Lot("r225-hors-jeu", "", "R225 le hors-jeu vient du comportement (lot 24)", (m, v) => m.AvecHorsJeuDuComportement = v),
        new Lot("r226-fautes", "", "R226 le tacle en retard et la prudence dans sa surface (lot 24)", (m, v) => m.AvecFautesDeContact = v),
        new Lot("r227-degagement-de-premiere", "", "R227 le dégagement de première (lot 25)", (m, v) => m.AvecDegagementDePremiere = v),
        new Lot("r228-tacles-mesures", "", "R228 les tacles mesurés (lot 25)", (m, v) => m.AvecTaclesMesures = v),
        new Lot("r229-gardien-de-pres", "", "R229 le gardien de près bloque (lot 26)", (m, v) => m.AvecGardienQuiBloque = v),
        new Lot("r230-tirs-de-loin", "", "R230 les tirs de loin du porteur libre (lot 26)", (m, v) => m.AvecTirsDeLoin = v),
        new Lot("r231-gardien-lit-le-tireur", "", "R231 le gardien lit le tireur au jeu (lot 27)", (m, v) => m.AvecLectureDuTireur = v),
        new Lot("r232-dispersion-par-distance", "", "R232 la dispersion du tir dépend de la distance (lot 27)", (m, v) => m.AvecDispersionParDistance = v),
        new Lot("r233-pression-de-construction", "", "R233 la pression de construction (lot 28)", (m, v) => m.AvecPressionDeConstruction = v),
        new Lot("r234-ailier-jusqu-a-la-ligne", "", "R234 l'ailier va jusqu'à la ligne de but (lot 28)", (m, v) => m.AvecAilierJusquALaLigne = v),
        new Lot("r235-passe-sure", "", "R235 la passe sûre plutôt que le pari (lot 29)", (m, v) => m.AvecPasseSure = v),
        new Lot("r236-choix-du-lob", "", "R236 le lob passe par-dessus une ligne fermée (lot 29)", (m, v) => m.AvecChoixDuLob = v),
        new Lot("r237-passe-de-retrait", "", "R237 la passe de retrait plutôt que le pari (lot 30)", (m, v) => m.AvecPasseDeRetrait = v),
        new Lot("r238-cout-d-une-perte", "", "R238 le coût d'une perte au-dessus du plancher de la carte de fond (lot 31)", (m, v) => m.AvecCoutDUnePerte = v),
        new Lot("r240-retrait-hors-tiers-offensif", "", "R240 la passe de retrait hors du tiers offensif (lot 31)", (m, v) => m.AvecRetraitHorsTiersOffensif = v),
        new Lot("r241-retenue", "", "R241 la retenue du défenseur proche, faute de contact sans tacle (lot 32)", (m, v) => m.AvecRetenue = v),
        new Lot("r242-ballon-contre-devie", "", "R242 le ballon contré (tir, centre raté par l'adversaire) garde sa vitesse et sa direction déviée (lot 33)", (m, v) => m.AvecBallonContreDevie = v),
        new Lot("r243-tetes-de-degagement", "", "R243 la tête de dégagement : vitesse selon l'arrivée et l'élan, dispersion plus large (lot 34)", (m, v) => m.AvecTetesDeDegagement = v),
        new Lot("r244-passe-devant-sans-attendre", "", "R244 la passe sûre devant un partenaire libre se joue sans attendre, dans le tiers offensif (lot 35)", (m, v) => m.AvecPasseDevantSansAttendre = v),
        new Lot("r245-tir-devant-sans-attendre", "", "R245 le tir de bonne chance à 18 m ou moins se joue sans attendre, dans le tiers offensif (lot 35)", (m, v) => m.AvecTirDevantSansAttendre = v),
        new Lot("r246-interceptions-manquees", "", "R246 le défenseur ne touche pas à coup sûr la passe au sol qui file (lot 36)", (m, v) => m.AvecInterceptionsManquees = v),
        new Lot("r247-tir-de-loin-surface-encombree", "", "R247 le tir de loin de R230 est un repli : seulement si la surface adverse est encombrée (lot 37)", (m, v) => m.AvecTirDeLoinSurfaceEncombree = v),
        new Lot("r248-geste-de-frappe", "", "R248 le tireur a un geste : le tir du pied part « tir.geste » pas après la décision, le défenseur qui ferme peut le contrer (lot 38)", (m, v) => m.AvecGesteDeFrappe = v),
        new Lot("r249-elan-du-defenseur", "", "R249 le passeur lit l'élan du défenseur : la ligne d'une passe au sol est lue avec la vitesse du moment des adversaires (lot 39)", (m, v) => m.AvecElanDuDefenseur = v),
        new Lot("r250-ecran-sur-la-lobee", "", "R250 un adversaire planté sur la ligne de la passe lobée, tout près du passeur, la gêne : sa réussite estimée baisse (lot 39)", (m, v) => m.AvecEcranSurLaLobee = v),
        new Lot("r251-passe-risquee-rare", "", "R251 la passe à ligne coupée (ou lobée sous un écran) ne se tente que si le passeur est confiant (tirage rare) et assez précis pour la faire passer (lot 40)", (m, v) => m.AvecPasseRisqueeRare = v),
        new Lot("r252-marqueur-du-receveur", "", "R252 avec R249, un défenseur lancé qui vient sur le receveur ne ferme pas la ligne : la réception, pas la passe (lot 40)", (m, v) => m.AvecMarqueurDuReceveur = v),
        new Lot("r253-centre-estime-comme-un-centre", "", "R253 avec R223, la passe lobée vers la surface s'estime comme un centre : la réussite estimée est plafonnée par la réussite réelle des centres de cette hauteur (Wyscout) (lot 41)", (m, v) => m.AvecCentreEstimeCommeUnCentre = v),
        new Lot("r254-relance-du-defenseur", "", "R254 le porteur pressé de son tiers défensif qui allait conduire ou attendre joue la passe courte sûre, latérale ou en retrait (lot 41)", (m, v) => m.AvecRelanceDuDefenseur = v),
        new Lot("r255-appels-anticipes", "", "R255 avec R179, les attaquants partent vers la surface avant que le joueur large n'entre dans le dernier tiers : ils partent plus tôt, mais la surface ne se remplit pas pour autant (mesuré au lot 42)", (m, v) => m.AvecAppelsAnticipes = v),
        new Lot("r256-repli-de-la-ligne", "", "R256 quand un adversaire tient le ballon sur l'aile du dernier tiers, la ligne défensive se replie dans la surface (lot 43)", (m, v) => m.AvecRepliDeLaLigne = v),
        new Lot("r257-les-milieux-suivent", "", "R257 avec R256, les milieux qui tiennent leur place de photo descendent du même nombre de mètres que la ligne (lot 43)", (m, v) => m.AvecLesMilieuxQuiSuivent = v),
        new Lot("r258-contre-pressing", "", "R258 à la perte du ballon en jeu, les joueurs de champ les plus proches (hors ligne défensive et défenseur désigné) vont presser le ballon pendant cinq secondes (lot 44)", (m, v) => m.AvecContrePressing = v),
        new Lot("r259-ferme-la-course", "", "R259 le porteur qui avance entouré depuis plus de deux secondes voit un défenseur de devant le cadrer (lot 44)", (m, v) => m.AvecFermeLaCourse = v),
        new Lot("r260-porteur-libre-avance", "", "R260 le porteur sans adversaire à moins de quatre mètres qui allait temporiser conduit à la place (lot 44)", (m, v) => m.AvecPorteurLibreAvance = v),
        new Lot("r261-degagement-dernier-recours", "", "R261 le porteur qui allait dégager joue la passe à un coéquipier libre et sûr quand il y en a un (lot 45)", (m, v) => m.AvecDegagementEnDernierRecours = v),
        new Lot("r262-degagement-vers-la-touche", "", "R262 le dégagement choisi part vers la touche, du côté opposé à l'adversaire le plus proche, au lieu de partir droit vers le but adverse (lot 45)", (m, v) => m.AvecDegagementVersLaTouche = v),
        new Lot("r263-deuxieme-defenseur-tacle", "", "R263 un défenseur à portée qui n'est pas le désigné tacle quand il estime gagner le ballon et que le désigné ne tacle pas (lot 45)", (m, v) => m.AvecDeuxiemeDefenseurTacle = v),
        new Lot("r264-dispersion-selon-la-vitesse", "", "R264 l'erreur de direction d'une passe ou d'un centre croît avec la vitesse du ballon, comme celle d'un tir (lot 46)", (m, v) => m.AvecDispersionSelonLaVitesse = v),
        new Lot("r265-presseur-non-surpris", "", "R265 celui qui presse le passeur (à pression.rayon ou moins) lit sa passe au sol : son rayon de contact est complet dès la frappe (lot 46)", (m, v) => m.AvecPresseurNonSurpris = v),
        new Lot("r266-pas-de-retour-sans-appel", "", "R266 devant le but, le porteur ne rend pas la passe à celui qui vient de la lui donner tant que celui-là n'a pas bougé : un-deux oui, ping-pong non (lot 47)", (m, v) => m.AvecPasDeRetourSansAppel = v),
        new Lot("r267-pas-de-passe-de-contact", "", "R267 devant le but, pas de passe de cinq mètres ou moins qui ne rapproche pas du but d'au moins trois mètres (lot 47)", (m, v) => m.AvecPasDePasseDeContact = v),
        new Lot("r268-le-centre-part-de-pres", "", "R268 l'ailier ne centre pas de plus loin de la ligne de but que n'en part 90 % des centres réels : il joue la mieux notée des autres options (lot 48)", (m, v) => m.AvecLeCentreDePres = v),
        new Lot("r269-pas-d-entree-sur-un-receveur-marque", "", "R269 pas de passe qui entre dans la zone de 25 m vers un receveur à 2 m ou moins d'un adversaire (lot 48)", (m, v) => m.AvecPasDEntreeSurUnReceveurMarque = v),
        new Lot("r270-la-relance-ne-s-eternise-pas", "", "R270 le porteur qui garde le ballon dans son tiers défensif plus longtemps que presque tous les joueurs réels (5,5 s) joue la passe au sol sûre et franche qu'il a au lieu de conduire ou d'attendre (lot 49)", (m, v) => m.AvecLaRelanceNeSEternisePas = v),
        new Lot("r271-le-dribble-s-engage", "", "R271 le porteur qui avance avec un adversaire devant lui à portée tente de le dribbler, avec une part par tiers du terrain tirée des dribbles tentés du réel (lot 50)", (m, v) => m.AvecLeDribbleSEngage = v),
        new Lot("r272-arret-devie-par-la-main", "", "R272 le ballon repoussé par le gardien est la réflexion du tir sur sa main inclinée : il revient devant près du corps et part sur le côté ou vers la ligne au bout du plongeon (lot 51)", (m, v) => m.AvecArretDevieParLaMain = v),
        new Lot("r273-corps-en-mouvement", "", "R273 le défenseur qui touche un ballon qu'il ne contrôle pas près de son but le dévie comme un corps en mouvement : s'il recule, le ballon part vers sa ligne de but (lot 51)", (m, v) => m.AvecCorpsEnMouvement = v),
        new Lot("r274-le-porteur-libre-regarde", "", "R274 le porteur sans adversaire à 4 m ou moins ne lâche pas le ballon à la première décision (0,5 s après le contrôle) : il joue sa meilleure conduite sûre au lieu de la passe (lot 52)", (m, v) => m.AvecLePorteurLibreRegarde = v),
        new Lot("r275-la-passe-qui-ne-rapporte-rien", "", "R275 le porteur sans adversaire à 4 m ou moins ne joue pas une passe dont le lieu d'arrivée ne vaut pas plus que celui de sa meilleure conduite sûre : il conduit (lot 52)", (m, v) => m.AvecLaPasseQuiNeRapporteRien = v),
        new Lot("r276-l-attente-ne-dure-pas", "", "R276 le porteur qui vient d'attendre une seconde de suite (deux décisions de temporisation) joue sa mieux notée des autres options au lieu d'attendre encore (lot 53)", (m, v) => m.AvecLAttenteNeDureQuUnTemps = v),
        new Lot("r277-le-porteur-lance-garde-son-cap", "", "R277 le porteur lancé à 3 m/s ou plus ne choisit pas une conduite qui lui demande un virage de 90° ou plus quand une conduite sûre lui demande moins (lot 53)", (m, v) => m.AvecLePorteurLanceGardeSonCap = v),
        new Lot("r278-la-course-avec-le-ballon", "", "R278 le porteur qui conduit le ballon plafonne à 0,94 de sa vitesse maximale (au lieu de 0,8) et garde 0,76 de son accélération : la course avec ballon mesurée sur 52 professionnels (lot 54)", (m, v) => m.AvecLaCourseAvecLeBallon = v),
        new Lot("r279-le-porteur-ne-freine-pas-pour-son-point-vise", "", "R279 le porteur qui conduit le ballon ne freine pas pour s'arrêter sur le point qu'il vise à 5 m : il court sans freinage, comme vers un ballon au sol (lot 54)", (m, v) => m.AvecLePorteurNeFreinePasPourSonPointVise = v),
        new Lot("r280-le-porteur-garde-son-axe", "", "R280 le porteur qui court et vient de conduire garde l'option de sa conduite (but, aile, gauche, droite) tant que la nouvelle ne la dépasse pas de plus que le bruit de ses notes ne le permet (lot 55)", (m, v) => m.AvecLePorteurGardeSonAxe = v),
        new Lot("r281-le-defenseur-de-devant-sort", "", "R281 le défenseur le plus proche devant le porteur qui avance, et un second, courent sur lui (lot 55)", (m, v) => m.AvecLeDefenseurDeDevantSort = v),
        new Lot("r282-le-receveur-lance-garde-sa-vitesse", "", "R282 le receveur qui court à 3 m/s ou plus quand il obtient le ballon continue sa course pendant son contrôle au lieu de freiner sur place (lot 56)", (m, v) => m.AvecLeReceveurLanceGardeSaVitesse = v),
        new Lot("r283-la-reprise-part-deja-vers-l-avant", "", "R283 à la première conduite qui suit le contrôle, la course du receveur lancé est tournée vers la direction demandée, de 45° au plus, en perdant au plus 10 % de sa vitesse (lot 56)", (m, v) => m.AvecLaReprisePartDejaVersLAvant = v),
        new Lot("r284-le-defenseur-de-devant-engage", "", "R284 le défenseur couvert ou dernier qui a devant lui le porteur qui court à 3 m/s ou plus tacle dès la chance estimée de 0,5 au lieu de 0,7 (lot 57)", (m, v) => m.AvecLeDefenseurDeDevantEngage = v),
        new Lot("r285-le-defenseur-cadre-sur-la-trajectoire", "", "R285 le désigné qui cadre le porteur qui court à 3 m/s ou plus vers son but se place sur la trajectoire du porteur, à 2 m, et non sur la ligne qui va au centre du but (lot 57)", (m, v) => m.AvecLeDefenseurCadreSurLaTrajectoire = v),
        new Lot("r286-le-ballon-vite-et-haut-ne-se-controle-pas", "", "R286 un ballon en l'air qui arrive vite sur un receveur pressé se contrôle mal : la chance de rater monte avec la vitesse et la pression, et au premier contact d'un corner centré la difficulté est entière (lot 58)", (m, v) => m.AvecLeBallonViteEtHautNeSeControlePas = v),
        new Lot("r287-le-geste-suivant-n-est-pas-parfait", "", "R287 le receveur qui vient de contrôler un ballon difficile dribble moins sûrement et tire moins juste pendant 2 s (lot 58)", (m, v) => m.AvecLeGesteSuivantNEstPasParfait = v),
        new Lot("r288-le-bonus-ne-fait-pas-gagner-le-pari", "", "R288 la passe que seul le bonus d'aile fait gagner, alors qu'elle est plus risquée que de garder le ballon (réussite estimée sous 0,7 ou ligne fermée par la course d'un défenseur), n'est pas jouée : le porteur joue l'option où il garde le ballon qui la battait sans le bonus (lot 59)", (m, v) => m.AvecLeBonusNeFaitPasGagnerLePari = v),
        new Lot("r289-la-contre-attaque-se-conduit", "", "R289 dans les 8 s qui suivent la prise du ballon en jeu, avec au plus 5 adversaires de champ devant le ballon, le porteur qui allait passer ou attendre pour un avantage que son bruit de jugement renverse déjà conduit, s'il a de la place devant lui (lot 59)", (m, v) => m.AvecLaContreAttaqueSeConduit = v),
        new Lot("r290-l-attente-en-course-ne-s-arrete-pas", "", "R290 le porteur qui temporise en courant à 2 m/s ou plus, sans adversaire de champ à moins de 1,5 m, ralentit jusqu'à un trot de 2 m/s au lieu de s'arrêter net sur place (lot 60)", (m, v) => m.AvecLAttenteEnCourseNeSArretePas = v),
        new Lot("r291-le-porteur-libre-court-a-sa-vitesse-avec-ballon", "", "R291 le porteur qui conduit sans adversaire de champ à moins de 8 m plafonne à 0,94 de sa vitesse maximale (au lieu de 0,8), sans freiner pour son point visé ni perdre d'accélération (lot 60)", (m, v) => m.AvecLePorteurLibreCourtAVitesseReelle = v),
        new Lot("r292-le-porteur-que-rien-ne-presse-avance", "", "R292 le porteur qui allait temporiser, sans adversaire de champ à moins de 2 m et sans coéquipier qui s'offre (devant lui, libre, qui court vers l'avant), joue la conduite la mieux notée dont la réussite est d'au moins 0,7 (lot 61)", (m, v) => m.AvecLePorteurQueRienNePresseAvance = v),
        new Lot("r293-l-attente-sert-a-proteger", "", "R293 la note de la temporisation ne compte le gain de l'attente du démarquage (la meilleure passe dans une demi-seconde) que si un adversaire de champ est à moins de 2 m du porteur ou si un coéquipier s'offre ; sinon elle vaut garder le ballon (lot 61)", (m, v) => m.AvecLAttenteSertAProteger = v),
        new Lot("r294-le-duel-prevu-ne-juge-que-l-engagement", "", "R294 le tacle que le porteur prévoit pour une conduite ne compte que dans les 5 pas (decision.periode) qu'il engage, pas dans les 3 s du duel déroulé (lot 62)", (m, v) => m.AvecLeDuelNeJugeQueLEngagement = v),
        new Lot("r295-le-duel-prevu-juge-la-duree-jusqu-a-d", "", "R295 le tacle que le porteur prévoit pour une conduite ne compte que jusqu'au pas où il atteint son point visé en courant sans freiner (lot 62)", (m, v) => m.AvecLeDuelJugeLaDureeJusquaD = v),
        new Lot("r296-le-gardien-va-sur-le-ballon-qui-entre-dans-son-but", "", "R296 le gardien qui voit un ballon en l'air, qui n'est pas un tir, passer la ligne de son but dans le cadre court au point de la ligne où il passe (lot 63)", (m, v) => m.AvecLeGardienVaSurLeBallonQuiEntre = v),
        new Lot("r297-chaque-attaquant-du-coup-franc-a-son-marqueur", "", "R297 chaque attaquant que le plan d'un coup franc à 45 m ou moins envoie dans la surface a un marqueur parmi les défenseurs qui ne sont pas dans le mur, à 1 m, côté but (lot 63)", (m, v) => m.AvecChaqueAppelDuCoupFrancSonMarqueur = v),
        new Lot("r298-les-attaquants-du-coup-franc-derriere-le-cercle-du-mur", "", "R298 au coup franc à 45 m ou moins, les attaquants que le plan envoie dans la surface se tiennent à 9,15 m + 1 m du ballon au moins, derrière le mur, côté but (lot 64)", (m, v) => m.AvecLesAppelsDuCoupFrancDerriereLeCercle = v),
        new Lot("r299-le-coup-franc-proche-attend-ses-marqueurs", "", "R299 au coup franc dont le plan a des marqueurs (R297), la remise attend que chaque marqueur soit à 1 m ou moins de sa cible, ou remise.attente_max (lot 64)", (m, v) => m.AvecLeCoupFrancAttendSesMarqueurs = v),
        new Lot("lot-16", "--avec-lot-16", "R212 à R217 défendre sa surface et le tir", (m, v) => m.AvecLot16 = v),
    };

    /// <summary>Les dix règles codées du lot « jeu ouvert » une à une (R174 à R177, R179 à R184), pour trouver laquelle produit un effet (par exemple les penaltys).</summary>
    public static IReadOnlyList<Lot> SousLotsDuJeuOuvert { get; } = new[]
    {
        new Lot("jo-r174-reception-disputee", "", "R174", (m, v) => m.AvecReceptionDisputee = v),
        new Lot("jo-r175-espace-qui-vaut", "", "R175", (m, v) => m.AvecEspaceQuiVaut = v),
        new Lot("jo-r176-suite-du-choc", "", "R176", (m, v) => m.AvecSuiteDuChoc = v),
        new Lot("jo-r177-centre-vers-un-partenaire", "", "R177", (m, v) => m.AvecCentreVersUnPartenaire = v),
        new Lot("jo-r179-appels-dans-la-surface", "", "R179", (m, v) => m.AvecAppelsDansLaSurface = v),
        new Lot("jo-r180-retard-qui-ralentit", "", "R180", (m, v) => m.AvecRetardQuiRalentit = v),
        new Lot("jo-r181-suivant-qui-sort", "", "R181", (m, v) => m.AvecSuivantQuiSort = v),
        new Lot("jo-r182-tacle-sur-la-situation", "", "R182", (m, v) => m.AvecTacleSurLaSituation = v),
        new Lot("jo-r183-faute-du-retard", "", "R183", (m, v) => m.AvecFauteDuRetard = v),
        new Lot("jo-r184-dernier-qui-engage", "", "R184", (m, v) => m.AvecDernierQuiEngage = v),
    };

    /// <summary>
    /// La configuration CANDIDATE : les treize options que la fiche d'arrêt et le lot 15 exigent ensemble (celles de la commande
    /// « --avec-lot-15 »). Ni R115 (éteinte par décision de Raphaël) ni R161 (sortie gardée, à récrire) n'en font partie.
    /// Fermeture des lignes et sortir ou tenir y sont, avec la défense collective, comme dans l'option du même nom.
    /// </summary>
    public static IReadOnlyList<string> Candidate { get; } = new[]
    {
        "fermeture-des-lignes", "sortir-ou-tenir", "pressing-sur-la-passe", "tir-et-gardien", "valeur-du-jeu", "defense-collective",
        "corrections-du-diagnostic", "valeur-de-la-possession", "contacts-et-duels", "jeu-ouvert", "lot-12", "lot-13", "lot-14", "lot-14b", "lot-15",
    };

    public static Lot Trouver(string cle) =>
        Lots.Concat(SousLotsDeLaPossession).Concat(SousLotsDuJeuOuvert).Concat(LotsAjoutes).FirstOrDefault(l => l.Cle == cle)
        ?? throw new ErreurDeCommande($"Lot inconnu : « {cle} ». Lots possibles : {string.Join(", ", Lots.Select(l => l.Cle))}.");

    /// <summary>Règle un moteur NEUF : seuls les lots demandés sont allumés ; la défense collective allume aussi les lots 1 et 2, comme l'option du même nom.</summary>
    public static void Appliquer(MoteurAgents moteur, IEnumerable<string> allumes)
    {
        var set = new HashSet<string>(allumes);
        foreach (string cle in set) Trouver(cle);
        foreach (Lot l in Lots) if (set.Contains(l.Cle)) l.Regler(moteur, true);
        foreach (Lot l in SousLotsDeLaPossession) if (set.Contains(l.Cle)) l.Regler(moteur, true);
        foreach (Lot l in SousLotsDuJeuOuvert) if (set.Contains(l.Cle)) l.Regler(moteur, true);
        foreach (Lot l in LotsAjoutes) if (set.Contains(l.Cle)) l.Regler(moteur, true);
        if (set.Contains("defense-collective")) { moteur.AvecFermetureDesLignes = true; moteur.AvecSortirOuTenir = true; }
    }

    /// <summary>Le nom d'une configuration pour un tableau : « base » si rien n'est allumé, sinon les lots dans l'ordre.</summary>
    public static string Nom(IEnumerable<string> allumes)
    {
        var set = new HashSet<string>(allumes);
        if (set.Count == 0) return "base";
        if (set.SetEquals(Candidate)) return "candidate";
        string[] ordre = Lots.Concat(SousLotsDeLaPossession).Concat(SousLotsDuJeuOuvert).Concat(LotsAjoutes).Select(l => l.Cle).Where(set.Contains).ToArray();
        return string.Join("+", ordre);
    }
}

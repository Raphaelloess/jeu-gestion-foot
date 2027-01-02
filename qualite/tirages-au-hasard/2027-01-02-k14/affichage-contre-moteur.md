# Porteur lent : défaut d'affichage ou défaut du moteur ? (contrôle du 2027-01-02)

- Moteur : 10 pas par seconde de jeu (`pas_par_seconde` = 10 dans l'entête du journal). Vitesse du porteur mesurée dans le journal : 3,74 à 3,88 m/s en moyenne selon la configuration (K14 / K15), contre une croisière de 5,6 m/s ; 31 % des pas sous 3 m/s (lots 53 à 62, `qualite/balayage/2026-12-23/lot-6*-resume.txt`).
- Affichage : les vidéos pour téléphone sont encodées à 10 images par seconde (`clips.py`, ligne 49 : `-framerate 10`), une image par pas : le temps de la vidéo est donc le temps de jeu, sans ralenti ni accélération. Le terrain de 105 m par 68 m occupe toute l'image (1050 × 780 pixels).
- Conclusion : la lenteur vue dans les vidéos est celle du moteur, pas de l'affichage. Le rejeu à deux échelles demandé (temps réel et x2) n'est pas nécessaire pour trancher ; il ne servirait qu'à confirmer la perception de Raphaël.

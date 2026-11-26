// ============================================================================
// PROJET METEORES - ENSC 2026
// Conventions de nommage :
// - Variables : camelCase (ex: ligneJoueur)
// - Sous-programmes : verbe à l'infinitif en PascalCase (ex: AfficherGrille)
// - Contenu de la matrice : 0 = vide, 1 = rocher, 2 = astronaute
// ============================================================================


// ============================================================================
// ZONE 1 : PROGRAMME PRINCIPAL (Géré par Membre 2)
// ============================================================================

// 1. Choix du mode de jeu (Normal 10x15 ou Facile réduit)
bool modeFacile = ChoisirModeJeu();

int hauteur = 10;
int largeur = 15;
if (modeFacile)
{
    hauteur = 6;
    largeur = 8;
}

// 2. Déclaration des variables principales du jeu
int[,] grille = new int[hauteur, largeur];
int ligneJoueur = hauteur - 1;
int colJoueur = largeur / 2;
int score = 0;
bool partieEnCours = true;
bool victoire = false;
Random alea = new Random();

// 3. Initialisation du plateau
InitialiserGrille(grille, ref ligneJoueur, ref colJoueur);

// 4. Boucle principale du jeu
while (partieEnCours)
{
    AfficherGrille(grille, score);

    // Lecture de la touche appuyée (sans l'afficher dans la console)
    ConsoleKeyInfo touche = Console.ReadKey(true);

    if (touche.Key == ConsoleKey.Q)
    {
        partieEnCours = false;
    }
    else if (touche.Key == ConsoleKey.LeftArrow)
    {
        DeplacerAstronaute(grille, ref ligneJoueur, ref colJoueur, -1);
    }
    else if (touche.Key == ConsoleKey.RightArrow)
    {
        DeplacerAstronaute(grille, ref ligneJoueur, ref colJoueur, 1);
    }
    else if (touche.Key == ConsoleKey.Spacebar)
    {
        // Demander la direction de poussée (gauche ou droite)
        PousserRocher(grille, ligneJoueur, colJoueur);
    }

    // Mise à jour de la physique (chute du joueur et des rochers)
    if (partieEnCours)
    {
        AppliquerGraviteJoueur(grille, ref ligneJoueur, colJoueur, ref partieEnCours);
        GenererRocher(grille, alea);
        FaireTomberRochers(grille, ligneJoueur, colJoueur, ref partieEnCours, ref score);

        // Vérification de la sortie du trou (ligne 0 atteinte)
        if (VerifierVictoire(ligneJoueur))
        {
            victoire = true;
            partieEnCours = false;
        }
    }
}

// 5. Écran de fin de partie
AfficherFinPartie(victoire, score);


// ============================================================================
// ZONE 2 : INTERFACE, ROCHERS ET SCORE (Géré par Membre 2)
// ============================================================================

bool ChoisirModeJeu()
{
    // TODO Membre 2 : Afficher le titre, les règles et demander Normal (1) ou Facile (2)
    return false;
}

void AfficherGrille(int[,] grille, int score)
{
    // TODO Membre 2 : Effacer la console (Console.Clear), afficher le score,
    // les bords de la fosse, les rochers ('O'), l'astronaute ('@') avec ConsoleColor
    Console.Clear();
    Console.WriteLine($"Score : {score} | Flèches : bouger | Espace : pousser | Q : quitter");
}

void GenererRocher(int[,] grille, Random alea)
{
    // TODO Membre 2 : Choisir une colonne aléatoire en haut (ligne 0)
    // Si la case est vide (0), y placer un rocher (1)
}

void FaireTomberRochers(int[,] grille, int ligneJoueur, int colJoueur, ref bool partieEnCours, ref int score)
{
    // TODO Membre 2 : Parcourir la matrice de bas en haut.
    // Si un rocher (1) a du vide (0) dessous, il descend d'une case.
    // S'il tombe juste au-dessus de l'astronaute (2), partieEnCours = false (écrasé).
}

void AfficherFinPartie(bool victoire, int score)
{
    // TODO Membre 2 : Afficher Bravo ou Game Over avec le score final
}


// ============================================================================
// ZONE 3 : JOUEUR, DÉPLACEMENTS ET GRAVITÉ (Géré par Membre 1)
// ============================================================================

void InitialiserGrille(int[,] grille, ref int ligneJoueur, ref int colJoueur)
{
    // TODO Membre 1 : Remplir la matrice de 0 (vide)
    // Placer l'astronaute (2) tout en bas au milieu (ligneJoueur, colJoueur)
}

void DeplacerAstronaute(int[,] grille, ref int ligneJoueur, ref int colJoueur, int direction)
{
    // TODO Membre 1 : direction vaut -1 (gauche) ou +1 (droite).
    // - Vérifier qu'on ne sort pas des bords de la matrice.
    // - Si la case à côté est vide (0), déplacer l'astronaute.
    // - Si la case à côté contient 1 rocher (1) ET que la case au-dessus est vide (0),
    //   l'astronaute monte sur ce rocher (escalade de 1 unité max).
}

void AppliquerGraviteJoueur(int[,] grille, ref int ligneJoueur, int colJoueur, ref bool partieEnCours)
{
    // TODO Membre 1 : Tant que la case sous l'astronaute est vide (0),
    // le faire descendre et compter la hauteur de chute.
    // Si la chute dépasse 3 rochers de haut, partieEnCours = false (mort de chute).
}

void PousserRocher(int[,] grille, int ligneJoueur, int colJoueur)
{
    // TODO Membre 1 : Lire la direction souhaitée (flèche gauche ou droite).
    // Vérifier qu'il y a un seul rocher à côté et du vide derrière lui.
    // Déplacer le rocher horizontalement (la gravité le fera tomber ensuite).
}

bool VerifierVictoire(int ligneJoueur)
{
    // TODO Membre 1 : Retourner true si l'astronaute est tout en haut (ligneJoueur == 0)
    return false;
}

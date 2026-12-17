using System.Xml.Schema;

namespace Puissance4
{
    internal class Program
    {

       
        static bool DiagonalDroiteAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int i = 0; i < nbLignes - 3; i++)
            {
                for (int j = 0; j < nbColonnes - 3; j++)
                {
                    int player = gameTab[i, j];
                    if (player != 0 &&
                        player == gameTab[i + 1, j + 1] &&
                        player == gameTab[i + 2, j + 2] &&
                        player == gameTab[i + 3, j + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool DiagonalGaucheAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int i = 0; i < nbLignes - 3; i++)
            {
                for (int j = 3; j < nbColonnes; j++)
                {
                    int player = gameTab[i, j];
                    if (player != 0 &&
                        player == gameTab[i + 1, j - 1] &&
                        player == gameTab[i + 2, j - 2] &&
                        player == gameTab[i + 3, j - 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool HorizontalAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int i = 0; i < nbLignes; i++)
            {
                for (int j = 0; j < nbColonnes - 3; j++)
                {
                    int player = gameTab[i, j];
                    if (player != 0 &&
                        player == gameTab[i, j + 1] &&
                        player == gameTab[i, j + 2] &&
                        player == gameTab[i, j + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool VerticalAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);

            for (int j = 0; j < nbColonnes; j++)
            {
                for (int i = 0; i < nbLignes - 3; i++)
                {
                    int player = gameTab[i, j];
                    if (player != 0 &&
                        player == gameTab[i + 1, j] &&
                        player == gameTab[i + 2, j] &&
                        player == gameTab[i + 3, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }
        static bool IsFull(int[,] tab, int colonne)
        {
            return tab[0, colonne] != 0;
        }

       static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }
        static void DisplayGame(int[,] tab)
        {
            int nbLignes = tab.GetLength(0);
            int nbColonnes = tab.GetLength(1);

    
            for (int j = 0; j < nbColonnes; j++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");

            for (int i = 0; i < nbLignes; i++)
            {
                for (int j = 0; j < nbColonnes; j++)
                {
                    Console.Write("| " + PlayerToChar(tab[i,j]) + " ");
                }
                Console.WriteLine("|");

                
                for (int j = 0; j < nbColonnes; j++)
                {
                    Console.Write("+---");
                }
                Console.WriteLine("+");
            }

            
            for (int j = 0; j < nbColonnes; j++)
            {
                Console.Write("  " + (j + 1) + " ");
            }
            Console.WriteLine();
        }
        

        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return '0';
            }
            else if (player == 2)
            {
                return 'X';
            }
            else
            {
                return ' ';
            }
        }
        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0);i++)
            {
                for  (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }
        }
        static void Main(string[] args)
        {
            /* -- Test Etape 1 : New Game -- 
            int[,] gameTab =
            {
                { 1, 2, 1, 2, 1, 2, 1 },
                { 2, 1, 2, 1, 2, 1, 2 },
                { 1, 2, 1, 2, 1, 2, 1 },
                { 2, 1, 2, 1, 2, 1, 2 },
                { 1, 2, 1, 2, 1, 2, 1 },
                { 2, 1, 2, 1, 2, 1, 2 }
             };
            NewGame(gameTab);

            Console.WriteLine("Case [0,0] : " + gameTab[0, 0]);
            Console.WriteLine("Case [5,6] : " + gameTab[5, 6]);
            
            // --- Test Etape 2 : PlayerToChar ---
            Console.WriteLine("Joueur 0 (vide) : [" + PlayerToChar(0) + "]");
            Console.WriteLine("Joueur 1 : [" + PlayerToChar(1) + "]");
            Console.WriteLine("Joueur 2 : [" + PlayerToChar(2) + "]");
            */
            /* -- TEST Etape 3 : Display Game ---
            int[,] gameTab =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 2, 0, 1, 0 },
                { 0, 0, 1, 1, 2, 1, 0 },
                { 0, 0, 2, 2, 1, 2, 0 },
                { 0, 1, 2, 1, 2, 1, 2 }
            };
            DisplayGame(gameTab);
            */

            /*/ TEST IS FULL ET PLAY COLUMN
            int[,] testTab = new int[6, 7];
            PlayColumn(testTab, 2, 1);
            if (testTab[5, 2] != 1 || IsFull(testTab, 2))
            {
                throw new Exception("Échec du test : le premier jeton doit occuper le bas d'une colonne non pleine.");
            }

            PlayColumn(testTab, 2, 2);
            if (testTab[4, 2] != 2)
            {
                throw new Exception("Échec du test : le jeton suivant doit se placer au-dessus du premier.");
            }

            PlayColumn(testTab, 2, 1);
            PlayColumn(testTab, 2, 2);
            PlayColumn(testTab, 2, 1);
            PlayColumn(testTab, 2, 2);
            if (!IsFull(testTab, 2) || IsFull(testTab, 3))
            {
                throw new Exception("Échec du test : seule la colonne remplie doit être déclarée pleine.");
            }

            Console.WriteLine("Tests PlayColumn et IsFull réussis.");
            */

            /* / Test de l'alignement horizontal et vertical 
            int[,] horizontalTab = new int[6, 7];
            horizontalTab[5, 0] = 1;
            horizontalTab[5, 1] = 1;
            horizontalTab[5, 2] = 1;
            horizontalTab[5, 3] = 1;
            if (!HorizontalAlign(horizontalTab) || VerticalAlign(horizontalTab))
            {
                throw new Exception("Échec du test : l'alignement horizontal n'est pas détecté correctement.");
            }

            int[,] verticalTab = new int[6, 7];
            verticalTab[0, 3] = 2;
            verticalTab[1, 3] = 2;
            verticalTab[2, 3] = 2;
            verticalTab[3, 3] = 2;
            if (!VerticalAlign(verticalTab) || HorizontalAlign(verticalTab))
            {
                throw new Exception("Échec du test : l'alignement vertical n'est pas détecté correctement.");
            }

            int[,] emptyTab = new int[6, 7];
            if (HorizontalAlign(emptyTab) || VerticalAlign(emptyTab))
            {
                throw new Exception("Échec du test : un plateau vide ne doit pas contenir d'alignement.");
            }

            Console.WriteLine("Tests d'alignement réussis.");
            */

            int[,] g0 = new int[6, 7];

            int[,] g1 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 1, 0, 0, 0, 0 },
                { 0, 0, 1, 2, 0, 0, 0 },
                { 0, 0, 1, 2, 0, 0, 0 },
                { 0, 0, 1, 2, 0, 0, 0 }
            };

            int[,] g2 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 2, 2, 0, 0, 0 },
                { 0, 1, 1, 1, 1, 2, 0 }
            };

            int[,] g3 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 2, 0 },
                { 0, 0, 1, 1, 2, 1, 0 },
                { 0, 1, 2, 2, 1, 2, 0 },
                { 0, 1, 2, 1, 2, 1, 2 }
            };

            int[,] g4 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 2, 0, 0, 0, 0, 0 },
                { 0, 1, 2, 1, 1, 0, 0 },
                { 0, 2, 1, 2, 2, 1, 0 },
                { 2, 1, 2, 1, 2, 1, 0 }
            };

            int[,] g5 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 2, 0, 1, 0 },
                { 0, 0, 1, 1, 2, 1, 0 },
                { 0, 0, 2, 2, 1, 2, 0 },
                { 0, 1, 2, 1, 2, 1, 2 }
            };

            int[,] g6 =
            {
                { 0, 0, 0, 0, 0, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 2 },
                { 2, 0, 0, 0, 0, 0, 2 }
            };

            int[,] g7 =
            {
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0 },
                { 2, 2, 2, 1, 2, 2, 0 },
                { 1, 1, 1, 2, 1, 1, 1 }
            };

            int[][,] grilles = { g0, g1, g2, g3, g4, g5, g6, g7 };
            for (int i = 0; i < grilles.Length; i++)
            {
                int[,] grille = grilles[i];
                Console.WriteLine("G{0} : {1} {2} {3} {4}", i,
                    VerticalAlign(grille), HorizontalAlign(grille),
                    DiagonalDroiteAlign(grille), DiagonalGaucheAlign(grille));
            }
        }
    }
}

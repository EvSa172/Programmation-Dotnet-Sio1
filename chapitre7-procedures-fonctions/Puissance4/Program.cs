using System.Reflection.PortableExecutable;
using System.Xml.Schema;

namespace Puissance4
{
    internal class Program
    {

        static bool Win(int[,] gameTab)
        {
            return VerticalAlign(gameTab) || HorizontalAlign(gameTab) || DiagonalDroiteAlign(gameTab) || DiagonalGaucheAlign(gameTab);
            
        }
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

            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);

            int currentPlayer = 1;
            bool victoire = false;

            do
            {
                Console.Clear();
                DisplayGame(gameTab);
                Console.WriteLine();
                int colIndex;
                bool saisieValide;

                do
                {
                    Console.WriteLine($"Joueur {currentPlayer} ({PlayerToChar(currentPlayer)}), choisissez une colonne (1-7) :");
                    int saisie = int.Parse(Console.ReadLine());
                    colIndex = saisie - 1;

                    if (colIndex < 0 || colIndex >= gameTab.GetLength(1))
                    {
                        Console.WriteLine("Colonne invalide. Veuillez choisir une colonne entre 1 et 7.");
                        saisieValide = false;
                    }
                    else if (IsFull(gameTab, colIndex))
                    {
                        Console.WriteLine("Cette colonne est pleine. Veuillez choisir une autre colonne.");
                        saisieValide = false;
                    }
                    else
                    {
                        saisieValide = true;
                    }
                                                    
                }
                while (!saisieValide);

                PlayColumn(gameTab, colIndex, currentPlayer);

                if (Win(gameTab))
                {
                    victoire = true;
                }
                else
                {
                    currentPlayer = NextPlayer(currentPlayer);
                }

            }
            while (!victoire);
            Console.Clear();
            DisplayGame(gameTab);
            Console.WriteLine($"Félicitations ! Le joueur {currentPlayer} ({PlayerToChar(currentPlayer)}) a gagné !");


        }
    }
}

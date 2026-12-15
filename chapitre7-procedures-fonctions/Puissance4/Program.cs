using System.Xml.Schema;

namespace Puissance4
{
    internal class Program
    {

       /* static int NextPlayer(int player)
        {

        }*/
        static void DisplayGame(int[,] tab)
        {
            int nbLignes = tab.GetLength(0);
            int nbColonnes = tab.GetLength(1);

            // Ligne qui sépare le haut 
            for (int j = 0; j < nbColonnes; j++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");

            // Parcours les lignes et colonnes 
            for (int i = 0; i < nbLignes; i++)
            {
                for (int j = 0; j < nbColonnes; j++)
                {
                    Console.Write("| " + PlayerToChar(tab[i,j]) + " ");
                }
                Console.WriteLine("|");

                // Séparation des lignes sous les lignes de chaque case
                for (int j = 0; j < nbColonnes; j++)
                {
                    Console.Write("+---");
                }
                Console.WriteLine("+");
            }

            // Numéro des colonnes en bas (1 à 7)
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
            // -- TEST Etape 3 : Display Game ---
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
            

            
        }
    }
}

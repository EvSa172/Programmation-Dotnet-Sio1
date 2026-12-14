namespace Puissance_4
{
    internal class Program
    {
        // initalise le plateau de jeu avec des 0       
        static void NewGame(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    gameTab[i, j] = 0;
                }
            }
        }   
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6,7];
            NewGame(gameTab);
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    Console.Write(gameTab[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
        
namespace Fiche_Héros
{
    internal class Program
    {

        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }
        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            return $"{pseudo}.{classe}@{serveur}";
        }
        static void AfficherFicheJoueur(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("================================");
            Console.WriteLine(TagJoueur(pseudo, classe, serveur));
            Console.WriteLine($"Niveau: {niveau}");
            Console.WriteLine($"XP pour le niveau suivant: {ExperienceRequise(niveau)}");
            Console.WriteLine("================================"); 
        }
        static void Main(string[] args)
        {
           AfficherFicheJoueur("Aldrics", "guerrier", "eu-ouest", 3);
        }
    }
}

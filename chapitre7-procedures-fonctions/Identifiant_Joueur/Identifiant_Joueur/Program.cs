namespace Identifiant_Joueur
{
    internal class Program
    {
        static string TagJoueur(string pseudo,string classe, string serveur)
        {
            return $"{pseudo}.{classe}@{serveur}";
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Entrez le pseudo du joueur :");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Entrez la classe du joueur :");
            string classe = Console.ReadLine();
            Console.WriteLine("Entrez le serveur du joueur :");
            string serveur = Console.ReadLine();

            string tag = TagJoueur(pseudo, classe, serveur);
            Console.WriteLine($"votre tag est : {tag}");
        }
    }
}

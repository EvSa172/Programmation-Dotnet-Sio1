namespace blason_héros
{
    internal class Program
    {
        static void AfficherBlason(string prenom, string nom)

        {   
           char initialePrenom = char.ToUpper(prenom[0]);
           char initialeNom = char.ToUpper(nom[0]);

           Console.WriteLine($"Blason du héros : [{initialePrenom}.{initialeNom}]");
        }

        static void Main(string[] args)
        {
           Console.WriteLine("Entrez le prénom du héros :");
            string prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nom du héros :");
            string nom = Console.ReadLine();

            AfficherBlason(prenom, nom);
        }
    }
}

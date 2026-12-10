namespace QueteFonctions
{
    internal class Program
    {

        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Entrez votre niveau :");
            int niveau = int.Parse(Console.ReadLine());
            int xp = ExperienceRequise(niveau);
            Console.WriteLine($"L'expérience requise pour atteindre le niveau {niveau} est de {xp} XP.");
        }
    }
}

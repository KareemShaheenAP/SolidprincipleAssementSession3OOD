using SolidprincipleAssementSession3OOD.Models.Animals;
using SolidprincipleAssementSession3OOD.Services;

namespace SolidprincipleAssementSession3OOD
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            AnimalGame game = new AnimalGame();
            game.AddAnimal(new Dog());
            game.AddAnimal(new Cat());
            game.AddAnimal(new Eagle());
            game.AddAnimal(new Fish());
            game.AddAnimal(new Duck());
            game.AddAnimal(new Penguin());
            game.AddAnimal(new Snake());
            game.AddAnimal(new Parrot());

            Console.WriteLine("Available animals:");
            DisplayList(game.GetAnimalNames());

            Console.WriteLine("\nAnimal sounds:");
            DisplayList(game.MakeAllAnimalsSound());

            Console.WriteLine("\nAnimal movement:");
            DisplayList(game.MoveAllAnimals());

            Console.WriteLine("\nSwimming animals:");
            DisplayList(game.GetSwimmingAnimalNames());

            Console.WriteLine("\nFly:");
            DisplayList(game.MakeAnimalsFly());

            Console.WriteLine("\nSwim:");
            DisplayList(game.MakeAnimalsSwim());

            Console.WriteLine("\nRun:");
            DisplayList(game.MakeAnimalsRun());

            Console.WriteLine("\nCrawl:");
            DisplayList(game.MakeAnimalsCrawl());

            Console.WriteLine("\nParrot repeats:");
            DisplayList(game.AskParrotsToRepeat("Hello, player!"));
        }

        private static void DisplayList(List<string> items)
        {
            foreach (string item in items)
            {
                Console.WriteLine("- " + item);
            }
        }
    }
}

using SolidprincipleAssementSession3OOD.Interfaces;

namespace SolidprincipleAssementSession3OOD.Services
{
    public class AnimalGame
    {
        private List<IAnimal> animals = new List<IAnimal>();

        public void AddAnimal(IAnimal animal)
        {
            animals.Add(animal);
        }

        public List<string> GetAnimalNames()
        {
            List<string> names = new List<string>();
            foreach (IAnimal animal in animals)
            {
                names.Add(animal.Name);
            }
            return names;
        }

        public List<string> MakeAllAnimalsSound()
        {
            List<string> sounds = new List<string>();
            foreach (IAnimal animal in animals)
            {
                sounds.Add(animal.Name + ": " + animal.MakeSound());
            }
            return sounds;
        }

        public List<string> MoveAllAnimals()
        {
            List<string> movements = new List<string>();
            foreach (IAnimal animal in animals)
            {
                movements.Add(animal.Name + " " + animal.Move());
            }
            return movements;
        }

        public List<string> GetSwimmingAnimalNames()
        {
            List<string> names = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is ISwim)
                {
                    names.Add(animal.Name);
                }
            }
            return names;
        }

        public List<string> MakeAnimalsFly()
        {
            List<string> results = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is IFly flyingAnimal)
                {
                    results.Add(animal.Name + " " + flyingAnimal.Fly());
                }
            }
            return results;
        }

        public List<string> MakeAnimalsSwim()
        {
            List<string> results = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is ISwim swimmingAnimal)
                {
                    results.Add(animal.Name + " " + swimmingAnimal.Swim());
                }
            }
            return results;
        }

        public List<string> MakeAnimalsRun()
        {
            List<string> results = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is IRun runningAnimal)
                {
                    results.Add(animal.Name + " " + runningAnimal.Run());
                }
            }
            return results;
        }

        public List<string> MakeAnimalsCrawl()
        {
            List<string> results = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is ICrawl crawlingAnimal)
                {
                    results.Add(animal.Name + " " + crawlingAnimal.Crawl());
                }
            }
            return results;
        }

        public List<string> AskParrotsToRepeat(string words)
        {
            List<string> results = new List<string>();
            foreach (IAnimal animal in animals)
            {
                if (animal is IRepeatWords talkingAnimal)
                {
                    results.Add(animal.Name + ": " + talkingAnimal.RepeatWords(words));
                }
            }
            return results;
        }
    }
}

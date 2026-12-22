using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Parrot : Animal, IFly, IRepeatWords
    {
        public Parrot() : base("Parrot")
        {
        }

        public override string MakeSound()
        {
            return "Squawk!";
        }

        public override string Move()
        {
            return Fly();
        }

        public string Fly()
        {
            return "flies";
        }

        public string RepeatWords(string words)
        {
            return words;
        }
    }
}

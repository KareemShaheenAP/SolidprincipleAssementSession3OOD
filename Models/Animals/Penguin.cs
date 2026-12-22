using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Penguin : Animal, ISwim
    {
        public Penguin() : base("Penguin")
        {
        }

        public override string MakeSound()
        {
            return "Honk!";
        }

        public override string Move()
        {
            return Swim();
        }

        public string Swim()
        {
            return "swims";
        }
    }
}

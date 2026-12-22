using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Fish : Animal, ISwim
    {
        public Fish() : base("Fish")
        {
        }

        public override string MakeSound()
        {
            return "Blub!";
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

using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Duck : Animal, IFly, ISwim
    {
        public Duck() : base("Duck")
        {
        }

        public override string MakeSound()
        {
            return "Quack!";
        }

        public override string Move()
        {
            return Fly();
        }

        public string Fly()
        {
            return "flies";
        }

        public string Swim()
        {
            return "swims";
        }
    }
}

using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Eagle : Animal, IFly
    {
        public Eagle() : base("Eagle")
        {
        }

        public override string MakeSound()
        {
            return "Eagle Sound";
        }

        public override string Move()
        {
            return Fly();
        }

        public string Fly()
        {
            return "flies";
        }
    }
}

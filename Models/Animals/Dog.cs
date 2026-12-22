using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Dog : Animal, IRun
    {
        public Dog() : base("Dog")
        {
        }

        public override string MakeSound()
        {
            return "Woof!";
        }

        public override string Move()
        {
            return Run();
        }

        public string Run()
        {
            return "runs";
        }
    }
}

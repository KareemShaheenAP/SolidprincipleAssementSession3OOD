using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Cat : Animal
    {
        public Cat() : base("Cat")
        {
        }

        public override string MakeSound()
        {
            return "Meow!";
        }

        public override string Move()
        {
            return "walks";
        }
    }
}

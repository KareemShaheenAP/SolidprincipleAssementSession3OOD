using SolidprincipleAssementSession3OOD.Interfaces;

namespace SolidprincipleAssementSession3OOD.Models
{
    public abstract class Animal : IAnimal
    {
        protected Animal(string name)
        {
            Name = name;
        }

        public string Name { get; set; }

        public abstract string MakeSound();
        public abstract string Move();
    }
}

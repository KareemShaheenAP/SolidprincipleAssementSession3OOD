using SolidprincipleAssementSession3OOD.Interfaces;
using SolidprincipleAssementSession3OOD.Models;

namespace SolidprincipleAssementSession3OOD.Models.Animals
{
    public class Snake : Animal, ICrawl
    {
        public Snake() : base("Snake")
        {
        }

        public override string MakeSound()
        {
            return "Hiss!";
        }

        public override string Move()
        {
            return Crawl();
        }

        public string Crawl()
        {
            return "crawls";
        }
    }
}

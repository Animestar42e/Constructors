using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game myGame = new Game("CS:GO", "FPS");
            Console.WriteLine($"My Favorite Game is {myGame.title} and its genre is {myGame.genre} game!");
            Game myOtherGame = new Game();
            Console.WriteLine($"My Other Favorite Game is {myOtherGame.title} and its genre is {myOtherGame.genre} game!");





        }
    }
}

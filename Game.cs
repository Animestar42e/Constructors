using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructors
{
    class Game
    {
        public string title, genre;

      

        public Game(string titaleParam = "Unknown Title", string genreParam = "Casual")
        {
            title = titaleParam;
            genre = genreParam;
        }
    }
}

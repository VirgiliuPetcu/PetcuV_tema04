using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;

namespace tema4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Game joc = new Game(800, 600, "Joc"); 
            joc.Run(60.0); 
        }
    }
}

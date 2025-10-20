using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson3
{
    internal class Wizard: Player
    {
        public int magicLevel { get; private set; }
        public Wizard(string Name): base(Name) {
           
        }


    }
}

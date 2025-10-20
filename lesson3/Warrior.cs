using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson3
{
    internal class Warrior:Player
    {
        public bool HasSword { get; private set; }
        public Warrior(string Name) : base(Name) {
        }



    }
}

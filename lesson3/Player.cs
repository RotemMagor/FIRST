using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson3
{
    internal class Player
    {
        public string Name { get; init; }
        public int Strenght { get; private set; }
        public int HealingPoints { get; private set; }
        public Player(string name)
        {
            this.Name = name;
            Strenght = 100;
            HealingPoints = 1000;
        }
        public void Attack(Player)
        {

        }
    }
}

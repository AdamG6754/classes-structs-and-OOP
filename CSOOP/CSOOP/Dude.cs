using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSOOP
{
    internal class Dude
    {
        public string name;
        public int experience = 0;

        public Dude(string name)
        {
            this.name = name;
        }

        public virtual void PrintStatsInfo()
        {
            Console.WriteLine("Dude: " +  name + " - " + experience + " EXP");
        }

        private void Reset()
        {
            this.name = "not assigned";
            this.experience = 0;
        }
    }
}

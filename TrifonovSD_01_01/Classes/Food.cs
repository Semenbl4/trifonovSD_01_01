using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrifonovSD_01_01
{
    public class Food
    {
        public string Name { get; set; }
        public double Belok { get; set; }
        public double Uglevods { get; set; }

        public Food(string name,double belok,double uglevods)
        {
            Name = name;
            Belok = belok;
            Uglevods = uglevods;
        }

        public virtual double GetQuality()
        {
            return Uglevods * 8 + Belok * 5;
        }
    }
}

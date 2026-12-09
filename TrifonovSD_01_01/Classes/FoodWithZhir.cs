using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace TrifonovSD_01_01
{
    public class FoodWithZhir :Food
    {
        public double Zhir { get; set; }
        public FoodWithZhir(string name,double belok,double uglevods,double zhir)
            : base(name, belok, uglevods)
        {
            if (zhir < 0) throw new ArgumentException("Жиры должны быть > 0");
            Zhir = zhir;
        }

        public override double GetQuality()
        {
            double qBase = base.GetQuality();

            if(Zhir>=0 && Zhir <= 20)
            {
                return qBase * 1.2 + Zhir * 9;
            }
            else
            {
                return qBase * 1.5 + Zhir * 10;
            }
        }
    }
}

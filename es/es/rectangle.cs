using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es
{
    internal class rectangle:shape
    {
        private double baase;
        private double altezza;

        public rectangle()
        {
            this.baase = 1.0;
            this.altezza = 1.0;
        }

        public rectangle(double baase, double altezza)
        {
            this.baase = baase;
            this.altezza = altezza;
        }
        public override double area()
        {
            return baase * altezza;
        }
        public override double perimeter()
        {
            return 2 * (baase + altezza);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es
{
    internal class circle: shape
    {
        private double raggio;
        public circle()
        {
            this.raggio = 1.0;
        }
        public circle(double raggio)
        {
            this.raggio = raggio;
        }
        public override double area()
        {
            return Math.PI * Math.Pow(raggio, 2);
        }
        public override double perimeter()
        {
            return 2 * Math.PI * raggio;
        }
    }
}

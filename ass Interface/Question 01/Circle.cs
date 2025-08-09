using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_01
{
    public class Circle : ICircle
    {
        public int radius { get ; set ; }

        public double area => Math.PI*radius*radius;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle Area Is = {area}");
        }
    }
}

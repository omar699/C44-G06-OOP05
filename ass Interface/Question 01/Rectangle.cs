using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_01
{
    internal class Rectangle : IRectangle
    {
        public int width { get ; set ; }
        public int height { get; set; }

        public double area => width*height;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle Area Is = {area}");
        }
    }
}

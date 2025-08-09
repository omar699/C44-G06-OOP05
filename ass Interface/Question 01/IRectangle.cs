using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_01
{
    internal interface IRectangle : IShape
    {
        public int width {  get; set; }
        public int height { get; set; }

        

    }
}

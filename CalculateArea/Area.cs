using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculateArea
{
    public class Area
    {
        public int length;
        public int breadth;

        public int GetArea()
        {
            
            return (length * breadth);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HORASHA
{
    internal class Rectangle: Shape

    {
        private double width;
        private double height;
        public double Width 
        { 
            get { return width; } 
            set 
            {   if (value <= 0) 
                    throw new ArgumentException; 
                width = value; 
            }
        }
        public double Height 
        { 
            get { return height; } 
            set 
            {   if (value <= 0) 
                    throw new ArgumentException; 
                height = value; 
            }
        }
    }
}

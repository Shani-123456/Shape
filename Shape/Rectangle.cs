using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Rectangle:Shape
    {
        private double length;
        private double width;
        public double Length
        {
            get { return length; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("cant be");
                }
                length = value;
            }
        }
        public double Width
        {
            get { return width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("cant be");
                }
                length = value;
            }
        }
        public override double Area() {
            return length*width;
    }
        public override double Perimeter() {
            return 2*(length+width);
}
        public Rectangle(string color, double width, double length):base("Color")
        {

        }

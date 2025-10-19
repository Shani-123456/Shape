using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Shape
    {
        public string Color {  get; set; }
        public virtual double Area() { return 0; } 
        public virtual double Perimeter() {  return 0; }
        
        public Shape(string color)
        {
            this.Color = color;
           
        }
    }
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session2OOP
{
    internal struct Rectangle
    {
        double w, h;

        public void SetValues()
        {
            bool t = false;
            Console.WriteLine("Set Rectangle Values");
            do
            {
                Console.Write("Enter the Width value : ");
                t = double.TryParse(Console.ReadLine(), out w);
            } while (!t || w<0);

            do
            {
                Console.Write("Enter the High value :");
                t = double.TryParse(Console.ReadLine(), out h);
            } while (!t || h<0);
            Console.WriteLine();
        }

        public void GetArea()
        {
            Console.WriteLine($"The area of rectangle is {w *h}");
            Console.WriteLine();
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Rectangle Data: ");
            Console.WriteLine($"The Width is {w} and Height is {h}");
            Console.WriteLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Egysegteszt_Balázs_Zoltán
{
   
        public class Rectangle
        {
            static int CalculateArea(int width ,int height) 
            {
                return width * height;

            }
        
        
        
            static void Main(string[] args)
            {
                

                try
                {
                Console.Write("A téglalap egyik oldala: ");
                int width = int.Parse(Console.ReadLine());

                Console.Write("A téglalap másik oldala: ");
                int height = int.Parse(Console.ReadLine());
                int area = Rectangle.CalculateArea( width, height);
                    Console.WriteLine($"A téglalap területe: {area}");
                }
                catch (Exception)
                {
                    Console.WriteLine($"Hiba:");
                }

                Console.ReadKey();
            }
        }
}

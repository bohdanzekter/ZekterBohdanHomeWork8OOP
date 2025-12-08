using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples
{
    namespace LiskovSubstitutionPrinciple
    {
        class Rectangle
        {
            public virtual int Width { get; set; }
            public virtual int Height { get; set; }
            public int GetRectangleArea()
            {
                return Width * Height;
            }
        }
        //квадрат наслідується від прямокутника!!!
        class Square : Rectangle
        {
            public override int Width
            {
                get { return base.Width; }
                set
                {
                    base.Height = value;
                    base.Width = value;
                }
            }
            public override int Height
            {
                get { return base.Height; }
                set
                {
                    base.Height = value;
                    base.Width = value;
                }
            }
            class Program
            {
                static void Main(string[] args)
                {
                    Rectangle rect = new Square();
                    rect.Width = 5;
                    rect.Height = 10;
                    Console.WriteLine(rect.GetRectangleArea());
                    Console.ReadKey();
                }
            }
        }
    }

    namespace LiskovSubstitutionPrincipleFixed
    {

        // Спільний інтерфейс для фігур
        interface IShape
        {
            int GetArea();
        }

        class Rectangle : IShape
        {
            public int Width { get; set; }
            public int Height { get; set; }

            public int GetArea()
            {
                return Width * Height;
            }
        }

        class Square : IShape
        {
            public int SideLength { get; set; }

            public int GetArea()
            {
                return SideLength * SideLength;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Rectangle rect = new Rectangle { Width = 5, Height = 10 };
                Console.WriteLine($"Rectangle Area: {rect.GetArea()}"); // Виведе 50

                Square square = new Square { SideLength = 10 };
                Console.WriteLine($"Square Area: {square.GetArea()}"); // Виведе 100

                Console.ReadKey();
            }
        }
    }
}

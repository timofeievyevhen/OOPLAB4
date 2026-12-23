using System.Numerics;

namespace LAB4
{
    internal class Program
    {
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine(" = = = ");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b); // ab
            curr = curr.Add(curr); // ab + ab = 2ab
            // I’m not sure how to create constant factor "2" in more elegant way,
            // without knowing how IMyNumber is implemented
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            Console.WriteLine();
            Console.WriteLine();
        }

        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing a-b=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a - b) = " + a.Subtract(b));
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T curr2 = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr2);
            T diff = curr.Subtract(curr2);
            Console.WriteLine("a^2-b^2 = " + diff);
            T sum = a.Add(b);
            Console.WriteLine("a+b = " + sum);
            Console.WriteLine("(a^2-b^2)/(a+b) = " + diff.Divide(sum));
            Console.WriteLine("=== Finishing testing a-b=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            Console.WriteLine();
            Console.WriteLine();
        }

        static void testSorting()
        {
            MyFrac[] fracs =
            {
            new MyFrac(3, 4),
            new MyFrac(-1, 2),
            new MyFrac(5, 3),
            new MyFrac(-1, 3),
            new MyFrac(0, 7)
        };

            Console.WriteLine("Сортування");
            Console.WriteLine("ло: " + String.Join(", ", Array.ConvertAll(fracs, f => f.ToString())));
            Array.Sort(fracs); 
            Console.WriteLine("після:  " + String.Join(", ", Array.ConvertAll(fracs, f => f.ToString())));
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

            testSorting();

            Console.ReadKey();
            
        }
    }
}


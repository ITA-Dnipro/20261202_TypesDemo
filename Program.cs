namespace _20261202_TypesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                int k = 10;

                Console.WriteLine($"k = {k}");

                int m = 3;

                Console.WriteLine($"m = {m}");

                Console.WriteLine($"{k} / {m} = {k / m}");

                Console.WriteLine($"{k} % {m} = {k % m}");

                Console.WriteLine($"({k} - {k % m}) / {m} = {k / m}");

                Console.WriteLine($"int.MinValue = {int.MinValue}");
                Console.WriteLine($"int.MaxValue = {int.MaxValue}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            {
                uint k = 10;

                Console.WriteLine($"k = {k}");

                Console.WriteLine($"uint.MinValue = {uint.MinValue}");
                Console.WriteLine($"uint.MaxValue = {uint.MaxValue}");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            {
                byte k = 10;

                Console.WriteLine($"k = {k}");

                Console.WriteLine($"byte.MinValue = {byte.MinValue}");
                Console.WriteLine($"byte.MaxValue = {byte.MaxValue}");
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            {
                sbyte k = 10;

                Console.WriteLine($"k = {k}");

                Console.WriteLine($"sbyte.MinValue = {sbyte.MinValue}");
                Console.WriteLine($"sbyte.MaxValue = {sbyte.MaxValue}");
            }

            Console.ForegroundColor = ConsoleColor.Red;
            {
                // float <- double
                //   4b <- 8b
                //float k = 0.0;
                float f = 0.0f;

                Console.WriteLine($"f = {f}");
                f += 0.1f;    // f = f + 0.1f;
                f += 0.1f;
                f += 0.1f;
                f += 0.1f;
                f += 0.1f;
                Console.WriteLine($"f = {f}");
                f += 0.1f;
                f += 0.1f;
                f += 0.1f;
                f += 0.1f;
                f += 0.1f;
                Console.WriteLine($"f = {f}");
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            {
                // float <- double
                //   4b <- 8b
                //float k = 0.0;
                double d = 0.0;

                Console.WriteLine($"d = {d}");
                d += 0.1;    // f = f + 0.1;
                d += 0.1;
                d += 0.1;
                d += 0.1;
                d += 0.1;
                Console.WriteLine($"d = {d}");
                d += 0.1;
                d += 0.1;
                d += 0.1;
                d += 0.1;
                d += 0.1;
                Console.WriteLine($"d = {d}");

                Console.WriteLine();
                double result = 11 / 3;
                Console.WriteLine($"result = {result}");

                Console.WriteLine();
                double result2 = 1.0 * 11 / 3;
                Console.WriteLine($"result2 = {result2}");

                Console.WriteLine();
                double result3 = (double)11 / 3;
                Console.WriteLine($"result3 = {result3}");
            }

            {
                int a = 10;
                int b = 20;

                Console.WriteLine($"({a}, {b})");

                int x = 5;

                // And
                bool fInRange = (x > a) && (x < b);

                // Or
                bool fNotInRange = (x < a) || (x > b);

                Console.WriteLine($"fInRange = {fInRange}");
                Console.WriteLine($"fNotInRange = {fNotInRange}");

                // Not - !
                bool fIsInRange = !(fNotInRange);
                Console.WriteLine($"fIsInRange = {fIsInRange}");
            }

            Point p1;

            p1.X = 42;
            p1.Y = 5;

            int oldX = Console.CursorLeft;
            int oldY = Console.CursorTop;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(p1.X, p1.Y);
            Console.Write($"({p1.X}, {p1.Y})");

            Console.SetCursorPosition(oldX, oldY);

        }
    }
}

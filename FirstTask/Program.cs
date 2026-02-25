using System.Diagnostics;

namespace FirstTask
{

    public class Result
    {
        public int Max;
        public int Min;
        public int Avg;
    }

    public class Logic
    {
        public static Result Compare(int a, int b, int c)
        {
            var max = a;
            var min = a;
            var avg = a;

            if (a == b || a == c || b == c)
            {
                return null;
            }
            else
            {
                if (b > max) max = b;
                if (c > max) max = c;

                if (b < min) min = b;
                if (c < min) min = c;

                if (b != max && b != min) avg = b;
                if (c != max && c != min) avg = c;

            }

            return new Result { Max=max, Min=min, Avg=avg };
            
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Даны три различных целых числа. Определить, какое из них (первое, второе или третье): а) самое большое; б) самое маленькое;
            // в) является средним (средним назовем число, которое больше наименьшего из данных чисел, но меньше наибольшего).
            Console.WriteLine("Введите 3 различных целых числа");
            Console.Write("1-ое число ... ");
            var a = Convert.ToInt32(Console.ReadLine());

            Console.Write("2-ое число ... ");
            var b = Convert.ToInt32(Console.ReadLine());

            Console.Write("3-е число ... ");
            var c = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Вы ввели: {a}, {b}, {c}");

            var result = Logic.Compare(a, b, c);
            if (result == null)
            {
                Console.WriteLine("Числа не различны");
            }
            else
            {
                Console.WriteLine("Самое большое число: " + result.Max);
                Console.WriteLine("Самое маленькое число: " + result.Min);
                Console.WriteLine("Среднее число: " + result.Avg);
            }

        }
    }
}

namespace C_homework9
{
    class ArrayFilters
    {
        public delegate bool NumberCondition(int value);

        public static int[] Filter(int[] array, NumberCondition condition)
        {
            List<int> result = new List<int>();

            foreach (int number in array)
            {
                if (condition(number))
                {
                    result.Add(number);
                }
            }

            return result.ToArray();
        }


        public static bool IsEven(int n) => n % 2 == 0;

        public static bool IsOdd(int n) => n % 2 != 0;

        public static bool IsPrime(int n)
        {
            if (n < 2)
            {
                return false;
            }
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsFibonacci(int n)
        {
            bool IsPerfectSquare(int x)
            {
                int s = (int)Math.Sqrt(x);
                return s * s == x;
            }

            return n >= 0 &&
                   (IsPerfectSquare(5 * n * n + 4) || IsPerfectSquare(5 * n * n - 4));
        }
    }

    class Program
    {
        static void Main()
        {
            int[] numbers = { 1, 2, 3, 5, 8, 13, 21, 22, 34, 55, 89, 144 };

            int[] evens = ArrayFilters.Filter(numbers, ArrayFilters.IsEven);
            int[] odds = ArrayFilters.Filter(numbers, ArrayFilters.IsOdd);
            int[] primes = ArrayFilters.Filter(numbers, ArrayFilters.IsPrime);
            int[] fibs = ArrayFilters.Filter(numbers, ArrayFilters.IsFibonacci);

            Console.WriteLine("Even: " + string.Join(", ", evens));
            Console.WriteLine("Odd: " + string.Join(", ", odds));
            Console.WriteLine("Prime: " + string.Join(", ", primes));
            Console.WriteLine("Fibonacci: " + string.Join(", ", fibs));
        }
    }
}

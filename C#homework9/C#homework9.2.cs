using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_homework9
{
    class Program
    {
        static void Main()
        {
            Action showTime = () =>
            {
                Console.WriteLine("Current Time: " + DateTime.Now.ToString("HH:mm:ss"));
            };

            Action showDate = () =>
            {
                Console.WriteLine("Current Date: " + DateTime.Now.ToString("yyyy-MM-dd"));
            };

            Action showDayOfWeek = () =>
            {
                Console.WriteLine("Day of Week: " + DateTime.Now.DayOfWeek);
            };

            Func<double, double, double> triangleArea = (a, h) =>
            {
                return 0.5 * a * h;
            };

            Func<double, double, double> rectangleArea = (a, b) =>
            {
                return a * b;
            };

            Predicate<int> isPositive = x => x > 0;

            showTime();
            showDate();
            showDayOfWeek();

            Console.WriteLine("Triangle area (base=10, height=5): " + triangleArea(10, 5));
            Console.WriteLine("Rectangle area (a=4, b=6): " + rectangleArea(4, 6));

            Console.WriteLine("Is 5 positive? " + isPositive(5));
        }
    }


using System;

namespace ConsoleApp17
{
    interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }

    class Array : ICalc
    {
        private int[] numbers;

        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;

            foreach (int number in numbers)
            {
                if (number < valueToCompare)
                    count++;
            }

            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;

            foreach (int number in numbers)
            {
                if (number > valueToCompare)
                    count++;
            }

            return count;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Array arr = new Array(new int[] { 1, 5, 8, 3, 10, 2 });

            Console.WriteLine("Менше 5: " + arr.Less(5));
            Console.WriteLine("Більше 5: " + arr.Greater(5));
        }
    }
}

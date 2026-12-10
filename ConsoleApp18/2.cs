
using System;

namespace ConsoleApp17
{
    interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    class Array : IOutput2
    {
        private int[] numbers;

        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public void ShowEven()
        {
            Console.WriteLine("Парні числа:");

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                    Console.WriteLine(number);
            }
        }

        public void ShowOdd()
        {
            Console.WriteLine("Непарні числа:");

            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                    Console.WriteLine(number);
            }
        }
    }

    internal class Program2
    {
        static void Main(string[] args)
        {
            Array arr = new Array(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 });

            arr.ShowEven();
            arr.ShowOdd();
        }
    }
}

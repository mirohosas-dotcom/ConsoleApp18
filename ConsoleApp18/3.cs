
using System;

namespace ConsoleApp17
{
    interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }

    class Array : ICalc2
    {
        private int[] numbers;

        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public int CountDistinct()
        {
            int count = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                bool unique = true;

                for (int j = 0; j < i; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        unique = false;
                        break;
                    }
                }

                if (unique)
                    count++;
            }

            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;

            foreach (int number in numbers)
            {
                if (number == valueToCompare)
                    count++;
            }

            return count;
        }
    }

    internal class Program3
    {
        static void Main(string[] args)
        {
            Array arr = new Array(new int[] { 1, 2, 2, 3, 4, 4, 5 });

            Console.WriteLine("Кількість унікальних значень: " + arr.CountDistinct());

            Console.WriteLine("Кількість чисел 2: " + arr.EqualToValue(2));
        }
    }
}

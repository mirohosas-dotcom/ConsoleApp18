
using System;

namespace ConsoleApp17
{
    interface IRemoteControl
    {
        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }

    class Television : IRemoteControl
    {
        public void TurnOn()
        {
            Console.WriteLine("Телевізор увімкнено");
        }

        public void TurnOff()
        {
            Console.WriteLine("Телевізор вимкнено");
        }

        public void SetChannel(int channel)
        {
            Console.WriteLine("Канал телевізора: " + channel);
        }
    }

    class Radio : IRemoteControl
    {
        public void TurnOn()
        {
            Console.WriteLine("Радіо увімкнено");
        }

        public void TurnOff()
        {
            Console.WriteLine("Радіо вимкнено");
        }

        public void SetChannel(int channel)
        {
            Console.WriteLine("Хвиля радіо: " + channel);
        }
    }

    internal class Program4
    {
        static void Main(string[] args)
        {
            Television tv = new Television();

            tv.TurnOn();
            tv.SetChannel(5);
            tv.TurnOff();

            Console.WriteLine();

            Radio radio = new Radio();

            radio.TurnOn();
            radio.SetChannel(101);
            radio.TurnOff();
        }
    }
}

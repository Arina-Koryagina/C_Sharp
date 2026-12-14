using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace C_Sharp
{
    class Ingridient
    {
        public string Name { get; set; }
        public int Weight { get; set; }
    }
    class Apple// : Ingridient
    {
        public string Color { get; set; }
        public int Weight { get; set; }

        public static Apple operator +(Apple a1, Apple a2)
        {
            return new Apple { Weight = a1.Weight + a2.Weight, Color = ((new Random().Next())%2==0) ? a1.Color : a2.Color};
        }
    }

    class Kompot
    {
        List<Ingridient> Ingridients;
        List<Apple> Apples;
        public int Weight { get; set; }

        public static implicit operator Kompot(Apple a)
        {
            var kompot = new Kompot
            {
                Weight = a.Weight,
                Apples = new List<Apple>(),
                Ingridients = new List<Ingridient>()
            };

            kompot.Apples.Add(a);
            return kompot;
        }
        public static Kompot operator +(Kompot k, Apple a)
        {
            k.Weight += a.Weight;
            k.Apples.Add(a);
            return k;
        }
        public static Kompot operator +(Kompot k, Ingridient i)
        {
            k.Weight += i.Weight;
            k.Ingridients.Add(i);
            return k;
        }

        public void Print()
        {
            // Kompot:
            // Ingridients:
            // - Apple, red, 10g
            // - ...
            // - Water, 1000g
            // - Sugar, 300g
            // TOTAL: 1500g
            Console.WriteLine("Kompot:\nIngridients:");
            for (int i = 0; i < Apples.Count; i++)
            {
                Console.WriteLine($"- Apple, {Apples[i].Color}, {Apples[i].Weight}g");
            }
            for (int i = 0; i < Ingridients.Count; i++)
            {
                Console.WriteLine($"- {Ingridients[i].Name}, {Ingridients[i].Weight}g");
            }
            Console.WriteLine($"TOTAL: {Weight}g");
        }
    }
}

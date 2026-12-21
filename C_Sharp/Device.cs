using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace C_Sharp
{
    abstract class Device
    {
        protected string name;
        protected string colour;
        protected double power;
        protected int ECE;

        protected Device(string name, string colour, double power, int ECE)
        {
            this.name = name;
            this.colour = colour;
            this.power = power;
            this.ECE = ECE;
        }

        public abstract void Sound();
        public abstract void Show();
        public abstract void Desc();
    }

    class Kettle : Device
    {
        public double capacity;
        public Kettle(string name, string colour, double power, int ECE, double capacity) : base(name, colour, power, ECE)
        {
            this.capacity = capacity;
        }

        public override void Sound()
        {
            Console.WriteLine("*whistle*");
        }

        public override void Show()
        {
            Console.WriteLine(name);
        }

        public override void Desc()
        {
            Console.WriteLine($"{name}\nColour: {colour}\nCapacity: {capacity}l\nPower: {power}kW\nECE: {ECE}%");
        }
    }

    class Microwave : Device
    {
        public double frequency;
        public Microwave(string name, string colour, double power, int ECE, double frequency) : base(name, colour, power, ECE)
        {
            this.frequency = frequency;
        }

        public override void Sound()
        {
            Console.WriteLine("*beep-beep-beep*");
        }

        public override void Show()
        {
            Console.WriteLine(name);
        }

        public override void Desc()
        {
            Console.WriteLine($"{name}\nColour: {colour}\nFrequency: {frequency}GHz\nPower: {power}kW\nECE: {ECE}%");
        }
    }

    class Car : Device
    {
        public double maxSpeed;
        public Car(string name, string colour, double power, int ECE, double maxSpeed) : base(name, colour, power, ECE)
        {
            this.maxSpeed = maxSpeed;
        }

        public override void Sound()
        {
            Console.WriteLine("*vroom*");
        }

        public override void Show()
        {
            Console.WriteLine(name);
        }

        public override void Desc()
        {
            Console.WriteLine($"{name}\nColour: {colour}\nMax speed: {maxSpeed}km/h\nPower: {power}kW\nECE: {ECE}%");
        }
    }

    class Steamboat : Device
    {
        public int maxPassenger;
        public Steamboat(string name, string colour, double power, int ECE, int maxPassenger) : base(name, colour, power, ECE)
        {
            this.maxPassenger = maxPassenger;
        }

        public override void Sound()
        {
            Console.WriteLine("*brr*");
        }

        public override void Show()
        {
            Console.WriteLine(name);
        }

        public override void Desc()
        {
            Console.WriteLine($"{name}\nColour: {colour}\nMax passenger: {maxPassenger}\nPower: {power}kW\nECE: {ECE}%");
        }
    }
}

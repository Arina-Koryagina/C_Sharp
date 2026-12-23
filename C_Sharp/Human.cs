using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    internal class Human(int id, string name)
    {
        readonly int id = id;
        protected string? name = name;

        public void Print()
        {
            Console.WriteLine($"ID: {id}, Name: {name}");
        }
    }

    class Employee(int id, string name, int salary) : Human(id, name)//, IWorker
    {
        readonly int salary = salary;

        public bool IsWork { get; set; }

        public new void Print()
        {
            base.Print();
            Console.WriteLine($"Salary: {salary}");
        }

        public void Work()
        {
            Console.WriteLine("I'm work");
        }
    }
}

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    internal class Human
    {
        int id;
        protected string? name;
        public Human (int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public void Print()
        {
            Console.WriteLine($"ID: {id}, Name: {name}");
        }
    }

    class Employee : Human, IWorker
    {
        new int id;
        int salary;
        public Employee(int id, string name, int salary) : base(id, name)
        {
            this.salary = salary;
        }

        public bool IsWork { get; set; }

        public void Print()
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

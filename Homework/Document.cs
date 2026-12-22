using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    // Створіть абстрактний клас Document з абстрактним методом Print().
    // Реалізуйте похідні класи Report та Invoice. У класі Invoice реалізуйте метод Print(),
    // який викидає виняток, якщо якісь обов'язкові дані не встановлено.
    // Потім створіть масив об'єктів Document і викличте метод Print().
    // Обробіть виняток за допомогою успадкування від стандартного класу винятків.
    abstract class Document
    {
        public required string Title { get; set; }
        public required string Author { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;

        public abstract void Print();
    }

    class Report : Document
    {
        public string? Content { get; set; }

        public override void Print()
        {
            Console.WriteLine($"Report  : {Title}\n" +
                              $"Author  : {Author}\n" +
                              $"Date    : {Date:d}\n" +
                              $"Content : {Content}");
        }
    }

    class Invoice : Document
    {
        public string? Customer { get; set; }
        public string? Product { get; set; }
        public double Price { get; set; }

        public override void Print()
        {
            if (string.IsNullOrEmpty(Customer) || string.IsNullOrEmpty(Product) || Price <= 0)
            {
                throw new InvoiceException("Customer, product or price is missing");
            }

            Console.WriteLine($"Invoice : {Title}\n" +
                              $"Author  : {Author}\n" +
                              $"Date    : {Date:d}\n" +
                              $"Customer: {Customer}\n" +
                              $"Product : {Product}\n" +
                              $"Price   : {Price:F2}$");
        }
    }

    class InvoiceException : Exception
    {
        public InvoiceException(string message) : base(message) {}
    }
}

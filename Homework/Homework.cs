using System.ComponentModel;
using System.Threading.Channels;

namespace Homework
{
    internal class Homework
    {
        static void Main()
        {
            Course One = new() { Name = "Maths", Duration = 90 };
            OnlineCourse Two = new() { Name = "Physics", Duration = 120, Platform = "Vseosvita" };

            Console.WriteLine(One);
            Console.WriteLine(Two);


            List<Product> products = new()
            {
                new Electronics { Name = "Laptop", Price = 1252.5 },
                new Furniture   { Name = "Closet", Price = 203.0 }
            };

            foreach (Product product in products)
            {
                Console.WriteLine($"{product.Name}: {product.CalculateDiscount():F2}");
            }

            Document[] documents =
            {
                new Report
                {
                    Title = "Monthly report",
                    Author = "Stefan",
                    Content = "Sales increased"
                },
                new Invoice
                {
                    Title = "Invoice #001",
                    Author = "Gerard",
                    Customer = "Michael",
                    Product = "Laptop",
                    Price = 2500
                },
                new Invoice
                {
                    Title = "Invoice #002",
                    Author = "Brian",
                    Product = "PS5"
                }
            };

            foreach (Document doc in documents)
            {
                try
                {
                    doc.Print();
                }
                catch (InvoiceException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine();
            }
        }
    }
}
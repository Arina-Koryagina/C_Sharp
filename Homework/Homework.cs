using System.ComponentModel;
using System.Threading.Channels;

namespace Homework
{
    internal class Homework
    {
        static void Main()
        {
            Book a = new() { Name = "1984", Pages = 328 };
            Book b = new() { Name = "Good Omens", Pages = 405 };
            Book c = new() { Name = "Hamlet", Pages = 160 };

            ReadingList list = new(a, b);

            list += c;
            list -= b;

            Console.WriteLine(list.Contains(a));
            Console.WriteLine(list[0].Name);
        }
    }
}
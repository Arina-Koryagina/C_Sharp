using System.ComponentModel;
using System.Threading.Channels;

namespace Homework
{
    internal class Homework
    {
        static void Main()
        {
            try
            {
                Console.Write("Number: ");
                string number = Console.ReadLine() ?? "";

                Console.WriteLine("Binary      = 2\n" +
                                  "Octal       = 8\n" +
                                  "Decimal     = 10\n" +
                                  "Hexadecimal = 16");

                Console.Write("From base: ");
                int from = int.Parse(Console.ReadLine() ?? "");

                Console.Write("  To base: ");
                int to = int.Parse(Console.ReadLine() ?? "");

                string result = Calc.ConvertNumber(number, from, to);
                Console.WriteLine(result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input for the selected base");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number is outside the int range");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Base must be 2, 8, 10, or 16");
            }


            // Користувач вводить у рядок із клавіатури логічний вираз.
            // Наприклад, 3>2 або 7<3. Програма повинна порахувати результат
            // введеного виразу і дати результат true або false.
            // У рядку можуть бути тільки цілі числа й оператори: <, >, <= , >=, ==, !=.
            // Для опрацювання помилок введення використовуйте механізм винятків.
            string input = Console.ReadLine() ?? "";
            try
            {
                string op = "";
                int opInd = -1;
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] == '<' || input[i] == '>' || input[i] == '=' || input[i] == '!')
                    {
                        opInd = i;
                        op = input[i].ToString();
                        if (i + 1 < input.Length && input[i + 1] == '=')
                        {
                            op += "=";
                        }
                        break;
                    }
                }
                if (opInd < 0) throw new FormatException("No operator found");

                int left  = int.Parse(input[..opInd].Trim());
                int right = int.Parse(input[(opInd + op.Length)..].Trim());

                bool result = op switch
                {
                    "<" => left < right,
                    ">" => left > right,
                    "<=" => left <= right,
                    ">=" => left >= right,
                    "==" => left == right,
                    "!=" => left != right,
                    _ => throw new FormatException("Invalid operator"),
                };
                Console.WriteLine(result);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number is outside the int range");
            }
        }
    }
}
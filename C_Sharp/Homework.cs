using System.ComponentModel;

namespace C_Sharp
{
    internal class Homework
    {
        static void HW1()
        {
            //  I
            Console.WriteLine("\tI");
            //Користувач вводить із клавіатури число в діапазоні від 1 до 100.
            //Якщо число кратне 3(ділиться на 3 без залишку) потрібно вивести слово Fizz.
            //Якщо число кратне 5 потрібно вивести слово Buzz.
            //Якщо число кратне 3 і 5 потрібно вивести Fizz Buzz.
            //Якщо число не кратне не 3 і 5 потрібно вивести саме число.
            //Якщо користувач ввів значення не в діапазоні від 1 до 100 потрібно вивести повідомлення про помилку.
            int num = int.Parse(Console.ReadLine());
            if (num < 1 || num > 100)
            {
                Console.Write("Error. Number is out of range (1-100)");
            }
            else
            {
                if (num % 3 == 0)
                {
                    Console.Write("Fizz ");
                }
                if (num % 5 == 0)
                {
                    Console.Write("Buzz");
                }
                else if (num % 3 != 0)
                {
                    Console.Write(num);
                }
            }


            //  II
            Console.WriteLine("\n\n\tII");
            //Користувач вводить із клавіатури два числа.
            //Перше число — це значення, друге число відсоток, який необхідно порахувати.
            //Наприклад, ми ввели з клавіатури 90 і 10.
            //Потрібно вивести на екран 10 відсотків від 90. Результат: 9.
            double whole = double.Parse(Console.ReadLine());
            int perc = int.Parse(Console.ReadLine());
            Console.Write((whole * perc) / 100.0);


            //  III
            Console.WriteLine("\n\n\tIII");
            //Користувач вводить із клавіатури чотири цифри.
            //Необхідно створити число, що містить ці цифри.
            //Наприклад, якщо з клавіатури введено 1, 5, 7, 8, тоді потрібно сформувати число 1578.
            int num4 = 0;
            for (int i = 3; i >= 0; i--)
            {
                num4 = num4 * 10 + int.Parse(Console.ReadLine());
            }
            Console.Write(num4);


            //  IV
            Console.WriteLine("\n\n\tIV");
            //Користувач вводить шестизначне число.
            //Після чого користувач вводить номери розрядів для обміну цифр.
            //Наприклад, якщо користувач ввів один і шість - це означає, що
            //треба обміняти місцями першу і шосту цифри. Число 723895 має перетворитися на 523897.
            //Якщо користувач ввів не шестизначне число, потрібно вивести повідомлення про помилку.
            int num6 = int.Parse(Console.ReadLine());
            int frst = int.Parse(Console.ReadLine()) - 1;
            int scnd = int.Parse(Console.ReadLine()) - 1;
            if (num6 < 100000 || num6 > 999999 ||
                frst < 0 || frst > 5 ||
                scnd < 0 || scnd > 5)
            {
                Console.Write("Error");
            }
            else
            {
                int[] number = new int[6];
                for (int i = 0; i < 6; i++)
                {
                    number[i] = num6 % 10;
                    num6 /= 10;
                }

                int temp = number[frst];
                number[frst] = number[scnd];
                number[scnd] = temp;
                num6 = number[5];
                for (int i = 4; i >= 0; i--)
                {
                    num6 = num6 * 10 + number[i];
                }
            }
            Console.Write(num6);


            //  V
            Console.WriteLine("\n\n\tV");
            //Користувач вводить із клавіатури дату.
            //Додаток має відобразити назву сезону і дня тижня.
            //Наприклад, якщо введено 22.12.2021, додаток має відобразити Winter Wednesday.
            string d = Console.ReadLine();
            string[] date = d.Split('.', StringSplitOptions.RemoveEmptyEntries);
            switch (date[1])
            {
                case "12": case "01": case "02": Console.Write("Winter "); break;
                case "03": case "04": case "05": Console.Write("Spring "); break;
                case "06": case "07": case "08": Console.Write("Summer "); break;
                case "09": case "10": case "11": Console.Write("Autumn "); break;
                default: Console.Write("Error"); break;
            }
            Console.Write(Convert.ToDateTime(d).DayOfWeek);


            //  VI
            Console.WriteLine("\n\n\tVI");
            //Користувач вводить із клавіатури показання температури.
            //Залежно від вибору користувача програма переводить температуру з Фаренгейта в Цельсій або навпаки.
            double t = double.Parse(Console.ReadLine());
            Console.Write("Convert to (Celsium - 0, Farenheit - 1): ");
            int mode = int.Parse(Console.ReadLine());
            if (mode < 0 || mode > 1)
            {
                Console.Write("Error");
            }
            else
            {
                Console.Write((mode == 0) ? (t - 32) / 1.8 : t * 1.8 + 32);
            }


            //  VII
            Console.WriteLine("\n\n\tVII");
            //Користувач вводить з клавіатури два числа.
            //Потрібно показати всі парні числа у вказаному діапазоні.
            //Якщо межі діапазону вказані неправильно, потрібно провести нормалізацію меж.
            //Наприклад, користувач ввів 20 і 11, потрібна нормалізація, після якої початок діапазону стане дорівнювати 11, а кінець 20.
            int one = int.Parse(Console.ReadLine());
            int two = int.Parse(Console.ReadLine());
            if (one > two)
            {
                int temp = one;
                one = two;
                two = temp;
            }
            for (int i = one; i <= two; i++)
            {
                if (i % 2 == 0) { Console.Write(i + " "); }
            }

            //  VIII
            Console.WriteLine("\n\n\tVIII");
            //Користувач вводить число.
            //Програма повинна визначити, чи є це число числом Армстронга
            //(число Армстронга — це таке число, що дорівнює сумі своїх цифр, піднесених до степеня, що дорівнює кількості цих цифр).
            //Наприклад, число 153 є числом Армстронга, оскільки 1 ^ 3 + 5 ^ 3 + 3 ^ 3 = 153.
            string test_num = Console.ReadLine();
            double Armstr_n = 0;
            foreach (char N in test_num)
            {
                Armstr_n += Math.Pow(N - 48, test_num.Length);
            }
            Console.Write(Convert.ToInt32(test_num) == Convert.ToInt32(Armstr_n));


            //  IX
            Console.WriteLine("\n\n\tIX");
            //Користувач вводить число.
            //Програма повинна визначити, чи є це число досконалим.
            //Досконале число — це число, яке дорівнює сумі всіх своїх дільників, крім самого себе(наприклад, 28 = 1 + 2 + 4 + 7 + 14).
            int numb = int.Parse(Console.ReadLine());
            int n = 1, test = 0;
            while (n < numb)
            {
                if (numb % n == 0) { test += n; }
                n++;
            }
            Console.WriteLine(numb == test);
        }
    }
}
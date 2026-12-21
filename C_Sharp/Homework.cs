using System.ComponentModel;
using System.Threading.Channels;

namespace C_Sharp
{
    internal class Homework
    {
        static void HW2()
        {
            Random rnd = new Random();

            //  I
            Console.WriteLine("\tI");
            //Оголосити одновимірний (5 елементів) масив з іменем A і
            //двовимірний масив(3 рядки, 4 стовпці) дробових чисел з іменем B.
            //Заповнити одновимірний масив А числами, введеними з клавіатури користувачем,
            //а двовимірний масив В випадковими числами за допомогою циклів.
            //Вивести на екран значення масивів: масиву А в один рядок, масиву В — у вигляді матриці.
            //Знайти в даних масивах загальний максимальний елемент, мінімальний елемент,
            //загальну суму всіх елементів, загальний добуток усіх елементів,
            //суму парних елементів масиву А, суму непарних стовпців масиву В.
            string[] s = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] A = new int[5];
            for (int i = 0; i < A.Length; i++) { A[i] = int.Parse(s[i]); Console.Write(A[i] + " "); }
            Console.WriteLine();

            int row = 3, col = 4;
            double[,] B = new double[row, col];
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    B[i, j] = rnd.Next(10, 100) / 10.0;
                    Console.Write(B[i, j] + " ");
                }
                Console.WriteLine();
            }

            double max = A.Max(), min = A.Min(), sum = A.Sum(), prod = A[0];
            for (int i = 1; i < A.Length; i++)
            {
                prod *= A[i];
            }
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (B[i, j] > max) { max = B[i, j]; }
                    if (B[i, j] < min) { min = B[i, j]; }
                    sum += B[i, j];
                    prod *= B[i, j];
                }
            }
            int A_sum = A[1]; double B_sum = 0;
            for (int i = 3; i < A.Length; i += 2)
            {
                A_sum += A[i];
            }
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j += 2)
                {
                    B_sum += B[i, j];
                }
            }
            Console.Write($"Max: {max}; min: {min}\nSum: {sum}; prod: {prod}\nEven sum A: {A_sum}\nOdd sum B: {B_sum}");


            //  II
            Console.WriteLine("\n\n\tII");
            //Дано двовимірний масив розмірністю 5×5, заповнений випадковими числами з діапазону від -100 до 100.
            //Визначити суму елементів масиву, розташованих між мінімальним і максимальним елементами.
            int side = 5, minimal = 100, maximal = -100, sum2 = 0;
            (int, int) minInd = (0, 0), maxInd = (0, 0);
            int[,] a = new int[side, side];
            for (int i = 0; i < side; i++)
            {
                for (int j = 0; j < side; j++)
                {
                    a[i, j] = rnd.Next(-100, 100);

                    if (a[i, j] < minimal)
                    {
                        minimal = a[i, j]; minInd = (i, j);
                    }
                    else if (a[i, j] > maximal)
                    {
                        maximal = a[i, j]; maxInd = (i, j);
                    }

                    string temp = Convert.ToString(a[i, j]);
                    Console.Write(temp.PadLeft(4, ' ') + " ");
                }
                Console.WriteLine();
            }
            if (minInd.Item1 > maxInd.Item1)
            {
                (int, int) temp = minInd;
                minInd = maxInd; maxInd = temp;
            }
            else if (minInd.Item1 == maxInd.Item1 && minInd.Item2 > maxInd.Item2)
            {
                int temp = (int)minInd.Item2;
                minInd.Item2 = maxInd.Item2; maxInd.Item2 = temp;
            }

            for (int i = minInd.Item1; i <= maxInd.Item1; i++)
            {
                if (i == minInd.Item1)
                {
                    for (int j = minInd.Item2; j < side; j++)
                    {
                        sum2 += a[i, j];
                    }
                }
                else if (i == maxInd.Item1)
                {
                    for (int j = 0; j <= maxInd.Item2; j++)
                    {
                        sum2 += a[i, j];
                    }
                }
                else
                {
                    for (int j = 0; j < side; j++)
                    {
                        sum2 += a[i, j];
                    }
                }
            }
            Console.Write($"Sum from ({minInd.Item1}; {minInd.Item2}) to ({maxInd.Item1}; {maxInd.Item2}): {sum2}");


            //  III
            Console.WriteLine("\n\n\tIII");
            //Користувач вводить рядок із клавіатури. Необхідно зашифрувати цей рядок, використовуючи шифр Цезаря.
            //Крім механізму шифрування, реалізуйте механізм розшифрування.
            string baseline = Console.ReadLine();
            Console.Write("Cypher code: ");
            int code = int.Parse(Console.ReadLine());
            Console.Write("Mode (Encrypt - 0, Decypher - 1): ");
            bool mode = (int.Parse(Console.ReadLine()) == 0) ? true : false;
            if (mode)
            {
                foreach (char c in baseline)
                {
                    if (char.IsLetter(c))
                    {
                        char temp = (char)(c + code);
                        if (char.IsUpper(c) && temp > 'Z' || char.IsLower(c) && temp > 'z')
                        {
                            temp = (char)(temp - 25);
                        }
                        Console.Write(temp);
                    }
                    else
                    {
                        Console.Write(c);
                    }
                }
            }
            else
            {
                foreach (char c in baseline)
                {
                    if (char.IsLetter(c))
                    {
                        char temp = (char)(c - code);
                        if (char.IsUpper(c) && temp < 'A' || char.IsLower(c) && temp < 'a')
                        {
                            temp = (char)(temp + 25);
                        }
                        Console.Write(temp);
                    }
                    else
                    {
                        Console.Write(c);
                    }
                }
            }


            //  IV
            Console.WriteLine("\n\n\tIV");
            //Створіть додаток, який виконує операції над матрицями:
            //  Множення матриці на число;
            //  Додавання матриць;
            //  Добуток матриць.
            Matrix Aa = new Matrix(3, 3);
            Aa.Fill();
            Aa.Show();

            Matrix Bb = new Matrix(3, 3);
            Bb.Fill();
            Bb.Show();

            Matrix Cc = Aa * 2;
            Cc.Show();
            Cc = Aa + Bb;
            Cc.Show();
            Cc = Aa * Bb;
            Cc.Show();


            //  V
            Console.WriteLine("\n\n\tV");
            //Користувач з клавіатури вводить у рядок арифметичний вираз.
            //Додаток має порахувати його результат.
            //Необхідно підтримувати тільки дві операції: + і -.
            string input = Console.ReadLine().Replace(" ", "");
            int result = 0, number = 0, sign = 1;

            foreach (char c in input)
            {
                if (c == '+' || c == '-')
                {
                    result += sign * number;
                    number = 0;
                    sign = (c == '+') ? 1 : -1;
                }
                else if (c >= '0' && c <= '9')
                {
                    number = number * 10 + (c - '0');
                }
                else
                {
                    Console.WriteLine("Invalid expression");
                    return;
                }
            }
            result += sign * number;
            Console.WriteLine(result);

            //  VI
            Console.WriteLine("\n\n\tVI");
            //Користувач з клавіатури вводить деякий текст. Додаток повинен змінювати регістр першої літери кожного речення на букву у верхньому регістрі.
            //Наприклад, якщо користувач ввів:
            //"today is a good day for walking. i will try to walk near the sea".
            //Результат роботи додатка:
            //Today is a good day for walking. I will try to walk near the sea.
            string input2 = Console.ReadLine();
            string[] lines = input2.Split(". ");
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length > 0)
                {
                    lines[i] = char.ToUpper(lines[i][0]) + lines[i].Substring(1);
                }
            }
            foreach (string l in lines)
            {
                Console.Write(l + ". ");
            }


            //  VII
            Console.WriteLine("\n\n\tVII");
            //Створіть додаток, що перевіряє текст на неприпустимі слова.
            //Якщо неприпустиме слово знайдено, воно має бути замінено на набір символів *.
            //За підсумками роботи додатка необхідно показати статистику дій.
            string Hamlet = "\rTo be, or not to be, that is the question," +
                          "\r\nWhether 'tis nobler in the mind to suffer" +
                          "\r\nThe slings and arrows of outrageous fortune," +
                          "\r\nOr to take arms against a sea of troubles," +
                          "\r\nAnd by opposing end them? To die: to sleep;" +
                          "\r\nNo more; and by a sleep to say we end" +
                          "\r\nThe heart-ache and the thousand natural shocks" +
                          "\r\nThat flesh is heir to, 'tis a consummation" +
                          "\r\nDevoutly to be wish'd. To die, to sleep\n";
            Console.Write($"{Hamlet}\nWhich word to censor? ");
            string censor = Console.ReadLine();

            if (censor.Length == 0)
            {
                Console.WriteLine("No word entered");
                return;
            }

            string stars = new string('*', censor.Length);
            int count = Hamlet.Split(censor).Length - 1;
            string result2 = Hamlet.Replace(censor, stars);

            Console.WriteLine(result2);
            Console.WriteLine($"Replacements: {count}");


            //  VIII
            Console.WriteLine("\n\n\tVIII");
            //Реалізуйте програму, яка приймає через командний рядок: рядок для шифрування та ключ зсуву.
            //Використовуючи шифр Цезаря, зашифруйте рядок і виведіть результат.
            string baseline2 = Console.ReadLine();
            Console.Write("Cypher code: ");
            int code2 = int.Parse(Console.ReadLine());
            foreach (char c in baseline2)
            {
                if (char.IsLetter(c))
                {
                    char temp = (char)(c + code2);
                    if (char.IsUpper(c) && temp > 'Z' || char.IsLower(c) && temp > 'z')
                    {
                        temp = (char)(temp - 25);
                    }
                    Console.Write(temp);
                }
                else
                {
                    Console.Write(c);
                }
            }


            //  IX
            Console.WriteLine("\n\n\tIX");
            //Напишіть програму, яка приймає розміри двовимірного масиву і число для множення
            //через параметри командного рядка (наприклад, 3 3 2). Програма повинна згенерувати
            //випадковий двовимірний масив, помножити всі його елементи на задане число і вивести результат.
            string[] line = (Console.ReadLine()).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int row2 = int.Parse(line[0]);
            int col2 = int.Parse(line[1]);
            int mult = int.Parse(line[2]);
            int[,] arr = new int[row2, col2];
            for (int i = 0; i < row2; i++)
            {
                for (int j = 0; j < col2; j++)
                {
                    arr[i, j] = rnd.Next(1, 10) * mult;
                    Console.Write(Convert.ToString(arr[i, j]).PadRight(4, ' '));
                }
                Console.WriteLine();
            }
        }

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
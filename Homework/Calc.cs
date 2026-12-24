using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    // Створіть додаток "Калькулятор" для переведення числа з однієї системи числення в іншу.
    // Користувач за допомогою меню вибирає напрямок переведення.
    // Наприклад, з десяткової в двійкову. Після вибору напрямку,
    // користувач вводить число у вихідній системі числення.
    // Додаток має перевести число в потрібну систему.
    // Передбачити випадок виходу за межі діапазону, що визначається типом int, неправильне введення.
    internal class Calc
    {
        //public enum NumeralSystem { Binary = 2, Octal = 8, Decimal = 10, Hexadecimal = 16 };

        static public string ConvertNumber(string number, int from, int to)
        {
            int result = Convert.ToInt32(number, from);
            return Convert.ToString(result, to);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    // Створіть клас Course з полями Name і Duration. Перевизначте метод ToString(),
    // щоб повернути рядок з інформацією про курс. Створіть похідний клас OnlineCourse,
    // який додає інформацію про платформу курсу, і також перевизначає метод ToString().
    // Створіть об'єкти обох класів і виведіть їх на екран.
    class Course
    {
        required public string Name { get; set; }
        public int Duration { get; set; }

        public override string ToString()
        {
            return $"{Name} course lasts {Duration} days";
        }
    }

    class OnlineCourse : Course
    {
        public string? Platform { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" on {Platform}";
        }
    }

    // Створіть абстрактний клас Product з абстрактним методом CalculateDiscount().
    // Реалізуйте похідні класи Electronics і Furniture, які розраховують знижку по-різному.
    // Створіть список продуктів і викличте метод CalculateDiscount() для кожного з них.
    abstract class Product
    {
        required public string Name { get; set; }
        public double Price { get; set; }
        public abstract double CalculateDiscount();
    }

    class Electronics : Product
    {
        public override double CalculateDiscount()
        {
            return Price * 0.15;
        }
    }

    class Furniture : Product
    {
        public override double CalculateDiscount()
        {
            return Price * 0.3;
        }
    }
}

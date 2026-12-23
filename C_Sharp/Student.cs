using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using System.Xml.XPath;

namespace C_Sharp
{
    public class StudentCard
    {
        public string? Series { get; set; }
        public int Number { get; set; }

        public override string ToString()
        {
            return $"{Series} {Number}";
        }
        public int CompareTo(object? obj)
        {
            if (obj is StudentCard && obj != null)
            {
                StudentCard? s = obj! as StudentCard;
                return $"{Series}{Number}".CompareTo($"{s!.Series}{s.Number}");
            }
            throw new NotImplementedException();
        }
    }

    class DateComparer : IComparer
    {
        int IComparer.Compare(object? x, object? y)
        {
            if ((x is Student && x != null) && (y is Student && y != null))
            {
                Student? s1 = x as Student;
                Student? s2 = y as Student;
                return s1!.BirthDay.CompareTo(s2!.BirthDay);
            }
            throw new NotImplementedException();
        }
    }

    class StudentCardComparer : IComparer
    {
        int IComparer.Compare(object? x, object? y)
        {
            if ((x is Student && x != null) && (y is Student && y != null))
            {
                Student? s1 = x as Student;
                Student? s2 = y as Student;
                return s1!.StudentCard!.CompareTo(s2!.StudentCard);
            }
            throw new NotImplementedException();
        }
    }

    public class Student : IComparable, ICloneable
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly BirthDay { get; set; }

        public StudentCard? StudentCard { get; set; }

        static public IComparer FromBirthDay { get => new DateComparer(); }

        public object Clone()
        {
            Student result = (Student)this.MemberwiseClone();
            result.StudentCard = new(){ Series = StudentCard!.Series, Number = StudentCard.Number };
            return result;
        }

        public override string ToString()
        {
            return $"{FirstName,-10} {LastName,-10} {BirthDay:d} {StudentCard}";
        }

        public int CompareTo(object? obj)
        {
            if (obj is Student && obj != null)
            {
                Student? s = obj! as Student;
                return $"{FirstName}{LastName}".CompareTo($"{s!.FirstName}{s.LastName}");
            }
            throw new NotImplementedException();
        }
    }

    class Group : IEnumerable
    {
        private readonly Student[] students;
        public Group()
        {
            students = [
                new() {
                    FirstName = "Gerard",
                    LastName = "Way",
                    BirthDay = new DateOnly(1977, 4, 9),
                    StudentCard = new StudentCard
                    {
                        Series = "AB", Number = 123456
                    }
                },
                new() {
                    FirstName = "Brian",
                    LastName = "Molko",
                    BirthDay = new DateOnly(1972, 12, 10),
                    StudentCard = new StudentCard
                    {
                        Series = "AA", Number = 123455
                    }
                },
                new() {
                    FirstName = "Billie Joe",
                    LastName = "Armstrong",
                    BirthDay = new DateOnly(1972, 2, 17),
                    StudentCard = new StudentCard
                    {
                        Series = "AB", Number = 123454
                    }
                },
                new() {
                    FirstName = "Alex",
                    LastName = "Turner",
                    BirthDay = new DateOnly(1986, 1, 6),
                    StudentCard = new StudentCard
                    {
                        Series = "AC", Number = 123455
                    }
                },
            ];
        }

        public void Sort()
        {
            Array.Sort(students);
        }

        public void Sort(IComparer comparer)
        {
            Array.Sort(students, comparer);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return students.GetEnumerator();
        }
    }

    //public partial class Student
    //{
    //    public static string university;

    //    public const string country = "Ukraine";

    //    public readonly string group;

    //    string name = "Reginald Meyer";

    //    DateOnly dateOfBirth;

    //    static Student()
    //    {
    //        university = "IT STEP";
    //    }

    //    public Student()
    //    {
    //        group = "P53";
    //        dateOfBirth = new DateOnly(2010, 8, 18);
    //    }

    //    public Student(string name, DateOnly dateOfBirth, string group)
    //    {
    //        this.name = name;
    //        this.dateOfBirth = dateOfBirth;
    //        this.group = group;
    //    }
    //}
}

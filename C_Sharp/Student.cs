using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    public partial class Student
    {
        public static string university;

        public const string country = "Ukraine";

        public readonly string group;

        string name = "Reginald Meyer";

        DateOnly dateOfBirth;

        static Student()
        {
            university = "IT STEP";
        }

        public Student()
        {
            group = "P53";
            dateOfBirth = new DateOnly(2010, 8, 18);
        }

        public Student(string name, DateOnly dateOfBirth, string group)
        {
            this.name = name;
            this.dateOfBirth = dateOfBirth;
            this.group = group;
        }
    }
}

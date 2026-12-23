using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    //class Worker
    //{
    //    public enum NoteType
    //    {
    //        Fixed, Hourly, WithBonus
    //    }

    //    public string Name { get; set; }
    //    private NoteType note;
    //    private double salary;
    //    public Tuple<double, NoteType> Salary
    //    { 
    //        get
    //        {
    //            switch (note)
    //            {
    //                case NoteType.Fixed:
    //                    return Tuple.Create(salary, note);
    //                case NoteType.Hourly:
    //                    return Tuple.Create(salary / 173, note); //work hours in a month
    //                case NoteType.WithBonus:
    //                    return Tuple.Create(salary + salary * 0.1, note);
    //            }
    //            throw new InvalidDataException("Couldn't get the salary");
    //        }
    //        set
    //        {
    //            if (value.Item1 < 0)
    //            {
    //                throw new InvalidDataException("Number must be greater than null");
    //            }
    //            salary = value.Item1;
    //            note = (NoteType)value.Item2;
    //        }
    //    }
    //}
}

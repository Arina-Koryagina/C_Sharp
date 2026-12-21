using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    public enum sex { M, F }
    internal class Passport
    {
        public string FullName { get; set; }
        public string LatinName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public sex Sex { get; set; }
        public string Nationality { get; set; }

        public Passport() { }

        public Passport(Passport pass)
        {
            FullName = pass.FullName;
            LatinName = pass.LatinName;
            DateOfBirth = pass.DateOfBirth;
            Sex = pass.Sex;
            Nationality = pass.Nationality;
        }

        public void Print()
        {
            Console.WriteLine($"{FullName}\n{LatinName}\n" +
                              $"Date of birth: {DateOfBirth}\n" +
                              $"Sex: {Sex}\n" +
                              $"Nationality: {Nationality}");
        }
    }

    internal class UAPassport: Passport
    {
        public required int Number { get; set; }
        public DateOnly DateOfIssue { get; set; }
        public DateOnly DateOfExpiry { get; set; }
        public int Authority { get; set; }
        public UAPassport(Passport pass) : base(pass) {}

        public void Print()
        {
            Console.WriteLine($"Паспорт громадянина України\n{Number}");
            base.Print();
            Console.WriteLine($"Date of issue: {DateOfIssue}\n" +
                              $"Date of expiry: {DateOfExpiry}\n" +
                              $"Authority: {Authority}");
        }
    }

    class ForeignPassport : Passport
    {
        public required string Number { get; set; }
        public string Country { get; set; }
        public DateOnly DateOfIssue { get; set; }
        public DateOnly DateOfExpiry { get; set; }
        public int Authority { get; set; }
        List<Visa> Visas;

        public ForeignPassport(Passport pass) : base(pass)
        {
            Visas = new List<Visa>();
        }
        public ForeignPassport(Passport pass, List<Visa> visas) : base(pass)
        {
            Visas = visas;
        }

        public void AddVisa(Visa visa)
        {
            Visas.Add(visa);
        }

        public void Print()
        {
            Console.WriteLine($"International Passport\n{Number}\n{Country}");
            base.Print();
            Console.WriteLine($"Date of issue: {DateOfIssue}\n" +
                              $"Date of expiry: {DateOfExpiry}\n" +
                              $"Authority: {Authority}");
            Console.WriteLine("Visas: ");
            foreach (Visa visa in Visas)
            {
                visa.Print();
            }
        }
    }

    class Visa
    {
        public enum VisaType { A, C, D }

        public required int VisaNumber { get; set; }
        public string PassNumber { get; set; }
        public VisaType Type { get; set; }
        public string Destination { get; set; }
        public int Duration { get; set; }
        public DateOnly DateOfIssue { get; set; }
        public DateOnly DateOfExpiry { get; set; }

        public Visa(ForeignPassport pass)
        {
            PassNumber = pass.Number;
        }

        public void Print()
        {
            Console.WriteLine($"Visa number: {VisaNumber}\n" +
                              $"Passport: {PassNumber}\n" +
                              $"Type: {Type}\n" +
                              $"Destination: {Destination}\n" +
                              $"Duration: {Duration}\n" +
                              $"Date of issue: {DateOfIssue}\n" +
                              $"Date of expiry: {DateOfExpiry}\n");
        }
    }
}

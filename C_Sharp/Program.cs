using System;
using System.Threading;
using System.Text;
using System.Collections.Concurrent;
using System.Numerics;
using System.Drawing;
using System.Collections.Immutable;

namespace C_Sharp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "C#";

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();
            //Random rnd = new();

            //// 23/12/2026

            Team t = new(3);
            House h = new(
                new Basement(),
                new Wall(), new Wall(), new Wall(), new Wall(),
                new Door(),
                new Window(), new Window(), new Window(), new Window(),
                new Roof());
            t.Work(h);

            //Group group = new();
            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}

            //group.Sort(Student.FromBirthDay);

            //Console.WriteLine();
            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}

            //Student s = new()
            //{
            //    FirstName = "Gerard",
            //    LastName = "Way",
            //    BirthDay = new DateOnly(1977, 4, 9),
            //    StudentCard = new StudentCard
            //    {
            //        Series = "AB",
            //        Number = 123456
            //    }
            //};

            //Console.WriteLine(s);
            //Student copy = (Student)s.Clone();
            //Console.WriteLine(copy);
            //s.StudentCard.Series = "XX";
            //Console.WriteLine();
            //Console.WriteLine(s);
            //Console.WriteLine(copy);

            //// 21/12/2026

            //Group group = new();
            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}

            //group.Sort();
            ////group.Sort(new DateComparer());
            ////group.Sort(new StudentCardComparer());

            //Console.WriteLine();
            //foreach (Student item in group)
            //{
            //    Console.WriteLine(item);
            //}


            //Device[] devices =
            //{
            //    new Kettle("Bosch", "White", 2, 90, 1.7),
            //    new Microwave("Samsung", "Black", 1.2, 65, 2.45),
            //    new Car("Toyota", "Red", 110, 35, 200),
            //    new Steamboat("Ocean", "Blue", 500, 40, 150)
            //};

            //foreach (Device device in devices)
            //{
            //    device.Show();
            //    device.Sound();
            //    device.Desc();
            //    Console.WriteLine();
            //}


            //// 16/12/2026

            //       Passport pass  = new Passport{ FullName = "Корягіна Аріна Андріївна", LatinName = "Koryagina Arina", DateOfBirth = new DateOnly(2010, 7, 24), Sex = sex.F, Nationality = "Ukraine" };
            //     UAPassport pass2 = new UAPassport(pass) { Number = 42, DateOfIssue = new DateOnly(2025, 3, 13), DateOfExpiry = new DateOnly(2029, 3, 13), Authority = 4812};
            //ForeignPassport pass3 = new ForeignPassport(pass) { Country = "Ukraine", Number = "GL42", DateOfIssue = new DateOnly(2025, 3, 13), DateOfExpiry = new DateOnly(2029, 3, 13), Authority = 4810 };

            //pass2.Print(); Console.WriteLine();
            //pass3.Print(); Console.WriteLine();

            //pass3.AddVisa(new Visa(pass3) { VisaNumber = 123 });
            //pass3.Print();

            //Human h = new Human(1, "Gerard Way");
            ////h.Print();
            //Employee e = new Employee(2, "Brian Molko", 2000);
            ////e.Print();

            //Human[] hh = { h, e };
            //foreach (var item in hh)
            //{
            //    item.Print();
            //}

            //List<object> l = [ new Point { X = 2, Y = 3 }, h ];

            //// 14/12/2026

            //Apple a1 = new Apple { Color = "red", Weight = 10 };
            //Apple a2 = new Apple { Color = "green", Weight = 20 };
            //Kompot k = a1 + a2;
            //Apple a3 = new Apple { Color = "yellow", Weight = 15 };
            //k += a3;
            //k += new Ingridient { Name = "Sugar", Weight = 300 };
            //k += new Ingridient { Name = "Water", Weight = 1000 };
            //k.Print();

            //Matrix m = new Matrix(3, 4);
            //m.Input(1, 9);
            //m.Print();
            //int a = m[1, 2];

            //Point p1 = new Point { X = 5, Y = 10 };
            //Point p2 = -p1;
            //p2.Print();

            //p2++;
            //++p2;

            //p2.Print();

            //Point p3 = p1 + p2;
            //p3.Print();
            //p3 = p1 + 10;
            //p3 = 10 + p1;

            //p2 += p1;

            //if (p1 && p2) {}

            //float f = p1;

            //City city1 = new City { Code = "+44" };
            //City city2 = city1;
            //city2.Code = "0512";
            //Console.WriteLine(city1.Code);

            //// 09/12/2026

            //Worker reg = new Worker {
            //    Name = "Reginald",
            //    Salary = Tuple.Create(2521.7, Worker.NoteType.Fixed) };
            //Console.WriteLine(reg.Salary.Item1 + " " + reg.Salary.Item2);
            //reg.Salary = Tuple.Create(reg.Salary.Item1, Worker.NoteType.WithBonus);
            //Console.WriteLine(reg.Salary.Item1 + " " + reg.Salary.Item2);
            //try
            //{
            //    string oper = Console.ReadLine().Replace(" ", "");
            //    if (!char.IsDigit(oper[0]))
            //    {
            //        throw new FormatException("Invalid expression");
            //    }

            //    int ans = 0, i = 0;
            //    while (i < oper.Length && char.IsDigit(oper[i]))
            //    {
            //        ans = ans * 10 + (oper[i++] - '0');
            //    }

            //    while (i < oper.Length)
            //    {
            //        if (oper[i++] != '*')
            //        {
            //            throw new FormatException("Invalid operator");
            //        }
            //        if (i >= oper.Length || !char.IsDigit(oper[i]))
            //        {
            //            throw new FormatException("Not a number");
            //        }

            //        int number = 0;
            //        while (i < oper.Length && char.IsDigit(oper[i]))
            //        {
            //            number = number * 10 + (oper[i++] - '0');
            //        }
            //        ans *= number;
            //    }
            //    Console.WriteLine(ans);
            //}
            //catch (FormatException ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Done");
            //}

            //try
            //{
            //    F1();
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //catch (Exception ex) when (ex is FormatException || ex is Exception)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("Finally");
            //}
            //City city = new City();
            //city.Population = 100;
            //int a = city.Population;



            //// 07/12/2026

            //City Myko = new City("Mykolaiv", "Ukraine", 400000, "0512", "Inhul", "Central", "Korabel");
            //Myko.Print();
            //Console.WriteLine(Myko.GetCountry());
            //Myko.Population = 450000;
            //Console.WriteLine(Myko.Population);
            //Myko.SetDistricts("Central", "Inhul");
            //string[] distr = Myko.GetDistricts();
            //foreach (string s in distr)
            //{
            //    Console.WriteLine(s);
            //}

            //int[] arr = { 1, 2, 3, 4, 5 };
            //int a = 10;
            //MyFunc(ref arr, ref a, out int b);
            //Console.WriteLine(b);
            //Console.WriteLine(GetSum(2,3,4));

            //Tuple<int, int> t = new Tuple<int, int>(100, 200);
            //(int t1, int t2) t = new Tuple<int, int>(100, 200);

            //Point point = new Point(1, 2);
            //point.Print();
            //Student student = new Student();
            //Student student1 = new Student("Gerard Way", new DateOnly(2000, 4, 7), "P53");

            //Student.university = "IT STEP 2";
            //Console.WriteLine(Student.country);

            /// 02/12/2026

            //string s = Console.ReadLine();
            //var t = s.Split(new char[] { ' ', '.', ',', '?', '!', ':', ';', '-'}, StringSplitOptions.RemoveEmptyEntries);
            //Console.WriteLine($"Word count: {t.Length}");



            //string s = "mama papa baba";

            //var t = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //foreach (var item in t)
            //{
            //    Console.WriteLine(item);
            //}

            //s += " mama";
            //Console.WriteLine(s);

            //Console.WriteLine(s.PadLeft(10, '.'));
            //Console.WriteLine(s.PadRight(10, '.'));
            //Console.WriteLine($"{s:10}");

            //Console.Write("Row: ");
            //int row = int.Parse(Console.ReadLine());
            //Console.Write("Col: ");
            //int col = int.Parse(Console.ReadLine());
            //int[,] arr = new int[row, col];

            //Console.WriteLine("Arr: ");
            //for (int i = 0; i < row; i++)
            //{
            //    for (int j = 0; j < col; j++)
            //    {
            //        arr[i, j] = rnd.Next(1, 10);
            //        Console.Write(arr[i,j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int min = arr[0, 0], max = arr[0, 0];
            //foreach (var item in arr)
            //{
            //    min = item < min ? item : min;
            //    max = item > max ? item : max;
            //}
            //Console.WriteLine($"Min: {min}\nMax: {max}");
            //for (int i = 0; i < row; i++)
            //{
            //    for (int j = 1; j < col; j++)
            //    {
            //        if (arr[i, j] > max)
            //        {
            //            max = arr[i, j];
            //        }
            //        else if (arr[i, j] < min)
            //        {
            //            min = arr[i, j];
            //        }
            //    }
            //}





            //Console.Write("M: ");
            //int M = int.Parse(Console.ReadLine());
            //Console.Write("N: ");
            //int N = int.Parse(Console.ReadLine());


            //int[] m = new int[M];
            //for (int i = 0; i < M; i++) {
            //    m[i] = rnd.Next(1, 10);
            //}
            //Console.Write("\nM: ");
            //foreach (int i in m) {
            //    Console.Write(i + " ");
            //}

            //int[] n = new int[N];
            //for (int i = 0; i < N; i++) {
            //    n[i] = rnd.Next(1, 10);
            //}
            //Console.Write("\nN: ");
            //foreach (int i in n) {
            //    Console.Write(i + " ");
            //}

            //int[] arr = new int[M + N];
            //int k = 0;
            //for (int i = 0; i < M; i++)
            //{
            //    if (n.Contains(m[i]) && !arr.Contains(m[i]))
            //    {
            //        arr[k++] = m[i];
            //    }
            //}
            //Console.Write("\narr: ");
            //for (int i = 0; i < k; i++)
            //{
            //    Console.Write(arr[i] + " ");
            //}

            //int[] arr = new int[10];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rnd.Next(10);
            //}

            ////int[] arr = new int[] { 1, 2, 3, 4, 5, 5, 2, 4 };

            //foreach (var item in arr)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //int[] unique = new int[arr.Length];
            //int even = 0, n = 0;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] % 2 == 0)
            //    {
            //        even++;
            //    }
            //    if (!unique.Contains(arr[i]))
            //    {
            //        unique[n++] = arr[i];
            //    }
            //}

            //Console.WriteLine($"Even count: {even}\nOdd count: {arr.Length - even}\nUnique: {n}");

            //var s = arr.Distinct().ToArray().Length;
            //Console.WriteLine(s);

            //int[] arr1 = new int[] { 1, 2, 3, 4, 5 };
            //int[] arr2 = { 1, 2, 3, 4, 5 };

            //arr1[2] = 99;
            //Console.WriteLine(arr1[2]);

            //object[] arr4 = { 12, 12.34, "mama", true };

            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    arr1[i] *= 2;
            //    Console.Write(arr1[i] + " ");
            //}
            //Console.WriteLine();

            //foreach (int item in arr1)
            //{
            //    //item *= 2;
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //int[,] arr4 = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };
            //Console.WriteLine(arr4.Rank);
            //Console.WriteLine(arr4.GetLength(0));
            //Console.WriteLine(arr4.GetLength(1));

            //for (int i = 0; i < arr4.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr4.GetLength(1); j++)
            //    {
            //        Console.Write(arr4[i,j] + " ");
            //    }
            //    Console.WriteLine();
            //}


            //int[][] arr5 = new int[3][];
            //arr5[0] = new int[] { 1, 2, 3 };
            //arr5[1] = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            //arr5[2] = new int[] { 1, 2 };

            //for (int i = 0; i < arr5.GetLength(0); i++)
            //{
            //    foreach (var item in arr5[i])
            //    {
            //        Console.Write(item + " ");
            //    }

            //    //for (int j = 0; j < arr5[i].GetLength(0); j++)
            //    //{
            //    //    Console.Write(arr5[i][j] + " ");
            //    //}

            //    Console.WriteLine();
            //}


            /// 30/12/2026

            //int a = 2;
            //Int32 b = 3;

            //Console.WriteLine(DateTime.IsLeapYear(2024));
            //DateTime t = DateTime.Now;
            //Console.WriteLine(t.ToLocalTime());
            //Console.WriteLine(t.ToLongDateString());
            //Console.WriteLine(t.ToUniversalTime());

            //Song.PlaySong();

            //int? c = null;
            //string? s = null;

            //int a = 10;
            //string s = "mama";
            //Console.WriteLine($"Lorem {a} ipsum dolor {s}!");
            //Console.WriteLine(@"Lorem
            //ipsum
            //dolor!");

            //float t = 1.25f;
            //double d = t;

            //int @int = 8;

            //float f = 1.34f;
            //f++;

            //int a = 5;
            //if (a == 5)
            //{
            //    Console.WriteLine(a);
            //}
            //else
            //{
            //    Console.WriteLine(0);
            //}

            //switch (f)
            //{
            //    case 2.34f:
            //        Console.WriteLine("1.3444");
            //        break;
            //    default:
            //        break;
            //}

            //string s = a switch
            //{
            //    1 => "lalala",
            //    2 => "blabla",
            //    3 => "lololo",
            //    _ => "default"
            //};

            //int b = a > 0 ? 22 : 55;

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine("mama");
            //}
            //int a = 9;
            //while (a == 0)
            //{

            //}

            //do
            //{

            //} while (a == 9);

            //int t = 5;
            //double[] nums = new double[t];
            //for (int i = 0; i < t; i++)
            //{
            //     nums[i] = double.Parse(Console.ReadLine());
            //}
            //double sum = nums[0], prod = nums[0], min = nums[0], max = nums[0];

            //var s = nums.Sum();
            //for (int i = 1; i < t; i++)
            //{
            //    sum += nums[i];
            //    prod *= nums[i];
            //    if (nums[i] > max)
            //    {
            //        max = nums[i];
            //    }
            //    else if (nums[i] < min)
            //    {
            //        min = nums[i];
            //    }
            //}
            //Console.WriteLine($"Sum: {sum}\nProd: {prod}\nMin: {min}\nMax: {max}");

            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());
            //for (int i = a; i <= b; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write($"{i} ");
            //    }
            //    Console.Write("\n");
            //}

            //Console.Read();
        }
    }

    //static void MyFunc(ref int[] arr, ref int a, out int b)
    //{
    //    Console.WriteLine("In Func");
    //    Console.WriteLine(arr[0]);
    //    Console.WriteLine(a);
    //    //arr[0] = 1000;
    //    arr = [7, 87, 98, 9, 0, 9, 8];
    //    a = 999;
    //    Console.WriteLine("--------");
    //    Console.WriteLine(arr[0]);
    //    Console.WriteLine(a);

    //    b = 555;
    //}

    //static int GetSum(params int[] arr)
    //{
    //    int s = 0;
    //    for (int i = 0; i < arr.Length; i++)
    //    {
    //        s += arr[i];
    //    }

    //    return s;
    //}

    //static void F1()
    //{
    //    F2();
    //}

    //static void F2()
    //{
    //    try
    //    {
    //        int a = Convert.ToInt32(Console.ReadLine());
    //        int b = Convert.ToInt32(Console.ReadLine());
    //        Console.WriteLine(a / b);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new DivideByZeroException("Div by zero is not allowed", ex);
    //    }
    //}

    //class Song
    //{
    //    // https://www.tinkercad.com/things/3TXFqL2yrrL-bodacious-duup?sharecode=qZlcqgnz7y0jqEQi3UgNOD-HMB7ZgpDnTMMsHq9TJUs
    //    const int C = 261, D = 293, E = 329, F = 349, G = 392, A = 440, B = 493;
    //    const int C1 = 523, D1 = 587, E1 = 660, F1 = 699, G1 = 784, A1 = 880, B1 = 932;
    //    const int II = 500, III = 250, IV = 125, d = 100;
    //    const int songOneSize = 54, songTwoSize = 161;

    //    static int[] songOne = {
    //            B, B, A, G, D, D, D, G, B, A, A, A, G, A, B, B, B, B,
    //            C1, C1, D1, D1, G, G, D, A, A, A, G, A, B, C1, B, A, G, D,
    //            D, B, C1, D1, D1, G, G, B, C1, A, B, G, G, G, F, A, G, G
    //        };
    //    static int[] songTwo = {
    //            C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, A1, F1, D1, C1, E1, G1,
    //            A1, F1, D1, C1, E1, G1, A1, F1, D1, C1, E1, G1, A1, F1, D1, C1, B, C1, D, C1, A, F, C, F, A, C1, C1, B, C1, B, C1, D1, A,
    //            C1, B, B, A, B, A, B, G, E, C, E, G, B, B, A, B, A, B, C1, D1, C1, B, G, B, A, F1, E1, F1, E1, F1, C1, A, F, A, C1, F1,
    //            F1, E1, F1, E1, F1, G1, C1, E1, D1, D1, C1, D1, C1, D1, B, G, C1, B, C1, B, C1, A, F, B, A, B, A, B, G, E, F, G1, E1, A1, E1,
    //            G1, E1, A1, G1, E1, A1, E1, G1, E1, F1, A1, F1, B1, F1, A1, F1, B1, F1, A1, F1, B1, F1, A1, G1, G1
    //        };
    //    static int[] songOneDur = {
    //            IV, III, IV, III, III, III, IV, III, IV, III, III, IV, III, IV, III, III, III, IV,
    //            IV, IV, IV, III, III, III, IV, III, IV, IV, IV, IV, III, IV, III, IV, III, III,
    //            III, IV, III, IV, III, III, III, IV, III, IV, III, III, III, IV, III, IV, II, II
    //        };
    //    static int[] songTwoDur = {
    //            III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III,
    //            III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, IV, IV, IV, IV, III, III, III, III, III+d, IV, II+d, IV, IV, IV, IV, III, III+d, IV,
    //            III, III, IV, IV, IV, IV, III, III, III, III, III, IV, II+d, IV, IV, IV, IV, IV, IV, IV, IV, IV, IV, III, II, IV, IV, IV, IV, III, III, III, III+d, IV, II+d,
    //            IV, IV, IV, IV, III, III+d, IV, III, III, IV, IV, IV, IV, III, III, III, IV, IV, IV, IV, III, III, III, IV, IV, IV, IV, III, III, III, II+d, II, III, II, III,
    //            II, III, II+d, II, III, II, III, II, III, II+d, II, III, II, III, II, III, II+d, III, II, III, II, III, II, III, II+d
    //        };
    //public
    //    static void PlaySong()
    //    {
    //        for (int i = 0; i < songOneSize; i++) //Flower of Scotland
    //        {
    //            int duration = songOneDur[i] * 2;

    //            Console.Beep(songOne[i], duration);
    //        }
    //        for (int i = 0; i < songTwoSize; i++) //Good Omens
    //        {
    //            int duration = songTwoDur[i] * 2;

    //            Console.Beep(songTwo[i], duration);
    //        }
    //    }
    //}
}

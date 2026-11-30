using System;
using System.Threading;
using System.Text;

namespace C_Sharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "C#";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Blue;
            //Console.SetWindowSize(30, 15);
            //Console.SetBufferSize(30, 15);
            Console.Clear();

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

            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            for (int i = a; i <= b; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("\n");
            }

            Console.Read();
        }
    }
    class Song
    {
        // https://www.tinkercad.com/things/3TXFqL2yrrL-bodacious-duup?sharecode=qZlcqgnz7y0jqEQi3UgNOD-HMB7ZgpDnTMMsHq9TJUs
        const int C = 261, D = 293, E = 329, F = 349, G = 392, A = 440, B = 493;
        const int C1 = 523, D1 = 587, E1 = 660, F1 = 699, G1 = 784, A1 = 880, B1 = 932;
        const int II = 500, III = 250, IV = 125, d = 100;
        const int songOneSize = 54, songTwoSize = 161;
    
        static int[] songOne = {
                B, B, A, G, D, D, D, G, B, A, A, A, G, A, B, B, B, B,
                C1, C1, D1, D1, G, G, D, A, A, A, G, A, B, C1, B, A, G, D,
                D, B, C1, D1, D1, G, G, B, C1, A, B, G, G, G, F, A, G, G
            };
        static int[] songTwo = {
                C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, B, F1, D1, C1, E1, G1, A1, F1, D1, C1, E1, G1,
                A1, F1, D1, C1, E1, G1, A1, F1, D1, C1, E1, G1, A1, F1, D1, C1, B, C1, D, C1, A, F, C, F, A, C1, C1, B, C1, B, C1, D1, A,
                C1, B, B, A, B, A, B, G, E, C, E, G, B, B, A, B, A, B, C1, D1, C1, B, G, B, A, F1, E1, F1, E1, F1, C1, A, F, A, C1, F1,
                F1, E1, F1, E1, F1, G1, C1, E1, D1, D1, C1, D1, C1, D1, B, G, C1, B, C1, B, C1, A, F, B, A, B, A, B, G, E, F, G1, E1, A1, E1,
                G1, E1, A1, G1, E1, A1, E1, G1, E1, F1, A1, F1, B1, F1, A1, F1, B1, F1, A1, F1, B1, F1, A1, G1, G1
            };
        static int[] songOneDur = {
                IV, III, IV, III, III, III, IV, III, IV, III, III, IV, III, IV, III, III, III, IV,
                IV, IV, IV, III, III, III, IV, III, IV, IV, IV, IV, III, IV, III, IV, III, III,
                III, IV, III, IV, III, III, III, IV, III, IV, III, III, III, IV, III, IV, II, II
            };
        static int[] songTwoDur = {
                III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III,
                III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, III+d, IV, III, IV, IV, IV, IV, III, III, III, III, III+d, IV, II+d, IV, IV, IV, IV, III, III+d, IV,
                III, III, IV, IV, IV, IV, III, III, III, III, III, IV, II+d, IV, IV, IV, IV, IV, IV, IV, IV, IV, IV, III, II, IV, IV, IV, IV, III, III, III, III+d, IV, II+d,
                IV, IV, IV, IV, III, III+d, IV, III, III, IV, IV, IV, IV, III, III, III, IV, IV, IV, IV, III, III, III, IV, IV, IV, IV, III, III, III, II+d, II, III, II, III,
                II, III, II+d, II, III, II, III, II, III, II+d, II, III, II, III, II, III, II+d, III, II, III, II, III, II, III, II+d
            };
    public
        static void PlaySong()
        {
            for (int i = 0; i < songOneSize; i++) //Flower of Scotland
            {
                int duration = songOneDur[i] * 2;
    
                Console.Beep(songOne[i], duration);
            }
            for (int i = 0; i < songTwoSize; i++) //Good Omens
            {
                int duration = songTwoDur[i] * 2;
    
                Console.Beep(songTwo[i], duration);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace C_Sharp
{
	class City
	{
		string name;
		readonly string country;
		private int population;
		public int Population
		{
			get { return population; }
			set
			{
				if (value < 0)
				{
					throw new ArgumentException("Population cannot be negative");
					//Console.WriteLine("Population cannot be negative");
					//return;
				}
                population = value;
            }
		}
		string code;
		string[] districts;

        public string Name { get; set; }

        public City()
		{
			name = "Mykolaiv";
			country = "Ukraine";
			population = 400000;
			code = "0512";
			districts = new string[] { "Inhulskiy", "Centralniy", "Korabelniy", "Zavodskiy" };
		}

		public City(string name, string country, int population, string code, params string[] districts)
		{
			this.name = name;
			this.country = country;
			this.population = population;
			this.code = code;
            this.districts = districts;
            //this.districts = new string[districts.Length];
            //for (int i = 0; i < districts.Length; i++)
            //{
            //	this.districts[i] = districts[i];
            //}
        }

		public void SetName(string name)
		{
			this.name = name;
		}
		public void SetPopulation(int population)
		{
			this.population = population;
		}
		public void SetPhoneCode(string code)
		{
			this.code = code;
		}
		public void SetDistricts(params string[] districts)
		{
			this.districts = districts;
		}

		public string GetName()
		{
			return name;
		}
		public string GetCountry()
		{
			return country;
		}
		public int GetPopulation()
		{
			return population;
		}
		public string GetPhoneCode()
		{
			return code;
		}
		public string[] GetDistricts()
		{
			return districts;
		}

		public void Print()
		{
            Console.Write($"City {name} is located in {country} " +
				$"with population of {population} people. It's telephone code is {code}.\n" +
				$"Districts are: ");
			foreach (string district in districts)
			{
                Console.Write($"{district}; ");
			}
            Console.WriteLine();
		}
	}

	struct Point
	{
		public int X;
		public int Y;

		public Point(int x, int y)
		{
			X = x;
			Y = y;
		}

		public void Print()
		{
			Console.WriteLine($"({X}, {Y})");
		}
	}
}

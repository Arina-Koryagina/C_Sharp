using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    interface IPart
    {
        string GetName();
        void Build();
        bool IsBuilt();
    }

    class Basement : IPart
    {
        bool Built = false;

        public string GetName() => "Basement";

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt() => Built;
    }
    class Wall : IPart
    {
        bool Built = false;

        public string GetName() => "Wall";

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt() => Built;
    }
    class Door : IPart
    {
        bool Built = false;

        public string GetName() => "Door";

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt() => Built;
    }
    class Window : IPart
    {
        bool Built = false;

        public string GetName() => "Window";

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt() => Built;
    }
    class Roof : IPart
    {
        bool Built = false;
        public string GetName() => "Roof";

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt() => Built;
    }

    class House(params IPart[] _parts)
    {
        public List<IPart> parts = [.. _parts];
        public bool Completed = false;
    }

    interface IWorker
    {
        public void Work(House house);
    }

    class Worker : IWorker
    {
        public void Work(House house)
        {
            for (int i = 0; i < house.parts.Count; i++)
            {
                if (!house.parts[i].IsBuilt())
                {
                    house.parts[i].Build();
                    if (i == house.parts.Count - 1)
                        house.Completed = true;

                    return;
                }
            }
        }
    }

    class TeamLeader : IWorker
    {
        public void Work(House house)
        {
            int count = 0;
            Console.WriteLine("Already built: ");
            for (int i = 0; i < house.parts.Count; i++)
            {
                if (house.parts[i].IsBuilt())
                {
                    count++;
                    Console.WriteLine(house.parts[i].GetName());
                }
            }
            Console.Write($"That is {count * 100/house.parts.Count}%\n\n");
        }
    }

    class Team
    {
        readonly List<IWorker> brigade = [new TeamLeader()];
        
        public Team(int size)
        {
            for (int i = 0; i < size; i++)
            {
                brigade.Add(new Worker());
            }
        }

        public void Work(House house)
        {
            Random rnd = new();
            while (!house.Completed)
            {
                int i = rnd.Next(brigade.Count);
                brigade[i].Work(house);
            }
            Console.WriteLine("---------------");
            brigade[0].Work(house);
        }
    }
}

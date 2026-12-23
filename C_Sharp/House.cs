using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    interface IPart
    {
        public void Build();
        public bool IsBuilt();
    }

    class Basement : IPart
    {
        bool Built = false;

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt()
        {
            return Built;
        }
    }
    class Wall : IPart
    {
        bool Built = false;

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt()
        {
            return Built;
        }
    }
    class Door : IPart
    {
        bool Built = false;

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt()
        {
            return Built;
        }
    }
    class Window : IPart
    {
        bool Built = false;

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt()
        {
            return Built;
        }
    }
    class Roof : IPart
    {
        bool Built = false;

        public void Build()
        {
            Built = true;
        }

        public bool IsBuilt()
        {
            return Built;
        }
    }

    class House
    {
        public enum Part { Basement = 0, Wall = 1, Door = 5, Window = 6, Roof = 10 };
        public List<IPart> parts;
        public bool Completed = false;
        public House()
        {
            parts = [new Basement()];
            for (int i = 0; i < 4; i++)
            {
                parts.Add(new Wall());
            }
            parts.Add(new Door());
            for (int i = 0; i < 4; i++)
            {
                parts.Add(new Window());
            }
            parts.Add(new Roof());
        }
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
                    switch (i)
                    {
                        case 0: Console.WriteLine("Basement"); break;
                        case 1: case 2: case 3: case 4: Console.WriteLine("Wall"); break;
                        case 5: Console.WriteLine("Door"); break;
                        case 6: case 7: case 8: case 9: Console.WriteLine("Window"); break;
                        case 10: Console.WriteLine("Roof"); break;
                        default: break;
                    }
                }
            }
            Console.Write($"That is {count * 100/house.parts.Count}%\n");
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

        public void Work()
        {
            House h = new();

            while (!h.Completed)
            {
                for (int i = 0; i < brigade.Count; i++)
                {
                    brigade[i].Work(h);
                    if (h.Completed) return;
                }
            }
        }
    }
}

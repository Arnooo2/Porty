using System.Threading;

namespace ConsoleApp13
{
    class DockShip
    {
        public int product { get; set;  } = 1000;
        public bool TakeProduct(int amount)
        {
            if (product < amount)
                return false;

            product -= amount;
            return true;
        }

    }
    class Cran : DockShip
    {
        public void LoadShip(Ship ship, DockShip dock)
        {
            while (ship.isntFull() && dock.TakeProduct(10))
            {
                ship.Load(10);
                dock.product -= 10;
                Console.WriteLine($"Dockship {dock.product} | Ship {ship.product}");
                Thread.Sleep(100);
            }
            Console.WriteLine("Loading complete");
            Thread.Sleep(1000);

        }
    }
    class Ship : DockShip
    {
        public int capacity { get; }
        public int product { get; set; } = 0;
        public Ship(int cap)
        {
            capacity = cap;
            product = 0;
        }
        public bool isntFull()
        {
            return product < capacity;
        }
        public void Load(int amount)
        {
            product += amount;
            if (product > capacity)
                product = capacity;
        }


    }
        class ShipsRaid
        {
        private Queue<Ship> ships;
        public ShipsRaid()
        {
            ships = new Queue<Ship>();
        }
        public void AddShip(Ship ship)
        {
            ships.Enqueue(ship);
        }
        public Ship GetNextShip()
        {
            if (ships.Count > 0)
                return ships.Dequeue();
            else
                Console.WriteLine("No ships in the raid");
                return null;
        }


    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            DockShip dockShip = new DockShip();
            Cran cran = new Cran();
            Ship ship1 = new Ship(300);
            Ship ship2 = new Ship(500);
            Ship ship3 = new Ship(700);
            ShipsRaid raid = new ShipsRaid();

            raid.AddShip(ship1);
            raid.AddShip(ship2);
            raid.AddShip(ship3);

            Ship currentShip = raid.GetNextShip();
            cran.LoadShip(currentShip, dockShip);

            currentShip = raid.GetNextShip();
            cran.LoadShip(currentShip, dockShip);

            currentShip = raid.GetNextShip();
            cran.LoadShip(currentShip, dockShip);

            Console.WriteLine("All ships loaded.");
        }
    }
}

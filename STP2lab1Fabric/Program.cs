using System;


namespace FactoryMethodPattern
{
    public abstract class Flight
    {
        protected double ticketPrice;
        protected int capacity;

        public double TicketPrice
        {
            get { return ticketPrice; }
            set { ticketPrice = value; }
        }

        public int Capacity
        {
            get { return capacity; }
            set { capacity = value; }
        }

        public Flight(double price, int cap)
        {
            TicketPrice = price;
            Capacity = cap;
        }

        public abstract double ExpectedRevenue();
        public abstract void Display();
    }

    public class BasicFlight : Flight
    {
        public BasicFlight(double price, int cap) : base(price, cap)
        {
        }

        public override double ExpectedRevenue()
        {
            return TicketPrice * Capacity;
        }

        public override void Display()
        {
            Console.WriteLine($"Базовый рейс: цена = {TicketPrice:F2}, вместимость = {Capacity}");
            Console.WriteLine($"Ожидаемый доход: {ExpectedRevenue():F2}");
        }
    }

    public class BeddingFlight : Flight
    {
        private int beddingPercentage;

        public int BeddingPercentage
        {
            get { return beddingPercentage; }
            set
            {
                if (value >= 0 && value <= 100)
                    beddingPercentage = value;
            }
        }

        public BeddingFlight(double price, int cap, int beddingPct) : base(price, cap)
        {
            BeddingPercentage = beddingPct;
        }

        public override double ExpectedRevenue()
        {
            double baseRevenue = TicketPrice * Capacity;
            double beddingRevenue = (BeddingPercentage / 100.0) * Capacity * 50;
            return baseRevenue + beddingRevenue;
        }

        public override void Display()
        {
            Console.WriteLine($"Рейс с постельным бельем: цена = {TicketPrice:F2}, вместимость = {Capacity}");
            Console.WriteLine($"Процент с постельным бельем: {BeddingPercentage}%");
            Console.WriteLine($"Ожидаемый доход: {ExpectedRevenue():F2}");
        }
    }

    public abstract class FlightFactory
    {
        public abstract Flight CreateFlight(double price, int capacity, params object[] parameters);
    }

    public class BasicFlightFactory : FlightFactory
    {
        public override Flight CreateFlight(double price, int capacity, params object[] parameters)
        {
            return new BasicFlight(price, capacity);
        }
    }

    public class BeddingFlightFactory : FlightFactory
    {
        public override Flight CreateFlight(double price, int capacity, params object[] parameters)
        {
            if (parameters.Length > 0 && parameters[0] is int beddingPct)
            {
                return new BeddingFlight(price, capacity, beddingPct);
            }
            return new BeddingFlight(price, capacity, 0);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Паттерн Фабричный метод ===");

            FlightFactory basicFactory = new BasicFlightFactory();
            FlightFactory beddingFactory = new BeddingFlightFactory();

            Flight basicFlight = basicFactory.CreateFlight(1000, 50);
            Flight beddingFlight = beddingFactory.CreateFlight(1000, 50, 30);

            Console.WriteLine("\nСозданные рейсы через фабричные методы:");
            basicFlight.Display();
            Console.WriteLine();
            beddingFlight.Display();

            Console.ReadKey();
        }
}
}
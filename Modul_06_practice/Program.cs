using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Стратегия 

interface ICostCalculationStrategy
{
    double Calculate(double distance, string serviceClass, int people);
}

class PlaneStrategy : ICostCalculationStrategy
{
    public double Calculate(double distance, string serviceClass, int people)
    {
        double price = distance * 5;
        if (serviceClass == "business") price *= 1.5;
        return price * people;
    }
}

class TrainStrategy : ICostCalculationStrategy
{
    public double Calculate(double distance, string serviceClass, int people)
    {
        double price = distance * 2;
        if (serviceClass == "business") price *= 1.2;
        return price * people;
    }
}

class BusStrategy : ICostCalculationStrategy
{
    public double Calculate(double distance, string serviceClass, int people)
    {
        return distance * 1 * people;
    }
}

class TravelBookingContext
{
    public ICostCalculationStrategy strategy;

    public double GetPrice(double distance, string serviceClass, int people, double discount)
    {
        if (strategy == null) throw new Exception("Стратегия не выбрана");
        double price = strategy.Calculate(distance, serviceClass, people);
        return price - price * discount;
    }
}

// Наблюдатель

interface IObserver
{
    void Update(string stock, double price);
}

interface ISubject
{
    void Subscribe(string stock, IObserver observer);
    void Unsubscribe(string stock, IObserver observer);
}

class StockExchange : ISubject
{
    Dictionary<string, List<IObserver>> subs = new Dictionary<string, List<IObserver>>();

    public void Subscribe(string stock, IObserver observer)
    {
        if (!subs.ContainsKey(stock))
            subs[stock] = new List<IObserver>();
        subs[stock].Add(observer);
    }

    public void Unsubscribe(string stock, IObserver observer)
    {
        if (subs.ContainsKey(stock))
            subs[stock].Remove(observer);
    }

    public async void ChangePrice(string stock, double price)
    {
        Console.WriteLine("Биржа: " + stock + " = " + price);
        await Task.Delay(500);

        if (subs.ContainsKey(stock))
            foreach (var o in subs[stock])
                o.Update(stock, price);
    }
}

class Trader : IObserver
{
    public void Update(string stock, double price)
    {
        Console.WriteLine("Трейдер получил " + stock + " " + price);
    }
}

class Robot : IObserver
{
    double limit;

    public Robot(double limit)
    {
        this.limit = limit;
    }

    public void Update(string stock, double price)
    {
        if (price < limit)
            Console.WriteLine("Робот покупает " + stock);
        else
            Console.WriteLine("Робот ничего не делает");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Бронирования путешествий");

        TravelBookingContext booking = new TravelBookingContext();

        Console.WriteLine("Транспорт: 1.самолет 2.поезд 3.автобус");
        string t = Console.ReadLine();

        if (t == "1") booking.strategy = new PlaneStrategy();
        else if (t == "2") booking.strategy = new TrainStrategy();
        else booking.strategy = new BusStrategy();

        Console.Write("Расстояние: ");
        double distance = double.Parse(Console.ReadLine());

        Console.Write("Класс (economy/business): ");
        string serviceClass = Console.ReadLine();

        Console.Write("Пассажиры: ");
        int people = int.Parse(Console.ReadLine());

        Console.Write("Скидка (0,1 = 10%): ");
        double discount = double.Parse(Console.ReadLine());

        try
        {
            double price = booking.GetPrice(distance, serviceClass, people, discount);
            Console.WriteLine("Стоимость: " + price);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        Console.WriteLine();
        Console.WriteLine("=Биржа");

        StockExchange exchange = new StockExchange();

        Trader trader = new Trader();
        Robot robot = new Robot(100);

        exchange.Subscribe("AAPL", trader);
        exchange.Subscribe("AAPL", robot);
        exchange.Subscribe("GOOG", trader);

        exchange.ChangePrice("AAPL", 95);
        exchange.ChangePrice("GOOG", 150);

        Console.ReadLine();
    }
}
namespace Lesson17HW
{
  internal class Program
  {
    static void Main()
    {
      CarManager manager = new CarManager();

      while (true)
      {
        Console.WriteLine("\n--- CAR MANAGEMENT SYSTEM ---");
        Console.WriteLine("1. Add car");
        Console.WriteLine("2. Show all cars");
        Console.WriteLine("3. Find car by name");
        Console.WriteLine("4. Exit");

        Console.Write("Choose an option: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
          case "1":
            Car car = new Car();

            Console.Write("Brand: ");
            car.Brand = Console.ReadLine();

            Console.Write("Model: ");
            car.Model = Console.ReadLine();

            Console.Write("Year: ");
            car.Year = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            car.Price = decimal.Parse(Console.ReadLine());

            Console.Write("Color: ");
            car.Color = Console.ReadLine();

            manager.AddCar(car);
            break;

          case "2":
            manager.ShowAllCars();
            break;

          case "3":
            Console.Write("Enter brand or model: ");
            string name = Console.ReadLine();

            manager.FindCarByName(name);
            break;

          case "4":
            return;

          default:
            Console.WriteLine("Invalid option!");
            break;
        }
      }
    }
  }
}

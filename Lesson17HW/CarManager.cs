using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson17HW
{
  using System;
  using System.IO;
  using System.Collections.Generic;
  using System.Linq;

  public class CarManager
  {
    private string filePath = "Data/CarsData.txt";

    ///////////////////////
    public void AddCar(Car car)
    {
      string carData = $"{car.Brand},{car.Model},{car.Year},{car.Price},{car.Color}";

      File.AppendAllText(filePath, carData + Environment.NewLine);

      Console.WriteLine("Car added successfully!");
    }

    //////////////////////////
    public void ShowAllCars()
    {
      string[] lines = File.ReadAllLines(filePath);

      foreach (string line in lines)
      {
        string[] data = line.Split(',');

        Car car = new Car
        {
          Brand = data[0],
          Model = data[1],
          Year = int.Parse(data[2]),
          Price = decimal.Parse(data[3]),
          Color = data[4]
        };

        Console.WriteLine($"{car.Brand} {car.Model} | {car.Year} | {car.Price} | {car.Color}");
      }
    }

    ////////////////////////
    public void FindCarByName(string name)
    {
      string[] lines = File.ReadAllLines(filePath);

      foreach (string line in lines)
      {
        string[] data = line.Split(',');

        if (data[0].Equals(name, StringComparison.OrdinalIgnoreCase) ||
            data[1].Equals(name, StringComparison.OrdinalIgnoreCase))
        {
          Console.WriteLine($"Found: {data[0]} {data[1]} | {data[2]} | {data[3]} | {data[4]}");
          return;
        }
      }

      Console.WriteLine("Car not found!");
    }
  }
}

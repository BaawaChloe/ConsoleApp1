using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void GenerateTemperatureTable(double startCelsius, double endCelsius, double step)
        {
            Console.WriteLine("\n---Advanced Temperature Table---");
            Console.WriteLine("Celsius\t\tFahrenheit \t\tKelvin");
            Console.WriteLine("--------------------------------------------");

for (double celsius = startCelsius; celsius <= endCelsius; celsius++) {
                double fahrenheit = (celsius * 9 / 5) + 32;
                double kelvin = celsius + 273.15;

                Console.WriteLine($"{celsius:F1}°C\t\t{fahrenheit:F1}°F\t\t{kelvin:F2}K");

            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Temperature in Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            double fahrenhiet = (celsius * 9 / 5) + 32;
            Console.WriteLine($"{celsius}C is {fahrenhiet}F ");
            GenerateTemperatureTable(0, 50, 10);


Console.ReadKey();
        }
    }
}

using System;

namespace PROG6221_ICE_Task_2
{

    public delegate double Converter(double value);
    public class Temperature
    {
        public static double CelsiusToFahrenheit(double c)
        {
            return (c * 9 / 5) + 32;
        }

        public static double FahrenheitToCelsius(double f)
        {
            return (f - 32) * 5 / 9;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter temperature: ");
            double temp = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose conversion:");
            Console.WriteLine("1: Celsius to Fahrenheit");
            Console.WriteLine("2: Fahrenheit to Celsius");
            Console.Write("Your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            Converter converter;

            if (choice == 1)
            {
                converter = Temperature.CelsiusToFahrenheit;
            }
            else if (choice == 2)
            {
                converter = Temperature.FahrenheitToCelsius;
            }
            else
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            double result = converter(temp);

            Console.WriteLine($"Converted temperature: {result}");
        }
    }
}
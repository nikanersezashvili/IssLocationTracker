using System;
using System.Globalization;
using System.Threading.Tasks;

namespace IssLocationTracker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Write("Enter update interval in seconds (e.g., 0.5 or 1): ");

            // Replaces a comma with a dot just in case you type 0,5 instead
            string input = Console.ReadLine()?.Replace(",", ".");

            double intervalSeconds = 1.0; // Default to 1 second

            
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedInterval))
            {
                if (parsedInterval >= 0.5)
                {
                    intervalSeconds = parsedInterval;
                }
                else
                {
                    Console.WriteLine("Interval cannot be less than 0.5 seconds. Defaulting to 1 second.");
                }
            }
            else if (!string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input. Defaulting to 1 second.");
            }

            int delayMilliseconds = (int)(intervalSeconds * 1000);
            IssLocationService locationService = new IssLocationService();

            Console.WriteLine("\nStarting tracker...\n");

            while (true)
            {
                IssLocation? location = await locationService.GetCurrentLocationAsync();

                if (location != null)
                {
                    Console.WriteLine("ISS Location Tracker");
                    Console.WriteLine("--------------------");
                    Console.WriteLine($"Time: {DateTime.Now:HH:mm:ss}");
                    Console.WriteLine($"Satellite: {location.Name.ToUpper()}");
                    Console.WriteLine($"Latitude: {location.Latitude}");
                    Console.WriteLine($"Longitude: {location.Longitude}");
                    Console.WriteLine($"Altitude: {Math.Round(location.Altitude, 2)} {location.Units}");
                    Console.WriteLine($"Velocity: {Math.Round(location.Velocity, 2)} km/h");
                    Console.WriteLine($"Visibility: {location.Visibility}");
                    Console.WriteLine($"Updating again in {intervalSeconds} second(s)...\n");
                }
                else
                {
                    Console.WriteLine($"Could not fetch ISS location. Trying again in {intervalSeconds} second(s)...\n");
                }

                await Task.Delay(delayMilliseconds);
            }
        }
    }
}
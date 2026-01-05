using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ApiWeatherConsole
{
    class Current_units
    {
        public string temperature_2m {  get; set; }
        public string wind_speed_10m { get; set; }
    }
    class Current
    {
        public float temperature_2m { get; set; }
        public float wind_speed_10m { get; set; }
    }
    class Root
    {
        public Current current {  get; set; }
        public Current_units current_units { get; set; }
    }


    class Program
    {
      

        static void Main(string[] args)
        {
            // Cnsole text - green.
            Console.ForegroundColor = ConsoleColor.Green;

            bool start = true;

            while (start)
            {
                using (WebClient web = new WebClient())
                {
                    try
                    {
                        // Api URL.
                        var TemplateURL = "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,wind_speed_10m&hourly=temperature_2m,relative_humidity_2m,wind_speed_10m";

                        // Read city name.
                        Console.WriteLine("City: ");
                        var coords = GetCoordinates(Console.ReadLine());

                        // Add longitude & longitude.
                        double latitude = coords.Value.lat;
                        double longitude = coords.Value.lon;

                        // Api request with 2 parameters.
                        string URL = string.Format(TemplateURL, latitude, longitude);

                        var json = web.DownloadString(URL);

                        // Convert Json to 1 objects.
                        var info = JsonConvert.DeserializeObject<Root>(json);

                        Console.WriteLine("temperature:" + info.current.temperature_2m + info.current_units.temperature_2m);
                        Console.WriteLine("wind:" + info.current.wind_speed_10m + info.current_units.wind_speed_10m);

                    }
                    catch(Exception e) 
                    {
                        Console.WriteLine(e.Message);
                    }
                }

                // Restart?
                Console.WriteLine("Search again Y / N?");
                var select = Console.ReadLine().ToUpper();

                switch (select) 
                {
                    case "Y":
                        start = true; 
                        break;
                    case "N":
                        start = false;
                        break;
                    default:
                        start = false;
                        break;
                }

            }

        }


        // Convert city name to coordinates.
        static (double lat, double lon)? GetCoordinates(string name)
        {
            using (WebClient web = new WebClient())
            {
                // URL Api & ApiKey.
                var TemplateURLcity = "https://api.api-ninjas.com/v1/city?name={0}";
                var ApiKey = "DfhRB6rY5X5vDvKiNixKmw==1OL8TnUuxeiCTINa";

                //Add city as parameter.
                string URL = string.Format(TemplateURLcity, Uri.EscapeDataString(name));

                //Add ApiKey and accept json.
                web.Headers.Add("X-Api-Key", ApiKey);
                web.Headers.Add(HttpRequestHeader.Accept, "application/json");

                // Run Api.
                var json = web.DownloadString(URL);

                // Convert Json to list of objects.
                var info = JsonConvert.DeserializeObject<List<Coordinate>>(json);

                // Find first from list of objects.
                var city = info.FirstOrDefault();

                // Return latitude & longitude.
                if (city != null)
                {
                    Console.WriteLine("Latitude: " + city.latitude);
                    Console.WriteLine("Longitude: " + city.longitude);
                    return (city.latitude, city.longitude);
                }
                else
                {
                    Console.WriteLine("Keine Stadt gefunden.");
                    return null;
                }
            }

        }

        class Coordinate
        {
            public string name {  get; set; }
            public double latitude { get; set; }
            public double longitude { get; set; }

        }
    }
}
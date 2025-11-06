using MathLibrary;
using HtmlAgilityPack;
using Lab9dzz;

namespace lab9dzz
{
    public delegate void Log(string message);
    internal class Program
    {

        static async Task Main(string[] args)
        {
            //1
            var math = new MathTools();
            Console.WriteLine(math.Add(1, 2));
            Console.WriteLine(math.Multiply(3, 4));

            //2
            //HtmlWeb web = new HtmlWeb();
            //HtmlDocument doc = await web.LoadFromWebAsync("https://example.com");
            //var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //if (titleNode != null)
            //{
            //    Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
            //}

            //3
            Log del = LogToConsole;
            del("hello");
            static void LogToConsole(string message) => Console.WriteLine($"Сообщение: {message}");

            //4
            Temp thermometer = new Temp();
            thermometer.TemperatureTooHigh += OnTemperatureTooHigh;
            thermometer.Measure(25);
            thermometer.Measure(105);
        }
        static void OnTemperatureTooHigh(string message)
        {
            Console.WriteLine(message);

            //5
            static void PrintLength(string? input)
            {
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Равна null");
                }
                else
                {
                    Console.WriteLine($"Длина {input.Length}");
                }
            }
            static void Main(string[] args)
            {
                PrintLength("hello");
                PrintLength("");
            }

            //6
            SmartLight light = new SmartLight();
            light.OnStateChanged += message => Console.WriteLine(message);
            light.Toggle();
            light.Toggle();
            string json = light.ToJoson();
            Console.WriteLine(json);
            SmartLight newlight = SmartLight.FromJson(json);
            Console.WriteLine(newlight.IsOn);

        }
    }
}
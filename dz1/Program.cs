using System;
using System.Net;
using System.Net.Sockets;

class dz1
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("=== Основи мережевого програмування ===");
            Console.WriteLine("1. Розбір URL");
            Console.WriteLine("2. IP-адреси сайту");
            Console.WriteLine("3. Мій комп'ютер у мережі");
            Console.WriteLine("4. TCP EndPoint аналізатор");
            Console.WriteLine("5. Перевірка доступності сайту");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ParseURL();
                    break;
                case "2":
                    GetIPAddresses();
                    break;
                case "3":
                    MyComputerInfo();
                    break;
                case "4":
                    AnalyzeEndPoint();
                    break;
                case "5":
                    CheckWebsiteAvailability();
                    break;
                case "0":
                    Console.WriteLine("До побачення!");
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }

    static void ParseURL()
    {
        Console.Write("\nВведіть URL: ");
        string url = Console.ReadLine();

        if (!url.Contains("://"))
        {
            url = "https://" + url;
        }

        Uri uri = new Uri(url);

        Console.WriteLine($"Схема: {uri.Scheme}");
        Console.WriteLine($"Хост: {uri.Host}");
        Console.WriteLine($"Шлях: {uri.AbsolutePath}");
        Console.WriteLine($"Параметри: {uri.Query}");
    }

    static void GetIPAddresses()
    {
        Console.Write("\nВведіть домен: ");
        string domain = Console.ReadLine();

        IPAddress[] addresses = Dns.GetHostAddresses(domain);

        Console.WriteLine($"IP адреси для {domain}:");
        foreach (var ip in addresses)
        {
            Console.WriteLine($"- {ip}");
        }
    }

    static void MyComputerInfo()
    {
        string hostName = Dns.GetHostName();
        Console.WriteLine($"\nІм'я комп'ютера: {hostName}");

        IPAddress[] addresses = Dns.GetHostAddresses(hostName);

        Console.WriteLine("IP адреси:");
        foreach (var ip in addresses)
        {
            Console.WriteLine($"- {ip}");
        }

        Console.WriteLine($"Перевірено: {DateTime.Now}");
    }

    static void AnalyzeEndPoint()
    {
        try
        {
            Console.Write("\nВведіть IP: ");
            string ipString = Console.ReadLine();

            Console.Write("Введіть порт: ");
            int port = int.Parse(Console.ReadLine());

            IPAddress ip = IPAddress.Parse(ipString);
            IPEndPoint endPoint = new IPEndPoint(ip, port);

            Console.WriteLine($"Створено Endpoint: {endPoint}");
            Console.WriteLine($"Тип адреси: {endPoint.AddressFamily}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    static void CheckWebsiteAvailability()
    {
        Console.Write("\nВведіть сайт: ");
        string domain = Console.ReadLine();

        try
        {
            IPAddress[] addresses = Dns.GetHostAddresses(domain);
            IPAddress ip = addresses[0];
            Console.WriteLine($"IP: {ip}");

            using (TcpClient client = new TcpClient())
            {
                if (client.ConnectAsync(ip, 80).Wait(3000))
                {
                    Console.WriteLine("Сайт доступний");
                }
                else
                {
                    Console.WriteLine("Сайт недоступний (таймаут)");
                }
            }
        }
        catch
        {
            Console.WriteLine("Сайт недоступний");
        }
    }
}
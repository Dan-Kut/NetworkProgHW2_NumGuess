using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

internal static class Client
{
    private const string ServerAddress = "127.0.0.1";
    private const int ServerPort = 5000;

    private static void Main()
    {
        try
        {
            using TcpClient client = new TcpClient();

            Console.WriteLine("Connecting to the server...");
            client.Connect(ServerAddress, ServerPort);

            using NetworkStream stream = client.GetStream();

            using StreamReader reader = new StreamReader(
                stream,
                Encoding.UTF8,
                false,
                1024,
                leaveOpen: true);

            using StreamWriter writer = new StreamWriter(
                stream,
                new UTF8Encoding(false),
                1024,
                leaveOpen: true)
            {
                AutoFlush = true
            };

            string? welcomeMessage = reader.ReadLine();

            if (welcomeMessage is null)
            {
                Console.WriteLine("The server closed the connection.");
                return;
            }

            Console.WriteLine(welcomeMessage);

            while (true)
            {
                Console.Write("Enter your guess: ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int guess) ||
                    guess < 1 ||
                    guess > 50)
                {
                    Console.WriteLine(
                        "Please enter a valid number from 1 to 50.");

                    continue;
                }

                writer.WriteLine(guess);

                string? response = reader.ReadLine();

                if (response is null)
                {
                    Console.WriteLine("The server closed the connection.");
                    break;
                }

                Console.WriteLine($"Server: {response}");

                if (response.StartsWith("Correct!") ||
                    response.Contains("Game over!"))
                {
                    break;
                }
            }
        }
        catch (SocketException exception)
        {
            Console.WriteLine(
                $"Could not connect to the server: {exception.Message}");
        }
        catch (IOException exception)
        {
            Console.WriteLine(
                $"Connection error: {exception.Message}");
        }
    }
}
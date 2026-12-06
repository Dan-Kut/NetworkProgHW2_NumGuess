using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

internal static class Server
{
    private const int Port = 5000;
    private const int MaxAttempts = 7;

    private static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, Port);
        Random random = new Random();

        try
        {
            server.Start();

            Console.WriteLine($"Server started on port {Port}.");
            Console.WriteLine("Waiting for players...");

            while (true)
            {
                using TcpClient client = server.AcceptTcpClient();

                Console.WriteLine(
                    $"Player connected: {client.Client.RemoteEndPoint}");

                try
                {
                    PlayGame(client, random);
                }
                catch (IOException exception)
                {
                    Console.WriteLine(
                        $"The player disconnected: {exception.Message}");
                }

                Console.WriteLine("Player connection closed.");
            }
        }
        catch (SocketException exception)
        {
            Console.WriteLine($"Network error: {exception.Message}");
        }
        finally
        {
            server.Stop();
        }
    }

    private static void PlayGame(TcpClient client, Random random)
    {
        int secretNumber = random.Next(1, 51);
        int attemptsUsed = 0;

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

        writer.WriteLine(
            $"Guess a number from 1 to 50. You have {MaxAttempts} attempts.");

        Console.WriteLine($"Secret number: {secretNumber}");

        while (attemptsUsed < MaxAttempts)
        {
            string? message = reader.ReadLine();

            if (message is null)
            {
                return;
            }

            if (!int.TryParse(message, out int guess) ||
                guess < 1 ||
                guess > 50)
            {
                writer.WriteLine(
                    "Invalid input. Enter a number from 1 to 50.");

                continue;
            }

            attemptsUsed++;

            Console.WriteLine(
                $"Received guess: {guess} " +
                $"({attemptsUsed}/{MaxAttempts})");

            if (guess == secretNumber)
            {
                writer.WriteLine("Correct!");
                return;
            }

            string hint = guess < secretNumber ? "Higher" : "Lower";
            int attemptsLeft = MaxAttempts - attemptsUsed;

            if (attemptsLeft == 0)
            {
                writer.WriteLine(
                    $"{hint}. Game over! The number was {secretNumber}.");

                return;
            }

            writer.WriteLine(
                $"{hint}. Attempts left: {attemptsLeft}.");
        }
    }
}
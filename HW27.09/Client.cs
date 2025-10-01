using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    private const int DEFAULT_BUFLEN = 512;
    private const int DEFAULT_PORT = 27015;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "CLIENT SIDE";

        try
        {
            var ipAddress = IPAddress.Loopback;
            var remoteEndPoint = new IPEndPoint(ipAddress, DEFAULT_PORT);

            var clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket.Connect(remoteEndPoint);
            Console.WriteLine("Підключення до сервера встановлено.");

            Console.WriteLine("\nДоступні команди:");
            Console.WriteLine(" - 1 (дата і час)");
            Console.WriteLine(" - 2 (тільки час)");
            Console.WriteLine(" - ціле число (сервер поверне число +1)");
            Console.WriteLine(" - exit (завершити роботу)\n");

            while (true)
            {
                Console.Write("Введіть 1 (дата), 2 (час), або 'exit': ");
                var message = Console.ReadLine();
                if (string.IsNullOrEmpty(message)) break;

                byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                clientSocket.Send(messageBytes);
                Console.WriteLine($"Повідомлення надіслано: {message}");

                var buffer = new byte[DEFAULT_BUFLEN];
                int bytesReceived = clientSocket.Receive(buffer);
                string response = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
                Console.WriteLine($"Відповідь від сервера: {response}");

                if (message.ToLower() == "exit") break;
            }

            clientSocket.Shutdown(SocketShutdown.Send);
            clientSocket.Close();
            Console.WriteLine("З’єднання з сервером закрито.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
}
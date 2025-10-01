using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    private const int DEFAULT_BUFLEN = 512;
    private const int DEFAULT_PORT = 27015;
    private const int PAUSE = 1000;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "SERVER SIDE";
        Console.WriteLine("Процес сервера запущено!");
        Thread.Sleep(PAUSE);

        try
        {
            var ipAddress = IPAddress.Any;
            var localEndPoint = new IPEndPoint(ipAddress, DEFAULT_PORT);

            var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(localEndPoint);

            Console.WriteLine("Отримання адреси та порту сервера пройшло успішно!");
            Thread.Sleep(PAUSE);

            listener.Listen(10);
            Console.WriteLine("Починається прослуховування інформації від клієнта.\nБудь ласка, запустіть клієнтську програму!");

            var clientSocket = listener.Accept();
            Console.WriteLine("Підключення з клієнтською програмою встановлено успішно!");

            listener.Close();

            while (true)
            {
                var buffer = new byte[DEFAULT_BUFLEN];
                int bytesReceived = clientSocket.Receive(buffer);

                if (bytesReceived > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesReceived).Trim();
                    Console.WriteLine($"Процес клієнта надіслав повідомлення: {message}");
                    Thread.Sleep(PAUSE);

                    string response;

                    if (message == "1")
                    {
                        response = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                    }
                    else if (message == "2")
                    {
                        response = DateTime.Now.ToString("HH:mm:ss");
                    }
                    else if (message.ToLower() == "exit")
                    {
                        response = "З’єднання завершено.";
                        byte[] exitBytes = Encoding.UTF8.GetBytes(response);
                        clientSocket.Send(exitBytes);
                        Console.WriteLine($"Процес сервера надсилає відповідь: {response}");
                        Thread.Sleep(PAUSE);
                        break;
                    }
                    else if (int.TryParse(message, out int number))
                    {
                        response = (number + 1).ToString();
                    }
                    else
                    {
                        response = "Невідомий запит. Введіть 1 (дата), 2 (час), ціле число або 'exit'.";
                    }

                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    clientSocket.Send(responseBytes);
                    Console.WriteLine($"Процес сервера надсилає відповідь: {response}");
                    Thread.Sleep(PAUSE);
                }
                else
                {
                    Console.WriteLine("Помилка при отриманні даних.");
                    break;
                }
            }

            clientSocket.Shutdown(SocketShutdown.Send);
            clientSocket.Close();
            Console.WriteLine("Процес сервера завершує свою роботу!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
}
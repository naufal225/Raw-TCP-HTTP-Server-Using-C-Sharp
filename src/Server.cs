using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace rawhttp.src {
    public class HttpServer()
    {
        public void Start(int port)
        {
            var listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Server listening on: {port}");

            while (true)
            {
               try
                {
                    TcpClient client = listener.AcceptTcpClient();

                    NetworkStream stream = client.GetStream();

                    string streamRead = ReadFullRequest(stream);

                    HttpRequest request = HttpRequest.Parse(streamRead);

                    if (string.IsNullOrEmpty(request.Method))
                    {
                        client.Close();
                        continue;
                    }

                    var (statusCode, statusText, responseBody) = request.Path switch
                    {
                        "/" => (200, "OK", "<h1>This is Home Page</h1>"),
                        "/about" => (200, "OK", "<h1>This is About Page</h1>"),
                        _ => (404, "Not Found", "<h1>Error 404 Not Found</h1>")
                    };

                    Console.WriteLine($"Client connected! : {client.Client.RemoteEndPoint.ToString()}");

                    Console.WriteLine($"streamRead : {streamRead}");

                    Console.WriteLine("Method: " + request.Method);
                    Console.WriteLine("Path: " + request.Path);
                    Console.WriteLine("Version: " + request.Version);

                    SendResponse(stream, statusCode, statusText, responseBody);

                    client.Close();
                } catch(Exception ex)
                {
                    Console.WriteLine($"Error: {ex}");
                }
            }
        }

        private void SendResponse(NetworkStream stream, int statusCode, string statusText, string body)
        {
            string response = $"HTTP/1.1 {statusCode} {statusText}\r\n" +
                              $"Content-Type: text/html\r\n" +
                              $"Content-Length: {Encoding.UTF8.GetByteCount(body)}\r\n" +
                              $"\r\n" +
                              body;

            Console.WriteLine(response);

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
        }

        private string ReadFullRequest(NetworkStream stream)
        {
            byte[] buffer = new byte[4096];
            var allBytes = new List<byte>();

            while(true)
            {
                int byteReads = stream.Read(buffer, 0, buffer.Length);

                if (byteReads == 0) break;

                allBytes.AddRange(buffer[..byteReads]);

                string byteString = Encoding.UTF8.GetString(allBytes.ToArray());

                if (byteString.Contains("\r\n\r\n")) return byteString;

                continue;
            }

            return Encoding.UTF8.GetString(allBytes.ToArray());
        }
    }
}
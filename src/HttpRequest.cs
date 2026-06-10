using System;
using System.Collections.Generic;
using System.Text;

namespace rawhttp.src
{
    public class HttpRequest
    {
        public string Method { get; set; } = "";
        public string Path { get; set; } = "";
        public string Version { get; set; } = "";

        public static HttpRequest Parse(string rawRequest)
        {
            string[] splittedRequest = rawRequest.Split("\r\n");
            string header = splittedRequest[0];
            string[] splittedHeader = header.Split(" ");

            if (splittedHeader.Length < 3)
            {
                return new HttpRequest();
            }

            return new HttpRequest
            {
                Method = splittedHeader[0],
                Path = splittedHeader[1],
                Version = splittedHeader[2]
            };
        }
    }
}


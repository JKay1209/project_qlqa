using System;
using System.Net.Http;

namespace Client.Network.Http
{
    internal static class HttpClientManager
    {
        private static readonly HttpClient _client = CreateClient();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient()
            {
                BaseAddress =
                    new Uri((Environment.GetEnvironmentVariable("QLQA_API_URL") ?? "http://localhost:51280").TrimEnd('/') + "/"),
                Timeout = TimeSpan.FromSeconds(15)
            };

            if (client.BaseAddress.Host.EndsWith(".ngrok-free.dev", StringComparison.OrdinalIgnoreCase))
                client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            return client;
        }

        public static HttpClient Client => _client;
    }
}

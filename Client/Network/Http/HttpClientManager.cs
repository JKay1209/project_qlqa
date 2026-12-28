using System;
using System.Net.Http;

namespace Client.Network.Http
{
    internal static class HttpClientManager
    {
        private const string DefaultApiUrl = "https://reawake-judiciary-thread.ngrok-free.dev/";
        private static readonly HttpClient _client = CreateClient();

        private static HttpClient CreateClient()
        {
            string? configuredUrl = Environment.GetEnvironmentVariable("QLQA_API_URL");
            string baseUrl = string.IsNullOrWhiteSpace(configuredUrl)
                ? DefaultApiUrl
                : configuredUrl.Trim().TrimEnd('/') + "/";

            var client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };

            if (client.BaseAddress.Host.EndsWith(".ngrok-free.dev", StringComparison.OrdinalIgnoreCase))
                client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            return client;
        }

        public static HttpClient Client => _client;
    }
}

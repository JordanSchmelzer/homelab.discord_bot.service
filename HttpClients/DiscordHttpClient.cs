using System.Net.Http.Json;
using System.Text.Json;

using homelab.discord_bot.service.HttpClients.Interfaces;


namespace homelab.discord_bot.service.HttpClients
{
    public sealed class DiscordOptions
    {
        public string ApiVersion { get; set; } = "10";
    }


    public sealed class DiscordHttpClient : IDiscordHttpClient
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };


        public DiscordHttpClient(HttpClient http)
        {
            _http = http;
        }


        private static Uri BuildAbsoluteUri(
            string apiVersion, 
            string path)
        {
            var sanitizedPath = path.TrimStart('/');
            return new Uri($"https://discord.com/api/v{apiVersion}/{sanitizedPath}");
        }


        public async Task<T?> GetJsonAsync<T>(
            string path, 
            string? apiVersion = null, 
            CancellationToken cancellationToken = default)
        {
            HttpResponseMessage resp;
            if (string.IsNullOrWhiteSpace(apiVersion))
            {
                // Use client's BaseAddress (which should already include version)
                resp = await _http.GetAsync(path, cancellationToken);
            }
            else
            {
                var req = new HttpRequestMessage(HttpMethod.Get, BuildAbsoluteUri(apiVersion, path));
                resp = await _http.SendAsync(req, cancellationToken);
            }

            resp.EnsureSuccessStatusCode();
            await using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken);
            return await JsonSerializer.DeserializeAsync<T>(stream, _jsonOptions, cancellationToken);
        }


        public async Task<HttpResponseMessage> PostJsonAsync<T>(
            string path, 
            T payload, 
            string? apiVersion = null, 
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(apiVersion))
            {
                var content = JsonContent.Create(payload, options: _jsonOptions);
                return await _http.PostAsync(path, content, cancellationToken);
            }

            var req = new HttpRequestMessage(HttpMethod.Post, BuildAbsoluteUri(apiVersion, path))
            {
                Content = JsonContent.Create(payload, options: _jsonOptions)
            };
            return await _http.SendAsync(req, cancellationToken);
        }


    }
}
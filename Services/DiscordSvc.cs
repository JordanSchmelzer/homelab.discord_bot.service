using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

using homelab.discord_bot.service.HttpClients;
using homelab.discord_bot.service.HttpClients.Interfaces;


namespace homelab.discord_bot.service.Services
{
    public class DiscordSvc
    {
        private readonly IDiscordHttpClient _discord;
        private readonly ILogger<DiscordSvc> _logger;


        public DiscordSvc(IDiscordHttpClient discord, ILogger<DiscordSvc> logger)
        {
            _discord = discord;
            _logger = logger;
        }


        /// <summary>
        /// Example call that queries the Discord users endpoint for the specified user id.
        /// Returns true when the user data can be retrieved successfully.
        /// You can pass apiVersion to override the configured API version (e.g. "9", "10", "11").
        /// </summary>
        public async Task<bool> WatchMe(string user, string? apiVersion = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(user))
            {
                _logger.LogWarning("WatchMe called with empty user id.");
                return false;
            }

            try
            {
                // Example: GET /users/{user}
                var result = await _discord.GetJsonAsync<object>($"users/{user}", apiVersion, cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("Got user data for {User}: {HasData}", user, result is not null);
                return result is not null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch user {User}", user);
                return false;
            }
        }


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace homelab.discord_bot.service.HttpClients.Interfaces
{
    public interface IDiscordHttpClient
    {
        Task<T?> GetJsonAsync<T>(
            string path, 
            string? apiVersion = null, 
            CancellationToken cancellationToken = default);

        Task<HttpResponseMessage> PostJsonAsync<T>(
            string path, 
            T payload, 
            string? apiVersion = null, 
            CancellationToken cancellationToken = default);

    }
}

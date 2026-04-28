using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homelab.discord_bot.service.Services.Interfaces
{
    public interface IDiscordSvc
    {
        Task<bool> WatchMe(
            string user, 
            string? apiVersion = null, 
            CancellationToken cancellationToken = default);
    }
}

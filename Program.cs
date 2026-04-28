using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

using homelab.discord_bot.service.HttpClients;
using homelab.discord_bot.service.HttpClients.Interfaces;
using homelab.discord_bot.service.Services;


var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        // Read configured API version (fallback to 10)
        var apiVersion = context.Configuration["Discord:ApiVersion"] ?? "10";

        // Typed HttpClient for Discord API. BaseAddress includes confiugred version.
        services.AddHttpClient<IDiscordHttpClient, DiscordHttpClient>(client =>
        {
            client.BaseAddress = new Uri($"https://discord.com/api/v{apiVersion}");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // TODO: Set bot token from somewhere secure
            var token = "";
        });

        // Register Services
        services.AddSingleton<DiscordSvc>();
    })
    .ConfigureLogging((context, logging) =>
    {
        logging.ClearProviders();
        logging.AddConsole();
        logging.AddDebug();
    })
    .Build();

await host.RunAsync();

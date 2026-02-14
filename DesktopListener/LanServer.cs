using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Net;

namespace DesktopListener;

public class LanServer
{
    private readonly Action<int> _onNumberReceived;
    private readonly Action<bool> _onConnectionChanged;

    public LanServer(Action<int> onNumberReceived, Action<bool> onConnectionChanged)
    {
        _onNumberReceived = onNumberReceived;
        _onConnectionChanged = onConnectionChanged;
    }

    public void Start()
    {
        var builder = WebApplication.CreateBuilder();

        // Configure Kestrel to listen on any IP (LAN) with HTTPS
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(IPAddress.Any, 5001, listen =>
            {
                listen.UseHttps(); // Development certificate
            });
        });

        var app = builder.Build();

        app.MapPost("/number", async (HttpContext ctx) =>
        {
            using var reader = new StreamReader(ctx.Request.Body);
            var body = await reader.ReadToEndAsync();

            if (int.TryParse(body, out var number))
            {
                _onNumberReceived(number);
                _onConnectionChanged(true); // mark connected
            }

            return Results.Ok();
        });

        app.RunAsync(); // run in background
    }
}

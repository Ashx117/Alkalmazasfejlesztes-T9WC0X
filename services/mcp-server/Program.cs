using McpServer.Services;
using Microsoft.Extensions.Logging;

var useStdio = args.Contains("--stdio", StringComparer.OrdinalIgnoreCase);

if (useStdio)
{
    var hostBuilder = Host.CreateApplicationBuilder(args);
    hostBuilder.Logging.ClearProviders();
    hostBuilder.Logging.AddConsole(console =>
    {
        console.LogToStandardErrorThreshold = LogLevel.Trace;
    });

    RegisterShared(hostBuilder.Services, hostBuilder.Configuration);

    hostBuilder.Services.AddMcpServer()
        .WithStdioServerTransport()
        .WithToolsFromAssembly();

    await hostBuilder.Build().RunAsync();
    return;
}

var builder = WebApplication.CreateBuilder(args);

RegisterShared(builder.Services, builder.Configuration);

builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithToolsFromAssembly();

var app = builder.Build();

app.MapGet("/health", () => Results.Json(new
{
    status = "ok",
    service = "movie-catalog-mcp",
    mcpHttpPath = "/mcp",
    note = "Use an MCP client (e.g. Cursor stdio or HTTP MCP); browsers only show info pages here."
}));

app.MapGet("/", () => Results.Content(
    """
    <!DOCTYPE html>
    <html lang="hu">
    <head>
      <meta charset="utf-8"/>
      <meta name="viewport" content="width=device-width, initial-scale=1"/>
      <title>Film katalógus — MCP szerver</title>
      <style>
        body { font-family: system-ui, sans-serif; max-width: 42rem; margin: 2rem auto; padding: 0 1rem; line-height: 1.5; color: #0f172a; }
        code { background: #f1f5f9; padding: 0.15rem 0.35rem; border-radius: 4px; }
        a { color: #2563eb; }
      </style>
    </head>
    <body>
      <h1>Film katalógus MCP szerver</h1>
      <p>Ez <strong>nem egy weboldal</strong>, hanem egy <a href="https://modelcontextprotocol.io/">Model Context Protocol</a> végpontot kiszolgáló API.</p>
      <p>A böngészőben nyisd meg a felületet: <a href="http://localhost:4200">http://localhost:4200</a></p>
      <p>MCP HTTP végpont (kliensnek): <code>/mcp</code> — <a href="/mcp/info">Mit jelent ez?</a></p>
      <p>Állapot: <a href="/health">/health</a></p>
    </body>
    </html>
    """,
    "text/html; charset=utf-8"));

// Böngésző: csak /mcp/info (a /mcp az MCP protokollnak van fenntartva).
app.MapGet("/mcp/info", () => Results.Content(
    """
    <!DOCTYPE html>
    <html lang="hu">
    <head>
      <meta charset="utf-8"/>
      <meta name="viewport" content="width=device-width, initial-scale=1"/>
      <title>MCP végpont</title>
      <style>
        body { font-family: system-ui, sans-serif; max-width: 42rem; margin: 2rem auto; padding: 0 1rem; line-height: 1.5; }
        code { background: #f1f5f9; padding: 0.15rem 0.35rem; border-radius: 4px; }
      </style>
    </head>
    <body>
      <h1>/mcp — Model Context Protocol</h1>
      <p>Ez az URL <strong>nem nyitható meg úgy, mint egy webshop</strong>: a böngésző csak ezt az információs oldalt kapta (GET).</p>
      <p>Az MCP kommunikációt egy <strong>MCP-kompatibilis kliens</strong> intézi (pl. Cursor stdio mód, vagy olyan kliens, ami HTTP-n tud MCP sessiont).</p>
      <p>Lokális példa (Cursor): <code>dotnet run --project services/mcp-server -- --stdio</code> és MCP konfig stdio-val — lásd <code>docs/user-guide.md</code>.</p>
      <p><a href="/">← Vissza a kezdőlapra</a></p>
    </body>
    </html>
    """,
    "text/html; charset=utf-8"));

app.MapMcp("/mcp");

app.Run("http://0.0.0.0:8080");

static void RegisterShared(IServiceCollection services, IConfiguration configuration)
{
    var movieBase = configuration["MovieService:BaseUrl"]
        ?? throw new InvalidOperationException("MovieService:BaseUrl is required.");
    var reviewBase = configuration["ReviewService:BaseUrl"]
        ?? throw new InvalidOperationException("ReviewService:BaseUrl is required.");

    services.AddHttpClient("movies", c =>
    {
        c.BaseAddress = new Uri(movieBase.TrimEnd('/') + "/");
    });
    services.AddHttpClient("reviews", c =>
    {
        c.BaseAddress = new Uri(reviewBase.TrimEnd('/') + "/");
    });

    services.AddSingleton<ICatalogApiClient, CatalogApiClient>();
}

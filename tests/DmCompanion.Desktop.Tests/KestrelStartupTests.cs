using DmCompanion.Screens.Platform;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DmCompanion.Desktop.Tests;

// Arranca Kestrel de verdad (puerto libre asignado por el SO) para comprobar lo que TestServer no ejecuta.
public sealed class KestrelStartupTests : IDisposable
{
    private readonly TempVault _data = TempVault.Empty();
    private readonly FakeBrowserLauncher _launcher = new();
    private readonly WebApplicationFactory<Program> _factory;

    public KestrelStartupTests()
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Desktop:SingleInstance", "true");
            // Puerto libre elegido por el sistema: el test no enlaza el 5190 habitual.
            builder.UseSetting("Desktop:Port", "0");
            // Este test arranca el Main real con Kestrel: sin esto abriría una ventana nativa.
            builder.UseSetting("Desktop:NoWindow", "true");
            builder.UseSetting("Desktop:MutexName", @"Local\DmCompanion.Tests." + Guid.NewGuid().ToString("N"));
            builder.UseSetting("Desktop:DataRoot", _data.Root);
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IAppPreferences, InMemoryAppPreferences>();
                services.AddSingleton<IBrowserLauncher>(_launcher);
                // El Main real registra GitHubUpdateCheck: se sustituye para que ningún test salga a la red.
                services.AddSingleton<IUpdateCheck, NoNetworkUpdateCheck>();
            });
        });
        factory.UseKestrel(0);
        _factory = factory;
    }

    public void Dispose()
    {
        _factory.Dispose();
        _data.Dispose();
    }

    // CreateClient() vuelve cuando se ejecuta el ApplicationStarted de la factoría, y el que escribe instance.json lo
    // registra el Main real desde otro hilo: según quién registre antes (se ejecutan en orden inverso), el fichero puede
    // no existir aún. Por eso se espera al fichero en vez de leerlo una vez.
    private async Task<string?> StartAndReadUrlAsync()
    {
        using var client = _factory.CreateClient();
        return await SingleInstance.WaitForUrlAsync(Path.Combine(_data.Root, "Local", "DmCompanion", "instance.json"), TimeProvider.System, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Startup_writes_instance_json_with_a_url()
    {
        (await StartAndReadUrlAsync()).Should().NotBeNull();
    }

    [Fact]
    public async Task Startup_serves_the_app_at_the_url_in_instance_json()
    {
        using var http = new HttpClient();

        var response = await http.GetAsync(await StartAndReadUrlAsync());

        response.IsSuccessStatusCode.Should().BeTrue();
    }

    [Fact]
    public async Task Startup_does_not_open_the_browser()
    {
        await StartAndReadUrlAsync();

        _launcher.Opened.Should().BeEmpty();
    }

    [Fact]
    public async Task The_log_file_has_no_absolute_paths_after_startup()
    {
        await StartAndReadUrlAsync();
        var logs = Path.Combine(_data.Root, "Local", "DmCompanion", "logs");

        var text = Directory.Exists(logs) ? string.Concat(Directory.GetFiles(logs).Select(File.ReadAllText)) : "";

        text.Should().NotContain("Content root path").And.NotContain(_data.Root).And.NotContain(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
    }

    [Fact]
    public async Task Startup_does_not_use_the_default_port_when_another_is_configured()
    {
        new Uri((await StartAndReadUrlAsync())!).Port.Should().NotBe(5190);
    }
}

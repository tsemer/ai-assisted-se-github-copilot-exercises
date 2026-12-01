using Bookstore.Store;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bookstore.Tests;

public sealed class TestKit : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"bookstore-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> factory;
    public HttpClient Client { get; }
    public Database Database { get; }
    public BookStore Books => factory.Services.GetRequiredService<BookStore>();

    public TestKit()
    {
        Database = new Database(path);
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<Database>();
                services.AddSingleton(Database);
            }));
        Client = factory.CreateClient();
    }

    public void Dispose()
    {
        Client.Dispose();
        factory.Dispose();
        File.Delete(path);
    }
}

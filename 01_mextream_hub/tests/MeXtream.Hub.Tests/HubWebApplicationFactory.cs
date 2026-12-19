using MeXtream.Hub.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MeXtream.Hub.Tests;

public sealed class HubWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<HubDbContext>>();
            services.RemoveAll<HubDbContext>();
            services.AddDbContext<HubDbContext>(options =>
                options.UseInMemoryDatabase($"mextream-tests-{Guid.NewGuid():N}"));
        });
    }
}

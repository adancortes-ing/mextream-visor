using MeXtream.Hub.Data;
using MeXtream.Hub.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Mextream");
var isTesting = builder.Environment.IsEnvironment("Testing");
if (string.IsNullOrWhiteSpace(connectionString) && !isTesting)
{
    throw new InvalidOperationException(
        "Falta la cadena de conexion ConnectionStrings__Mextream. Defina el entorno del stack antes de iniciar el Hub.");
}

builder.Services.AddSingleton(TimeProvider.System);
if (!isTesting)
{
    builder.Services.AddDbContext<HubDbContext>(options => options.UseNpgsql(connectionString!));
}
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HubDbContext>();
    if (dbContext.Database.IsNpgsql())
    {
        dbContext.Database.Migrate();
    }
    else
    {
        dbContext.Database.EnsureCreated();
    }
}

app.UseMiddleware<ServerTimeMiddleware>();
app.UseMiddleware<ErrorEnvelopeMiddleware>();
app.MapControllers();

app.Run();

public partial class Program;

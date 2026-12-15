
using IoTPlatform.Infrastructure.DependencyInjection;
using IoTPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers.
builder.Services.AddControllersWithViews();

// Register Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Infrastructure services and repositories.
builder.Services.AddInfrastructure(builder.Configuration);

// Register standardized error responses.
builder.Services.AddProblemDetails();

var app = builder.Build();

// Apply database migrations automatically outside testing.
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<IoTPlatformDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Configure centralized exception handling.
app.UseExceptionHandler();

// Enable Swagger.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");
app.Run();
public partial class Program { }

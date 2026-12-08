
using MySqlConnector;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register application services
builder.Services.AddScoped<DatabaseConnection>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DatabaseInitializer>();

var app = builder.Build();

// Initialize database schema
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await dbInitializer.InitializeAsync();
}

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS redirection only during local development
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

// MySQL Database Connection Test API
app.MapGet("/test-db", async (IConfiguration configuration) =>
{
    try
    {
        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string not found.");

        await using var connection =
            new MySqlConnection(connectionString);

        await connection.OpenAsync();

        return Results.Ok(new
        {
            status = "Success",
            message = "MySQL Database Connected Successfully!"
        });
    }
    catch (Exception)
    {
        return Results.Problem(
            detail: "Database connection failed.",
            statusCode: 500
        );
    }
});

app.Run();

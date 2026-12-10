using Cereal_API.src.database;
using Cereal_API.src.parsers;
using Cereal_API.src.repositories;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services;
using Cereal_API.src.services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<DatabaseConnection>();

builder.Services.AddScoped<CerealParser>();

builder.Services.AddScoped<ICerealRepository, CerealRepository>();
builder.Services.AddScoped<ICerealService, CerealService>();
builder.Services.AddScoped<ICerealImportService, CerealImportService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Test Connection to the database and return a health check response.
app.MapGet("/api/health/database", async (DatabaseConnection database) =>
{
    try
    {
        var isConnected = await database.TestConnectionAsync();

        return Results.Ok(new
        {
            Status = "Connected",
            Database = "CerealDatabase"
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Database connection failed",
            detail: ex.Message,
            statusCode: 503);
    }
});

/* Test parser
var parser = new CerealParser();

var filePath = Path.Combine(builder.Environment.ContentRootPath, "cereal.csv");

var cereals = parser.Parse(filePath);

Console.WriteLine($"Parsed cereals: {cereals.Count}");

foreach (var cereal in cereals.Take(5))
{
    Console.WriteLine(
        $"{cereal.Name} | Calories: {cereal.Calories} | Rating: {cereal.Rating}"
    );
}
*/

app.Run();

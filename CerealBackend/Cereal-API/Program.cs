using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using Cereal_API.src.database;
using Cereal_API.src.parsers;
using Cereal_API.src.repositories;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services;
using Cereal_API.src.services.Interfaces;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// JWT configuration
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

var signingKey = Convert.FromBase64String(jwtKey);

// Add services to the container.
builder.Services.AddSingleton<DatabaseConnection>();

builder.Services.AddScoped<CerealParser>();

builder.Services.AddScoped<ICerealRepository, CerealRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICerealService, CerealService>();
builder.Services.AddScoped<ICerealImportService, CerealImportService>();
builder.Services.AddScoped<ICerealImageService, CerealImageService>();
builder.Services.AddScoped<IUserService, UserService>();

// Configure JWT authentication.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(signingKey),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,

            ClockSkew = TimeSpan.Zero
        };
    });

// Configure Authorization.
builder.Services.AddAuthorization();

builder.Services.AddControllers();

// OpenAPI and Swagger configuration.
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Serves the pictures as static files under wwwroot.
app.UseStaticFiles();

// Authentication must run before Authorization.
app.UseAuthentication();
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

// Makes it possible for WebApplicationFactory to start the API from the testproject
public partial class Program { }
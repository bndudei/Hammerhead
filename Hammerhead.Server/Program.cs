using Hammerhead.Server.Data;
using Hammerhead.Server.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<HammerheadDbContext>(options =>
options.UseSqlite(connectionString));

// Register services
builder.Services.AddScoped<IProjectService, ProjectService>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Hammerhead API";
    config.Version = "v1";
    config.Description = "API for the Hammerhead application.";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("HammerheadClient", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5205",
            "https://localhost:7028")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

app.UseHttpsRedirection();

app.UseCors("HammerheadClient");

app.UseAuthorization();

app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.MapFallbackToFile("/index.html");

app.Run();

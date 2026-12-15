using Hammerhead.Server.Data;
using Hammerhead.Server.Authentication;
using Hammerhead.Server.Helpers.ImageHelper;
using Hammerhead.Server.Middleware;
using Hammerhead.Server.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using NSwag;
using NSwag.Generation.Processors.Security;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<HammerheadDbContext>(options =>
options.UseSqlite(connectionString));

// Register services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddSingleton<ImageInspector>();

builder.Services.AddControllers();
builder.Services.AddAuthentication(DemoHeaderAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DemoHeaderAuthenticationHandler>(
        DemoHeaderAuthenticationHandler.SchemeName,
        _ => { });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PortfolioAdmin", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Admin"));
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Hammerhead API";
    config.Version = "v1";
    config.Description =
        "Demo API. X-Demo-Role: Admin or User selects a demo role; this caller-controlled header is not authentication for a deployed application.";
    config.AddSecurity("DemoHeader", new OpenApiSecurityScheme
    {
        Type = OpenApiSecuritySchemeType.ApiKey,
        Name = DemoHeaderAuthenticationHandler.RoleHeaderName,
        In = OpenApiSecurityApiKeyLocation.Header,
        Description = "Demo-only role switch. Use Admin or User. This header is caller-controlled and is not production authentication."
    });
    config.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("DemoHeader"));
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

app.UseExceptionHandler();
app.UseAuthentication();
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

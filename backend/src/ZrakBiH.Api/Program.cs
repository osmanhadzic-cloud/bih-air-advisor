using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ZrakBiH.Api.Data;
using ZrakBiH.Api.Health;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    // Finds .env in a parent folder. Variables that are already set take priority.
    Env.NoClobber().TraversePath().Load();
    builder.Configuration.AddEnvironmentVariables();
}

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "ConnectionStrings__Default is not set. Copy .env.example to .env and fill it in.");

// The default of 15 seconds would make /health answer too late when the database hangs.
var database = new NpgsqlConnectionStringBuilder(connectionString) { Timeout = 3 };

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(database.ConnectionString));

var app = builder.Build();

app.MapHealth();

app.Run();

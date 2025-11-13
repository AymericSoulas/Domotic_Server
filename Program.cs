// We setup the correct Namespace
using Domotic_Server.Endpoints;
using Npgsql;

// We create the builder for the API
var builder = WebApplication.CreateBuilder(args);

// We setup the connection to the database
var connectionString = builder.Configuration.GetConnectionString("DatabaseConnectionString");
builder.Services.AddScoped<NpgsqlConnection>(_ => new NpgsqlConnection(connectionString));

// We build the app
var app = builder.Build();

// We map the endpoints
app.MapGet("/", () => "Bienvenue sur cette super API de Domotique !");
app.MapDevicesEndpoints();

// We run the app
app.Run();

using Domotic_Server.Dtos;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Domotic_Server.Endpoints;

// Une classe gérant les endpoints pour les données
public static class DevicesEndpoints
{
    public static RouteGroupBuilder MapDevicesEndpoints(this WebApplication app)
    {
        //Définition du groupe de routes pour les appareils
        var group = app.MapGroup("/devices");

        //Message lors de l'accès à la route "racine" des appareils
        //group.MapGet("/help", () => "Hello and Welcome to this fantastic API for Domotics." +
        //                            "You'll find here some help to get what you're searchig for. AS of now you're in the devices section where you can find all of the devices that are running within the domotic network." +
        //                            "If you simply put an ID behind it'll get you");
        
        group.MapGet("/help", () => "Hello and Welcome to this fantastic API for Domotics.");
        
        group.MapGet("/", async ([FromServices] NpgsqlConnection connection) =>
        {
            // Openning connexion with database to avoid error InvalidOperationException: Connection is not open 
            await connection.OpenAsync();
            
            // We build the request
            // Do not forget to quote the identifiers, especially if they are capitalized
            // It depends on the Server you are running but PGSQL is case-sensitive and demands quotes for capitalized identifiers
            var query = "SELECT * FROM \"Device\"" +
                        "LIMIT 100;";
            var command = new NpgsqlCommand(query, connection);
            
            // We get the results
            var result = new List<object>();
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var item = new
                    {
                        id = reader.GetValue(0),
                        pieceid = reader.GetValue(1),
                        name = reader.GetValue(2),
                        description = reader.GetValue(3)
                    };
                    result.Add(item);
                }
            }
            //We test a few things to verify the data is correct
            if (result.Count == 0)
            {
                return Results.NotFound("No devices found in the database.");
            }
            
            //And then we send all the data back to the user
            return Results.Ok(result);
        }).WithName("GetAllDevices");
        
        // This route isn't really usefull right now but maybe it'll be in the future
        group.MapGet("/ID/{id}", async (int id, [FromServices] NpgsqlConnection connection) =>
        {
            // Openning connexion with database to avoid error InvalidOperationException: Connection is not open 
            await connection.OpenAsync();

            // We build the request
            // Do not forget to quote the identifiers, especially if they are capitalized
            // It depends on the Server you are running but PGSQL is case-sensitive and demands quotes for capitalized identifiers
            var query = "SELECT * FROM \"Device\"\n" +
                        "WHERE \"ID\" = " + id + ";";
            Console.Out.Write("Query: " + query);
            
            var command = new NpgsqlCommand(query, connection);
            //command.Parameters.AddWithValue("id", id);
            // We get the results
            var result = new List<object>();
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var item = new
                    {
                        id = reader.GetValue(0),
                        pieceid = reader.GetValue(1),
                        name = reader.GetValue(2),
                        description = reader.GetValue(3)
                    };
                    result.Add(item);
                }
            }

            //We test a few things to verify the data is correct
            if (result.Count == 0)
            {
                return Results.NotFound("No devices found in the database.");
            }

            //And then we send all the data back to the user
            return Results.Ok(result);
        }).WithName("GetDevice");

        group.MapDelete("/ID/{id}", async (int id, [FromServices] NpgsqlConnection connection) =>
        {
            // Openning connexion with database to avoid error InvalidOperationException: Connection is not open 
            await connection.OpenAsync();

            // We build the request
            // Do not forget to quote the identifiers, especially if they are capitalized
            // It depends on the Server you are running but PGSQL is case-sensitive and demands quotes for capitalized identifiers
            var query = "DELETE FROM \"Device\"" +
                        "WHERE \"ID\" = " + id + ";";
            var command = new NpgsqlCommand(query, connection);

            // We get the results
            var result = new List<object>();
            await command.ExecuteNonQueryAsync();

            //And then we notify the user of the deletion
            return Results.NoContent();
        }).WithName("DeleteDevice");

        group.MapPost("/", async ([FromServices] NpgsqlConnection connection, [FromBody] CreateDeviceDto createDevice) =>
        {
            const char quote = '\u0027';
            int id = -1;
            await connection.OpenAsync();
            // We build the request
            // Do not forget to quote the identifiers, especially if they are capitalized
            // It depends on the Server you are running but PGSQL is case-sensitive and demands quotes for capitalized identifiers
            var query = "INSERT INTO \"Device\" (\"PieceID\", \"Name\", \"Description\")\n" +
                        "VALUES (" + quote + createDevice.PieceId + quote + ", " + quote + createDevice.Name + quote + ", " + quote + createDevice.Description + quote + ");";
            var command = new NpgsqlCommand(query, connection);
            await command.ExecuteScalarAsync();
            query = "SELECT MAX(\"ID\") FROM \"Device\";";
            command = new NpgsqlCommand(query, connection);
            
            //We get the results
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    id = reader.GetInt32(0);
                }
            }
            
            if (id == -1)
            {
                return Results.Problem("Device creation failed.");
            }
            
            return Results.CreatedAtRoute("GetDevice", new {Id = id}, createDevice);
        }).WithName("CreateDevice");

        //We return the group
        return group;
    }
}


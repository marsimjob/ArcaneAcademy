using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var connectionString = "Server=localhost/SQLEXPRESS;Database=ArcaneAcademy;Trusted_Connection=True;TrustServerCertificate=True;";

// GET all mages
app.MapGet("/mages", async () =>
{
    var mages = new List<Mage>();
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand("SELECT Mage_Id, Name, House, Mana_Level FROM Mages", connection);
    using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        mages.Add(new Mage
        {
            Mage_Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            House = reader.GetString(2),
            Mana_Level = reader.GetInt32(3)
        });
    }

    return Results.Ok(mages);
});

// GET mage by id
app.MapGet("/mages/{id}", async (int id) =>
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand("SELECT Mage_Id, Name, House, Mana_Level FROM Mages WHERE Mage_Id = @Id", connection);
    command.Parameters.AddWithValue("@Id", id);
    using var reader = await command.ExecuteReaderAsync();

    if (await reader.ReadAsync())
    {
        var mage = new Mage
        {
            Mage_Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            House = reader.GetString(2),
            Mana_Level = reader.GetInt32(3)
        };
        return Results.Ok(mage);
    }

    return Results.NotFound();
});

// POST create mage
app.MapPost("/mages", async (Mage mage) =>
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand(
        "INSERT INTO Mages (Name, House, Mana_Level) VALUES (@Name, @House, @ManaLevel); SELECT SCOPE_IDENTITY();",
        connection);
    command.Parameters.AddWithValue("@Name", mage.Name);
    command.Parameters.AddWithValue("@House", mage.House);
    command.Parameters.AddWithValue("@ManaLevel", mage.Mana_Level);

    var newId = Convert.ToInt32(await command.ExecuteScalarAsync());
    mage.Mage_Id = newId;

    return Results.Created($"/mages/{newId}", mage);
});

// PUT update mage
app.MapPut("/mages/{id}", async (int id, Mage mage) =>
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand(
        "UPDATE Mages SET Name = @Name, House = @House, Mana_Level = @ManaLevel WHERE Mage_Id = @Id",
        connection);
    command.Parameters.AddWithValue("@Id", id);
    command.Parameters.AddWithValue("@Name", mage.Name);
    command.Parameters.AddWithValue("@House", mage.House);
    command.Parameters.AddWithValue("@ManaLevel", mage.Mana_Level);

    var rows = await command.ExecuteNonQueryAsync();
    return rows > 0 ? Results.NoContent() : Results.NotFound();
});

// DELETE mage
app.MapDelete("/mages/{id}", async (int id) =>
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    using var command = new SqlCommand("DELETE FROM Mages WHERE Mage_Id = @Id", connection);
    command.Parameters.AddWithValue("@Id", id);

    var rows = await command.ExecuteNonQueryAsync();
    return rows > 0 ? Results.NoContent() : Results.NotFound();
});

app.Run();

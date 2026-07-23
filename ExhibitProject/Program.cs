using ExhibitProject;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TicTacToeGameStore>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/games", (TicTacToeGameStore store) =>
{
    var game = store.CreateGame();
    return Results.Created($"/games/{game.Id}", game);
});

app.MapGet("/games/available", (TicTacToeGameStore store) =>
{
    var joinResult = store.GetOrCreateWaitingGame();
    return Results.Ok(joinResult);
});

app.MapGet("/games", (TicTacToeGameStore store) => store.GetAllGames());

app.MapGet("/games/{id:guid}", (Guid id, TicTacToeGameStore store) =>
{
    var game = store.GetGame(id);
    return game is null ? Results.NotFound() : Results.Ok(game);
});

app.MapPost("/games/{id:guid}/moves", (Guid id, MoveRequest request, TicTacToeGameStore store) =>
{
    if (!store.TryMakeMove(id, request.Position, request.Player, out var game, out var error))
    {
        return Results.BadRequest(error);
    }

    return Results.Ok(game);
});

app.Run();

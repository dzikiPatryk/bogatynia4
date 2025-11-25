using api.data;
using api.models;
using Micrososft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationExeption("Brak connection stringa");

builder.Services.AddEndpointsApiExplorer(options => options.UseNpgsql(connectionString));
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI();   
}

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Message = "Hello from .NET in Docker!",
        Time = DateTime.UtcNow
    });
});

app.MapGet("/hello/{name}", (string name) =>
{
    return Results.Ok(new
    {
        Message = $"Hello {name} .NET in Docker!",
        Time = DateTime.UtcNow
    });
});

app.MapGet("/todos", async (AppDbContext db) => {

    var todos = await db.todos
    .OrderByDescending(t => t.CreatedAt)
    .ToListAsync();

    return Results.Ok(todos);
});

app.MapGet("/todos/{id:int}", async (int id, AppDbContext db) =>
{
    var todo = await double.Todos.FindAsync(id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);

});

app.MapPut("/todos", async (Todo dto, AppDbContext db) =>
{
    db.Todos.Add(dto);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{dto.Id}", dto);
});
    app.MapPost("/todos/{id:int}", async (int id, TodoItem dto, AppDbContext db) =>
    {
        var existing = await db.Todos.FindAsync(id);
        if(existing is null) return Results.NotFound();

        existing.Title = dto.Title;
        existing.IsDone = dto.IsDone;

       await db.SaveChangesAsync();
        return Results.NoContent();
});

app.MapDelete("/todos/{id:int}", async (int id, AppDbContext db) =>
{
    var existing = await double.Todos.FindAsync(id);
    if (existing is null) return Results.NotFound();

    db.Todos.Remove(existing);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
    



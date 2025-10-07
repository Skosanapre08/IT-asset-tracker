using Microsoft.EntityFrameworkCore;
using ITAssetTracker.Data;
using ITAssetTracker.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=itassets.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Assets.Any())
    {
        db.Assets.AddRange(new[] {
            new Asset { Name = "Dell Latitude 5420", Category = "Laptop", SerialNumber = "DL5420-001", AssignedTo = "Alice", PurchaseDate = DateTime.Parse("2023-05-10"), Status = "In Use" },
            new Asset { Name = "HP ProDesk 600", Category = "Desktop", SerialNumber = "HP600-021", AssignedTo = "Bob", PurchaseDate = DateTime.Parse("2022-11-02"), Status = "In Use" },
            new Asset { Name = "Dell 24 Monitor", Category = "Monitor", SerialNumber = "MON24-111", AssignedTo = "", PurchaseDate = DateTime.Parse("2024-01-15"), Status = "In Stock" }
        });
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/assets", async (AppDbContext db) => await db.Assets.ToListAsync());
app.MapPost("/api/assets", async (Asset asset, AppDbContext db) =>
{
    db.Assets.Add(asset);
    await db.SaveChangesAsync();
    return Results.Created($"/api/assets/{asset.Id}", asset);
});
app.MapPut("/api/assets/{id}", async (int id, Asset input, AppDbContext db) =>
{
    var asset = await db.Assets.FindAsync(id);
    if (asset == null) return Results.NotFound();
    asset.Name = input.Name;
    asset.Category = input.Category;
    asset.SerialNumber = input.SerialNumber;
    asset.AssignedTo = input.AssignedTo;
    asset.PurchaseDate = input.PurchaseDate;
    asset.Status = input.Status;
    asset.Notes = input.Notes;
    await db.SaveChangesAsync();
    return Results.NoContent();
});
app.MapDelete("/api/assets/{id}", async (int id, AppDbContext db) =>
{
    var asset = await db.Assets.FindAsync(id);
    if (asset == null) return Results.NotFound();
    db.Assets.Remove(asset);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

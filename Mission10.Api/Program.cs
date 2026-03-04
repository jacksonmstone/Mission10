using Microsoft.EntityFrameworkCore;
using Mission10.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingLeagueConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/bowlers", async (BowlingLeagueContext db) =>
    await db.Bowlers
        .AsNoTracking()
        .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
        .OrderBy(b => b.BowlerLastName)
        .ThenBy(b => b.BowlerFirstName)
        .Select(b => new
        {
            id = b.BowlerId,
            firstName = b.BowlerFirstName,
            middleInitial = b.BowlerMiddleInit,
            lastName = b.BowlerLastName,
            teamName = b.Team!.TeamName,
            address = b.BowlerAddress,
            city = b.BowlerCity,
            state = b.BowlerState,
            zip = b.BowlerZip,
            phoneNumber = b.BowlerPhoneNumber
        })
        .ToListAsync());

app.MapFallbackToFile("index.html");

app.Run();

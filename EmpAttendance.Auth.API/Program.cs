using EmpAttendance.Auth.Domain;
using EmpAttendance.Auth.Infrastructure;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthInfrastructure(builder.Configuration);
builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();

// одноразовый сид админа (можно убрать после запуска)
app.MapGet("/seed-admin", async (AuthDbContext db, Microsoft.AspNetCore.Identity.UserManager<AppUser> um) =>
{
    if (await um.FindByNameAsync("admin") is null)
    {
        var u = new AppUser { UserName = "admin", DisplayName = "Administrator" };
        await um.CreateAsync(u, "Admin@123");
    }
    return Results.Ok("ok");
});

app.Run();

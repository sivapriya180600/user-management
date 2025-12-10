using Microsoft.EntityFrameworkCore;
using UserDirectoryAPI.Data;
using UserDirectoryAPI.Repositories;
using UserDirectoryAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => "UserDirectoryAPI running!");

app.Run();

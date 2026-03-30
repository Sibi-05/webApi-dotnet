using Microsoft.EntityFrameworkCore;
using WebApplication1.Controller;
using WebApplication1.Models;
var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Connection string with key 'Default' is Null");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapPersons();
app.Run();

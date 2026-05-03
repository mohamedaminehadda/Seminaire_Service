using Microsoft.EntityFrameworkCore;
using SeminaireService.DbContexts;

var builder = WebApplication.CreateBuilder(args);

string connectionString = "Server=(localdb)\\mssqllocaldb;Database=SeminaireDb;Trusted_Connection=True;";

builder.Services.AddDbContext<SeminaireContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Seminaire API v1");
    });
}

app.MapControllers();
app.Run();
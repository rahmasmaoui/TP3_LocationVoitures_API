using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using LocationVoitures.Api.Data;
using LocationVoitures.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configuration des contrôleurs et du JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

// Configuration de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration de la base de données
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Injection des repositories
builder.Services.AddScoped<ICategoryVoitureRepository,
    CategoryVoitureRepository>();

builder.Services.AddScoped<IVoitureRepository,
    VoitureRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
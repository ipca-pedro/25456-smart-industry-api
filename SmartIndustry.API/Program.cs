using Microsoft.EntityFrameworkCore;
using SmartIndustry.API.Models;

var builder = WebApplication.CreateBuilder(args);


// Define a string de conexão ao teu Docker PostgreSQL
var connectionString = "Host=localhost;Port=5432;Database=iotdb;Username=admin;Password=changeme";

// Regista o Contexto da BD para a API o poder usar
builder.Services.AddDbContext<SmartIndustryContext>(options =>
    options.UseNpgsql(connectionString));


// Add services to the container.
builder.Services.AddControllers();

// Configuração do Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
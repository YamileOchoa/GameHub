using GameHub.Datos;
using GameHub.Datos.Repositorios;
using GameHub.Negocio.Mapeos;
using GameHub.Negocio.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controladores y OpenAPI ----------
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ---------- Base de datos (la cadena de conexión NO está en el repositorio) ----------
var cadenaConexion = builder.Configuration.GetConnectionString("GameHubDb");
if (string.IsNullOrWhiteSpace(cadenaConexion) || cadenaConexion.Contains("TU_SERVIDOR"))
{
    throw new InvalidOperationException(
        "Falta configurar ConnectionStrings:GameHubDb. Usa 'dotnet user-secrets' (ver README.md).");
}

builder.Services.AddDbContext<GameHubContext>(opciones => opciones.UseSqlServer(cadenaConexion));

// ---------- Inyección de dependencias: repositorios -> servicios ----------
builder.Services.AddScoped<IEstudioRepository, EstudioRepository>();
builder.Services.AddScoped<IVideojuegoRepository, VideojuegoRepository>();

builder.Services.AddScoped<IEstudioService, EstudioService>();
builder.Services.AddScoped<IVideojuegoService, VideojuegoService>();

// ---------- AutoMapper: un único MappingProfile en la capa de Negocio ----------
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI (solo DTOs) + interfaz Swagger UI en /swagger
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "GameHub API v1");
        opciones.DocumentTitle = "GameHub API - Swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

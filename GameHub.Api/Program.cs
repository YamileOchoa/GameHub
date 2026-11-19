using System.Text;
using GameHub.Api.Configuracion;
using GameHub.Datos;
using GameHub.Datos.Repositorios;
using GameHub.Negocio.Configuracion;
using GameHub.Negocio.Mapeos;
using GameHub.Negocio.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controladores y OpenAPI (con soporte Bearer) ----------
builder.Services.AddControllers();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerTransformer>());

// ---------- Base de datos (la cadena de conexión NO está en el repositorio) ----------
var cadenaConexion = builder.Configuration.GetConnectionString("GameHubDb");
if (string.IsNullOrWhiteSpace(cadenaConexion) || cadenaConexion.Contains("TU_SERVIDOR"))
{
    throw new InvalidOperationException(
        "Falta configurar ConnectionStrings:GameHubDb. Usa 'dotnet user-secrets' (ver README.md).");
}

builder.Services.AddDbContext<GameHubContext>(opciones => opciones.UseSqlServer(cadenaConexion));

// ---------- Configuración JWT ----------
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOpciones>()
    ?? throw new InvalidOperationException("Falta la sección Jwt en appsettings.json.");
if (jwt.Clave.Length < 32)
    throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres.");

builder.Services.AddSingleton(jwt);

// ---------- Inyección de dependencias: repositorios -> servicios ----------
builder.Services.AddScoped<IEstudioRepository, EstudioRepository>();
builder.Services.AddScoped<IVideojuegoRepository, VideojuegoRepository>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

builder.Services.AddScoped<IEstudioService, EstudioService>();
builder.Services.AddScoped<IVideojuegoService, VideojuegoService>();
builder.Services.AddScoped<IAuthServicio, AuthServicio>();

// ---------- Autenticación y Autorización JWT ----------
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Emisor,
            ValidAudience = jwt.Audiencia,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)),
            RoleClaimType = "role",
            NameClaimType = "sub",
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ---------- AutoMapper: un único MappingProfile en la capa de Negocio ----------
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "GameHub API v1");
        opciones.DocumentTitle = "GameHub API - Swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthentication(); 
app.UseAuthorization();  

app.MapControllers();

app.Run();
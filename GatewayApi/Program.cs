using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Tabla de rutas: en local ocelot.json; en la nube ocelot.Production.json.
var archivoOcelot = builder.Environment.IsProduction() ? "ocelot.Production.json" : "ocelot.json";
builder.Configuration.AddJsonFile(archivoOcelot, optional: false, reloadOnChange: true);
// Las variables de entorno van después para poder sobrescribir valores (secretos y demo del 502).
builder.Configuration.AddEnvironmentVariables();

// 2. Validación del JWT: misma clave, emisor y audiencia que la API de la S14.
var jwt = builder.Configuration.GetSection("Jwt");
string Obligatorio(string nombre)
{
    var valor = jwt[nombre];
    if (string.IsNullOrWhiteSpace(valor) || valor.StartsWith("COPIAR_"))
        throw new InvalidOperationException($"Falta configurar Jwt:{nombre}.");
    return valor;
}
var clave = Obligatorio("Clave");
if (Encoding.UTF8.GetByteCount(clave) < 32)
    throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres.");
var emisor = Obligatorio("Emisor");
var audiencia = Obligatorio("Audiencia");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = emisor,
            ValidateAudience = true,
            ValidAudience = audiencia,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave))
        };
    });

// 3. Ocelot
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

await app.UseOcelot();

app.Run();

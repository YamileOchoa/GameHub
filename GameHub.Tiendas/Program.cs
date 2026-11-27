using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using GameHub.Tiendas.Datos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<TiendaRepositorio>();

// Misma clave, emisor y audiencia que la API de la S14.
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
    .AddJwtBearer(opciones =>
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

// Política por defecto: TODOS los endpoints exigen un usuario autenticado.
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

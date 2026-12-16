using System.Text.Json.Serialization;
using CalculoMental.Application;
using CalculoMental.Infrastructure;

const string PoliticaCorsPwa = "pwa";

var builder = WebApplication.CreateBuilder(args);

// ── 1. Capas de Clean Architecture. Este proyecto solo compone: no contiene reglas de negocio. ──
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// ── 2. Minimal APIs: contrato HTTP, validación y errores uniformes. ──
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(opciones =>
    opciones.SerializerOptions.Converters.Add(new JsonStringEnumConverter())); // "AmigosDel10" en vez de 0
builder.Services.AddHealthChecks();

// ── 3. CORS: la PWA se sirve desde otro origen (Cloudflare Pages / Vite en local). ──
var origenesPwa = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
builder.Services.AddCors(opciones => opciones.AddPolicy(PoliticaCorsPwa, politica => politica
    .WithOrigins(origenesPwa)
    .AllowAnyHeader()
    .AllowAnyMethod()));

// ── 4. Gateway YARP: rutas y servicios internos se leen de la sección "ReverseProxy". ──
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors(PoliticaCorsPwa);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // /openapi/v1.json
}

// Sonda de Azure Container Apps y "ping de calentamiento" que lanzará la PWA al abrirse,
// para que el contenedor ya esté despierto cuando el niño elija un reto.
app.MapHealthChecks("/health");

// Los endpoints propios (/api/perfiles, /api/sesiones) se añaden en la Fase 2.4.

// Lo que no atiende este host lo reenvía YARP: /api/motor/** → servicio interno Motor.
app.MapReverseProxy();

app.Run();

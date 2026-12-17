using System.Reflection;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Servicios de ASP.NET Core (API basada en controladores y explorador de endpoints)
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ---------------------------------------------------------------------------
// 2. Swagger / OpenAPI
// ---------------------------------------------------------------------------
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5 API",
        Version = "v1",
        Description = "API REST basada en controladores para la gestión de canciones (CRUD sobre la tabla TBL_SONG de SQL Server)."
    });

    // Incluye los comentarios XML del proyecto para documentar los endpoints en Swagger UI.
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlFilePath))
    {
        options.IncludeXmlComments(xmlFilePath);
    }
});

// ---------------------------------------------------------------------------
// 3. Entity Framework Core con SQL Server (cadena de conexión DefaultConnection)
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "La cadena de conexión 'DefaultConnection' no está configurada en appsettings.json.");

builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString));

// ---------------------------------------------------------------------------
// 4. Inyección de dependencias del servicio de negocio
//    Scoped: una instancia por cada solicitud HTTP (comparte el DbContext de la solicitud).
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ISongService, SongService>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// 5. Pipeline HTTP
// ---------------------------------------------------------------------------
// Swagger UI disponible en: /swagger (http://localhost:5054/swagger)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "MicroserviceSongControllerV5 API - Swagger UI";
});

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapea los controladores y sus atributos de ruta (api/Song).
app.MapControllers();

app.Run();

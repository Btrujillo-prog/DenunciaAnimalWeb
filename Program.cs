using DenunciaAnimalWeb.Components;
using DenunciaAnimalWeb.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios de Blazor Interactive Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registrar la base de datos SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=denuncias_animales.db"));

var app = builder.Build();

// Crear la base de datos y las tablas automáticamente si no existen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Garantizar que la carpeta de evidencias exista al iniciar
var rutaEvidencias = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "evidencias_animales");
Directory.CreateDirectory(rutaEvidencias);

app.Run();


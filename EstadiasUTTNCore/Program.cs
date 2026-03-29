using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.Models.EstadiasUTTN;
using Microsoft.EntityFrameworkCore;
using EstadiasUTTNCore.Models.Estadias;
using EstadiasUTTNCore.Functionalities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Cadenas de Conexión y Contextos Entity Framework
var connectionString = builder.Configuration.GetConnectionString("estadias_model_db");
builder.Services.AddDbContext<estadias_model_db>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<estadias_usuarios_db>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("estadias_usuarios_db")));

// 2. REGISTRO CRUCIAL: DBConnection (ADO.NET)
// Esto es lo que permite que tus controladores reciban 'db' en el constructor
builder.Services.AddScoped<DBConnection>();

// 3. MongoDB Connection
builder.Services.AddSingleton<MongoDBConnection>();

// 4. Servicios de MVC y Acceso al Contexto HTTP (necesario para Sesiones en clases)
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 5. Configuración de la Sesión (Aumentamos a 60 min para que no se les cierre a los alumnos)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configuración de Autenticación (Añadir esto)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Ruta de tu login
        options.LogoutPath = "/Login/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);

        // CRUCIAL para localhost: Si el dominio en appsettings es localhost, 
        // no le asignes un dominio a la cookie para que no choque.
        var cookieDomain = builder.Configuration["LinkConfig:CookieDomain"];
        if (cookieDomain != "localhost")
        {
            options.Cookie.Domain = cookieDomain;
        }
    });

var app = builder.Build();

// Inicialización de utilidades personalizadas
EstadiasUTTNCore.Functionalities.LinkGenerator.Initialize(app.Configuration);

// 6. Configuración de Entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// 7. ARCHIVOS ESTÁTICOS (Importante: debe ir antes de Routing)
app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // Ya lo tienes



app.UseAuthentication(); // <-- AGREGAR ESTA LÍNEA AQUÍ (Importante el orden)
app.UseAuthorization();
// 9. CONFIGURACIÓN DE ROTATIVA (Generación de PDFs)
// Asegúrate de que la carpeta 'Rotativa' esté en wwwroot
RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");

// 10. Rutas de Controladores
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
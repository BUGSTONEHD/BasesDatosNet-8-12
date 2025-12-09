using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BasesDatosNet.Data;
using BasesDatosNet.Models;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Configuración de conexión a MySQL
var conString = builder.Configuration.GetConnectionString("conexion")
                ?? throw new InvalidOperationException("Cadena de conexión no encontrada");

// 2️⃣ DbContext de Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(conString, ServerVersion.AutoDetect(conString)));

builder.Services.AddDbContext<LfContext>(options =>
    options.UseMySql(conString, ServerVersion.AutoDetect(conString)));


// 3️⃣ Identity con roles
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    // Reglas de contraseña relajadas para desarrollo
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// 4️⃣ Servicios MVC
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// 5️⃣ Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // Debe ir antes de UseAuthorization
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// 6️⃣ Crear roles por defecto si no existen
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Trabajador", "Cliente", "Supervisor", "Director" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

app.Run();
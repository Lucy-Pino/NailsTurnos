using Microsoft.EntityFrameworkCore;
using NailsTurnos.BD.Datos;
using NailsTurnos.Server.Client.Pages;
using NailsTurnos.Server.Components;

var builder = WebApplication.CreateBuilder(args);

#region Cargar Servicios

var connectionString = builder.Configuration.GetConnectionString("AppConn") ??
        throw new InvalidOperationException("No se encuentra la conección a la base de datos.");

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);



builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
#endregion

#region Servicios 

builder.Services.AddControllersWithViews(); // Agregar servicios para controladores y vistas
builder.Services.AddRazorPages(); // Agregar servicios para páginas Razor
builder.Services.AddSwaggerGen(); // Esto es para documentar y probar la API
#endregion

var app = builder.Build();

#region Configuracion de servicios

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
#endregion

#region Middlewares
app.MapControllers(); // Mapear los controladores a las rutas correspondientes

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(NailsTurnos.Server.Client._Imports).Assembly);
#endregion

app.Run();

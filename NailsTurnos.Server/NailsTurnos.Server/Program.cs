using Microsoft.EntityFrameworkCore;
using NailsTurnos.BD.Datos;
using NailsTurnos.Server.Client.Pages;
using NailsTurnos.Server.Components;

var builder = WebApplication.CreateBuilder(args);

#region Cargar Servicios

var connectionString = builder.Configuration.GetConnectionString("AppConn") ??
        throw new InvalidOperationException(
            "No se encuentra la conección a la base de datos.");
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
#endregion

var app = builder.Build();

#region Configuracion de servicios
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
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

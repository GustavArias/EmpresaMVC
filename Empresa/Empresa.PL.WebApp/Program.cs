var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();//para usar css y javascripts
app.UseRouting();//para que puedas usar las urls de todas tus vistas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Empresa}/{action=Index}/{id?}");


//esta línea aparece por defecto al crear proyecto net core vacio
//app.MapGet("/", () => "Hello World!");
//esta línea aparece por defecto al crear proyecto

app.Run();

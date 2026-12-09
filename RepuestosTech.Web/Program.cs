using System.Globalization;
using RepuestosTech.Contracts;
using RepuestosTech.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

//Soles y fechas en formato de Peru, asi el punto decimal funciona igual en cualquier PC
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-PE");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-PE");

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    //Si el API no responde se muestra un aviso en vez de la pantalla de error
    options.Filters.Add<ErrorApiFilter>();
});

builder.Services.AddHttpClient("ApiRepuestos", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["UrlApi"]!);
});

//El inventario se consume desde el servicio gRPC, no desde el API
builder.Services.AddGrpcClient<Inventario.InventarioClient>(o =>
{
    o.Address = new Uri(builder.Configuration["UrlGrpc"]!);
});

//La sesion guarda el usuario logueado y el carrito
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
Vista.Raiz = app.Environment.WebRootPath;

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

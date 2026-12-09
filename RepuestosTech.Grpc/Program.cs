using RepuestosTech.Grpc.Data;
using RepuestosTech.Grpc.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddScoped<InventarioRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<InventarioService>();
app.MapGet("/", () => "Servicio gRPC de inventario de RepuestosTech, se consume desde RepuestosTech.Web.");

app.Run();

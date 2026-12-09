using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        //Los errores de validacion tambien salen como { mensaje } con el primer error
        options.InvalidModelStateResponseFactory = context =>
        {
            var primero = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Los datos enviados no son validos." : e.ErrorMessage)
                .FirstOrDefault() ?? "Los datos enviados no son validos.";

            return new BadRequestObjectResult(new { mensaje = primero });
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<MarcaRepository>();
builder.Services.AddScoped<ModeloEquipoRepository>();
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<PedidoRepository>();
builder.Services.AddScoped<GarantiaRepository>();
builder.Services.AddScoped<ReporteRepository>();

var app = builder.Build();

//Las reglas del negocio estan en los SP y se lanzan con THROW 50001,
//aca se devuelven como 400 con el mensaje para que la Web lo muestre
app.UseExceptionHandler(error => error.Run(async context =>
{
    var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;

    if (ex is SqlException sql && sql.Number == 50001)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { mensaje = sql.Message });
        return;
    }

    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new { mensaje = "Ocurrio un error en el servidor, intente nuevamente." });
}));

app.UseSwagger();

app.UseSwaggerUI(option =>
{
    option.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "RepuestosTech API V1"
        );
});

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

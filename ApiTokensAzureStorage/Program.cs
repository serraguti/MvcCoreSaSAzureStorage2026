using ApiTokensAzureStorage.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<ServiceSaSToken>();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();

//ENDPOINT VACIO
//app.MapGet("/vacio", () =>
//{
//    return "Metodo sin nada";
//});

////ENDPOINT CON PARAMS
//app.MapGet("/parametros/{dato}", (string dato) =>
//{
//    return "Haciendo cosas..";
//});

////ENDPOINT CON SERVICIO
//app.MapGet("/servicio/{dato}", (string dato
//    , ObjetoInyectado service) =>
//{
//    //UTILIZAMOS EL OBJETO INYECTADO
//    return "Haciendo cosas..";
//});

//NECESITAMOS MAPEAR NUESTRO METODO token DENTRO DE 
//UN ENDPOINT
app.MapGet("/token/{curso}", (string curso,
    ServiceSaSToken service) =>
{
    string token = service.GenerateToken(curso);
    return new { token = token };
});

app.Run();

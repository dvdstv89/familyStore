using API.Middleware;
using Datos;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Negocio.Config;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// 🔧 DATABASE + REPOSITORIOS (PostgreSQL)
// ---------------------------
builder.Services.AddDataInfractructure(builder.Configuration);

// ---------------------------
// 🧠 DEPENDENCIAS (DI) - Incluye validaciones y AutoMapper
// ---------------------------
builder.Services.AddServices();

// 🔥 CONFIGURACIÓN GLOBAL DEL SISTEMA
builder.Services.Configure<SistemaSettings>(
    builder.Configuration.GetSection("Sistema"));
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<IOptions<SistemaSettings>>().Value);

// ---------------------------
// 🌐 API
// ---------------------------
builder.Services.AddControllers();

// 👇 NUEVA FORMA DE CONFIGURAR FLUENTVALIDATION
builder.Services.AddFluentValidationAutoValidation(); // Habilita validación automática
builder.Services.AddFluentValidationClientsideAdapters(); // Opcional: para validación en cliente
// ---------------------------
// 📜 SWAGGER
// ---------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FamilyStore API",
        Version = "v1",
        Description = "API para administrar productos"
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// ---------------------------
// 🚀 PIPELINE
// ---------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FamilyStore API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseMiddleware<ApiResponseMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Sistema_Contable.Services;
using Sistema_Contable.Data;

var builder = WebApplication.CreateBuilder(args);

// Configurar PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Agregar controladores
builder.Services.AddControllers();

// OpenAPI nativo + Scalar
builder.Services.AddOpenApi();

// Registrar servicios
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IFacturaXmlService, FacturaXmlService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); 
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
using ControlEscolar.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // genera /openapi/v1.json con los comentarios XML

builder.Services.AddDbContext<ControlEscolarContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ControlEscolar")));

builder.Services.AddCors(opciones => opciones.AddPolicy("Angular", politica =>
    politica.WithOrigins("http://localhost:4200") // el frontend de Angular
            .AllowAnyHeader()
            .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
        opciones.SwaggerEndpoint("/openapi/v1.json", "Control Escolar API")); // en /swagger
}

app.UseCors("Angular");
app.MapControllers();
app.Run();

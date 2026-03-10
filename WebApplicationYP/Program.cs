using Microsoft.EntityFrameworkCore;
using OurDecor.Data;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 2, 0)) // Укажите вашу версию MySQL
    ));

// Добавляем CORS для доступа с фронтенда
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseDefaultFiles(); // позволяет использовать index.html по умолчанию
app.UseStaticFiles();  // обслуживает статические файлы из папки wwwroot


app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
using DuAnTest.Application.Services;
using DuAnTest.Domain.Interfaces;
using DuAnTest.Infrastructure;
using DuAnTest.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Khai báo chính sách CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") 
            .AllowAnyHeader()
            .AllowAnyMethod()
            // THÊM DÒNG NÀY: Để Frontend đọc được thuộc tính Content-Disposition (tên file)
            .WithExposedHeaders("Content-Disposition"); 
    });
});

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký Dependency Injection
builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
builder.Services.AddScoped<IHolidayService, HolidayService>();
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// THỨ TỰ MIDDLEWARE QUAN TRỌNG:
app.UseCors("AllowAngular"); // Bật CORS đầu tiên

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();  
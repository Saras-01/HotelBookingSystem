using HotelBooking.API.Data;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Repositories.Implementations;
using HotelBooking.API.Services.Interfaces;
using HotelBooking.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Repository Dependency Injection
builder.Services.AddScoped<IHotelRepository, HotelRepository>();

// Service Dependency Injection
builder.Services.AddScoped<IHotelService, HotelService>();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("AngularPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.Middleware;
using ProjectAPI.Services;
using ProjectAPI.Services.Interfaces;
using ProjectAPI.ServicesInterfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------------- DATABASE ----------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ---------------- SERVICES ----------------
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IConferenceRoomService, ConferenceRoomService>();
builder.Services.AddScoped<IMaintenanceSlotService, MaintenanceSlotService>();

// ---------------- CORS ----------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ---------------- API ----------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Serve React frontend
app.UseDefaultFiles(); // looks for index.html in wwwroot
app.UseStaticFiles();

// Fallback for React routes
app.MapFallbackToFile("index.html");

// ---------------- GLOBAL EXCEPTION HANDLER ----------------
app.UseMiddleware<ExceptionMiddleware>();

// ---------------- CORS ----------------
app.UseCors("AllowReact");

// ---------------- SWAGGER (ONLY IN DEV) ----------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ---------------- ROUTING ----------------
app.MapControllers();

app.Run();

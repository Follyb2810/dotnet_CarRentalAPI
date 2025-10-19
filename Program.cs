using Microsoft.EntityFrameworkCore;
using CarRentalAPI.Data;
using CarRentalAPI.DTOs;
using CarRentalAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Migrate DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Car Rental API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

// --- Car Endpoints ---
app.MapGet("/api/cars", async (AppDbContext db) =>
{
    var cars = await db.Cars
        .Where(c => c.IsAvailable)
        .ToListAsync();
    return Results.Ok(cars);
});

app.MapPost("/api/cars", async (CarDto dto, AppDbContext db) =>
{
    var car = new Car
    {
        Make = dto.Make,
        Model = dto.Model,
        Year = dto.Year,
        IsAvailable = true
    };
    db.Cars.Add(car);
    await db.SaveChangesAsync();
    return Results.Created($"/api/cars/{car.Id}", car);
});

// --- Booking Endpoints ---
app.MapPost("/api/bookings", async (CarBookingDto dto, AppDbContext db) =>
{
    // Check available car
    var car = await db.Cars.FirstOrDefaultAsync(c => c.IsAvailable);
    if (car == null) return Results.BadRequest("No available cars");

    var booking = new CarBooking
    {
        CarId = car.Id,
        UserName = dto.UserName,
        StartDate = dto.StartDate,
        EndDate = dto.EndDate
    };

    db.CarBookings.Add(booking);

    // Mark car unavailable
    car.IsAvailable = false;
    await db.SaveChangesAsync();

    return Results.Created($"/api/bookings/{booking.Id}", booking);
});

app.MapGet("/api/bookings/{id}", async (int id, AppDbContext db) =>
{
    var booking = await db.CarBookings.Include(b => b.Car).FirstOrDefaultAsync(b => b.Id == id);
    if (booking == null) return Results.NotFound();
    return Results.Ok(booking);
});

app.MapPut("/api/bookings/{id}/cancel", async (int id, AppDbContext db) =>
{
    var booking = await db.CarBookings.Include(b => b.Car).FirstOrDefaultAsync(b => b.Id == id);
    if (booking == null) return Results.NotFound();

    if (!booking.IsCancelled)
    {
        booking.IsCancelled = true;
        booking.Car!.IsAvailable = true;
        await db.SaveChangesAsync();
    }

    return Results.Ok(booking);
});

app.Run();

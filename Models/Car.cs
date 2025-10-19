namespace CarRentalAPI.Models;

public class Car
{
    public int Id { get; set; }
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public int Year { get; set; }
    public bool IsAvailable { get; set; } = true;

    public List<CarBooking> Bookings { get; set; } = new();
}

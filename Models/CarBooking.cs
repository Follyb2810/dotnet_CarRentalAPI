namespace CarRentalAPI.Models;

public class CarBooking
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public Car? Car { get; set; }
    public string UserName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCancelled { get; set; } = false;
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
}

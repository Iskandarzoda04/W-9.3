namespace Application.DTOs.Car;

public class CarDto
{
    public int Id { get; set; }
    public string BrandName { get; set; } = null!;
    public string Model { get; set; } = null!;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public int Mileage { get; set; }
    public string Color { get; set; } = null!;
    public string FuelType { get; set; } = null!;
    public string Transmission { get; set; } = null!;
    public string DealerName { get; set; } = null!;
    public bool IsAvailable { get; set; }
    public string Description { get; set; } = null!;
}
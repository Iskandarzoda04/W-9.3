namespace Domain.Entities;

public class Car
{
    public int Id { get; set; }

    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public int Mileage { get; set; }
    public string Color { get; set; } = null!;
    public string FuelType { get; set; } = null!;
    public string Transmission { get; set; } = null!;
    public int DealerId { get; set; }
    public Dealer Dealer { get; set; } = null!;
    public bool IsAvailable { get; set; }
    public string Description { get; set; } = null!;
}
namespace Application.DTOs.Dealar;

public class DealerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public decimal Rating { get; set; }
    public string CityName { get; set; } = null!;
}
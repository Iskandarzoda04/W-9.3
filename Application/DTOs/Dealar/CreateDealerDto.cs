namespace Application.DTOs.Dealar;

public class CreateDealerDto
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public decimal Rating { get; set; }
    public int CityId { get; set; }
}
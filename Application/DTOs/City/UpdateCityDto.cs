namespace Application.DTOs.City;

public class UpdateCityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Region { get; set; } = null!;
    public string Country { get; set; } = null!;
}
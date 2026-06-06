namespace Application.DTOs.City;

public class CreateCityDto
{
    public string Name { get; set; } = null!;
    public string Region { get; set; } = null!;
    public string Country { get; set; } = null!;
}
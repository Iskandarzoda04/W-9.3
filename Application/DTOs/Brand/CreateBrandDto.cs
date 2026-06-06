namespace Application.DTOs.Brand;

public class CreateBrandDto
{
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string LogoUrl { get; set; } = null!;
    public string Description { get; set; } = null!;
}
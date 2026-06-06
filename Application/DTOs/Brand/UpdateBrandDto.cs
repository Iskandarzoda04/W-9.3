namespace Application.DTOs.Brand;

public class UpdateBrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string LogoUrl { get; set; } = null!;
    public string Description { get; set; } = null!;
}

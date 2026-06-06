namespace Domain.Entities;

public class Dealer
{
    public int Id { get; set; }
    public string Name { get; set; } =null!;
    public string Address { get; set; }  =null!;
    public string Phone { get; set; }  =null!;
    public string Email { get; set; }  =null!;
    public decimal Rating { get; set; }
    public int CityId { get; set; }

     public City City { get; set; } =null!;
    public List<Car> Cars { get; set; } =null!;
}
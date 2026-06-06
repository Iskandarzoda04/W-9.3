using Domain.Entities;

namespace Application.Repositories;

public interface ICityRepository
{
      Task<List<City>> GetAllAsync();
    Task<City?> GetByIdAsync(int id);
    Task<List<Dealer>> GetCityDealersAsync(int cityId);
    Task AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(City city);
    Task<bool> SaveChangesAsync();
}

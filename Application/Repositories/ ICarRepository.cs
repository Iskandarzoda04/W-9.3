using Domain.Entities;

namespace Application.Repositories;

public interface  ICarRepository
{
     Task<List<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(int id);
    Task<List<Car>> GetByDealerIdAsync(int dealerId);
    Task<List<Car>> GetByBrandIdAsync(int brandId);
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(Car car);
    Task<bool> SaveChangesAsync();
}

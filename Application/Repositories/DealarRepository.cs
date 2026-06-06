using Domain.Entities;

namespace Application.Repositories;

public interface DealarRepository
{
      Task<List<Dealer>> GetAllAsync();
    Task<Dealer?> GetByIdAsync(int id);
    Task<List<Dealer>> GetByCityIdAsync(int cityId);
    Task AddAsync(Dealer dealer);
    Task UpdateAsync(Dealer dealer);
    Task DeleteAsync(Dealer dealer);
    Task<bool> SaveChangesAsync();
}

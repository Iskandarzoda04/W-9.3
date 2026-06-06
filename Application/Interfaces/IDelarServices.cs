using Application.DTOs.Dealar;
using Application.Result;

namespace Application.Interfaces;

public interface IDelarServices
{
     Task<Result<List<DealerDto>>> GetAllAsync();
    Task<Result<DealerDto>> GetByIdAsync(int id);
    Task<Result<List<DealerDto>>> GetByCityIdAsync(int cityId);
    Task<Result<int>> CreateAsync(CreateDealerDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateDealerDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}

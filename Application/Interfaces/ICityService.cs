using Application.DTOs.City;
using Application.DTOs.Dealar;
using Application.Result;

namespace Application.Interfaces;

public interface ICityService
{
     Task<Result<List<CityDto>>> GetAllAsync();
    Task<Result<CityDto>> GetByIdAsync(int id);
    Task<Result<List<DealerDto>>> GetCityDealersAsync(int cityId);
    Task<Result<int>> CreateAsync(CreateCityDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateCityDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}

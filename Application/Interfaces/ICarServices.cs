using Application.DTOs.Car;
using Application.DTOs.Cars;
using Application.Result;


namespace Application.Interfaces;

public interface ICarService
{
    Task<Result<CarDto>> GetByIdAsync(int id);
    Task<Result<PagedResult<CarDto>>> GetAllAsync();
    Task<Result<List<CarDto>>> GetByDealerIdAsync(int dealerId);
    Task<Result<List<CarDto>>> GetByBrandIdAsync(int brandId);
    Task<Result<int>> CreateAsync(CreateCarDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateCarDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}


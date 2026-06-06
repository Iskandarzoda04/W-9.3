using Application.DTOs.Brand;
using Application.Result;

namespace Application.Interfaces;

public interface IBrandService
{
     Task<Result<List<BrandDto>>> GetAllAsync();
    Task<Result<BrandDto>> GetByIdAsync(int id);
    Task<Result<List<BrandDto>>> GetBrandCarsAsync(int brandId);
    Task<Result<int>> CreateAsync(CreateBrandDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateBrandDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}

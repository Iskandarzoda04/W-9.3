using Application.DTOs.Car;
using Application.DTOs.Cars;
using Application.Interfaces;
using Application.Result;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CarService : ICarService
{
    private readonly AppDbContext _context;
    private readonly ILogger<CarService> _logger;

    public CarService(AppDbContext context, ILogger<CarService> logger)
    {
        _context = context;
        _logger = logger;
    }

    
    public async Task<Result<CarDto>> CreateAsync(CreateCarDto dto)
    {
        try
        {
            var car = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                Price = dto.Price,
                Mileage = dto.Mileage,
                Color = dto.Color,
                FuelType = dto.FuelType,
                Transmission = dto.Transmission,
                DealerId = dto.DealerId,
                IsAvailable = dto.IsAvailable,
                Description = dto.Description
            };

            await _context.Cars.AddAsync(car);
            await _context.SaveChangesAsync();

            var result = new CarDto
            {
                Id = car.Id,
                BrandName = car.Brand,
                Model = car.Model,
                Year = car.Year,
                Price = car.Price,
                Mileage = car.Mileage,
                Color = car.Color,
                FuelType = car.FuelType,
                Transmission = car.Transmission,
                IsAvailable = car.IsAvailable,
                Description = car.Description
            };

            return Result<CarDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating car");
            return Result<CarDto>.Fail("Error while creating car", ErrorType.Unknown);
        }
    }

  
    public async Task<Result<List<CarDto>>> GetAllAsync()
    {
        try
        {
            var cars = await _context.Cars
                .Select(c => new CarDto
                {
                    Id = c.Id,
                    BrandName = c.Brand,
                    Model = c.Model,
                    Year = c.Year,
                    Price = c.Price,
                    Mileage = c.Mileage,
                    Color = c.Color,
                    FuelType = c.FuelType,
                    Transmission = c.Transmission,
                    IsAvailable = c.IsAvailable,
                    Description = c.Description
                }).ToListAsync();

            return Result<List<CarDto>>.Ok(cars);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting cars");
            return Result<List<CarDto>>.Fail("Error while getting cars");
        }
    }

    public async Task<Result<CarDto>> GetByIdAsync(int id)
    {
        try
        {
            var car = await _context.Cars
                .Where(x => x.Id == id)
                .Select(c => new CarDto
                {
                    Id = c.Id,
                    BrandName = c.Brand,
                    Model = c.Model,
                    Year = c.Year,
                    Price = c.Price,
                    Mileage = c.Mileage,
                    Color = c.Color,
                    FuelType = c.FuelType,
                    Transmission = c.Transmission,
                    IsAvailable = c.IsAvailable,
                    Description = c.Description
                }).FirstOrDefaultAsync();

            if (car == null)
                return Result<CarDto>.Fail("Car not found", ErrorType.NotFound);

            return Result<CarDto>.Ok(car);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting car");
            return Result<CarDto>.Fail("Error while getting car", ErrorType.Unknown);
        }
    }


    public async Task<Result<CarDto>> UpdateAsync(int id, UpdateCarDto dto)
    {
        try
        {
            var car = await _context.Cars.FirstOrDefaultAsync(x => x.Id == id);

            if (car == null)
                return Result<CarDto>.Fail("Car not found", ErrorType.NotFound);

            car.Model = dto.Model;
            car.Year = dto.Year;
            car.Price = dto.Price;
            car.Mileage = dto.Mileage;
            car.Color = dto.Color;
            car.FuelType = dto.FuelType;
            car.Transmission = dto.Transmission;
            car.IsAvailable = dto.IsAvailable;
            car.Description = dto.Description;

            await _context.SaveChangesAsync();

            var result = new CarDto
            {
                Id = car.Id,
                BrandName = car.Brand,
                Model = car.Model,
                Year = car.Year,
                Price = car.Price,
                Mileage = car.Mileage,
                Color = car.Color,
                FuelType = car.FuelType,
                Transmission = car.Transmission,
                IsAvailable = car.IsAvailable,
                Description = car.Description
            };

            return Result<CarDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating car");
            return Result<CarDto>.Fail("Error while updating car", ErrorType.Unknown);
        }
    }

  
    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var car = await _context.Cars.FirstOrDefaultAsync(x => x.Id == id);

            if (car == null)
                return Result<bool>.Fail("Car not found", ErrorType.NotFound);

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting car");
            return Result<bool>.Fail("Error while deleting car", ErrorType.Unknown);
        }
    }

    Task<Result<PagedResult<CarDto>>> ICarService.GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<CarDto>>> GetByDealerIdAsync(int dealerId)
    {
        throw new NotImplementedException();
    }

    public Task<Result<List<CarDto>>> GetByBrandIdAsync(int brandId)
    {
        throw new NotImplementedException();
    }

    Task<Result<int>> ICarService.CreateAsync(CreateCarDto dto)
    {
        throw new NotImplementedException();
    }

    Task<Result<bool>> ICarService.UpdateAsync(int id, UpdateCarDto dto)
    {
        throw new NotImplementedException();
    }

}
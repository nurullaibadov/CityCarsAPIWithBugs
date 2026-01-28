using CityCarsAzerbaijan.Domain.Entities;
using CityCarsAzerbaijan.Domain.Enums.CityCars.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.Interfaces.Repositories
{
    public interface ICarRepository : IGenericRepository<Car>
    {
        Task<IEnumerable<Car>> GetAvailableCarsAsync();
        Task<IEnumerable<Car>> GetCarsByBrandAsync(int brandId);
        Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId);
        Task<IEnumerable<Car>> GetCarsByStatusAsync(CarStatus status);
        Task<Car?> GetCarWithDetailsAsync(int carId);
        Task<IEnumerable<Car>> SearchCarsAsync(string searchTerm);
        Task<IEnumerable<Car>> GetFeaturedCarsAsync(int count = 6);
        Task<IEnumerable<Car>> GetPopularCarsAsync(int count = 6);
    }
}

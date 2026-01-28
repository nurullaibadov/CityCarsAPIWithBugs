using CityCarsAzerbaijan.Application.Interfaces.Repositories;
using CityCarsAzerbaijan.Domain.Entities;
using CityCarsAzerbaijan.Domain.Enums.CityCars.Domain.Enums;
using CityCarsAzerbaijan.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Persistence.Repositories
{
    public class CarRepository : GenericRepository<Car>, ICarRepository
    {
        public CarRepository(CityCarsDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Car>> GetAvailableCarsAsync()
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == CarStatus.Available && c.IsAvailableForRent)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByBrandAsync(int brandId)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.BrandId == brandId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetCarsByStatusAsync(CarStatus status)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == status)
                .ToListAsync();
        }

        public async Task<Car?> GetCarWithDetailsAsync(int carId)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages.OrderBy(i => i.DisplayOrder))
                .Include(c => c.Reviews.Where(r => r.IsApproved))
                    .ThenInclude(r => r.Customer)
                        .ThenInclude(cu => cu.User)
                .FirstOrDefaultAsync(c => c.Id == carId);
        }

        public async Task<IEnumerable<Car>> SearchCarsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Model.Contains(searchTerm) ||
                           c.Brand.Name.Contains(searchTerm) ||
                           c.Category.Name.Contains(searchTerm) ||
                           c.Description.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetFeaturedCarsAsync(int count = 6)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Where(c => c.Status == CarStatus.Available && c.DiscountPrice.HasValue)
                .OrderByDescending(c => c.ViewCount)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Car>> GetPopularCarsAsync(int count = 6)
        {
            return await _dbSet
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.CarImages)
                .Include(c => c.Reviews)
                .Where(c => c.Status == CarStatus.Available)
                .OrderByDescending(c => c.Reviews.Count)
                .ThenByDescending(c => c.ViewCount)
                .Take(count)
                .ToListAsync();
        }
    }
}

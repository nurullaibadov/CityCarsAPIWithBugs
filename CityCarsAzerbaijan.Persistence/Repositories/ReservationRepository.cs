using CityCarsAzerbaijan.Application.Interfaces.Repositories;
using CityCarsAzerbaijan.Domain.Entities;
using CityCarsAzerbaijan.Domain.Enums;
using CityCarsAzerbaijan.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Persistence.Repositories
{

    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(CityCarsDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Reservation>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Include(r => r.Car)
                    .ThenInclude(c => c.Brand)
                .Include(r => r.Car)
                    .ThenInclude(c => c.CarImages)
                .Include(r => r.Payment)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetByAgentIdAsync(int agentId)
        {
            return await _dbSet
                .Include(r => r.Car)
                    .ThenInclude(c => c.Brand)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Include(r => r.Payment)
                .Where(r => r.AgentId == agentId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetByCarIdAsync(int carId)
        {
            return await _dbSet
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Include(r => r.Payment)
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.PickupDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetByStatusAsync(ReservationStatus status)
        {
            return await _dbSet
                .Include(r => r.Car)
                    .ThenInclude(c => c.Brand)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Include(r => r.Agent)
                    .ThenInclude(a => a.User)
                .Where(r => r.Status == status)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Reservation?> GetByReservationNumberAsync(string reservationNumber)
        {
            return await _dbSet
                .Include(r => r.Car)
                    .ThenInclude(c => c.Brand)
                .Include(r => r.Car)
                    .ThenInclude(c => c.CarImages)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Include(r => r.Agent)
                    .ThenInclude(a => a.User)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.ReservationNumber == reservationNumber);
        }

        public async Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate)
        {
            var overlappingReservations = await _dbSet
                .Where(r => r.CarId == carId &&
                           r.Status != ReservationStatus.Cancelled &&
                           r.Status != ReservationStatus.Rejected &&
                           ((r.PickupDate <= pickupDate && r.ReturnDate >= pickupDate) ||
                            (r.PickupDate <= returnDate && r.ReturnDate >= returnDate) ||
                            (r.PickupDate >= pickupDate && r.ReturnDate <= returnDate)))
                .AnyAsync();

            return !overlappingReservations;
        }

        public async Task<IEnumerable<Reservation>> GetUpcomingReservationsAsync()
        {
            return await _dbSet
                .Include(r => r.Car)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Where(r => r.Status == ReservationStatus.Confirmed &&
                           r.PickupDate > DateTime.UtcNow)
                .OrderBy(r => r.PickupDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetActiveReservationsAsync()
        {
            return await _dbSet
                .Include(r => r.Car)
                .Include(r => r.Customer)
                    .ThenInclude(c => c.User)
                .Where(r => r.Status == ReservationStatus.Active &&
                           r.PickupDate <= DateTime.UtcNow &&
                           r.ReturnDate >= DateTime.UtcNow)
                .ToListAsync();
        }
    }
}

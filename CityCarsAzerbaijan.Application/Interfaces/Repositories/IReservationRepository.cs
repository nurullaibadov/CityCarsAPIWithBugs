using CityCarsAzerbaijan.Domain.Entities;
using CityCarsAzerbaijan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.Interfaces.Repositories
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        Task<IEnumerable<Reservation>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Reservation>> GetByAgentIdAsync(int agentId);
        Task<IEnumerable<Reservation>> GetByCarIdAsync(int carId);
        Task<IEnumerable<Reservation>> GetByStatusAsync(ReservationStatus status);
        Task<Reservation?> GetByReservationNumberAsync(string reservationNumber);
        Task<bool> IsCarAvailableAsync(int carId, DateTime pickupDate, DateTime returnDate);
        Task<IEnumerable<Reservation>> GetUpcomingReservationsAsync();
        Task<IEnumerable<Reservation>> GetActiveReservationsAsync();
    }
}

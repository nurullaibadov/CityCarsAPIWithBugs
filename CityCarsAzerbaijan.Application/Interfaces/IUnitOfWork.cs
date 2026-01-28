using CityCarsAzerbaijan.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICarRepository Cars { get; }
        IBrandRepository Brands { get; }
        ICategoryRepository Categories { get; }
        IReservationRepository Reservations { get; }
        ICustomerRepository Customers { get; }
        IAgentRepository Agents { get; }
        IPaymentRepository Payments { get; }
        IReviewRepository Reviews { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}

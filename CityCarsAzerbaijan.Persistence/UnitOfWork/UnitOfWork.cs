using CityCarsAzerbaijan.Application.Interfaces;
using CityCarsAzerbaijan.Application.Interfaces.Repositories;
using CityCarsAzerbaijan.Persistence.Context;
using CityCarsAzerbaijan.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CityCarsDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(CityCarsDbContext context)
        {
            _context = context;

            Cars = new CarRepository(_context);
            Brands = new BrandRepository(_context);
            Categories = new CategoryRepository(_context);
            Reservations = new ReservationRepository(_context);
            Customers = new CustomerRepository(_context);
            Agents = new AgentRepository(_context);
            Payments = new PaymentRepository(_context);
            Reviews = new ReviewRepository(_context);
            Users = new UserRepository(_context);
        }

        public ICarRepository Cars { get; private set; }
        public IBrandRepository Brands { get; private set; }
        public ICategoryRepository Categories { get; private set; }
        public IReservationRepository Reservations { get; private set; }
        public ICustomerRepository Customers { get; private set; }
        public IAgentRepository Agents { get; private set; }
        public IPaymentRepository Payments { get; private set; }
        public IReviewRepository Reviews { get; private set; }
        public IUserRepository Users { get; private set; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction!.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}

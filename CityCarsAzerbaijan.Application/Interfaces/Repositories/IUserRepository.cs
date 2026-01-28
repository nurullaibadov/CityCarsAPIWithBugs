using CityCarsAzerbaijan.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithRolesAsync(int userId);
        Task<bool> IsEmailExistsAsync(string email);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName);
    }
}

using CityCarsAzerbaijan.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities.Identity
{

    public class UserRole : BaseEntity
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}

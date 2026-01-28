using CityCarsAzerbaijan.Domain.Entities.Common;
using CityCarsAzerbaijan.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class Agent : BaseAuditableEntity
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal CommissionRate { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public User User { get; set; } = null!;
        public ICollection<Reservation> ManagedReservations { get; set; } = new List<Reservation>();
    }
}

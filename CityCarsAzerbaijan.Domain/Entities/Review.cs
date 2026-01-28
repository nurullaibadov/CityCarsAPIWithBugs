using CityCarsAzerbaijan.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class Review : BaseAuditableEntity
    {
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int? ReservationId { get; set; }

        public int Rating { get; set; } // 1-5
        public string Title { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }

        // Navigation Properties
        public Car Car { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Reservation? Reservation { get; set; }
    }
}

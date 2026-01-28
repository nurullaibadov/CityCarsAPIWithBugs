using CityCarsAzerbaijan.Domain.Entities.Common;
using CityCarsAzerbaijan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class Reservation : BaseAuditableEntity
    {
        public string ReservationNumber { get; set; } = string.Empty;
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int? AgentId { get; set; }

        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string ReturnLocation { get; set; } = string.Empty;

        public decimal DailyRate { get; set; }
        public int TotalDays { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal TaxAmount { get; set; } = 0;
        public decimal TotalAmount { get; set; }


        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public string? SpecialRequests { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime? CancelledAt { get; set; }

        // Navigation Properties
        public Car Car { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Agent? Agent { get; set; }
        public Payment? Payment { get; set; }
    }
}

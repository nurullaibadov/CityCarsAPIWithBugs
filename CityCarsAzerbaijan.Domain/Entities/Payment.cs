using CityCarsAzerbaijan.Domain.Entities.Common;
using CityCarsAzerbaijan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class Payment : BaseAuditableEntity
    {
        public int ReservationId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime? PaidAt { get; set; }
        public string? PaymentGatewayResponse { get; set; }
        public string? ReceiptUrl { get; set; }

        // Navigation Properties
        public Reservation Reservation { get; set; } = null!;
    }
}

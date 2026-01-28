using CityCarsAzerbaijan.Domain.Entities.Common;
using CityCarsAzerbaijan.Domain.Enums;
using CityCarsAzerbaijan.Domain.Enums.CityCars.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class Car : BaseAuditableEntity
    {
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal DailyPrice { get; set; }
        public int Seats { get; set; }
        public TransmissionType Transmission { get; set; }
        public FuelType FuelType { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;
        public string Description { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string? Features { get; set; } // JSON: ["GPS", "Bluetooth", "ABS"]
        public bool IsAvailableForRent { get; set; } = true;
        public decimal? DiscountPrice { get; set; }
        public int ViewCount { get; set; } = 0;

        // Foreign Keys
        public int BrandId { get; set; }
        public int CategoryId { get; set; }

        // Navigation Properties
        public Brand Brand { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
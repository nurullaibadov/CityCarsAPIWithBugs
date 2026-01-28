using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.DTOs.Car
{
    public class CarDetailDto
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Seats { get; set; }
        public string Transmission { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new();
        public List<string> ImageUrls { get; set; } = new();
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int ViewCount { get; set; }
    }
}

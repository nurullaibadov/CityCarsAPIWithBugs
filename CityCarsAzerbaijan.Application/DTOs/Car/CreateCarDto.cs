using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Application.DTOs.Car
{
    public class CreateCarDto
    {
        public string Model { get; set; } = string.Empty;
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int Year { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int Seats { get; set; }
        public int Transmission { get; set; } // Enum değeri
        public int FuelType { get; set; } // Enum değeri
        public string Description { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public List<string>? Features { get; set; }
    }
}

using CityCarsAzerbaijan.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityCarsAzerbaijan.Domain.Entities
{
    public class CarImage : BaseAuditableEntity
    {
        public int CarId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
        public int DisplayOrder { get; set; } = 0;

        // Navigation Properties
        public Car Car { get; set; } = null!;
    }
}

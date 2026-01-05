using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDealershipIMS.Database
{
    public class Vehicle
    {
        public string VehicleId { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string VIN { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public DateTime DateAdded { get; set; }
        public int StatusId { get; set; }
        public Status? Status { get; set; } // Nullable since it's a navigation property

    }
}

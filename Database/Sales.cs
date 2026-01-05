using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDealershipIMS.Database
{
    public class Sales
    {
        public int SaleId { get; set; }
        public string VehicleId { get; set; }
        public string CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal SalePrice { get; set; }

        public virtual Vehicle Vehicle { get; set; }
        public virtual Customer Customer { get; set; }
    }
}

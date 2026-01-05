using CarDealershipIMS.Database;
using CarDealershipIMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CarDealershipIMS.DataAccess
{
    public class SalesService
    {
        private readonly DatabaseContext _context;
        private readonly Logger _logger;

        public SalesService(DatabaseContext context, Logger logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Record a new sale
        public void RecordSale(Sales sale)
        {
            if (sale == null)
            {
                _logger.LogError("Sale object cannot be null.");
                throw new ArgumentNullException(nameof(sale));
            }

            _context.Sales.Add(sale);
            _context.SaveChanges();
            _logger.LogInfo($"Sale recorded: Vehicle ID {sale.VehicleId}, Customer ID {sale.CustomerId}, Sale Price {sale.SalePrice}");
        }

        // Get all sales
        public List<Sales> GetAllSales()
        {
            var sales = _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .ToList();
            _logger.LogDebug($"Retrieved {sales.Count} sales from the database.");
            return sales;
        }

        // Get sales by date
        public List<Sales> GetSalesByDate(DateTime date)
        {
            var sales = _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .Where(s => s.SaleDate.Date == date.Date)
                .ToList();
            _logger.LogDebug($"Retrieved {sales.Count} sales for date: {date.ToShortDateString()}");
            return sales;
        }

        // Get sales by customer ID
        public List<Sales> GetSalesByCustomer(string customerId)
        {
            var sales = _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .Where(s => s.CustomerId == customerId)
                .ToList();
            _logger.LogDebug($"Retrieved {sales.Count} sales for customer ID: {customerId}");
            return sales;
        }
    }
}

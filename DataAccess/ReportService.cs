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
    public class ReportService
    {
        private readonly DatabaseContext _context;
        private readonly Logger _logger;

        public ReportService(DatabaseContext context, Logger logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void GenerateInventoryReport()
        {
            var vehicles = _context.Vehicles
                .Include(v => v.Status)
                .ToList();


            var unsoldVehicles = vehicles.Where(v => v.Status.StatusId != 2).ToList();
            var reservedVehicles = vehicles.Where(v => v.Status.StatusId == 3).ToList();

            // Count of vehicles in each category
            var totalVehicles = vehicles.Count;
            var soldVehicles = vehicles.Count(v => v.Status.StatusId == 2);
            var remainingInventory = unsoldVehicles.Count;
            var reservedInventory = reservedVehicles.Count;


            var availableInventory = remainingInventory - reservedInventory;

            _logger.LogInfo("\nGenerating Inventory Report...");

            Console.WriteLine("\nInventory Report:");
            Console.WriteLine($"Total Vehicles: {totalVehicles}");
            Console.WriteLine($"Vehicles Sold: {soldVehicles}");
            Console.WriteLine($"Vehicles Available: {availableInventory}");
            Console.WriteLine($"Vehicles Reserved: {reservedInventory}\n");

            _logger.LogInfo("\nInventory Report generated successfully.");
        }

        // Generate sales report
        public void GenerateSalesReport()
        {
            var sales = _context.Sales
                .Include(s => s.Vehicle)
                .Include(s => s.Customer)
                .ToList();

            _logger.LogInfo("Generating Sales Report...");

            var totalSales = sales.Sum(s => s.SalePrice);

            // Group sales by vehicle make and model
            var salesByVehicle = sales.GroupBy(s => new { Make = s.Vehicle?.Make, Model = s.Vehicle?.Model })
                                      .Select(g => new
                                      {
                                          Make = g.Key.Make,
                                          Model = g.Key.Model,
                                          TotalSales = g.Sum(s => s.SalePrice),
                                          Count = g.Count()
                                      })
                                      .OrderByDescending(g => g.TotalSales)  // Order by total sales in descending order
                                      .Take(3)  // Get top 3 best-selling vehicles
                                      .ToList();

            Console.WriteLine("\nSales Report:");
            Console.WriteLine($"Total Sales: {totalSales:C} \n");

            // Display top 3 best-selling vehicles
            int rank = 1;
            foreach (var vehicle in salesByVehicle)
            {
                Console.WriteLine($"#{rank} Best Selling Vehicle: {vehicle.Make} {vehicle.Model} - {vehicle.Count} units sold for {vehicle.TotalSales:C}");
                rank++;
            }

            _logger.LogInfo("Sales Report generated successfully.");
        }


        // Generate customer report
        public void GenerateCustomerReport()
        {
            var customers = _context.Customers
                .Include(c => c.Sales)
                .ThenInclude(s => s.Vehicle)
                .ToList();

            _logger.LogInfo("\nGenerating Customer Report...");

            var customerSales = customers.Select(c => new
            {
                Customer = c,
                TotalPurchases = c.Sales.Sum(s => s.SalePrice),
                PurchaseCount = c.Sales.Count
            })
            .OrderByDescending(c => c.TotalPurchases)
            .Take(3)
            .ToList();


            Console.WriteLine("Customer Report:");
            Console.WriteLine($"Total Customers: {customers.Count}\n");

            // Display the top customers
            Console.WriteLine("Top Customers:");
            foreach (var customerSale in customerSales)
            {
                Console.WriteLine($"{customerSale.Customer.FirstName} {customerSale.Customer.LastName} - {customerSale.PurchaseCount} purchases, Total Spent: {customerSale.TotalPurchases:C}");
            }

            _logger.LogInfo("\nCustomer Report generated successfully.");
        }
    }
}

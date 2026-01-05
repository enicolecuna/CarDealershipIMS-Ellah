using System;
using CarDealershipIMS.DataAccess;
using CarDealershipIMS.Database;
using CarDealershipIMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CarDealershipIMS
{
    internal class Program
    {
        private static VehicleService _vehicleService = null!;
        private static CustomerService _customerService = null!;
        private static SalesService _salesService = null!;
        private static ReportService _reportService = null!;

        static void Main(string[] args)
        {
            var dbContext = new DatabaseContext();
            var logger = new Logger(LogLevel.Info);

            _vehicleService = new VehicleService(dbContext, logger);
            _customerService = new CustomerService(dbContext, logger);
            _salesService = new SalesService(dbContext, logger);
            _reportService = new ReportService(dbContext, logger);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=================================================");
                Console.WriteLine("       CAR DEALERSHIP INVENTORY MANAGEMENT       ");
                Console.WriteLine("=================================================");
                Console.WriteLine("[1] Manage Vehicles");
                Console.WriteLine("[2] Manage Customers");
                Console.WriteLine("[3] Manage Sales");
                Console.WriteLine("[4] Generate Reports");
                Console.WriteLine("[5] Exit");
                Console.WriteLine("=================================================");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ManageVehicles();
                        break;
                    case "2":
                        ManageCustomers();
                        break;
                    case "3":
                        ManageSales();
                        break;
                    case "4":
                        GenerateReports();
                        break;
                    case "5":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void ManageVehicles()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                  MANAGE VEHICLES                ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Add Vehicle");
            Console.WriteLine("[2] Update Vehicle");
            Console.WriteLine("[3] Delete Vehicle");
            Console.WriteLine("[4] View All Vehicles");
            Console.WriteLine("[5] Search Vehicles");
            Console.WriteLine("[6] Return to Main Menu");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddVehicle();
                    break;
                case "2":
                    UpdateVehicle();
                    break;
                case "3":
                    DeleteVehicle();
                    break;
                case "4":
                    ViewAllVehicles();
                    break;
                case "5":
                    SearchVehicles();
                    break;
                case "6":
                    _isHeaderVehiclePrinted = true;
                    _isDataVehiclePrinted = true;
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        static void AddVehicle()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                  ADD NEW VEHICLE                ");
            Console.WriteLine("=================================================");
            try
            {
                var vehicle = new Vehicle
                {
                    Make = Prompt("Enter Make: "),
                    Model = Prompt("Enter Model: "),
                    Year = int.Parse(Prompt("Enter Year: ")),
                    VIN = Prompt("Enter VIN: "),
                    Price = decimal.Parse(Prompt("Enter Price: ")),
                    Color = Prompt("Enter Color: "),
                    Mileage = int.Parse(Prompt("Enter Mileage: ")),
                    StatusId = int.Parse(Prompt("Enter Status ID:\n[1] Available\n[2] Sold\n[3] Reserved\n"))
                };
                _vehicleService.AddVehicle(vehicle);
                Console.WriteLine("Vehicle added successfully!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Input format error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void UpdateVehicle()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 UPDATE VEHICLE                  ");
            Console.WriteLine("=================================================");
            try
            {
                var vehicleId = Prompt("Enter Vehicle ID to update: ");
                if (string.IsNullOrEmpty(vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }

                Console.WriteLine("Select fields to update (comma-separated for multiple):");
                Console.WriteLine("[1] Make");
                Console.WriteLine("[2] Model");
                Console.WriteLine("[3] Year");
                Console.WriteLine("[4] VIN");
                Console.WriteLine("[5] Price");
                Console.WriteLine("[6] Color");
                Console.WriteLine("[7] Mileage");
                Console.WriteLine("[8] StatusId");
                Console.WriteLine("[9] All");
                var choices = Prompt("Enter your choice: ").Split(',');

                var updatedVehicle = new Vehicle();

                if (choices.Contains("1") || choices.Contains("9"))
                {
                    updatedVehicle.Make = Prompt("Enter Make: ");
                }
                if (choices.Contains("2") || choices.Contains("9"))
                {
                    updatedVehicle.Model = Prompt("Enter Model: ");
                }
                if (choices.Contains("3") || choices.Contains("9"))
                {
                    updatedVehicle.Year = int.Parse(Prompt("Enter Year: "));
                }
                if (choices.Contains("4") || choices.Contains("9"))
                {
                    updatedVehicle.VIN = Prompt("Enter VIN: ");
                }
                if (choices.Contains("5") || choices.Contains("9"))
                {
                    updatedVehicle.Price = decimal.Parse(Prompt("Enter Price: "));
                }
                if (choices.Contains("6") || choices.Contains("9"))
                {
                    updatedVehicle.Color = Prompt("Enter Color: ");
                }
                if (choices.Contains("7") || choices.Contains("9"))
                {
                    updatedVehicle.Mileage = int.Parse(Prompt("Enter Mileage: "));
                }
                if (choices.Contains("8") || choices.Contains("9"))
                {
                    updatedVehicle.StatusId = int.Parse(Prompt("Enter Status ID:\n[1] Available\n[2] Sold\n[3] Reserved\n"));
                }

                _vehicleService.UpdateVehicle(vehicleId, updatedVehicle, choices.Contains("9"));
                Console.WriteLine("Vehicle updated successfully!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Input format error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();

            // Refresh the vehicle data
            _isDataVehiclePrinted = false;
        }

        static void DeleteVehicle()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 DELETE VEHICLE                  ");
            Console.WriteLine("=================================================");
            try
            {
                var vehicleId = Prompt("Enter Vehicle ID to delete: ");
                if (string.IsNullOrEmpty(vehicleId))
                {
                    Console.WriteLine("Invalid Vehicle ID.");
                    return;
                }
                _vehicleService.DeleteVehicle(vehicleId);
                Console.WriteLine("Vehicle deleted successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        private static bool _isHeaderVehiclePrinted = false;
        private static bool _isDataVehiclePrinted = false;

        static void ViewAllVehicles()
        {
            _isDataVehiclePrinted = false;

            Console.Clear();
            if (!_isHeaderVehiclePrinted)
            {
                PrintVehiclesHeader();
                _isHeaderVehiclePrinted = true;
            }
            if (!_isDataVehiclePrinted)
            {
                PrintVehicleData();
                _isDataVehiclePrinted = true;
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void PrintVehiclesHeader()
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("                 ALL VEHICLES                    ");
            Console.WriteLine("=================================================");
            Console.WriteLine("Vehicle ID   Make       Model                Year      Price           Status     Color      Mileage");
            Console.WriteLine("----------------------------------------------------------------------------------------------------");
        }

        static void PrintVehicleData()
        {
            try
            {
                var vehicles = _vehicleService.GetAllVehicles();
                foreach (var vehicle in vehicles)
                {
                    Console.WriteLine($"{vehicle.VehicleId,-13}{vehicle.Make,-12}{vehicle.Model,-20}{vehicle.Year,-10}{vehicle.Price,-15:C} {vehicle.Status?.StatusName ?? "Unknown",-10} {vehicle.Color,-10} {vehicle.Mileage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void SearchVehicles()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 SEARCH VEHICLES                 ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Make");
            Console.WriteLine("[2] Model");
            Console.WriteLine("[3] Year");
            Console.WriteLine("[4] Price Range");
            Console.WriteLine("[5] Status");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine();
            List<Vehicle> vehicles = new List<Vehicle>();

            try
            {
                switch (choice)
                {
                    case "1":
                        var make = Prompt("Enter Make: ");
                        vehicles = _vehicleService.SearchVehiclesByMake(make);
                        break;
                    case "2":
                        var model = Prompt("Enter Model: ");
                        vehicles = _vehicleService.SearchVehiclesByModel(model);
                        break;
                    case "3":
                        var year = int.Parse(Prompt("Enter Year: "));
                        vehicles = _vehicleService.SearchVehiclesByYear(year);
                        break;
                    case "4":
                        var minPrice = decimal.Parse(Prompt("Enter Minimum Price: "));
                        var maxPrice = decimal.Parse(Prompt("Enter Maximum Price: "));
                        vehicles = _vehicleService.SearchVehiclesByPrice(minPrice, maxPrice);
                        break;
                    case "5":
                        Console.WriteLine("Select Status:");
                        Console.WriteLine("[1] Available");
                        Console.WriteLine("[2] Sold");
                        Console.WriteLine("[3] Reserved");
                        var statusChoice = Console.ReadLine();
                        string status = statusChoice switch
                        {
                            "1" => "Available",
                            "2" => "Sold",
                            "3" => "Reserved",
                            _ => throw new ArgumentException("Invalid status choice")
                        };
                        vehicles = _vehicleService.SearchVehiclesByStatus(status);
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        return;
                }

                Console.WriteLine("Vehicle ID   Make       Model                Year      Price           Status     Color      Mileage");
                Console.WriteLine("----------------------------------------------------------------------------------------------------");
                foreach (var vehicle in vehicles)
                {
                    Console.WriteLine($"{vehicle.VehicleId,-13}{vehicle.Make,-12}{vehicle.Model,-20}{vehicle.Year,-10}{vehicle.Price,-15:C} {vehicle.Status?.StatusName ?? "Unknown",-10} {vehicle.Color,-10} {vehicle.Mileage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void ManageCustomers()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                MANAGE CUSTOMERS                ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Add Customer");
            Console.WriteLine("[2] Update Customer");
            Console.WriteLine("[3] Delete Customer");
            Console.WriteLine("[4] View All Customers");
            Console.WriteLine("[5] Search Customers");
            Console.WriteLine("[6] Return to Main Menu");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddCustomer();
                    break;
                case "2":
                    UpdateCustomer();
                    break;
                case "3":
                    DeleteCustomer();
                    break;
                case "4":
                    ViewAllCustomers();
                    break;
                case "5":
                    SearchCustomers();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        static void AddCustomer()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                  ADD NEW CUSTOMER               ");
            Console.WriteLine("=================================================");
            try
            {
                var customer = new Customer
                {
                    FirstName = Prompt("Enter First Name: "),
                    LastName = Prompt("Enter Last Name: "),
                    Email = Prompt("Enter Email: "),
                    PhoneNumber = Prompt("Enter Phone Number: "),
                    Address = Prompt("Enter Address: ")
                };
                _customerService.AddCustomer(customer);
                Console.WriteLine("Customer added successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void UpdateCustomer()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("               UPDATE EXISTING CUSTOMER          ");
            Console.WriteLine("=================================================");
            try
            {
                var customerId = Prompt("Enter Customer ID to update: ");
                if (string.IsNullOrEmpty(customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }

                Console.WriteLine("Select fields to update (comma-separated for multiple):");
                Console.WriteLine("[1] First Name");
                Console.WriteLine("[2] Last Name");
                Console.WriteLine("[3] Email");
                Console.WriteLine("[4] Phone Number");
                Console.WriteLine("[5] Address");
                Console.WriteLine("[6] All");
                var choices = Prompt("Enter your choice: ").Split(',');

                var updatedCustomer = new Customer();

                if (choices.Contains("1") || choices.Contains("6"))
                {
                    updatedCustomer.FirstName = Prompt("Enter First Name: ");
                }
                if (choices.Contains("2") || choices.Contains("6"))
                {
                    updatedCustomer.LastName = Prompt("Enter Last Name: ");
                }
                if (choices.Contains("3") || choices.Contains("6"))
                {
                    updatedCustomer.Email = Prompt("Enter Email: ");
                }
                if (choices.Contains("4") || choices.Contains("6"))
                {
                    updatedCustomer.PhoneNumber = Prompt("Enter Phone Number: ");
                }
                if (choices.Contains("5") || choices.Contains("6"))
                {
                    updatedCustomer.Address = Prompt("Enter Address: ");
                }

                _customerService.UpdateCustomer(customerId, updatedCustomer, choices.Contains("6"));
                Console.WriteLine("Customer updated successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void DeleteCustomer()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 DELETE CUSTOMER                 ");
            Console.WriteLine("=================================================");
            try
            {
                var customerId = Prompt("Enter Customer ID to delete: ");
                if (string.IsNullOrEmpty(customerId))
                {
                    Console.WriteLine("Invalid Customer ID.");
                    return;
                }
                _customerService.DeleteCustomer(customerId);
                Console.WriteLine("Customer deleted successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void ViewAllCustomers()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                ALL CUSTOMERS                    ");
            Console.WriteLine("=================================================");
            try
            {
                var customers = _customerService.GetAllCustomers();
                Console.WriteLine("Customer ID   First Name    Last Name     Email                         Phone Number");
                Console.WriteLine("-------------------------------------------------------------------------------------");
                foreach (var customer in customers)
                {
                    Console.WriteLine($"{customer.CustomerId,-14}{customer.FirstName,-14}{customer.LastName,-14}{customer.Email,-30}{customer.PhoneNumber,-15}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void SearchCustomers()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 SEARCH CUSTOMERS                ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Customer ID");
            Console.WriteLine("[2] Name");
            Console.WriteLine("[3] Email");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine();
            List<Customer> customers = new List<Customer>();

            try
            {
                switch (choice)
                {
                    case "1":
                        var customerId = Prompt("Enter Customer ID: ");
                        customers = _customerService.SearchCustomersById(customerId);
                        break;
                    case "2":
                        var firstName = Prompt("Enter First Name: ");
                        var lastName = Prompt("Enter Last Name: ");
                        customers = _customerService.SearchCustomersByName(firstName, lastName);
                        break;
                    case "3":
                        var email = Prompt("Enter Email: ");
                        customers = _customerService.SearchCustomersByEmail(email);
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        return;
                }
                Console.WriteLine("Customer ID   First Name    Last Name     Email                         Phone Number");
                Console.WriteLine("-------------------------------------------------------------------------------------");
                foreach (var customer in customers)
                {
                    Console.WriteLine($"{customer.CustomerId,-14}{customer.FirstName,-14}{customer.LastName,-14}{customer.Email,-30}{customer.PhoneNumber,-15}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }


        static void ManageSales()
        {
            
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 MANAGE SALES                    ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Record Sale");
            Console.WriteLine("[2] View All Sales");
            Console.WriteLine("[3] Return to Main Menu");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        RecordSale();
                        break;
                    case "2":
                        ViewAllSales();

                        break;
                    case "3":
                        _isHeaderPrinted = true;
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }

        static void RecordSale()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                  RECORD SALE                    ");
            Console.WriteLine("=================================================");
            try
            {
                var sale = new Sales
                {
                    VehicleId = Prompt("Enter Vehicle ID: "),
                    CustomerId = Prompt("Enter Customer ID: "),
                    SaleDate = DateTime.Parse(Prompt("Enter Sale Date (yyyy-MM-dd): ")),
                    SalePrice = decimal.Parse(Prompt("Enter Sale Price: "))
                };
                _salesService.RecordSale(sale);
                Console.WriteLine("Sale recorded successfully!");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Input format error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }
        private static bool _isHeaderPrinted = false; 

        static void ViewAllSales()
        {
            Console.Clear();
            try
            {
                if (!_isHeaderPrinted)
                {
                    PrintSalesHeader();
                    _isHeaderPrinted = true;
                }
                var sales = _salesService.GetAllSales();
                foreach (var sale in sales)
                {
                    Console.WriteLine(
                $"{sale.SaleId,-10}{sale.VehicleId,-13}{sale.CustomerId,-14}{sale.SalePrice,-15:C}{sale.SaleDate:yyyy-MM-dd}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine();
        }
        static void PrintSalesHeader()
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("                 ALL SALES                       ");
            Console.WriteLine("=================================================");
            Console.WriteLine("Sale ID   Vehicle ID   Customer ID   Sale Price     Sale Date");
            Console.WriteLine("------------------------------------------------------------");
        }
        

        static void GenerateReports()
        {
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine("                 GENERATE REPORTS                ");
            Console.WriteLine("=================================================");
            Console.WriteLine("[1] Inventory Report");
            Console.WriteLine("[2] Sales Report");
            Console.WriteLine("[3] Customer Report");
            Console.WriteLine("[4] Return to Main Menu");
            Console.WriteLine("=================================================");
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();
            Console.Clear(); 
            try
            {
                switch (choice)
                {
                    case "1":
                        GenerateInventoryReport();
                        break;
                    case "2":
                        GenerateSalesReport();
                        break;
                    case "3":
                        GenerateCustomerReport();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
            Console.WriteLine("Press [Enter] to return.");
            Console.ReadLine(); 
        }

        static void GenerateInventoryReport()
        {
            _reportService.GenerateInventoryReport();
        }

        static void GenerateSalesReport()
        {
            _reportService.GenerateSalesReport();
        }

        static void GenerateCustomerReport()
        {
            _reportService.GenerateCustomerReport();
        }

        static string Prompt(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? string.Empty;
        }
    }
}

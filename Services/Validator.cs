using CarDealershipIMS.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarDealershipIMS.Services
{
    public static class Validator
    {
        // Validate Vehicle
        public static void ValidateVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(vehicle.Make))
            {
                throw new ArgumentException("Vehicle Make is required.");
            }

            if (string.IsNullOrWhiteSpace(vehicle.Model))
            {
                throw new ArgumentException("Vehicle Model is required.");
            }

            if (vehicle.Year <= 0)
            {
                throw new ArgumentException("Vehicle Year must be a positive number.");
            }

            if (string.IsNullOrWhiteSpace(vehicle.VIN))
            {
                throw new ArgumentException("Vehicle VIN is required.");
            }

            if (vehicle.Price <= 0)
            {
                throw new ArgumentException("Vehicle Price must be greater than zero.");
            }
        }

        // Validate Customer
        public static void ValidateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Customer cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(customer.FirstName))
            {
                throw new ArgumentException("Customer First Name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.LastName))
            {
                throw new ArgumentException("Customer Last Name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new ArgumentException("Customer Email is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                throw new ArgumentException("Customer Phone Number is required.");
            }
        }

        // Validate Sales
        public static void ValidateSales(Sales sale)
        {
            if (sale == null)
            {
                throw new ArgumentNullException(nameof(sale), "Sales record cannot be null.");
            }

            if (string.IsNullOrEmpty(sale.VehicleId))
            {
                throw new ArgumentException("A valid VehicleId is required.");
            }

            // Validate that CustomerId is not null or empty
            if (string.IsNullOrEmpty(sale.CustomerId))
            {
                throw new ArgumentException("A valid CustomerId is required.");
            }

            if (sale.SalePrice <= 0)
            {
                throw new ArgumentException("Sale Price must be greater than zero.");
            }

            if (sale.SaleDate == default)
            {
                throw new ArgumentException("A valid Sale Date is required.");
            }
        }
    }
}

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
    public class CustomerService
    {
        private readonly DatabaseContext _context;
        private readonly Logger _logger;

        public CustomerService(DatabaseContext context, Logger logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Add a new customer
        public void AddCustomer(Customer customer)
        {
            Validator.ValidateCustomer(customer);
            _context.Customers.Add(customer);
            _context.SaveChanges();
            _logger.LogInfo($"Customer added: {customer.FirstName} {customer.LastName}");
        }

        // Update an existing customer
        public void UpdateCustomer(string customerId, Customer updatedCustomer, bool updateAllFields)
        {
            var existingCustomer = _context.Customers.Find(customerId);
            if (existingCustomer == null)
            {
                _logger.LogError($"Customer with ID {customerId} not found.");
                return;
            }

            if (updateAllFields || !string.IsNullOrEmpty(updatedCustomer.FirstName))
            {
                existingCustomer.FirstName = updatedCustomer.FirstName;
            }
            if (updateAllFields || !string.IsNullOrEmpty(updatedCustomer.LastName))
            {
                existingCustomer.LastName = updatedCustomer.LastName;
            }
            if (updateAllFields || !string.IsNullOrEmpty(updatedCustomer.Email))
            {
                existingCustomer.Email = updatedCustomer.Email;
            }
            if (updateAllFields || !string.IsNullOrEmpty(updatedCustomer.PhoneNumber))
            {
                existingCustomer.PhoneNumber = updatedCustomer.PhoneNumber;
            }
            if (updateAllFields || !string.IsNullOrEmpty(updatedCustomer.Address))
            {
                existingCustomer.Address = updatedCustomer.Address;
            }

            _context.SaveChanges();
            _logger.LogInfo($"Customer updated: {existingCustomer.FirstName} {existingCustomer.LastName}");
        }

        // Delete a customer
        public void DeleteCustomer(string customerId)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null)
            {
                _logger.LogError($"Customer with ID {customerId} not found.");
                throw new KeyNotFoundException($"Customer with ID {customerId} not found.");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();
            _logger.LogInfo($"Customer deleted: {customer.FirstName} {customer.LastName}");
        }

        // Get all customers
        public List<Customer> GetAllCustomers()
        {
            var customers = _context.Customers.ToList();
            _logger.LogDebug($"Retrieved {customers.Count} customers from the database.");
            return customers;
        }

        // Search for customers by name, email, or phone number
        public List<Customer> SearchCustomersById(string customerId)
        {
            return _context.Customers
                .Where(c => c.CustomerId == customerId)
                .ToList();
        }

        // Search for customers by name (case-insensitive)
        public List<Customer> SearchCustomersByName(string firstName, string lastName)
        {
            return _context.Customers
                .Where(c => EF.Functions.Like(c.FirstName, $"%{firstName}%") &&
                            EF.Functions.Like(c.LastName, $"%{lastName}%"))
                .ToList();
        }

        // Search for customers by email (case-insensitive)
        public List<Customer> SearchCustomersByEmail(string email)
        {
            return _context.Customers
                .Where(c => EF.Functions.Like(c.Email, $"%{email}%"))
                .ToList();
        }

    }
}

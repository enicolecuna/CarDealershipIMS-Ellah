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
    public class VehicleService
    {
        private readonly DatabaseContext _dbContext;
        private readonly Logger _logger;

        public VehicleService(DatabaseContext dbContext, Logger logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Add a new vehicle
        public void AddVehicle(Vehicle vehicle)
        {
            try
            {
                // Validate the vehicle object
                Validator.ValidateVehicle(vehicle);

                // Add the vehicle to the database
                _dbContext.Vehicles.Add(vehicle);
                _dbContext.SaveChanges();
                _logger.LogInfo($"Vehicle added: {vehicle.Make} {vehicle.Model} ({vehicle.Year})");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding vehicle: {ex.Message}");
                throw;
            }
        }

        // Update an existing vehicle
        public void UpdateVehicle(string vehicleId, Vehicle updatedVehicle, bool updateAllFields)
        {
            try
            {
                var existingVehicle = _dbContext.Vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);

                if (existingVehicle == null)
                {
                    _logger.LogError($"Vehicle with ID {vehicleId} not found.");
                    throw new KeyNotFoundException($"Vehicle with ID {vehicleId} not found.");
                }

                if (updateAllFields || !string.IsNullOrEmpty(updatedVehicle.Make))
                {
                    existingVehicle.Make = updatedVehicle.Make;
                }
                if (updateAllFields || !string.IsNullOrEmpty(updatedVehicle.Model))
                {
                    existingVehicle.Model = updatedVehicle.Model;
                }
                if (updateAllFields || updatedVehicle.Year != 0)
                {
                    existingVehicle.Year = updatedVehicle.Year;
                }
                if (updateAllFields || !string.IsNullOrEmpty(updatedVehicle.VIN))
                {
                    existingVehicle.VIN = updatedVehicle.VIN;
                }
                if (updateAllFields || updatedVehicle.Price != 0)
                {
                    existingVehicle.Price = updatedVehicle.Price;
                }
                if (updateAllFields || !string.IsNullOrEmpty(updatedVehicle.Color))
                {
                    existingVehicle.Color = updatedVehicle.Color;
                }
                if (updateAllFields || updatedVehicle.Mileage != 0)
                {
                    existingVehicle.Mileage = updatedVehicle.Mileage;
                }
                if (updateAllFields || updatedVehicle.StatusId != 0)
                {
                    existingVehicle.StatusId = updatedVehicle.StatusId;
                }

                _dbContext.SaveChanges();
                _logger.LogInfo($"Vehicle updated: {existingVehicle.Make} {existingVehicle.Model} ({existingVehicle.Year})");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating vehicle: {ex.Message}");
                throw;
            }
        }

        // Delete a vehicle by ID
        public void DeleteVehicle(string vehicleId)
        {
            try
            {
                var vehicle = _dbContext.Vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);

                if (vehicle == null)
                {
                    _logger.LogError($"Vehicle with ID {vehicleId} not found.");
                    throw new KeyNotFoundException($"Vehicle with ID {vehicleId} not found.");
                }

                _dbContext.Vehicles.Remove(vehicle);
                _dbContext.SaveChanges();
                _logger.LogInfo($"Vehicle deleted: {vehicle.Make} {vehicle.Model} ({vehicle.Year})");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting vehicle: {ex.Message}");
                throw;
            }
        }

        // Get all vehicles
        public List<Vehicle> GetAllVehicles()
        {
            try
            {
                var vehicles = _dbContext.Vehicles
                    .Include(v => v.Status) // Include related Status data
                    .ToList();
                _logger.LogDebug($"Retrieved {vehicles.Count} vehicles from the database.");
                return vehicles;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving vehicles: {ex.Message}");
                throw;
            }
        }

        // Search for vehicles by criteria
        public List<Vehicle> SearchVehiclesByMake(string make)
        {
            try
            {
                return _dbContext.Vehicles
                    .Include(v => v.Status)
                    .Where(v => v.Make != null && v.Make.ToLower().Contains(make.ToLower()))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching vehicles by make: {ex.Message}");
                throw;
            }
        }

        public List<Vehicle> SearchVehiclesByModel(string model)
        {
            try
            {
                return _dbContext.Vehicles
                    .Include(v => v.Status)
                    .Where(v => v.Model != null && v.Model.ToLower().Contains(model.ToLower()))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching vehicles by model: {ex.Message}");
                throw;
            }
        }

        public List<Vehicle> SearchVehiclesByYear(int year)
        {
            try
            {
                return _dbContext.Vehicles
                    .Include(v => v.Status)
                    .Where(v => v.Year == year)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching vehicles by year: {ex.Message}");
                throw;
            }
        }

        public List<Vehicle> SearchVehiclesByPrice(decimal minPrice, decimal maxPrice)
        {
            try
            {
                return _dbContext.Vehicles
                    .Include(v => v.Status)
                    .Where(v => v.Price >= minPrice && v.Price <= maxPrice)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching vehicles by price: {ex.Message}");
                throw;
            }
        }

        public List<Vehicle> SearchVehiclesByStatus(string status)
        {
            try
            {
                return _dbContext.Vehicles
                    .Include(v => v.Status)
                    .Where(v => v.Status != null && v.Status.StatusName.ToLower() == status.ToLower())
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching vehicles by status: {ex.Message}");
                throw;
            }
        }
    }
}


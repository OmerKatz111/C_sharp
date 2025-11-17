using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class Garage
    {
        private readonly Dictionary<string, GarageVehicle> r_Vehicles = new Dictionary<string, GarageVehicle>();

        public bool IsVehicleInGarageByLicenseID(string i_LicenseID)
        {
            bool result = false;
            string normalizeLicense = normalizeLicenseID(i_LicenseID);

            foreach (string existingLicense in r_Vehicles.Keys)
            {
                if (normalizeLicenseID(existingLicense) == normalizeLicense)
                {
                    result = true;
                }
            }

            return result;
        }

        public void AddVehicle(GarageVehicle i_GarageVehicle)
        {
            string licenseID = i_GarageVehicle.Vehicle.LicenseID;

            if (IsVehicleInGarageByLicenseID(licenseID))
            {
                r_Vehicles[licenseID].Status = eVehicleStatus.InRepair;
            }
            else
            {
                r_Vehicles.Add(licenseID, i_GarageVehicle);
            }
        }

        public List<string> GetLicenseIDs(eVehicleStatus? i_FilterStatus = null)
        {
            List<string> licenseIDs = new List<string>();

            foreach (GarageVehicle garageVehicle in r_Vehicles.Values)
            {
                if (!i_FilterStatus.HasValue || garageVehicle.Status == i_FilterStatus)
                {
                    licenseIDs.Add(garageVehicle.Vehicle.LicenseID);
                }
            }

            return licenseIDs;
        }
        private GarageVehicle getGarageVehicleOrThrowException(string i_LicenseID)
        {
            string normalizeLicense = normalizeLicenseID(i_LicenseID);
            foreach (KeyValuePair<string, GarageVehicle> garageVehicle in r_Vehicles)
            {
                if (normalizeLicenseID(garageVehicle.Key) == normalizeLicense)
                {
                    return garageVehicle.Value;
                }
            }

            throw new ArgumentException("Vehicle not found in garage.");
        }

        public void ChangeVehicleStatus(string i_LicenseID, eVehicleStatus i_NewStatus)
        {
            getGarageVehicleOrThrowException(i_LicenseID).Status = i_NewStatus;
        }

        public void InflateWheelsToMax(string i_LicenseID)
        {
            getGarageVehicleOrThrowException(i_LicenseID).Vehicle.InflateAllWheelsToMax();
        }

        public void AddFuel(string i_LicenseID, eFuelType i_FuelType, float i_LitersToAdd)
        {
            Vehicle vehicle = getGarageVehicleOrThrowException(i_LicenseID).Vehicle;
            vehicle.AddFuel(i_LitersToAdd, i_FuelType);
        }

        public void ChargeBattery(string i_LicenseID, float i_HoursToAdd)
        {
            Vehicle vehicle = getGarageVehicleOrThrowException(i_LicenseID).Vehicle;
            vehicle.ChargeBattery(i_HoursToAdd);
        }

        public GarageVehicle GetVehicleDetails(string i_LicenseID)
        {
            return getGarageVehicleOrThrowException(i_LicenseID);
        }
        private string normalizeLicenseID(string i_LicenseID)
        {
            return i_LicenseID.Replace("-", "");
        }
    }
}
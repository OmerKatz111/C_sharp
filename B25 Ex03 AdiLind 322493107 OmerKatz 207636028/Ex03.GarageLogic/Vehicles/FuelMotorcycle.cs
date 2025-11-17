using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class FuelMotorcycle : Motorcycle
    {
        private const float k_MaxFuelTank = 5.8f;
        private const eFuelType k_FuelType = eFuelType.Octan98;

        public FuelMotorcycle(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName, eLicenseType.A, 0)
        {
            m_EnergySource = new FuelEnergy(k_FuelType, 0f, k_MaxFuelTank);
        }

        public override void AddFuel(float i_LitersToAdd, eFuelType i_FuelType)
        {
            if (i_FuelType != k_FuelType)
            {
                throw new ArgumentException($"Incorrect fuel type. This motorcycle uses {k_FuelType}.");
            }

            FuelEnergy fuelEnergy = m_EnergySource as FuelEnergy;
            if (fuelEnergy != null)
            {
                fuelEnergy.AddFuel(i_LitersToAdd, i_FuelType);
            }
        }

        public override Dictionary<string, Type> GetRequiredSpecificDetails()
        {
            return new Dictionary<string, Type>
            {
                { "License Type", typeof(eLicenseType) },
                { "Engine Capacity", typeof(int) },
                { "Initial Fuel Liters", typeof(float) }
            };
        }

        public override void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails)
        {
            m_LicenseType = (eLicenseType)i_SpecificDetails["License Type"];
            m_EngineCapacity = (int)i_SpecificDetails["Engine Capacity"];
            float initialFuel = (float)i_SpecificDetails["Initial Fuel Liters"];

            if (initialFuel < 0 || initialFuel > k_MaxFuelTank)
            {
                throw new ValueOutOfRangeException(0, k_MaxFuelTank);
            }

            AddFuel(initialFuel, k_FuelType);
        }
    }
}
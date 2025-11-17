using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class FuelCar : Car
    {
        private const float k_MaxFuelTank = 48f;
        private const eFuelType k_FuelType = eFuelType.Octan95;

        public FuelCar(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName, eCarColor.Black, 4)
        {
            m_EnergySource = new FuelEnergy(k_FuelType, 0f, k_MaxFuelTank);
        }

        public override void AddFuel(float i_LitersToAdd, eFuelType i_FuelType)
        {
            if (i_FuelType != k_FuelType)
            {
                throw new ArgumentException($"Incorrect fuel type. This car uses {k_FuelType}.");
            }

            FuelEnergy fuelEnergy = m_EnergySource as FuelEnergy;
            fuelEnergy?.AddFuel(i_LitersToAdd, i_FuelType);
        }

        public override float GetMaxWheelPressure()
        {
            return 32f;
        }

        public override int GetNumberOfWheels()
        {
            return 5;
        }

        public override Dictionary<string, Type> GetRequiredSpecificDetails()
        {
            return new Dictionary<string, Type>
            {
                { "Color", typeof(eCarColor) },
                { "Number of Doors", typeof(int) },
                { "Initial Fuel Liters", typeof(float) }
            };
        }

        public override void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails)
        {
            m_Color = (eCarColor)i_SpecificDetails["Color"];
            m_NumOfDoors = (int)i_SpecificDetails["Number of Doors"];
            float initialFuel = (float)i_SpecificDetails["Initial Fuel Liters"];

            if (initialFuel < 0 || initialFuel > k_MaxFuelTank)
            {
                throw new ValueOutOfRangeException(0, k_MaxFuelTank);
            }

            AddFuel(initialFuel, k_FuelType);
        }
    }
}
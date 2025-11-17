using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class Truck : Vehicle
    {
        protected bool m_CarriesHazardousMaterials;
        protected float m_CargoVolume;
        private const float k_MaxFuelTank = 135f;
        private const eFuelType k_FuelType = eFuelType.Soler;

        public Truck(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName)
        {
            m_CarriesHazardousMaterials = false;
            m_CargoVolume = 0f;
            m_EnergySource = new FuelEnergy(k_FuelType, 0f, k_MaxFuelTank);
        }

        public bool CarriesHazardousMaterials
        {
            get { return m_CarriesHazardousMaterials; }
        }

        public float CargoVolume
        {
            get { return m_CargoVolume; }
        }
        public override void AddFuel(float i_LitersToAdd, eFuelType i_FuelType)
        {
            FuelEnergy fuelEnergy = m_EnergySource as FuelEnergy;
            if (fuelEnergy != null)
            {
                fuelEnergy.AddFuel(i_LitersToAdd, i_FuelType);
            }
        }

        public override string ToString()
        {
            return string.Format(
                "{0}Carries Hazardous Materials: {1}{2}Cargo Volume: {3} m³",
                base.ToString(),
                m_CarriesHazardousMaterials ? "Yes" : "No",
                System.Environment.NewLine,
                m_CargoVolume);
        }

        public override int GetNumberOfWheels()
        {
            return 12; 
        }

        public override float GetMaxWheelPressure()
        {
            return 27f;
        }

        public override Dictionary<string, Type> GetRequiredSpecificDetails()
        {
            return new Dictionary<string, Type>
            {
                { "Carries Hazardous Materials", typeof(bool) },
                { "Cargo Volume", typeof(float) },
                { "Initial Fuel Liters", typeof(float) }
            };
        }

        public override void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails)
        {
            m_CarriesHazardousMaterials = (bool)i_SpecificDetails["Carries Hazardous Materials"];
            m_CargoVolume = (float)i_SpecificDetails["Cargo Volume"];
            float initialFuel = (float)i_SpecificDetails["Initial Fuel Liters"];

            if (initialFuel < 0 || initialFuel > k_MaxFuelTank)
            {
                throw new ValueOutOfRangeException(0, k_MaxFuelTank);
            }

            AddFuel(initialFuel, k_FuelType);
        }
    }
}
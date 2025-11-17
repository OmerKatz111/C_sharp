using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricMotorcycle : Motorcycle
    {
        private const float k_MaxBatteryHours = 3.2f;
        public ElectricMotorcycle(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName, eLicenseType.A, 0)
        {
            m_EnergySource = new BatteryEnergy(0f, k_MaxBatteryHours);
        }

        public override void ChargeBattery(float i_HoursToAdd)
        {
            BatteryEnergy battery = m_EnergySource as BatteryEnergy;
            if (battery != null)
            {
                battery.Charge(i_HoursToAdd);
            }
        }

        public override Dictionary<string, Type> GetRequiredSpecificDetails()
        {
            return new Dictionary<string, Type>
            {
                { "License Type", typeof(eLicenseType) },
                { "Engine Capacity", typeof(int) },
                { "Initial Battery Hours", typeof(float) }
            };
        }

        public override void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails)
        {
            m_LicenseType = (eLicenseType)i_SpecificDetails["License Type"];
            m_EngineCapacity = (int)i_SpecificDetails["Engine Capacity"];
            float initialBattery = (float)i_SpecificDetails["Initial Battery Hours"];

            if (initialBattery < 0 || initialBattery > k_MaxBatteryHours)
            {
                throw new ValueOutOfRangeException(0, k_MaxBatteryHours);
            }

            ChargeBattery(initialBattery);
        }
    }
}
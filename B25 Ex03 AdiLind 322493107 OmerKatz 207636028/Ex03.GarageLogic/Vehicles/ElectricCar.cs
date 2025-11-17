using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class ElectricCar : Car
    {
        private const float k_MaxBatteryHours = 4.8f;

        public ElectricCar(string i_LicenseID, string i_ModelName)
            : base(i_LicenseID, i_ModelName, eCarColor.Black, 4)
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
                { "Color", typeof(eCarColor) },
                { "Number of Doors", typeof(int) },
                { "Initial Battery Hours", typeof(float) }
            };
        }

        public override void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails)
        {
            m_Color = (eCarColor)i_SpecificDetails["Color"];
            m_NumOfDoors = (int)i_SpecificDetails["Number of Doors"];
            float initialBattery = (float)i_SpecificDetails["Initial Battery Hours"];

            if (initialBattery < 0 || initialBattery > k_MaxBatteryHours)
            {
                throw new ValueOutOfRangeException(0, k_MaxBatteryHours);
            }

            ChargeBattery(initialBattery);
        }
    }
}
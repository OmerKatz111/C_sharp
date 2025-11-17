using System;

namespace Ex03.GarageLogic
{
    public class BatteryEnergy : EnergySource
    {
        public BatteryEnergy(float i_HoursLeftInBattery, float i_MaxHours)
        {
            m_MaxAmount = i_MaxHours;
            m_CurrentAmount = i_HoursLeftInBattery;
        }

        public void Charge(float i_HoursToAdd)
        {
            if (m_CurrentAmount + i_HoursToAdd > m_MaxAmount)
            {
                throw new ValueOutOfRangeException(0, m_MaxAmount - m_CurrentAmount);
            }

            m_CurrentAmount += i_HoursToAdd;
        }
    }
}
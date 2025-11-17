using System;

namespace Ex03.GarageLogic
{
    public class FuelEnergy : EnergySource
    {
        private readonly eFuelType r_FuelType;

        public FuelEnergy(eFuelType i_FuelType, float i_CurrentLiters, float i_MaxLiters)
        {
            r_FuelType = i_FuelType;
            m_MaxAmount = i_MaxLiters;
            m_CurrentAmount = i_CurrentLiters;
        }

        public void AddFuel(float i_AmountToAdd, eFuelType i_FuelType)
        {
            if (i_FuelType != r_FuelType)
            {
                throw new ArgumentException("Wrong fuel type");
            }

            if (m_CurrentAmount + i_AmountToAdd > m_MaxAmount)
            {
                throw new ValueOutOfRangeException(0, m_MaxAmount - m_CurrentAmount);
            }

            m_CurrentAmount += i_AmountToAdd;
        }
    }
}
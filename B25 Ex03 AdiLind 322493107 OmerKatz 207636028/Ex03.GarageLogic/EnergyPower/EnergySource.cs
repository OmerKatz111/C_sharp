namespace Ex03.GarageLogic
{
    public abstract class EnergySource
    {
        protected float m_CurrentAmount;
        protected float m_MaxAmount;

        public float CurrentAmount
        {
            get { return m_CurrentAmount; }
        }

        public float MaxAmount
        {
            get { return m_MaxAmount; }
        }

        public float EnergyPercentage
        {
            get { return (m_CurrentAmount / m_MaxAmount) * 100f; }
        }
    }
}
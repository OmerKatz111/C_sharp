using System;

namespace Ex03.GarageLogic
{
    public abstract class Motorcycle : Vehicle
    {
        protected eLicenseType m_LicenseType;
        protected int m_EngineCapacity;

        protected Motorcycle(
            string i_LicenseID,
            string i_ModelName,
            eLicenseType i_LicenseType,
            int i_EngineCapacity)
            : base(i_LicenseID, i_ModelName)
        {
            m_LicenseType = i_LicenseType;
            m_EngineCapacity = i_EngineCapacity;
        }

        public eLicenseType LicenseType
        {
            get { return m_LicenseType; }
        }

        public int EngineCapacity
        {
            get { return m_EngineCapacity; }
        }
        public override int GetNumberOfWheels()
        {
            return 2;
        }

        public override float GetMaxWheelPressure()
        {
            return 30f;
        }

        public override string ToString()
        {
            return string.Format(
                "{0}License Type: {1}{2}Engine Capacity: {3} cc",
                base.ToString(),
                m_LicenseType,
                System.Environment.NewLine,
                m_EngineCapacity);
        }
    }
}
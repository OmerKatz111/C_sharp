namespace Ex03.GarageLogic
{
    public abstract class Car : Vehicle
    {
        protected eCarColor m_Color;
        protected int m_NumOfDoors;

        protected Car(
            string i_LicenseID,
            string i_ModelName,
            eCarColor i_Color,
            int i_NumOfDoors)
            : base(i_LicenseID, i_ModelName)
        {
            m_Color = i_Color;
            m_NumOfDoors = i_NumOfDoors;
        }

        public eCarColor Color
        {
            get { return m_Color; }
        }

        public int NumOfDoors
        {
            get { return m_NumOfDoors; }
        }
        public override string ToString()
        {
            return string.Format(
                "{0}Color: {1}{2}Number of Doors: {3}",
                base.ToString(),
                m_Color,
                System.Environment.NewLine,
                m_NumOfDoors);
        }

        public override int GetNumberOfWheels()
        {
            return 5;
        }

        public override float GetMaxWheelPressure()
        {
            return 32f;
        }
    }
}
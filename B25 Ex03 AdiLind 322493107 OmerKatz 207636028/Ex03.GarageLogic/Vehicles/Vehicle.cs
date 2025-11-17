using System;
using System.Collections.Generic;


namespace Ex03.GarageLogic
{
    public abstract class Vehicle
    {
        private readonly string r_LicenseID;
        private readonly string r_ModelName;
        private readonly List<Wheel> r_Wheels = new List<Wheel>();
        protected EnergySource m_EnergySource;

        protected Vehicle(string i_LicenseID, string i_ModelName)
        {
            r_LicenseID = i_LicenseID;
            r_ModelName = i_ModelName;
        }

        public string LicenseID
        {
            get { return r_LicenseID; }
        }

        public string ModelName 
        {
            get { return r_ModelName; }
        }
        public EnergySource EnergySource
        {
            get { return m_EnergySource; }
        }

        public float EnergyPercentage
        {
            get 
            {
                return m_EnergySource != null ? m_EnergySource.EnergyPercentage : 0f;
            }
        }

        public List<Wheel> Wheels
        {
            get { return r_Wheels; }
        }

        public void AddWheel(Wheel i_Wheel)
        {
            if (r_Wheels.Count >= GetNumberOfWheels())
            {
                throw new ArgumentException("Cannot add more wheels than allowed.");
            }

            r_Wheels.Add(i_Wheel);
        }

        public void InflateAllWheelsToMax()
        {
            foreach (Wheel wheel in r_Wheels)
            {
                wheel.InflateToMax();
            }
        }

        public virtual void AddFuel (float i_LitersToAdd, eFuelType i_FuelType)
        {
            throw new ArgumentException("This vehicle does not use fuel.");
        }
        public virtual void ChargeBattery(float i_HoursToAdd)
        {
            throw new ArgumentException("This vehicle does not support battery charging.");
        }

        public override string ToString()
        {
            string wheelsInfo = string.Empty;
            foreach (Wheel wheel in r_Wheels)
            {
                wheelsInfo += wheel.ToString() + Environment.NewLine;
            }

            return string.Format(
                "License ID: {0}{1}Model: {2}{1}Energy: {3:F2}%{1}Wheels:{1}{4}",
                r_LicenseID,
                Environment.NewLine,
                r_ModelName,
                EnergyPercentage,
                wheelsInfo);
        }
        public abstract int GetNumberOfWheels();
        public abstract float GetMaxWheelPressure();
        public abstract Dictionary<string, Type> GetRequiredSpecificDetails();
        public abstract void SetSpecificDetails(Dictionary<string, object> i_SpecificDetails);
    }
}
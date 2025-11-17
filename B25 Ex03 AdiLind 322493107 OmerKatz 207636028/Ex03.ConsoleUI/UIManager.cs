using Ex03.GarageLogic;
using System;
using System.Collections.Generic;
using System.IO;

namespace Ex03.ConsoleUI
{
    public static class UIManager
    {
        private static readonly Garage sr_Garage = new Garage();

        public static void Run()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    Console.Clear();
                    showMenu();
                    string userChoice = Console.ReadLine();

                    switch (userChoice)
                    {
                        case "1":
                            LoadVehiclesFromDB();
                            break;
                        case "2":
                            InsertNewVehicle();
                            break;
                        case "3":
                            ShowLicensePlates();
                            break;
                        case "4":
                            ChangeVehicleStatus();
                            break;
                        case "5":
                            InflateWheelsToMax();
                            break;
                        case "6":
                            AddFuel();
                            break;
                        case "7":
                            ChargeBattery();
                            break;
                        case "8":
                            ShowVehicleDetails();
                            break;
                        case "0":
                            exit = true;
                            Console.WriteLine(UIMessages.k_GoodbyeMessage);
                            break;
                        default:
                            Console.WriteLine(string.Format(UIMessages.k_InvalidChoiceError,0,8));
                            break;
                    }

                    if (!exit)
                    {
                        Console.WriteLine();
                        Console.WriteLine(UIMessages.k_PressAnyKeyToContinue);
                        Console.ReadKey();
                    }
                }
                catch (FormatException formatEx)
                {
                    Console.WriteLine($"Format error: {formatEx.Message}");
                    Console.WriteLine(UIMessages.k_PressAnyKeyToContinue);
                    Console.ReadKey();
                }
                catch (ArgumentException argEx)
                {
                    Console.WriteLine($"Invalid argument: {argEx.Message}");
                    Console.WriteLine(UIMessages.k_PressAnyKeyToContinue);
                    Console.ReadKey();
                }
                catch (ValueOutOfRangeException rangeEx)
                {
                    Console.WriteLine($"Value out of range: {rangeEx.Message}");
                    Console.WriteLine(UIMessages.k_PressAnyKeyToContinue);
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.WriteLine(UIMessages.k_PressAnyKeyToContinue);
                    Console.ReadKey();
                }
            }
        }

        private static void showMenu()
        {
            Console.WriteLine(UIMessages.k_MainMenuTitle);
            Console.WriteLine(UIMessages.k_Option1LoadDB);
            Console.WriteLine(UIMessages.k_Option2InsertVehicle);
            Console.WriteLine(UIMessages.k_Option3ShowLicenses);
            Console.WriteLine(UIMessages.k_Option4ChangeStatus);
            Console.WriteLine(UIMessages.k_Option5InflateWheels);
            Console.WriteLine(UIMessages.k_Option6AddFuel);
            Console.WriteLine(UIMessages.k_Option7ChargeBattery);
            Console.WriteLine(UIMessages.k_Option8ShowDetails);
            Console.WriteLine(UIMessages.k_Option0Exit);
            Console.Write(UIMessages.k_EnterChoice);
        }

        private static void LoadVehiclesFromDB()
        {
            try
            {
                string[] lines = File.ReadAllLines("Vehicles.db");
                int loadedCount = 0;
                foreach (string line in lines)
                {
                    try
                    {
                        if (loadVehicleFromLine(line))
                        {
                            loadedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to load vehicle: {ex.Message}");
                        Console.WriteLine($"The line of the vehicle from DB: {line}");
                    }
                }

                Console.WriteLine($"{UIMessages.k_VehiclesLoadedSuccessfully} Loaded {loadedCount} vehicles.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(UIMessages.k_FileNotFound);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading database: {ex.Message}");
            }
        }

        private static bool loadVehicleFromLine(string i_Line)
        {
            if (string.IsNullOrWhiteSpace(i_Line))
            {
                return false;
            }

            string[] vehiclatePartsFlat = i_Line.Split(',');

            if (vehiclatePartsFlat.Length < 10)
            {
                Console.WriteLine($"Invalid line format (not enough parts): {i_Line}");
                return false;
            }

            string type = vehiclatePartsFlat[0];
            string license = vehiclatePartsFlat[1];
            string model = vehiclatePartsFlat[2];
            float energyPercentage = float.Parse(vehiclatePartsFlat[3]);
            string wheelManufacturer = vehiclatePartsFlat[4];
            float wheelPressure = float.Parse(vehiclatePartsFlat[5]);
            string owner = vehiclatePartsFlat[6];
            string phone = vehiclatePartsFlat[7];

            Vehicle vehicle = VehicleCreator.CreateVehicle(type, license, model);
            addWheelsToVehicle(vehicle, wheelManufacturer, wheelPressure);
            Dictionary<string, object> specificDetails = new Dictionary<string, object>();

            float maxEnergy = vehicle.EnergySource.MaxAmount;
            float actualEnergy = energyPercentage * maxEnergy / 100f;

            switch (type)
            {
                case "FuelMotorcycle":
                    specificDetails["License Type"] = (eLicenseType)Enum.Parse(typeof(eLicenseType), vehiclatePartsFlat[8].Trim());
                    specificDetails["Engine Capacity"] = int.Parse(vehiclatePartsFlat[9].Trim());
                    specificDetails["Initial Fuel Liters"] = actualEnergy;
                    break;
                case "ElectricMotorcycle":
                    specificDetails["License Type"] = Enum.Parse(typeof(eLicenseType), vehiclatePartsFlat[8]);
                    specificDetails["Engine Capacity"] = int.Parse(vehiclatePartsFlat[9]);
                    specificDetails["Initial Battery Hours"] = actualEnergy;
                    break;
                case "FuelCar":
                    specificDetails["Color"] = (eCarColor)Enum.Parse(typeof(eCarColor), vehiclatePartsFlat[8].Trim());
                    specificDetails["Number of Doors"] = int.Parse(vehiclatePartsFlat[9].Trim());
                    specificDetails["Initial Fuel Liters"] = actualEnergy;
                    break;
                case "ElectricCar":
                    specificDetails["Color"] = Enum.Parse(typeof(eCarColor), vehiclatePartsFlat[8]);
                    specificDetails["Number of Doors"] = int.Parse(vehiclatePartsFlat[9]);
                    specificDetails["Initial Battery Hours"] = actualEnergy;
                    break;
                case "Truck":
                    specificDetails["Carries Hazardous Materials"] = bool.Parse(vehiclatePartsFlat[8]);
                    specificDetails["Cargo Volume"] = float.Parse(vehiclatePartsFlat[9]);
                    specificDetails["Initial Fuel Liters"] = actualEnergy;
                    break;
            }

            vehicle.SetSpecificDetails(specificDetails);
            GarageVehicle garageVehicle = new GarageVehicle(vehicle, owner, phone);
            sr_Garage.AddVehicle(garageVehicle);

            return true;
        }

        private static void InsertNewVehicle()
        {
            try
            {
                string licenseID = InputValidator.GetLicenseID();

                if (sr_Garage.IsVehicleInGarageByLicenseID(licenseID))
                {
                    sr_Garage.ChangeVehicleStatus(licenseID, eVehicleStatus.InRepair);
                    Console.WriteLine(UIMessages.k_VehicleAlreadyInGarage);
                    return;
                }

                string owner = InputValidator.GetNonEmptyStringFromUser(UIMessages.k_EnterOwnerName);
                string phone = InputValidator.GetPhoneNumber();
                string vehicleModel = InputValidator.GetNonEmptyStringFromUser(UIMessages.k_EnterModelName);
                string vehicleType = getVehicleTypeFromUser();
                Vehicle vehicle = VehicleCreator.CreateVehicle(vehicleType, licenseID, vehicleModel);

                collectWheelDataAndAdd(vehicle);
                Dictionary<string, object> specificDetails = getSpecDetailsOfVehicle(vehicle);
                vehicle.SetSpecificDetails(specificDetails);

                GarageVehicle garageVehicle = new GarageVehicle(vehicle, owner, phone);
                sr_Garage.AddVehicle(garageVehicle);

                Console.WriteLine(UIMessages.k_VehicleInsertedSuccessfully);
            }
            catch (FormatException formatEx)
            {
                Console.WriteLine($"Format error: {formatEx.Message}");
            }
            catch (ArgumentException argEx)
            {
                Console.WriteLine($"Invalid argument: {argEx.Message}");
            }
            catch (ValueOutOfRangeException outOfRangeEx)
            {
                Console.WriteLine($"Value out of range: {outOfRangeEx.Message}");
            }
        }

        private static Dictionary<string, object> getSpecDetailsOfVehicle(Vehicle i_Vehicle)
        {
            Dictionary<string, object> specificDetails = new Dictionary<string, object>();
            Dictionary<string, Type> requiredDetails = i_Vehicle.GetRequiredSpecificDetails();

            Console.WriteLine("Please provide the following specific details for the vehicle:");

            foreach (KeyValuePair<string, Type> detail in requiredDetails)
            {
                string key = detail.Key;
                Type requiredType = detail.Value;
                bool isInputCollected = false;

                while (!isInputCollected)
                {
                    try
                    {
                        specificDetails[key] = getDetailOfKeyFromUser(key, requiredType, i_Vehicle);
                        isInputCollected = true;
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}. Please try again.");
                    }
                }
            }

            return specificDetails;
        }

        private static object getDetailOfKeyFromUser(string i_DetailName, Type i_RequiredType, Vehicle i_Vehicle)
        {
            if (i_RequiredType == typeof(eCarColor))
            {
                return InputValidator.GetCarColor();
            }
            else if (i_RequiredType == typeof(eLicenseType))
            {
                return InputValidator.GetLicenseType();
            }
            else if (i_RequiredType == typeof(int))
            {
                string prompt = getMessageRequestForUser(i_DetailName);
                return InputValidator.GetIntFromUser(prompt);
            }
            else if (i_RequiredType == typeof(bool))
            {
                string prompt = getMessageRequestForUser(i_DetailName);
                return InputValidator.GetYesNoAnswer(prompt);
            }
            else if (i_RequiredType == typeof(float))
            {
                return getFloatDetailsTemplate(i_DetailName, i_Vehicle);
            }

            throw new NotSupportedException($"Type {i_RequiredType} is not supported");
        }
        private static float getFloatDetailsTemplate(string i_DetailName, Vehicle i_Vehicle) 
        {
            float maxValue = i_Vehicle.EnergySource.MaxAmount;
            string prompt = $"{i_DetailName} (0 - {maxValue}): ";

            if (i_DetailName.Contains("Cargo"))
            {
                maxValue = 1000f;
                prompt = "Enter cargo volume (cubic meters): ";
            }

            return InputValidator.GetFloatInRangeFromUser(prompt, 0f, maxValue);
        }

        private static string getMessageRequestForUser(string i_DetailName)
        {
            if (i_DetailName.Contains("Engine"))
            {
                return UIMessages.k_EnterEngineCapacity;
            }
            else if (i_DetailName.Contains("Doors"))
            {
                return UIMessages.k_EnterNumberOfDoors;
            }
            else if (i_DetailName.Contains("Hazardous"))
            {
                return UIMessages.k_CarriesHazardousMaterials;
            }
            else if (i_DetailName.Contains("Cargo"))
            {
                return UIMessages.k_EnterCargoVolume;
            }

            return $"Enter {i_DetailName}: ";
        }

        private static void ShowLicensePlates()
        {
            bool filterByStatus = InputValidator.GetYesNoAnswer(UIMessages.k_FilterByStatus);
            List<string> licenseIDs;

            if (filterByStatus)
            {
                eVehicleStatus status = InputValidator.GetEnumValueFromUser<eVehicleStatus>(UIMessages.k_ChooseStatus);
                licenseIDs = sr_Garage.GetLicenseIDs(status);
            }
            else
            {
                licenseIDs = sr_Garage.GetLicenseIDs();
            }

            if (licenseIDs.Count == 0)
            {
                Console.WriteLine(UIMessages.k_NoVehiclesFound);
            }
            else
            {
                Console.WriteLine(UIMessages.k_ShowingLicensePlates);
                foreach (string id in licenseIDs)
                {
                    Console.WriteLine(id);
                }
            }
        }

        private static void ChangeVehicleStatus()
        {
            string license = InputValidator.GetLicenseID();
            eVehicleStatus status = InputValidator.GetEnumValueFromUser<eVehicleStatus>(UIMessages.k_ChooseStatus);
            sr_Garage.ChangeVehicleStatus(license, status);
            Console.WriteLine(UIMessages.k_StatusUpdated);
        }

        private static void InflateWheelsToMax()
        {
            string license = InputValidator.GetLicenseID();
            sr_Garage.InflateWheelsToMax(license);
            Console.WriteLine(UIMessages.k_WheelsInflated);
        }

        private static void AddFuel()
        {
            string license = InputValidator.GetLicenseID();
            eFuelType fuelType = InputValidator.GetEnumValueFromUser<eFuelType>(UIMessages.k_EnterFuelType);
            float liters = InputValidator.GetFloatInRangeFromUser(UIMessages.k_EnterLitersToAdd, 0f, 200f);

            sr_Garage.AddFuel(license, fuelType, liters);
            Console.WriteLine(UIMessages.k_FuelAdded);
        }

        private static void addWheelsToVehicle(Vehicle i_Vehicle, string i_Manufacturer, float i_Pressure)
        {
            int numOfWheels = i_Vehicle.GetNumberOfWheels();
            float maxPressure = i_Vehicle.GetMaxWheelPressure();

            for (int i = 0; i < numOfWheels; i++)
            {
                i_Vehicle.AddWheel(new Wheel(i_Manufacturer, i_Pressure, maxPressure));
            }
        }

        private static void collectWheelDataAndAdd(Vehicle i_Vehicle)
        {
            int numOfWheels = i_Vehicle.GetNumberOfWheels();
            float maxPressure = i_Vehicle.GetMaxWheelPressure();

            string wheelManufacturer = InputValidator.GetNonEmptyStringFromUser(UIMessages.k_EnterWheelManufacturer);
            float wheelPressure = InputValidator.GetFloatInRangeFromUser(
                string.Format(UIMessages.k_EnterAirPressureFormat, maxPressure),
                0f,
                maxPressure);

            addWheelsToVehicle(i_Vehicle, wheelManufacturer, wheelPressure);
        }

        private static void ChargeBattery()
        {
            string license = InputValidator.GetLicenseID();
            float hours = InputValidator.GetFloatInRangeFromUser(UIMessages.k_EnterHoursToCharge, 0f, 10f);

            sr_Garage.ChargeBattery(license, hours);
            Console.WriteLine(UIMessages.k_BatteryCharged);
        }

        private static void ShowVehicleDetails()
        {
            string license = InputValidator.GetLicenseID();
            GarageVehicle gv = sr_Garage.GetVehicleDetails(license);
            Vehicle v = gv.Vehicle;

            Console.WriteLine(UIMessages.k_VehicleDetailsTitle);
            Console.WriteLine(string.Format(UIMessages.k_OwnerInfo, gv.OwnerName));
            Console.WriteLine(string.Format(UIMessages.k_PhoneInfo, gv.OwnerPhone));
            Console.WriteLine(string.Format(UIMessages.k_StatusInfo, gv.Status));
            Console.WriteLine(string.Format(UIMessages.k_LicenseInfo, v.LicenseID));
            Console.WriteLine(string.Format(UIMessages.k_ModelInfo, v.ModelName));
            Console.WriteLine(string.Format(UIMessages.k_EnergyInfo, v.EnergyPercentage));

            Console.WriteLine(UIMessages.k_WheelsInfo);
            foreach (Wheel wheel in v.Wheels)
            {
                Console.WriteLine($"  {wheel}");
            }

            displayVehicleSpecificInfo(v);
        }

        private static void displayVehicleSpecificInfo(Vehicle i_Vehicle)
        {
            if (i_Vehicle is FuelCar)
            {
                Console.WriteLine(string.Format(UIMessages.k_FuelTypeInfo, eFuelType.Octan95));
                displayCarInfo(i_Vehicle as Car);
            }
            else if (i_Vehicle is ElectricCar)
            {
                Console.WriteLine(UIMessages.k_BatteryPowered);
                displayCarInfo(i_Vehicle as Car);
            }
            else if (i_Vehicle is FuelMotorcycle)
            {
                Console.WriteLine(string.Format(UIMessages.k_FuelTypeInfo, eFuelType.Octan98));
                displayMotorcycleInfo(i_Vehicle as Motorcycle);
            }
            else if (i_Vehicle is ElectricMotorcycle)
            {
                Console.WriteLine(UIMessages.k_BatteryPowered);
                displayMotorcycleInfo(i_Vehicle as Motorcycle);
            }
            else if (i_Vehicle is Truck)
            {
                Console.WriteLine(string.Format(UIMessages.k_FuelTypeInfo, eFuelType.Soler));
                displayTruckInfo(i_Vehicle as Truck);
            }
        }

        private static void displayCarInfo(Car i_Car)
        {
            Console.WriteLine(string.Format(UIMessages.k_ColorInfo, i_Car.Color));
            Console.WriteLine(string.Format(UIMessages.k_DoorsInfo, i_Car.NumOfDoors));
        }

        private static void displayMotorcycleInfo(Motorcycle i_Motorcycle)
        {
            Console.WriteLine(string.Format(UIMessages.k_LicenseTypeInfo, i_Motorcycle.LicenseType));
            Console.WriteLine(string.Format(UIMessages.k_EngineCapacityInfo, i_Motorcycle.EngineCapacity));
        }

        private static void displayTruckInfo(Truck i_Truck)
        {
            Console.WriteLine(string.Format(UIMessages.k_HazardousMaterialsInfo,
                i_Truck.CarriesHazardousMaterials ? "Yes" : "No"));
            Console.WriteLine(string.Format(UIMessages.k_CargoVolumeInfo, i_Truck.CargoVolume));
        }

        private static string getVehicleTypeFromUser()
        {
            Console.WriteLine(UIMessages.k_ChooseVehicleType);
            List<string> supportedTypes = VehicleCreator.SupportedTypes;

            for (int i = 0; i < supportedTypes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {supportedTypes[i]}");
            }

            int choice = InputValidator.GetIntFromUser(UIMessages.k_EnterChoice);
            return supportedTypes[choice - 1];
        }
    }
}
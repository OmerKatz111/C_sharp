namespace Ex03.ConsoleUI
{
    public static class UIMessages
    {
        //menu Options
        public const string k_MainMenuTitle = "Garage System - Choose an option:";
        public const string k_Option1LoadDB = "1. Load vehicles from DB";
        public const string k_Option2InsertVehicle = "2. Insert new vehicle";
        public const string k_Option3ShowLicenses = "3. Show license plates";
        public const string k_Option4ChangeStatus = "4. Change vehicle status";
        public const string k_Option5InflateWheels = "5. Inflate wheels to max";
        public const string k_Option6AddFuel = "6. Add fuel to vehicle";
        public const string k_Option7ChargeBattery = "7. Charge electric vehicle";
        public const string k_Option8ShowDetails = "8. Show full vehicle data";
        public const string k_Option0Exit = "0. Exit";
        public const string k_EnterChoice = "Your choice: ";

        //user input requests
        public const string k_EnterLicenseID = "Enter License ID: ";
        public const string k_EnterModelName = "Enter Model Name: ";
        public const string k_EnterOwnerName = "Enter Owner Name: ";
        public const string k_EnterPhoneNumber = "Enter Phone Number: ";
        public const string k_ChooseVehicleType = "Choose Vehicle Type:";
        public const string k_PressAnyKeyToContinue = "Press any key to continue...";

        //vehicle status messages
        public const string k_VehicleAlreadyInGarage = "Vehicle already in garage. Status set to InRepair.";
        public const string k_VehicleInsertedSuccessfully = "Vehicle successfully added to garage!";
        public const string k_VehicleNotFound = "Vehicle not found in garage.";
        public const string k_StatusUpdated = "Status updated successfully.";
        public const string k_WheelsInflated = "Wheels inflated to maximum pressure.";
        public const string k_FuelAdded = "Fuel added successfully.";
        public const string k_BatteryCharged = "Battery charged successfully.";

        //wheel
        public const string k_EnterWheelManufacturer = "Enter wheel manufacturer: ";
        public const string k_EnterAirPressure = "Enter current air pressure for all wheels: ";
        public const string k_EnterAirPressureFormat = "Enter air pressure (0-{0}): ";

        //fuel and battery
        public const string k_EnterFuelType = "Enter fuel type: ";
        public const string k_EnterLitersToAdd = "Enter liters to add: ";
        public const string k_EnterHoursToCharge = "Enter hours to charge: ";
        public const string k_ThisVehicleDoesNotSupportFuel = "This vehicle does not support fuel.";
        public const string k_ThisVehicleDoesNotSupportCharging = "This vehicle does not support battery charging.";
        public const string k_EnterInitialFuelAmount = "Enter initial fuel amount (liters): ";
        public const string k_EnterInitialBatteryHours = "Enter initial battery hours: ";

        //user input for vehicle details
        public const string k_ChooseCarColor = "Choose car color:";
        public const string k_ChooseLicenseType = "Choose license type:";
        public const string k_EnterEngineCapacity = "Enter engine capacity (cc): ";
        public const string k_CarriesHazardousMaterials = "Does the truck carry hazardous materials?";
        public const string k_EnterCargoVolume = "Enter cargo volume (cubic meters): ";
        public const string k_FilterByStatus = "Filter by status?";
        public const string k_ChooseStatus = "Choose status: ";
        public const string k_EnterNumberOfDoors = "Enter number of doors (2-4): ";

        //errors
        public const string k_InvalidInput = "Invalid input. Try again.";
        public const string k_InvalidNumberError = "Invalid number. Please enter a valid number.";
        public const string k_EmptyInputError = "Input cannot be empty. Please try again.";
        public const string k_OutOfRangeError = "Value must be between {0} and {1}.";
        public const string k_InvalidChoiceError = "Invalid choice. Please select between {0} and {1}.";
        public const string k_InvalidYesNoError = "Please enter 'y' for yes or 'n' for no.";
        public const string k_InvalidLicenseFormat = "Invalid license format. Must be 5-10 alphanumeric characters.";
        public const string k_InvalidPhoneFormat = "Invalid phone format. Must be 10 digits.";
        public const string k_WrongFuelType = "Wrong fuel type for this vehicle.";
        public const string k_NoVehiclesFound = "No vehicles found.";
        public const string k_FileNotFound = "Database file 'Vehicles.db' not found.";

        //general messages
        public const string k_LoadingFromDB = "Loading vehicles from database...";
        public const string k_VehiclesLoadedSuccessfully = "Vehicles loaded from DB successfully.";
        public const string k_GoodbyeMessage = "Thank you for using Garage System. Goodbye!";

        //template for vehicle details display
        public const string k_VehicleDetailsTitle = "=== Vehicle Details ===";
        public const string k_OwnerInfo = "Owner: {0}";
        public const string k_PhoneInfo = "Phone: {0}";
        public const string k_StatusInfo = "Status: {0}";
        public const string k_ModelInfo = "Model: {0}";
        public const string k_LicenseInfo = "License ID: {0}";
        public const string k_EnergyInfo = "Energy: {0:0.00}%";
        public const string k_WheelsInfo = "Wheels:";
        public const string k_FuelTypeInfo = "Fuel type: {0}";
        public const string k_BatteryPowered = "Battery-powered vehicle.";
        public const string k_ColorInfo = "Color: {0}";
        public const string k_DoorsInfo = "Number of Doors: {0}";
        public const string k_LicenseTypeInfo = "License Type: {0}";
        public const string k_EngineCapacityInfo = "Engine Capacity: {0} cc";
        public const string k_HazardousMaterialsInfo = "Carries Hazardous Materials: {0}";
        public const string k_CargoVolumeInfo = "Cargo Volume: {0} m³";
        public const string k_ShowingLicensePlates = "License Plates:";
    }
}

using Ex03.GarageLogic;
using System;

namespace Ex03.ConsoleUI
{
    public static class InputValidator
    {
        private const string k_QuitCommand = "Q";

        private static void checkForQuit(string i_Input)
        {
            if (i_Input != null && i_Input.ToUpper() == k_QuitCommand)
            {
                Console.WriteLine(UIMessages.k_GoodbyeMessage);
                Environment.Exit(0);
            }
        }
        public static string GetNonEmptyStringFromUser( string i_InputrRequestFromUser)
        {
            string userInput = string.Empty;
            bool isValid = false;
            while(!isValid)
            {
                Console.Write(i_InputrRequestFromUser);
                userInput = Console.ReadLine()?.Trim();

                checkForQuit(userInput);
                if(!isNullOrEmpty(userInput))
                {
                    isValid = true;
                }
            }

            return userInput;
        }

        public static string GetLicenseID()
        {
            string licenseIDInput = string.Empty;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(UIMessages.k_EnterLicenseID);
                licenseIDInput = Console.ReadLine().Trim();

                checkForQuit(licenseIDInput);

                if (!isNullOrEmpty(licenseIDInput) && !isValidLicenseFormat(licenseIDInput))
                {
                    Console.WriteLine(UIMessages.k_InvalidLicenseFormat);
                }
                else
                {
                    isValid = true;
                }
            }

            return licenseIDInput;
        }

        private static bool isValidLicenseFormat(string i_License)
        {
            bool result = true;
            string licenseClean = i_License.Replace("-", "");
            if (licenseClean.Length < 5 || i_License.Length > 10)
            {
                result = false;
            }

            foreach (char c in licenseClean)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    result = false;
                }
            }

            return result;
        }

        public static string GetPhoneNumber()
        {
            string phoneNumberInput= string.Empty;
            bool isValid = false;

            while(!isValid)
            {
                Console.Write(UIMessages.k_EnterPhoneNumber);
                phoneNumberInput = Console.ReadLine();

                checkForQuit(phoneNumberInput);

                if (!isNullOrEmpty(phoneNumberInput) && !isValidPhoneNumber(phoneNumberInput))
                {
                    Console.WriteLine(UIMessages.k_InvalidPhoneFormat);
                }
                else
                {
                    isValid = true;
                }
            } 

            return phoneNumberInput.Trim();
        }

        private static bool isValidPhoneNumber(string i_PhoneNumber)
        {
            string phoneNumberFormatted = i_PhoneNumber.Replace("-", "").Replace(" ", "");
            if (i_PhoneNumber.Length != 10)
            {
                return false;
            }
            foreach (char c in i_PhoneNumber)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool isNullOrEmpty(string i_Input)
        {
            if (string.IsNullOrWhiteSpace(i_Input))
            {
                Console.WriteLine(UIMessages.k_EmptyInputError);
            }
            return string.IsNullOrWhiteSpace(i_Input);
        }

        public static int GetIntFromUser(string i_InputRequest)
        {
            int userInput = 0;
            bool isValid = false;
            while (!isValid)
            {
                Console.Write(i_InputRequest);
                string input = Console.ReadLine()?.Trim();
                checkForQuit(input);
                if (int.TryParse(input, out userInput) && userInput > 0)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine(UIMessages.k_InvalidNumberError);
                }
            }
            return userInput;
        }

        public static float GetFloatInRangeFromUser(string i_InputRequest, float i_Min, float i_Max)
        {
            float result = 0f;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(i_InputRequest);
                string input = Console.ReadLine();

                checkForQuit(input);

                if (!float.TryParse(input, out result))
                {
                    Console.WriteLine(UIMessages.k_InvalidNumberError);
                }
                else if (result < i_Min || result > i_Max)
                {
                    Console.WriteLine(string.Format(UIMessages.k_OutOfRangeError, i_Min, i_Max));
                }
                else
                {
                    isValid = true;
                }
            } 

            return result;
        }

        public static T GetEnumValueFromUser<T>(string i_InputRequest)
        {
            T enumValueToReturn;
            string[] validNames = Enum.GetNames(typeof(T));
            bool isValid = false;

            while (!isValid)
            {
                Console.WriteLine(i_InputRequest);
                for (int i = 0; i < validNames.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {validNames[i]}");
                }

                Console.Write(UIMessages.k_EnterChoice);
                string input = Console.ReadLine();
                checkForQuit(input);
                int choice;
                if (int.TryParse(input, out choice) && choice > 0 && choice <= validNames.Length)
                {
                    enumValueToReturn  = (T)Enum.Parse(typeof(T), validNames[choice - 1]);
                    return enumValueToReturn;
                }
                else
                {
                    Console.WriteLine(string.Format(UIMessages.k_InvalidChoiceError, 1, validNames.Length));
                }
            }

            throw new InvalidOperationException("Failed to get enum value.");
        }

        public static eCarColor GetCarColor()
        {
            return GetEnumValueFromUser<eCarColor>(UIMessages.k_ChooseCarColor);
        }
        public static eLicenseType GetLicenseType()
        {
            return GetEnumValueFromUser<eLicenseType>(UIMessages.k_ChooseLicenseType);
        }

        public static int GetIntInRange(string i_InputRequest, int i_Min, int i_Max)
        {
            int result = 0;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(i_InputRequest);
                string input = Console.ReadLine();
                checkForQuit(input);

                if (!int.TryParse(input, out result))
                {
                    Console.WriteLine(UIMessages.k_InvalidNumberError);
                }
                else if (result < i_Min || result > i_Max)
                {
                    Console.WriteLine(string.Format(UIMessages.k_OutOfRangeError, i_Min, i_Max));
                }
                else
                {
                    isValid = true;
                }
            }

            return result;
        }
        public static bool GetYesNoAnswer(string i_InputRequest)
        {
            while (true)
            {
                Console.Write(string.Format("{0} press yes / no: ", i_InputRequest));
                string input = Console.ReadLine()?.ToLower();
                checkForQuit(input);

                if (input == "y" || input == "yes")
                {
                    return true;
                }
                if (input == "n" || input == "no")
                {
                    return false;
                }

                Console.WriteLine(UIMessages.k_InvalidYesNoError);
            }
        }
    }
}
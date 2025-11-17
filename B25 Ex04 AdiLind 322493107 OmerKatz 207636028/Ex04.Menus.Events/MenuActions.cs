using System;

namespace Ex04.Menus.Events
{
    public static class MenuActions
    {
        private const string k_AppVersion = "25.2.4.4480";
        public static void ShowVersion()
        {
            Console.WriteLine(string.Format("App Version: {0}", k_AppVersion));
        }

        public static void CountLowercaseLetters()
        {
            Console.WriteLine("Please enter a text:");
            string userInputText = Console.ReadLine();
            int lowerCaseCounter = 0;

            foreach (char c in userInputText)
            {
                if (char.IsLetter(c) && char.IsLower(c))
                {
                    lowerCaseCounter++;
                }
            }

            Console.WriteLine(string.Format("There are {0} lowercase letters in your text.", lowerCaseCounter));
        }

        public static void ShowCurrentDate()
        {
            Console.WriteLine(string.Format("Current Date is {0:dd/MM/yyyy}", DateTime.Now));
        }

        public static void ShowCurrentTime()
        {
            Console.WriteLine(string.Format("Current Time is {0:HH:mm}", DateTime.Now));
        }
    }
}
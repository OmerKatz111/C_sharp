using System;
using System.Text;

namespace Ex01_04
{
    public class Program
    {
        private const int k_ValidStringLength = 12;
        public static void Main()
        {
            string inputString = getValidInput(k_ValidStringLength);
            analyzeStringInput(inputString);
            Console.WriteLine("Press key to exit.");
            Console.ReadKey();
        }

        private static void analyzeStringInput(string i_InputString) 
        {
            isPalindrom(i_InputString);
            bool isNum = long.TryParse(i_InputString, out long userInputNumber);
            bool isInputIsWord = isOnlyEnglishLetters(i_InputString);
            if (isNum)
            {
                isDivisibleBy3(userInputNumber);
            }
            else if (isInputIsWord)
            {
                byte numOfUpperCaseCharsInInput = numOfUpperCaseChars(i_InputString);
                Console.WriteLine(string.Format("The string contains {0} upper case letters.", numOfUpperCaseCharsInInput));
                isAscending(i_InputString);
            }
            else
            {
                Console.WriteLine("The string is neither a number nor a word.");
            }
        }

        private static void isAscending(string i_InputString)
        {
            bool isAscending = true;
            for (int i = 0; i < i_InputString.Length - 1; i++)
            {
                if (char.ToLower(i_InputString[i]) > char.ToLower(i_InputString[i + 1]))
                {
                    isAscending = false;
                    break;
                }
            }
            if (isAscending)
            {
                Console.WriteLine("The string is in ascending order.");
            }
            else
            {
                Console.WriteLine("The string is not in ascending order.");
            }
        }

        private static byte numOfUpperCaseChars(string i_InputString)
        {
            byte upperCaseCounter = 0;
            foreach (char c in i_InputString)
            {
                if (char.IsUpper(c))
                {
                    upperCaseCounter++;
                }
            }
            return upperCaseCounter;
        }

        private static bool isOnlyEnglishLetters(string i_InputString)
        {
            foreach (char c in i_InputString)
            {
                if (!char.IsLetter(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static void isDivisibleBy3(long i_Number)
        {
            if (i_Number % 3 == 0)
            {
                Console.WriteLine("The number is divisible by 3.");
            }
            else 
            {
                Console.WriteLine("The number is not divisible by 3.");
            }
        }

        private static string getValidInput(int i_ValidStringLength)
        {
            Console.WriteLine(string.Format("Please enter a text with {0} chars: ", i_ValidStringLength));
            string inputString = Console.ReadLine();
            while (inputString.Length != i_ValidStringLength)
            {
                Console.WriteLine(string.Format("Invalid input. Please enter a string with exactly {0} characters.", i_ValidStringLength));
                inputString = Console.ReadLine();
            }
            return inputString;
        }

        private static bool isPalindrom(string inputString)
        {
            if (inputString.Length == 0 || inputString.Length == 1)
            {
                Console.WriteLine("The string is a palindrome.");
                return true;
            }
            else if (char.ToLower(inputString[0]) != char.ToLower(inputString[inputString.Length - 1]))
            {
                Console.WriteLine("The string is not a palindrome.");
                return false;
            }
            else
            {
               return isPalindrom(inputString.Substring(1, inputString.Length - 2));
            }
        }
    }
}
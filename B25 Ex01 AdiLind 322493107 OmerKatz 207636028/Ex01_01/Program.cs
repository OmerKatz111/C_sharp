using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ex01_01
{
    public class Program
    {
        public static void Main()
        {
            List<string> validNumbers = getInputFromUser();
            List<int> validNumbersInDecimal = convertListToDecimalAndPrintDescOrder(validNumbers);
            Console.WriteLine(string.Format("The average of the numbers is: {0}", validNumbersInDecimal.Average()));
            printBiggestSequenceOf1(validNumbers);
            calcNumOfSwitches(validNumbers);
            printBiggestAppearanceOf1(validNumbers);
            printTotalNumberOf1s(validNumbers);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static List<string> getInputFromUser()
        {
            List<string> validNumbers = new List<string>();
            while (validNumbers.Count < 4)
            {
                validNumbers = collectBinarySequences(validNumbers);
            }
            return validNumbers;
        }

        private static void printTotalNumberOf1s(List<string> i_ValidNumbers)
        {
            int totalNumberOf1s = 0;
            foreach (string number in i_ValidNumbers)
            {
                foreach (char c in number)
                {
                    if (c == '1')
                    {
                        totalNumberOf1s++;
                    }
                }
            }
            Console.WriteLine(string.Format("The total number of 1's in all numbers is: {0}", totalNumberOf1s));
        }

        private static void printBiggestAppearanceOf1(List<string> i_ValidNumbers)
        {
            int maxAppearance = 0;
            string maxNumberInBinary = "";
            foreach (string number in i_ValidNumbers) 
            {
                int currentAppearance = 0;
                foreach (char c in number)
                {
                    if (c == '1')
                    {
                        currentAppearance++;
                    }
                }
                if (currentAppearance > maxAppearance)
                {
                    maxAppearance = currentAppearance;
                    maxNumberInBinary = number;
                }
            }
            int maxNumber = convertFromBinaryToDecimal(maxNumberInBinary);
            string stringToPrint = string.Format("The number with the most 1's is: {0} in binary ({1})", maxNumber, maxNumberInBinary);
            Console.WriteLine(stringToPrint);
        }

        private static void calcNumOfSwitches(List<string> i_ValidNumbers)
        {
            foreach(string number in i_ValidNumbers)
            {
                int numOfSwitches = 0;
                for (int i = 0; i < number.Length - 1; i++)
                {
                    if (number[i] != number[i + 1])
                    {
                        numOfSwitches++;
                    }
                }
                string toPrint = string.Format("The number of switches in {0} is: {1}", number, numOfSwitches);
                Console.WriteLine(toPrint);
            }
        }

        private static void printBiggestSequenceOf1(List<string> i_ValidNumbers)
        {
            int maxAppearance = 0;
            string maxNumber = "";
            foreach (string number in i_ValidNumbers) 
            {
                int currentAppearance = 0;
                int maxCurrentAppearance = 0;
                foreach (char c in number)
                {
                    if (c == '1')
                    {
                        currentAppearance++;
                        if (currentAppearance > maxCurrentAppearance)
                        {
                            maxCurrentAppearance = currentAppearance;
                        }
                    }
                    else
                    {
                        currentAppearance = 0;
                    }
                }
                if (maxCurrentAppearance > maxAppearance)
                {
                    maxAppearance = maxCurrentAppearance;
                    maxNumber = number;
                }
            }
            string stringToPrint = string.Format("The longest sequence of 1's in {0} is: {1}", maxNumber, maxAppearance);
            Console.WriteLine(stringToPrint);
        }
        private static List<int> convertListToDecimalAndPrintDescOrder(List<string> i_ValidNumbers)
        {
            List<int> validNumberToPrint = new List<int>();
            foreach (string number in i_ValidNumbers)
            {
                int numberInDecimal = convertFromBinaryToDecimal(i_Binary: number);
                validNumberToPrint.Add(numberInDecimal);
            }
            validNumberToPrint.Sort();
            validNumberToPrint.Reverse();
            Console.WriteLine("The binary sequences in descending order are:");
            foreach (int number in validNumberToPrint)
            {
                Console.WriteLine(number);
            }

            return validNumberToPrint;
        }

        private static List<string> collectBinarySequences(List<string> io_validNumbers)
        {
            Console.WriteLine("Enter a number in binary sequence:");
            string input = Console.ReadLine();
          
            if (isValidBinarySequence(i_Sequence: input))
            {
                io_validNumbers.Add(input);
            }

            return io_validNumbers;
        }

        private static bool isValidBinarySequence(string i_Sequence)
        {
            if (i_Sequence.Length != 7)
            {
                Console.WriteLine("Invalid input. Please enter a 7-bit binary number.");
                return false;
            }

            foreach (char c in i_Sequence)
            {
                if (c != '0' && c != '1')
                {
                    Console.WriteLine("Invalid input. Please enter a valid binary number.");
                    return false;
                }
            }
            return true;
        }

        private static int convertFromBinaryToDecimal(string i_Binary)
        {
            int decimalNumber = 0;
            for (int i = 0; i < i_Binary.Length; i++)
            {
                if (i_Binary[i_Binary.Length - 1 - i] == '1')
                {
                    decimalNumber += (int)Math.Pow(2, i);
                }
            }

            return decimalNumber;
        }
    }
}